namespace WebApplication1.middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Security headers
            context.Response.Headers.Add("X-Frame-Options", "DENY");
            context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
            context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
            context.Response.Headers.Add("X-Permitted-Cross-Domain-Policies", "none");
            context.Response.Headers.Add("Feature-Policy", "geolocation 'none'; microphone 'none'; camera 'none'");

            // Content Security Policy
            var cspPolicy =
             "default-src 'self'; " +
             "script-src 'self' 'unsafe-inline' 'unsafe-eval' " +
                 "https://js.stripe.com " +
                 "https://cdnjs.cloudflare.com " +
                 "https://cdn.jsdelivr.net " +
                 "https://ajax.googleapis.com " +
                 "https://use.fontawesome.com " +
                 "https://cdn.jsdelivr.net/npm/bootstrap@5.0.0 " +
                 "https://cdn.jsdelivr.net/npm/bootstrap@5.3.3; " +
             "style-src 'self' 'unsafe-inline' " +
                 "https://cdnjs.cloudflare.com " +
                 "https://fonts.googleapis.com " +
                 "https://cdn.jsdelivr.net " +
                 "https://use.fontawesome.com; " +
             "font-src 'self' " +
                 "https://fonts.gstatic.com " +
                 "https://cdnjs.cloudflare.com " +
                 "https://cdn.jsdelivr.net " +
                 "https://use.fontawesome.com; " +
             "img-src 'self' data: https:; " +
             "connect-src 'self' https://api.stripe.com; " +
             "frame-src https://js.stripe.com https://hooks.stripe.com; " +
             "form-action 'self' https://api.stripe.com;";


            context.Response.Headers.Add("Content-Security-Policy", cspPolicy);


            await _next(context);
        }
    }

}
