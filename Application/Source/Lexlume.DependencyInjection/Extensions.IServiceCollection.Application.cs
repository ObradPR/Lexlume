using FluentValidation;
using Lexlume.Application.BusinessLogic._Behaviors;
using Lexlume.Common;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Lexlume.DependencyInjection;

public static partial class Extensions
{
    private static IServiceCollection ApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.Load($"{Constants.SOLUTION_NAME}.Application");

        services.AddLogging();
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddAutoMapper(cfg => { }, assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.ApplicationPipelineBehaviors();

        return services;
    }

    private static IServiceCollection ApplicationPipelineBehaviors(this IServiceCollection services)
    {
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceMonitoringBehavior<,>));

        return services;
    }
}