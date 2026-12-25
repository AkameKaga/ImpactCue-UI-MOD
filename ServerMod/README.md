# ImpactCue Web Config

SPT 4.1.6 server-side companion for ImpactCue-UI-MOD 2.0.3.

Start the SPT server and open:

`https://127.0.0.1:6969/impactcue`

The page reads and writes the normal ImpactCue config:

`BepInEx/config/com.dizzlow.impactcue.cfg`

Web Config supports **Share Code** in the header: generate/copy or paste an `IC203-1:` code, review the changes, stage an import with a local backup download, then press **Save changes**. The code carries values and references, not user image or sound files. F10 accepts the same code format.

## Features

- F10-style settings navigation for General, Combat, Kill Feed, Audio, Tactical HUD, and Advanced.
- Search, favorites, changed-only filtering, descriptions, sliders, direct numeric input, colors, opacity, and defaults.
- English and Japanese Web UI.
- Changes remain pending until **Save changes** is pressed.
- HUD Editor supports drag positioning, X/Y, scale, opacity, resolution preview, snapping, nudging, and reset controls.
- 41 HUD editor definitions are mapped, including BTR Passenger HUD and Armor Condition elements.
- HUD, Crosshair, Compass, and Hit Marker preset selection is available in the Web HUD Editor.

The browser HUD is a layout preview rather than the Unity renderer. Live data, animations, Unity font metrics, and some game-side appearance behavior can differ from the browser preview.

For Fika or remote-server setups, Web Config edits the configuration on the machine hosting the SPT installation. Remote clients keep their own local ImpactCue configuration.

After rebuilding or updating the server companion, restart the SPT server and refresh the page with Ctrl+F5.
