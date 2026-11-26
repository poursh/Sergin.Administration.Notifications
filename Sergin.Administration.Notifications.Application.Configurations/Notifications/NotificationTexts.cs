using Sergin.SharedKernel.Application.Localizations;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications;

/// <summary>
/// The Notification aggregate's texts. The two kind texts are literal-text placeholders: an administrator message shows
/// the title and body that were stored, so rendering fills {Title} and {Body} from the row. The fields are the
/// administrator message's: the send command's properties and the message list's and detail's columns (a list column
/// reads the field of its <c>MessageListFields</c> id). The texts only the pages show are <c>NotificationsUiTexts</c>,
/// in the Blazor RCL.
/// </summary>
public static class NotificationTexts
{
    public static readonly TextCategory Category = TextCategory.Create("Notifications", "Notifications");

    private static readonly TextCategory errors = Category.Child("Errors");

    public static readonly TextDefinition Singular = Category.Text("Singular", "Notification");

    public static readonly TextDefinition MessageKindTitle = Category.Text("MessageKindTitle", "{Title}");

    public static readonly TextDefinition MessageKindBody = Category.Text("MessageKindBody", "{Body}");

    /// <summary>The title of a stored notification whose kind is no longer in the catalog (its module was removed).</summary>
    public static readonly TextDefinition UnknownKind = Category.Text("UnknownKind", "Notification");

    public static readonly FieldText AudienceScopeId = Category.Field(
        "AudienceScopeId", "Audience", hint: "Everyone granted in this scope, below it or above it receives the message.");

    public static readonly FieldText Title = Category.Field("Title", "Title");

    public static readonly FieldText Body = Category.Field("Body", "Message", hint: "Plain text, shown as typed.");

    public static readonly FieldText Importance =
        Category.Field("Importance", "Importance", hint: "An important message shows as a banner until it is acknowledged.");

    public static readonly FieldText ExpiresAtUtc =
        Category.Field(
            "ExpiresAtUtc", "Expires", hint: "Optional. The message leaves every inbox at the end of this day, in your time zone.");

    public static readonly FieldText ScopeName = Category.Field("ScopeName", "Audience");

    public static readonly FieldText ScopeDeleted = Category.Field("ScopeDeleted", "Audience scope");

    public static readonly FieldText SentBy = Category.Field("SentBy", "Sent by");

    public static readonly FieldText SentAtUtc = Category.Field("SentAtUtc", "Sent");

    public static readonly FieldText ReadCount = Category.Field("ReadCount", "Read");

    public static readonly FieldText AcknowledgedCount = Category.Field("AcknowledgedCount", "Acknowledged");

    public static readonly EnumTexts<NotificationImportance> ImportanceValues = Category.Values(
        (NotificationImportance.Normal, "Normal", "Shown in the inbox and the bell."),
        (NotificationImportance.Important, "Important", "Also shown as a banner until each reader acknowledges it."));

    /// <summary><c>SendMessageCommandValidator</c>: an expiry that has already passed.</summary>
    public static readonly TextDefinition ExpiryInPast = errors.Text("ExpiryInPast", "The expiry must be in the future.");
}
