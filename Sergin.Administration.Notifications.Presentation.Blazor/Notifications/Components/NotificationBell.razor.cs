using Microsoft.AspNetCore.Components;
using MudBlazor;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkAllRead;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Presentation.Blazor.Errors;
using Sergin.SharedKernel.Presentation.Localizations;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The app bar's bell: the unread count as a badge, and a modal panel of the latest notifications (read on open and
/// again whenever the signal or the poll reloads while it is open) with Mark all read and Open inbox. Loading, signal,
/// poll and failure handling are <see cref="NotificationLiveComponent"/>'s; the summary is the circuit's
/// <see cref="NotificationSummarySource"/>, shared with the banner.
/// </summary>
public sealed partial class NotificationBell
{
    private const int PanelSize = 8;

    // The panel is a modal: Escape and a backdrop click close it, as its Close button does.
    private static readonly DialogOptions dialogOptions = new()
    {
        MaxWidth = MaxWidth.Small,
        FullWidth = true,
        CloseOnEscapeKey = true,
        BackdropClick = true,
    };

    private IReadOnlyList<InboxItem> items = [];
    private TimeZoneInfo zone = TimeZoneInfo.Utc;
    private bool loaded;
    private bool open;
    private bool canOpenTaskRuns;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private ICultureFormatter Formatter { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IUiErrorPresenter ErrorPresenter { get; set; } = default!;

    [Inject]
    private NotificationSummarySource Summary { get; set; } = default!;

    private bool Visible => loaded && !IsAnonymous;

    private int Unread { get; set; }

    private string UnreadText => Formatter.Number(Unread);

    private string BellLabel => Localizer.Text(NotificationsUiTexts.BellLabel, new { Count = UnreadText });

    protected override async Task LoadOnceAsync()
    {
        if (!loaded)
        {
            zone = await ReadTimeZoneAsync();
        }

        ErrorOr<NotificationSummary> summary = await Summary.GetAsync();

        if (summary.IsError)
        {
            Refused(summary.FirstError);
            return;
        }

        if (open)
        {
            ErrorOr<ListQueryResponse<InboxItem>> latest = await Dispatcher.SendAsync(
                new GetMyInboxQueryCommand(Paggination.Create(PanelSize, 1)));

            if (latest.IsError)
            {
                Refused(latest.FirstError);
                return;
            }

            items = [.. latest.Value.Data];
        }

        Unread = summary.Value.UnreadCount;
        canOpenTaskRuns = Summary.CanOpenTaskRuns;
        loaded = true;
    }

    protected override void OnStarting() => Summary.Listen();

    protected override void Hide()
    {
        loaded = false;
        open = false;
        items = [];
        Unread = 0;
    }

    internal async Task ToggleAsync()
    {
        open = !open;

        if (open)
        {
            await ReloadAsync();
        }
    }

    private void Close() => open = false;

    // The link, if any, is followed by the anchor the row rendered; opening only has to read the notification.
    internal async Task OpenItemAsync(InboxItem item)
    {
        open = false;

        if (!item.IsRead)
        {
            await SendAsync(new MarkNotificationsReadCommand([new NotificationId(item.Id)]));
        }
    }

    internal Task AcknowledgeAsync(InboxItem item) => SendAsync(new AcknowledgeNotificationCommand(new NotificationId(item.Id)));

    internal Task MarkAllReadAsync() => SendAsync(new MarkAllNotificationsReadCommand());

    private Task OpenInboxAsync()
    {
        open = false;
        Navigation.NavigateTo(NotificationsNavigation.Inbox.Href);

        return Task.CompletedTask;
    }

    // A write notifies a refusal and then reads again whatever the answer: the user's own signal would too, but a
    // change made by another process publishes nothing here.
    private async Task SendAsync(IRequest<ErrorOr<Success>> command)
    {
        try
        {
            ErrorOr<Success> result = await Dispatcher.SendAsync(command);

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

        Summary.Invalidate();
        await ReloadAsync();
    }
}
