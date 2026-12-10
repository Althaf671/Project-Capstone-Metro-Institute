

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal sealed class ConcurrencyConflictException : DbExceptionBase
{
    public ConcurrencyConflictException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.Conflict;
}