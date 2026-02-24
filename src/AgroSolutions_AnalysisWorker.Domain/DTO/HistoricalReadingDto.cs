namespace AgroSolutions_AnalysisWorker.Domain.DTO;

public record HistoricalReadingDto(string TimeLabel, double SoilMoisture, double Temperature, double Humidity);