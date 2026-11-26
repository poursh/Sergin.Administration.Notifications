using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;
using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Application.Securities.Authorization;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.GetList;

// Only the messages whose audience the caller's Read grants reach (spec section 3): a North admin sees North's and its
// subtree's, a root admin all, and a message to a deleted scope stays listed, marked.
internal sealed class GetMessageListQueryCommandHandler(
    IScopeAuthorization authorization,
    IMessageQueryRepository repository,
    MessageNames names) : IListQueryHandler<GetMessageListQueryCommand, GetMessageListItem>
{
    public async Task<ErrorOr<ListQueryResponse<GetMessageListItem>>> Handle(
        GetMessageListQueryCommand request, CancellationToken cancellationToken)
    {
        ScopeReach reach = await authorization.CurrentUserReachAsync(MessagePermissions.Read, cancellationToken);

        ListQueryResponse<StoredMessage> stored = await repository.GetListAsync(request, reach, cancellationToken);
        MessageNames.Named named = await names.LoadAsync(stored.Data, cancellationToken);

        IReadOnlyCollection<GetMessageListItem> items =
        [
            .. stored.Data.Select(message => new GetMessageListItem(
                message.Id,
                message.AudienceScopeId,
                named.ScopeOf(message),
                named.ScopeDeleted(message),
                message.Title,
                message.Importance,
                named.SenderOf(message),
                message.SentAtUtc,
                message.ExpiresAtUtc,
                message.ReadCount,
                message.AcknowledgedCount)),
        ];

        return new ListQueryResponse<GetMessageListItem>(items, stored.Total);
    }
}
