using FluentValidation;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.MarkRead;

internal sealed class MarkNotificationsReadCommandValidator : AbstractValidator<MarkNotificationsReadCommand>
{
    public MarkNotificationsReadCommandValidator() =>
        RuleFor(x => x.Ids)
            .NotEmpty()
            .OverridePropertyName(nameof(MarkNotificationsReadCommand.Ids));
}
