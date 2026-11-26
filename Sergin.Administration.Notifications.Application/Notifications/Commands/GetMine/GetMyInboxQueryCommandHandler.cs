using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.GetMine;

internal sealed class GetMyInboxQueryCommandHandler(
    NotificationReachResolver reachResolver,
    INotificationQueryRepository queryRepository,
    NotificationRenderer renderer)
    : IListQueryHandler<GetMyInboxQueryCommand, InboxItem>
{
    public async Task<ErrorOr<ListQueryResponse<InboxItem>>> Handle(GetMyInboxQueryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        NotificationReach? reach = await reachResolver.ResolveAsync(cancellationToken);

        if (reach is null)
        {
            return new ListQueryResponse<InboxItem>([], 0);
        }

        ListQueryResponse<StoredNotification> stored = await queryRepository.GetInboxAsync(
            reach, request.Paggination, request.UnreadOnly, request.Kind, cancellationToken);

        IReadOnlyCollection<InboxItem> items = [.. stored.Data.Select(renderer.Render)];

        return new ListQueryResponse<InboxItem>(items, stored.Total);
    }
}
