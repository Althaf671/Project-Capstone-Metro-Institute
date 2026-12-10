

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal sealed class RequiredFieldMissingException : DbExceptionBase
{
    public RequiredFieldMissingException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.BadRequest;
}