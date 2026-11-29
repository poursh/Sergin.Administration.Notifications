using System.Data.Common;
using Sergin.Administration.Notifications.Application.Notifications;
using Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories.Queries;
using Sergin.SharedKernel.Infrastracture.Data;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories;

/// <summary>
/// The receipt writes, one statement each: the notifications the reader sees (<see cref="NotificationVisibilitySql"/>)
/// upserted into <c>nt.notification_receipt</c> with <c>ON CONFLICT DO UPDATE</c>, so two first writes at once (two tabs,
/// a double click) both succeed on one row, and acknowledging a message to a whole region reads no other user's receipt.
/// The first timestamp wins, the rule <c>Notification.MarkRead</c> and <c>Acknowledge</c> state. The change tracker never
/// sees these rows, so their audit columns are stamped here: created by the reader on insert, modified when a write
/// changes a timestamp.
/// </summary>
internal sealed class NotificationReceiptWriter(IDbConnectionFactory connectionFactory) : INotificationReceiptWriter
{
    private const string InsertSql =
        """
        INSERT INTO nt.notification_receipt AS rc
            (notification_id, user_id, read_at_utc, acknowledged_at_utc, created_at_utc, created_by)
        """;

    // A data-modifying CTE runs whether or not the outer query reads it. The count guard writes nothing unless every
    // given id is visible, so a page is never half-read.
    private const string MarkReadSql =
        $"""
        WITH target AS (
            SELECT n.id
            FROM nt.notification n
            WHERE {NotificationVisibilitySql.Visible} AND (@AllIds OR n.id = ANY(@Ids))
        ), written AS (
            {InsertSql}
            SELECT t.id, @UserId, @Now, NULL, @Now, @UserId
            FROM target t
            WHERE @AllIds OR (SELECT count(*) FROM target) = @IdCount
            ON CONFLICT (notification_id, user_id) DO UPDATE
                SET read_at_utc = EXCLUDED.read_at_utc,
                    modified_at_utc = EXCLUDED.created_at_utc,
                    modified_by = EXCLUDED.created_by
                WHERE rc.read_at_utc IS NULL
            RETURNING 1
        )
        SELECT count(*)::int FROM target;
        """;

    private const string AcknowledgeSql =
        $"""
        WITH target AS (
            SELECT n.id
            FROM nt.notification n
            WHERE {NotificationVisibilitySql.Visible} AND {NotificationVisibilitySql.Acknowledgeable} AND n.id = @Id
        ), written AS (
            {InsertSql}
            SELECT t.id, @UserId, @Now, @Now, @Now, @UserId
            FROM target t
            ON CONFLICT (notification_id, user_id) DO UPDATE
                SET read_at_utc = COALESCE(rc.read_at_utc, EXCLUDED.read_at_utc),
                    acknowledged_at_utc = COALESCE(rc.acknowledged_at_utc, EXCLUDED.acknowledged_at_utc),
                    modified_at_utc = EXCLUDED.created_at_utc,
                    modified_by = EXCLUDED.created_by
                WHERE rc.read_at_utc IS NULL OR rc.acknowledged_at_utc IS NULL
            RETURNING 1
        )
        SELECT count(*)::int FROM target;
        """;

    public async Task<int> MarkReadAsync(
        NotificationReach reach, IReadOnlyCollection<Guid>? ids, DateTime now, CancellationToken cancellationToken = default)
    {
        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        Guid[] given = ids is null ? [] : [.. ids.Distinct()];
        DynamicParameters parameters = NotificationVisibilitySql.ParametersOf(reach);
        parameters.Add("AllIds", ids is null);
        parameters.Add("Ids", given);
        parameters.Add("IdCount", given.Length);
        parameters.Add("Now", now);

        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(MarkReadSql, parameters, cancellationToken: cancellationToken));
    }

    public async Task<bool> AcknowledgeAsync(NotificationReach reach, Guid id, DateTime now, CancellationToken cancellationToken = default)
    {
        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        DynamicParameters parameters = NotificationVisibilitySql.ParametersOf(reach);
        parameters.Add("Id", id);
        parameters.Add("Now", now);

        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(AcknowledgeSql, parameters, cancellationToken: cancellationToken)) > 0;
    }
}
