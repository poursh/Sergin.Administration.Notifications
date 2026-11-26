using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;

/// <summary>
/// How many visible notifications the reader has not read, and the banner: the oldest visible important notification
/// that asks them to acknowledge it, or null.
/// </summary>
public sealed record NotificationSummary(int UnreadCount, InboxItem? Banner);
