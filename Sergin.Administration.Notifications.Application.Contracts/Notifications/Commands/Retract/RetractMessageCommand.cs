using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Retract;

/// <summary>Takes a sent message back: a soft delete, with no expected version, since a notification is not versioned.</summary>
public sealed record RetractMessageCommand(NotificationId Id) : ICommand<RetractMessageCommandResponse>, IDeleteCommand<Notification, NotificationId>;
