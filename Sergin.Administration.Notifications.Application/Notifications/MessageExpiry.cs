namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// An expiry as the database stores it, in UTC. A form's date picker sends an unspecified kind, which is read as UTC, as
/// the property's name says; a local time is converted.
/// </summary>
internal static class MessageExpiry
{
    public static DateTime? ToUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Utc } utc => utc,
        { Kind: DateTimeKind.Local } local => local.ToUniversalTime(),
        { } unspecified => DateTime.SpecifyKind(unspecified, DateTimeKind.Utc),
    };
}
