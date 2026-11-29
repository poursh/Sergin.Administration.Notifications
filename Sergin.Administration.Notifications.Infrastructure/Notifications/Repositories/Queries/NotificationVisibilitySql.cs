using Sergin.Administration.Notifications.Application.Notifications;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories.Queries;

/// <summary>
/// Spec section 5 in SQL, over a <c>nt.notification</c> aliased <c>n</c> and the parameters <see cref="ParametersOf"/>
/// builds from a <see cref="NotificationReach"/>: one definition the inbox reads and the receipt writes share, so a write
/// acts on exactly what the reader sees. <c>nt.notification</c> is soft-deletable and raw SQL is not reached by EF's query
/// filter, so <see cref="Live"/> filters <c>deleted_at_utc IS NULL</c> itself.
/// </summary>
internal static class NotificationVisibilitySql
{
    public const string Live = "n.deleted_at_utc IS NULL AND (n.expires_at_utc IS NULL OR n.expires_at_utc > now())";

    // Liveness first: an audience is a candidate only when it is a live scope the reader reaches (granted at or above,
    // the directory listing live scopes only) or an ancestor of a scope a grant sits on (granted below; an ancestor of a
    // live scope is live). A deleted audience scope is neither, so it leaves every inbox. Then the permission, if any.
    public const string Visible =
        $"""
        {Live}
        AND (n.recipient_user_id = @UserId
             OR (n.audience_scope_id IS NOT NULL
                 AND (n.audience_scope_id = ANY(@LiveScopeIds) OR n.audience_scope_path @> @GrantPaths::ltree[])
                 AND (n.required_permission IS NULL OR {PermissionReached})))
        """;

    /// <summary>An important notification in the reader's banner reach: one they are asked to acknowledge, acknowledged yet or not.</summary>
    public const string Acknowledgeable = $"n.importance = '{ImportantValue}' AND {BannerReach}";

    private const string ImportantValue = nameof(NotificationImportance.Important);

    // A permission grant e matches an audience A when it sits at or below A (e.path <@ A), or above A over its subtree,
    // or exactly at A without it.
    private const string PermissionReached =
        """
        EXISTS (SELECT 1
                FROM unnest(@PermissionNames::text[], @PermissionPaths::ltree[], @PermissionSubtrees::boolean[]) AS e(permission, path, include_subtree)
                WHERE e.permission = n.required_permission
                  AND (e.path <@ n.audience_scope_path
                       OR (n.audience_scope_path <@ e.path AND (e.include_subtree OR n.audience_scope_path = e.path))))
        """;

    private const string PermissionAtOrBelow =
        """
        EXISTS (SELECT 1
                FROM unnest(@PermissionNames::text[], @PermissionPaths::ltree[]) AS e(permission, path)
                WHERE e.permission = n.required_permission AND e.path <@ n.audience_scope_path)
        """;

    // The banner reach is narrower: one-user notifications always, an audience only for a grant at or below it.
    private const string BannerReach =
        $"""
        (n.recipient_user_id = @UserId
         OR (n.required_permission IS NULL AND n.audience_scope_path @> @GrantPaths::ltree[])
         OR (n.required_permission IS NOT NULL AND {PermissionAtOrBelow}))
        """;

    public static DynamicParameters ParametersOf(NotificationReach reach)
    {
        ArgumentNullException.ThrowIfNull(reach);

        DynamicParameters parameters = new();
        parameters.Add("UserId", reach.UserId);
        parameters.Add("LiveScopeIds", reach.LiveScopeIds.ToArray());
        parameters.Add("GrantPaths", reach.GrantPaths.ToArray());

        // Parallel arrays, one element per grant of a narrowing permission, unnested side by side in the SQL.
        parameters.Add("PermissionNames", reach.Permissions.Select(entry => entry.Permission).ToArray());
        parameters.Add("PermissionPaths", reach.Permissions.Select(entry => entry.Path).ToArray());
        parameters.Add("PermissionSubtrees", reach.Permissions.Select(entry => entry.IncludeSubtree).ToArray());

        return parameters;
    }
}
