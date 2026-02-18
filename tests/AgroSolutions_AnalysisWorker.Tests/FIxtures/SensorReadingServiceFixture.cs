using AgroSolutions_AnalysisWorker.Application.Services;
using AgroSolutions_AnalysisWorker.Domain.DTO;
using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using AutoFixture;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.FIxtures;

[CollectionDefinition(nameof(SensorReadingServiceCollection))]
public class SensorReadingServiceCollection : ICollectionFixture<SensorReadingServiceFixture>;

public class SensorReadingServiceFixture : ServiceFixture
{
    public ISensorReadingService GetService(Mock<ISensorReadingRepository> repositoryMock) 
        => new SensorReadingService(repositoryMock.Object);
    
    internal static Mock<ISensorReadingRepository> GetRepositoryMock => new();

    internal SensorReadingDto GetValidSensorReadingDto()
        => _fixture.Build<SensorReadingDto>().Create();
    
    internal ICollection<SensorReading> GetValidSensorReadingsList()
        => [.. _fixture.Build<SensorReading>().CreateMany()];
}
