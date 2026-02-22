using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using AgroSolutions_AnalysisWorker.Tests.FIxtures;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.Services.Analysis;

public class AnalysisServiceTests
{
    protected readonly AnalysisServiceFixture _serviceFixture;
    protected readonly Mock<ISensorReadingRepository> _sensorReadingRepositoryMock;
    protected readonly IAnalysisService _service;

    public AnalysisServiceTests()
    {
        _serviceFixture = new();
        _sensorReadingRepositoryMock = AnalysisServiceFixture.GetSensorReadingRepositoryMock;
        _service = _serviceFixture.GetService(_sensorReadingRepositoryMock);
    }
}
