using Microsoft.AspNetCore.Components;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates.Model;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The body of a new message, a multi-line field the generated text input is not. It hands the form the text; the
/// pipeline's validator checks it on submit.
/// </summary>
public sealed partial class MessageBodyInput
{
    private const int MaxLength = MessageBody.MaxLength;

    [Parameter]
    public object? Value { get; set; }

    [Parameter]
    public EventCallback<object?> ValueChanged { get; set; }

    [Parameter]
    public FormFieldView Field { get; set; } = default!;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    private string? HintShown => Field.Label.Hint is { } hint ? Localizer.Text(hint) : null;

    private Task TextChangedAsync(string? text) => ValueChanged.InvokeAsync(text);
}
