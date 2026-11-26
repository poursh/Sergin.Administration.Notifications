namespace Sergin.Administration.Notifications.Presentation.Blazor;

/// <summary>
/// The module's texts only the UI shows: its caption inside the shared Administration drawer group, the inbox page, and
/// the administrator Messages pages (under <c>notifications.messages.*</c>). The message fields are
/// <c>NotificationTexts</c>, in the Configurations project.
/// </summary>
public static class NotificationsUiTexts
{
    public static readonly TextCategory Category = TextCategory.Create("Notifications");

    private static readonly TextCategory messages = Category.Child("Messages");

    private static readonly TextCategory bell = Category.Child("Bell");

    public static readonly TextDefinition MenuTitle = Category.Text("MenuTitle", "Notifications");

    public static readonly TextDefinition InboxTitle = Category.Text("InboxTitle", "Inbox");

    public static readonly TextDefinition InboxEmpty = Category.Text("InboxEmpty", "You have no notifications.");

    public static readonly TextDefinition BellTitle = bell.Text("Title", "Notifications");

    public static readonly TextDefinition BellLabel = bell.Text(
        "Label", "Notifications, {Count} unread", "{Count} is how many notifications the reader has not read, in the reader's digits.");

    public static readonly TextDefinition MarkAllRead = bell.Text("MarkAllRead", "Mark all read");

    public static readonly TextDefinition OpenInbox = bell.Text("OpenInbox", "Open inbox");

    public static readonly TextDefinition Acknowledge = bell.Text("Acknowledge", "Acknowledge");

    public static readonly TextDefinition Unread = bell.Text("Unread", "Unread");

    public static readonly TextDefinition FilterUnreadOnly = Category.Text("FilterUnreadOnly", "Unread only");

    public static readonly TextDefinition FilterKind = Category.Text("FilterKind", "Kind");

    public static readonly TextDefinition FilterAllKinds = Category.Text("FilterAllKinds", "All kinds");

    public static readonly TextDefinition KindMessage = Category.Text("KindMessage", "Message");

    public static readonly TextDefinition MessagesTitle = messages.Text("Title", "Messages");

    public static readonly TextDefinition NewMessage = messages.Text("New", "New message");

    public static readonly TextDefinition MessagesSearchPlaceholder = messages.Text("SearchPlaceholder", "Search title or message…");

    public static readonly TextDefinition Retract = messages.Text("Retract", "Retract", "Takes a sent message back out of every inbox.");

    public static readonly TextDefinition RetractTitle = messages.Text("RetractTitle", "Retract message");

    public static readonly TextDefinition RetractConfirm = messages.Text(
        "RetractConfirm",
        "Retract {Title}? It leaves every inbox and banner at once, and cannot be sent again.",
        "{Title} is the message's title as the sender typed it.");

    public static readonly TextDefinition ScopeDeleted = messages.Text("ScopeDeleted", "Deleted scope");

    public static readonly TextDefinition ScopeLive = messages.Text("ScopeLive", "Live");

    public static readonly TextDefinition AudiencePick = messages.Text("AudiencePick", "Choose a scope");
}
