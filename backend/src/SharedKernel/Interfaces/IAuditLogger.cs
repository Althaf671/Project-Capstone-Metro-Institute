

namespace Handcraft.Api.SharedKernel.Interfaces;

public interface IAuditLogger
{
    public void Log(
        string action,
        string entityType,
        string? entityId = null,
        string? description = null);
}