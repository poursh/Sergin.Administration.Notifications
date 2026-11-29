using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using Sergin.SharedKernel.Presentation;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates.Model;
using Sergin.SharedKernel.Presentation.Blazor.TimeZones;
using Sergin.SharedKernel.Presentation.Localizations;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The expiry of a new message as a day (<see cref="MessageExpiryDay"/>): the picked day becomes the UTC instant that
/// ends it in the viewer's zone, read from the browser after the first render (the <c>Sergin:TimeZone</c> default until
/// then). The pipeline's validator still refuses an expiry already past.
/// </summary>
public sealed partial class MessageExpiryInput
{
    private TimeZoneInfo? zone;

    /// <summary>The UTC expiry picked so far, or null for none.</summary>
    [Parameter]
    public object? Value { get; set; }

    [Parameter]
    public EventCallback<object?> ValueChanged { get; set; }

    [Parameter]
    public FormFieldView Field { get; set; } = default!;

    [Inject]
    private IUiTimeZoneStore TimeZones { get; set; } = default!;

    [Inject]
    private IOptions<SerginTimeZoneOptions> TimeZoneOptions { get; set; } = default!;

    [Inject]
    private ICultureFormatter Formatter { get; set; } = default!;

    [Inject]
    private IStringLocalizer Localizer { get; set; } = default!;

    private DateTime? Day => Value is DateTime expiry && zone is not null ? MessageExpiryDay.DayOf(expiry, zone) : null;

    private string? HintShown => Field.Label.Hint is { } hint ? Localizer.Text(hint) : null;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            zone = await ReadTimeZoneAsync();
            StateHasChanged();
        }
    }

    private async Task DayChangedAsync(DateTime? day)
    {
        zone ??= await ReadTimeZoneAsync();

        await ValueChanged.InvokeAsync(day is { } picked ? MessageExpiryDay.EndOfDayUtc(picked, zone) : null);
    }

    // The viewer's zone; the app's own when interop is not open yet or failed (OnAfterRenderAsync must not fault the circuit).
    private async Task<TimeZoneInfo> ReadTimeZoneAsync()
    {
        try
        {
            return await TimeZones.GetTimeZoneAsync();
        }
        catch (Exception exception) when (exception is InvalidOperationException or JSException or JSDisconnectedException or TaskCanceledException)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneOptions.Value.TimeZone);
            }
            catch (Exception fallback) when (fallback is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                return TimeZoneInfo.Utc;
            }
        }
    }
}
