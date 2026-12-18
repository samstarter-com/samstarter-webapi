using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.DocumentService;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseRequestService.CreateLicense;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetByStructureUnitId;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.Add;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetLicenseUsage;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetLicenseUsageList;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicenseService.GetStructureUnitId;
using SWI.SoftStock.ServerApps.WebApplicationContracts.LicensingService.GetLicensedMachine;
using SWI.SoftStock.ServerApps.WebApplicationContracts.Statuses;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationModel.Collections;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.ServerApps.WebApplicationServices.Mappers;
using SWI.SoftStock.WebApi.Common;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SWI.SoftStock.WebApi.Controllers.Management
{
    [ApiController]
    [Authorize(Policy = Constants.PolicyManager)]
    [Route("api/management/licenses")]
    public class LicenseController : AuthorizedBaseController
    {
        private readonly ILogger<LicenseController> log;
        private readonly ILicenseService licenseService;
        private readonly IStructureUnitService structureUnitService;
        private readonly ILicensingService licensingService;
        private readonly ILicenseRequestService licenseRequestService;
        private readonly IDocumentService documentService;
        private readonly IUserService userService;

        public LicenseController(
            ILogger<LicenseController> log,
            ILicenseService licenseService,
            IStructureUnitService structureUnitService,
            ILicensingService licensingService,
            ILicenseRequestService licenseRequestService,
            IDocumentService documentService,
            IUserService userService)
        {
            this.log = log;
            this.licenseService = licenseService;
            this.structureUnitService = structureUnitService;
            this.licensingService = licensingService;
            this.licenseRequestService = licenseRequestService;
            this.documentService = documentService;
            this.userService = userService;
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> Licenses([FromQuery] string cid, [FromQuery] PagingModel paging, [FromQuery] OrderingModel ordering, [FromQuery] int? includeSubItems = 0)
        {
            GetByStructureUnitIdResponse response;
            var isGuid = Guid.TryParse(cid, out var cidGuid);
            if (isGuid)
            {
                if (!await this.CanManageUnit(cidGuid)) return this.Forbid();
                var request = new GetByStructureUnitIdRequest
                {
                    StructureUnitId = cidGuid,
                    IncludeItemsOfSubUnits = includeSubItems == 1,
                    Paging = MapperFromViewToModel.MapToPaging(paging),
                    Ordering = MapperFromViewToModel.MapToOrdering(ordering)
                };
                response = await this.licenseService.GetByStructureUnitIdAsync(request);
            }
            else
            {
                response = new GetByStructureUnitIdResponse
                {
                    Model = new LicenseCollection(ordering.Order, ordering.Sort)
                };
            }
            var result = new
            {
                items = response.Model.Items,
                totalRecords = response.Model.TotalRecords,
                structureUnitId = cid,
                pageIndex = paging.PageIndex,
                pageSize = paging.PageSize,
                sortData = response.Model.SortModels,
                sortedTableHeader = response.Model.SortedTableHeader,
                sortedProperty = ordering.Sort,
                order = ordering.Order,
                includeSubItems
            };
            return this.Ok(result);
        }


        [HttpGet]
        [Route("{licenseId}")]
        public async Task<IActionResult> GetById(Guid licenseId)
        {
            var unit = await this.licenseService.GetStructureUnitId(new GetStructureUnitIdRequest { LicenseId = licenseId });
            var allowedUnits = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (unit.Status != GetStructureUnitIdStatus.Success || !allowedUnits.Contains(unit.StructureUnitId)) return this.NotFound();
            var data = new { Details = await this.licenseService.GetLicenseModelById(licenseId) };
            return this.Ok(data);
        }

        [HttpGet]
        [Route("detail/{licenseId}")]
        public async Task<IActionResult> GetDetailById(Guid licenseId)
        {
            if (!await this.CanManageLicense(licenseId)) return this.NotFound();
            var data = new { Details = await this.licenseService.GetLicenseModelExById(licenseId) };
            return this.Ok(data);
        }

        [HttpGet]
        [Route("licensetypes")]
        public async Task<IActionResult> GetLicenseTypes()
        {
            var data = await this.licenseService.GetLicenseTypes();
            return this.Ok(data);
        }

        [HttpGet]
        [Route("alert-users")]
        public async Task<IActionResult> AlertUsers([FromQuery] Guid structureUnitId, [FromQuery] string request = "")
        {
            var allowedUnits = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!allowedUnits.Contains(structureUnitId)) return this.Forbid();
            var users = await this.userService.GetManagementAutocompleteAsync(allowedUnits, request);
            return this.Ok(new { users });
        }

        [HttpPost]
        [Route("documents/upload")]
        [RequestSizeLimit(25 * 1024 * 1024)]
        public async Task<IActionResult> UploadLicenseDocument([FromForm] IFormFile file, [FromQuery] Guid structureUnitId)
        {
            if (file == null || file.Length == 0) return this.BadRequest(new { errors = new[] { "Choose a document to upload." } });
            if (file.Length > 25 * 1024 * 1024) return this.StatusCode(StatusCodes.Status413PayloadTooLarge);
            if (!await this.CanManageUnit(structureUnitId)) return this.Forbid();

            var uploadId = Guid.NewGuid();
            var fileName = Path.GetFileName(file.FileName.Replace('\\', '/'));
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var saved = await this.documentService.SaveAsync(new UploadedDocumentModel
            {
                UploadId = uploadId,
                OwnerUserId = Guid.Parse(UserId),
                StructureUnitUniqueId = structureUnitId,
                Name = fileName,
                Content = stream.ToArray()
            });
            if (!saved) return this.StatusCode(StatusCodes.Status500InternalServerError, new { errors = new[] { "Could not save the uploaded document." } });
            return this.Ok(new { uploadId, name = fileName });
        }

        [HttpDelete]
        [Route("{licenseId}/structureunit/{structureUnitId}")]
        public async Task<IActionResult> Delete(Guid licenseId, Guid structureUnitId)
        {
            var licenseUnitId = await this.ManagedLicenseUnit(licenseId);
            if (!licenseUnitId.HasValue) return this.NotFound();

            if (licenseUnitId.Value != structureUnitId)
            {
                this.log.LogWarning(
                    "Cannot delete license. licenses structureunitId not equal structureunitId. licenseId:{0} license.structureunitId:{1} structureunitId:{2}",
                    licenseId,
                    licenseUnitId.Value,
                    structureUnitId);
                return this.Ok(new { success = false, errors = new[] { "Cannot delete license." } });
            }
            var status = await this.licenseService.DeleteById(licenseId);

            if (status != LicenseDeleteStatus.Success)
            {
                this.log.LogWarning("Cannot delete license. licenseId:{0}", licenseId);
                var message = LicenseDeleteStatusEn.GetErrorMessage(status);
                return this.StatusCode(StatusCodes.Status500InternalServerError, new { success = false, errors = new[] { message } });
            }
            return this.Ok();
        }


        [HttpPost]
        [Route("{licenseId}/structureunit/{structureUnitId}")]
        public async Task<IActionResult> ChangeStructureUnit(Guid licenseId, Guid structureUnitId)
        {
            if (!await this.CanManageLicense(licenseId)) return this.NotFound();
            if (!await this.CanManageUnit(structureUnitId)) return this.Forbid();
            var status = await this.licenseService.LinkToStructureUnitAsync(licenseId, structureUnitId);
            switch (status)
            {
                case LicenseLinkToStructureUnitStatus.Success:
                    return this.Ok(new { success = true });
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        [HttpGet]
        [Route("{fileid}/download")]
        public async Task<IActionResult> Download(Guid fileid)
        {
            var units = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!await this.licenseService.CanManageDocument(fileid, units)) return this.NotFound();
            var document = await this.licenseService.GetDocumentById(fileid);
            return this.File(document.Content, "application/octet-stream", document.Name);
        }

        [HttpPut]
        [Route("")]
        public async Task<IActionResult> AddAsync(LicenseModelEx model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.StatusCode(StatusCodes.Status500InternalServerError, this.ModelState);
                //return Json(new { errors = GetErrorsFromModelState() });
            }

            if (!await this.CanManageUnit(model.StructureUnitId)) return this.Forbid();
            if (model.LinkedSoftwares == null || !model.LinkedSoftwares.Any()) return this.BadRequest(new { errors = new[] { "Choose at least one software item." } });
            if (model.ExpirationDate <= model.BeginDate) return this.BadRequest(new { errors = new[] { "Expiration must be after the start date." } });
            model.Documents ??= Array.Empty<DocumentModelEx>();
            model.Alerts ??= Array.Empty<AlertModelEx>();
            if (!await this.CanAttachDocuments(model)) return this.BadRequest(new { errors = new[] { "One or more document uploads are invalid for this structure unit." } });
            if (!await this.CanAssignAlertUsers(model)) return this.BadRequest(new { errors = new[] { "One or more alert subscribers are outside your managed structure units." } });
            var licenseResponse = await this.licenseService.AddAsync(model);

            if (licenseResponse.Status != LicenseCreationStatus.Success)
            {
                var message = licenseResponse.Status switch
                {
                    LicenseCreationStatus.InvalidSoftware => "One or more software items were not found.",
                    LicenseCreationStatus.InvalidDocument => "One or more document uploads are missing or invalid.",
                    _ => "Could not create the license."
                };
                return this.Conflict(new { errors = new[] { message } });
            }
            return this.Ok(new { success = true, id = licenseResponse.LicenseUniqueId });
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> UpdateAsync(LicenseModelEx model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.StatusCode(StatusCodes.Status500InternalServerError, this.ModelState);
            }

            if (!model.LicenseId.HasValue) return this.BadRequest(new { errors = new[] { "License ID is required." } });
            var licenseUnitId = await this.ManagedLicenseUnit(model.LicenseId.Value);
            if (!licenseUnitId.HasValue) return this.NotFound();
            if (model.StructureUnitId != licenseUnitId.Value) return this.BadRequest(new { errors = new[] { "Use the structure unit action to move the license." } });
            if (model.LinkedSoftwares == null || !model.LinkedSoftwares.Any() || model.Documents == null || model.Alerts == null)
                return this.BadRequest(new { errors = new[] { "Software, document and alert collections are required." } });
            if (model.ExpirationDate <= model.BeginDate) return this.BadRequest(new { errors = new[] { "Expiration must be after the start date." } });
            if (!await this.CanAttachDocuments(model)) return this.BadRequest(new { errors = new[] { "One or more document uploads are invalid for this structure unit." } });
            if (!await this.CanAssignAlertUsers(model)) return this.BadRequest(new { errors = new[] { "One or more alert subscribers are outside your managed structure units." } });
            var licenseResponse = await this.licenseService.UpdateAsync(model);

            if (licenseResponse == LicenseUpdateStatus.NotExist) return this.NotFound();
            if (licenseResponse != LicenseUpdateStatus.Success) return this.Conflict(new { errors = new[] { LicenseUpdateStatusEn.GetErrorMessage(licenseResponse) } });
            return this.Ok(new { success = true, id = model.LicenseId });
        }

        private async Task<bool> CanManageUnit(Guid unitId)
        {
            var units = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            return units.Contains(unitId);
        }

        private async Task<bool> CanAttachDocuments(LicenseModelEx model)
        {
            var uploadIds = model.Documents.Where(document => document.UploadId != Guid.Empty).Select(document => document.UploadId).Distinct();
            return await this.licenseService.CanAttachUploadedDocuments(uploadIds, Guid.Parse(UserId), model.StructureUnitId);
        }

        private async Task<bool> CanAssignAlertUsers(LicenseModelEx model)
        {
            var userIds = new List<Guid>();
            foreach (var alert in model.Alerts)
            {
                if (alert.AlertDateTime == default || alert.AlertText?.Length > 1000) return false;
                foreach (var value in alert.AlertUsersId ?? Array.Empty<string>())
                {
                    if (!Guid.TryParse(value, out var userId)) return false;
                    userIds.Add(userId);
                }
            }
            var allowedUnits = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            return await this.userService.AreUserIdsInStructureUnitsAsync(userIds, allowedUnits);
        }

        private async Task<Guid?> ManagedLicenseUnit(Guid licenseId)
        {
            var unit = await this.licenseService.GetStructureUnitId(new GetStructureUnitIdRequest { LicenseId = licenseId });
            return unit.Status == GetStructureUnitIdStatus.Success && await this.CanManageUnit(unit.StructureUnitId) ? unit.StructureUnitId : null;
        }

        private async Task<bool> CanManageLicense(Guid licenseId)
        {
            return (await this.ManagedLicenseUnit(licenseId)).HasValue;
        }

        /// <summary>
        /// Create license by license request
        /// </summary>
        /// <param name="licenseRequestId">LicenseRequest identifier</param>
        /// <returns></returns>
        [HttpPut]
        [Route("{licenseRequestId}")]
        public async Task<IActionResult> CreateByLicenseRequestAsync(Guid licenseRequestId)
        {
            var units = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            if (!await this.licenseRequestService.CanManageRequest(licenseRequestId, units)) return this.NotFound();
            var request = new CreateLicenseBasedOnLicenseRequestRequest() { LicenseRequestId = licenseRequestId };
            var response = await this.licenseRequestService.CreateLicenseAsync(request);

            switch (response.Status)
            {
                case CreateLicenseBasedOnLicenseRequestStatus.Success:
                    return this.Ok(new { success = true, id = response.LicenseId.Value });
                default:
                    var message = CreateLicenseBasedOnLicenseRequestStatusEn.GetErrorMessage(response.Status);
                    this.log.LogWarning(
                                "Cannot create license. CreateLicenseBasedOnLicenseRequestStatus:{0}. error message:{1} licenseRequestId:{2}",
                                response.Status,
                                message,
                                licenseRequestId);
                    return this.StatusCode(StatusCodes.Status500InternalServerError, new { success = false, errors = new[] { message } });
            }
        }

        [HttpGet]
        [Route("{licenseId}/usage")]
        public async Task<IActionResult> LicenseUsage(
            Guid licenseId,
            [FromQuery] GetLicenseUsageRequest req,
            [FromQuery] PagingModel paging,
            [FromQuery] OrderingModel ordering,
            [FromQuery] int? includeSubItems = 0)
        {
            if (!await this.CanManageLicense(licenseId)) return this.NotFound();
            req.LicenseId = licenseId;
            var request = new GetLicenseUsageListRequest(req)
            {
                IncludeItemsOfSubUnits = includeSubItems == 1,
                Paging = MapperFromViewToModel.MapToPaging(paging),
                Ordering = MapperFromViewToModel.MapToOrdering(ordering),
                LicenseId = licenseId
            };
            var response = await this.licenseService.GetLicenseUsageList(request);

            if (!req.ViewType.HasValue || req.ViewType.Value == 2)
            {
                var model = response.Model;
                return this.Ok(
                    new
                    {
                        items = model.Items,
                        licenseId,
                        licenseName = response.LicenseName,
                        totalRecords = model.TotalRecords,
                        pageIndex = paging.PageIndex,
                        pageSize = paging.PageSize,
                        sortData = model.SortModels,
                        sortedTableHeader = model.SortedTableHeader,
                        sortedProperty = ordering.Sort,
                        order = ordering.Order,
                        includeSubItems,
                        range = req.Range,
                        from = req.From,
                        to = req.To
                    });
            }

            var response1 = await this.licenseService.GetLicenseUsage(req);
            var data = this.GetLicenseUsageModel(response1);
            return this.Ok(data);
        }

        [HttpGet]
        [Route("{licenseId}/machines")]
        public async Task<IActionResult> LicenseMachinesAsync(
            Guid licenseId,
            [FromQuery] PagingModel paging,
            [FromQuery] OrderingModel ordering,
            int status)
        {           
            var suGuids = await this.structureUnitService.GetStructureUnitsGuid(Guid.Parse(UserId), new[] { Constants.RoleManager });
            var managedLicenseUnit = await this.ManagedLicenseUnit(licenseId);
            if (!managedLicenseUnit.HasValue) return this.NotFound();

            var request = new GetLicensedMachineRequest();
            request.Paging = MapperFromViewToModel.MapToPaging(paging);
            request.Ordering = MapperFromViewToModel.MapToOrdering(ordering);
            request.LicenseId = licenseId;
            request.SuIds = suGuids;
            request.LicensedMachineFilterType = (LicensedMachineFilterType)status;

            var response = await this.licensingService.GetLicensedMachineAsync(request);
            return this.Ok(new

            {
                items = response.Model.Items,
                licenseId,
                licenseName = response.Model.LicenseName,
                totalRecords = response.Model.TotalRecords,
                structureUnitId = Guid.Empty,
                status,
                pageIndex = paging.PageIndex,
                pageSize = paging.PageSize,
                sortData = response.Model.SortModels,
                sortedTableHeader = response.Model.SortedTableHeader,
                sortedProperty = ordering.Sort,
                order = ordering.Order
            });
        }

        [HttpGet]
        [Route("report")]
        public async Task<IActionResult> GetReport([FromQuery] string cid, [FromQuery] OrderingModel ordering, [FromQuery] int includeSubItems = 0)
        {
            LicenseCollection model = null;

            var isGuid = Guid.TryParse(cid, out var cidGuid);

            if (isGuid)
            {
                var request = new GetByStructureUnitIdRequest();
                request.StructureUnitId = cidGuid;
                request.IncludeItemsOfSubUnits = includeSubItems == 1;
                request.Paging = new ServerApps.WebApplicationModel.Common.PagingModel { PageIndex = 0, PageSize = int.MaxValue };
                request.Ordering = MapperFromViewToModel.MapToOrdering(ordering);
                var response = await this.licenseService.GetByStructureUnitIdAsync(request);
                model = response.Model;
            }
            else
            {
                model = new LicenseCollection(ordering.Order, ordering.Sort);
            }


            var memoryStream = new MemoryStream();
            var writer = new StreamWriter(memoryStream);

            await writer.WriteAsync($"Name;License type;License count;Available license count;Structure unit;Start date;Expiration date;{Environment.NewLine}");
            foreach (var license in ((LicenseCollection)null).Items)
            {
                await writer.WriteAsync($"{license.Name};{license.LicenseTypeName};{license.Count};{license.AvailableCount};{license.StructureUnitName};{license.BeginDate};{license.ExpirationDate};{Environment.NewLine}");
            }

            await writer.FlushAsync();
            memoryStream.Position = 0;
            return this.File(memoryStream, "text/csv", "report.csv");
        }

        private object GetLicenseUsageModel(GetLicenseUsageResponse response)
        {
            return new
            {
                licenseId = response.LicenseId,
                licenseName = response.LicenseName,
                Total = response.Model.Items.Select(d => d.TotalCount).AsEnumerable(),
                Usage = response.Model.Items.Select(d => d.UsageCount).AsEnumerable(),
                Ticks = response.Model.Items.Select(d => d.TickText).AsEnumerable(),
                TotalLegendText = "Total count",
                UsageLegendText = "Used count",
                MaxTick = this.GetMaxTickl(response.Model.Items.Select(d => d.TotalCount).DefaultIfEmpty(0).Max())
            };
        }

        private int GetMaxTickl(int maxCount)
        {
            if (maxCount < 10)
            {
                return 10;
            }
            if (maxCount < 100)
            {
                return 100;
            }
            if (maxCount < 1000)
            {
                return 1000;
            }

            return 10000;
        }
    }
}