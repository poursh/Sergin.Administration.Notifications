namespace Sergin.Administration.Notifications.Presentation.Blazor;

/// <summary>
/// The module's own texts that belong to no aggregate: its caption inside the shared Administration drawer group
/// and the placeholder inbox page. Only the UI shows them, so they are declared here.
/// </summary>
public static class NotificationsUiTexts
{
    public static readonly TextCategory Category = TextCategory.Create("Notifications");

    public static readonly TextDefinition MenuTitle = Category.Text("MenuTitle", "Notifications");

    public static readonly TextDefinition InboxTitle = Category.Text("InboxTitle", "Inbox");

    public static readonly TextDefinition InboxEmpty = Category.Text("InboxEmpty", "You have no notifications.");
}
