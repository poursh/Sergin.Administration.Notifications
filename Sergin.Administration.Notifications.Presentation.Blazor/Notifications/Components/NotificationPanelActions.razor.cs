using Microsoft.AspNetCore.Components;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkAllRead;
using Sergin.SharedKernel.Presentation.Blazor.Errors;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The inbox section's actions in the app bar panel: Mark all read, disabled while the circuit's
/// <see cref="NotificationSummarySource"/> (the one the watcher reads) counts nothing unread. Loading, signal, poll and
/// failure handling are <see cref="NotificationLiveComponent"/>'s.
/// </summary>
public sealed partial class NotificationPanelActions
{
    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private IUiErrorPresenter ErrorPresenter { get; set; } = default!;

    [Inject]
    private NotificationSummarySource Summary { get; set; } = default!;

    /// <summary>The unread count as of the last successful read.</summary>
    internal int Unread { get; private set; }

    // Mounted on open, after the watcher read: start from its answer so Mark all read does not flicker disabled.
    protected override void OnInitialized() => Unread = Summary.LastUnreadCount ?? 0;

    protected override async Task LoadOnceAsync()
    {
        ErrorOr<NotificationSummary> summary = await Summary.GetAsync();

        if (summary.IsError)
        {
            Refused(summary.FirstError);
            return;
        }

        Unread = summary.Value.UnreadCount;
    }

    protected override void OnStarting() => Summary.Listen();

    protected override void Hide() => Unread = 0;

    // A write notifies a refusal and then reads again whatever the answer: the user's own signal reloads the watcher, but a
    // change made by another process publishes nothing here.
    internal async Task MarkAllReadAsync()
    {
        try
        {
            ErrorOr<Success> result = await Dispatcher.SendAsync(new MarkAllNotificationsReadCommand());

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
