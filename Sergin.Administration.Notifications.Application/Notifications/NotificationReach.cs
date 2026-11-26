namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// What the visibility predicate needs to know about one reader, read before the query so the SQL stays static and does
/// the filtering itself (spec section 5):
/// <list type="bullet">
/// <item><see cref="LiveScopeIds"/>: every live scope the reader's active grants reach, each grant expanded to its
/// subtree (<c>IScopeDirectory.GetReachableAsync</c>), for an audience granted at or above.</item>
/// <item><see cref="GrantPaths"/>: the path of each active grant's own scope (<c>IScopeDirectory.GetGrantReachAsync</c>),
/// for an audience granted below and for the banner, which only a grant at or below the audience earns.</item>
/// <item><see cref="Permissions"/>: for each permission that narrows a live audience notification, where the reader
/// holds it (<c>IScopedPermissionChecker.GetReachAsync</c>), one entry per grant.</item>
/// </list>
/// Built by <see cref="NotificationReachResolver"/>; a system identity has none, and so no inbox.
/// </summary>
public sealed record NotificationReach(
    Guid UserId,
    IReadOnlyList<Guid> LiveScopeIds,
    IReadOnlyList<string> GrantPaths,
    IReadOnlyList<NotificationPermissionReach> Permissions);

/// <summary>One grant of <paramref name="Permission"/>: its scope's path and whether it covers the subtree.</summary>
public sealed record NotificationPermissionReach(string Permission, string Path, bool IncludeSubtree);
