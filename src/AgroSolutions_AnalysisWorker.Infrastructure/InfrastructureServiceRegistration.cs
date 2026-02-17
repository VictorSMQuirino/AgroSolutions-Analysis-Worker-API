using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Infrastructure.Data;
using AgroSolutions_AnalysisWorker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgroSolutions_AnalysisWorker.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AgroSolutionsAnalysisWorkerDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("DefaultConnection")
        ));

        services.AddScoped<ISensorReadingRepository, SensorReadingRepository>();

        return services;
    }
}
