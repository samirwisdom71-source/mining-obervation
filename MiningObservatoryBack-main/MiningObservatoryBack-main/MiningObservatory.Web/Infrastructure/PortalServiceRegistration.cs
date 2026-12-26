using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Services;
using MiningObservatory.Web.Infrastructure.Portal.Interop;
using MiningObservatory.Web.Services.Portal;

namespace MiningObservatory.Web.Infrastructure;

public static class PortalServiceRegistration
{
    public static IServiceCollection AddPortalInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ICacheService, InMemoryCacheService>();
        services.AddScoped<IPortalCmsService, PortalCmsService>();
        services.AddScoped<IPortalHeroVideoService, PortalHeroVideoService>();
        services.AddScoped<IPortalMineralsAdminService, PortalMineralsAdminService>();
        services.AddScoped<IPortalStudiesAdminService, PortalStudiesAdminService>();
        services.AddScoped<IPortalNewsAdminService, PortalNewsAdminService>();
        services.AddScoped<IPortalCompaniesAdminService, PortalCompaniesAdminService>();
        services.AddScoped<IPortalInvestmentsAdminService, PortalInvestmentsAdminService>();
        services.AddScoped<IPortalInquiriesAdminService, PortalInquiriesAdminService>();
        services.AddScoped<IPortalMapsAdminService, PortalMapsAdminService>();

        services.AddScoped<IPortalNavigationService, PortalNavigationService>();
        services.AddScoped<IPortalBreadcrumbService, PortalBreadcrumbService>();
        services.AddScoped<IToastService, ToastService>();
        services.AddScoped<IModalService, ModalService>();
        services.AddScoped<IPortalLoadingService, PortalLoadingService>();
        services.AddScoped<IPortalNotificationService, PortalNotificationService>();

        services.AddScoped<EChartsInterop>();
        services.AddScoped<LeafletInterop>();
        services.AddScoped<MapLibreInterop>();
        services.AddScoped<RichTextEditorInterop>();
        services.AddScoped<FilePreviewInterop>();

        return services;
    }
}
