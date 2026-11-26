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

    /// <summary>Whether the options are usable; <paramref name="failure"/> names the offending key when not.</summary>
    public bool Validate(out string failure)
    {
        if (SummaryPollInterval < TimeSpan.FromSeconds(1))
        {
            failure = $"Sergin:{SectionName}:{nameof(SummaryPollInterval)} must be at least one second.";
            return false;
        }

        failure = string.Empty;
        return true;
    }
}
