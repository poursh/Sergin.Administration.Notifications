using Sergin.SharedKernel.Domain.Notifications;

namespace Sergin.Administration.Notifications.Presentation.WebApi.Notifications.Endpoints.Send;

public record NewMessageModel(Guid AudienceScopeId, string Title, string Body, NotificationImportance Importance, DateTime? ExpiresAtUtc);
