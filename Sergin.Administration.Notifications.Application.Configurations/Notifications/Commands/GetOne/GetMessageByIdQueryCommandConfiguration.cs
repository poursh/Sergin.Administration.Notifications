using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetOne;
using Sergin.SharedKernel.Application.Commands.Configuration;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications.Commands.GetOne;

internal sealed class GetMessageByIdQueryCommandConfiguration : ICommandConfiguration<GetMessageByIdQueryCommand>
{
    public void Configure(CommandConfigurationBuilder<GetMessageByIdQueryCommand> builder) =>
        builder.RequirePermissions(MessagePermissions.Read);
}
