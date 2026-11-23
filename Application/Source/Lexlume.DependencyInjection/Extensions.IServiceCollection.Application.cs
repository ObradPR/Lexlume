using FluentValidation;
using Lexlume.Application;
using Lexlume.Application.BusinessLogic._Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Lexlume.DependencyInjection;

public static partial class Extensions
{
    private static IServiceCollection ApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(IApplicationAssemblyMarker).Assembly;

        services.AddLogging();
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddAutoMapper(cfg => { }, assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.ApplicationPipelineBehaviors();

        return services;
    }

    private static IServiceCollection ApplicationPipelineBehaviors(this IServiceCollection services)
    {
        services.REMOVED(typeof(REMOVED), typeof(ValidationBehavior<,>));
        services.REMOVED(typeof(REMOVED), typeof(LoggingBehavior<,>));
        services.REMOVED(typeof(REMOVED), typeof(PerformanceMonitoringBehavior<,>));

        return services;
    }
}