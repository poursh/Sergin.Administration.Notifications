using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;

/// <summary>
/// One notification as its reader sees it: the title and body already rendered in the reader's culture, whether they
/// read it, and whether it asks them to acknowledge it (an important one they are in the banner reach of and have not
/// acknowledged). The link is not resolved here: <see cref="Href"/> is the stored route, and the subject fields name the
/// record it is about, which the UI resolves to its detail route at render time.
/// </summary>
public sealed record InboxItem(
    Guid Id,
    string Kind,
    string Title,
    string? Body,
    NotificationImportance Importance,
    DateTime RaisedAtUtc,
    bool IsRead,
    bool NeedsAcknowledge,
    string? Href,
    string? SubjectSchema,
    string? SubjectRoot,
    Guid? SubjectId);
