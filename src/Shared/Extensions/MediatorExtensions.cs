using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shared.Behaviours;

namespace Shared.Extensions;

public static class MediatorExtensions
{
    public static IServiceCollection AddMediator(this IServiceCollection services, params System.Reflection.Assembly[] assemblies)
    {
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssemblies(assemblies);
                configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            });
            return services;
    }
}