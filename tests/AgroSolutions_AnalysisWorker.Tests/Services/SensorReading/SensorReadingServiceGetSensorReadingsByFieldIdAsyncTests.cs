using System.Linq.Expressions;
using AgroSolutions_AnalysisWorker.Application.Converters;
using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Tests.FIxtures;
using FluentAssertions;
using Moq;

namespace AgroSolutions_AnalysisWorker.Tests.Services;

[Collection(nameof(SensorReadingServiceCollection))]
public class SensorReadingServiceGetSensorReadingsByFieldIdAsyncTests : SensorReadingServiceTests
{
    [Fact]
    public async Task ValidFieldId_GetSensorReadingsByFieldIdAsync_MustReturnReadingsList()
    {
        //Arrange
        var fieldId = Guid.NewGuid();
        var readingsList = _serviceFixture.GetValidSensorReadingsList();
        var expectedList = readingsList.Select(r => r.ToGetByIdDto()).ToList();
        
        _repositoryMock
            .Setup(r => r.GetListBy(It.IsAny<Expression<Func<SensorReading, bool>>>()))
            .ReturnsAsync(readingsList);
        
        //Act
        var result = await _service.GetSensorReadingsByFieldIdAsync(fieldId);
        
        //Assert
        result.Should().BeEquivalentTo(expectedList);
    }
}
