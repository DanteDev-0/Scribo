namespace Scribo.Api.MiddleWares
{
    public class AppKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string? _expectedAppKey;

        public AppKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _expectedAppKey = configuration["Security:AppKey"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            
            if (!context.Request.Path.StartsWithSegments("/api") ||
                HttpMethods.IsOptions(context.Request.Method))
            {
                await _next(context);
                return;
            }

            if (string.IsNullOrWhiteSpace(_expectedAppKey))
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("Server app key is not configured.");
                return;
            }

            if (!context.Request.Headers.TryGetValue("X-App-Key", out var providedKey) ||
                !string.Equals(providedKey.ToString(), _expectedAppKey, StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }

            await _next(context);
        }
    }
}
