namespace AgroSolutions.RabbitMQ.Events;

public record SensorDataIntegrationEvent(Guid FieldId, DateTime Timestamp, double SoilMoisture, double Temperature, double Humidity);