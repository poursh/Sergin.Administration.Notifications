using System.Diagnostics;
using Sergin.Administration.Notifications.Application;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetSummary;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Application.Securities.Users;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// The reader's notification summary, one per circuit (scoped), which the app bar panel's inbox section (its watcher and actions) and the banner all render: they poll and
/// hear the signal on their own, but a reload arriving while a load is out joins it, and one arriving within
/// <see cref="FreshFor"/> of the last load reuses its answer, so a tick or a signal costs one read for all. A change
/// makes the next reload read again: the source hears the user's signal itself (subscribed by <see cref="Listen"/> before
/// either component, so it is told first), and a component that wrote calls <see cref="Invalidate"/>. Every call but the
/// signal's comes from the circuit's synchronization context, so only the generation needs to be thread-safe. It also
/// answers whether the reader may open the Task runs page, read with each summary.
/// </summary>
public sealed class NotificationSummarySource(
    ISerginDispatcher dispatcher,
    INotificationSignal signal,
    IUserContext user,
    IScopeAuthorization authorization) : IDisposable
{
    /// <summary>How long a load's answer serves another reload that brings no change.</summary>
    public static readonly TimeSpan FreshFor = TimeSpan.FromSeconds(1);

    private long generation;
    private Task<ErrorOr<NotificationSummary>>? inFlight;
    private long inFlightGeneration;
    private ErrorOr<NotificationSummary>? last;
    private long lastGeneration;
    private long lastLoadedAt;
    private IDisposable? subscription;

    /// <summary>How many summary reads this circuit made.</summary>
    internal int Loads { get; private set; }

    /// <summary>Whether the reader may open the Task runs page, as of the last load.</summary>
    public bool CanOpenTaskRuns { get; private set; }

    /// <summary>The unread count of the last successful answer, or null while none was read.</summary>
    public int? LastUnreadCount => last is { IsError: false } answer ? answer.Value.UnreadCount : null;

    /// <summary>Hears the user's signal, once; a component calls it before it subscribes itself.</summary>
    public void Listen()
    {
        if (subscription is null && user.Id.Value != Guid.Empty)
        {
            subscription = signal.Subscribe(user.Id, () =>
            {
                Invalidate();
                return Task.CompletedTask;
            });
        }
    }

    /// <summary>Something changed: the next reload reads again.</summary>
    public void Invalidate() => Interlocked.Increment(ref generation);

    /// <summary>The summary: the load out now, the last answer while fresh and unchanged, or a new read.</summary>
    public Task<ErrorOr<NotificationSummary>> GetAsync()
    {
        long current = Interlocked.Read(ref generation);

        if (inFlight is { IsCompleted: false } loading && inFlightGeneration == current)
        {
            return loading;
        }

        if (last is { } answer && lastGeneration == current && Stopwatch.GetElapsedTime(lastLoadedAt) < FreshFor)
        {
            return Task.FromResult(answer);
        }

        inFlightGeneration = current;
        inFlight = LoadAsync(current);

        return inFlight;
    }

    public void Dispose()
    {
        subscription?.Dispose();
        subscription = null;
    }

    private async Task<ErrorOr<NotificationSummary>> LoadAsync(long loadGeneration)
    {
        Loads++;

        try
        {
            ErrorOr<NotificationSummary> summary = await dispatcher.SendAsync(new GetMyNotificationSummaryQuery());

            if (!summary.IsError)
            {
                CanOpenTaskRuns = await NotificationLinkResolver.CanOpenTaskRunsAsync(authorization);
                last = summary;
                lastGeneration = loadGeneration;
                lastLoadedAt = Stopwatch.GetTimestamp();
            }

            return summary;
        }
        finally
        {
            if (inFlightGeneration == loadGeneration)
            {
                inFlight = null;
            }
        }
    }
}
