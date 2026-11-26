using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sergin.Administration.Notifications.Domain.Notifications;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;

internal sealed class MessageBodyConverter : ValueConverter<MessageBody?, string?>
{
    private static readonly ConverterMappingHints defaultHints = new();

    public MessageBodyConverter() : this(null)
    {
    }

    public MessageBodyConverter(ConverterMappingHints? mappingHints)
        : base(
                convertToProviderExpression: x => x == null ? null : x.Value,
                convertFromProviderExpression: x => x == null ? null : new MessageBody(x),
                mappingHints: defaultHints.With(mappingHints))
    {
    }
}
