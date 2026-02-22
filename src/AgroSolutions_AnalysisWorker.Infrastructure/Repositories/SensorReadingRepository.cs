using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions_AnalysisWorker.Infrastructure.Repositories;

public class SensorReadingRepository(AgroSolutionsAnalysisWorkerDbContext context)
    : BaseRepository<SensorReading>(context), ISensorReadingRepository
{
    public async Task<ICollection<SensorReading>> GetSensorReadingsSinceAsync(Guid fieldId, int sinceHours)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(sr => sr.FieldId == fieldId && sr.ReadingDateTime >= DateTime.UtcNow.AddHours(-sinceHours))
            .OrderByDescending(r => r.ReadingDateTime)
            .ToListAsync();
    }
}
