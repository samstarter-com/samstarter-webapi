using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using SWI.SoftStock.ServerApps.WebApplicationContracts.SecurityService;
using SWI.SoftStock.ServerApps.WebApplicationContracts.SecurityService.GetAccount;
using SWI.SoftStock.WebApi.Common;
using System;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using SWI.SoftStock.ServerApps.DataModel2;
using System.Threading.Tasks;

namespace SWI.SoftStock.WebApi.Controllers.Administration
{
    [ApiController]
    [Authorize(Policy = Constants.PolicyAdministrator)]
    [Route("api/administration")]
    public class AdministrationController : AuthorizedBaseController
    {
        private readonly ISecurityService securityService;
        private readonly MainDbContext dbContext;

        public AdministrationController(ISecurityService securityService, MainDbContext dbContext)
        {
            this.securityService = securityService;
            this.dbContext = dbContext;
        }

        [HttpGet]
        [SwaggerOperation(OperationId = "getSummary")]
        [Route("summary")]
        public async Task<IActionResult> Summary()
        {
            var request = new GetAccountRequest {UserId = Guid.Parse(UserId)};
            var account = await this.securityService.GetAccount(request);
            var data = new { Details = account.AccountModel };
            return this.Ok(data);
        }

        [HttpPost]
        [Route("agent-enrollment-code")]
        public async Task<IActionResult> CreateAgentEnrollmentCode()
        {
            var companyClaim = User.FindFirst("companyId")?.Value;
            if (!Guid.TryParse(companyClaim, out var companyUniqueId))
            {
                return this.Unauthorized();
            }

            var codeBytes = RandomNumberGenerator.GetBytes(24);
            var code = Convert.ToBase64String(codeBytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
            var codeHash = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(code))).ToLowerInvariant();
            var now = DateTime.UtcNow;
            var expiresAt = now.AddMinutes(15);

            await this.dbContext.Database.ExecuteSqlInterpolatedAsync($@"
INSERT INTO dbo.AgentEnrollmentCodes
    (Id, CompanyUniqueId, CodeHash, CreatedOn, ExpiresAt, UsedOn, RevokedOn)
VALUES
    ({Guid.NewGuid()}, {companyUniqueId}, {codeHash}, {now}, {expiresAt}, NULL, NULL)");

            return this.Ok(new { Code = code, ExpiresAt = expiresAt });
        }

    }
}
