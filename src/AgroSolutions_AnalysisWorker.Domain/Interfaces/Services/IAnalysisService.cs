using AgroSolutions_AnalysisWorker.Domain.DTO;

namespace AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;

public interface IAnalysisService
{
    Task<FieldCurrentStatus> GetFieldCurrentStatusAsync(Guid fieldId, int sinceHours);
    Task<FieldHistoryResultDto> GetHistoricalReadingsAsync(Guid fieldId, int hours);
}