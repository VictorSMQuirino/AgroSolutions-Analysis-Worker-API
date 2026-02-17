namespace AgroSolutions_AnalysisWorker.Application.Events;

public record SensorDataIntegrationEvent(Guid FieldId, DateTime Timestamp, double SoilMoisture, double Temperature, double Humidity);