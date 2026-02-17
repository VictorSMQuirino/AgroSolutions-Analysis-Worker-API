using AgroSolutions_AnalysisWorker.API.Responses.SensorReading;
using AgroSolutions_AnalysisWorker.Domain.DTO;

namespace AgroSolutions_AnalysisWorker.API.Converters;

public static class SensorReadingConverter
{
    public static SensorReadingResponse ToResponse(this GetSensorReadingByIdDto reading)
        => new (reading.Id, reading.FieldId, reading.ReadingDateTime, reading.SoilMoisture, reading.Temperature, reading.Humidity);
    
    public static ICollection<SensorReadingResponse> ToResponse(this IEnumerable<GetSensorReadingByIdDto> readings)
        => readings.Select(r => r.ToResponse()).ToList();
}