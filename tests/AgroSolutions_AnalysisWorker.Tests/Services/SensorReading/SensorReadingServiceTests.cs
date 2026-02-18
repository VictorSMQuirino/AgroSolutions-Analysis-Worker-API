using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using AgroSolutions_AnalysisWorker.Tests.FIxtures;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.Services;

public class SensorReadingServiceTests
{
    protected readonly SensorReadingServiceFixture _serviceFixture;
    protected readonly Mock<ISensorReadingRepository> _repositoryMock;
    protected readonly ISensorReadingService _service;

    public SensorReadingServiceTests()
    {
        _serviceFixture = new();
        _repositoryMock = SensorReadingServiceFixture.GetRepositoryMock;
        _service = _serviceFixture.GetService(_repositoryMock);
    }
}