using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sergin.Administration.Notifications.Domain.Notifications.Receipts;
using Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Receipts;

/// <summary>The receipt's own shape; its relationship to the notification is configured from the notification's side.</summary>
internal sealed class NotificationReceiptEntityTypeConfiguration : IEntityTypeConfiguration<NotificationReceipt>
{
    public void Configure(EntityTypeBuilder<NotificationReceipt> builder)
    {
        builder.HasKey(r => new { r.NotificationId, r.UserId });

        builder.Property(r => r.NotificationId).HasConversion<NotificationIdConverter>();

        builder.Property(r => r.UserId).HasConversion<UserIdConverter>();

        builder.Property(r => r.ReadAtUtc);
        builder.Property(r => r.AcknowledgedAtUtc);
    }
}
