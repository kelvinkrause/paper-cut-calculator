using System.Globalization;

namespace PaperCutCalculator.API.Middleware
{
    public class CultureMiddleware
    {
        private readonly RequestDelegate _next;
        public CultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var supportedLanguages = CultureInfo.GetCultures(CultureTypes.AllCultures);

            var requestCulture = context.Request.Headers.AcceptLanguage.FirstOrDefault();

            var culture = new CultureInfo("en");

            if(!string.IsNullOrWhiteSpace(requestCulture) 
                && supportedLanguages.Any(x => x.Name.Equals(requestCulture)))
            {
                culture = new CultureInfo(requestCulture);
            }

            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            await _next(context);
        }
    }
}
