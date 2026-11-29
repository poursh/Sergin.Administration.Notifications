using MudBlazor;
using Sergin.Administration.Notifications.Application.Configurations.Notifications;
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

    /// <summary>The administrator's sent messages, for a holder of the Read permission.</summary>
    public static SerginNavItem Messages { get; } = new(
        NotificationsUiTexts.MessagesTitle,
        "/nt/messages",
        Icons.Material.Filled.Campaign,
        Order: 510,
        RequiredPermission: MessagePermissions.Read);

    public static IReadOnlyCollection<SerginNavItem> Items { get; } = [Inbox, Messages];
}
