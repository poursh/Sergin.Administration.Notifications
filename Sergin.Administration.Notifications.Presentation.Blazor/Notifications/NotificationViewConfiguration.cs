using MudBlazor;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetList;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetOne;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Retract;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.Send;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.Administration.Notifications.Presentation.Blazor.Notifications.Components;
using Sergin.SharedKernel.Presentation.Blazor.Aggregates.Configuration;

namespace Sergin.Administration.Notifications.Presentation.Blazor.Notifications;

/// <summary>
/// The administrator Messages pages, generated from the message commands: the list of sent messages the caller's Read
/// grants reach, a detail with the read and acknowledged counts, Retract (a confirmed soft delete) and the send form,
/// whose audience is picked from the caller's scopes and whose body is a multi-line field and whose expiry is a day, kept until its end in the viewer's zone. A message to a deleted scope
/// shows "Deleted scope".
/// </summary>
internal sealed class NotificationViewConfiguration : IAggregateViewConfiguration<Notification>
{
    public void Configure(AggregateViewBuilder<Notification> view)
    {
        view.Title(NotificationsUiTexts.MessagesTitle)
            .Routes("/nt/messages", id => $"/nt/messages/{id}", create: "/nt/messages/new");

        view.Command<SendMessageCommand>().Label(NotificationsUiTexts.NewMessage);
        view.Command<RetractMessageCommand>()
            .Label(NotificationsUiTexts.Retract)
            .Icon(Icons.Material.Outlined.Undo)
            .ConfirmDelete(NotificationsUiTexts.RetractTitle, NotificationsUiTexts.RetractConfirm);

        view.Detail<MessageQueryResponse>(detail =>
        {
            detail.Title(x => x.Title)
                .Field(x => x.ScopeDeleted).BoolTexts(NotificationsUiTexts.ScopeDeleted, NotificationsUiTexts.ScopeLive);
            detail.Field(x => x.Body).Component<MessageBodyValue>();
        });
        view.List<GetMessageListItem>(list =>
            list.Title(x => x.Title)
                .SearchPlaceholder(NotificationsUiTexts.MessagesSearchPlaceholder)
                .Field(x => x.ScopeDeleted).BoolTexts(NotificationsUiTexts.ScopeDeleted, NotificationsUiTexts.ScopeLive));
        view.Form<SendMessageCommand>(form =>
        {
            form.Title(NotificationsUiTexts.NewMessage);
            form.Field(x => x.AudienceScopeId).Component<MessageAudienceInput>();
            form.Field(x => x.Body).Component<MessageBodyInput>();
            form.Field(x => x.ExpiresAtUtc).Component<MessageExpiryInput>();
        });
    }
}
