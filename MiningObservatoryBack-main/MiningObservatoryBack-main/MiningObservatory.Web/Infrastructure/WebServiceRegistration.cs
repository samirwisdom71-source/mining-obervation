using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.BLL;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.DAL;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.Web.Services;

namespace MiningObservatory.Web.Infrastructure;

public static class WebServiceRegistration
{
    public static IServiceCollection AddWebApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddBLLServices(configuration);
        services.AddDALServices(configuration);

        services.Configure<JWT>(configuration.GetSection("JWT"));
        services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.Configure<CloudflareTurnstileOptions>(configuration.GetSection("CloudflareTurnstile"));

        void ConfigureApplicationContext(DbContextOptionsBuilder options) =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                    sqlOptions.CommandTimeout(180);
                });

        services.AddDbContext<ApplicationContext>(ConfigureApplicationContext);
        services.AddDbContextFactory<ApplicationContext>(ConfigureApplicationContext, ServiceLifetime.Scoped);

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<ApplicationContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "MiningObservatory.Auth";
            options.LoginPath = "/Account/Auth/Login";
            options.LogoutPath = "/Account/Auth/Logout";
            options.AccessDeniedPath = "/Account/Auth/AccessDenied";
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromDays(14);
        });

        services.AddAuthentication();
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthPolicies.PortalAccess, policy =>
                policy.RequireRole(AuthRoles.Admin, AuthRoles.DataEntry, AuthRoles.University, AuthRoles.CRU));

            options.AddPolicy(AuthPolicies.AccountManagement, policy =>
                policy.RequireRole(AuthRoles.Admin, AuthRoles.AccountManager));

            options.AddPolicy(AuthPolicies.CompanyProfile, policy =>
                policy.RequireRole(AuthRoles.Company, AuthRoles.Admin, AuthRoles.AccountManager));
        });

        services.AddHttpClient();
        services.AddHttpClient(nameof(Controllers.HeroMediaController))
            .ConfigureHttpClient(c => c.Timeout = TimeSpan.FromMinutes(2));
        services.AddHttpClient(nameof(TurnstileVerifier));
        services.AddScoped<ITurnstileVerifier, TurnstileVerifier>();
        services.AddScoped<ICookieSignInService, CookieSignInService>();
        services.AddScoped<IPublicContentLoader, PublicContentLoader>();
        services.AddSingleton<IPublicMediaResolver, PublicMediaResolver>();
        services.AddScoped<ISiteContentService, SiteContentService>();
        services.AddPortalInfrastructure();
        services.AddPhase6Integrations(configuration);
        services.AddHttpContextAccessor();
        services.AddMemoryCache();
        services.AddScoped<ICacheServiceBridge, CacheServiceBridge>();
        services.AddScoped<IPublicPageComposer, PublicPageComposer>();

        services.AddLocalization();

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[] { new CultureInfo("ar"), new CultureInfo("en") };
            options.DefaultRequestCulture = new RequestCulture("ar");
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
            // Cookie + query only — do not use Accept-Language (browser "en" was overriding Arabic on every nav).
            options.RequestCultureProviders =
            [
                new CookieRequestCultureProvider(),
                new QueryStringRequestCultureProvider()
            ];
        });

        return services;
    }

    public static IServiceCollection AddPhase7Services(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddPhase7ProductionReadiness(configuration, environment);
        return services;
    }
}
