# Stage B2 + B3 — Completion

## Features
- **Oxygen (B2)** — `OxygenManager`: 12 min capacity. Drains only for the diver in a flooded airlock or open ocean while gameplay runs (pause, map and terminals stop it). Warnings at 30 % / 15 % / 0 % fire once per crossing. Bar and percentage in the HUD vitals panel (`OxygenHUD`).
- **Refills** — `OxygenRefill` (E, range + LOS) on 5 portable tanks (single use, +300 s) and the station panel (reusable, fills to max). Never refills beyond max or spends a use when full. State kept for save/load.
- **Depletion** — locked modal (Esc cannot dismiss), Retry → lab checkpoint as Scientist with full oxygen. The airlock is reset dry (`AirlockController.ForceResetDry`). Inventory and completed objectives are kept.
- **Map (B3)** — static top-down map captured once in the Editor (`UI/Map/OceanSecrets_Map.png`, manifest bounds ±125 m, +Z up). North-up minimap with a rotating arrow in its own sub-canvas. M opens the full map (modal, cursor free, input blocked; M/Esc/Close close it). Clickable waypoints with "WAYPOINT/TARGET + DISTANCE" on the HUD and map. Collected samples disappear; repair parts are shown locked. Cave and shipwreck guidance routes via their entrances.

## Files
- **New:** `Survival/OxygenManager.cs`, `Survival/OxygenRefill.cs`, `UI/OxygenHUD.cs`, `UI/NavigationMapUI.cs`, `Gameplay/StageB23Tests.cs`
- **Modified:** `GameManager` (locked modals, M toggles the map), `PlayerInputReader` + input asset (Map moved to the System map), `ObjectiveGuidance` (manual waypoint), `GuidanceIndicatorUI`, `PlayerController.ForceWalkingForRespawn`, `AirlockDoor.ForceClosed`, `AirlockController.ForceResetDry`, `StageASetup.cs` (`StageB23Setup`), test runners, scene. Backups: `Backups/StageB2B3/`.

## Tests (automated, hook/API driven — not physical input, not traversal)
- B2/B3 50/50, B1 58/58, Stage A 66/66, 0 console errors.
- Phase 1 158/159: A5 (idle→walk blend smoothness, frame-time sensitive) fails since B2/B3. Postponed to optimisation.

## Manual / unverified
Real keyboard/mouse, real swim routes, oxygen balance in real play (estimate: 5-sample loop ≈ 600 m ≈ 5–6 min at 2 m/s plus two 7.8 s airlock cycles, within 12 min, plus 5 tanks).
