using Microsoft.Extensions.Logging;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Events.Integration;
using Sergin.SharedKernel.Application.Notifications;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Domain.Users;

namespace Sergin.Administration.Notifications.Application.Notifications.Consumers;

/// <summary>
/// Stores a raised notification as a <see cref="Notification"/> row, once per delivery (the inbox) in one save with the
/// inbox row, then wakes <see cref="INotificationSignal"/> subscribers after that save has committed
/// (<see cref="OnCommittedAsync"/>). An audience's scope path is resolved through SharedKernel's
/// <see cref="IScopePathResolver"/> when the row is written; a scope that no longer exists leaves no row and the
/// delivery is not retried (the inbox row is saved, so it is final).
/// </summary>
internal sealed partial class NotificationRaisedHandler(
    IInbox<INotificationsUnitOfWork> inbox,
    INotificationsUnitOfWork unitOfWork,
    INotificationRepository notifications,
    IScopePathResolver scopePaths,
    INotificationSignal signal,
    ILogger<NotificationRaisedHandler> logger)
    : InboxIntegrationEventHandler<NotificationRaisedIntegrationEvent, INotificationsUnitOfWork>(inbox, unitOfWork)
{
    // The handler is resolved per delivery scope, so this belongs to the one delivery being handled.
    private Notification? stored;

    public override async Task Handle(NotificationRaisedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        NotificationRecipient recipient = integrationEvent.Recipient;
        string? path = null;

        if (recipient.AudienceScopeId is { } scopeId)
        {
            path = await scopePaths.GetPathAsync(scopeId, cancellationToken);

            if (path is null)
            {
                LogUnknownScope(integrationEvent.Id, scopeId);
                return;
            }
        }

        var notification = Notification.Raise(
            integrationEvent.Id,
            integrationEvent.Kind,
            recipient.UserId is { } userId ? new UserId(userId) : null,
            recipient.AudienceScopeId,
            path,
            recipient.RequiredPermission,
            integrationEvent.Arguments,
            integrationEvent.Subject?.Schema,
            integrationEvent.Subject?.Root,
            integrationEvent.Subject?.Id,
            integrationEvent.Href,
            integrationEvent.Importance,
            integrationEvent.OccurredOnUtc,
            integrationEvent.ExpiresAtUtc);

        notifications.Insert(notification);
        stored = notification;
    }

    protected override Task OnCommittedAsync(NotificationRaisedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        if (stored?.RecipientUserId is { } user)
        {
            signal.Publish(user);
        }
        else if (stored is not null)
        {
            signal.PublishBroadcast();
        }

        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Notification event {EventId} is for scope {ScopeId}, which no longer exists; nothing is stored.")]
    private partial void LogUnknownScope(Guid eventId, Guid scopeId);
}
