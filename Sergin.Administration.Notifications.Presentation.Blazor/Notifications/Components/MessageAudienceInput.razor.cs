using System.Globalization;
using Microsoft.AspNetCore.Components;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates.Model;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The audience scope of a new message, picked from the scopes the scope picker lists (every live scope an active grant
/// of the caller reaches). The list offers more than the caller may send to; the server checks Send on the scope picked.
/// </summary>
public sealed partial class MessageAudienceInput
{
    private IReadOnlyList<ScopeOption> scopes = [];

    /// <summary>The scope picked so far, or nothing before the first pick.</summary>
    [Parameter]
    public object? Value { get; set; }

    [Parameter]
    public EventCallback<object?> ValueChanged { get; set; }

    [Parameter]
    public FormFieldView Field { get; set; } = default!;

    [Inject]
    private IScopeDirectory Directory { get; set; } = default!;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    private Guid Picked => Value is Guid id ? id : Guid.Empty;

    private string? HintShown => Field.Label.Hint is { } hint ? Localizer.Text(hint) : null;

    protected override async Task OnInitializedAsync() => scopes = await Directory.GetReachableAsync();

    private string NameOf(Guid id) => scopes.FirstOrDefault(scope => scope.Id == id)?.Name ?? string.Empty;

    private static string IndentOf(ScopeOption scope) =>
        string.Create(CultureInfo.InvariantCulture, $"padding-inline-start: {scope.Depth}rem");

    private Task PickedChangedAsync(Guid id) => ValueChanged.InvokeAsync(id);
}
