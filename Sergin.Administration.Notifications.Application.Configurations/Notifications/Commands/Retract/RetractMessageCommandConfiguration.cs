using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Retract;
using Sergin.SharedKernel.Application.Commands.Configuration;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications.Commands.Retract;

internal sealed class RetractMessageCommandConfiguration : ICommandConfiguration<RetractMessageCommand>
{
    public void Configure(CommandConfigurationBuilder<RetractMessageCommand> builder) =>
        builder.RequirePermissions(MessagePermissions.Send);
}
