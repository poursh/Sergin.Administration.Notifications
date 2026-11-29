# Sergin.Administration.Notifications

**The Notifications module of the Sergin platform, schema `nt`. It holds the notification center: what the platform tells a person, and where they read it.**

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![Schema](https://img.shields.io/badge/schema-nt-336791)](Sergin.Administration.Notifications.Infrastructure.Data)
[![Embed-only](https://img.shields.io/badge/builds-embed--only-B45309)](#this-repository-does-not-build-on-its-own)
[![License: MIT](https://img.shields.io/badge/License-MIT-2E7D32)](LICENSE)

Sergin is a .NET 10 modular monolith. Its host, [Sergin.MeterMinder](https://github.com/poursh/Sergin.MeterMinder), composes this module with **DeviceManagement**, **UserAccess** and **Settings**. Notifications, UserAccess and Settings live side by side under `src/Modules/Administration/` and share one **Administration** group in the drawer.

| | |
|---|---|
| Module name | `Notifications` |
| Postgres schema | `nt` |
| Text key segment | `notifications` (`notifications.menu-title`) |
| Page routes | under `/nt/` |
| Drawer group | the shared Administration group; Inbox is entry order 500 |

## Status

The notification center: the app bar bell (its modal is the user's inbox), the Important banner, and the administrator Messages pages at `/nt/messages`. See `.claude/CLAUDE.md`.

## Projects

| Project | Holds |
|---|---|
| `Sergin.Administration.Notifications.Domain` | Aggregates, strongly-typed ids, repository interfaces |
| `Sergin.Administration.Notifications.Application.Contracts` | MediatR request and response records |
| `Sergin.Administration.Notifications.Application.Configurations` | Command and aggregate configurations, permission definitions, declared texts |
| `Sergin.Administration.Notifications.Application` | Handlers, validators, `INotificationsUnitOfWork` |
| `Sergin.Administration.Notifications.Infrastructure` | EF write repositories, raw-SQL query repositories |
| `Sergin.Administration.Notifications.Infrastructure.Data` | `NotificationsDbContext` (schema `nt`), entity configurations, migrations |
| `Sergin.Administration.Notifications.Presentation.WebApi` | Minimal-API endpoints |
| `Sergin.Administration.Notifications.Presentation.Blazor` | Razor class library: pages, views, `NotificationsNavigation` |
| `Sergin.Administration.Notifications` | Composition root: `NotificationsModule` |

## This repository does not build on its own

It is **embed-only**, like Sergin.Administration.Settings: there is no solution file and no `Directory.Build.props` or `Directory.Packages.props` here. It compiles only as a git submodule at `src/Modules/Administration/Notifications/` inside a host repository that also mounts [Sergin.SharedKernel](https://github.com/poursh/Sergin.SharedKernel) at `src/SharedKernel/`. Build and test through the host (on Windows run `git config --global core.longpaths true` first):

```bash
git clone --recurse-submodules https://github.com/poursh/Sergin.MeterMinder.git
cd Sergin.MeterMinder
dotnet build Sergin.MeterMinder.slnx
```

## License

[MIT](LICENSE)
