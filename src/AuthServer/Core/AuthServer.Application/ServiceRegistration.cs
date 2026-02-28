using System.Reflection;
using AuthServer.Application.Interfaces.Services;
using AuthServer.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Shared.Extensions;

namespace AuthServer.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddMediator(Assembly.GetExecutingAssembly());    
        services.AddScoped<ITokenService, TokenService>();
        return services;
    }
}