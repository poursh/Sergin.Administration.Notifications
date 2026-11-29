using Microsoft.AspNetCore.Components;
using MudBlazor;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.SharedKernel.Domain.Notifications;
using Sergin.SharedKernel.Presentation.Localizations;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

public sealed partial class NotificationRow
{
    [Parameter, EditorRequired]
    public InboxItem Item { get; set; } = default!;

    /// <summary>Whether the reader may open the Task runs page; a link to it is dropped otherwise.</summary>
    [Parameter]
    public bool CanOpenTaskRuns { get; set; }

    [Parameter]
    public TimeZoneInfo Zone { get; set; } = TimeZoneInfo.Utc;

    /// <summary>The reader opened the notification: the parent reads it (the link, if any, is followed by the anchor).</summary>
    [Parameter]
    public EventCallback<InboxItem> OnOpen { get; set; }

    [Parameter]
    public EventCallback<InboxItem> OnAcknowledge { get; set; }

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    [Inject]
    private ICultureFormatter Formatter { get; set; } = default!;

    [Inject]
    private NotificationLinkResolver Links { get; set; } = default!;

    private string? Link => Links.Resolve(Item, CanOpenTaskRuns);

    private string UnreadLabel => Localizer.Text(NotificationsUiTexts.Unread);

    private string TitleClass => Item.IsRead ? "mud-text-secondary" : "font-weight-bold";

    private string WhenText =>
        Formatter.DateTime(new DateTimeOffset(DateTime.SpecifyKind(Item.RaisedAtUtc, DateTimeKind.Utc)), Zone);

    private string IconOf => Item.Importance == NotificationImportance.Important ? Icons.Material.Outlined.PriorityHigh : Icons.Material.Outlined.Notifications;

    private Color ColorOf => Item.Importance == NotificationImportance.Important ? Color.Warning : Color.Default;

    private Task OpenAsync() => OnOpen.InvokeAsync(Item);

    private Task AcknowledgeAsync() => OnAcknowledge.InvokeAsync(Item);
}
