using AgroSolutions_AnalysisWorker.Application.Converters;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using AgroSolutions.RabbitMQ.Events;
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
        var eventMessage = context.Message;
        _logger.LogInformation("Consuming SensorDataIntegrationEvent for FieldId: {FieldId} at Timestamp: {Timestamp}", eventMessage.FieldId, eventMessage.Timestamp);

        var dto = eventMessage.ToDto();

        await _readingService.SaveSensorReadingAsync(dto);
    }
}
