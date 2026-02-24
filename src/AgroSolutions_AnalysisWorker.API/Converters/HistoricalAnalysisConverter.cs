using AgroSolutions_AnalysisWorker.API.Responses.Analysis;
using AgroSolutions_AnalysisWorker.Domain.DTO;

namespace AgroSolutions_AnalysisWorker.API.Converters;

public static class HistoricalAnalysisConverter
{
    public static HistoricalReadingResponse ToResponse(this HistoricalReadingDto dto)
        => new HistoricalReadingResponse(
            dto.TimeLabel,
            dto.SoilMoisture,
            dto.Temperature,
            dto.Humidity
        );
    
    public static FieldHistoryResultResponse ToResponse(this FieldHistoryResultDto dto)
        => new FieldHistoryResultResponse(
            dto.FieldId,
            dto.HoursRequested,
            dto.Data.Select(d => d.ToResponse()).ToList()
        );
}