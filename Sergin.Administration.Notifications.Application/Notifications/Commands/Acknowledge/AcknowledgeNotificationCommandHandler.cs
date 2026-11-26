using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.Acknowledge;

internal sealed class AcknowledgeNotificationCommandHandler(
    NotificationReachResolver reachResolver,
    INotificationQueryRepository queryRepository,
    INotificationRepository notifications,
    INotificationsUnitOfWork unitOfWork,
    INotificationSignal signal,
    IUserContext userContext,
    IDateTimeProvider clock) : ICommandHandler<AcknowledgeNotificationCommand>
{
    public async Task<ErrorOr<Success>> Handle(AcknowledgeNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        NotificationReach? reach = await reachResolver.ResolveAsync(cancellationToken);

        if (reach is null)
        {
            return Error.NotFound();
        }

        IReadOnlyCollection<Guid> visible = await queryRepository.VisibleIdsAsync(reach, [request.Id.Value], cancellationToken);
        Notification? notification = visible.Contains(request.Id.Value)
            ? await notifications.GetWithReceiptsAsync(request.Id, cancellationToken)
            : null;

        if (notification is null)
        {
            return Error.NotFound();
        }

        ErrorOr<Success> result = notification.Acknowledge(userContext.Id, clock.UtcNow);

        if (result.IsError)
        {
            return result;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        signal.Publish(userContext.Id);

        return Result.Success;
    }
}
