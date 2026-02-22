using AgroSolutions_AnalysisWorker.Application.Services;
using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Services;
using AutoFixture;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.FIxtures;

[CollectionDefinition(nameof(AnalysisServiceCollection))]
public class AnalysisServiceCollection : ICollectionFixture<AnalysisServiceFixture>;

public class AnalysisServiceFixture : ServiceFixture
{
    public IAnalysisService GetService(Mock<ISensorReadingRepository> repositoryMock) 
        => new AnalysisService(repositoryMock.Object);
    
    internal static Mock<ISensorReadingRepository> GetSensorReadingRepositoryMock => new();
    
    internal ICollection<SensorReading> GetValidSensorReadingsList()
        => [.. _fixture
            .Build<SensorReading>()
            .With(sr => sr.SoilMoisture, 35)
            .With(sr => sr.Temperature, 25)
            .With(sr => sr.Humidity, 50)
            .CreateMany()];

    public ICollection<SensorReading> GetValidSensorReadingsWithWarningStatusList(bool lowMoisture = true)
    {
        ICollection<SensorReading> list = [.. _fixture
            .Build<SensorReading>()
            .With(sr => sr.SoilMoisture, lowMoisture ? 25 : 80)
            .With(sr => sr.Temperature, 36)
            .With(sr => sr.Humidity, 75)
            .CreateMany()];

        list.First().Temperature = 4;

        return list;
    }
}
