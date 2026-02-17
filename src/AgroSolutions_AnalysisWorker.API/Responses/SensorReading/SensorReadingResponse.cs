namespace AgroSolutions_AnalysisWorker.API.Responses.SensorReading;

public record SensorReadingResponse(Guid Id, Guid FieldId, DateTime ReadingDateTime, double SoilMoisture, double Temperature, double Humidity);
