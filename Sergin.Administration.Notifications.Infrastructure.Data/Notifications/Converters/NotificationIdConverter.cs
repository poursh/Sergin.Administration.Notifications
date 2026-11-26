using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sergin.Administration.Notifications.Domain.Notifications;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;

internal sealed class NotificationIdConverter : ValueConverter<NotificationId, Guid>
{
    private static readonly ConverterMappingHints defaultHints = new();

    public NotificationIdConverter() : this(null)
    {
    }

    public NotificationIdConverter(ConverterMappingHints? mappingHints)
        : base(
                convertToProviderExpression: x => x.Value,
                convertFromProviderExpression: x => new NotificationId(x),
                mappingHints: defaultHints.With(mappingHints))
    {
    }
}
