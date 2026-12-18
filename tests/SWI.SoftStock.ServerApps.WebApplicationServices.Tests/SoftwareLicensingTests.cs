using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SWI.SoftStock.ServerApps.DataModel2;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseSoftware;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseSoftware;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetAvailableLicensesBySoftwareId;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.GetAvailableLicensesByMachineId;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.Add;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetStructureUnitId;
using SWI.SoftStock.ServerApps.WebApplicationModel.Common;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationContracts.Statuses;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.WebApi.Controllers.Management;

namespace SWI.SoftStock.WebApi.Tests;

public class SoftwareLicensingTests
{
    [Fact]
    public async Task LicenseSoftware_RequiresAccessToMachineAndLicenseUnits()
    {
        var fixture = new Fixture();
        var request = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = new[] { fixture.MachineUnitId } };

        Assert.Equal(LicenseSoftwareStatus.Forbidden, (await fixture.Service.LicenseSoftware(request)).Status);
        request.SuIds = new[] { fixture.LicenseUnitId };
        Assert.Equal(LicenseSoftwareStatus.Forbidden, (await fixture.Service.LicenseSoftware(request)).Status);
        request.SuIds = new[] { fixture.MachineUnitId, fixture.LicenseUnitId };
        Assert.Equal(LicenseSoftwareStatus.Success, (await fixture.Service.LicenseSoftware(request)).Status);
    }

    [Fact]
    public async Task UnLicenseSoftware_DoesNotRemoveLicensesOutsideManagerScope()
    {
        var fixture = new Fixture();
        var allowed = new[] { fixture.MachineUnitId, fixture.LicenseUnitId };
        var link = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = allowed };
        Assert.Equal(LicenseSoftwareStatus.Success, (await fixture.Service.LicenseSoftware(link)).Status);
        var unlink = new UnLicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, SuIds = new[] { fixture.MachineUnitId } };

        Assert.Equal(UnLicenseSoftwareStatus.Forbidden, (await fixture.Service.UnLicenseSoftware(unlink)).Status);
        unlink.SuIds = allowed;
        Assert.Equal(UnLicenseSoftwareStatus.Success, (await fixture.Service.UnLicenseSoftware(unlink)).Status);
        Assert.Equal(UnLicenseSoftwareStatus.SoftwareIsNotLinked, (await fixture.Service.UnLicenseSoftware(unlink)).Status);
    }

    [Fact]
    public async Task AvailableLicenses_OnlyIncludesManagedUnits()
    {
        var fixture = new Fixture();
        var request = new GetAvailableLicensesBySoftwareIdRequest
        {
            SoftwareId = fixture.SoftwareId,
            SuGuids = new[] { fixture.MachineUnitId },
            Paging = new SWI.SoftStock.ServerApps.WebApplicationModel.Common.PagingModel { PageSize = 10 },
            Ordering = new OrderModel { Sort = "Name", Order = "asc" }
        };

        Assert.Empty((await fixture.LicenseService.GetAvailableLicensesBySoftwareId(request)).Model.Items);
        request.SuGuids = new[] { fixture.LicenseUnitId };
        var response = await fixture.LicenseService.GetAvailableLicensesBySoftwareId(request);
        Assert.Equal(fixture.LicenseId, Assert.Single(response.Model.Items).LicenseId);
        request.SoftwareId = Guid.NewGuid();
        Assert.Equal(GetAvailableLicensesBySoftwareIdStatus.SoftwareNotFound, (await fixture.LicenseService.GetAvailableLicensesBySoftwareId(request)).Status);
    }

    [Fact]
    public async Task AvailableMachineLicenses_RejectsMachineOutsideManagedUnits()
    {
        var fixture = new Fixture();
        var request = new GetAvailableLicensesByMachineIdRequest
        {
            MachineId = fixture.MachineId,
            SuIds = new[] { fixture.LicenseUnitId },
            Paging = new SWI.SoftStock.ServerApps.WebApplicationModel.Common.PagingModel { PageSize = 10 },
            Ordering = new OrderModel { Sort = "Name", Order = "asc" }
        };

        var response = await fixture.Service.GetAvailableLicensesByMachineIdAsync(request);

        Assert.Equal(SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.GetAvailableLicensesByMachineId.GetAvailableLicensesByMachineIdStatus.NotFound, response.Status);
    }

    [Fact]
    public async Task LicenseSoftware_RejectsExpiredLicense()
    {
        var fixture = new Fixture();
        using (var context = fixture.Factory.CreateDbContext())
        {
            var license = await context.Set<License>().SingleAsync(item => item.UniqueId == fixture.LicenseId);
            license.ExpirationDate = DateTime.UtcNow.AddMinutes(-1);
            await context.SaveChangesAsync(CancellationToken.None);
        }

        var request = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = new[] { fixture.MachineUnitId, fixture.LicenseUnitId } };
        Assert.Equal(LicenseSoftwareStatus.LicenseInactive, (await fixture.Service.LicenseSoftware(request)).Status);
    }

    [Fact]
    public async Task LicenseSoftware_CountsSeatsPerMachine()
    {
        var fixture = new Fixture();
        var units = new[] { fixture.MachineUnitId, fixture.LicenseUnitId };
        var first = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = units };
        Assert.Equal(LicenseSoftwareStatus.Success, (await fixture.Service.LicenseSoftware(first)).Status);
        Guid secondSoftwareId;
        Guid secondMachineId;
        using (var context = fixture.Factory.CreateDbContext())
        {
            var license = await context.Set<License>().SingleAsync(item => item.UniqueId == fixture.LicenseId);
            license.Count = 1;
            var software = new Software { Id = 2 };
            var machine = new Machine { Id = 2, CurrentLinkedStructureUnitId = 1, CompanyId = 1 };
            context.AddRange(software, machine,
                new MachineSoftware { Id = 2, MachineId = 1, Software = software },
                new MachineSoftware { Id = 3, Machine = machine, SoftwareId = 1 },
                new LicenseSoftware { Id = 2, License = license, Software = software });
            await context.SaveChangesAsync(CancellationToken.None);
            secondSoftwareId = software.UniqueId;
            secondMachineId = machine.UniqueId;
        }

        var sameMachine = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = secondSoftwareId, LicenseId = fixture.LicenseId, SuIds = units };
        var anotherMachine = new LicenseSoftwareRequest { MachineId = secondMachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = units };
        Assert.Equal(LicenseSoftwareStatus.Success, (await fixture.Service.LicenseSoftware(sameMachine)).Status);
        Assert.Equal(LicenseSoftwareStatus.LicenseCountExceeded, (await fixture.Service.LicenseSoftware(anotherMachine)).Status);
    }

    [Fact]
    public async Task UpdateLicense_RejectsFewerSeatsThanUsed()
    {
        var fixture = new Fixture();
        var link = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = new[] { fixture.MachineUnitId, fixture.LicenseUnitId } };
        Assert.Equal(LicenseSoftwareStatus.Success, (await fixture.Service.LicenseSoftware(link)).Status);
        var model = fixture.EditModel();
        model.Count = 0;
        Assert.Equal(LicenseUpdateStatus.CountBelowUsage, await fixture.LicenseService.UpdateAsync(model));
    }

    [Fact]
    public async Task UpdateLicense_RejectsMissingSoftware()
    {
        var fixture = new Fixture();
        var model = fixture.EditModel();
        model.LinkedSoftwares = new[] { new SoftwareModel { SoftwareId = Guid.NewGuid() } };
        Assert.Equal(LicenseUpdateStatus.InvalidSoftware, await fixture.LicenseService.UpdateAsync(model));
    }

    [Fact]
    public async Task CreateLicense_RejectsMissingSoftware()
    {
        var fixture = new Fixture();
        var model = fixture.EditModel();
        model.LicenseId = null;
        model.LinkedSoftwares = new[] { new SoftwareModel { SoftwareId = Guid.NewGuid() } };
        Assert.Equal(LicenseCreationStatus.InvalidSoftware, (await fixture.LicenseService.AddAsync(model)).Status);
    }

    [Fact]
    public async Task CreateLicense_AttachesUploadedDocumentAndAlert()
    {
        var fixture = new Fixture();
        var uploadId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var subscriberId = Guid.NewGuid();
        using (var context = fixture.Factory.CreateDbContext())
        {
            context.AddRange(
                new UploadedDocument { Id = uploadId, OwnerUserId = ownerId, StructureUnitUniqueId = fixture.LicenseUnitId, Name = "terms.pdf", Content = new byte[] { 4, 5 } },
                new User { Id = subscriberId, UserName = "subscriber" });
            await context.SaveChangesAsync(CancellationToken.None);
        }
        var model = fixture.EditModel();
        model.LicenseId = null;
        model.Documents = new[] { new DocumentModelEx { UploadId = uploadId, HcLocation = "Archive" } };
        model.Alerts = new[] { new AlertModelEx { AlertDateTime = DateTime.UtcNow.AddDays(1), AlertText = "Renew", AlertUsersId = new[] { subscriberId.ToString() } } };

        var response = await fixture.LicenseService.AddAsync(model);

        Assert.Equal(LicenseCreationStatus.Success, response.Status);
        using var check = fixture.Factory.CreateDbContext();
        var document = await check.Set<Document>().SingleAsync();
        Assert.Equal("terms.pdf", document.Name);
        Assert.Equal("Archive", document.HcLocation);
        Assert.Equal(new byte[] { 4, 5 }, document.Content);
        Assert.Equal("Renew", (await check.Set<LicenseAlert>().SingleAsync()).Text);
        Assert.Equal(subscriberId, (await check.Set<LicenseAlertUser>().SingleAsync()).UserUserId);
        Assert.Empty(await check.Set<UploadedDocument>().ToArrayAsync());
    }

    [Fact]
    public async Task UpdateLicense_AddsUploadedDocumentAndAlert()
    {
        var fixture = new Fixture();
        var uploadId = Guid.NewGuid();
        var subscriberId = Guid.NewGuid();
        var alertId = Guid.NewGuid();
        using (var context = fixture.Factory.CreateDbContext())
        {
            context.AddRange(
                new UploadedDocument { Id = uploadId, OwnerUserId = Guid.NewGuid(), StructureUnitUniqueId = fixture.LicenseUnitId, Name = "terms.pdf", Content = new byte[] { 8, 9 } },
                new User { Id = subscriberId, UserName = "subscriber" });
            await context.SaveChangesAsync(CancellationToken.None);
        }
        var model = fixture.EditModel();
        model.Documents = new[] { new DocumentModelEx { UploadId = uploadId, HcLocation = "Cabinet" } };
        model.Alerts = new[] { new AlertModelEx { Id = alertId, AlertDateTime = DateTime.UtcNow.AddDays(2), AlertText = "Renew soon", AlertUsersId = new[] { subscriberId.ToString() } } };

        Assert.Equal(LicenseUpdateStatus.Success, await fixture.LicenseService.UpdateAsync(model));
        using var check = fixture.Factory.CreateDbContext();
        Assert.Equal("terms.pdf", (await check.Set<Document>().SingleAsync()).Name);
        Assert.Equal("Renew soon", (await check.Set<LicenseAlert>().SingleAsync()).Text);
        Assert.Equal(subscriberId, (await check.Set<LicenseAlertUser>().SingleAsync()).UserUserId);
        Assert.Empty(await check.Set<UploadedDocument>().ToArrayAsync());
    }

    [Fact]
    public async Task UploadedDocuments_AreBoundToOwnerAndStructureUnit()
    {
        var fixture = new Fixture();
        var uploadId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        using (var context = fixture.Factory.CreateDbContext())
        {
            context.Add(new UploadedDocument { Id = uploadId, OwnerUserId = ownerId, StructureUnitUniqueId = fixture.LicenseUnitId, Name = "terms.pdf", Content = new byte[] { 1 } });
            await context.SaveChangesAsync(CancellationToken.None);
        }

        Assert.True(await fixture.LicenseService.CanAttachUploadedDocuments(new[] { uploadId }, ownerId, fixture.LicenseUnitId));
        Assert.False(await fixture.LicenseService.CanAttachUploadedDocuments(new[] { uploadId }, Guid.NewGuid(), fixture.LicenseUnitId));
        Assert.False(await fixture.LicenseService.CanAttachUploadedDocuments(new[] { uploadId }, ownerId, fixture.MachineUnitId));
    }

    [Fact]
    public async Task LicenseDocument_RequiresAccessToLicenseUnit()
    {
        var fixture = new Fixture();
        Guid documentId;
        using (var context = fixture.Factory.CreateDbContext())
        {
            var document = new Document { LicenseId = 1, Name = "contract.txt", Content = new byte[] { 1 } };
            context.Add(document);
            await context.SaveChangesAsync(CancellationToken.None);
            documentId = document.UniqueId;
        }
        Assert.False(await fixture.LicenseService.CanManageDocument(documentId, new[] { fixture.MachineUnitId }));
        Assert.True(await fixture.LicenseService.CanManageDocument(documentId, new[] { fixture.LicenseUnitId }));
    }

    [Fact]
    public async Task LicenseUnitLookup_DoesNotRequireLazyLoading()
    {
        var fixture = new Fixture();
        var result = await fixture.LicenseService.GetStructureUnitId(new GetStructureUnitIdRequest { LicenseId = fixture.LicenseId });
        Assert.Equal(fixture.LicenseUnitId, result.StructureUnitId);
    }

    [Fact]
    public async Task LegacyLicenseMachineMutation_RequiresAccessToMachineAndLicenseUnits()
    {
        var fixture = new Fixture();
        Assert.True(await fixture.Service.CanManageLicenseMachine(fixture.MachineId, fixture.LicenseId, new[] { fixture.MachineUnitId, fixture.LicenseUnitId }));
        Assert.False(await fixture.Service.CanManageLicenseMachine(fixture.MachineId, fixture.LicenseId, new[] { fixture.MachineUnitId }));
        Assert.False(await fixture.Service.CanManageLicenseMachine(fixture.MachineId, fixture.LicenseId, new[] { fixture.LicenseUnitId }));
    }

    [Fact]
    public async Task UpdateLicense_RejectsRemovingSoftwareWithActiveInstallations()
    {
        var fixture = new Fixture();
        var link = new LicenseSoftwareRequest { MachineId = fixture.MachineId, SoftwareId = fixture.SoftwareId, LicenseId = fixture.LicenseId, SuIds = new[] { fixture.MachineUnitId, fixture.LicenseUnitId } };
        Assert.Equal(LicenseSoftwareStatus.Success, (await fixture.Service.LicenseSoftware(link)).Status);
        Guid replacementId;
        using (var context = fixture.Factory.CreateDbContext())
        {
            var replacement = new Software { Id = 2 };
            context.Add(replacement);
            await context.SaveChangesAsync(CancellationToken.None);
            replacementId = replacement.UniqueId;
        }
        var model = fixture.EditModel();
        model.LinkedSoftwares = new[] { new SoftwareModel { SoftwareId = replacementId } };
        Assert.Equal(LicenseUpdateStatus.LinkedToRemovedSoftware, await fixture.LicenseService.UpdateAsync(model));
    }

    [Fact]
    public async Task UpdateLicense_PreservesExistingDocumentsAndAlerts()
    {
        var fixture = new Fixture();
        var userId = Guid.NewGuid();
        var alertDate = DateTime.UtcNow.AddDays(1);
        Guid documentId;
        Guid alertId;
        using (var context = fixture.Factory.CreateDbContext())
        {
            var user = new User { Id = userId, UserName = "alice" };
            var document = new Document { LicenseId = 1, Name = "contract.txt", HcLocation = "Office", Content = new byte[] { 1, 2 } };
            var alert = new LicenseAlert { LicenseId = 1, AlertDate = alertDate, Text = "Renew", Assignees = new[] { new LicenseAlertUser { User = user } } };
            context.AddRange(user, document, alert);
            await context.SaveChangesAsync(CancellationToken.None);
            documentId = document.UniqueId;
            alertId = alert.UniqueId;
        }
        var model = fixture.EditModel();
        model.Name = "Updated license";
        model.Documents = new[] { new DocumentModelEx { Id = documentId, Name = "contract.txt", HcLocation = "Office" } };
        model.Alerts = new[] { new AlertModelEx { Id = alertId, AlertDateTime = alertDate, AlertText = "Renew", AlertUsersId = new[] { userId.ToString() } } };

        Assert.Equal(LicenseUpdateStatus.Success, await fixture.LicenseService.UpdateAsync(model));
        using var check = fixture.Factory.CreateDbContext();
        Assert.Equal(new byte[] { 1, 2 }, (await check.Set<Document>().SingleAsync()).Content);
        Assert.Equal(userId, (await check.Set<LicenseAlertUser>().SingleAsync()).UserUserId);
    }

    [Fact]
    public async Task LicensingController_PropagatesForbiddenStatus()
    {
        var units = new Mock<IStructureUnitService>();
        units.Setup(service => service.GetStructureUnitsGuid(It.IsAny<Guid>(), It.IsAny<string[]>())).ReturnsAsync(Array.Empty<Guid>());
        var licensing = new Mock<ILicensingService>();
        licensing.Setup(service => service.LicenseSoftware(It.IsAny<LicenseSoftwareRequest>())).ReturnsAsync(new LicenseSoftwareResponse { Status = LicenseSoftwareStatus.Forbidden });
        licensing.Setup(service => service.UnLicenseSoftware(It.IsAny<UnLicenseSoftwareRequest>())).ReturnsAsync(new UnLicenseSoftwareResponse { Status = UnLicenseSoftwareStatus.Forbidden });
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "test")) };
        var controller = new LicensingController(Mock.Of<ILogger<LicensingController>>(), units.Object, licensing.Object, Mock.Of<ILicenseService>()) { ControllerContext = new ControllerContext { HttpContext = context } };

        Assert.IsType<ForbidResult>(await controller.LicenseSoftware(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));
        Assert.IsType<ForbidResult>(await controller.UnLicenseSoftware(Guid.NewGuid(), Guid.NewGuid()));
    }

    private sealed class Fixture
    {
        public readonly Guid MachineUnitId;
        public readonly Guid LicenseUnitId;
        public readonly Guid MachineId;
        public readonly Guid SoftwareId;
        public readonly Guid LicenseId;
        public readonly LicensingService Service;
        public readonly LicenseService LicenseService;
        public readonly IDbContextFactory<MainDbContext> Factory;

        public Fixture()
        {
            var options = new DbContextOptionsBuilder<MainDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            var factory = new Mock<IDbContextFactory<MainDbContext>>();
            factory.Setup(item => item.CreateDbContext()).Returns(() => new MainDbContext(options));
            Factory = factory.Object;
            using var context = new MainDbContext(options);
            var machineUnit = new StructureUnit { Id = 1 };
            var licenseUnit = new StructureUnit { Id = 2 };
            var machine = new Machine { Id = 1, CurrentLinkedStructureUnit = machineUnit, Company = machineUnit };
            var software = new Software { Id = 1 };
            var license = new License { Id = 1, Name = "Test license", StructureUnit = licenseUnit, Count = 10, BeginDate = DateTime.UtcNow.AddDays(-1), ExpirationDate = DateTime.UtcNow.AddDays(1) };
            context.AddRange(machineUnit, licenseUnit, machine, software, license,
                new MachineSoftware { Id = 1, Machine = machine, Software = software },
                new LicenseSoftware { Id = 1, License = license, Software = software });
            context.SaveChanges();
            MachineUnitId = machineUnit.UniqueId;
            LicenseUnitId = licenseUnit.UniqueId;
            MachineId = machine.UniqueId;
            SoftwareId = software.UniqueId;
            LicenseId = license.UniqueId;
            Service = new LicensingService(factory.Object);
            LicenseService = new LicenseService(Mock.Of<ILogger<LicenseService>>(), factory.Object);
        }

        public LicenseModelEx EditModel() => new()
        {
            LicenseId = LicenseId,
            StructureUnitId = LicenseUnitId,
            Name = "Test license",
            LicenseTypeId = 1,
            Count = 10,
            BeginDate = DateTime.UtcNow.AddDays(-1),
            ExpirationDate = DateTime.UtcNow.AddDays(1),
            LinkedSoftwares = new[] { new SoftwareModel { SoftwareId = SoftwareId } },
            Documents = Array.Empty<DocumentModelEx>(),
            Alerts = Array.Empty<AlertModelEx>()
        };
    }
}