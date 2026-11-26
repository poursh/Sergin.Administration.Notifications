using Sergin.SharedKernel.Domain.Repositories;

namespace Sergin.Administration.Notifications.Domain.Notifications;

public interface INotificationRepository : IRepository<Notification, NotificationId>
{
    /// <summary>The notification with its receipts loaded, which <c>MarkRead</c> and <c>Acknowledge</c> need; null when it does not exist.</summary>
    Task<Notification?> GetWithReceiptsAsync(NotificationId id, CancellationToken cancellationToken = default);
}
