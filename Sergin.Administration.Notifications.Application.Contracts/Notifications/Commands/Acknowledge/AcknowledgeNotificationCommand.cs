using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;

/// <summary>
/// Acknowledges one notification for the signed-in user, which also reads it. Not-found unless it is one they are asked to
/// acknowledge: visible to them, important, and in their banner reach.
/// </summary>
public sealed record AcknowledgeNotificationCommand(NotificationId Id) : ICommand, ISystemCommand;
