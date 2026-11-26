using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Notifications;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications;

/// <summary>The one kind this module declares: an administrator message, the only kind whose title and body are typed text.</summary>
public static class MessageNotifications
{
    public static NotificationKind Message { get; } = NotificationKind.Create(
        Notification.MessageKind, NotificationTexts.MessageKindTitle, NotificationTexts.MessageKindBody);
}
