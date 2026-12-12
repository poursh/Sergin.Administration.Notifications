# Notifications module

Schema `nt`, routes `/nt/`, texts `notifications.*`, permissions `permission.nt.*`, module name `Notifications`.
Stores and shows notifications: the app bar panel's inbox section and a banner. Its one own producer is the admin message.

- A producer anywhere raises a notification through SharedKernel (`INotificationOutbox`, or a translator). This module consumes it.
- This module never decides whether to notify or whom. The producer does.
- Design: the host repo's `docs/superpowers/specs/2026-11-25-notification-center-design.md`. The SharedKernel contract: its CLAUDE.md, "Notifications".

## Embed-only

No solution file and no props files. Builds only as a submodule at `src/Modules/Administration/Notifications/` in a host that also has SharedKernel.

- To compose it, a host adds two `ProjectReference`s (`Sergin.Administration.Notifications` and `...Presentation.Blazor`) and `new NotificationsModule()`.
- A host without this module still composes. Raised notifications then stay in the producer's outbox.

## The aggregate

`Notification` (`Notifications/`), with child `NotificationReceipt`. `Audited().SoftDeletable()`. **Not** versioned, **not** scoped: it is read by reach, not by current scope.

- Exactly one recipient (CHECK `ck_notification_one_recipient`): `RecipientUserId` or `AudienceScopeId` (plus `AudienceScopePath`).
- Also: `Kind`, `Arguments` (jsonb), `RequiredPermission` (narrows an audience), `Title`/`Body` (messages only), subject, `Href`, `Importance` (`Normal`/`Important`), `RaisedAtUtc`, `ExpiresAtUtc`, `SourceEventId` (unique, for duplicates).
- Factories: `Notification.Raise(...)` (the consumer), `Notification.CreateMessage(...)` (an admin message).
- `NotificationReceipt` is keyed by notification and user: `ReadAtUtc`, `AcknowledgedAtUtc`. No repository.
- The module's own kind is `nt.message.sent`. It is declared with `CreateAuthored`, so the outbox refuses to raise it. It is only written directly.

## Consumer

`NotificationRaisedHandler` handles `sk.notifications.raised.v1`. It derives from `InboxIntegrationEventHandler`.

- After commit it publishes `INotificationSignal`: `Publish(userId)` or `PublishBroadcast()`.
- An audience scope with no path (deleted or unknown) stores nothing and logs a warning. Not retried.
- Without UserAccess in the host, only user notifications (and root audience) arrive.

## Reach: who sees what

One predicate, `NotificationVisibilitySql`, shared by the reads and the receipt writer. What is shown is what can be marked.

A notification is visible when:
- it is addressed to the caller, or
- it is an audience notification and the caller has an active grant at, below or above the audience scope, narrowed by `RequiredPermission` if set,
- and it is not retracted and not expired.

The **banner** is stricter: an unacknowledged `Important` audience notification shows only to a caller with a grant **at or below** the audience. A root administrator sees a regional message in the inbox but gets no banner.

A system identity sees nothing.

## Slices

| Slice | Kind | Policy |
|---|---|---|
| `GetMyInboxQueryCommand`, `GetMyNotificationSummaryQuery` | own reads | none |
| `MarkNotificationsReadCommand` (max 100 ids), `MarkAllNotificationsReadCommand`, `AcknowledgeNotificationCommand` | `ISystemCommand` | none |
| `SendMessageCommand` | create | `permission.nt.messages.send`, and the handler checks it on the audience scope too |
| `RetractMessageCommand` | delete (soft) | Read reach, then Send |
| `GetMessageListQueryCommand`, `GetMessageByIdQueryCommand` | reads | `permission.nt.messages.read` |

- **Receipts are one SQL statement each** (`NotificationReceiptWriter`): `INSERT ... SELECT` over the visibility predicate with `ON CONFLICT DO UPDATE` keeping the first timestamps. Two tabs or a double click both succeed.
  - The change tracker never sees these rows, so the writer stamps the audit columns itself.
  - An id not visible is `Error.NotFound()` and nothing is saved.
- **Messages**: addressed to a scope with no permission narrowing. Title max 200, body max 4000, plain text.
  - Expiry is a date. The UI converts it to the end of that day in the viewer's zone. A past date is refused.
  - The list shows messages whose audience the caller's Read grants reach. A message on a deleted scope stays listed with `ScopeDeleted`.

## Retention

`Sergin:Notifications`, validated at start:

| Key | Default | Range |
|---|---|---|
| `SummaryPollInterval` | 60 s | 1 s to 1 h |
| `Retention` | 90 d | 1 to 3650 days |
| `PurgeInterval` | 1 h | 1 s to 1 d |

`NotificationPurgeService` hard-deletes rows raised more than `Retention` ago. An expired row stays until then: hidden from the inbox, still in the admin list.

## Scope moves

`AudiencePathRewriteHandler` handles `sk.scopes.moved.v1` and rewrites `audience_scope_path`. Idempotent by construction, so not an inbox handler.

## UI

- No inbox page and no Inbox nav entry. A user's own notifications live only in the app bar panel's section.
- Nav: one entry, **Messages** (`/nt/messages`, `permission.nt.messages.read`, Order 510), caption "Notifications" in the Administration group.
- Message pages are generated (`NotificationViewConfiguration`). Form components: `MessageAudienceInput`, `MessageBodyInput`, `MessageExpiryInput`.
- Panel section (`NotificationsAppBar.Sections`): watcher `NotificationPanelWatcher`, body `NotificationInbox`, actions `NotificationPanelActions`.
- Banner: `PageBannerComponents => [NotificationBanner]`.
- Live components derive from `NotificationLiveComponent`: load after first render, subscribe to the signal, reload at most once a second, poll at `SummaryPollInterval`. Never prerendered. A failed read hides the component and logs once.
- `NotificationSummarySource` (scoped, one per circuit) shares one summary read between watcher, actions and banner.
- `NotificationLinkResolver`: a site-relative `Href` only (never off-site), else the subject's detail route, else none. A link to Task runs needs `permission.sys.tasks.manage`.
- Tests render `NotificationInbox` directly. An inline `MudDialog` shows from `OnAfterRender`, which the test renderer never runs.

## Texts

- `NotificationTexts` (`.Application.Configurations`): fields, importance values, `Singular`, the message kind's title and body, `UnknownKind`, `ExpiryInPast`.
- `NotificationsUiTexts` (RCL root): one class only. A second `MenuTitle` would be a duplicate key.
- **Declare `Texts(...)` with `Permissions(...)`** in `NotificationAggregateFeatureConfiguration`.
- A new kind is declared by its producer (`NotificationKind.Create(...)`). This module needs no change to show it.

## Database

- `NotificationsDbContext`, schema `nt`, implements `IOutboxDbContext`.
- One migration, `InitialCreate`: `notification` (CHECKs, unique `source_event_id`, partial indexes), `notification_receipt`, outbox and inbox tables.

## Tests

**Isolation rule**: never raise an audience notification to the real Root scope or outside your own `RbacScenario` tree. It would show up in every other test's counts and banners.
