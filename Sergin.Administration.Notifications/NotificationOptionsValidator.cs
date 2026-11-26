using Microsoft.Extensions.Options;
using Sergin.Administration.Notifications.Application.Contracts;

namespace Sergin.Administration.Notifications;

/// <summary>Fails host start naming the exact <c>Sergin:Notifications</c> key that is wrong, like the outbox's validator.</summary>
internal sealed class NotificationOptionsValidator : IValidateOptions<NotificationOptions>
{
    public ValidateOptionsResult Validate(string? name, NotificationOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return options.Validate(out string failure) ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failure);
    }
}
