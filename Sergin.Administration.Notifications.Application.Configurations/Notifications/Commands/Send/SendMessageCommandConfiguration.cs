using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;
using Sergin.SharedKernel.Application.Commands.Configuration;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications.Commands.Send;

internal sealed class SendMessageCommandConfiguration : ICommandConfiguration<SendMessageCommand>
{
    public void Configure(CommandConfigurationBuilder<SendMessageCommand> builder) =>
        builder.RequirePermissions(MessagePermissions.Send);
}
