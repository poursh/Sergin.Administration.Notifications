using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// The administrator's reads of sent messages, each filtered in SQL by the caller's Read reach: a message is reached when
/// a grant sits at its audience scope, or above it over its subtree ("at or above" only; a grant below an audience does
/// not show its holder who else was told). Retracted messages are never read; a message to a deleted scope still is.
/// </summary>
public interface IMessageQueryRepository
{
    /// <summary>A page of the messages <paramref name="reach"/> covers, with the total of the same filter.</summary>
    Task<ListQueryResponse<StoredMessage>> GetListAsync(ListQuery query, ScopeReach reach, CancellationToken cancellationToken = default);

    /// <summary>The message, or null when it does not exist, was retracted or lies outside <paramref name="reach"/>.</summary>
    Task<StoredMessage?> GetByIdAsync(Guid id, ScopeReach reach, CancellationToken cancellationToken = default);
}

/// <summary>A sent message as stored, before its audience scope and its sender are named.</summary>
public sealed record StoredMessage(
    Guid Id,
    Guid AudienceScopeId,
    string Title,
    string Body,
    NotificationImportance Importance,
    Guid SentBy,
    DateTime SentAtUtc,
    DateTime? ExpiresAtUtc,
    int ReadCount,
    int AcknowledgedCount);
