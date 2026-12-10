

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal sealed class CheckConstraintViolationException : DbExceptionBase
{
    public CheckConstraintViolationException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.BadRequest;
}