using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetOne;

/// <summary>One sent message, with how many readers have read and acknowledged it; see <c>GetMessageListItem</c> for the scope fields.</summary>
public sealed record MessageQueryResponse(
    Guid Id,
    Guid AudienceScopeId,
    string ScopeName,
    bool ScopeDeleted,
    string Title,
    string Body,
    NotificationImportance Importance,
    string SentBy,
    DateTime SentAtUtc,
    DateTime? ExpiresAtUtc,
    int ReadCount,
    int AcknowledgedCount);
