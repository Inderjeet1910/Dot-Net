namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;

        // Valid tokens for demonstration purposes
        private static readonly HashSet<string> ValidTokens = new()
        {
            "admin-token-123",
            "hr-token-456",
            "user-token-789"
        };

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip auth for Swagger endpoints
            var path = context.Request.Path.Value ?? "";
            if (path.StartsWith("/swagger") || path.StartsWith("/favicon"))
            {
                await _next(context);
                return;
            }

            // Check for Authorization header
            if (!context.Request.Headers.TryGetValue("Authorization", out var tokenHeader))
            {
                _logger.LogWarning("Request rejected: Missing Authorization header.");
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", message = "Authorization header is missing." });
                return;
            }

            var token = tokenHeader.ToString().Replace("Bearer ", "").Trim();

            if (!ValidTokens.Contains(token))
            {
                _logger.LogWarning("Request rejected: Invalid token.");
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", message = "Invalid token." });
                return;
            }

            _logger.LogInformation("Request authenticated successfully.");
            await _next(context);
        }
    }
}