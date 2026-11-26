using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;

/// <summary>
/// One sent message. <see cref="ScopeDeleted"/> marks a message whose audience scope was deleted: it has left every
/// inbox, and its <see cref="ScopeName"/> is empty, since a deleted scope's name is no longer listed.
/// </summary>
public sealed record GetMessageListItem(
    Guid Id,
    Guid AudienceScopeId,
    string ScopeName,
    bool ScopeDeleted,
    string Title,
    NotificationImportance Importance,
    string SentBy,
    DateTime SentAtUtc,
    DateTime? ExpiresAtUtc,
    int ReadCount,
    int AcknowledgedCount);
