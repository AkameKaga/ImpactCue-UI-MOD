ImpactCue custom faction icons

Copy this folder next to ImpactCue-UI-MOD.dll so the installed path is normally:
BepInEx/plugins/ImpactCue-UI-MOD/FactionIcons

Add your own PNG files, then open F10 -> Kill Feed -> Custom Faction Icons.
Enable Custom Faction Icons and choose each PNG from the file lists. Choose Default for any slot that should use ImpactCue's built-in icon logic.
After adding or removing PNG files, use Reload Images to refresh the available choices and image cache.

Slots:
- PMC: shared fallback for USEC and BEAR
- USEC: optional override; falls back to PMC, then the built-in USEC icon
- BEAR: optional override; falls back to PMC, then the built-in BEAR icon
- Scav: Scav-style factions such as Scav/Raider/Rogue/Cultist
- Guard: boss guards/followers
- Boss: named/generic bosses, including dedicated Killa/Tagilla/Black Division cases

Notes:
- PNG only. Use the filename shown in the list; no directory path is stored.
- 2-2048 pixels per side; up to 8 MiB per file.
- Default uses the existing ImpactCue icon logic. Missing, invalid, or failed images use the same fallback.
- Built-in faction icons are internal assets; they are displayed as Default, not pmc.png/scav.png/guard.png/boss.png.
- Old sample filenames are migrated individually to Default only when the matching user PNG does not exist. A user-added PNG with one of those filenames remains selectable.

- The dropdown lists only PNG files currently in this folder, plus Default. Old saved filenames are not shown as options after Reload if those files are missing.
- A missing selection still remains in the config for safe recovery if the same PNG is restored; F10 and Web display Default until the file is present again. Choosing Default explicitly clears the old filename.
- Reload Images rescans this folder, refreshes the dropdown choices, clears the image cache, and retries failed loads.
- Preserve PNG Colors keeps the source RGB while existing opacity still applies. Disable it to use the current faction/boss tint settings.
- Existing image outline settings continue to apply.
- Own Kill Logo still takes priority for local kills when that feature is enabled.
- The built-in Web Config exposes the same PNG choices. Use its existing Reload action after adding/removing files. PNG files must still be copied into this game folder manually.
