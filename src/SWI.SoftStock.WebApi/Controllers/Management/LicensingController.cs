using Microsoft.Extensions.Logging;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseLicense;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseMachine;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseMachines;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseLicenses;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseMachine;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseMachines;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.LicenseSoftware;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.UnLicenseSoftware;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetAvailableLicensesBySoftwareId;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetStructureUnitId;
using SWI.SoftStock.WebApplications.Main.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SWI.SoftStock.ServerApps.WebApplicationServices.Mappers;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.WebApi.Common;

namespace SWI.SoftStock.WebApi.Controllers.Management
{
    [ApiController]
    [Authorize(Policy = Constants.PolicyManager)]
    [Route("api/management/licensing")]
    public class LicensingController : AuthorizedBaseController
    {
        private readonly ILogger<LicensingController> log;
        private readonly IStructureUnitService structureUnitService;
        private readonly ILicensingService licensingService;
        private readonly ILicenseService licenseService;

        public LicensingController(ILogger<LicensingController> log,
            IStructureUnitService structureUnitService,
            ILicensingService licensingService,
            ILicenseService licenseService)
        {
            this.log = log;
            this.structureUnitService = structureUnitService;
            this.licensingService = licensingService;
            this.licenseService = licenseService;
        }

        [HttpGet("softwares/{softwareId:guid}/licenses")]
        public async Task<IActionResult> AvailableSoftwareLicenses(Guid softwareId, [FromQuery] PagingModel paging, [FromQuery] OrderingModel ordering)
        {
            var units = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            var response = await this.licenseService.GetAvailableLicensesBySoftwareId(new GetAvailableLicensesBySoftwareIdRequest
            {
                SoftwareId = softwareId,
                SuGuids = units,
                Paging = MapperFromViewToModel.MapToPaging(paging),
                Ordering = MapperFromViewToModel.MapToOrdering(ordering)
            });
            if (response.Status == GetAvailableLicensesBySoftwareIdStatus.SoftwareNotFound) return this.NotFound();
            return this.Ok(new { items = response.Model.Items, totalRecords = response.Model.TotalRecords });
        }

        [HttpPost("softwares/{softwareId:guid}/machines/{machineId:guid}/licenses/{licenseId:guid}")]
        public async Task<IActionResult> LicenseSoftware(Guid softwareId, Guid machineId, Guid licenseId)
        {
            var units = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            var response = await this.licensingService.LicenseSoftware(new LicenseSoftwareRequest { SoftwareId = softwareId, MachineId = machineId, LicenseId = licenseId, SuIds = units });
            if (response.Status == LicenseSoftwareStatus.Forbidden) return this.Forbid();
            if (response.Status != LicenseSoftwareStatus.Success) return this.Conflict(new { errors = new[] { LicenseSoftwareStatusEn.GetErrorMessage(response.Status) } });
            return this.Ok(new { success = true });
        }

        [HttpDelete("softwares/{softwareId:guid}/machines/{machineId:guid}/license")]
        public async Task<IActionResult> UnLicenseSoftware(Guid softwareId, Guid machineId)
        {
            var units = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            var response = await this.licensingService.UnLicenseSoftware(new UnLicenseSoftwareRequest { SoftwareId = softwareId, MachineId = machineId, SuIds = units });
            if (response.Status == UnLicenseSoftwareStatus.Forbidden) return this.Forbid();
            if (response.Status != UnLicenseSoftwareStatus.Success) return this.Conflict(new { errors = new[] { UnLicenseSoftwareStatusEn.GetErrorMessage(response.Status) } });
            return this.Ok(new { success = true });
        }

        [HttpPost]
        [Route("{licenseId}/licensemachine/{machineId}")]
        public async Task<IActionResult> LicenseMachine(Guid licenseId, Guid machineId)
        {
            var allowedUnits = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!await this.licensingService.CanManageLicenseMachine(machineId, licenseId, allowedUnits)) return this.NotFound();
            var request = new LicenseMachineRequest
            {
                MachineId = machineId,
                LicenseId = licenseId,
                SuIds = allowedUnits
            };
            var response = await this.licensingService.LicenseMachine(request);

            if (response.Status != LicenseMachineStatus.Success)
            {
                var message = LicenseMachineStatusEn.GetErrorMessage(response.Status);
                this.log.LogWarning(
                    "Cannot link software on machine to license. LicenseMachineStatus:{0}. error message:{1}. machineId:{2} licenseId:{3}",
                    response.Status, message, machineId, licenseId);
                return this.Ok(new { success = false, errors = new[] { message } });
            }

            return this.Ok(new { success = true });
        }

        [HttpPost]
        [Route("{licenseId}/unlicensemachine/{machineId}")]
        public async Task<IActionResult> UnLicenseMachine(Guid licenseId, Guid machineId)
        {
            var allowedUnits = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!await this.licensingService.CanManageLicenseMachine(machineId, licenseId, allowedUnits)) return this.NotFound();
            var request = new UnLicenseMachineRequest
            {
                LicenseId = licenseId,
                MachineId = machineId,
                SuIds = allowedUnits
            };
            var response = await this.licensingService.UnLicenseMachine(request);

            if (response.Status != UnLicenseMachineStatus.Success)
            {
                var message = UnLicenseMachineStatusEn.GetErrorMessage(response.Status);
                this.log.LogWarning(
                    "Cannot unlicense software on machinine. UnLicenseMachineStatus:{0}. error message:{1}. machineId:{2} licenseId:{3}",
                    response.Status, message, machineId, licenseId);
                return this.Ok(new { success = false, errors = new[] { message } });
            }

            return this.Ok(new { success = true });
        }


        [HttpPost]
        [Route("{licenseId}/licensemachines")]
        public async Task<IActionResult> LicenseMachines(Guid licenseId)
        {           
            var suGuids = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!await this.CanManageLicense(licenseId, suGuids)) return this.NotFound();

            var request = new LicenseMachinesRequest
            {
                LicenseId = licenseId,
                SuIds = suGuids
            };
            var response = await this.licensingService.LicenseMachinesAsync(request);

            if (response.Status != LicenseMachinesStatus.Success)
            {
                var message = LicenseMachinesStatusStatusEn.GetErrorMessage(response.Status);
                this.log.LogWarning(
                    "Cannot link license to all machines . LinkAllMachineToLicenseStatus:{0}. error message:{1}. licenseId:{2}",
                    response.Status, message, licenseId);
                return this.Ok(new { success = false, errors = new[] { message } });
            }

            return this.Ok(new { success = true });
        }

        [HttpPost]
        [Route("{licenseId}/unlicensemachines")]
        public async Task<IActionResult> UnLicenseMachines(Guid licenseId)
        {         
            var suGuids = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!await this.CanManageLicense(licenseId, suGuids)) return this.NotFound();

            var request = new UnLicenseMachinesRequest
            {
                LicenseId = licenseId,
                SuIds = suGuids
            };
            var response = await this.licensingService.UnLicenseMachinesAsync(request);

            if (response.Status != UnLicenseMachinesStatus.Success)
            {
                var message = UnLicenseMachinesStatusEn.GetErrorMessage(response.Status);
                this.log.LogWarning(
                    "Cannot unlicense machines. UnLicenseMachinesStatus:{0}. error message:{1}. licenseId:{2}",
                    response.Status, message, licenseId);
                return this.Ok(new { success = false, errors = new[] { message } });
            }

            return this.Ok(new { success = true });
        }

        [HttpPost]
        [Route("{machineId}/licenselicenses")]
        public async Task<IActionResult> LicenseLicenses(Guid machineId)
        {            
            var suGuids = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });

            var request = new LicenseLicenseRequest
            {
                MachineId = machineId,
                SuIds = suGuids
            };
            LicenseLicenseResponse response = await this.licensingService.LicenseLicenseAsync(request);
            if (response.Status != LicenseLicenseStatus.Success)
            {
                var message = LicenseLicenseStatusEn.GetErrorMessage(response.Status);
                this.log.LogWarning(
                    "Cannot link software on machine to licenses. LicenseLicenseStatus:{0}. error message:{1}. machineId:{2}",
                    response.Status, message, machineId);
                return this.Ok(new { success = false, errors = new[] { message } });
            }

            return this.Ok(new { success = true });
        }

        [HttpPost]
        [Route("{machineId}/unlicenselicenses")]
        public async Task<IActionResult> UnLicenseLicenses(Guid machineId)
        {            
            var suGuids = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });

            var request = new UnLicenseLicensesRequest
            {
                SuIds = suGuids,
                MachineId = machineId
            };
            var response = await this.licensingService.UnLicenseLicensesAsync(request);
            if (response.Status != UnLicenseLicensesStatus.Success)
            {
                var message = UnLicenseLicensesStatusEn.GetErrorMessage(response.Status);
                this.log.LogWarning(
                    "Cannot unlicense license. UnLicenseLicensesStatus:{0}. error message:{1}. machineId:{2}",
                    response.Status, message, machineId);
                return this.Ok(new { success = false, errors = new[] { message } });
            }

            return this.Ok(new { success = true });
        }

        private async Task<bool> CanManageLicense(Guid licenseId, IEnumerable<Guid> allowedUnits)
        {
            var licenseUnit = await this.licenseService.GetStructureUnitId(new GetStructureUnitIdRequest { LicenseId = licenseId });
            return licenseUnit.Status == GetStructureUnitIdStatus.Success && allowedUnits.Contains(licenseUnit.StructureUnitId);
        }
    }
}