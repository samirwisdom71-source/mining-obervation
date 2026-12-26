using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Logging;

using Microsoft.AspNetCore.Mvc.Razor;

using MiningObservatory.Web.Components;

using MiningObservatory.Web.Hub;

using MiningObservatory.Web.Infrastructure;

using Microsoft.AspNetCore.Identity;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Helper;
using MiningObservatory.Web.Infrastructure.Middleware;



var builder = WebApplication.CreateBuilder(args);



builder.Services.AddWebApplicationServices(builder.Configuration);

builder.Services.AddPhase7Services(builder.Configuration, builder.Environment);



builder.Services.AddControllersWithViews()

    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)

    .AddDataAnnotationsLocalization();



builder.Services.AddRazorComponents()

    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });



builder.Services.AddCascadingAuthenticationState();



var app = builder.Build();

{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    var startupLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    try
    {
        await CmsSchemaBootstrap.EnsureAsync(db);
    }
    catch (Exception ex)
    {
        startupLogger.LogError(ex, "Failed to ensure SiteContentAssets/UiLabelSettings on the target database");
        if (app.Environment.IsDevelopment())
            throw;
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await DataSeeder.EnsureRolesAsync(roleManager);

    if (app.Environment.IsDevelopment())
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await DataSeeder.EnsureDevelopmentUsersAsync(userManager, roleManager, db, resetPassword: true);
    }
}

if (!app.Environment.IsDevelopment())

{

    app.UseExceptionHandler("/Public/Home/Error");

}



app.UsePhase7ProductionMiddleware();

app.UseHttpsRedirection();

app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseResponseCaching();

app.UseMiddleware<LegacyRouteRedirectMiddleware>();

app.UseRouting();



var localizationOptions = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<RequestLocalizationOptions>>().Value;

app.UseRequestLocalization(localizationOptions);

app.UseAcceptLanguageHeader();



app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();



app.MapStaticAssets();

app.MapPhase7Endpoints();
app.MapControllers();

app.MapControllerRoute(

        name: "areas",

        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")

    .WithStaticAssets();



app.MapControllerRoute(

        name: "default",

        pattern: "{controller=Home}/{action=Index}/{id?}",

        defaults: new { area = "Public", controller = "Home", action = "Index" })

    .WithStaticAssets();



app.MapRazorComponents<App>()

    .AddInteractiveServerRenderMode();



app.MapHub<PortalNotificationHub>("/hubs/portal-notifications");



app.Run();

public partial class Program { }


