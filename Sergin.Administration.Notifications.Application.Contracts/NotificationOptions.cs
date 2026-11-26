namespace Sergin.Administration.Notifications.Application.Contracts;

/// <summary>
/// The module's tuning, bound from <c>Sergin:Notifications</c>. The bell and the banner hear a notification the moment
/// it is stored by this process; the poll is what makes a second process converge.
/// </summary>
public sealed class NotificationOptions
{
    public const string SectionName = "Notifications";

    /// <summary>How often the bell and the banner read the summary again, signal or not. Default 60 seconds.</summary>
    public TimeSpan SummaryPollInterval { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>How long a notification is kept after it was raised before the purge removes it. Default 90 days.</summary>
    public TimeSpan Retention { get; set; } = TimeSpan.FromDays(90);

    /// <summary>How often the purge runs. Default one hour.</summary>
    public TimeSpan PurgeInterval { get; set; } = TimeSpan.FromHours(1);

    /// <summary>Whether the options are usable; <paramref name="failure"/> names the offending key when not.</summary>
    public bool Validate(out string failure)
    {
        if (SummaryPollInterval < TimeSpan.FromSeconds(1) || SummaryPollInterval > TimeSpan.FromHours(1))
        {
            failure = $"Sergin:{SectionName}:{nameof(SummaryPollInterval)} must be between one second and one hour.";
            return false;
        }

        if (Retention < TimeSpan.FromDays(1) || Retention > TimeSpan.FromDays(3650))
        {
            failure = $"Sergin:{SectionName}:{nameof(Retention)} must be between one day and 3650 days.";
            return false;
        }

        if (PurgeInterval < TimeSpan.FromSeconds(1) || PurgeInterval > TimeSpan.FromDays(1))
        {
            failure = $"Sergin:{SectionName}:{nameof(PurgeInterval)} must be between one second and one day.";
            return false;
        }

        failure = string.Empty;
        return true;
    }
}
