using AgroSolutions_AnalysisWorker.Domain.Enums;

namespace AgroSolutions_AnalysisWorker.Domain.Exceptions;

public class ValidationErrorException(IDictionary<string, string[]> errors) 
    : AppException("One or more errors occurred.", ErrorCode.ValidationError)
{
    public IDictionary<string, string[]> Errors { get; set; } = errors;
}
