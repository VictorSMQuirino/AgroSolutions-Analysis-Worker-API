namespace AgroSolutions_AnalysisWorker.API.Responses;

public record ErrorResponse(string Code, string Message, object? Details, DateTime Timestamp);