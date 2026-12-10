

using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.SharedKernel.Events;

internal sealed record FileMarkedForDeletionEvent(string PublicId) : DomainEvent;