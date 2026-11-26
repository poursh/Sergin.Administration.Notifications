# CLAUDE.md

The Notifications module (schema `nt`, routes `/nt/`, text keys `notifications.*`, permissions `permission.nt.*`), a git submodule of Sergin.MeterMinder at `src/Modules/Administration/Notifications/`. Embed-only: no solution or props files; build through the host's `Sergin.MeterMinder.slnx`. The root `.claude/CLAUDE.md` holds the conventions; this module follows Settings' shape.

Current state: scaffold only. `NotificationsDbContext` implements `IOutboxDbContext` (`InitialCreate` holds the outbox and inbox tables), and `/nt/inbox` is a placeholder page in the shared Administration drawer group under the caption "Notifications".
