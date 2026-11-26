using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// The reads of the reader's inbox, each filtered in SQL by one visibility predicate over a <see cref="NotificationReach"/>
/// (spec section 5), so paging and the unread count agree with what the reader may see.
/// </summary>
public interface INotificationQueryRepository
{
    /// <summary>The permissions that narrow a live, unexpired audience notification: the reach the predicate needs per reader.</summary>
    Task<IReadOnlyCollection<string>> GetAudiencePermissionsAsync(CancellationToken cancellationToken = default);

    /// <summary>A page of what <paramref name="reach"/> sees, newest first, with the total of the same filter.</summary>
    Task<ListQueryResponse<StoredNotification>> GetInboxAsync(
        NotificationReach reach, Paggination paggination, bool unreadOnly, string? kind, CancellationToken cancellationToken = default);

    /// <summary>The unread count and the oldest notification asking the reader to acknowledge it, in one round trip.</summary>
    Task<StoredSummary> GetSummaryAsync(NotificationReach reach, CancellationToken cancellationToken = default);

    /// <summary>
    /// Which of <paramref name="ids"/> <paramref name="reach"/> sees, or every id it sees when <paramref name="ids"/> is
    /// null: the inbox's own predicate, for a write that must act only on visible notifications.
    /// </summary>
    Task<IReadOnlyCollection<Guid>> VisibleIdsAsync(
        NotificationReach reach, IReadOnlyCollection<Guid>? ids, CancellationToken cancellationToken = default);
}

/// <summary>A visible notification as stored, before rendering, with the reader's own state on it.</summary>
public sealed record StoredNotification(
    Guid Id,
    string Kind,
    string? Title,
    string? Body,
    IReadOnlyList<NotificationArgument> Arguments,
    NotificationImportance Importance,
    DateTime RaisedAtUtc,
    bool IsRead,
    bool NeedsAcknowledge,
    string? Href,
    string? SubjectSchema,
    string? SubjectRoot,
    Guid? SubjectId);

/// <summary>The reader's unread count and banner, before rendering.</summary>
public sealed record StoredSummary(int UnreadCount, StoredNotification? Banner);
