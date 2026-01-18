using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Common.Presentation.Extensions;

namespace Common.Presentation;

public static class PresentationDependencyInjection
{
    public static IServiceCollection AddCommonPresentation(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddControllers().AddApplicationParts(assemblies);
        return services;
    }
}
