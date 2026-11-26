using Microsoft.AspNetCore.Components;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Pages;

/// <summary>The route for the generated message detail view, shown as a page.</summary>
public sealed partial class MessageDetailPage
{
    [Parameter]
    public Guid Id { get; set; }
}
