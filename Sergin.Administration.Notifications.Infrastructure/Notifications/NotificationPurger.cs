using System.Data.Common;
using Microsoft.Extensions.Options;
using Sergin.Administration.Notifications.Application.Contracts;
using Sergin.SharedKernel.Infrastracture.Data;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications;

/// <summary>
/// Hard-deletes what the module no longer needs, receipts with it (the foreign key cascades). A notification goes when
/// its expiry has passed, or when it was raised more than <see cref="NotificationOptions.Retention"/> ago, retracted
/// (soft-deleted) rows included. Nothing is spared: an unacknowledged Important audience row is purged like any other, so
/// retention is a hard bound.
/// </summary>
public sealed class NotificationPurger(IDbConnectionFactory connectionFactory, IOptions<NotificationOptions> options, TimeProvider time)
{
    private const string PurgeSql =
        """
        DELETE FROM nt.notification n
        WHERE n.expires_at_utc < @Now OR n.raised_at_utc < @Cutoff;
        """;

    /// <summary>Removes the notifications past their expiry or retention; the number of rows removed.</summary>
    public async Task<int> PurgeAsync(CancellationToken cancellationToken = default)
    {
        DateTime now = time.GetUtcNow().UtcDateTime;
        DateTime cutoff = now - options.Value.Retention;

        await using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        return await connection.ExecuteAsync(new CommandDefinition(PurgeSql, new { Now = now, Cutoff = cutoff }, cancellationToken: cancellationToken));
    }
}
