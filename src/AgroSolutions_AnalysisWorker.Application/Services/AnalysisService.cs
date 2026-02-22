using AgroSolutions_AnalysisWorker.Domain.DTO;
using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Exceptions;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;

namespace AgroSolutions_AnalysisWorker.Application.Services;

public class AnalysisService : IAnalysisService
{
    private readonly ISensorReadingRepository _sensorReadingRepository;

    public AnalysisService(ISensorReadingRepository sensorReadingRepository)
    {
        _sensorReadingRepository = sensorReadingRepository;
    }

    public async Task<FieldCurrentStatus> GetFieldCurrentStatusAsync(Guid fieldId, int sinceHours)
    {
        if (!await _sensorReadingRepository.ExistsBy(sr => sr.FieldId == fieldId))
            throw new NotFoundException(nameof(SensorReading), fieldId);
        
        var recentReadings = await _sensorReadingRepository.GetSensorReadingsSinceAsync(fieldId, sinceHours);

        if (recentReadings.Count == 0)
            return new(fieldId, ["No recent data"]);

        var statusMessages = new List<string>();
        
        var averageMoisture = recentReadings.Average(r => r.SoilMoisture);

        switch (averageMoisture)
        {
            case < 30:
                statusMessages.Add("Dry risk");
                break;
            case > 70:
                statusMessages.Add("Overwatering risk");
                break;
        }
        
        if (recentReadings.Any(r => r.Temperature > 35))
            statusMessages.Add("Heat stress risk");
        if (recentReadings.Any(r => r.Temperature < 5))
            statusMessages.Add("Risk of frost");
        
        if (recentReadings.Any(r => r is { Temperature: > 28.0, Humidity: > 70.0 }))
            statusMessages.Add("Favorable climatic conditions for the proliferation of fungi and pests");
        
        if (statusMessages.Count == 0)
            statusMessages.Add("Normal");
        
        return new FieldCurrentStatus(fieldId, statusMessages);
    }
}
