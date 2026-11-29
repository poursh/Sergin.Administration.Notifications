namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// The reader's receipts, written set-based over the inbox's own visibility predicate (spec section 5) rather than through
/// the aggregate: a write never loads another user's receipts, and two first writes at once land on one row. The first
/// timestamp wins, so a repeat is a no-op that still succeeds.
/// </summary>
public interface INotificationReceiptWriter
{
    /// <summary>
    /// Reads, for <paramref name="reach"/>'s user, every notification of <paramref name="ids"/> it sees, or every one it
    /// sees when <paramref name="ids"/> is null; with ids, nothing is written unless it sees them all. Answers how many of
    /// them it sees.
    /// </summary>
    Task<int> MarkReadAsync(NotificationReach reach, IReadOnlyCollection<Guid>? ids, DateTime now, CancellationToken cancellationToken = default);

    /// <summary>
    /// Acknowledges, and reads, notification <paramref name="id"/> for <paramref name="reach"/>'s user when it is one they
    /// are asked to acknowledge: visible, important and in their banner reach. False, writing nothing, otherwise.
    /// </summary>
    Task<bool> AcknowledgeAsync(NotificationReach reach, Guid id, DateTime now, CancellationToken cancellationToken = default);
}
