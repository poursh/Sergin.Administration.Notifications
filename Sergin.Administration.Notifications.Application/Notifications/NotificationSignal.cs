using Microsoft.Extensions.Logging;
using Sergin.SharedKernel.Application.Events;
using Sergin.SharedKernel.Domain.Users;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>The in-process <see cref="INotificationSignal"/>: <see cref="InProcessSubscriptions{TArg}"/> keyed by user.</summary>
internal sealed partial class NotificationSignal : INotificationSignal
{
    private readonly InProcessSubscriptions<bool> subscriptions;
    private readonly ILogger<NotificationSignal> logger;

    public NotificationSignal(ILogger<NotificationSignal> logger)
    {
        this.logger = logger;
        subscriptions = new InProcessSubscriptions<bool>((exception, _) => LogHandlerFaulted(exception));
    }

    public void Publish(UserId user)
    {
        ArgumentNullException.ThrowIfNull(user);

        subscriptions.Publish(user, true);
    }

    public void PublishBroadcast() => subscriptions.Publish(null, true);

    public IDisposable Subscribe(UserId user, Func<Task> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);

        return subscriptions.Add(user, _ => handler());
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "A subscriber to the notification signal failed; the notification is stored.")]
    private partial void LogHandlerFaulted(Exception exception);
}
