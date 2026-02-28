using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Shared.Extensions;

public static class ConfigurationExtensions
{
    public static void AddConfiguration(this IConfigurationManager configuration, IWebHostEnvironment env)
    {
        var getCurrentDirectory = Directory.GetCurrentDirectory();
        var getUntilSrcFolder = getCurrentDirectory[..getCurrentDirectory.LastIndexOf("src", StringComparison.Ordinal)];
        var baseSharedJsonPath = Path.Combine(getUntilSrcFolder, "src/appsettings.shared.json");
        configuration.AddJsonFile(baseSharedJsonPath, optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.Development.json",
                optional: true, reloadOnChange: true);
    }
}