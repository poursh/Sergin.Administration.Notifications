using Microsoft.AspNetCore.Components;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>The message detail's body field: the typed text with its line breaks, shown as stored.</summary>
public sealed partial class MessageBodyValue
{
    /// <summary>What the generated view hands a field component; unused, the body is the value.</summary>
    [Parameter]
    public AggregateViewContext? Context { get; set; }

    /// <summary>The field's value: the message body.</summary>
    [Parameter]
    public object? Value { get; set; }

    private string Text => Value as string ?? string.Empty;
}
