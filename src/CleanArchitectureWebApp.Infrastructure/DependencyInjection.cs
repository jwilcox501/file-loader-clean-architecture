using CleanArchitectureWebApp.Application.Abstractions;
using CleanArchitectureWebApp.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureWebApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IFileAnalysisService, FileAnalysisService>();
        services.AddScoped<IGreetingService, GreetingService>();

        return services;
    }
}
