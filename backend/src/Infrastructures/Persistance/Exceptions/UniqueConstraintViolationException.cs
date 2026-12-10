

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal sealed class UniqueConstraintViolationException : DbExceptionBase
{
    public UniqueConstraintViolationException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.Conflict;
}