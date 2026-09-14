# ImpactCue-UI-MOD

Customizable combat feedback UI for **SPT 4.1.5**.

## Features

- Customizable hit markers
- Floating damage numbers with overlap prevention
- Kill Feed with animation presets and victim highlight effects
- Localized weapon ShortName with category fallback
- Adjustable HUD positions, anchors, safe areas, colors, scale, and opacity
- In-game HUD drag editing
- Standalone client-side BepInEx plugin

## Configuration

Press **F12** in-game to open the BepInEx configuration menu.

Most ImpactCue settings can be changed there, including Hit Marker, Floating Damage, Kill Feed, animations, colors, and HUD positioning.

## Installation

1. Extract `ImpactCue-UI-MOD-1.4.8.zip` into your SPT folder.
2. Confirm the plugin is located at:

```text
BepInEx/plugins/ImpactCue-UI-MOD/ImpactCue-UI-MOD.dll
```

3. Start SPT normally.

When updating from an older ImpactCue build, remove the old `BepInEx/plugins/Dizzlow-ImpactCue` folder first to avoid loading duplicate copies.

## Compatibility

- SPT `4.1.5`
- Client-side BepInEx plugin
- BepInEx GUID: `com.dizzlow.impactcue`
- No KmyTarkovApi or GamePanelHUD dependency

## Build from Source

Place the source folder in the SPT root and run:

```text
BUILD_IMPACTCUE.bat
```

The build script creates:

```text
ImpactCue-UI-MOD-1.4.8.zip
ImpactCue-UI-MOD-1.4.8-Source.zip
```

## License

ImpactCue-UI-MOD is licensed under the MIT License.

Copyright (c) 2026 Dizzlow
