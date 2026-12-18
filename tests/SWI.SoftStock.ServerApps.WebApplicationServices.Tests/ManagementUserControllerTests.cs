using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.StructureUnitService.GetStructureUnitModels;
using SWI.SoftStock.ServerApps.WebApplicationContracts.UserService.GetByStructureUnitId;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationModel.Collections;
using SWI.SoftStock.WebApi.Controllers.Management;

namespace SWI.SoftStock.WebApi.Tests;

public class ManagementUserControllerTests
{
    [Fact]
    public async Task Users_ReturnsForbiddenForUnitOutsideManagerTree()
    {
        var users = new Mock<IUserService>();
        var units = new Mock<IStructureUnitService>();
        units.Setup(service => service.GetStructureUnitModels(It.IsAny<Guid>(), null, It.IsAny<string[]>()))
            .ReturnsAsync(new GetStructureUnitModelsResponse { StructureUnits = new[] { new StructureUnitTreeItemModel { UniqueId = Guid.NewGuid() } } });
        var controller = CreateController(users.Object, units.Object);

        var result = await controller.Users(Guid.NewGuid(), new PagingModel(), new OrderingModel());

        Assert.IsType<ForbidResult>(result);
        users.Verify(service => service.GetByStructureUnitId(It.IsAny<GetByStructureUnitIdRequest>()), Times.Never);
    }

    [Fact]
    public async Task Users_ReturnsPagedUsersForManagedChildUnit()
    {
        var unitId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var users = new Mock<IUserService>();
        var units = new Mock<IStructureUnitService>();
        units.Setup(service => service.GetStructureUnitModels(It.IsAny<Guid>(), null, It.IsAny<string[]>()))
            .ReturnsAsync(new GetStructureUnitModelsResponse { StructureUnits = new[] { new StructureUnitTreeItemModel { UniqueId = Guid.NewGuid(), ChildUnits = new[] { new StructureUnitTreeItemModel { UniqueId = unitId } } } } });
        users.Setup(service => service.GetByStructureUnitId(It.Is<GetByStructureUnitIdRequest>(request => request.StructureUnitId == unitId && !request.IncludeItemsOfSubUnits)))
            .ReturnsAsync(new GetByStructureUnitIdResponse { Model = new UserCollection("asc", "UserName") { TotalRecords = 1, Items = new[] { new UserModelEx { UserId = userId, UserName = "alice", FirstName = "Alice", LastName = "Smith" } } } });
        var controller = CreateController(users.Object, units.Object);

        var result = await controller.Users(unitId, new PagingModel { PageSize = 10 }, new OrderingModel { Sort = "UserName", Order = "asc" });

        var response = Assert.IsType<MachineLinkUserListResponse>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(1, response.TotalRecords);
        Assert.Equal(userId, Assert.Single(response.Items).UserId);
    }

    private static UserController CreateController(IUserService users, IStructureUnitService units)
    {
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "test")) };
        return new UserController(users, units) { ControllerContext = new ControllerContext { HttpContext = context } };
    }
}