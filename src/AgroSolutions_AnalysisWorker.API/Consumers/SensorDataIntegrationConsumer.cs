using AgroSolutions_AnalysisWorker.Application.Converters;
using AgroSolutions_AnalysisWorker.Application.Events;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using MassTransit;

namespace AgroSolutions_AnalysisWorker.API.Consumers;

public class SensorDataIntegrationConsumer : IConsumer<SensorDataIntegrationEvent>
{
    private readonly ISensorReadingService _readingService;
    private readonly  ILogger<SensorDataIntegrationConsumer> _logger;

    public SensorDataIntegrationConsumer(ISensorReadingService readingService, ILogger<SensorDataIntegrationConsumer> logger)
    {
        _readingService = readingService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SensorDataIntegrationEvent> context)
    {
        _logger.LogInformation("Consuming SensorDataIntegrationEvent for FieldId: {FieldId} at Timestamp: {Timestamp}", context.Message.FieldId, context.Message.Timestamp);

        var eventMessage = context.Message;
        var dto = eventMessage.ToDto();

        await _readingService.SaveSensorReadingAsync(dto);
    }
}
