

using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Infrastructures.Persistance.Exceptions;

internal abstract class DbExceptionBase : ExceptionBase
{
    protected DbExceptionBase(string message) : base(message)
    {
    }

    public override string Domain => "Database";
}