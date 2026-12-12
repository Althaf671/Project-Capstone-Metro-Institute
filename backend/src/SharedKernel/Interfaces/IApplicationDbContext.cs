using Handcraft.Api.Infrastructures.Auditing;
using Handcraft.Api.Infrastructures.Identity;
using Handcraft.Api.Infrastructures.Outbox;
using Handcraft.Api.Infrastructures.Storage;
using Handcraft.Api.Modules.Catalog.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Handcraft.Api.SharedKernel.Interfaces;

public interface IApplicationDbContext
{
    internal DbSet<ApplicationUser> ApplicationUsers { get; }
    internal DbSet<IdentityUserRole<string>> UserRoles { get; }
    internal DbSet<IdentityRole> Roles { get; }
    internal DbSet<OutboxMessage> OutboxMessages { get; }
    internal DbSet<AuditLog> AuditLogs { get; }
    internal DbSet<PendingFileDeletion> PendingFileDeletions { get; }
    internal DbSet<RefreshToken> RefreshTokens { get; }

    internal DbSet<ProductCategory> ProductCategories { get; }
    internal DbSet<ProductItem> ProductItems { get; }
    internal DbSet<ProductImage> ProductImages { get; }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(
        CancellationToken ct);
}