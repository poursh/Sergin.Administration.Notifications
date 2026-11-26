using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;

/// <summary>What the message list may be sorted by; it has no filters, and its search reads the title and the body.</summary>
public static class MessageListFields
{
    public const string Title = "title";

    public const string SentAtUtc = "sentAtUtc";

    public static ListFieldSet Set { get; } = ListFieldSet.Create(ListField.SortOnly(Title), ListField.SortOnly(SentAtUtc, ListFieldKind.Instant));
}
