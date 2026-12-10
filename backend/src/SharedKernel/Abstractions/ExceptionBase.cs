

using Handcraft.Api.SharedKernel.Enums;

namespace Handcraft.Api.SharedKernel.Abstractions;

internal abstract class ExceptionBase : Exception
{
    public abstract ErrorType ErrorType { get; }
    public abstract string Domain { get; }

    protected ExceptionBase(string message) : base(message) { }
}