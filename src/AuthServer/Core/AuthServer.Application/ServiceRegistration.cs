using Microsoft.Extensions.DependencyInjection;
using Shared.Extensions;

namespace AuthServer.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddMediator(typeof(ServiceRegistration).Assembly);
        return services;
    }
}