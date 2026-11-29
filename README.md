# Qwedger

A lightweight Windows desktop widget that shows live PC stats (CPU, GPU, RAM, disk) and the ping of servers you care about, drawn as an always-on overlay in a corner of your screen.

Built with C# and WPF on .NET 8.

## Features

- **Hardware monitoring** for CPU, GPU, RAM, and disk, read through [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor).
- **Ping monitoring** for any host or IP address, so you can watch the latency of your servers at a glance.
- **Floating overlay widgets** that you can position on any corner of the screen with an offset.
- **History** of readings saved to a local SQLite database, viewable in the dashboard.
- **Themes** for accent, text, and subtext colors and the font, applied globally or per widget.
- **Config editor** in the dashboard, so you can add, remove, and reorder widgets without editing JSON by hand.
- **Settings** for global options such as position and default colors.

## Requirements

- Windows 10 or 11
- .NET 8 SDK (with Windows Desktop workload)
- Administrator rights may be needed for some hardware sensors (LibreHardwareMonitor reads low-level sensor data)

## Getting started

```bash
git clone https://github.com/PaulSamy/qwedger.git
cd qwedger
dotnet restore Qwedger.sln
dotnet run --project Qwedger
```

Or open `Qwedger.sln` in Visual Studio 2022 and press F5.

## Configuration

Widgets and global settings live in `Qwedger/widgets.json`. A minimal example:

```json
{
  "GlobalSettings": {
    "Position": "TopRight",
    "OffsetX": -20,
    "OffsetY": 30,
    "AccentColor": "#00BFFF",
    "TextColor": "#FFFFFF",
    "SubtextColor": "#888888",
    "FontFamily": "Segoe UI"
  },
  "Widgets": [
    { "Type": "HardwareMonitor", "Sensor": "CPU" },
    { "Type": "PingMonitor", "Name": "My Server", "Url": "203.0.113.10" }
  ]
}
```

Widget types:

| Type | Fields | Description |
|---|---|---|
| `HardwareMonitor` | `Sensor` (`CPU`, `GPU`, `RAM`, `DISK`) | Live hardware usage |
| `PingMonitor` | `Name`, `Url` | Round-trip latency to a host |

## Project structure

```
Qwedger/
├── Models/          # Config, theme, and settings models
├── Services/        # Widget engine, config manager, history database, theme service
├── ViewModels/      # MVVM view models for the overlay and dashboard
├── Views/           # Dashboard views: Overview, History, Themes, Widgets config, Settings
├── Controls/        # Custom WPF controls (animated progress bar)
└── Helpers/         # Window helpers (e.g., blur effect)
```

## Roadmap

- [ ] Unit tests for the config manager and ping logic
- [ ] Export history to CSV
- [ ] Alert thresholds with a notification when a value stays high
- [ ] Installer and auto-start option

## License

Add a license here. MIT is a common choice for a project like this.
