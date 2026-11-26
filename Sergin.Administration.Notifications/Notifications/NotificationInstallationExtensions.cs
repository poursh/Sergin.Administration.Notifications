using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Sergin.Administration.Notifications.Application.Notifications;
using Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories.Queries;
using Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.GetList;
using Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.GetOne;
using Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.Retract;
using Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.Send;

namespace Sergin.Administration.Notifications.Notifications;

/// <summary>The administrator messages' reads and endpoints; the endpoints are live but unhosted while no API host exists.</summary>
internal static class NotificationInstallationExtensions
{
    internal static IServiceCollection AddMessageDependencies(this IServiceCollection services)
    {
        services.AddTransient<IMessageQueryRepository, MessageQueryRepository>();
        services.AddScoped<MessageNames>();

        return services;
    }

    internal static IEndpointRouteBuilder MapMessageEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        new SendMessageEndpoint().MapEndpoint(routeBuilder);
        new GetMessageEndpoint().MapEndpoint(routeBuilder);
        new GetMessageListEndpoint().MapEndpoint(routeBuilder);
        new RetractMessageEndpoint().MapEndpoint(routeBuilder);

        return routeBuilder;
    }
}
