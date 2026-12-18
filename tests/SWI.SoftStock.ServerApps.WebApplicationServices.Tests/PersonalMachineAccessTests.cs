using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.MachineService.GetByObservableId;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.WebApi.Controllers.Personal;

namespace SWI.SoftStock.WebApi.Tests;

public class PersonalMachineAccessTests
{
    [Fact]
    public async Task PersonalSoftware_RejectsMachinesOwnedByAnotherUser()
    {
        var userId = Guid.NewGuid();
        var machineId = Guid.NewGuid();
        var machines = new Mock<IPersonalMachineService>();
        machines.Setup(service => service.CanAccessMachine(userId, machineId)).ReturnsAsync(false);
        var software = new Mock<ISoftwareService>();
        var controller = new PersonalController(Mock.Of<IUserService>(), machines.Object, software.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
                }
            }
        };

        Assert.IsType<NotFoundResult>(await controller.Softwares(machineId.ToString(), new PagingModel(), new OrderingModel(), 7));
        software.Verify(service => service.GetByMachineId(It.IsAny<SWI.SoftStock.ServerApps.WebApplicationContracts.SoftwareService.GetSoftwaresByMachineId.GetSoftwaresByMachineIdRequest>()), Times.Never);
    }
}