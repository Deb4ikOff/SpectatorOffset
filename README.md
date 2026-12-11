# Spectator Offset

A lightweight Beat Saber PC mod that lets you adjust the desktop spectator camera's position and rotation without the performance overhead of heavier camera mods.

Designed for streamers and content creators who want a wider field of view (by pulling the camera back) or need to compensate for natural head tilt while playing — with near-zero impact on FPS or GPU usage.

![screenshot](./Screenshot.png)

---

## ✨ Features

* **Ultra-Lightweight:** Patches the built-in `SmoothCamera` directly via Harmony instead of rendering a second full scene camera.
* **6-Axis Control:**
  * **Position Offset (meters):** `Offset X` (Left / Right), `Offset Y` (Down / Up), `Offset Z` (Back / Forward).
  * **Camera Rotation (degrees):** `Rotation X` (Pitch), `Rotation Y` (Yaw), `Rotation Z` (Roll — ideal for leveling the horizon if your head naturally tilts to one side).
* **In-Game BSML UI:** Clean, native settings menu accessible directly from **Mods → Spectator Offset** with `0.05` step buttons, instant live preview, `Save`, and `Reset` controls.
* **Hot-Reload Support:** Edit `UserData\SpectatorOffset.json` manually and press **`F6`** in-game to reload values on the fly without restarting Beat Saber.

---

## 🎮 Compatibility

Tested and confirmed working on:
* **Beat Saber 1.40.0 - 1.40.8**
* _Maybe can work on 1.44.3+_

### Dependencies
* **BSIPA** (`^4.3.0`)
* **BeatSaberMarkupLanguage (BSML)** (`^1.12.0`)

---

## 📦 Installation

1. Download the latest `SpectatorOffset.dll` from the **Releases** page.
2. Place `SpectatorOffset.dll` into your `Beat Saber\Plugins\` folder.
3. Launch the game and open **Mods → Spectator Offset** in the main menu to configure your camera.

---

## ⚙️ Configuration

Settings are automatically saved to `Beat Saber\UserData\SpectatorOffset.json`:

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

* **`ReloadKey`**: Unity `KeyCode` integer used to hot-reload the config file in-game (default: `287` = `F6`).

|KeyCode|Button|KeyCode|Button|
|---|---|---|---|
|`282`|`F1`|`288`|`F7`|
|`283`|`F2`|`289`|`F8`|
|`284`|`F3`|`290`|`F9`|
|`285`|`F4`|`291`|`F10`|
|`286`|`F5`|`292`|`F11`|
|`287`|`F6`|`293`|`F12`|

---

## 🛠️ Building from Source

1. Clone this repository.
2. Open `SpectatorOffset.csproj` and update `<BeatSaberDir>` to point to your Beat Saber installation folder.
3. Build in `Release` mode:
   ```bash
   dotnet build -c Release
   ```
4. Copy the compiled `SpectatorOffset.dll` from `bin\Release\net48\` into your `Beat Saber\Plugins\` directory.

---

## 👤 Author

Created by **Deb4ik**
