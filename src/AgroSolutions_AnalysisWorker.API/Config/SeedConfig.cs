using AgroSolutions_AnalysisWorker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions_AnalysisWorker.API.Config;

public static class SeedConfig
{
    public static async Task EnsureMigrationsAplied(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;
        var dbContext = services.GetRequiredService<AgroSolutionsAnalysisWorkerDbContext>();

        var enviroment = services.GetRequiredService<IWebHostEnvironment>();
        var logger = services.GetRequiredService<ILogger<AgroSolutionsAnalysisWorkerDbContext>>();
        
        if (!enviroment.IsDevelopment())
        {
            try
            {
                logger.LogInformation("Verifying and applying database migrations...");
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Database migrations successfully applied.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while applying database migrations.");
            }

        }
        else
        {
            logger.LogInformation("Development environment detected. Skipping automatic database migration.");
        }
    }
}