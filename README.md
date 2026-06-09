# DashboardFlow Windows

Native Windows app for the ServerFlow/Laravel dashboard. It shows the dashboard
UI in an embedded **WebView2** inside its own window and adds native navigation,
a Flow Map overview and an environment switcher.

Built with **WPF (.NET 8) + WebView2**.

## Requirements

- Windows 10 (1809+) or Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)
  (preinstalled on Windows 11; on Windows 10 install the Evergreen runtime once)

## Configuration

The dashboard's production URL is not stored in the code; it is read from a
local `.env` file (not checked in). Before the first build:

```powershell
Copy-Item .env.example .env
# Edit .env and set PRODUCTION_BASE_URL to your own dashboard URL
```

The build runs `generate-config.ps1`, which reads the `.env` and generates
`Generated/AppConfig.cs` from it. Without a `.env`, it falls back to the
placeholder URL from `.env.example`.

## Build & run

```powershell
dotnet run
```

Or build a release binary:

```powershell
dotnet build -c Release
```

No Visual Studio required – the project builds entirely from the `dotnet` CLI.

## Features

- WebView2 wrapper for the Dashboard, Workflow, Server, Docker, Cloudflare,
  Costs, Alerts and Profile routes in a single native window
- Native **Flow Map** with an overview of the DashboardFlow architecture
- Environment switcher in the toolbar: **Production** (configured via `.env`),
  **Local :8000** and **Local :8080**
- Back / forward / reload navigation and "Open in browser"
- The selected environment is remembered between sessions

## Local usage

Start Laravel locally, then pick **Local :8000** or **Local :8080** in the
toolbar.

## Notes

- The macOS counterpart additionally offers a menu bar server-load popover. The
  Windows equivalent (a system tray popup with the Sanctum API) is not part of
  this initial version and can be added later.
