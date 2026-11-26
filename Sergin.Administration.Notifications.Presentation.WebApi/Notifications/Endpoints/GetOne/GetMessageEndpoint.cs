using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetOne;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Presentation.WebApi.Endpoints.Results;

namespace Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.GetOne;

internal class GetMessageEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        routeBuilder.MapGet("/messages/{messageId:guid}", async ([FromRoute] Guid messageId, ISender sender) =>
        {
            ErrorOr<MessageQueryResponse> res = await sender.Send(new GetMessageByIdQueryCommand(new NotificationId(messageId)));

            return res.ToApiResult();
        });
    }
}
