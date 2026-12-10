

namespace Handcraft.Api.SharedKernel.Interfaces;

public interface IDeletable
{
    public bool IsDeleted { get; }
    public DateTimeOffset? DeletedAt { get; }
}