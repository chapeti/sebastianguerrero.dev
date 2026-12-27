namespace SebastianGuerrero;

public static class SecurityHeaders
{
    /// <summary>
    /// Adds security headers to every response, including static files.
    /// The policy allows exactly the hosts the page uses today.
    /// </summary>
    public const string ContentSecurityPolicy =
        "default-src 'self'; "
        // 'unsafe-inline' is required because Google Analytics injects inline scripts
        // at runtime; any hash listed next to it would be ignored by browsers.
        + "script-src 'self' 'unsafe-inline' https://www.googletagmanager.com https://www.google-analytics.com "
        + "https://assets.calendly.com https://static.cloudflareinsights.com; "
        + "style-src 'self' 'unsafe-inline' https://assets.calendly.com; "
        + "img-src 'self' data: https:; "
        + "media-src 'self'; "
        + "font-src 'self'; "
        + "connect-src 'self' https://www.google-analytics.com https://region1.google-analytics.com "
        + "https://www.googletagmanager.com https://assets.calendly.com; "
        // Calendly loads its assets from assets.calendly.com but embeds the scheduling page from calendly.com.
        // Portfolio videos are embedded from www.youtube.com (see personal.js).
        + "frame-src https://assets.calendly.com https://calendly.com https://www.youtube.com; "
        + "frame-ancestors 'none'; "
        + "base-uri 'self'; "
        + "form-action 'self'; "
        + "object-src 'none'";

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;

                headers.XContentTypeOptions = "nosniff";
                headers.XFrameOptions = "DENY";
                headers["X-XSS-Protection"] = "0";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
                headers["Content-Security-Policy"] = ContentSecurityPolicy;

                return Task.CompletedTask;
            });

            await next();
        });
}
