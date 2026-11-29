using System.Data.Common;
using System.Text.Json;
using Sergin.Administration.Notifications.Application.Notifications;
using Sergin.SharedKernel.Application;
using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Domain.Notifications;
using Sergin.SharedKernel.Infrastracture.Data;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories.Queries;

/// <summary>
/// The inbox reads. Every statement applies <see cref="NotificationVisibilitySql.Visible"/>, spec section 5 in SQL, over
/// the parameters <see cref="NotificationVisibilitySql.ParametersOf"/> builds from a <see cref="NotificationReach"/>; the
/// reach arrives as arrays, so every statement is a constant. <c>nt.notification</c> is soft-deletable and raw SQL is not reached by EF's query filter, so
/// the predicate filters <c>deleted_at_utc IS NULL</c> itself, and the receipt join does the same for its table.
/// </summary>
internal sealed class NotificationQueryRepository(IDbConnectionFactory connectionFactory) : INotificationQueryRepository
{
    private const string VisibleSql = NotificationVisibilitySql.Visible;

    private const string NeedsAcknowledgeSql = $"{NotificationVisibilitySql.Acknowledgeable} AND rc.acknowledged_at_utc IS NULL";

    private const string FromSql =
        """
        FROM nt.notification n
        LEFT JOIN nt.notification_receipt rc
               ON rc.notification_id = n.id AND rc.user_id = @UserId AND rc.deleted_at_utc IS NULL
        """;

    private const string ColumnsSql =
        $"""
        SELECT n.id AS id, n.kind AS kind, n.title AS title, n.body AS body, n.arguments::text AS arguments,
               n.importance AS importance, n.raised_at_utc AS raisedAtUtc, rc.read_at_utc IS NOT NULL AS isRead,
               ({NeedsAcknowledgeSql}) AS needsAcknowledge,
               n.href AS href, n.subject_schema AS subjectSchema, n.subject_root AS subjectRoot, n.subject_id AS subjectId
        """;

    private const string InboxFilterSql =
        $"""
        WHERE {VisibleSql}
          AND (NOT @UnreadOnly OR rc.read_at_utc IS NULL)
          AND (@Kind::text IS NULL OR n.kind = @Kind::text)
        """;

    public async Task<IReadOnlyCollection<string>> GetAudiencePermissionsAsync(CancellationToken cancellationToken = default)
    {
        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        const string query =
            $"""
            SELECT DISTINCT n.required_permission
            FROM nt.notification n
            WHERE n.required_permission IS NOT NULL AND {NotificationVisibilitySql.Live};
            """;

        return [.. await connection.QueryAsync<string>(query)];
    }

    public async Task<ListQueryResponse<StoredNotification>> GetInboxAsync(
        NotificationReach reach, Paggination paggination, bool unreadOnly, string? kind, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(paggination);

        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        const string queries =
            $"""
            SELECT count(*)::int
            {FromSql}
            {InboxFilterSql};

            {ColumnsSql}
            {FromSql}
            {InboxFilterSql}
            ORDER BY n.raised_at_utc DESC, n.id DESC
            LIMIT @PageSize OFFSET @Offset;
            """;

        DynamicParameters parameters = NotificationVisibilitySql.ParametersOf(reach);
        parameters.Add("UnreadOnly", unreadOnly);
        parameters.Add("Kind", kind);
        parameters.Add("PageSize", paggination.Size.Value);
        parameters.Add("Offset", paggination.Skip);

        using GridReader result = await connection.QueryMultipleAsync(queries, parameters);

        int total = await result.ReadSingleAsync<int>();
        IReadOnlyCollection<StoredNotification> page = [.. (await result.ReadAsync<NotificationRow>()).Select(row => row.ToStored())];

        return new ListQueryResponse<StoredNotification>(page, total);
    }

    public async Task<StoredSummary> GetSummaryAsync(NotificationReach reach, CancellationToken cancellationToken = default)
    {
        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        const string queries =
            $"""
            SELECT count(*)::int
            {FromSql}
            WHERE {VisibleSql} AND rc.read_at_utc IS NULL;

            {ColumnsSql}
            {FromSql}
            WHERE {VisibleSql} AND {NeedsAcknowledgeSql}
            ORDER BY n.raised_at_utc, n.id
            LIMIT 1;
            """;

        using GridReader result = await connection.QueryMultipleAsync(queries, NotificationVisibilitySql.ParametersOf(reach));

        int unread = await result.ReadSingleAsync<int>();
        NotificationRow? banner = await result.ReadSingleOrDefaultAsync<NotificationRow>();

        return new StoredSummary(unread, banner?.ToStored());
    }

    // Bound by Dapper through its constructor, so the parameter names match the column aliases.
    private sealed record NotificationRow(
        Guid Id,
        string Kind,
        string? Title,
        string? Body,
        string Arguments,
        string Importance,
        DateTime RaisedAtUtc,
        bool IsRead,
        bool NeedsAcknowledge,
        string? Href,
        string? SubjectSchema,
        string? SubjectRoot,
        Guid? SubjectId)
    {
        // The same JSON shape the EF converter writes: default options, so the argument records round-trip by name.
        public StoredNotification ToStored() => new(
            Id,
            Kind,
            Title,
            Body,
            JsonSerializer.Deserialize<List<NotificationArgument>>(Arguments, (JsonSerializerOptions?)null) ?? [],
            Enum.Parse<NotificationImportance>(Importance),
            RaisedAtUtc,
            IsRead,
            NeedsAcknowledge,
            Href,
            SubjectSchema,
            SubjectRoot,
            SubjectId);
    }
}
