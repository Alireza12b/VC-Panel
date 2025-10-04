namespace App.Endpoints.RazorPages.UI.Middlewares
{
    public class CountryRedirectionMiddleware
    {
        private readonly RequestDelegate _next;

        public CountryRedirectionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            string country = context.Request.Headers["CF-IPCountry"];
            string currentPath = context.Request.Path;

            string targetLanguage = string.IsNullOrEmpty(country) || !country.Equals("IR", StringComparison.OrdinalIgnoreCase) ? "en" : "fa";

            if (!currentPath.StartsWith("/en", StringComparison.OrdinalIgnoreCase) &&
                !currentPath.StartsWith("/img", StringComparison.OrdinalIgnoreCase) &&
                !currentPath.StartsWith("/assets", StringComparison.OrdinalIgnoreCase) &&
                !currentPath.StartsWith("/css", StringComparison.OrdinalIgnoreCase) &&
                !currentPath.StartsWith("/js", StringComparison.OrdinalIgnoreCase) &&
                !currentPath.StartsWith("/lib", StringComparison.OrdinalIgnoreCase) &&
                (currentPath != "/" && !currentPath.StartsWith("/fa", StringComparison.OrdinalIgnoreCase)))
            {
                string newPath = $"/{targetLanguage}{currentPath}";
                context.Response.Redirect(newPath, permanent: true);
                return;
            }

            await _next(context);
        }
    }
}
