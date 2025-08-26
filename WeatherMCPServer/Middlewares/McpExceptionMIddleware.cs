using Microsoft.AspNetCore.Http;
using Serilog;
namespace WeatherMCPServer.Middlewares;

public class McpExceptionMiddleware
{
    private readonly ILogger _logger;

    private readonly RequestDelegate _next;
    public McpExceptionMiddleware(RequestDelegate next, ILogger logger)
    {
        _logger = logger;
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.Error(ex.Message);
            await context.Response.WriteAsync(ex.Message);
        }
        _logger.Information($"Request IP: {context?.Connection?.RemoteIpAddress?.ToString() ?? "unknown"} was completed.");
    }
}
