using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Aggregates;

namespace Sergin.Administration.Notifications.Application.Configurations.Notifications;

// Not Versioned: it is never edited after creation, only retracted. Not Scoped: its scope is the audience, not where it
// lives, and the audience rule is checked at read time.
internal sealed class NotificationAggregateFeatureConfiguration : IAggregateFeatureConfiguration<Notification>
{
    public void Configure(AggregateFeatureBuilder<Notification> builder) => builder.Audited().SoftDeletable()
        .Permissions(MessagePermissions.Send, MessagePermissions.Read)
        .Notifications(MessageNotifications.Message)
        .Texts(NotificationTexts.Category)
        .Named(NotificationTexts.Singular);
}
