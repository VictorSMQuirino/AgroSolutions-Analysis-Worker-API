using AgroSolutions_AnalysisWorker.Application.Converters;
using AgroSolutions_AnalysisWorker.Domain.DTO;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;

namespace AgroSolutions_AnalysisWorker.Application.Services;

public class SensorReadingService : ISensorReadingService
{
    private readonly ISensorReadingRepository _repository;

    public SensorReadingService(ISensorReadingRepository repository)
    {
        _repository = repository;
    }

    public async Task SaveSensorReadingAsync(SensorReadingDto dto)
    {
        var sensorReading = dto.ToEntity();
        
        await _repository.CreateAsync(sensorReading);
    }

    public async Task<ICollection<GetSensorReadingByIdDto>> GetSensorReadingsByFieldIdAsync(Guid fieldId)
    {
        var readings = await _repository.GetListBy(r => r.FieldId == fieldId);
        
        return readings.Select(r => r.ToGetByIdDto()).ToList();
    }
}
