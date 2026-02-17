using AgroSolutions_AnalysisWorker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions_AnalysisWorker.Infrastructure.Data;

public class AgroSolutionsAnalysisWorkerDbContext(DbContextOptions<AgroSolutionsAnalysisWorkerDbContext> options) : DbContext(options)
{
    public DbSet<SensorReading> SensorReadings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgroSolutionsAnalysisWorkerDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}
