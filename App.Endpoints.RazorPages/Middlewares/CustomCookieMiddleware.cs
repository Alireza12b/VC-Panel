namespace App.Endpoints.RazorPages.Middlewares
{
    public class CustomCookieMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomCookieMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            string country = context.Request.Headers["CF-IPCountry"];
            string targetLanguage = string.IsNullOrEmpty(country) || !country.Equals("IR", StringComparison.OrdinalIgnoreCase) ? "en" : "fa";

            context.Items["CustomLoginPath"] = $"/{targetLanguage}/login";

            await _next(context);
        }
    }
}
