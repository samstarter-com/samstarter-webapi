using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.DocumentService;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.WebApi.Controllers.Personal;

namespace SWI.SoftStock.WebApi.Tests;

public class PersonalLicenseRequestAccessTests
{
    [Fact]
    public async Task RequestEndpoints_RejectRecordsAndDocumentsOwnedByAnotherUser()
    {
        var userId = Guid.NewGuid();
        var requestId = Guid.NewGuid();
        var documentId = Guid.NewGuid();
        var service = new Mock<IPersonalLicenseRequestService>();
        service.Setup(item => item.CanAccessRequest(requestId, userId)).ReturnsAsync(false);
        service.Setup(item => item.CanAccessDocument(documentId, userId)).ReturnsAsync(false);
        var controller = new PersonalLicenseRequestController(Mock.Of<ILogger<PersonalLicenseRequestController>>(), service.Object, Mock.Of<IDocumentService>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "test"))
                }
            }
        };

        Assert.IsType<NotFoundResult>(await controller.LicenseRequest(requestId));
        Assert.IsType<NotFoundResult>(await controller.Received(requestId));
        Assert.IsType<NotFoundResult>(await controller.Answer(new PersonalLicenseRequestAnswerModel { LicenseRequestId = requestId }));
        Assert.IsType<NotFoundResult>(await controller.Download(documentId));
        service.Verify(item => item.GetLicenseRequestModelByIdAsync(It.IsAny<Guid>()), Times.Never);
        service.Verify(item => item.ReceivedAsync(It.IsAny<Guid>()), Times.Never);
        service.Verify(item => item.Answer(It.IsAny<PersonalLicenseRequestAnswerModel>()), Times.Never);
        service.Verify(item => item.GetDocumentById(It.IsAny<Guid>()), Times.Never);
    }
}