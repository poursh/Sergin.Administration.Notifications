using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.Send;

// The pipeline passed a caller holding Send anywhere, since the root is not scoped; the audience scope is the real
// target, so Send is checked on it here (spec section 3): a regional manager cannot send to the region's parent. The row
// is written directly, with no outbox hop, and every open circuit is told after the save, since an audience message may
// concern anyone.
internal sealed class SendMessageCommandHandler(
    IScopeAuthorization authorization,
    IScopePathResolver paths,
    INotificationRepository notifications,
    INotificationsUnitOfWork unitOfWork,
    INotificationSignal signal,
    IDateTimeProvider clock) : ICommandHandler<SendMessageCommand, SendMessageCommandResponse>
{
    public async Task<ErrorOr<SendMessageCommandResponse>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!await authorization.CurrentUserHasAsync(MessagePermissions.Send, request.AudienceScopeId, cancellationToken))
        {
            return Error.Forbidden();
        }

        // An unknown or deleted scope grants nothing, so only a system identity gets this far with one.
        if (await paths.GetPathAsync(request.AudienceScopeId, cancellationToken) is not { } path)
        {
            return Error.NotFound();
        }

        var message = Notification.CreateMessage(
            request.AudienceScopeId,
            path,
            request.Title,
            request.Body,
            request.Importance,
            MessageExpiry.ToUtc(request.ExpiresAtUtc),
            clock.UtcNow);

        notifications.Insert(message);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        signal.PublishBroadcast();

        return new SendMessageCommandResponse(message.Id.Value);
    }
}
