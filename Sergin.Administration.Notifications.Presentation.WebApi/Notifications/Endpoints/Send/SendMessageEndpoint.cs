using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Presentation.WebApi.Endpoints.Results;

namespace Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.Send;

internal class SendMessageEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        routeBuilder
            .MapPost("/messages", async ([FromBody] NewMessageModel message, ISender sender) =>
            {
                ErrorOr<SendMessageCommandResponse> res = await sender.Send(new SendMessageCommand(
                    message.AudienceScopeId,
                    new MessageTitle(message.Title),
                    new MessageBody(message.Body),
                    message.Importance,
                    message.ExpiresAtUtc));

                return res.ToApiResult();
            })
            .Produces<SendMessageCommandResponse>();
    }
}
