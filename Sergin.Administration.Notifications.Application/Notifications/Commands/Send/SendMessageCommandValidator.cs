using FluentValidation;
using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Localizations.Validation;
using Sergin.SharedKernel.Application.Times;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.Send;

// Shape only. Whether the caller may send to the audience scope is the handler's explicit scope check, so a form never
// learns from a validation message which scopes exist.
internal sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator(IDateTimeProvider clock)
    {
        RuleFor(x => x.AudienceScopeId).NotEmpty();

        RuleFor(x => x.Title.Value)
            .NotEmpty()
            .MaximumLength(MessageTitle.MaxLength)
            .OverridePropertyName(nameof(SendMessageCommand.Title));

        RuleFor(x => x.Body.Value)
            .NotEmpty()
            .MaximumLength(MessageBody.MaxLength)
            .OverridePropertyName(nameof(SendMessageCommand.Body));

        RuleFor(x => x.Importance).IsInEnum();

        RuleFor(x => x.ExpiresAtUtc)
            .Must(expiry => MessageExpiry.ToUtc(expiry) > clock.UtcNow)
            .WithMessage(_ => ValidationTexts.Template(NotificationTexts.ExpiryInPast))
            .When(x => x.ExpiresAtUtc is not null);
    }
}
