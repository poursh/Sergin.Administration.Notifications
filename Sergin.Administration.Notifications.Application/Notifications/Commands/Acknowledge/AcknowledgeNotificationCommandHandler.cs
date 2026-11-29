using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.Acknowledge;

internal sealed class AcknowledgeNotificationCommandHandler(
    NotificationReachResolver reachResolver,
    INotificationReceiptWriter receipts,
    INotificationSignal signal,
    IUserContext userContext,
    IDateTimeProvider clock) : ICommandHandler<AcknowledgeNotificationCommand>
{
    public async Task<ErrorOr<Success>> Handle(AcknowledgeNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        NotificationReach? reach = await reachResolver.ResolveAsync(cancellationToken);

        // Out of reach, unknown, retracted, or not one the reader is asked to acknowledge (not important, or outside the
        // banner reach): the same not-found, so the answer says nothing about a notification the reader cannot act on.
        if (reach is null || !await receipts.AcknowledgeAsync(reach, request.Id.Value, clock.UtcNow, cancellationToken))
        {
            return Error.NotFound();
        }

        signal.Publish(userContext.Id);

        return Result.Success;
    }
}
