using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;
using Sergin.SharedKernel.Application.Commands.Configuration;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications.Commands.GetList;

internal sealed class GetMessageListQueryCommandConfiguration : ICommandConfiguration<GetMessageListQueryCommand>
{
    public void Configure(CommandConfigurationBuilder<GetMessageListQueryCommand> builder) =>
        builder.RequirePermissions(MessagePermissions.Read);
}
