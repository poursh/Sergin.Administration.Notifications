using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;

/// <summary>The sent messages whose audience scope the caller's Read grants reach, newest first unless sorted.</summary>
public sealed record GetMessageListQueryCommand : ListQuery<GetMessageListItem>, IListOf<Notification>
{
    public GetMessageListQueryCommand(
        Paggination paggination,
        Term? term = default,
        Filtering? filtering = default,
        Sorting? sorting = default)
        : base(paggination, term, filtering, sorting)
    {
    }
}
