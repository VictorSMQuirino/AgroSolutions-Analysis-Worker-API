namespace AgroSolutions_AnalysisWorker.Domain.DTO;

public record GetSensorReadingByIdDto(Guid Id, Guid FieldId, DateTime ReadingDateTime, double SoilMoisture, double Temperature, double Humidity);