using Microsoft.AspNetCore.Components;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.SharedKernel.Presentation.Blazor.Layout;
using Sergin.SharedKernel.Presentation.Localizations;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The inbox section's watcher in the app bar panel: renders nothing, and reports the unread count to the panel (the dot
/// while any is unread, and the section's part of the button's label). Loading, signal, poll and failure handling are
/// <see cref="NotificationLiveComponent"/>'s, so it first reads after the first interactive render and never during the
/// prerender; the summary is the circuit's <see cref="NotificationSummarySource"/>, shared with the banner and the
/// section's actions. A failed read hides the section only.
/// </summary>
public sealed class NotificationPanelWatcher : NotificationLiveComponent
{
    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private ICultureFormatter Formatter { get; set; } = default!;

    [Inject]
    private NotificationSummarySource Summary { get; set; } = default!;

    /// <summary>The section context the panel cascades; null outside the panel.</summary>
    [CascadingParameter]
    public SerginAppBarPanelSectionContext? Panel { get; set; }

    /// <summary>The unread count as of the last successful read.</summary>
    internal int Unread { get; private set; }

    protected override async Task LoadOnceAsync()
    {
        ErrorOr<NotificationSummary> summary = await Summary.GetAsync();

        if (summary.IsError)
        {
            Refused(summary.FirstError);
            return;
        }

        Unread = summary.Value.UnreadCount;

        if (Panel is not null)
        {
            await Panel.ReportAsync(Unread > 0, Localizer.Text(NotificationsUiTexts.BellLabel, new { Count = Formatter.Number(Unread) }));
        }
    }

    protected override void OnStarting() => Summary.Listen();

    protected override void Hide()
    {
        Unread = 0;

        // Hide is synchronous; the panel's change callback only schedules its own render.
        _ = Panel?.HideAsync();
    }
}
