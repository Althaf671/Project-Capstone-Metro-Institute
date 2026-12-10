

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal sealed class ForeignKeyViolationException : DbExceptionBase
{
    public ForeignKeyViolationException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.Conflict;
}