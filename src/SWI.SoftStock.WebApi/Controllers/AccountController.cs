using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SWI.SoftStock.ServerApps.DataModel2;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.SecurityService;
using SWI.SoftStock.ServerApps.WebApplicationContracts.SecurityService.RegisterCompany;
using SWI.SoftStock.ServerApps.WebApplicationContracts.SecurityService.ValidateUser;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.WebApi.Authentication;
using SWI.SoftStock.WebApi.Common;
using SWI.SoftStock.WebApi.Mapper;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace SWI.SoftStock.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/account")]
    public class AccountController : AuthorizedBaseController
    {
        private readonly ISecurityService securityService;
        private readonly IJwtAuthManager jwtAuthManager;
        private readonly IUserService userService;

        public AccountController(ISecurityService securityService, 
            IUserService userService,
            IJwtAuthManager jwtAuthManager
            )
        {
            this.securityService = securityService;
            this.jwtAuthManager = jwtAuthManager;
            this.userService = userService;
        }

        [Route("ChangePassword")]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (this.ModelState.IsValid)
            {
                var result =
                    await this.securityService.ChangePassword(UserId, model.OldPassword, model.NewPassword);
                if (result.Success)
                {
                    return this.Ok();
                }

                return this.BadRequest(string.Join(", ", result.Errors));
            }

            return this.BadRequest(new { this.ModelState });
        }

        [AllowAnonymous]
        [Route("Register")]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.ValidationProblem(this.ModelState);
            }

            var request = new RegisterCompanyRequest { RegisterModel = model, AccountName = "Free" };
            var result = await this.securityService.RegisterCompanyAsync(request);
            if (result.Status == RegisterCompanyStatus.Success)
            {
                return this.Ok();
            }

            var errorMessage = RegisterCompanyStatusMessage.GetErrorMessage(result.Status);
            switch (result.Status)
            {
                case RegisterCompanyStatus.InvalidUserName:
                case RegisterCompanyStatus.DuplicateUserName:
                    this.ModelState.AddModelError(nameof(RegisterModel.UserName), errorMessage);
                    break;
                case RegisterCompanyStatus.InvalidPassword:
                    this.ModelState.AddModelError(nameof(RegisterModel.Password), errorMessage);
                    break;
                case RegisterCompanyStatus.InvalidEmail:
                case RegisterCompanyStatus.DuplicateEmail:
                    this.ModelState.AddModelError(nameof(RegisterModel.Email), errorMessage);
                    break;
                case RegisterCompanyStatus.DuplicateCompany:
                    this.ModelState.AddModelError(nameof(RegisterModel.CompanyName), errorMessage);
                    break;
                default:
                    this.ModelState.AddModelError(string.Empty, errorMessage);
                    break;
            }

            return this.ValidationProblem(this.ModelState);
        }

        [AllowAnonymous]
        [Route("Verify")]
        [HttpPost]
        public async Task<IActionResult> Verify(VerifyModel model)
        {
            if (model.UserId == null)
            {
                return this.BadRequest("userId is missing");
            }

            if (model.Code == null)
            {
                return this.BadRequest("code is missing");
            }

            bool result;
            try
            {
                result = await this.securityService.VerifyAsync(model.UserId, model.Code);
            }
            catch (InvalidOperationException)
            {
                return this.BadRequest("userId is corrupt");
            }

            if (result)
            {
                return this.Ok();
            }

            return this.BadRequest("error");
        }


        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var validationResult = await this.securityService.ValidateUser(
                new ValidateUserRequest()
                { Password = request.Password, UserName = request.UserName });
            switch (validationResult.Status)
            {
                case ValidateUserStatus.Fail:
                    return this.Unauthorized("Wrong name or password");
                case ValidateUserStatus.NotApproved:
                    return this.Unauthorized("Please, confirm your account");
            }

            if (validationResult.Status != ValidateUserStatus.Success)
            {
                return this.Unauthorized();
            }

            var jwtResult = await this.GenerateTokens(validationResult.User, true);

            return this.Ok(new LoginResult
            {
                UserName = request.UserName,
                AccessToken = jwtResult.AccessToken,
                RefreshToken = jwtResult.RefreshToken.TokenString
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("refresh")]
        public async Task<ActionResult> Refresh([FromBody] RefreshModel refreshModel)
        {
            ClaimsPrincipal principal;
            SecurityToken securityToken;
            try
            {
                principal = jwtAuthManager.ValidateToken(refreshModel.AccessToken, out securityToken);
            }
            catch (Exception exception) when (exception is SecurityTokenException || exception is ArgumentException)
            {
                return this.Unauthorized();
            }

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256Signature,
                    StringComparison.InvariantCultureIgnoreCase))
                return this.Unauthorized();

            var userName = principal.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(userName) || !Guid.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
                return this.Unauthorized();

            var savedRefreshToken = await this.userService.GetRefreshTokenAsync(userId, refreshModel.RefreshToken);

            if (savedRefreshToken == null || savedRefreshToken.TokenString != refreshModel.RefreshToken ||
                savedRefreshToken.ExpireAt <= DateTime.UtcNow)
            {
                return this.Unauthorized();
            }

            var user = await this.securityService.GetUserAsync(userName);
            if (user == null || user.Id != userId || !user.EmailConfirmed ||
                (user.LockoutEnabled && user.LockoutEnd > DateTimeOffset.UtcNow))
                return this.Unauthorized();
            var jwtResult = await this.GenerateTokens(user, false);
            return this.Ok(new RefreshResult
            {
                AccessToken = jwtResult.AccessToken,
                RefreshToken = refreshModel.RefreshToken
            });
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshModel refreshModel)
        {
            try
            {
                var principal = this.jwtAuthManager.ValidateToken(refreshModel.AccessToken, out var securityToken);
                if (securityToken is JwtSecurityToken jwtSecurityToken &&
                    string.Equals(jwtSecurityToken.Header.Alg, SecurityAlgorithms.HmacSha256Signature, StringComparison.OrdinalIgnoreCase) &&
                    Guid.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
                {
                    await this.userService.RevokeRefreshTokenAsync(userId, refreshModel.RefreshToken);
                }
            }
            catch (Exception exception) when (exception is SecurityTokenException || exception is ArgumentException)
            {
            }

            return this.NoContent();
        }

        private async Task<JwtAuthResult> GenerateTokens(User user, bool setRefreshToken)
        {
            var allRoles = await this.userService.GetUserStructureUnitRolesAsync(user.Id);
            var uniqueRoles = allRoles.Select(role => role.RoleName).Distinct().OrderBy(role => role);

            var claims = new List<Claim>(uniqueRoles.Select(role => new Claim("role", role)))
            {
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Company.UniqueId.ToString()),
                new Claim("companyId", user.Company.UniqueId.ToString())
            };
            var jwtResult = await this.jwtAuthManager.GenerateTokens(user, claims.ToArray(), DateTime.UtcNow, setRefreshToken);
            return jwtResult;
        }
    }
}
