using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sergin.SharedKernel.Domain.Users;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;

internal sealed class UserIdConverter : ValueConverter<UserId, Guid>
{
    private static readonly ConverterMappingHints defaultHints = new();

    public UserIdConverter() : this(null)
    {
    }

    public UserIdConverter(ConverterMappingHints? mappingHints)
        : base(
                convertToProviderExpression: x => x.Value,
                convertFromProviderExpression: x => new UserId(x),
                mappingHints: defaultHints.With(mappingHints))
    {
    }
}
