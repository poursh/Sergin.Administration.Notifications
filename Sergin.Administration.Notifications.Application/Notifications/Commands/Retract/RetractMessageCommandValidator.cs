using FluentValidation;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Retract;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.Retract;

internal sealed class RetractMessageCommandValidator : AbstractValidator<RetractMessageCommand>
{
    public RetractMessageCommandValidator()
    {
        RuleFor(x => x.Id.Value).NotEmpty().OverridePropertyName(nameof(RetractMessageCommand.Id));
    }
}
