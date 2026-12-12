namespace VertexERP.Application.Common.Results;

public enum ErrorType
{
    Failure = 0,
    BadRequest = 1,
    ValidationFailed = 2,
    Unauthorized = 3,
    Forbidden = 4,
    NotFound = 5,
    AlreadyExists = 6,
    Unprocessable = 7,
    TooManyRequests = 8
}
