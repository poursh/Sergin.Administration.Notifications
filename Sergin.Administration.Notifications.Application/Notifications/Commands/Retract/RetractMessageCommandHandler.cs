using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Retract;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Authorization;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.Retract;

// A soft delete, so the message leaves every inbox and banner at once; retracting twice is not found, since the query
// filter hides a retracted row. Send must reach the audience at or above it, the rule the admin list reads by: a caller
// who cannot even read the message is told it does not exist, one who reads it but may not send there is refused.
internal sealed class RetractMessageCommandHandler(
    IScopeAuthorization authorization,
    INotificationRepository notifications,
    INotificationsUnitOfWork unitOfWork,
    INotificationSignal signal) : ICommandHandler<RetractMessageCommand, RetractMessageCommandResponse>
{
    public async Task<ErrorOr<RetractMessageCommandResponse>> Handle(RetractMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        Notification? message = await notifications.GetAsync(request.Id, cancellationToken);

        if (message is not { IsMessage: true, AudienceScopeId: not null, AudienceScopePath: { } path })
        {
            return Error.NotFound();
        }

        // Judged on the stored path like Read, not by a live check on the scope id, so a message to a deleted scope is
        // still retractable by a holder of Send above it.
        ScopeReach sendable = await authorization.CurrentUserReachAsync(MessagePermissions.Send, cancellationToken);

        if (!MessageReach.Covers(sendable, path))
        {
            ScopeReach readable = await authorization.CurrentUserReachAsync(MessagePermissions.Read, cancellationToken);

            return MessageReach.Covers(readable, path) ? Error.Forbidden() : Error.NotFound();
        }

        notifications.Remove(message);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        signal.PublishBroadcast();

        return new RetractMessageCommandResponse(message.Id.Value);
    }
}
