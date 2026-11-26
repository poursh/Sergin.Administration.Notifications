using Sergin.SharedKernel.Application.Securities.Authorization;
using Sergin.SharedKernel.Application.Securities.Users;

namespace Sergin.Administration.Notifications.Application.Notifications;

/// <summary>
/// Names the audience scopes and senders of stored messages through SharedKernel's directories, with no join to the scope
/// or user tables. A scope the caller's directory does not list is a deleted one: the directory lists every live scope any
/// active grant reaches, so every live audience a Read grant reaches is in it, and a reached message whose scope is
/// missing lost its scope.
/// </summary>
internal sealed class MessageNames(IScopeDirectory scopes, IUserDirectory users)
{
    public async Task<Named> LoadAsync(IReadOnlyCollection<StoredMessage> messages, CancellationToken cancellationToken)
    {
        if (messages.Count == 0)
        {
            return new Named(new Dictionary<Guid, string>(), new Dictionary<Guid, string>());
        }

        var scopeNames = (await scopes.GetReachableAsync(cancellationToken))
            .ToDictionary(scope => scope.Id, scope => scope.Name);
        IReadOnlyDictionary<Guid, string> senders =
            await users.GetDisplayNamesAsync([.. messages.Select(message => message.SentBy).Distinct()], cancellationToken);

        return new Named(scopeNames, senders);
    }

    /// <summary>The names one read found; an unknown sender reads as empty, a deleted scope as empty and deleted.</summary>
    internal sealed class Named(IReadOnlyDictionary<Guid, string> scopeNames, IReadOnlyDictionary<Guid, string> senders)
    {
        public string ScopeOf(StoredMessage message) => scopeNames.GetValueOrDefault(message.AudienceScopeId) ?? string.Empty;

        public bool ScopeDeleted(StoredMessage message) => !scopeNames.ContainsKey(message.AudienceScopeId);

        public string SenderOf(StoredMessage message) => senders.GetValueOrDefault(message.SentBy) ?? string.Empty;
    }
}
