using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates.Model;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// Turns what a notification stores into a link at render time. A stored <c>Href</c> is used as given (a site-relative
/// route: anything that is not one is ignored rather than followed, since a notification must never send a reader to
/// another site); else the subject, a module schema and a root type name and an id, goes through the generated-view
/// registry to the root's detail route; neither means no link. The Application layers hold no view knowledge, which is
/// why this lives here.
/// </summary>
public sealed class NotificationLinkResolver(AggregateViewRegistry views)
{
    public string? Resolve(InboxItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return Resolve(item.Href, item.SubjectSchema, item.SubjectRoot, item.SubjectId);
    }

    public string? Resolve(string? href, string? schema, string? root, Guid? id)
    {
        if (!string.IsNullOrWhiteSpace(href))
        {
            return IsSiteRelative(href) ? href : null;
        }

        if (schema is null || root is null || id is not { } subject)
        {
            return null;
        }

        AggregateViewModel? model = views.All.FirstOrDefault(
            candidate => candidate.Schema == schema && candidate.Root.Name == root);

        return model?.Routes.Detail?.Invoke(subject);
    }

    // A browser strips tab, CR and LF anywhere in a URL and reads a backslash as a slash, so a tab or newline after the first
    // slash, or any backslash, would leave the site: any control character or backslash refuses the link, then it must
    // start with one slash only.
    private static bool IsSiteRelative(string href) =>
        !href.Any(character => char.IsControl(character) || character == '\\')
        && href.StartsWith('/')
        && !href.StartsWith("//", StringComparison.Ordinal);
}
