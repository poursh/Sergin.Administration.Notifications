namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;

public sealed record SendMessageCommandResponse(Guid Id) : ICreatedResponse;
