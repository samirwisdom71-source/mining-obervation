using Microsoft.AspNetCore.Localization;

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
        if (builder.Environment.IsDevelopment())
            options.DetailedErrors = true;
    });



builder.Services.AddCascadingAuthenticationState();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    await DataSeeder.EnsureDevelopmentUsersAsync(userManager, roleManager, db, resetPassword: true);
}

if (!app.Environment.IsDevelopment())

{

    app.UseExceptionHandler("/Public/Home/Error");

}



app.UsePhase7ProductionMiddleware();

app.UseHttpsRedirection();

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


