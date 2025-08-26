using Serilog;

namespace WeatherMCPServer.Helpers;

public static class LoggerConfigHelpers
{
    static readonly string traceFilePath = Environment.GetEnvironmentVariable("LOG_FILE_PATH_TARCE") ?? "./traceLog.txt";
    static readonly string debugFilePath = Environment.GetEnvironmentVariable("LOG_FILE_PATH_DEBUG") ?? "./debug.txt";
    static readonly string infoFilePath = Environment.GetEnvironmentVariable("LOG_FILE_PATH_INFO") ?? "./info.txt";
    static readonly string warningFilePath = Environment.GetEnvironmentVariable("LOG_FILE_PATH_WARNING") ?? "./warning.txt";
    static readonly string errorFilePath = Environment.GetEnvironmentVariable("LOG_FILE_PATH_ERROR") ?? "./error.txt";
    static readonly string criticalFilePath = Environment.GetEnvironmentVariable("LOG_FILE_PATH_CRITICAL") ?? "./critical.txt";
    public static ILogger FileLoggerConfiguration => new LoggerConfiguration()
    .MinimumLevel.Verbose()
    .WriteTo.File(
        traceFilePath,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Verbose,
        rollingInterval: RollingInterval.Day)
    .WriteTo.File(
        debugFilePath,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Debug,
        rollingInterval: RollingInterval.Day)
    .WriteTo.File(
        infoFilePath,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
        rollingInterval: RollingInterval.Day)
    .WriteTo.File(
        warningFilePath,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Warning,
        rollingInterval: RollingInterval.Day)
    .WriteTo.File(
        errorFilePath,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error,
        rollingInterval: RollingInterval.Day)
    .WriteTo.File(
        criticalFilePath,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Fatal,
        rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();
}