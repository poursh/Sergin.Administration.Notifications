using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetOne;
using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Application.Securities.Authorization;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.GetOne;

// Not versioned: a message is never edited, only retracted. Outside the caller's Read reach it is not found.
internal sealed class GetMessageByIdQueryCommandHandler(
    IScopeAuthorization authorization,
    IMessageQueryRepository repository,
    MessageNames names) : IQueryHandler<GetMessageByIdQueryCommand, MessageQueryResponse>
{
    public async Task<ErrorOr<MessageQueryResponse>> Handle(GetMessageByIdQueryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        ScopeReach reach = await authorization.CurrentUserReachAsync(MessagePermissions.Read, cancellationToken);

        if (await repository.GetByIdAsync(request.Id.Value, reach, cancellationToken) is not { } message)
        {
            return Error.NotFound();
        }

        MessageNames.Named named = await names.LoadAsync([message], cancellationToken);

        return new MessageQueryResponse(
            message.Id,
            message.AudienceScopeId,
            named.ScopeOf(message),
            named.ScopeDeleted(message),
            message.Title,
            message.Body,
            message.Importance,
            named.SenderOf(message),
            message.SentAtUtc,
            message.ExpiresAtUtc,
            message.ReadCount,
            message.AcknowledgedCount);
    }
}
