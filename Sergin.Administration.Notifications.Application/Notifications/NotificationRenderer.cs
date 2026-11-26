using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Sergin.Administration.Notifications.Application.Configurations.Notifications;
using Sergin.Administration.Notifications.Application.Contracts.Notifications.Commands.GetMine;
using Sergin.Administration.Notifications.Domain.Notifications;
using Sergin.SharedKernel.Application.Localizations;
using Sergin.SharedKernel.Application.Notifications;
using Sergin.SharedKernel.Application.Tasks;
using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// Turns a stored notification into what its reader sees, in the current UI culture (the reader's, which the request
/// carries): an administrator message shows the title and body that were typed; any other kind shows its declared texts
/// with the stored arguments filled in, a text argument translated first and a data argument as stored. A kind the
/// catalog no longer holds (its module was removed) shows <see cref="NotificationTexts.UnknownKind"/>, so it stays
/// readable. A task alert stores the task's raw name in its <c>Task</c> argument; it is shown by the task's view label
/// (the presentation's <see cref="ITaskLabels"/>), and by the stored name when no label names it.
/// </summary>
internal sealed class NotificationRenderer(NotificationCatalog catalog, IStringLocalizer localizer, IServiceProvider services)
{
    private const string TaskArgument = "Task";

    public InboxItem Render(StoredNotification stored)
    {
        ArgumentNullException.ThrowIfNull(stored);

        (string title, string? body) = Texts(stored);

        return new InboxItem(
            stored.Id,
            stored.Kind,
            title,
            body,
            stored.Importance,
            stored.RaisedAtUtc,
            stored.IsRead,
            stored.NeedsAcknowledge,
            stored.Href,
            stored.SubjectSchema,
            stored.SubjectRoot,
            stored.SubjectId);
    }

    private (string Title, string? Body) Texts(StoredNotification stored)
    {
        if (stored.Kind == Notification.MessageKind)
        {
            return (stored.Title ?? string.Empty, stored.Body);
        }

        if (!catalog.TryGet(stored.Kind, out NotificationKind? kind))
        {
            return (localizer.Text(NotificationTexts.UnknownKind), null);
        }

        Dictionary<string, object?> arguments = new(StringComparer.Ordinal);

        foreach (NotificationArgument argument in stored.Arguments)
        {
            arguments[argument.Name] = argument.IsText ? TextOf(argument.Value) : DataOf(argument);
        }

        return (localizer.Text(kind.Title, arguments), kind.Body is null ? null : localizer.Text(kind.Body, arguments));
    }

    // A data argument is shown as stored, except the task name, which a presentation may know by a label.
    private string DataOf(NotificationArgument argument)
    {
        if (argument.Name == TaskArgument
            && services.GetService<TaskCatalog>()?.ByName(argument.Value) is { } task
            && services.GetService<ITaskLabels>()?.LabelOf(task) is { } label)
        {
            return label;
        }

        return argument.Value;
    }

    // A text argument stores a declared text's key; the localizer answers its translation or the catalog default.
    private string TextOf(string key)
    {
        LocalizedString found = localizer[key];

        return found.ResourceNotFound ? key : found.Value;
    }
}
