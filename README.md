# Spectator Offset

**Spectator Offset** is a lightweight Beat Saber PC mod that lets you adjust the desktop spectator camera's position and rotation without the performance overhead of heavier camera mods.

It is designed for streamers and content creators who want a wider field of view by moving the camera back, or need to compensate for natural head tilt while playing — with minimal impact on FPS and GPU usage.

![Spectator Offset screenshot](./Screenshot.png)

---

## ✨ Features

- **Ultra-Lightweight:** Patches the built-in `SmoothCamera` directly via Harmony instead of rendering a second full scene camera.
- **6-Axis Camera Control:**
  - **Position Offset (meters):** `Offset X` (Left / Right), `Offset Y` (Down / Up), `Offset Z` (Back / Forward).
  - **Camera Rotation (degrees):** `Rotation X` (Pitch), `Rotation Y` (Yaw), `Rotation Z` (Roll). Roll is especially useful for leveling the horizon if your head naturally tilts to one side.
- **In-Game BSML UI:** Configure the camera directly from **Mods → Spectator Offset**. The menu provides `0.05` step buttons, an instant live preview, and `Save` / `Reset` controls.
- **BeatLeader Replay Support:** Detects floor-level replay cameras and adjusts the spectator view using your configured in-game player height (`playerHeight`), helping prevent the camera from clipping behind or below the platform.
- **Replay Horizon Correction:** Custom camera rotation (`Rotation X / Y / Z`) is disabled while watching replays, keeping the horizon level. Position offsets remain active.
- **Hot-Reload Support:** Edit `UserData\SpectatorOffset.json` manually and press **`F6`** in-game to reload the settings without restarting Beat Saber.

---

## 🎮 Compatibility

**Tested and confirmed working on:**
- Beat Saber **1.40.0 – 1.40.8**

Newer versions, including **1.44.3+**, may work, but have not been officially tested.

### Dependencies

- [BSIPA](https://github.com/BeatSaberIPA/BeatSaber-IPA) (`^4.3.0`)
- [BeatSaberMarkupLanguage (BSML)](https://github.com/monkeymanboy/BeatSaberMarkupLanguage) (`^1.12.0`)

---

## 📦 Installation

1. Install the required dependencies: **BSIPA** and **BeatSaberMarkupLanguage (BSML)**.
2. Download the latest `SpectatorOffset.dll` from the [Releases page](https://github.com/Deb4ikOff/SpectatorOffset/releases/latest).
3. Place `SpectatorOffset.dll` into your `Beat Saber\Plugins\` folder.
4. Launch Beat Saber and open **Mods → Spectator Offset** in the main menu to configure your camera.

---

## ⚙️ Configuration

Settings are automatically saved to:

```text
Beat Saber\UserData\SpectatorOffset.json
```

Example configuration:

```json
{
    "Enabled": true,
    "OffsetX": 0.0,
    "OffsetY": 0.0,
    "OffsetZ": -0.7,
    "RotationX": 0.0,
    "RotationY": 0.0,
    "RotationZ": 0.0,
    "ReloadKey": 287
}
```

### Configuration options

| Option | Description |
|---|---|
| `Enabled` | Enables or disables Spectator Offset. |
| `OffsetX` | Horizontal camera position offset in meters. |
| `OffsetY` | Vertical camera position offset in meters. |
| `OffsetZ` | Depth camera position offset in meters. |
| `RotationX` | Camera pitch in degrees. |
| `RotationY` | Camera yaw in degrees. |
| `RotationZ` | Camera roll in degrees. |
| `ReloadKey` | Unity `KeyCode` integer used to reload the configuration in-game. Default: `287` (`F6`). |

### Reload key reference

| KeyCode | Button | KeyCode | Button |
|---:|:---:|---:|:---:|
| `282` | `F1` | `288` | `F7` |
| `283` | `F2` | `289` | `F8` |
| `284` | `F3` | `290` | `F9` |
| `285` | `F4` | `291` | `F10` |
| `286` | `F5` | `292` | `F11` |
| `287` | `F6` | `293` | `F12` |

---

## 📝 Changelog

### [v1.2.2](https://github.com/Deb4ikOff/SpectatorOffset/releases/tag/1.2.2) — Replay compatibility and camera height fix

- **BeatLeader Replay Support:** Automatically detects floor-level replay cameras and adjusts the spectator view using the configured in-game player height (`playerHeight`).
- **Level Horizon in Replays:** Disables custom camera rotation (`Rotation X / Y / Z`) while watching replays. Position offsets remain active.
- **Reflection-Based Height Lookup:** Reads `playerHeight` dynamically without adding extra assembly dependencies.

### [v1.2.1](https://github.com/Deb4ikOff/SpectatorOffset/releases/tag/1.2.1) — Rotation values fix

- Fixed camera rotation values (`Pitch`, `Yaw`, `Roll`) to use real degrees.

### [v1.2.0](https://github.com/Deb4ikOff/SpectatorOffset/releases/tag/1.2.0) — Initial public release

- Added 6-axis camera position and rotation controls.
- Added the in-game BSML settings menu with live preview, `Save`, and `Reset` controls.
- Added configuration hot-reload using `F6`.

For full release notes and downloadable builds, visit the [GitHub Releases page](https://github.com/Deb4ikOff/SpectatorOffset/releases).

---

## 🛠️ Building from Source

1. Clone this repository.
2. Open `SpectatorOffset.csproj` and update `<BeatSaberDir>` to point to your Beat Saber installation folder.
3. Build the project in `Release` mode:

   ```bash
   dotnet build -c Release
   ```

4. Copy the compiled `SpectatorOffset.dll` from `bin\Release\net48\` into your `Beat Saber\Plugins\` directory.

---

## 👤 Author

Created by **Deb4ik**
