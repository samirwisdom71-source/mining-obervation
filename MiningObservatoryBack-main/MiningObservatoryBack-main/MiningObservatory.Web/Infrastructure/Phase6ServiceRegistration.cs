using Microsoft.AspNetCore.ResponseCaching;
using MiningObservatory.DAL.Models;
using MiningObservatory.Web.Hub;
using MiningObservatory.Web.Infrastructure.Audit;
using MiningObservatory.Web.Infrastructure.Upload;
using MiningObservatory.Web.Services.Portal;
using MiningObservatory.Web.Services.Search;

namespace MiningObservatory.Web.Infrastructure;

public static class Phase6ServiceRegistration
{
    public static IServiceCollection AddPhase6Integrations(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PortalUploadOptions>(configuration.GetSection(PortalUploadOptions.SectionName));
        services.Configure<AlgoliaConfigCustom>(configuration.GetSection("AlgoliaConfig"));

        services.AddResponseCaching();
        services.AddSignalR();
        services.AddHostedService<PortalNotificationPoller>();

        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IPortalJwtBridgeService, PortalJwtBridgeService>();
        services.AddScoped<IAlgoliaSearchService, AlgoliaSearchService>();

        return services;
    }
}
