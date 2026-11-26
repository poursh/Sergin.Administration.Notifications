using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;

/// <summary>Acknowledges one notification for the signed-in user, which also reads it. Not-found when the caller cannot see it.</summary>
public sealed record AcknowledgeNotificationCommand(NotificationId Id) : ICommand, ISystemCommand;
