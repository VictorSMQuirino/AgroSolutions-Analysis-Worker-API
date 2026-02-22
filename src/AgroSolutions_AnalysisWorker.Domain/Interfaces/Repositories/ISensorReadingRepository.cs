using AgroSolutions_AnalysisWorker.Domain.Entities;

namespace AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;

public interface ISensorReadingRepository : IBaseRepository<SensorReading>
{
    Task<ICollection<SensorReading>> GetSensorReadingsSinceAsync(Guid fieldId, int sinceHours);
}
