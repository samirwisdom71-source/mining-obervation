using System.Net;
using System.Text.Json;
using MiningObservatory.DAL.Exceptions;
using MiningObservatory.Web.Infrastructure.Monitoring;

namespace MiningObservatory.Web.Infrastructure.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);
            var diagnostics = context.RequestServices.GetService<IOperationalDiagnostics>();
            diagnostics?.LogPortalException(ex, context.Request.Path);
            await WriteErrorResponseAsync(context, ex);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, Exception ex)
    {
        if (context.Response.HasStarted)
            throw ex;

        var (status, message) = ex switch
        {
            NotFoundException n => (HttpStatusCode.NotFound, n.Message),
            BadRequestException b => (HttpStatusCode.BadRequest, b.Message),
            ValidationCustomException v => (HttpStatusCode.BadRequest, string.Join("; ", v.ValdationErrors)),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = (int)status;
        if (context.Request.Path.StartsWithSegments("/api") ||
            context.Request.Headers.Accept.Any(a => a?.Contains("application/json") == true))
        {
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = message }));
            return;
        }

        context.Response.Redirect($"/Public/Home/Error?code={(int)status}");
    }
}
