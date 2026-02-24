namespace AgroSolutions_AnalysisWorker.API.Responses.Analysis;

public record HistoricalReadingResponse(string TimeLabel, double SoilMoisture, double Temperature, double Humidity);