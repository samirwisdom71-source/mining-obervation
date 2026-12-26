using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using MiningObservatory.DAL.Entities;

namespace MiningObservatory.Web.Services;

/// <summary>
/// Cookie sign-in mirroring <see cref="MiningObservatory.DAL.Identity.Services.AuthService.GetTokenAsync"/> validation without issuing JWT.
/// </summary>
public class CookieSignInService : ICookieSignInService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHostEnvironment _environment;

    public CookieSignInService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHostEnvironment environment)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _environment = environment;
    }

    public async Task<CookieSignInResult> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, password))
            return CookieSignInResult.Failed("البريد الإلكتروني أو كلمة المرور غير صحيحة!");

        if (!_environment.IsDevelopment() && !await _userManager.IsEmailConfirmedAsync(user))
            return CookieSignInResult.Failed("يرجى تأكيد بريدك الإلكتروني قبل تسجيل الدخول.");

        if (user.IsBanned)
            return CookieSignInResult.Failed("عذرًا، تم حظر حسابك. يُرجى التواصل مع فريق الدعم للحصول على مزيد من التفاصيل.");

        var uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
        user.LastLoginDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, uaeTimeZone);
        user.LoginCount += 1;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var additionalClaims = new[]
        {
            new Claim("uid", user.Id)
        };

        await _signInManager.SignOutAsync();
        await _signInManager.SignInWithClaimsAsync(user, rememberMe, additionalClaims);

        return CookieSignInResult.Ok(roles.ToList());
    }

    public Task SignOutAsync() => _signInManager.SignOutAsync();

    public Task<ApplicationUser?> GetCurrentUserAsync() => _userManager.GetUserAsync(_signInManager.Context.User);
}
