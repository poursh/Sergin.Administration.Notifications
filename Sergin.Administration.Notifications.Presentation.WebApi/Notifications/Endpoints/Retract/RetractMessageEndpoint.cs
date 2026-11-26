using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Retract;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Presentation.WebApi.Endpoints.Results;

namespace Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.Retract;

internal class RetractMessageEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        routeBuilder.MapDelete("/messages/{messageId:guid}", async ([FromRoute] Guid messageId, ISender sender) =>
        {
            ErrorOr<RetractMessageCommandResponse> res = await sender.Send(new RetractMessageCommand(new NotificationId(messageId)));

            return res.ToApiResult();
        });
    }
}
