using Sergin.Administration.Notifications.Domain.Notifications.Receipts;
using Sergin.SharedKernel.Domain;
using Sergin.SharedKernel.Domain.Notifications;
using Sergin.SharedKernel.Domain.Users;

namespace Sergin.Administration.Notifications.Domain.Notifications;

/// <summary>
/// One thing that happened that a person or an audience should hear about. It carries the declared kind and the
/// argument values, never rendered text (the reader's culture renders it), except for the authored kind
/// <see cref="MessageKind"/>, whose title and body an administrator typed. Never edited after creation: it is retracted
/// (soft-deleted) and resent instead. Receipts are written lazily, when a user reads or acknowledges; nothing fans out
/// on raise.
/// </summary>
public class Notification : AggregateRoot<NotificationId>
{
    /// <summary>
    /// The wire name of the one kind whose title and body are literal text: an administrator message. A kind name has at
    /// least three segments (<c>NotificationKind.Create</c>), so the spec's "nt.message" is "nt.message.sent".
    /// </summary>
    public const string MessageKind = "nt.message.sent";

    private readonly List<NotificationReceipt> receipts = [];

    private Notification() { }

    public string Kind { get; private set; } = string.Empty;

    /// <summary>Set for a notification to one person; exactly one of this and <see cref="AudienceScopeId"/> is set.</summary>
    public UserId? RecipientUserId { get; private set; }

    /// <summary>Set for a notification to an audience: whoever holds the grant on this scope (see spec section 5).</summary>
    public Guid? AudienceScopeId { get; private set; }

    /// <summary>The audience scope's ltree path when it was raised; rewritten after a scope move.</summary>
    public string? AudienceScopePath { get; private set; }

    /// <summary>Narrows an audience to those holding this permission; null means the scope alone.</summary>
    public string? RequiredPermission { get; private set; }

    public IReadOnlyList<NotificationArgument> Arguments { get; private set; } = [];

    public MessageTitle? Title { get; private set; }

    public MessageBody? Body { get; private set; }

    public string? SubjectSchema { get; private set; }

    public string? SubjectRoot { get; private set; }

    public Guid? SubjectId { get; private set; }

    public string? Href { get; private set; }

    public NotificationImportance Importance { get; private set; }

    public DateTime RaisedAtUtc { get; private set; }

    public DateTime? ExpiresAtUtc { get; private set; }

    /// <summary>The integration event that raised it; unique, so at-least-once delivery cannot store it twice. Null for a direct write.</summary>
    public Guid? SourceEventId { get; private set; }

    public NotificationRecipientKind RecipientKind => RecipientUserId is null ? NotificationRecipientKind.Audience : NotificationRecipientKind.User;

    public bool IsMessage => Kind == MessageKind;

    public IReadOnlyCollection<NotificationReceipt> Receipts => receipts;

    /// <summary>
    /// The notification a module raised. Exactly one of <paramref name="recipientUserId"/> and
    /// <paramref name="audienceScopeId"/> is set; an audience also needs <paramref name="audienceScopePath"/>, its scope's
    /// path, and <paramref name="requiredPermission"/> only narrows an audience. <paramref name="sourceEventId"/> is the
    /// raising integration event's id, which the unique index uses to refuse a second delivery.
    /// </summary>
    public static Notification Raise(
        Guid sourceEventId,
        string kind,
        UserId? recipientUserId,
        Guid? audienceScopeId,
        string? audienceScopePath,
        string? requiredPermission,
        IReadOnlyList<NotificationArgument> arguments,
        string? subjectSchema,
        string? subjectRoot,
        Guid? subjectId,
        string? href,
        NotificationImportance importance,
        DateTime raisedAtUtc,
        DateTime? expiresAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentNullException.ThrowIfNull(arguments);

        if (recipientUserId is null == audienceScopeId is null)
        {
            throw new ArgumentException("A notification is for exactly one of a user or an audience scope.", nameof(recipientUserId));
        }

        if (recipientUserId is not null && requiredPermission is not null)
        {
            throw new ArgumentException("A permission only narrows an audience; a user recipient carries none.", nameof(requiredPermission));
        }

        if (audienceScopeId is not null && string.IsNullOrWhiteSpace(audienceScopePath))
        {
            throw new ArgumentException("An audience notification needs the path of its audience scope.", nameof(audienceScopePath));
        }

        return new Notification
        {
            Id = new NotificationId(Guid.CreateVersion7()),
            Kind = kind,
            RecipientUserId = recipientUserId,
            AudienceScopeId = audienceScopeId,
            AudienceScopePath = recipientUserId is null ? audienceScopePath : null,
            RequiredPermission = requiredPermission,
            Arguments = [.. arguments],
            SubjectSchema = subjectSchema,
            SubjectRoot = subjectRoot,
            SubjectId = subjectId,
            Href = href,
            Importance = importance,
            RaisedAtUtc = raisedAtUtc,
            ExpiresAtUtc = expiresAtUtc,
            SourceEventId = sourceEventId,
        };
    }

    /// <summary>An administrator's message to everyone the audience scope reaches. Plain text; never edited, only retracted.</summary>
    public static Notification CreateMessage(
        Guid audienceScopeId,
        string audienceScopePath,
        MessageTitle title,
        MessageBody body,
        NotificationImportance importance,
        DateTime? expiresAtUtc,
        DateTime now)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentException.ThrowIfNullOrWhiteSpace(audienceScopePath);

        return new Notification
        {
            Id = new NotificationId(Guid.CreateVersion7()),
            Kind = MessageKind,
            AudienceScopeId = audienceScopeId,
            AudienceScopePath = audienceScopePath,
            Title = title,
            Body = body,
            Importance = importance,
            RaisedAtUtc = now,
            ExpiresAtUtc = expiresAtUtc,
        };
    }

    /// <summary>
    /// Marks the notification read for <paramref name="user"/>. The receipt commands write the same rule set-based
    /// (<c>INotificationReceiptWriter</c>), so concurrent first writes cannot collide; this is the rule for a direct write. Idempotent: a second call keeps the first timestamp.
    /// Requires the notification loaded with its receipts (<c>INotificationRepository.GetWithReceiptsAsync</c>).
    /// </summary>
    public ErrorOr<Success> MarkRead(UserId user, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(user);

        ReceiptOf(user).Read(now);

        return Result.Success;
    }

    /// <summary>
    /// Acknowledges the notification for <paramref name="user"/>, which also reads it. Idempotent: both timestamps keep
    /// their first value. Requires the notification loaded with its receipts.
    /// </summary>
    public ErrorOr<Success> Acknowledge(UserId user, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(user);

        NotificationReceipt receipt = ReceiptOf(user);
        receipt.Read(now);
        receipt.Acknowledge(now);

        return Result.Success;
    }

    private NotificationReceipt ReceiptOf(UserId user)
    {
        NotificationReceipt? receipt = receipts.Find(candidate => candidate.UserId == user);

        if (receipt is null)
        {
            receipt = NotificationReceipt.Create(Id, user);
            receipts.Add(receipt);
        }

        return receipt;
    }
}

public sealed record NotificationId(Guid Value) : IValueObject<Guid>;

/// <summary>An administrator's message title, plain text.</summary>
public sealed record MessageTitle(string Value) : IValueObject<string>
{
    public const int MaxLength = 200;
}

/// <summary>An administrator's message body, plain text.</summary>
public sealed record MessageBody(string Value) : IValueObject<string>
{
    public const int MaxLength = 4000;
}

/// <summary>Whom a notification is for: one person, or an audience defined by a scope.</summary>
public enum NotificationRecipientKind
{
    User,
    Audience,
}
