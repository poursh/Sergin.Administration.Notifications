using FluentValidation;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.MarkRead;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.MarkRead;

internal sealed class MarkNotificationsReadCommandValidator : AbstractValidator<MarkNotificationsReadCommand>
{
    public MarkNotificationsReadCommandValidator()
    {
        RuleFor(x => x.Ids)
            .NotEmpty()
            .OverridePropertyName(nameof(MarkNotificationsReadCommand.Ids));

        // A page's worth at most: the bell and the inbox send one id at a time, and an inbox page is twenty.
        RuleFor(x => x.Ids.Count)
            .LessThanOrEqualTo(MarkNotificationsReadCommand.MaxIds)
            .OverridePropertyName(nameof(MarkNotificationsReadCommand.Ids))
            .When(x => x.Ids is not null);
    }
}
