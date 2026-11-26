using Sergin.SharedKernel.Application.Commands;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkAllRead;

/// <summary>Marks every notification the signed-in user can see read for them; what they cannot see is left alone.</summary>
public sealed record MarkAllNotificationsReadCommand : ICommand, ISystemCommand;
