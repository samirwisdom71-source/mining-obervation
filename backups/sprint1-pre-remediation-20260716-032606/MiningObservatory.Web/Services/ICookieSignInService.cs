using MiningObservatory.DAL.Entities;

namespace MiningObservatory.Web.Services;

public interface ICookieSignInService
{
    Task<CookieSignInResult> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default);
    Task SignOutAsync();
    Task<ApplicationUser?> GetCurrentUserAsync();
}
