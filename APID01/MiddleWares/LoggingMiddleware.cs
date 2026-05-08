namespace APID01.MiddleWares
{
    public class LoggingMiddleware
    {
        //Any middleware must have delegate to newxt 

        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            _logger.LogInformation($"Request: {context.Request.Method} {context.Request.Path}");

            await _next(context);

            _logger.LogInformation($"Response Status: {context.Response.StatusCode}");
        }
    }
}
