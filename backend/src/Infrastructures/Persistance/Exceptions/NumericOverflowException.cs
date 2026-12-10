

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal sealed class NumericOverflowException : DbExceptionBase
{
    public NumericOverflowException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.BadRequest;
}