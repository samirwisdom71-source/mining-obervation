namespace MiningObservatory.Web.Services;

public sealed class CookieSignInResult
{
    public bool Succeeded { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();

    public static CookieSignInResult Failed(string message) =>
        new() { Succeeded = false, ErrorMessage = message };

    public static CookieSignInResult Ok(IReadOnlyList<string> roles) =>
        new() { Succeeded = true, Roles = roles };
}
