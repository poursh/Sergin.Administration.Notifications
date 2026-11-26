using Sergin.SharedKernel.Domain;
using Sergin.SharedKernel.Domain.Users;

namespace Sergin.Administration.Notifications.Domain.Notifications.Receipts;

/// <summary>
/// What one user did with one notification: when they read it and when they acknowledged it. Keyed by notification and
/// user, written lazily by <see cref="Notification.MarkRead"/> and <see cref="Notification.Acknowledge"/>; it has no life
/// of its own and no repository.
/// </summary>
public class NotificationReceipt : Entity
{
    private NotificationReceipt() { }

    public NotificationId NotificationId { get; private set; } = default!;

    public UserId UserId { get; private set; } = default!;

    public DateTime? ReadAtUtc { get; private set; }

    public DateTime? AcknowledgedAtUtc { get; private set; }

    public override object?[] GetKeys() => [NotificationId, UserId];

    // internal: Notification.MarkRead and Acknowledge are the only callers.
    internal static NotificationReceipt Create(NotificationId notificationId, UserId userId) =>
        new() { NotificationId = notificationId, UserId = userId };

    // The first timestamp wins, so a repeat is a no-op.
    internal void Read(DateTime now) => ReadAtUtc ??= now;

    internal void Acknowledge(DateTime now) => AcknowledgedAtUtc ??= now;
}
