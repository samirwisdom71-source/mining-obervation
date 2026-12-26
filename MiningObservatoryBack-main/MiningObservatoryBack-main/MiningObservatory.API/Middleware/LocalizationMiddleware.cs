namespace MiningObservatory.API.Middleware
{
    public class LocalizationMiddleware
    {
        private readonly RequestDelegate _next;

        public LocalizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Get the language from the "Accept-Language" header or default to "en"
            var userLang = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
            context.Items["UserLanguage"] = userLang;
            await _next(context);
        }
    }
}

