using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;

/// <summary>
/// The signed-in user's own inbox, newest first, rendered in their culture. Untyped on purpose: it names no record and
/// needs no permission, since what it returns is decided by the reach rules, not by a grant on a scope.
/// </summary>
public sealed record GetMyInboxQueryCommand : ListQuery<InboxItem>
{
    public GetMyInboxQueryCommand(Paggination paggination, bool unreadOnly = false, string? kind = null)
        : base(paggination)
    {
        UnreadOnly = unreadOnly;
        Kind = kind;
    }

    /// <summary>Only the notifications the reader has not read.</summary>
    public bool UnreadOnly { get; init; }

    /// <summary>Only the notifications of this kind name; null for every kind.</summary>
    public string? Kind { get; init; }
}
