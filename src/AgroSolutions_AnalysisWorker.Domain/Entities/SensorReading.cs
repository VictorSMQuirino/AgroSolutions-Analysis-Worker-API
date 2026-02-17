namespace AgroSolutions_AnalysisWorker.Domain.Entities;

public class SensorReading : BaseEntity
{
    public Guid FieldId { get; set; }
    public DateTime ReadingDateTime { get; set; }
    public double SoilMoisture { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}
