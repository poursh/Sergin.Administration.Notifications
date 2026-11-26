using Microsoft.AspNetCore.Components;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Inbox.Pages;

public sealed partial class InboxPage
{
    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    private static IReadOnlyList<SerginBreadcrumb> Trail => [SerginBreadcrumb.Of(NotificationsNavigation.Inbox)];
}
