using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;

/// <summary>The argument list as a JSON array in a jsonb column.</summary>
internal sealed class NotificationArgumentsConverter : ValueConverter<IReadOnlyList<NotificationArgument>, string>
{
    private static readonly ConverterMappingHints defaultHints = new();

    public NotificationArgumentsConverter() : this(null)
    {
    }

    public NotificationArgumentsConverter(ConverterMappingHints? mappingHints)
        : base(
                convertToProviderExpression: x => JsonSerializer.Serialize(x, (JsonSerializerOptions?)null),
                convertFromProviderExpression: x => JsonSerializer.Deserialize<List<NotificationArgument>>(x, (JsonSerializerOptions?)null)
                    ?? new List<NotificationArgument>(),
                mappingHints: defaultHints.With(mappingHints))
    {
    }
}
