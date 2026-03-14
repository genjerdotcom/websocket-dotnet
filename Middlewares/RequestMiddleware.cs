using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

public class RequestMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestMiddleware> _logger;

    public RequestMiddleware(RequestDelegate next, ILogger<RequestMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = Stopwatch.GetTimestamp();
        var requestId = Guid.NewGuid().ToString().Substring(0, 8);

        context.Request.EnableBuffering();
        using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;

        // Masking password sederhana
        var maskedBody = Regex.Replace(body, "(\"password\"\\s*:\\s*\")([^\"]+)(\")", "$1******$3", RegexOptions.IgnoreCase);

        using (_logger.BeginScope(new Dictionary<string, object> { ["RequestId"] = requestId, ["Body"] = maskedBody }))
        {
            try {
                await _next(context);
            } finally {
                var elapsed = Stopwatch.GetElapsedTime(startTime).TotalMilliseconds;
                var code = context.Response.StatusCode;
                
                if (code >= 500) _logger.LogError("Finish {Method} {Path} -> {Code} in {Duration}ms", context.Request.Method, context.Request.Path, code, elapsed);
                else if (code >= 400) _logger.LogWarning("Finish {Method} {Path} -> {Code} in {Duration}ms", context.Request.Method, context.Request.Path, code, elapsed);
                else _logger.LogInformation("Finish {Method} {Path} -> {Code} in {Duration}ms", context.Request.Method, context.Request.Path, code, elapsed);
            }
        }
    }
}