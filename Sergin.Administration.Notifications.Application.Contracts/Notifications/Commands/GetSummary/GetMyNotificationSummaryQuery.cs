using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;

/// <summary>The signed-in user's unread count and banner, for the bell and the banner. Untyped, like the inbox query.</summary>
public sealed record GetMyNotificationSummaryQuery : IQuery<NotificationSummary>;
