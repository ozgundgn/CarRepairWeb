using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Serilog.Filters;

namespace Shared.Extensions;

public static class SerilogExtensions
{
    public static IServiceCollection AddSerilogExtensions(this IServiceCollection services,
        IConfiguration configuration)
    {
        var applicationName = AppDomain.CurrentDomain.FriendlyName;
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var seqUrl = configuration["Serilog:Url"];
        var seqApiKey = configuration["Serilog:ApiKey"];
        if (seqUrl != null)
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Verbose)
                .MinimumLevel.Override("System", LogEventLevel.Verbose)
                .Enrich.FromLogContext()
                .Filter.ByExcluding(Matching.FromSource("Microsoft.AspNetCore.StaticFiles"))
                .Enrich.WithProperty("ApplicationName", $"{applicationName} - {environment}")
                .Enrich.WithCorrelationId()
                .WriteTo.Console()
                .WriteTo.Seq(seqUrl, LogEventLevel.Information, apiKey: seqApiKey)
                .CreateLogger();
        services.AddSerilog(Log.Logger, true);
        
        return services;
    }
}