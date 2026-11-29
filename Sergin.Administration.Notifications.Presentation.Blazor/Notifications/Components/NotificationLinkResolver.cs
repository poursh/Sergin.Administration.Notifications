using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Application.Tasks;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates.Model;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// Turns what a notification stores into a link at render time. A stored <c>Href</c> is used as given (a site-relative
/// route: anything that is not one is ignored rather than followed, since a notification must never send a reader to
/// another site); else the subject, a module schema and a root type name and an id, goes through the generated-view
/// registry to the root's detail route; neither means no link. A link to the Task runs page (a multi-record run's
/// alert) is dropped unless <c>canOpenTaskRuns</c>: that page needs <see cref="TaskPermissions.Manage"/>, which the
/// component that renders the row checks on any scope, as the nav does (<see cref="CanOpenTaskRunsAsync"/>). The
/// Application layers hold no view knowledge, which is why this lives here.
/// </summary>
public sealed class NotificationLinkResolver(AggregateViewRegistry views)
{
    /// <summary>Whether the signed-in user may open the Task runs page: the permission it needs, on any scope.</summary>
    public static Task<bool> CanOpenTaskRunsAsync(IScopeAuthorization authorization)
    {
        ArgumentNullException.ThrowIfNull(authorization);

        return authorization.CurrentUserHoldsAnywhereAsync(TaskPermissions.Manage);
    }

    public string? Resolve(InboxItem item, bool canOpenTaskRuns)
    {
        ArgumentNullException.ThrowIfNull(item);

        return Resolve(item.Href, item.SubjectSchema, item.SubjectRoot, item.SubjectId, canOpenTaskRuns);
    }

    public string? Resolve(string? href, string? schema, string? root, Guid? id, bool canOpenTaskRuns)
    {
        if (!string.IsNullOrWhiteSpace(href))
        {
            return IsSiteRelative(href) && (canOpenTaskRuns || !IsTaskRuns(href)) ? href : null;
        }

        if (schema is null || root is null || id is not { } subject)
        {
            return null;
        }

        AggregateViewModel? model = views.All.FirstOrDefault(
            candidate => candidate.Schema == schema && candidate.Root.Name == root);

        return model?.Routes.Detail?.Invoke(subject);
    }

    private static bool IsTaskRuns(string href) =>
        href.Length == TaskNotifications.RunsRoute.Length
            ? href.Equals(TaskNotifications.RunsRoute, StringComparison.OrdinalIgnoreCase)
            : href.StartsWith(TaskNotifications.RunsRoute, StringComparison.OrdinalIgnoreCase)
                && href[TaskNotifications.RunsRoute.Length] is '?' or '/' or '#';

    // A browser strips tab, CR and LF anywhere in a URL and reads a backslash as a slash, so a tab or newline after the first
    // slash, or any backslash, would leave the site: any control character or backslash refuses the link, then it must
    // start with one slash only.
    private static bool IsSiteRelative(string href) =>
        !href.Any(character => char.IsControl(character) || character == '\\')
        && href.StartsWith('/')
        && !href.StartsWith("//", StringComparison.Ordinal);
}
