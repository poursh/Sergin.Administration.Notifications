using Sergin.SharedKernel.Application.Localizations;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications;

/// <summary>
/// The Notification aggregate's texts. The two kind texts are literal-text placeholders: an administrator message shows
/// the title and body that were stored, so rendering fills {Title} and {Body} from the row. The texts only the pages show
/// are <c>NotificationUiTexts</c>, in the Blazor RCL.
/// </summary>
public static class NotificationTexts
{
    public static readonly TextCategory Category = TextCategory.Create("Notifications", "Notifications");

    public static readonly TextDefinition Singular = Category.Text("Singular", "Notification");

    public static readonly TextDefinition MessageKindTitle = Category.Text("MessageKindTitle", "{Title}");

    public static readonly TextDefinition MessageKindBody = Category.Text("MessageKindBody", "{Body}");

    /// <summary>The title of a stored notification whose kind is no longer in the catalog (its module was removed).</summary>
    public static readonly TextDefinition UnknownKind = Category.Text("UnknownKind", "Notification");
}
