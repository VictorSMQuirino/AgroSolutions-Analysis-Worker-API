using AgroSolutions_AnalysisWorker.API.Converters;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;

namespace AgroSolutions_AnalysisWorker.API.Endpoints;

public static class SensorReadingEndpoints
{
    public static void MapSensorReadingEndpoints(this WebApplication app)
    {
        app.MapGet("/api/v1/readings/{fieldId:guid}", async (ISensorReadingService service, Guid fieldId) =>
        {
            var readings = await service.GetSensorReadingsByFieldIdAsync(fieldId);

            return readings.Count != 0 ? Results.Ok(readings.ToResponse()) : Results.NoContent();
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status204NoContent);
    }
}