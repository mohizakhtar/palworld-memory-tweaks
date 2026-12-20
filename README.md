# Palworld Memory Tweaks

<p align="center"><img src="docs/screenshots/palworld-memory-tweaks-main.png" alt="Palworld Memory Tweaks" width="100%" /></p>
<p align="center"><sub>One small dark checklist window: attach to Palworld, tick the patches, press F9 to hide everything.</sub></p>

**Palworld Memory Tweaks** is a Windows desktop hack for Palworld that attaches to the running game process and applies memory patches: ESP overlays, aimbot assist, and stat adjustments through a small overlay window. It reads and writes values in the game's process memory using a signed driver loaded at startup, and everything is controlled from a checklist UI. The tool is free and open-source.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

All builds are published on the official releases page.

**../../releases/latest**

1. Open the releases page linked above.
2. Click the latest build asset to download the archive.
3. Extract the archive and run the .exe as administrator.

> [!NOTE]
> The releases page always points to the latest stable build. Third-party mirrors are not maintained by this project and may be unsafe.

**[Download Palworld Hack](../../releases/latest)**

## Features

- **ESP overlay** — draws player, Pal, and chest markers through a transparent layered window; entity positions are read from the world actor list each frame.
- **Aimbot assist** — moves the camera toward the nearest visible target within a configurable FOV cone; smoothing and target bone are set in `config.json`.
- **Stat patches** — writes adjusted values to player stamina, carry weight, and crafting speed fields; patches are re-applied after each zone load.
- **Teleport to waypoint** — writes the player position vector directly to the character component to move to the coordinates in the overlay.
- **Process attach** — finds the running game window by process name, opens its handle, and loads the memory driver before any patch is applied.
- **Hotkey toggle** — a single key toggles the overlay and all active patches on and off without closing the tool.
- **Per-feature config** — every patch has an on/off flag, a key binding, and its own value range in `config.json` next to the .exe.
- **Driver signing check** — the launcher verifies the driver signature before load and aborts with an error message if test signing is not enabled.
- **Log file** — writes attach, patch, and error events to `palworld-tweaks.log` in the same folder for troubleshooting.

> [!WARNING]
> Use this tool only where you are permitted to do so. Modifying online game memory can result in account bans. You are responsible for how you run it.

## Requirements

- Windows 10 or 11, 64-bit.
- Administrator rights to load the driver and open the game process.
- .NET Desktop Runtime 8.0 (the launcher prompts to install it if missing).
- Test signing enabled in Windows before first run, for the memory driver.
- Palworld installed and running before the tool is launched.

## Installation

1. Open the releases page.
2. Download the latest archive.
3. Extract the archive to a folder you can write to.
4. Right-click the .exe and choose Run as administrator.
5. Follow the on-screen prompts to enable test signing and restart if asked.
6. Start Palworld, then launch the tool again so it can attach.

## Usage

1. Start Palworld and load into a save.
2. Run the .exe as administrator.
3. Click **Attach** to open the game process handle.
4. Tick the patches you want; each one applies immediately.
5. Press the toggle hotkey to hide or show the overlay at any time.
6. Click **Detach** before closing the game.

```text
+-- Palworld Memory Tweaks ---------------------+
| Process: .exe [ATTACHED] |
|                                                |
| [x] ESP overlay            key: F7            |
| [x] Aimbot assist          key: F8            |
| [ ] Stat patches                               |
| [ ] Teleport to waypoint                       |
|                                                |
| [ Detach ]                  [ Exit ]           |
+------------------------------------------------+
```

## Configuration

Settings are stored in `config.json` next to the executable and are read at launch.

```json
{
  "process_name": ".exe",
  "toggle_key": "F9",
  "aimbot_fov": 120,
  "aimbot_smoothing": 0.35,
  "esp_refresh_ms": 16,
  "stat_patch_enabled": false
}
```

## Links

- Downloads: ../../releases/latest
- Source code: https://github.com/mohizakhtar/palworld-memory-tweaks
- Issue tracker: https://github.com/mohizakhtar/palworld-memory-tweaks/issues

## Building from source

Source is published for transparency; end users should use the ready build.

```bash
git clone https://github.com/mohizakhtar/palworld-memory-tweaks.git
cd palworld-memory-tweaks
dotnet build -c Release
```

## Roadmap

- [x] ESP overlay for players, Pals, and chests
- [x] Aimbot assist with FOV and smoothing config
- [x] Stat patches for stamina, weight, and crafting speed
- [ ] Teleport to map coordinates
- [ ] Per-Pal stat editing in the overlay
- [ ] Auto-update check against the releases page
- [ ] Known issue: stat patches are not re-applied after fast travel on some saves
- [ ] Not planned: support for non-Windows platforms

**[Download Palworld Hack](../../releases/latest)**

## Disclaimer

Provided as is, with no warranty. The user is responsible for how the tool is used and for any account or system consequences. This project is not affiliated with Palworld or its developers.

## License

MIT License — see the LICENSE file.

## Contributing

Open an issue before a pull request so the change can be discussed. Match the existing code and formatting style.