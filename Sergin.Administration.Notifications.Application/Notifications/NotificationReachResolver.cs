using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Domain.Securities;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// Builds the caller's <see cref="NotificationReach"/>. Every answer comes from SharedKernel's scope contracts, which
/// list live scopes only, so a soft-deleted audience scope drops out of every inbox with no join to the scope tree.
/// </summary>
internal sealed class NotificationReachResolver(
    IUserContext userContext,
    IScopeDirectory directory,
    IScopedPermissionChecker checker,
    INotificationQueryRepository repository)
{
    /// <summary>The caller's reach; null for a system identity, which has no inbox.</summary>
    public async Task<NotificationReach?> ResolveAsync(CancellationToken cancellationToken)
    {
        if (userContext is ISystemUserContext)
        {
            return null;
        }

        Guid userId = userContext.Id.Value;

        IReadOnlyList<ScopeOption> reachable = await directory.GetReachableAsync(cancellationToken);
        ScopeReach grants = await directory.GetGrantReachAsync(cancellationToken);

        List<NotificationPermissionReach> permissions = [];

        foreach (string name in await repository.GetAudiencePermissionsAsync(cancellationToken))
        {
            // A stored name that is not a valid permission narrows its audience to no one.
            if (!Permission.TryCreate(name, out Permission? permission))
            {
                continue;
            }

            ScopeReach reach = await checker.GetReachAsync(userId, permission, cancellationToken);

            permissions.AddRange(EntriesOf(reach).Select(entry => new NotificationPermissionReach(name, entry.Path, entry.IncludeSubtree)));
        }

        return new NotificationReach(
            userId,
            [.. reachable.Select(scope => scope.Id)],
            [.. EntriesOf(grants).Select(entry => entry.Path).Distinct(StringComparer.Ordinal)],
            permissions);
    }

    // An unrestricted reach is the whole tree: one grant at the root over its subtree.
    private static IEnumerable<ScopeReachEntry> EntriesOf(ScopeReach reach) => reach.Unrestricted
        ? [new ScopeReachEntry(AuthorizationScope.RootId, AuthorizationScope.RootPath, IncludeSubtree: true)]
        : reach.Entries;
}
