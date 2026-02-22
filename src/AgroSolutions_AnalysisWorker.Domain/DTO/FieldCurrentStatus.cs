namespace AgroSolutions_AnalysisWorker.Domain.DTO;

public record FieldCurrentStatus(Guid FieldId, ICollection<string> Status);
