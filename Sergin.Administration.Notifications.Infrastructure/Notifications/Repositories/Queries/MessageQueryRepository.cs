using System.Data.Common;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;
using Sergin.Administration.Notifications.Application.Notifications;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application;
using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Domain.Notifications;
using Sergin.SharedKernel.Infrastracture.Data;
using Sergin.SharedKernel.Infrastructure.Data.EFCore.Queries;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories.Queries;

/// <summary>
/// The admin reads of sent messages. <c>nt.notification</c> is soft-deletable and raw SQL is not reached by EF's query
/// filter, so every statement filters <c>deleted_at_utc IS NULL</c> for it and for the receipts it counts. The reach
/// arrives as parallel arrays (one element per Read grant), so the reach predicate is a constant. No liveness check on the
/// audience scope: a message to a deleted scope stays listed to those whose grants reached it.
/// </summary>
internal sealed class MessageQueryRepository(IDbConnectionFactory connectionFactory) : IMessageQueryRepository
{
    private const string MessageKindParameter = "MessageKind";

    // A grant reaches an audience at its own scope, or above it over its subtree. Never below: a feeder operator's Read
    // grant shows them no regional message.
    private const string ReachSql =
        """
        (@Everything
         OR EXISTS (SELECT 1
                    FROM unnest(@ReachPaths::ltree[], @ReachSubtrees::boolean[]) AS e(path, include_subtree)
                    WHERE n.audience_scope_path = e.path OR (e.include_subtree AND n.audience_scope_path <@ e.path)))
        """;

    private const string MessagesSql =
        $"""
        n.kind = @{MessageKindParameter} AND n.audience_scope_id IS NOT NULL AND n.deleted_at_utc IS NULL AND {ReachSql}
        """;

    private const string ColumnsSql =
        """
        SELECT n.id AS id, n.audience_scope_id AS audienceScopeId, n.title AS title, n.body AS body, n.importance AS importance,
               n.created_by AS sentBy, n.raised_at_utc AS sentAtUtc, n.expires_at_utc AS expiresAtUtc,
               (SELECT count(*)::int FROM nt.notification_receipt r
                WHERE r.notification_id = n.id AND r.deleted_at_utc IS NULL AND r.read_at_utc IS NOT NULL) AS readCount,
               (SELECT count(*)::int FROM nt.notification_receipt r
                WHERE r.notification_id = n.id AND r.deleted_at_utc IS NULL AND r.acknowledged_at_utc IS NOT NULL) AS acknowledgedCount
        FROM nt.notification n
        """;

    // Newest first unless the caller sorts; the id breaks ties between messages sent in the same instant.
    private static readonly ListQueryColumns ListColumns = new(
        MessageListFields.Set,
        new Dictionary<string, string>
        {
            [MessageListFields.Title] = "n.title",
            [MessageListFields.SentAtUtc] = "n.raised_at_utc",
        },
        searchColumns: ["n.title", "n.body"],
        tieBreaker: "n.raised_at_utc DESC, n.id DESC");

    public async Task<ListQueryResponse<StoredMessage>> GetListAsync(ListQuery query, ScopeReach reach, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        DynamicParameters parameters = ParametersOf(reach);
        parameters.Add("PageSize", query.Paggination.Size.Value);
        parameters.Add("Offset", query.Paggination.Skip);
        ListQuerySqlParts criteria = ListQuerySql.Apply(query, ListColumns, parameters);

        string queries =
            $"""
            SELECT count(*)::int FROM nt.notification n WHERE {MessagesSql}{criteria.Where};

            {ColumnsSql}
            WHERE {MessagesSql}{criteria.Where}
            {criteria.OrderBy}
            LIMIT @PageSize OFFSET @Offset;
            """;

        // The criteria text holds only ListColumns' expressions; every value is a parameter.
#pragma warning disable S2077
        using GridReader result = await connection.QueryMultipleAsync(new CommandDefinition(queries, parameters, cancellationToken: cancellationToken));
#pragma warning restore S2077

        int total = await result.ReadSingleAsync<int>();
        IReadOnlyCollection<StoredMessage> page = [.. (await result.ReadAsync<MessageRow>()).Select(row => row.ToStored())];

        return new ListQueryResponse<StoredMessage>(page, total);
    }

    public async Task<StoredMessage?> GetByIdAsync(Guid id, ScopeReach reach, CancellationToken cancellationToken = default)
    {
        using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        const string query =
            $"""
            {ColumnsSql}
            WHERE n.id = @Id AND {MessagesSql};
            """;

        DynamicParameters parameters = ParametersOf(reach);
        parameters.Add("Id", id);

        MessageRow? row = await connection.QuerySingleOrDefaultAsync<MessageRow>(
            new CommandDefinition(query, parameters, cancellationToken: cancellationToken));

        return row?.ToStored();
    }

    private static DynamicParameters ParametersOf(ScopeReach reach)
    {
        ArgumentNullException.ThrowIfNull(reach);

        DynamicParameters parameters = new();
        parameters.Add(MessageKindParameter, Notification.MessageKind);
        parameters.Add("Everything", reach.Unrestricted);
        parameters.Add("ReachPaths", reach.Entries.Select(entry => entry.Path).ToArray());
        parameters.Add("ReachSubtrees", reach.Entries.Select(entry => entry.IncludeSubtree).ToArray());

        return parameters;
    }

    // Bound by Dapper through its constructor, so the parameter names match the column aliases.
    private sealed record MessageRow(
        Guid Id,
        Guid AudienceScopeId,
        string Title,
        string Body,
        string Importance,
        Guid SentBy,
        DateTime SentAtUtc,
        DateTime? ExpiresAtUtc,
        int ReadCount,
        int AcknowledgedCount)
    {
        public StoredMessage ToStored() => new(
            Id,
            AudienceScopeId,
            Title,
            Body,
            Enum.Parse<NotificationImportance>(Importance),
            SentBy,
            SentAtUtc,
            ExpiresAtUtc,
            ReadCount,
            AcknowledgedCount);
    }
}
