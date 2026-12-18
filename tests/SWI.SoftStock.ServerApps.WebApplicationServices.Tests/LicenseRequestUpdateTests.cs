using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SWI.SoftStock.ServerApps.DataModel2;
using SWI.SoftStock.ServerApps.DataModel2.Identity.Models;
using SWI.SoftStock.ServerApps.WebApplicationContracts.Statuses;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.DocumentService;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetStructureUnitId;
using SWI.SoftStock.WebApi.Controllers.Management;

namespace SWI.SoftStock.WebApi.Tests;

public class LicenseRequestUpdateTests
{
    [Fact]
    public async Task Update_RejectsUnitsOutsideManagerScope()
    {
        var fixture = new Fixture();
        var result = await fixture.Service.Update(new LicenseRequestModel { LicenseRequestId = fixture.RequestId, Text = "Changed" }, false, new[] { Guid.NewGuid() });
        Assert.Equal(UpdateLicenseRequestStatus.Forbidden, result);
        using var context = fixture.Factory.CreateDbContext();
        Assert.Equal("Original", (await context.Set<LicenseRequest>().SingleAsync()).RequestText);
    }

    [Fact]
    public async Task Update_RejectsNonDraftRequests()
    {
        var fixture = new Fixture();
        using (var context = fixture.Factory.CreateDbContext())
        {
            var request = await context.Set<LicenseRequest>().SingleAsync();
            request.CurrentStatus = LicenseRequestStatus.SentToUser;
            await context.SaveChangesAsync(CancellationToken.None);
        }
        var result = await fixture.Service.Update(new LicenseRequestModel { LicenseRequestId = fixture.RequestId, Text = "Changed" }, false, new[] { fixture.UnitId });
        Assert.Equal(UpdateLicenseRequestStatus.WrongStatus, result);
    }

    [Fact]
    public async Task Update_CanSaveAndSendDraft()
    {
        var fixture = new Fixture();
        var result = await fixture.Service.Update(new LicenseRequestModel { LicenseRequestId = fixture.RequestId, Text = "Changed" }, true, new[] { fixture.UnitId });
        Assert.Equal(UpdateLicenseRequestStatus.Success, result);
        using var context = fixture.Factory.CreateDbContext();
        var request = await context.Set<LicenseRequest>().Include(item => item.LicenseRequestHistories).SingleAsync();
        Assert.Equal("Changed", request.RequestText);
        Assert.Equal(LicenseRequestStatus.SentToUser, request.CurrentStatus);
        Assert.Contains(request.LicenseRequestHistories, history => history.Status == LicenseRequestStatus.SentToUser);
    }

    [Fact]
    public async Task ManagerAccess_RequiresTheRequestsUserUnit()
    {
        var fixture = new Fixture();
        Assert.False(await fixture.Service.CanManageRequest(fixture.RequestId, new[] { Guid.NewGuid() }));
        Assert.True(await fixture.Service.CanManageRequest(fixture.RequestId, new[] { fixture.UnitId }));
        Assert.False(await fixture.Service.CanManageDocument(fixture.DocumentId, new[] { Guid.NewGuid() }));
        Assert.True(await fixture.Service.CanManageDocument(fixture.DocumentId, new[] { fixture.UnitId }));
    }

    [Fact]
    public async Task Controllers_DoNotExposeOrMutateRequestsOutsideManagerScope()
    {
        var requests = new Mock<ILicenseRequestService>();
        var units = new Mock<IStructureUnitService>();
        units.Setup(service => service.GetStructureUnitsGuid(It.IsAny<Guid>(), It.IsAny<string[]>())).ReturnsAsync(Array.Empty<Guid>());
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "test")) };
        var controller = new LicenseRequestController(Mock.Of<ILogger<LicenseRequestController>>(), requests.Object, units.Object) { ControllerContext = new ControllerContext { HttpContext = context } };
        var licenses = new LicenseController(Mock.Of<ILogger<LicenseController>>(), Mock.Of<ILicenseService>(), units.Object, Mock.Of<ILicensingService>(), requests.Object, Mock.Of<IDocumentService>(), Mock.Of<IUserService>()) { ControllerContext = new ControllerContext { HttpContext = context } };
        var requestId = Guid.NewGuid();

        Assert.IsType<ForbidResult>(await controller.LicenseRequests(Guid.NewGuid().ToString(), new PagingModel(), new OrderingModel(), 1));
        Assert.IsType<NotFoundResult>(await controller.GetById(requestId));
        Assert.IsType<NotFoundResult>(await controller.SendPost(requestId));
        Assert.IsType<NotFoundResult>(await controller.ArchivePost(requestId));
        Assert.IsType<NotFoundResult>(await controller.Received(requestId));
        Assert.IsType<NotFoundResult>(await controller.Download(Guid.NewGuid()));
        Assert.IsType<NotFoundResult>(await licenses.CreateByLicenseRequestAsync(requestId));
        requests.Verify(service => service.SendToUser(It.IsAny<Guid>()), Times.Never);
        requests.Verify(service => service.Archive(It.IsAny<Guid>()), Times.Never);
        requests.Verify(service => service.GetDocumentById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task LicenseDetails_RequiresManagerAccessToLicenseUnit()
    {
        var licenseId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var licenses = new Mock<ILicenseService>();
        licenses.Setup(service => service.GetStructureUnitId(It.IsAny<GetStructureUnitIdRequest>()))
            .ReturnsAsync(new GetStructureUnitIdResponse { Status = GetStructureUnitIdStatus.Success, StructureUnitId = unitId });
        var units = new Mock<IStructureUnitService>();
        units.Setup(service => service.GetStructureUnitsGuid(It.IsAny<Guid>(), It.IsAny<string[]>())).ReturnsAsync(Array.Empty<Guid>());
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "test")) };
        var controller = new LicenseController(Mock.Of<ILogger<LicenseController>>(), licenses.Object, units.Object, Mock.Of<ILicensingService>(), Mock.Of<ILicenseRequestService>(), Mock.Of<IDocumentService>(), Mock.Of<IUserService>()) { ControllerContext = new ControllerContext { HttpContext = context } };

        Assert.IsType<NotFoundResult>(await controller.GetById(licenseId));
        licenses.Verify(service => service.GetLicenseModelById(It.IsAny<Guid>()), Times.Never);
        units.Setup(service => service.GetStructureUnitsGuid(It.IsAny<Guid>(), It.IsAny<string[]>())).ReturnsAsync(new[] { unitId });
        licenses.Setup(service => service.GetLicenseModelById(licenseId)).ReturnsAsync(new LicenseModel { LicenseId = licenseId });
        Assert.IsType<OkObjectResult>(await controller.GetById(licenseId));
    }

    private sealed class Fixture
    {
        public readonly Guid UnitId;
        public readonly Guid RequestId;
        public readonly Guid DocumentId;
        public readonly IDbContextFactory<MainDbContext> Factory;
        public readonly LicenseRequestService Service;

        public Fixture()
        {
            var options = new DbContextOptionsBuilder<MainDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            var factory = new Mock<IDbContextFactory<MainDbContext>>();
            factory.Setup(item => item.CreateDbContext()).Returns(() => new MainDbContext(options));
            Factory = factory.Object;
            using var context = Factory.CreateDbContext();
            var unit = new StructureUnit { Id = 1 };
            var user = new User { Id = Guid.NewGuid(), UserName = "alice" };
            var role = new CustomRole { Name = "User" };
            var machine = new Machine { Id = 1, Company = unit, CurrentLinkedStructureUnit = unit };
            var software = new Software { Id = 1 };
            var request = new LicenseRequest { Id = 1, User = user, Machine = machine, Software = software, RequestText = "Original", CurrentStatus = LicenseRequestStatus.New };
            var document = new LicenseRequestDocument { Id = 1, LicenseRequest = request, Name = "test.txt", Content = Array.Empty<byte>() };
            context.AddRange(unit, user, role, machine, software, request, document, new StructureUnitUserRole { Id = 1, User = user, Role = role, StructureUnit = unit });
            context.SaveChanges();
            UnitId = unit.UniqueId;
            RequestId = request.UniqueId;
            DocumentId = document.UniqueId;
            Service = new LicenseRequestService(Mock.Of<ILogger<LicenseRequestService>>(), null!, Factory);
        }
    }
}