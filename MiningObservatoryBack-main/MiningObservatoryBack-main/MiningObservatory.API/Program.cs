using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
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
using Microsoft.Extensions.Logging;

namespace MiningObservatory.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")))
            {
                builder.WebHost.UseUrls("http://0.0.0.0:5000");
            }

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




            builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        // تفعيل إعادة المحاولة تلقائياً مع Timeout أعلى للاستعلامات التقيلة
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null);
                        sqlOptions.CommandTimeout(180);
                    }));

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

            var corsOrigins = builder.Configuration
                .GetSection("AllowedOrigins:AllowedOrigins")
                .Get<string[]>() ?? Array.Empty<string>();

            if (builder.Environment.IsDevelopment())
            {
                corsOrigins = corsOrigins
                    .Concat(new[]
                    {
                        "http://localhost:4200",
                        "http://localhost:5102",
                        "http://localhost:5173",
                        "http://136.243.112.205"
                    })
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", policy =>
                {
                    policy.WithOrigins(corsOrigins)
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

            if (app.Configuration.GetValue<bool>("ApiProduction:UseForwardedHeaders"))
            {
                var forwardedHeaders = new ForwardedHeadersOptions
                {
                    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
                };

                var knownProxies = app.Configuration
                    .GetSection("ApiProduction:KnownProxies")
                    .Get<string[]>() ?? Array.Empty<string>();

                foreach (var proxy in knownProxies)
                {
                    if (System.Net.IPAddress.TryParse(proxy, out var ip))
                    {
                        forwardedHeaders.KnownProxies.Add(ip);
                    }
                }

                if (knownProxies.Length == 0)
                {
                    forwardedHeaders.KnownNetworks.Clear();
                    forwardedHeaders.KnownProxies.Clear();
                }

                app.UseForwardedHeaders(forwardedHeaders);
            }

            // Test database connection at startup and log detailed errors
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                    
                    logger.LogInformation("Testing database connection...");
                    logger.LogInformation("Connection String: {ConnectionString}", 
                        builder.Configuration.GetConnectionString("DefaultConnection")?.Replace("Password=.*;", "Password=***;"));
                    
                    // Try to connect
                    var canConnect = dbContext.Database.CanConnect();
                    if (canConnect)
                    {
                        logger.LogInformation("✅ Database connection successful!");
                        MiningObservatory.DAL.Helper.CmsSchemaBootstrap.EnsureAsync(dbContext).GetAwaiter().GetResult();
                    }
                    else
                    {
                        logger.LogError("❌ Database connection failed - CanConnect() returned false");
                    }
                }
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "❌ CRITICAL: Database connection test failed!");
                logger.LogError("Inner Exception: {InnerException}", ex.InnerException?.Message);
                logger.LogError("Stack Trace: {StackTrace}", ex.StackTrace);
                // Don't throw here - let the app start and show errors in API calls
            }
            if (!app.Configuration.GetValue<bool>("ApiProduction:UseForwardedHeaders"))
            {
                app.UseHttpsRedirection();
            }

            app.UseStaticFiles();
            app.UseRouting();

            var enableSwagger = app.Environment.IsDevelopment()
                || app.Configuration.GetValue<bool>("FeatureFlags:EnableSwagger");

            if (enableSwagger)
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Mining Observatory API v1");
                    options.RoutePrefix = "swagger";
                });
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
