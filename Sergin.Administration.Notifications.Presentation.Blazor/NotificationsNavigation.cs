using MudBlazor;
using Sergin.SharedKernel.Modules;
using Sergin.SharedKernel.Presentation.Blazor.Navigation;

namespace Sergin.Administration.Notifications.Presentation.Blazor;

/// <summary>
/// The module's drawer entries, in the shared Administration group. Each entry is also named individually, so a
/// breadcrumb step reads the same label and href as the drawer.
/// </summary>
public static class NotificationsNavigation
{
    public static SerginNavGroup Group => SerginNavGroups.Administration;

    public static SerginNavItem Inbox { get; } = new(
        NotificationsUiTexts.InboxTitle,
        "/nt/inbox",
        Icons.Material.Filled.Notifications,
        Order: 500);

    public static IReadOnlyCollection<SerginNavItem> Items { get; } = [Inbox];
}
