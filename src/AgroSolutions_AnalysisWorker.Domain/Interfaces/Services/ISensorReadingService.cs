using AgroSolutions_AnalysisWorker.Domain.DTO;

namespace AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;

public interface ISensorReadingService
{
    Task SaveSensorReadingAsync(SensorReadingDto dto);
    Task<ICollection<GetSensorReadingByIdDto>> GetSensorReadingsByFieldIdAsync(Guid fieldId);
}