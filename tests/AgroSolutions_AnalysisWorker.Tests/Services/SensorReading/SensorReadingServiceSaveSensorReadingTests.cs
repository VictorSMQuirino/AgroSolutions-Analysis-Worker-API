using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Tests.FIxtures;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.Services;

[Collection(nameof(SensorReadingServiceCollection))]
public class SensorReadingServiceSaveSensorReadingTests : SensorReadingServiceTests
{
    [Fact]
    public async Task ValidDto_SaveSensorReadingAsync_MustSaveReading()
    {
        //Arrange
        var dto = _serviceFixture.GetValidSensorReadingDto();
        
        //Act
        await  _service.SaveSensorReadingAsync(dto);
        
        //Assert
        _repositoryMock
            .Verify(r => r.CreateAsync(It.IsAny<SensorReading>()), Times.Once);
    }
}
