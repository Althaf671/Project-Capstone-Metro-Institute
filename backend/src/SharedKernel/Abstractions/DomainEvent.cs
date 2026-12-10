

using Handcraft.Api.SharedKernel.Interfaces;

namespace Handcraft.Api.SharedKernel.Abstractions;

internal abstract record DomainEvent : IDomainEvent
{
    public string Id { get; init; } = Ulid.NewUlid().ToString();
    public DateTimeOffset OccuredAt { get; init; } = DateTimeOffset.UtcNow;
}