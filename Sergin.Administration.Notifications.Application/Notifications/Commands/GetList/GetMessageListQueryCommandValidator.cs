using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;
using Sergin.SharedKernel.Application.Validations;

namespace Sergin.Administration.Notifications.Application.Notifications.Commands.GetList;

/// <summary>Refuses a sort or filter the message list does not declare in <see cref="MessageListFields"/>.</summary>
internal sealed class GetMessageListQueryCommandValidator() : ListQueryValidator<GetMessageListQueryCommand>(MessageListFields.Set);
