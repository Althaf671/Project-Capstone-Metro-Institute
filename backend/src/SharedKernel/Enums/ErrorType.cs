

namespace Handcraft.Api.SharedKernel.Enums;

public enum ErrorType
{
    None,
    BadRequest,
    Unauthorized,
    Forbidden,
    Conflict,
    NotFound,
    ServiceUnavailable,
    TooManyRequests,
    RequestTimeout,
    InternalServerError,
    Locked
}