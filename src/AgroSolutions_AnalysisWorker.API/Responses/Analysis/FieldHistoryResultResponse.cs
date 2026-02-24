namespace AgroSolutions_AnalysisWorker.API.Responses.Analysis;

public record FieldHistoryResultResponse(Guid FieldId, int HoursRequested, ICollection<HistoricalReadingResponse> Data);