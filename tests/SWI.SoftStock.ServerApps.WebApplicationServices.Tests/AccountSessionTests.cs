using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Moq;
using SWI.SoftStock.ServerApps.DataModel2;
using SWI.SoftStock.ServerApps.WebApplicationContracts;
using SWI.SoftStock.ServerApps.WebApplicationContracts.SecurityService;
using SWI.SoftStock.ServerApps.WebApplicationModel;
using SWI.SoftStock.ServerApps.WebApplicationServices;
using SWI.SoftStock.WebApi.Authentication;
using SWI.SoftStock.WebApi.Controllers;

namespace SWI.SoftStock.WebApi.Tests;

public class AccountSessionTests
{
    [Fact]
    public async Task Refresh_UsesClaimsFromAnExpiredAccessToken()
    {
        var fixture = new SessionFixture();
        var result = await fixture.Controller.Refresh(fixture.RefreshRequest);

        var response = Assert.IsType<RefreshResult>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.NotEmpty(response.AccessToken);
        Assert.Equal(fixture.RefreshRequest.RefreshToken, response.RefreshToken);
        fixture.Users.Verify(service => service.GetRefreshTokenAsync(fixture.User.Id, fixture.RefreshRequest.RefreshToken), Times.Once);
    }

    [Fact]
    public async Task Refresh_RejectsMissingExpiredAndInvalidTokens()
    {
        var fixture = new SessionFixture();
        fixture.Users.Setup(service => service.GetRefreshTokenAsync(fixture.User.Id, It.IsAny<string>()))
            .ReturnsAsync((RefreshToken)null!);
        Assert.IsType<UnauthorizedResult>(await fixture.Controller.Refresh(fixture.RefreshRequest));

        fixture.Users.Setup(service => service.GetRefreshTokenAsync(fixture.User.Id, It.IsAny<string>()))
            .ReturnsAsync(new RefreshToken { TokenString = fixture.RefreshRequest.RefreshToken, ExpireAt = DateTime.UtcNow.AddMinutes(-1) });
        Assert.IsType<UnauthorizedResult>(await fixture.Controller.Refresh(fixture.RefreshRequest));

        fixture.RefreshRequest.AccessToken = "invalid-token";
        Assert.IsType<UnauthorizedResult>(await fixture.Controller.Refresh(fixture.RefreshRequest));
    }

    [Fact]
    public async Task Refresh_RejectsLockedOrUnconfirmedAccounts()
    {
        var fixture = new SessionFixture();
        fixture.User.EmailConfirmed = false;
        Assert.IsType<UnauthorizedResult>(await fixture.Controller.Refresh(fixture.RefreshRequest));

        fixture.User.EmailConfirmed = true;
        fixture.User.LockoutEnabled = true;
        fixture.User.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(5);
        Assert.IsType<UnauthorizedResult>(await fixture.Controller.Refresh(fixture.RefreshRequest));
    }

    [Fact]
    public async Task Logout_RevokesOnlyTheSpecifiedSession()
    {
        var fixture = new SessionFixture();
        var result = await fixture.Controller.Logout(fixture.RefreshRequest);

        Assert.IsType<NoContentResult>(result);
        fixture.Users.Verify(service => service.RevokeRefreshTokenAsync(fixture.User.Id, fixture.RefreshRequest.RefreshToken), Times.Once);
    }

    [Fact]
    public async Task RefreshTokens_KeepSessionsIndependentAndRemoveExpiredTokens()
    {
        var options = new DbContextOptionsBuilder<MainDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var factory = new Mock<IDbContextFactory<MainDbContext>>();
        factory.Setup(item => item.CreateDbContext()).Returns(() => new MainDbContext(options));
        var service = new UserService(Mock.Of<ILogger<UserService>>(), null!, null!, factory.Object);
        var user = new User { Id = Guid.NewGuid() };
        var expired = new RefreshToken { Id = Guid.NewGuid(), UserId = user.Id, TokenString = "expired", ExpireAt = DateTime.UtcNow.AddMinutes(-1) };
        var first = new RefreshToken { Id = Guid.NewGuid(), UserId = user.Id, TokenString = "first", ExpireAt = DateTime.UtcNow.AddDays(1) };
        var second = new RefreshToken { Id = Guid.NewGuid(), UserId = user.Id, TokenString = "second", ExpireAt = DateTime.UtcNow.AddDays(1) };

        await service.SetRefreshTokenAsync(user, expired);
        await service.SetRefreshTokenAsync(user, first);
        await service.SetRefreshTokenAsync(user, second);
        Assert.Null(await service.GetRefreshTokenAsync(user.Id, "expired"));
        Assert.NotNull(await service.GetRefreshTokenAsync(user.Id, "first"));
        Assert.NotNull(await service.GetRefreshTokenAsync(user.Id, "second"));
        await service.RevokeRefreshTokenAsync(user.Id, "first");
        Assert.Null(await service.GetRefreshTokenAsync(user.Id, "first"));
        Assert.NotNull(await service.GetRefreshTokenAsync(user.Id, "second"));
    }

    private sealed class SessionFixture
    {
        public readonly Mock<IUserService> Users = new();
        public readonly User User = new() { Id = Guid.NewGuid(), UserName = "alice", EmailConfirmed = true, Company = new StructureUnit { UniqueId = Guid.NewGuid() } };
        public readonly AccountController Controller;
        public readonly RefreshModel RefreshRequest;

        public SessionFixture()
        {
            var config = new JwtTokenConfig { Issuer = "test-issuer", Audience = "test-audience", Secret = new string('x', 32), AccessTokenExpiration = 5 };
            var validation = new ExpiredTokenValidationParameters
            {
                ValidIssuer = config.Issuer,
                ValidAudience = config.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Secret)),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                RequireExpirationTime = true,
                ValidateIssuerSigningKey = true
            };
            var manager = new JwtAuthManager(config, Users.Object, new JwtSecurityTokenHandler(), validation);
            var claims = new[] { new Claim(JwtRegisteredClaimNames.NameId, User.Id.ToString()), new Claim(JwtRegisteredClaimNames.UniqueName, User.UserName) };
            var accessToken = manager.GenerateTokens(User, claims, DateTime.UtcNow.AddMinutes(-10), false).GetAwaiter().GetResult().AccessToken;
            RefreshRequest = new RefreshModel { AccessToken = accessToken, RefreshToken = "test-refresh-token" };
            Users.Setup(service => service.GetRefreshTokenAsync(User.Id, RefreshRequest.RefreshToken))
                .ReturnsAsync(new RefreshToken { TokenString = RefreshRequest.RefreshToken, ExpireAt = DateTime.UtcNow.AddDays(1) });
            Users.Setup(service => service.GetUserStructureUnitRolesAsync(User.Id)).ReturnsAsync(Array.Empty<StructureUnitRoleSimpleModel>());
            var security = new Mock<ISecurityService>();
            security.Setup(service => service.GetUserAsync(User.UserName)).ReturnsAsync(User);
            Controller = new AccountController(security.Object, Users.Object, manager);
        }
    }
}