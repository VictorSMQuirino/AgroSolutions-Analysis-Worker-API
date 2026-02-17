using AgroSolutions_AnalysisWorker.Application.Events;
using AgroSolutions_AnalysisWorker.Domain.DTO;
using AgroSolutions_AnalysisWorker.Domain.Entities;

namespace AgroSolutions_AnalysisWorker.Application.Converters;

public static class SensorReadingConverter
{
    public static SensorReading ToEntity(this SensorReadingDto dto)
        => new SensorReading
        {
            Id = Guid.NewGuid(),
            FieldId = dto.FieldId,
            ReadingDateTime = dto.ReadingDateTime,
            SoilMoisture = dto.SoilMoisture,
            Temperature = dto.Temperature,
            Humidity = dto.Humidity
        };
    
    public static SensorReadingDto ToDto(this SensorDataIntegrationEvent @event) 
        => new (@event.FieldId, @event.Timestamp, @event.SoilMoisture, @event.Temperature, @event.Humidity);
}
