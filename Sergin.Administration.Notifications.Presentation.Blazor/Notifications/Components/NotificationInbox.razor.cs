using Microsoft.AspNetCore.Components;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Acknowledge;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Commands.Queries;
using Sergin.SharedKernel.Application.Notifications;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Presentation.Blazor.Errors;
using Sergin.SharedKernel.Presentation.Blazor.Layout;
using Sergin.SharedKernel.Presentation.Errors;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The user's whole inbox, the inbox section's body in the app bar panel's modal (there is no inbox page): paged, newest
/// first, filtered by unread and by kind. Opening a notification reads it, follows its link and closes the panel (through
/// the cascaded <see cref="Panel"/>, and tells <see cref="OnOpened"/>). It reloads on the user's signal and on the poll,
/// so Mark all read in the section's actions shows here at once; the loading is <see cref="NotificationLiveComponent"/>'s.
/// </summary>
public sealed partial class NotificationInbox
{
    private const int PageSize = 10;

    private IReadOnlyList<InboxItem> items = [];
    private int Total { get; set; }
    private int PageIndex { get; set; } = 1;
    private bool unreadOnly;
    private string kind = string.Empty;
    private TimeZoneInfo zone = TimeZoneInfo.Utc;
    private SerginProblem? problem;
    private bool loaded;
    private bool canOpenTaskRuns;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private NotificationCatalog Catalog { get; set; } = default!;

    [Inject]
    private IUiErrorPresenter ErrorPresenter { get; set; } = default!;

    [Inject]
    private IScopeAuthorization ScopeAuthorization { get; set; } = default!;

    [Inject]
    private NotificationSummarySource Summary { get; set; } = default!;

    /// <summary>The reader opened a notification, for a host other than the app bar panel.</summary>
    [Parameter]
    public EventCallback OnOpened { get; set; }

    /// <summary>The section context the app bar panel cascades; null outside the panel.</summary>
    [CascadingParameter]
    public SerginAppBarPanelSectionContext? Panel { get; set; }

    private int PageCount => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));

    // Every kind the catalog declares by its title, an administrator message by its own name (its title is the typed one).
    private IReadOnlyList<(string Name, string Label)> Kinds =>
    [
        .. Catalog.Kinds
            .Select(declared => (declared.Name, Label: declared.Name == Notification.MessageKind
                ? Localizer.Text(NotificationsUiTexts.KindMessage)
                : Localizer.Text(declared.Title)))
            .OrderBy(entry => entry.Label, StringComparer.CurrentCultureIgnoreCase),
    ];

    protected override async Task LoadOnceAsync()
    {
        if (!loaded)
        {
            zone = await ReadTimeZoneAsync();
        }

        ErrorOr<ListQueryResponse<InboxItem>> page = await Dispatcher.SendAsync(
            new GetMyInboxQueryCommand(Paggination.Create(PageSize, PageIndex), unreadOnly, kind.Length == 0 ? null : kind));

        if (page.IsError)
        {
            problem = ErrorPresenter.Present(page.FirstError);
            Refused(page.FirstError);
            return;
        }

        // A page left empty by what was read since (the last row of the last page) falls back to the new last page.
        if (page.Value.Data.Count == 0 && PageIndex > 1 && page.Value.Total > 0)
        {
            PageIndex = Math.Max(1, (int)Math.Ceiling(page.Value.Total / (double)PageSize));
            await LoadOnceAsync();
            return;
        }

        canOpenTaskRuns = await NotificationLinkResolver.CanOpenTaskRunsAsync(ScopeAuthorization);
        problem = null;
        items = [.. page.Value.Data];
        Total = page.Value.Total;
        loaded = true;
    }

    protected override void Hide()
    {
        loaded = false;
        items = [];
        Total = 0;
    }

    internal Task UnreadOnlyChangedAsync(bool value)
    {
        unreadOnly = value;
        PageIndex = 1;

        return ReloadAsync();
    }

    internal Task KindChangedAsync(string? value)
    {
        kind = value ?? string.Empty;
        PageIndex = 1;

        return ReloadAsync();
    }

    internal Task PageChangedAsync(int page)
    {
        PageIndex = page;

        return ReloadAsync();
    }

    // The link, if any, is followed by the anchor the row rendered; opening only has to read the notification.
    internal async Task OpenItemAsync(InboxItem item)
    {
        await OnOpened.InvokeAsync();
        await (Panel?.CloseAsync() ?? Task.CompletedTask);

        if (!item.IsRead)
        {
            await SendAsync(new MarkNotificationsReadCommand([new NotificationId(item.Id)]));
        }
    }

    internal Task AcknowledgeAsync(InboxItem item) => SendAsync(new AcknowledgeNotificationCommand(new NotificationId(item.Id)));

    // A write notifies a refusal and then reads again whatever the answer.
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

        // The panel's watcher and the banner read the summary again on their next reload, not the one they just shared.
        Summary.Invalidate();
        await ReloadAsync();
    }
}
