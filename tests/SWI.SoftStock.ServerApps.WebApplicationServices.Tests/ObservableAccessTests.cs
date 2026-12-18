using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SWI.SoftStock.ServerApps.DataModel2;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.MachineService.GetByObservableId;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationContracts.ObservableService.Add;
using SWI.SoftStock.ServerApps.WebApplicationContracts.Statuses;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.WebApi.Controllers.Management;

namespace SWI.SoftStock.WebApi.Tests;

public class ObservableAccessTests
{
    [Fact]
    public async Task ObservableAndMachineAccess_IsLimitedToOwningCompany()
    {
        var options = new DbContextOptionsBuilder<MainDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var factory = new Mock<IDbContextFactory<MainDbContext>>();
        factory.Setup(item => item.CreateDbContext()).Returns(() => new MainDbContext(options));
        var company = new StructureUnit { Id = 1, Name = "Company" };
        var otherCompany = new StructureUnit { Id = 2, Name = "Other" };
        var software = new Software { Id = 1, Name = "Product" };
        var machine = new Machine { Id = 1, Company = company, CurrentLinkedStructureUnit = company };
        var observable = new Observable { Id = 1, Company = company, Software = software, ProcessName = "product.exe" };
        using (var context = new MainDbContext(options))
        {
            context.AddRange(company, otherCompany, software, machine, observable);
            await context.SaveChangesAsync(CancellationToken.None);
        }

        var service = new ObservableService(factory.Object);

        Assert.True(await service.CanManageObservable(observable.UniqueId, company.UniqueId));
        Assert.False(await service.CanManageObservable(observable.UniqueId, otherCompany.UniqueId));
        Assert.True(await service.CanManageMachine(machine.UniqueId, company.UniqueId));
        Assert.False(await service.CanManageMachine(machine.UniqueId, otherCompany.UniqueId));
    }

    [Fact]
    public async Task Controller_RejectsObservableAndMachineIdsOutsideCompany()
    {
        var userId = Guid.NewGuid();
        var companyId = Guid.NewGuid();
        var observableId = Guid.NewGuid();
        var machineId = Guid.NewGuid();
        var users = new Mock<IUserService>();
        users.Setup(service => service.GetCompanyId(userId)).Returns(companyId);
        var observables = new Mock<IObservableService>();
        observables.Setup(service => service.CanManageObservable(observableId, companyId)).ReturnsAsync(false);
        var machines = new Mock<IMachineService>();
        var structureUnits = new Mock<IStructureUnitService>();
        var controller = new ObservableController(
            Mock.Of<ILogger<ObservableController>>(),
            users.Object,
            observables.Object,
            machines.Object,
            structureUnits.Object,
            Mock.Of<ISoftwareService>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
                }
            }
        };

        Assert.IsType<NotFoundResult>(await controller.GetById(observableId));
        Assert.IsType<NotFoundResult>(await controller.Machines(observableId, new PagingModel(), new OrderingModel()));
        Assert.IsType<NotFoundResult>(await controller.Delete(observableId));
        Assert.IsType<NotFoundResult>(await controller.Append(observableId, machineId));
        observables.Verify(service => service.GetObservableModelById(It.IsAny<Guid>()), Times.Never);
        observables.Verify(service => service.Delete(It.IsAny<Guid>()), Times.Never);
        observables.Verify(service => service.Append(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
        machines.Verify(service => service.GetByObservableId(It.IsAny<GetByObservableIdRequest>()), Times.Never);
    }

    [Fact]
    public async Task AvailableMachinePicker_RequiresManagerAccessToUnit()
    {
        var userId = Guid.NewGuid();
        var companyId = Guid.NewGuid();
        var observableId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var users = new Mock<IUserService>();
        users.Setup(service => service.GetCompanyId(userId)).Returns(companyId);
        var observables = new Mock<IObservableService>();
        observables.Setup(service => service.CanManageObservable(observableId, companyId)).ReturnsAsync(true);
        var machines = new Mock<IMachineService>();
        var structureUnits = new Mock<IStructureUnitService>();
        structureUnits.Setup(service => service.GetStructureUnitsGuid(userId, It.IsAny<string[]>())).ReturnsAsync(Array.Empty<Guid>());
        var controller = new ObservableController(
            Mock.Of<ILogger<ObservableController>>(),
            users.Object,
            observables.Object,
            machines.Object,
            structureUnits.Object,
            Mock.Of<ISoftwareService>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
                }
            }
        };

        Assert.IsType<ForbidResult>(await controller.AvailableMachines(observableId, unitId, new PagingModel(), new OrderingModel()));
        machines.Verify(service => service.GetByStructureUnitIdAsync(It.IsAny<SWI.SoftStock.ServerApps.WebApplicationContracts.MachineService.GetByStructureUnitId.GetByStructureUnitIdRequest>()), Times.Never);
    }

    [Fact]
    public async Task Create_RejectsSoftwareInstalledOnlyInAnotherCompany()
    {
        var options = new DbContextOptionsBuilder<MainDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var factory = new Mock<IDbContextFactory<MainDbContext>>();
        factory.Setup(item => item.CreateDbContext()).Returns(() => new MainDbContext(options));
        var company = new StructureUnit { Id = 1, Name = "Company" };
        var otherCompany = new StructureUnit { Id = 2, Name = "Other" };
        var software = new Software { Id = 1, Name = "Other company's product" };
        var foreignMachine = new Machine { Id = 1, Company = otherCompany, CurrentLinkedStructureUnit = otherCompany };
        using (var context = new MainDbContext(options))
        {
            context.AddRange(company, otherCompany, software, foreignMachine,
                new MachineSoftware { Id = 1, Machine = foreignMachine, Software = software });
            await context.SaveChangesAsync(CancellationToken.None);
        }

        var service = new ObservableService(factory.Object);
        var response = await service.Add(new ObservableModelEx { ProcessName = "product.exe", SoftwareId = software.UniqueId }, company.UniqueId, Guid.NewGuid());

        Assert.Equal(ObservableCreationStatus.SoftwareNotFound, response.Status);
    }
}