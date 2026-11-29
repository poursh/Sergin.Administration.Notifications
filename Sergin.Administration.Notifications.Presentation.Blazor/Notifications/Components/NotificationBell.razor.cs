using Microsoft.AspNetCore.Components;
using MudBlazor;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkAllRead;
using Sergin.SharedKernel.Presentation.Blazor.Errors;
using Sergin.SharedKernel.Presentation.Localizations;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The app bar's bell: the unread count as a badge, and the user's inbox as a modal (<see cref="NotificationInbox"/>, which
/// loads itself while the modal is open) with Mark all read. There is no inbox page or drawer entry: this is the whole
/// inbox. Loading, signal, poll and failure handling are <see cref="NotificationLiveComponent"/>'s; the summary is the
/// circuit's <see cref="NotificationSummarySource"/>, shared with the banner.
/// </summary>
public sealed partial class NotificationBell
{
    // The panel is a modal: Escape and a backdrop click close it, as its Close button does.
    private static readonly DialogOptions dialogOptions = new()
    {
        MaxWidth = MaxWidth.Small,
        FullWidth = true,
        CloseOnEscapeKey = true,
        BackdropClick = true,
    };

    private bool open;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private ICultureFormatter Formatter { get; set; } = default!;

    [Inject]
    private IUiErrorPresenter ErrorPresenter { get; set; } = default!;

    [Inject]
    private NotificationSummarySource Summary { get; set; } = default!;

    private bool Loaded { get; set; }

    private bool Visible => Loaded && !IsAnonymous;

    private int Unread { get; set; }

    private string UnreadText => Formatter.Number(Unread);

    private string BellLabel => Localizer.Text(NotificationsUiTexts.BellLabel, new { Count = UnreadText });

    protected override async Task LoadOnceAsync()
    {
        ErrorOr<NotificationSummary> summary = await Summary.GetAsync();

        if (summary.IsError)
        {
            Refused(summary.FirstError);
            return;
        }

        Unread = summary.Value.UnreadCount;
        Loaded = true;
    }

    protected override void OnStarting() => Summary.Listen();

    protected override void Hide()
    {
        Loaded = false;
        open = false;
        Unread = 0;
    }

    // The inbox inside the modal loads itself when the modal renders it.
    internal void Toggle() => open = !open;

    private void Close() => open = false;

    internal Task MarkAllReadAsync() => SendAsync(new MarkAllNotificationsReadCommand());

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
