using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sergin.Administration.Notifications.Domain.Notifications;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;

internal sealed class MessageTitleConverter : ValueConverter<MessageTitle?, string?>
{
    private static readonly ConverterMappingHints defaultHints = new();

    public MessageTitleConverter() : this(null)
    {
    }

    public MessageTitleConverter(ConverterMappingHints? mappingHints)
        : base(
                convertToProviderExpression: x => x == null ? null : x.Value,
                convertFromProviderExpression: x => x == null ? null : new MessageTitle(x),
                mappingHints: defaultHints.With(mappingHints))
    {
    }
}
