namespace WhatsAppNotificationAPI.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger,
            IWebHostEnvironment env
        )
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            _logger.LogInformation(
                "HTTP {Method} {Path} from {IP}",
                request.Method,
                request.Path,
                context.Connection.RemoteIpAddress
            );

            if (request.QueryString.HasValue)
            {
                _logger.LogInformation("Query: {QueryString}", request.QueryString.Value);
            }

            //if (
            //    _env.IsDevelopment()
            //    && request.ContentLength > 0
            //    && request.Method != HttpMethods.Get
            //)
            //{
            //    await LogRequestBody(request);
            //}

            if (request.ContentLength > 0 && request.Method != HttpMethods.Get)
            {
                await LogRequestBody(request);
            }

            await _next(context);

            _logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode}",
                request.Method,
                request.Path,
                context.Response.StatusCode
            );
        }

        public async Task LogRequestBody(HttpRequest request)
        {
            request.EnableBuffering();
            if (request.ContentLength > 10000) //10kb limit
            {
                _logger.LogInformation(
                    "Request body too large to log ({Size} bytes)",
                    request.ContentLength
                );
                return;
            }

            try
            {
                using var reader = new StreamReader(
                    request.Body,
                    encoding: System.Text.Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    bufferSize: 4096,
                    leaveOpen: true
                );

                var body = await reader.ReadToEndAsync();
                request.Body.Position = 0; // Reset for next middleware

                _logger.LogInformation("Request Body: {Body}", body);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to log request body");
            }
        }
    }
}
