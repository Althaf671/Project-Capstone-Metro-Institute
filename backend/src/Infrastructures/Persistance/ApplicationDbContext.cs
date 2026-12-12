

using System.Linq.Expressions;
using System.Reflection;
using Handcraft.Api.Infrastructures.Auditing;
using Handcraft.Api.Infrastructures.Identity;
using Handcraft.Api.Infrastructures.Outbox;
using Handcraft.Api.Infrastructures.Storage;
using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Handcraft.Api.Infrastructures.Persistance;

internal sealed class ApplicationDbContext :
    IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<PendingFileDeletion> PendingFileDeletions => Set<PendingFileDeletion>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<ProductItem> ProductItems => Set<ProductItem>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(IDeletable).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(IDeletable.IsDeleted));
                var condition = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(condition, parameter);

                builder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        builder.HasSequence<int>("invoice_number_seq");
        builder.HasSequence<int>("ticket_code_seq");
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct)
    {
        return Database.BeginTransactionAsync(ct);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is IDeletable && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Property(nameof(IDeletable.IsDeleted)).CurrentValue = true;
                entry.Property(nameof(IDeletable.DeletedAt)).CurrentValue = DateTimeOffset.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}