using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetOne;

/// <summary>One sent message; not found when its audience scope is outside the caller's Read grants.</summary>
public sealed record GetMessageByIdQueryCommand(NotificationId Id) : IQuery<MessageQueryResponse>, IGetOneQuery<Notification, NotificationId>;
