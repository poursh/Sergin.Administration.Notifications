namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;

/// <summary>
/// What the send form's expiry day means: the message expires at the end of the picked day in the viewer's zone, so
/// picking today keeps it until midnight there. The form sends the UTC instant; the command and the database only
/// know UTC.
/// </summary>
public static class MessageExpiryDay
{
    /// <summary>
    /// The instant <paramref name="day"/> ends in <paramref name="zone"/> (the next day's start), in UTC: a message is shown
    /// while its expiry is later than now, so it stays all of the picked day.
    /// </summary>
    public static DateTime EndOfDayUtc(DateTime day, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);

        // The next day's start, moved past a gap when a clock change skips it.
        var next = DateTime.SpecifyKind(day.Date.AddDays(1), DateTimeKind.Unspecified);

        while (zone.IsInvalidTime(next))
        {
            next = next.AddMinutes(30);
        }

        return TimeZoneInfo.ConvertTimeToUtc(next, zone);
    }

    /// <summary>The day an expiry from <see cref="EndOfDayUtc"/> ends, in <paramref name="zone"/>: the day the date picker shows.</summary>
    public static DateTime DayOf(DateTime expiresAtUtc, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);

        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(expiresAtUtc, DateTimeKind.Utc).AddTicks(-1), zone).Date;
    }
}
