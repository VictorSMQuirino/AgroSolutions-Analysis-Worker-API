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
        .Produces<FieldCurrentStatus>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status204NoContent);
    }
}