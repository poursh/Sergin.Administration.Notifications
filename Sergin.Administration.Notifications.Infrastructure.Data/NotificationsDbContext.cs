using Microsoft.EntityFrameworkCore;
using Sergin.Administration.Notifications.Application;
using Sergin.Administration.Notifications.Application.Configurations;
using Sergin.SharedKernel.Application.Aggregates;
using Sergin.SharedKernel.Infrastructure.Data.EFCore;
using Sergin.SharedKernel.Infrastructure.Data.EFCore.Outbox;

namespace Sergin.Administration.Notifications.Infrastructure.Data;

public interface INotificationsDbContext : IDbContext;

internal sealed class NotificationsDbContext(DbContextOptions<NotificationsDbContext> options)
    : SerginDbContext(options), INotificationsDbContext, INotificationsUnitOfWork, IOutboxDbContext
{
    public const string Schema = "nt";

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    protected override AggregateFeatureRegistry AggregateFeatures =>
        AggregateFeatureRegistry.FromAssemblies([NotificationsApplicationConfigurationsAssemblyReference.Assembly]);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // The audience scope path column.
        modelBuilder.HasPostgresExtension("ltree");

        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        modelBuilder.ApplyOutbox();

        base.OnModelCreating(modelBuilder);
    }
}
