using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Sinks.SystemConsole.Themes;
using Landing.Api.Logging;

namespace Landing.Api
{
    public static class LoggingConfiguration
    {
        public static Action<HostBuilderContext, LoggerConfiguration> ConfigureLogger => (context, configuration) =>
        {
            var environment = context.HostingEnvironment;

            const string outputTemplate =
                "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} | {ApplicationName} {Environment} {MachineName} {ThreadId}{NewLine}{Exception}";

            configuration
                .Enrich.FromLogContext()
                .Enrich.WithExceptionDetails()
                .WriteTo.Console(
                    formatter: new ColoredLogFormatter()
                )
                .WriteTo.File(
                    "logs/log-.txt",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate,
                    retainedFileCountLimit: 31
                )

                .MinimumLevel.Override("Landing", LogEventLevel.Information)

                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)

                .MinimumLevel.Override("Microsoft.AspNetCore.StaticFiles", LogEventLevel.Error)
                .MinimumLevel.Override("Microsoft.AspNetCore.HttpsPolicy", LogEventLevel.Error)

                .MinimumLevel.Information();
        };
    }
}
