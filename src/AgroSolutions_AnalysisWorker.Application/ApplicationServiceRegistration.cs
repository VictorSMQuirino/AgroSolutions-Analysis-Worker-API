using AgroSolutions_AnalysisWorker.Application.Services;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AgroSolutions_AnalysisWorker.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ISensorReadingService, SensorReadingService>();
        services.AddScoped<IAnalysisService, AnalysisService>();
            
        return services;
    }
}