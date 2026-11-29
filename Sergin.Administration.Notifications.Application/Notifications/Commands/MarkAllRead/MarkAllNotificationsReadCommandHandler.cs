using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkAllRead;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.MarkAllRead;

internal sealed class MarkAllNotificationsReadCommandHandler(
    NotificationReachResolver reachResolver,
    INotificationReceiptWriter receipts,
    INotificationSignal signal,
    IUserContext userContext,
    IDateTimeProvider clock) : ICommandHandler<MarkAllNotificationsReadCommand>
{
    public async Task<ErrorOr<Success>> Handle(MarkAllNotificationsReadCommand request, CancellationToken cancellationToken)
    {
        NotificationReach? reach = await reachResolver.ResolveAsync(cancellationToken);

        // A system identity has no inbox, so there is nothing to mark.
        if (reach is null)
        {
            return Result.Success;
        }

        await receipts.MarkReadAsync(reach, null, clock.UtcNow, cancellationToken);
        signal.Publish(userContext.Id);

        return Result.Success;
    }
}
