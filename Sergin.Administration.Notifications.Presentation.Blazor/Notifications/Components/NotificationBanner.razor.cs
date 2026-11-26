using Microsoft.AspNetCore.Components;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Presentation.Blazor.Errors;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The banner above every page: the oldest important notification the user is in the banner reach of and has not
/// acknowledged, with Acknowledge. Acknowledging reads the summary again, which brings the next one. Loading, signal,
/// poll and failure handling are <see cref="NotificationLiveComponent"/>'s.
/// </summary>
public sealed partial class NotificationBanner
{
    private InboxItem? banner;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private NotificationLinkResolver Links { get; set; } = default!;

    [Inject]
    private IUiErrorPresenter ErrorPresenter { get; set; } = default!;

    protected override async Task LoadOnceAsync()
    {
        ErrorOr<NotificationSummary> summary = await Dispatcher.SendAsync(new GetMyNotificationSummaryQuery());

        if (summary.IsError)
        {
            Refused(summary.FirstError);
            return;
        }

        banner = summary.Value.Banner;
    }

    protected override void Hide() => banner = null;

    internal async Task AcknowledgeAsync()
    {
        if (banner is not { } item)
        {
            return;
        }

        try
        {
            ErrorOr<Success> result = await Dispatcher.SendAsync(new AcknowledgeNotificationCommand(new NotificationId(item.Id)));

            if (result.IsError)
            {
                ErrorPresenter.Notify(result.Errors);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // A click handler: anything escaping here would fault the circuit.
            ErrorPresenter.Notify(Error.Unexpected());
        }

        await ReloadAsync();
    }
}
