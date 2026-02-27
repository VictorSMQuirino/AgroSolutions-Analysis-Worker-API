using AgroSolutions_AnalysisWorker.API.Converters;
using AgroSolutions_AnalysisWorker.API.Responses;
using AgroSolutions_AnalysisWorker.API.Responses.Analysis;
using AgroSolutions_AnalysisWorker.Domain.DTO;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;

namespace AgroSolutions_AnalysisWorker.API.Endpoints;

public static class AnalysisEndpoints
{
    public static void MapAnalysisEndpoints(this WebApplication app)
    {
        app.MapGet("/api/v1/analysis/{fieldId:guid}", async (IAnalysisService service, Guid fieldId, int sinceHours) =>
            {
                var analysis = await service.GetFieldCurrentStatusAsync(fieldId, sinceHours);

                return Results.Ok(analysis);
            })
            .Produces<FieldCurrentStatus>(StatusCodes.Status200OK);

        app.MapGet("/api/v1/analysis/{fieldId:guid}/history", async (IAnalysisService service, Guid fieldId, int hours) =>
            {
                var history = await service.GetHistoricalReadingsAsync(fieldId, hours);

                var response = history.ToResponse();
                
                return Results.Ok(response);
            })
            .Produces<FieldHistoryResultResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
    }
}