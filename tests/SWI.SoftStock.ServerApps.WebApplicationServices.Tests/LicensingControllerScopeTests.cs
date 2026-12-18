using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseMachine;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseMachine;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.WebApi.Controllers.Management;

namespace SWI.SoftStock.WebApi.Tests;

public class LicensingControllerScopeTests
{
    [Fact]
    public async Task SingleMachineLicenseActions_RejectOutOfScopeMachineOrLicense()
    {
        var userId = Guid.NewGuid();
        var licenseId = Guid.NewGuid();
        var machineId = Guid.NewGuid();
        var units = new Mock<IStructureUnitService>();
        units.Setup(service => service.GetStructureUnitsGuid(userId, It.IsAny<string[]>())).ReturnsAsync(Array.Empty<Guid>());
        var licensing = new Mock<ILicensingService>();
        licensing.Setup(service => service.CanManageLicenseMachine(machineId, licenseId, It.IsAny<IEnumerable<Guid>>())).ReturnsAsync(false);
        var controller = new LicensingController(Mock.Of<ILogger<LicensingController>>(), units.Object, licensing.Object, Mock.Of<ILicenseService>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
                }
            }
        };

        Assert.IsType<NotFoundResult>(await controller.LicenseMachine(licenseId, machineId));
        Assert.IsType<NotFoundResult>(await controller.UnLicenseMachine(licenseId, machineId));
        licensing.Verify(service => service.LicenseMachine(It.IsAny<LicenseMachineRequest>()), Times.Never);
        licensing.Verify(service => service.UnLicenseMachine(It.IsAny<UnLicenseMachineRequest>()), Times.Never);
    }
}
