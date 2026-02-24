using System.Linq.Expressions;
using AgroSolutions_AnalysisWorker.Domain.DTO;
using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.Services.Analysis;

public class AnalysisServiceGetTests : AnalysisServiceTests
{
    private (Guid, ICollection<SensorReading>, FieldCurrentStatus) ArrangeSetupForGetFieldCurrentStatus(
        ICollection<string> statusMessages,
        bool fieldExists = true)
    {
        var fieldId = Guid.NewGuid();
        var sensorReadings = _serviceFixture.GetValidSensorReadingsList();
        var expectedStatus = fieldExists
            ? new FieldCurrentStatus(fieldId, statusMessages)
            : new FieldCurrentStatus(fieldId, ["No recent data"]);
        
        return (fieldId, sensorReadings, expectedStatus);
    }

    private (Guid, ICollection<SensorReading>, FieldCurrentStatus)
        ArrangeSetupForGetFieldCurrentStatusWithWarningStatus(bool lowMoisture)
    {
        ICollection<string> statusMessages =
            [lowMoisture ? "Dry risk" : "Overwatering risk", "Heat stress risk", "Risk of frost", "Favorable climatic conditions for the proliferation of fungi and pests"];
        var (fieldId, _, expectedStatus) = ArrangeSetupForGetFieldCurrentStatus(statusMessages);
        var sensorReadings = _serviceFixture.GetValidSensorReadingsWithWarningStatusList(lowMoisture);
        
        return (fieldId, sensorReadings, expectedStatus);
    }
    
    private (Guid, ICollection<SensorReading>, FieldHistoryResultDto) ArrangeSetupForGetHistoricalReadings(int hours)
    {
        var fieldId = Guid.NewGuid();
        var sensorReadings = _serviceFixture.GetValidSensorReadingsList();
        var charData = sensorReadings
            .OrderBy(r => r.ReadingDateTime)
            .Select(r => new HistoricalReadingDto(
                hours <= 24 ? r.ReadingDateTime.ToString("HH:mm") : r.ReadingDateTime.ToString("dd/MM HH:mm"),
                Math.Round(r.SoilMoisture, 1),
                Math.Round(r.Temperature, 1),
                Math.Round(r.Humidity, 1)
            ))
            .ToList();

        return (fieldId, sensorReadings, new FieldHistoryResultDto(fieldId, hours, charData));
    }
    
    private void RepositoryMock(ICollection<SensorReading> sensorReadings, bool fieldExists = true)
    {
        _sensorReadingRepositoryMock
            .Setup(r => r.ExistsBy(It.IsAny<Expression<Func<SensorReading, bool>>>()))
            .ReturnsAsync(fieldExists);
        _sensorReadingRepositoryMock
            .Setup(r => r.GetSensorReadingsSinceAsync(It.IsAny<Guid>(), It.IsAny<int>()))
            .ReturnsAsync(sensorReadings);
    }

    private void OnValidationAssert(Func<Times> timesGetReadings)
    {
        _sensorReadingRepositoryMock
            .Verify(r => r.ExistsBy(It.IsAny<Expression<Func<SensorReading, bool>>>()),
                Times.Once);
        _sensorReadingRepositoryMock
            .Verify(r => r.GetSensorReadingsSinceAsync(It.IsAny<Guid>(), It.IsAny<int>()),
                timesGetReadings);
    }
    
    [Fact]
    public async Task ValidParameters_GetFieldCurrentStatusAsync_ReturnsExpectedStatus()
    {
        // Arrange
        var (fieldId, sensorReadings, expectedStatus) = ArrangeSetupForGetFieldCurrentStatus(["Normal"]);
        
        RepositoryMock(sensorReadings);
        
        // Act
        var result = await _service.GetFieldCurrentStatusAsync(fieldId, 12);
        
        // Assert
        result.Should().BeEquivalentTo(expectedStatus);
        OnValidationAssert(Times.Once);
    }

    [Fact]
    public async Task ValidParameters_GetFieldCurrentStatusAsync_ReturnsNoRecentDataStatus()
    {
        //Arrange
        var (fieldId, _, expectedStatus) = ArrangeSetupForGetFieldCurrentStatus(["No recent data"]);
        RepositoryMock([]);
        
        //Act
        var result = await _service.GetFieldCurrentStatusAsync(fieldId, 12);
        
        //Assert
        result.Should().BeEquivalentTo(expectedStatus);
        OnValidationAssert(Times.Once);
    }

    [Fact]
    public async Task NonExistingField_GetFieldCurrentStatusAsync_ThrowsNotFoundException()
    {
        //Arrange
        var (fieldId, _, _) = ArrangeSetupForGetFieldCurrentStatus(["Normal"], fieldExists: false);
        RepositoryMock([], fieldExists: false);

        //Act
        var act = async () => await _service.GetFieldCurrentStatusAsync(fieldId, 12);

        //Assert
        await act.Should().ThrowAsync<NotFoundException>();
        OnValidationAssert(Times.Never);
    }
    
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ValidParameters_GetFieldCurrentStatusAsync_ReturnsExpectedStatusWithRisks(bool lowMoisture)
    {
        // Arrange
        var (fieldId, sensorReadings, expectedStatus) = ArrangeSetupForGetFieldCurrentStatusWithWarningStatus(lowMoisture);
        
        RepositoryMock(sensorReadings);
        
        // Act
        var result = await _service.GetFieldCurrentStatusAsync(fieldId, 12);
        
        // Assert
        result.Should().BeEquivalentTo(expectedStatus);
        OnValidationAssert(Times.Once);
    }

    [Fact]
    public async Task ValidParameters_GetHistoricalReadingAsync_MustReturHistoric()
    {
        //Arrange
        const int hours = 12;
        var (fieldId, sensorReadings, expectedResult) = ArrangeSetupForGetHistoricalReadings(hours);
        
        RepositoryMock(sensorReadings);

        //Act
        var result = await _service.GetHistoricalReadingsAsync(fieldId, hours);

        //Assert
        result.Should().BeEquivalentTo(expectedResult);
        OnValidationAssert(Times.Once);
    }

    [Fact]
    public async Task NonExistingField_GetHistoricalReadingAsync_ThrowsNotFoundException()
    {
        //Arrange
        const int hours = 12;

        RepositoryMock(null, false);
        
        //Act
        var act = async () => await _service.GetHistoricalReadingsAsync(Guid.NewGuid(), hours);

        //Assert
        await act.Should().ThrowAsync<NotFoundException>();
        OnValidationAssert(Times.Never);
    }

    [Fact]
    public async Task InvalidHours_GetHistoricalReadingAsync_ThrowsDomainException()
    {
        //Arrange
        const int hours = 0;
        
        RepositoryMock(null);
        
        //Act
        var act = async  () => await _service.GetHistoricalReadingsAsync(Guid.NewGuid(), hours);
        
        //Assert
        await  act.Should().ThrowAsync<DomainException>();
        OnValidationAssert(Times.Never);
    }
}
