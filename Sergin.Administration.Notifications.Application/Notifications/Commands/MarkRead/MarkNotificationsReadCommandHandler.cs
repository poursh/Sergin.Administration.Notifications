using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.MarkRead;

internal sealed class MarkNotificationsReadCommandHandler(
    NotificationReachResolver reachResolver,
    INotificationReceiptWriter receipts,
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

        // One id out of reach refuses the whole command, so a page never half-applies: the writer then writes nothing.
        if (await receipts.MarkReadAsync(reach, ids, clock.UtcNow, cancellationToken) != ids.Length)
        {
            return Error.NotFound();
        }

        signal.Publish(userContext.Id);

        return Result.Success;
    }
}
