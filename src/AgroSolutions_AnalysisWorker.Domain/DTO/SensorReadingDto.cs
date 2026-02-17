namespace AgroSolutions_AnalysisWorker.Domain.DTO;

public record SensorReadingDto(Guid FieldId, DateTime ReadingDateTime, double SoilMoisture, double Temperature, double Humidity);
