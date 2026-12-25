# ImpactCue Armor Condition HUD

ImpactCue 2.0.3 Armor Condition reads the local player's equipped EFT armor components directly from the game and renders a compact FRONT / BACK armor diagram. No external MOD API is used.

## Display model

The UI is intentionally limited to armor areas that exist in Escape from Tarkov. The native reader keeps its fine-grained collider data internally, while the HUD collapses it into a simpler armor layout.

FRONT:
- Head protection (upper-head indicator)
- Throat
- Thorax
- Stomach
- Left / right sides
- Left / right shoulders
- Groin

BACK:
- Head protection (upper-head indicator)
- Back neck
- Back
- Left / right sides
- Left / right shoulders
- Buttocks

Forearms, thighs and calves are not drawn as armor-condition areas in the HUD because they are not standard EFT armor protection areas.

Head protection is shown as a compact upper-head overlay on both the front and rear silhouettes. The durability value is aggregated from equipped head armor components; this is a condition indicator, not a per-pixel hitbox simulation.

## Colors

- Unarmored area: gray
- High remaining durability: green
- Medium remaining durability: yellow
- Low remaining durability: red

Values are based on current durability / current maximum durability. When multiple equipped armor components cover the same displayed area, their current and maximum durability are aggregated.

The BACK display combines the reader's upper/lower back collider summaries into the single EFT-facing `Back` visual area. Front and rear views reuse the same side/shoulder durability where EFT exposes those as shared protection areas.

## Equipment source

The reader checks the local player's equipped items from:
- Headwear
- FaceCover
- Eyewear
- TacticalVest
- ArmorVest

Armor components on the equipped item and recursively attached `Slots` are read. `Grids` are intentionally not scanned so spare plates/items are not mistaken for equipped protection.

Data used:
- `ArmorComponent.Repairable.Durability`
- `ArmorComponent.Repairable.MaxDurability`
- `ArmorPlateCollidersMask`
- `ArmorColliders`

Unknown colliders are not guessed into another body area. Failed reads use the existing waiting/partial-data status path.

## HUD behavior

F10 -> Tactical HUD -> Armor Condition. Default is OFF.

Supported options include Front/Back visibility, labels, status text, combined layout, independent Front/Back layout, position, scale and opacity. HUD Edit Mode supports drag and mouse-wheel scaling and Reset All HUD Positions.

## Assets

`Source/UI/ArmorZones/` contains 15 embedded RGBA PNG assets, all 128x256. They are the current ImpactCue simple armor diagram assets, including separate front/back head-protection masks. The older donor silhouette/mask set is no longer used by the renderer.

## Attribution

maschine is the original author of the armor-condition HUD and shared the core idea and repository that served as the foundation for ImpactCue's Armor HUD. The current reader integration, HUD design, and artwork are ImpactCue-specific modifications.

Keep `Docs/ThirdParty/RaidInfoPanels-Attribution.txt` with distributions containing the adapted Armor HUD reader logic.

## Runtime verification

Build and SPT/Fika/Linux runtime behavior must still be verified on an SPT installation. Static source checks do not validate EFT runtime API behavior.
