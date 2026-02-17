using System.Net;
using AgroSolutions_AnalysisWorker.Domain.Enums;

namespace AgroSolutions_AnalysisWorker.Domain.Exceptions;

public abstract class AppException(string message, ErrorCode errorCode, HttpStatusCode statusCode = HttpStatusCode.BadRequest) : Exception(message)
{
    public ErrorCode ErrorCode { get; set; } = errorCode;
    public HttpStatusCode StatusCode { get; set; } = statusCode;
}
