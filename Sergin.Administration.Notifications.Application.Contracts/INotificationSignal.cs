using Sergin.SharedKernel.Domain.Users;

namespace Sergin.Administration.Notifications.Application;

/// <summary>
/// Tells the open circuits of this process that a notification was stored, the way <c>IRunNotifier</c> does for runs: a
/// signal only, a subscriber re-reads its inbox, so a missed one costs a late refresh and never a wrong figure.
/// </summary>
public interface INotificationSignal
{
    /// <summary>Starts every handler subscribed for <paramref name="user"/>; a failing handler is logged and never reaches the caller. Publish only after the save has committed.</summary>
    void Publish(UserId user);

    /// <summary>Starts every subscribed handler: an audience notification may concern anyone.</summary>
    void PublishBroadcast();

    /// <summary>Hears the notifications for <paramref name="user"/>, and every audience one, until the result is disposed.</summary>
    IDisposable Subscribe(UserId user, Func<Task> handler);
}
