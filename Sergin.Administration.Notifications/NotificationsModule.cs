using System.Reflection;
using MediatR;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Sergin.Administration.Notifications.Application;
using Sergin.Administration.Notifications.Application.Configurations;
using Sergin.Administration.Notifications.Application.Contracts;
using Sergin.Administration.Notifications.Application.Notifications;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.Administration.Notifications.Infrastructure.Data;
using Sergin.Administration.Notifications.Infrastructure.Notifications;
using Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories;
using Sergin.Administration.Notifications.Infrastructure.Notifications.Repositories.Queries;
using Sergin.Administration.Notifications.Notifications;
using Sergin.Administration.Notifications.Presentation.Blazor;
using Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;
using Sergin.SharedKernel.Application.Events.Integration;
using Sergin.SharedKernel.Application.Localizations;
using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Infrastructure.Data.EFCore;
using Sergin.SharedKernel.Modules;

namespace Sergin.Administration.Notifications;

public sealed class NotificationsModule : ISerginWebApiModule, ISerginWebUiModule
{
    public string Name => "Notifications";

    public string Schema => NotificationsDbContext.Schema;

    public Assembly ApplicationAssembly => NotificationsApplicationAssemblyReference.Assembly;

    public Assembly ContractsAssembly => NotificationsApplicationContractsAssemblyReference.Assembly;

    public Assembly ConfigurationsAssembly => NotificationsApplicationConfigurationsAssemblyReference.Assembly;

    public Assembly UiAssembly => NotificationsBlazorAssemblyReference.Assembly;

    public SerginNavGroup NavGroup => NotificationsNavigation.Group;

    public TextDefinition NavCaption => NotificationsUiTexts.MenuTitle;

    public IReadOnlyCollection<SerginNavItem> NavItems => NotificationsNavigation.Items;

    public IReadOnlyCollection<Type> AppBarComponents => [];

    public IReadOnlyCollection<SerginAppBarPanelSection> AppBarPanelSections => NotificationsAppBar.Sections;

    public IReadOnlyCollection<Type> PageBannerComponents => [typeof(NotificationBanner)];

    public void AddServices(IServiceCollection services, IConfigurationSection configuration)
    {
        services.AddModuleDbContext<NotificationsDbContext, INotificationsDbContext, INotificationsUnitOfWork>(configuration, NotificationsDbContext.Schema);

        services.AddOptions<NotificationOptions>().Bind(configuration.GetSection(NotificationOptions.SectionName)).ValidateOnStart();
        services.AddSingleton<IValidateOptions<NotificationOptions>, NotificationOptionsValidator>();
        services.AddScoped<NotificationPurger>();
        services.AddHostedService<NotificationPurgeService>();
        services.AddTransient<
            INotificationHandler<IntegrationEventNotification<ScopesMovedIntegrationEvent>>,
            AudiencePathRewriteHandler>();
        services.AddTransient<INotificationRepository, NotificationRepository>();
        services.AddSingleton<INotificationSignal, NotificationSignal>();
        services.AddTransient<INotificationQueryRepository, NotificationQueryRepository>();
        services.AddTransient<INotificationReceiptWriter, NotificationReceiptWriter>();
        services.AddScoped<NotificationReachResolver>();
        services.AddSingleton<NotificationLinkResolver>();
        services.AddScoped<NotificationSummarySource>();
        services.AddScoped<NotificationRenderer>();
        services.AddMessageDependencies();
    }

    public Task MigrateAsync(IServiceProvider services) => services.MigrateDbContextAsync<NotificationsDbContext>();

    public void MapEndpoints(RouteGroupBuilder group) => group.MapMessageEndpoints();
}
