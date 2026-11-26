using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;

/// <summary>
/// An administrator's message to everyone the audience scope reaches (spec section 5). The notification root is not
/// scoped, so the handler checks the Send permission on <see cref="AudienceScopeId"/> itself.
/// </summary>
public sealed record SendMessageCommand(
    Guid AudienceScopeId,
    MessageTitle Title,
    MessageBody Body,
    NotificationImportance Importance,
    DateTime? ExpiresAtUtc) : ICommand<SendMessageCommandResponse>, ICreateCommand<Notification, NotificationId>;
