using MudBlazor;
using Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;
using Sergin.SharedKernel.Modules;

namespace Sergin.Administration.Notifications.Presentation.Blazor;

/// <summary>
/// The module's part of the app bar panel: one section, the user's inbox. Its watcher reports the unread count to the
/// panel's button, its body is the inbox, and its actions hold Mark all read. A finished task run is recorded as a
/// notification here, so the panel's activity part need not keep one.
/// </summary>
public static class NotificationsAppBar
{
    public static IReadOnlyList<SerginAppBarPanelSection> Sections { get; } =
    [
        new(NotificationsUiTexts.BellTitle, Icons.Material.Filled.Notifications, Order: 100,
            Watcher: typeof(NotificationPanelWatcher), Body: typeof(NotificationInbox),
            Actions: typeof(NotificationPanelActions), RecordsFinishedRuns: true),
    ];
}
