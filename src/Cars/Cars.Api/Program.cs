// See https://aka.ms/new-console-template for more information

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Shared.Authentication;
using Shared.Logging;

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Configuration
        .AddJsonFile("appsettings.shared.json", optional: false, reloadOnChange: true)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json",
            optional: true
        );


    builder.Services.AddAuthenticationExtension(builder.Configuration);
    builder.Services.AddSerilogExtensions(builder.Configuration);
    builder.Services.AddSerilog();

    // var builders = Host.CreateDefaultBuilder(args)
    //     .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); })
    //     .UseSerilog()
    //     .Build();
    var app = builder.Build();
    
    if (builder.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();
    
    Log.Warning("Car API Service starting");
    Console.Read();
}
catch (Exception e)
{
    Console.WriteLine(e);
    throw;
}