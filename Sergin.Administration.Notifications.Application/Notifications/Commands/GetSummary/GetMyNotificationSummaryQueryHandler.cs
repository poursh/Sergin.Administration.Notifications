using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.SharedKernel.Application.Commands.Queries;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.GetSummary;

internal sealed class GetMyNotificationSummaryQueryHandler(
    NotificationReachResolver reachResolver,
    INotificationQueryRepository queryRepository,
    NotificationRenderer renderer)
    : IQueryHandler<GetMyNotificationSummaryQuery, NotificationSummary>
{
    public async Task<ErrorOr<NotificationSummary>> Handle(GetMyNotificationSummaryQuery request, CancellationToken cancellationToken)
    {
        NotificationReach? reach = await reachResolver.ResolveAsync(cancellationToken);

        if (reach is null)
        {
            return new NotificationSummary(0, null);
        }

        StoredSummary stored = await queryRepository.GetSummaryAsync(reach, cancellationToken);

        return new NotificationSummary(stored.UnreadCount, stored.Banner is null ? null : renderer.Render(stored.Banner));
    }
}
