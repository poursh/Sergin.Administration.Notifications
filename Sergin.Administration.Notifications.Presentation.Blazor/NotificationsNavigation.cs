using MudBlazor;
using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.SharedKernel.Modules;
using Sergin.SharedKernel.Presentation.Blazor.Navigation;

namespace Sergin.Administration.Notifications.Presentation.Blazor;

/// <summary>
/// The module's drawer entries, in the shared Administration group. Each entry is also named individually, so a
/// breadcrumb step reads the same label and href as the drawer. A user's own notifications have no entry: the inbox is
/// a section of the app bar panel (<see cref="NotificationsAppBar"/>), so a reader with no administrator permission sees nothing of this module in the drawer.
/// </summary>
public static class NotificationsNavigation
{
    public static SerginNavGroup Group => SerginNavGroups.Administration;

    /// <summary>The administrator's sent messages, for a holder of the Read permission.</summary>
    public static SerginNavItem Messages { get; } = new(
        NotificationsUiTexts.MessagesTitle,
        "/nt/messages",
        Icons.Material.Filled.Campaign,
        Order: 510,
        RequiredPermission: MessagePermissions.Read);

    public static IReadOnlyCollection<SerginNavItem> Items { get; } = [Messages];
}
