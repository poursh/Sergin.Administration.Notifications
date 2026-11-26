using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;

/// <summary>
/// Marks the given notifications read for the signed-in user. Own-state, like the inbox query: untyped and
/// unconfigured, since the reach rules decide what the caller may touch. An id the caller cannot see answers not-found
/// and nothing is saved.
/// </summary>
public sealed record MarkNotificationsReadCommand(IReadOnlyList<NotificationId> Ids) : ICommand, ISystemCommand;
