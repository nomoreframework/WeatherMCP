using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Serilog;
using WeatherMCPServer.Middlewares;
using WeatherMCPServer.Tools;

var builder = WebApplication.CreateBuilder();
Log.Logger = WeatherMCPServer.Helpers.LoggerConfigHelpers.FileLoggerConfiguration;
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
var configPath = Environment.GetEnvironmentVariable("CONFIG_PATH") ?? "../appsettings.json" ??
 throw new ArgumentException("Variable with name $CONFIG_PATH not set or empty.Expected '../appsettings.json'");
var configuration = new ConfigurationBuilder()
   .AddJsonFile(configPath, optional: false, reloadOnChange: false)
   .Build();
builder.Services.AddSingleton<IConfiguration>(configuration);
builder.Services.AddSingleton(WeatherMCPServer.Helpers.LoggerConfigHelpers.FileLoggerConfiguration);
builder.Services.AddSingleton<IWeatherService<IWeatherRespounce>, WeatherService>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<WeatherTools>();

var app = builder.Build();
app.UseMiddleware<McpExceptionMiddleware>();
app.MapMcp();
app.MapGet("/mcp", () => Results.Ok("MCP HTTP server running..."));

await app.RunAsync();
