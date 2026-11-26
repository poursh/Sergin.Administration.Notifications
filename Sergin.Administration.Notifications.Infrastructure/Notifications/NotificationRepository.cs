using Microsoft.EntityFrameworkCore;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.Administration.Notifications.Infrastructure.Data;
using Sergin.SharedKernel.Infrastructure.Data.EFCore.Repositories;

namespace Sergin.Administration.Notifications.Infrastructure.Notifications;

internal class NotificationRepository(INotificationsDbContext dbContext)
    : EfRepository<Notification, NotificationId>(dbContext), INotificationRepository
{
    public Task<Notification?> GetWithReceiptsAsync(NotificationId id, CancellationToken cancellationToken = default) =>
        Set.Include(notification => notification.Receipts)
            .SingleOrDefaultAsync(notification => notification.Id == id, cancellationToken);
}
