using System.Diagnostics;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using Sergin.Administration.Notifications.Application;
using Sergin.Administration.Notifications.Application.Contracts;
using Sergin.SharedKernel.Application.Securities.Users;
using Sergin.SharedKernel.Presentation;
using Sergin.SharedKernel.Presentation.Blazor.TimeZones;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// What the app bar panel's inbox section (its watcher, body and actions) and the banner share, copied from the activity indicator: nothing is read while
/// prerendering or for an anonymous viewer, the first read comes after the first interactive render, the user's signal
/// (and every audience one) reloads it at most once a second, a single-flight reload folds a burst into one more read,
/// a poll every <see cref="NotificationOptions.SummaryPollInterval"/> catches what another process stored, and disposal
/// unsubscribes and stops the poll. A failed read hides the component; the poll keeps trying, since a hidden section that
/// never comes back would be worse than one more failed read a minute. A run of failures logs its first and the recovery,
/// not every tick.
/// <para>
/// The inbox belongs to the user, not to a scope, so none of these is keyed on the shell's scope version: a scope change
/// does not rebuild them, and none of their reads depends on the current scope.
/// </para>
/// </summary>
public abstract partial class NotificationLiveComponent : ComponentBase, IDisposable
{
    private static readonly TimeSpan signalReloadInterval = TimeSpan.FromSeconds(1);

    private IDisposable? subscription;
    private PeriodicTimer? poller;
    private bool started;
    private volatile bool disposed;
    private bool reloading;
    private bool reloadPending;
    private long lastSignalReload;
    private bool signalReloadScheduled;
    private bool failing;
    private bool loadFailed;

    [Inject]
    protected ISerginDispatcher Dispatcher { get; set; } = default!;

    [Inject]
    private INotificationSignal Signal { get; set; } = default!;

    [Inject]
    private IUserContext User { get; set; } = default!;

    [Inject]
    private IOptions<NotificationOptions> Options { get; set; } = default!;

    [Inject]
    private IUiTimeZoneStore TimeZones { get; set; } = default!;

    [Inject]
    private IOptions<SerginTimeZoneOptions> TimeZoneOptions { get; set; } = default!;

    [Inject]
    private ILogger<NotificationLiveComponent> Logger { get; set; } = default!;

    /// <summary>Whether the component hears the user's signal (from the first load until disposal).</summary>
    internal bool IsSubscribed => subscription is not null;

    /// <summary>Whether the fallback poll runs (from the first load until disposal).</summary>
    internal bool IsPolling => poller is not null;

    /// <summary>Whether no read is out and no signal-driven reload is waiting for its interval.</summary>
    internal bool IsIdle => !reloading && !signalReloadScheduled;

    /// <summary>True once the component was disposed; a late read or signal does nothing.</summary>
    protected bool IsDisposed => disposed;

    // The shape every anonymous context has: no id.
    protected bool IsAnonymous => User.Id.Value == Guid.Empty;

    /// <summary>Reads once and shows the answer; a refusal calls <see cref="Refused"/>. May throw: the caller hides the component.</summary>
    protected abstract Task LoadOnceAsync();

    /// <summary>Hides the component after a failed read.</summary>
    protected abstract void Hide();

    /// <summary>Runs once at start, before the component subscribes to the signal.</summary>
    protected virtual void OnStarting()
    {
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await StartAsync();
        }
    }

    /// <summary>The first-render start: subscribes, starts the poll and reads. Nothing for an anonymous viewer, and only once.</summary>
    internal async Task StartAsync()
    {
        if (started || disposed || IsAnonymous)
        {
            return;
        }

        started = true;

        try
        {
            OnStarting();
            subscription = Signal.Subscribe(User.Id, OnSignalAsync);
            StartPolling();
            await ReloadAsync();
        }
        catch (Exception exception)
        {
            // Called from OnAfterRenderAsync: anything escaping here would fault the circuit, so it hides the component.
            LogStartFailed(Logger, GetType().Name, exception);
            FailIfLive();
        }
    }

    /// <summary>
    /// Reads again. Single-flight: a reload asked for while one is reading is not started beside it but runs once more
    /// after it, so reads apply in the order they were made and a burst costs at most two. Every caller is on the
    /// circuit's synchronization context (InvokeAsync), so the two flags need no lock.
    /// </summary>
    internal async Task ReloadAsync()
    {
        if (disposed || IsAnonymous)
        {
            return;
        }

        if (reloading)
        {
            reloadPending = true;
            return;
        }

        reloading = true;

        try
        {
            do
            {
                reloadPending = false;
                await LoadGuardedAsync();
            }
            while (reloadPending && !disposed);
        }
        finally
        {
            reloading = false;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // Set first: a reload still awaiting its read must not start a timer nobody will dispose.
        disposed = true;
        subscription?.Dispose();
        subscription = null;
        StopPolling();
        GC.SuppressFinalize(this);
    }

    /// <summary>The viewer's zone; the app's own when interop is not open yet or failed.</summary>
    protected async Task<TimeZoneInfo> ReadTimeZoneAsync()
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
            catch (Exception zone) when (zone is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                return TimeZoneInfo.Utc;
            }
        }
    }

    /// <summary>Logs a refused read and hides the component.</summary>
    protected void Refused(Error error)
    {
        loadFailed = true;

        if (!failing)
        {
            LogRefused(Logger, GetType().Name, error.Code, error.Description);
        }

        failing = true;
        FailIfLive();
    }

    private async Task LoadGuardedAsync()
    {
        loadFailed = false;

        try
        {
            await LoadOnceAsync();

            if (!loadFailed && failing)
            {
                failing = false;
                LogRecovered(Logger, GetType().Name);
            }

            if (!disposed)
            {
                StateHasChanged();
            }
        }
        catch (Exception exception)
        {
            // No token is in play, so a cancellation is a failure like any other (an interop or circuit timeout).
            if (!failing)
            {
                LogLoadThrew(Logger, GetType().Name, exception);
            }

            failing = true;
            FailIfLive();
        }
    }

    private void FailIfLive()
    {
        if (disposed)
        {
            return;
        }

        Hide();
        StateHasChanged();
    }

    // Called on the publisher's thread, under the subscriber's captured execution context (so its culture).
    private async Task OnSignalAsync()
    {
        if (disposed)
        {
            return;
        }

        try
        {
            await InvokeAsync(ReloadOnSignalAsync);
        }
        catch (ObjectDisposedException)
        {
            // The circuit's renderer went away between the check and the call: nobody is left to show the change.
        }
    }

    // On the circuit's context. At most one signal-driven reload a second: a signal inside the interval schedules one
    // trailing reload (and a signal while it waits is covered by it), so nothing is lost and a burst costs one more read.
    private Task ReloadOnSignalAsync()
    {
        if (disposed || signalReloadScheduled)
        {
            return Task.CompletedTask;
        }

        TimeSpan since = lastSignalReload == 0 ? TimeSpan.MaxValue : Stopwatch.GetElapsedTime(lastSignalReload);

        if (since >= signalReloadInterval)
        {
            lastSignalReload = Stopwatch.GetTimestamp();
            return ReloadAsync();
        }

        signalReloadScheduled = true;
        _ = TrailingReloadAsync(signalReloadInterval - since);
        return Task.CompletedTask;
    }

    // The wait is at most a second and holds nothing, so it is not cancelled: disposal is checked once it ends.
    private async Task TrailingReloadAsync(TimeSpan delay)
    {
        try
        {
            await Task.Delay(delay);

            if (disposed)
            {
                return;
            }

            await InvokeAsync(async () =>
            {
                signalReloadScheduled = false;

                if (!disposed)
                {
                    lastSignalReload = Stopwatch.GetTimestamp();
                    await ReloadAsync();
                }
            });
        }
        catch (ObjectDisposedException)
        {
            // The circuit's renderer went away while waiting: nobody is left to show the change.
        }
        catch (Exception exception)
        {
            // A background reload has no caller to observe its failure; the next signal or poll reloads again.
            LogTrailingReloadFailed(Logger, GetType().Name, exception);
        }
    }

    private void StartPolling()
    {
        if (poller is not null || disposed)
        {
            return;
        }

        poller = new PeriodicTimer(Options.Value.SummaryPollInterval);
        _ = PollAsync(poller);
    }

    private void StopPolling()
    {
        poller?.Dispose();
        poller = null;
    }

    private async Task PollAsync(PeriodicTimer timer)
    {
        try
        {
            // A tick during a read joins it rather than starting another: ReloadAsync is single-flight.
            while (!disposed && await timer.WaitForNextTickAsync())
            {
                await InvokeAsync(ReloadAsync);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException and not ObjectDisposedException)
        {
            // A tick has no caller to observe its failure: it is logged and the poll ends; the signal still reloads.
            LogPollFailed(Logger, GetType().Name, exception);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Component} could not read the user's notifications ({Code}: {Description}); it is hidden until a read succeeds (further failures are not logged).")]
    private static partial void LogRefused(ILogger logger, string component, string code, string description);

    [LoggerMessage(Level = LogLevel.Information, Message = "{Component} reads the user's notifications again after failing; it is shown.")]
    private static partial void LogRecovered(ILogger logger, string component);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Component} failed to read the user's notifications; it is hidden until a read succeeds (further failures are not logged).")]
    private static partial void LogLoadThrew(ILogger logger, string component, Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Component} failed to start; it is hidden.")]
    private static partial void LogStartFailed(ILogger logger, string component, Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Component}'s reload after a notification signal failed.")]
    private static partial void LogTrailingReloadFailed(ILogger logger, string component, Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Component}'s poll failed; it stopped polling.")]
    private static partial void LogPollFailed(ILogger logger, string component, Exception exception);
}
