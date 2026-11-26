using System.Data.Common;
using Sergin.SharedKernel.Application.Events.Integration;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Infrastracture.Data;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications;

/// <summary>
/// Rewrites <c>audience_scope_path</c> of the notifications addressed to the scopes a move re-pathed. A notification is
/// not a scoped aggregate (SharedKernel's rewrite only knows <c>scope_path</c>), so the module follows the move itself,
/// the same way: each scope's path is looked up as it is now, never taken from the event, so no inbox is needed, and a
/// redelivered or out-of-order event ends with the current paths. A scope that no longer exists is skipped (its
/// notifications are already out of every reach). Retracted rows are rewritten too, so the column never goes stale.
/// One UPDATE per scope, straight to the database: no audit stamp, since the path is derived from the scope tree.
/// </summary>
internal sealed class AudiencePathRewriteHandler(IDbConnectionFactory connectionFactory, IScopePathResolver paths)
    : IIntegrationEventHandler<ScopesMovedIntegrationEvent>
{
    private const string RewriteSql =
        """
        UPDATE nt.notification
        SET audience_scope_path = @Path::ltree
        WHERE audience_scope_id = @ScopeId AND audience_scope_path IS DISTINCT FROM @Path::ltree;
        """;

    public async Task Handle(ScopesMovedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        await using DbConnection connection = await connectionFactory.CreateConnectionAsync();

        foreach (Guid scopeId in integrationEvent.ScopeIds.Distinct())
        {
            if (await paths.GetPathAsync(scopeId, cancellationToken) is not { } path)
            {
                continue;
            }

            await connection.ExecuteAsync(new CommandDefinition(RewriteSql, new { Path = path, ScopeId = scopeId }, cancellationToken: cancellationToken));
        }
    }
}
