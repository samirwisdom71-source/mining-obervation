using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Identity.Models;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalJwtBridgeService
{
    Task<string?> GetAccessTokenForCurrentUserAsync(CancellationToken cancellationToken = default);
}

public sealed class PortalJwtBridgeService : IPortalJwtBridgeService
{
    private readonly IHttpContextAccessor _http;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly JWT _jwt;

    public PortalJwtBridgeService(
        IHttpContextAccessor http,
        IServiceScopeFactory scopeFactory,
        IOptions<JWT> jwt)
    {
        _http = http;
        _scopeFactory = scopeFactory;
        _jwt = jwt.Value;
    }

    public async Task<string?> GetAccessTokenForCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var principal = _http.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
            return null;

        using var scope = _scopeFactory.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = await users.GetUserAsync(principal);
        if (user is null)
            return null;

        var roles = await users.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserName ?? user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new("uid", user.Id)
        };
        claims.AddRange(roles.Select(r => new Claim("roles", r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims,
            expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
