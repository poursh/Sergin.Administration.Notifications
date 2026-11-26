using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.Administration.Notifications.Infrastructure.Data.Notifications.Converters;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Infrastructure.Data.Notifications;

internal sealed class NotificationEntityTypeConfiguration : IEntityTypeConfiguration<Notification>
{
    private const int KindMaxLength = 300;
    private const int PermissionMaxLength = 300;
    private const int SubjectMaxLength = 200;
    private const int HrefMaxLength = 2000;
    private const int ImportanceMaxLength = 20;

    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .HasConversion<NotificationIdConverter>()
            .ValueGeneratedNever();

        builder.Property(n => n.Kind).HasMaxLength(KindMaxLength).IsRequired();

        builder.Property(n => n.RecipientUserId).HasConversion<UserIdConverter>();

        builder.Property(n => n.AudienceScopeId);

        // ltree, like a scoped table's scope_path: the audience subtree is answered with <@ and @>, which GiST serves.
        builder.Property(n => n.AudienceScopePath).HasColumnType("ltree");

        builder.Property(n => n.RequiredPermission).HasMaxLength(PermissionMaxLength);

        builder.Property(n => n.Arguments)
            .HasConversion(
                new NotificationArgumentsConverter(),
                new ValueComparer<IReadOnlyList<NotificationArgument>>(
                    (a, b) => ReferenceEquals(a, b) || a != null && b != null && a.SequenceEqual(b),
                    list => list.Aggregate(0, (hash, argument) => HashCode.Combine(hash, argument)),
                    list => list.ToList()))
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(n => n.Title)
            .HasConversion<MessageTitleConverter>()
            .HasMaxLength(MessageTitle.MaxLength);

        builder.Property(n => n.Body)
            .HasConversion<MessageBodyConverter>()
            .HasMaxLength(MessageBody.MaxLength);

        builder.Property(n => n.SubjectSchema).HasMaxLength(SubjectMaxLength);
        builder.Property(n => n.SubjectRoot).HasMaxLength(SubjectMaxLength);
        builder.Property(n => n.SubjectId);
        builder.Property(n => n.Href).HasMaxLength(HrefMaxLength);

        // Stored by name so a row reads in psql.
        builder.Property(n => n.Importance).HasConversion<string>().HasMaxLength(ImportanceMaxLength).IsRequired();

        builder.Property(n => n.RaisedAtUtc).IsRequired();
        builder.Property(n => n.ExpiresAtUtc);
        builder.Property(n => n.SourceEventId);

        builder.Ignore(n => n.RecipientKind);
        builder.Ignore(n => n.IsMessage);

        builder.ToTable(table => table.HasCheckConstraint(
            "ck_notification_one_recipient",
            "(recipient_user_id IS NULL) <> (audience_scope_id IS NULL)"));

        // Dedups at-least-once delivery of the raising event. It carries its own filter, so soft delete leaves it alone:
        // a retracted notification still holds its event id.
        builder.HasIndex(n => n.SourceEventId)
            .IsUnique()
            .HasFilter("source_event_id IS NOT NULL")
            .HasDatabaseName("ix_notification_source_event_id");

        builder.HasIndex(n => n.AudienceScopePath)
            .HasMethod("gist")
            .HasDatabaseName("ix_notification_audience_scope_path");

        // The inbox reads (NotificationQueryRepository), over live rows only: a reader's own notifications newest first,
        // an audience by its scope id, and the permissions that narrow an audience.
        builder.HasIndex(n => new { n.RecipientUserId, n.RaisedAtUtc })
            .IsDescending(false, true)
            .HasFilter("recipient_user_id IS NOT NULL AND deleted_at_utc IS NULL")
            .HasDatabaseName("ix_notification_recipient_user_id_raised_at_utc");

        builder.HasIndex(n => n.AudienceScopeId)
            .HasFilter("audience_scope_id IS NOT NULL AND deleted_at_utc IS NULL")
            .HasDatabaseName("ix_notification_audience_scope_id");

        builder.HasIndex(n => n.RequiredPermission)
            .HasFilter("required_permission IS NOT NULL AND deleted_at_utc IS NULL")
            .HasDatabaseName("ix_notification_required_permission");

        builder.HasMany(n => n.Receipts)
            .WithOne()
            .HasForeignKey(r => r.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(n => n.Receipts)
            .HasField("receipts")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
