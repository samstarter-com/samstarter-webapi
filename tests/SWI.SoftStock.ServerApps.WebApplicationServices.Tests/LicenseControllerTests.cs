using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.DocumentService;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetStructureUnitId;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetLicenseUsage;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetLicenseUsageList;
using SWI.SoftStock.ServerApps.WebApplicationContracts.Statuses;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.WebApi.Controllers.Management;

namespace SWI.SoftStock.WebApi.Tests;

public class LicenseControllerTests
{
    [Fact]
    public async Task LicenseActions_RejectUnitsOutsideManagerScope()
    {
        var fixture = new Fixture();
        fixture.AllowedUnits = Array.Empty<Guid>();
        Assert.IsType<ForbidResult>(await fixture.Controller.Licenses(fixture.UnitId.ToString(), new PagingModel(), new OrderingModel()));
        Assert.IsType<NotFoundResult>(await fixture.Controller.GetDetailById(fixture.LicenseId));
        Assert.IsType<NotFoundResult>(await fixture.Controller.Delete(fixture.LicenseId, fixture.UnitId));
        Assert.IsType<NotFoundResult>(await fixture.Controller.ChangeStructureUnit(fixture.LicenseId, Guid.NewGuid()));
        Assert.IsType<ForbidResult>(await fixture.Controller.AddAsync(fixture.Model));
        Assert.IsType<NotFoundResult>(await fixture.Controller.UpdateAsync(fixture.Model));
        Assert.IsType<NotFoundResult>(await fixture.Controller.Download(Guid.NewGuid()));
        fixture.Licenses.Verify(service => service.UpdateAsync(It.IsAny<LicenseModelEx>()), Times.Never);
        fixture.Licenses.Verify(service => service.DeleteById(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Update_RequiresCompleteCollectionsAndReportsServiceConflicts()
    {
        var fixture = new Fixture();
        fixture.Model.Documents = null!;
        Assert.IsType<BadRequestObjectResult>(await fixture.Controller.UpdateAsync(fixture.Model));
        fixture.Licenses.Verify(service => service.UpdateAsync(It.IsAny<LicenseModelEx>()), Times.Never);

        fixture.Model.Documents = Array.Empty<DocumentModelEx>();
        fixture.Licenses.Setup(service => service.UpdateAsync(It.IsAny<LicenseModelEx>())).ReturnsAsync(LicenseUpdateStatus.LinkedToRemovedSoftware);
        Assert.IsType<ConflictObjectResult>(await fixture.Controller.UpdateAsync(fixture.Model));
    }

    [Fact]
    public async Task Move_RequiresAccessToDestination()
    {
        var fixture = new Fixture();
        Assert.IsType<ForbidResult>(await fixture.Controller.ChangeStructureUnit(fixture.LicenseId, Guid.NewGuid()));
        fixture.Licenses.Verify(service => service.LinkToStructureUnitAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Create_RejectsUploadsOutsideOwnerOrUnitScope()
    {
        var fixture = new Fixture();
        fixture.Model.Documents = new[] { new DocumentModelEx { UploadId = Guid.NewGuid() } };
        fixture.Licenses.Setup(service => service.CanAttachUploadedDocuments(It.IsAny<IEnumerable<Guid>>(), It.IsAny<Guid>(), fixture.UnitId)).ReturnsAsync(false);

        Assert.IsType<BadRequestObjectResult>(await fixture.Controller.AddAsync(fixture.Model));
        fixture.Licenses.Verify(service => service.AddAsync(It.IsAny<LicenseModelEx>()), Times.Never);
    }

    [Fact]
    public async Task Create_RejectsAlertSubscribersOutsideManagerScope()
    {
        var fixture = new Fixture();
        fixture.Model.Alerts = new[] { new AlertModelEx { AlertDateTime = DateTime.UtcNow.AddDays(1), AlertUsersId = new[] { Guid.NewGuid().ToString() } } };
        fixture.Users.Setup(service => service.AreUserIdsInStructureUnitsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<IEnumerable<Guid>>())).ReturnsAsync(false);

        Assert.IsType<BadRequestObjectResult>(await fixture.Controller.AddAsync(fixture.Model));
        fixture.Licenses.Verify(service => service.AddAsync(It.IsAny<LicenseModelEx>()), Times.Never);
    }

    [Fact]
    public async Task AlertUserSearch_RequiresManagedStructureUnit()
    {
        var fixture = new Fixture { AllowedUnits = Array.Empty<Guid>() };
        Assert.IsType<ForbidResult>(await fixture.Controller.AlertUsers(fixture.UnitId));
        fixture.Users.Verify(service => service.GetManagementAutocompleteAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LicenseUsage_RequiresManagerScope()
    {
        var fixture = new Fixture { AllowedUnits = Array.Empty<Guid>() };

        Assert.IsType<NotFoundResult>(await fixture.Controller.LicenseUsage(
            fixture.LicenseId,
            new GetLicenseUsageRequest(),
            new PagingModel(),
            new OrderingModel()));
        fixture.Licenses.Verify(service => service.GetLicenseUsageList(It.IsAny<GetLicenseUsageListRequest>()), Times.Never);
        fixture.Licenses.Verify(service => service.GetLicenseUsage(It.IsAny<GetLicenseUsageRequest>()), Times.Never);
    }

    private sealed class Fixture
    {
        public readonly Guid UnitId = Guid.NewGuid();
        public readonly Guid LicenseId = Guid.NewGuid();
        public readonly Mock<ILicenseService> Licenses = new();
        public readonly Mock<IUserService> Users = new();
        public readonly LicenseController Controller;
        public readonly LicenseModelEx Model;
        public Guid[] AllowedUnits;

        public Fixture()
        {
            AllowedUnits = new[] { UnitId };
            var units = new Mock<IStructureUnitService>();
            units.Setup(service => service.GetStructureUnitsGuid(It.IsAny<Guid>(), It.IsAny<string[]>())).ReturnsAsync(() => AllowedUnits);
            Licenses.Setup(service => service.CanAttachUploadedDocuments(It.IsAny<IEnumerable<Guid>>(), It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync(true);
            Users.Setup(service => service.AreUserIdsInStructureUnitsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<IEnumerable<Guid>>())).ReturnsAsync(true);
            Licenses.Setup(service => service.GetStructureUnitId(It.IsAny<GetStructureUnitIdRequest>()))
                .ReturnsAsync(new GetStructureUnitIdResponse { Status = GetStructureUnitIdStatus.Success, StructureUnitId = UnitId });
            var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "test")) };
            Controller = new LicenseController(Mock.Of<ILogger<LicenseController>>(), Licenses.Object, units.Object, Mock.Of<ILicensingService>(), Mock.Of<ILicenseRequestService>(), Mock.Of<IDocumentService>(), Users.Object) { ControllerContext = new ControllerContext { HttpContext = context } };
            Model = new LicenseModelEx { LicenseId = LicenseId, StructureUnitId = UnitId, Name = "License", LicenseTypeId = 1, Count = 1, BeginDate = DateTime.UtcNow, ExpirationDate = DateTime.UtcNow.AddDays(1), LinkedSoftwares = new[] { new SoftwareModel { SoftwareId = Guid.NewGuid() } }, Documents = Array.Empty<DocumentModelEx>(), Alerts = Array.Empty<AlertModelEx>() };
        }
    }
}