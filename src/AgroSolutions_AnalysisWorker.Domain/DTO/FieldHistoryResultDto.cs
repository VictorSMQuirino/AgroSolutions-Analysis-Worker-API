namespace AgroSolutions_AnalysisWorker.Domain.DTO;

public record FieldHistoryResultDto(Guid FieldId, int HoursRequested, ICollection<HistoricalReadingDto> Data);