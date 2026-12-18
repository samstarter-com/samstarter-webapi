using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.UserService.GetByStructureUnitId;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.WebApi.Common;
using SWI.SoftStock.WebApi.Mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SWI.SoftStock.WebApi.Controllers.Management
{
    [ApiController]
    [Authorize(Policy = Constants.PolicyManager)]
    [Route("api/management/users")]
    public class UserController : AuthorizedBaseController
    {
        private readonly IUserService userService;
        private readonly IStructureUnitService structureUnitService;

        public UserController(IUserService userService, IStructureUnitService structureUnitService)
        {
            this.userService = userService;
            this.structureUnitService = structureUnitService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(MachineLinkUserListResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Users([FromQuery] Guid cid, [FromQuery] PagingModel paging, [FromQuery] OrderingModel ordering)
        {
            var accessibleUnits = await this.structureUnitService.GetStructureUnitModels(Guid.Parse(UserId), null, new[] { Constants.RoleManager });
            if (!ContainsUnit(accessibleUnits.StructureUnits, cid))
            {
                return this.Forbid();
            }

            var response = await this.userService.GetByStructureUnitId(new GetByStructureUnitIdRequest
            {
                StructureUnitId = cid,
                IncludeItemsOfSubUnits = false,
                Paging = MapperFromViewToModel.MapToPaging(paging),
                Ordering = MapperFromViewToModel.MapToOrdering(ordering)
            });
            return this.Ok(new MachineLinkUserListResponse(
                response.Model.Items.Select(user => new MachineLinkUserResponse(user.UserId, user.UserName, user.FirstName, user.LastName)),
                response.Model.TotalRecords));
        }

            private static bool ContainsUnit(IEnumerable<StructureUnitTreeItemModel> units, Guid id)
            {
                return units != null && units.Any(unit => unit.UniqueId == id || ContainsUnit(unit.ChildUnits, id));
            }

        [HttpGet]
        [Route("autocomplete")]
        public async Task<IActionResult> UsersAutocomplete([FromQuery] string cid, [FromQuery] string request = "")
        {
            var isGuid = Guid.TryParse(cid, out var cidGuid);
            if (!isGuid)
            {
                return this.Ok();
            }

            var modelForAutocomplete = await this.userService.GetForAutocompleteAsync(cidGuid, request);
            var autocompleteresult = new { users = modelForAutocomplete, totalRecords = 0, structureUnitId = cid };
            return this.Ok(autocompleteresult);
        }
    }

    public sealed record MachineLinkUserResponse(Guid UserId, string UserName, string FirstName, string LastName);

    public sealed record MachineLinkUserListResponse(IEnumerable<MachineLinkUserResponse> Items, int TotalRecords);
}
