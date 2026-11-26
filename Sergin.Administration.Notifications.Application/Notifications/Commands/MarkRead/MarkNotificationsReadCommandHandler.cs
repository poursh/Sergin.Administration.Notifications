using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.MarkRead;

internal sealed class MarkNotificationsReadCommandHandler(
    NotificationReachResolver reachResolver,
    INotificationQueryRepository queryRepository,
    INotificationRepository notifications,
    INotificationsUnitOfWork unitOfWork,
    INotificationSignal signal,
    IUserContext userContext,
    IDateTimeProvider clock) : ICommandHandler<MarkNotificationsReadCommand>
{
    public async Task<ErrorOr<Success>> Handle(MarkNotificationsReadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        NotificationReach? reach = await reachResolver.ResolveAsync(cancellationToken);

        if (reach is null)
        {
            return Error.NotFound();
        }

        Guid[] ids = [.. request.Ids.Select(id => id.Value).Distinct()];
        IReadOnlyCollection<Guid> visible = await queryRepository.VisibleIdsAsync(reach, ids, cancellationToken);

        // One id out of reach refuses the whole command, so a page never half-applies.
        if (ids.Any(id => !visible.Contains(id)))
        {
            return Error.NotFound();
        }

        DateTime now = clock.UtcNow;

        foreach (Guid id in ids)
        {
            Notification? notification = await notifications.GetWithReceiptsAsync(new NotificationId(id), cancellationToken);

            if (notification is null)
            {
                return Error.NotFound();
            }

            notification.MarkRead(userContext.Id, now);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        signal.Publish(userContext.Id);

        return Result.Success;
    }
}
