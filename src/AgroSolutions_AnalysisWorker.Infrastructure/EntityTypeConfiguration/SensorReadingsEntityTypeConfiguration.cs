using AgroSolutions_AnalysisWorker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroSolutions_AnalysisWorker.Infrastructure.EntityTypeConfiguration;

public class SensorReadingsEntityTypeConfiguration : IEntityTypeConfiguration<SensorReading>
{
    public void Configure(EntityTypeBuilder<SensorReading> builder)
    {
        builder.HasKey(sr => sr.Id);
        builder.Property(sr => sr.FieldId)
            .IsRequired();
        builder.Property(sr => sr.ReadingDateTime)
            .IsRequired();
        builder.Property(sr => sr.SoilMoisture)
            .IsRequired();
        builder.Property(sr => sr.Temperature)
            .IsRequired();
        builder.Property(sr => sr.Humidity)
            .IsRequired();
    }
}