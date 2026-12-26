using System.Text.Json;
using Microsoft.Extensions.Options;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Services;

public class TurnstileVerifier : ITurnstileVerifier
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly CloudflareTurnstileOptions _options;
    private readonly IHostEnvironment _environment;

    public TurnstileVerifier(
        IHttpClientFactory httpClientFactory,
        IOptions<CloudflareTurnstileOptions> options,
        IHostEnvironment environment)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _environment = environment;
    }

    public async Task<bool> VerifyAsync(string? token, string? remoteIp, CancellationToken cancellationToken = default)
    {
        if (_environment.IsDevelopment() &&
            (string.IsNullOrEmpty(token) || string.Equals(token, "bypass", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(token))
            return false;

        var client = _httpClientFactory.CreateClient(nameof(TurnstileVerifier));
        var values = new Dictionary<string, string>
        {
            { "secret", _options.SecretKey },
            { "response", token }
        };

        if (!string.IsNullOrEmpty(remoteIp))
            values.Add("remoteip", remoteIp);

        using var content = new FormUrlEncodedContent(values);
        using var response = await client.PostAsync(
            "https://challenges.cloudflare.com/turnstile/v0/siteverify",
            content,
            cancellationToken);

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonSerializer.Deserialize<TurnstileResponse>(json);
        return result?.success == true;
    }
}
