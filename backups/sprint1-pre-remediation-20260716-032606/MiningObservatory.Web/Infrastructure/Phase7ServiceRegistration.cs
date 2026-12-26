using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MiningObservatory.DAL.Data;
using MiningObservatory.Web.Infrastructure.Health;
using MiningObservatory.Web.Infrastructure.Monitoring;
using MiningObservatory.Web.Infrastructure.Production;
using MiningObservatory.Web.Infrastructure.Qa;

namespace MiningObservatory.Web.Infrastructure;

public static class Phase7ServiceRegistration
{
    public static IServiceCollection AddPhase7ProductionReadiness(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        services.Configure<WebProductionOptions>(configuration.GetSection(WebProductionOptions.SectionName));
        services.Configure<FeatureFlagsOptions>(configuration.GetSection(FeatureFlagsOptions.SectionName));
        services.Configure<TelemetryOptions>(configuration.GetSection(TelemetryOptions.SectionName));

        services.AddSingleton<IOperationalDiagnostics, OperationalDiagnostics>();
        services.AddScoped<IRouteVerificationService, RouteVerificationService>();
        services.AddScoped<IPortalAuthVerificationService, PortalAuthVerificationService>();
        services.AddScoped<IUploadVerificationService, UploadVerificationService>();
        services.AddScoped<ILocalizationVerificationService, LocalizationVerificationService>();

        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationContext>("database", failureStatus: HealthStatus.Unhealthy)
            .AddCheck<AlgoliaConfigurationHealthCheck>("algolia_config", failureStatus: HealthStatus.Degraded)
            .AddCheck<UploadStorageHealthCheck>("upload_storage", failureStatus: HealthStatus.Degraded);

        ConfigureSecureCookies(services, environment);
        ConfigureForwardedHeaders(services, configuration);
        ConfigureLogging(configuration);
        RegisterTelemetryScaffold(services, configuration);

        return services;
    }

    public static WebApplication UsePhase7ProductionMiddleware(this WebApplication app)
    {
        var production = app.Configuration.GetSection(WebProductionOptions.SectionName).Get<WebProductionOptions>()
                         ?? new WebProductionOptions();

        if (production.UseForwardedHeaders)
            app.UseForwardedHeaders();

        if (production.EnforceHttps && !app.Environment.IsDevelopment())
            app.UseHsts();

        return app;
    }

    public static WebApplication MapPhase7Endpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = HealthCheckResponseWriter.WriteMinimalAsync
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = _ => true,
            ResponseWriter = HealthCheckResponseWriter.WriteDetailedAsync
        });

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = HealthCheckResponseWriter.WriteDetailedAsync
        });

        return app;
    }

    private static void ConfigureSecureCookies(IServiceCollection services, IWebHostEnvironment environment)
    {
        if (environment.IsDevelopment())
            return;

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
        });
    }

    private static void ConfigureForwardedHeaders(IServiceCollection services, IConfiguration configuration)
    {
        var production = configuration.GetSection(WebProductionOptions.SectionName).Get<WebProductionOptions>()
                         ?? new WebProductionOptions();
        if (!production.UseForwardedHeaders)
            return;

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
            options.KnownNetworks.Clear();
            options.KnownProxies.Clear();
            foreach (var proxy in production.KnownProxies)
            {
                if (System.Net.IPAddress.TryParse(proxy, out var ip))
                    options.KnownProxies.Add(ip);
            }
        });
    }

    private static void ConfigureLogging(IConfiguration configuration)
    {
        // Structured categories for operations — extend with Serilog / App Insights sink in production.
        // See appsettings.Production.json LogLevel overrides.
    }

    private static void RegisterTelemetryScaffold(IServiceCollection services, IConfiguration configuration)
    {
        var telemetry = configuration.GetSection(TelemetryOptions.SectionName).Get<TelemetryOptions>() ?? new TelemetryOptions();
        var flags = configuration.GetSection(FeatureFlagsOptions.SectionName).Get<FeatureFlagsOptions>() ?? new FeatureFlagsOptions();

        if (!telemetry.Enabled && !flags.EnableTelemetry)
            return;

        // Scaffold: add package Microsoft.ApplicationInsights.AspNetCore and:
        // services.AddApplicationInsightsTelemetry(configuration["ApplicationInsights:ConnectionString"]);
        // Or OpenTelemetry: OpenTelemetry.Extensions.Hosting + Instrumentation.AspNetCore
    }
}
