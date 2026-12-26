using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiningObservatory.API.Helper;
using MiningObservatory.API.Middleware;
using MiningObservatory.API.notifications;
using MiningObservatory.BLL;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.BLL.DTOs.Email;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using MiningObservatory.DAL.Identity.Models;
using MiningObservatory.DAL.Models;
using System.Text;

namespace MiningObservatory.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //builder.WebHost.UseKestrel();

            // Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddBLLServices(builder.Configuration);
            builder.Services.AddDALServices(builder.Configuration);
            builder.Services.AddHttpContextAccessor();

            builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
            builder.Services.Configure<AlgoliaConfigCustom>(builder.Configuration.GetSection("AlgoliaConfig"));
            builder.Services.Configure<CloudflareTurnstileOptions>( builder.Configuration.GetSection("CloudflareTurnstile"));




            builder.Services.AddDbContext<ApplicationContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                 .AddEntityFrameworkStores<ApplicationContext>()
                 .AddDefaultTokenProviders();

            // Configure Rate Limiting
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("fixed", limiterOptions =>
                {
                    limiterOptions.Window = TimeSpan.FromSeconds(10);  // Time window of 10 seconds
                    limiterOptions.PermitLimit = 5;  // Allow only 5 requests per window
                    limiterOptions.QueueLimit = 2;  // Queue up to 2 additional requests
                });
            });
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddHttpClient();
            builder.Services.AddSignalR();

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[] { "en", "ar" };

                options.SetDefaultCulture("en"); // Default language
                options.AddSupportedCultures(supportedCultures);
                options.AddSupportedUICultures(supportedCultures);
            });
             var policy = new HeaderPolicyCollection()
             .AddDefaultFnrcSecurityHeaders()
             .AddContentSecurityPolicy(builder =>
             {
                 builder.AddDefaultSrc().Self();
                 builder.AddStyleSrc().Self().UnsafeInline();
                 builder.AddScriptSrc().Self();
                 builder.AddFontSrc().Self();
                 builder.AddImgSrc().Self().Data();
                 builder.AddMediaSrc().Self();
             })
             .RemoveServerHeader();
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", policy =>
                {
                    //todo read it from the app setting
                    policy.WithOrigins(
                        "http://localhost:4200", //development
                        "https://fmo.fnrc.gov.ae"//production
                        )


                          .AllowAnyHeader()
                            .WithExposedHeaders("Content-Disposition")
                          .AllowAnyMethod()
                          .AllowCredentials();
                   
                });
            });


            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(o =>
                {
                    o.RequireHttpsMetadata = false;
                    o.SaveToken = false;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = builder.Configuration["JWT:Issuer"],
                        ValidAudience = builder.Configuration["JWT:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
                    };
                });
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<ICacheService, InMemoryCacheService>();
            var app = builder.Build();
            app.UseHttpsRedirection();
            //app.UseSecurityHeaders(policy);
            
            app.UseStaticFiles();
            app.UseRouting(); 

            // Enable Swagger only in Development
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowSpecificOrigins");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRateLimiter(); 

            app.UseMiddleware<LocalizationMiddleware>();
            //app.Use(async (context, next) =>
            //{
            //    context.Response.Headers["Cross-Origin-Resource-Policy"] = "cross-origin";
            //    context.Response.Headers["Cross-Origin-Embedder-Policy"] = "require-corp";
            //    context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";
            //    context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
            //    context.Response.Headers["Pragma"] = "no-cache";
            //    context.Response.Headers["Expires"] = "0";

            //    await next();
            //});

            app.UseCustomExceptionHandler();
            app.MapControllers();
            app.MapHub<AppHub>("/hubs/notifications");
            app.Run();
        }
    }
}
