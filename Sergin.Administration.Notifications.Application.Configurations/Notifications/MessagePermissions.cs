using Sergin.SharedKernel.Domain.Securities;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications;

/// <summary>
/// The permissions administrator messages need. Notifications are not scoped, so the type-derived check passes a holder on
/// any scope; Send and retract also check the audience scope explicitly.
/// </summary>
public static class MessagePermissions
{
    public static PermissionDefinition Send { get; } = PermissionDefinition.Create("permission.nt.messages.send", "Send messages");

    public static PermissionDefinition Read { get; } = PermissionDefinition.Create("permission.nt.messages.read", "View sent messages");
}
