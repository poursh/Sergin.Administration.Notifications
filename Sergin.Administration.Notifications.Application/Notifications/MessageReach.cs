using Sergin.SharedKernel.Application.Securities.Authorization;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// The admin pages' reach rule in code, the same one <see cref="IMessageQueryRepository"/> applies in SQL: a grant
/// reaches an audience at its own scope, or above it when it covers its subtree.
/// </summary>
internal static class MessageReach
{
    public static bool Covers(ScopeReach reach, string audiencePath)
    {
        ArgumentNullException.ThrowIfNull(reach);

        return reach.Unrestricted || reach.Entries.Any(entry =>
            entry.Path == audiencePath
            || entry.IncludeSubtree
                && audiencePath.Length > entry.Path.Length
                && audiencePath[entry.Path.Length] == '.'
                && audiencePath.StartsWith(entry.Path, StringComparison.Ordinal));
    }
}
