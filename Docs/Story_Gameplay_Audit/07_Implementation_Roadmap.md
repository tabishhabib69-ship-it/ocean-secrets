# 07 — Implementation Roadmap

Complexity: S ≤ 1 day · M 1–3 days · L 3–6 days (one developer, AI-assisted). Each stage ends with: Phase 1 regression (159 checks) green + 0 console errors + benchmark of affected locations.

## Stage 0 — Close Phase 2 (prerequisite) · S
- Run Phase 1 regression on the `PC_Optimized` tier; complete the 8-location benchmark of the final tier; write the six Phase 2 reports; produce release build `Builds/Windows/OceanSecrets_Phase2/`; manual QA checklist pass; baseline git commit (with approval).
- Acceptance: 159/159, ≥ 30 FPS in ≥ 7/8 locations (station documented), build launches.

## Recommended architecture (Section 6)
Event-driven, data-driven, few singletons:

| System | Responsibility | Reuse |
|---|---|---|
| `GameManager` | Top-level state: Boot → Menu → Intro → Playing → Paused → Ending; owns scene loading and time scale | Static reset pattern from Phase 1 |
| `GameEvents` (extend `GameplayEvents`) | Typed static events: ObjectiveChanged, ItemCollected, PowerStateChanged, OxygenChanged, StageChanged | `GameplayEvents.cs` |
| `MissionDefinition` (ScriptableObject) | Ordered stages, each with objectives (id, type, target count, marker ref, text) | Marker transforms |
| `MissionManager` + `ObjectiveTracker` | Current stage, objective progress, completion checks, emits events; **idempotent** by objective/item IDs | — |
| `InventoryManager` | Counts + set of collected item IDs (samples, parts, flashlight) | — |
| `CollectiblePickup : Interactable` | E pickup with LOS, unique ID, disables itself, registers in inventory | `Interactable` eligibility |
| `ResearchTerminal`, `DiagnosticTerminal`, `ResearchAnalyzer`, `GeneratorRepair : Interactable` | Story interactions + modal UI | `Interactable`, `ConsoleInteractable` pattern |
| `PowerFailureController` | Power states Normal/Flicker/Blackout/Emergency/Restored; toggles light groups and emissives; **never touches airlock** | `OceanSecrets_Lighting` groups |
| `FlashlightController` | One spot light, F toggle, parent to `hand_r` (Lab) or `head` (Diver) on `PlayerController.ModeChanged` | `ModeChanged` event, humanoid bones |
| `OxygenSystem` | Drains only when `Environment` ∈ {FloodedAirlock, OpenOcean}; refills in dry areas / at tanks | `PlayerController.Environment` |
| `MapManager` / `CompassUI` | World→map projection from world bounds; objective/player icons | `Manifests/blender_world_bounds_unity_axes.json`, markers |
| `ScoreManager` | Time, samples, repair efficiency, O₂ incidents → rank | Mission events |
| `SaveManager` | JSON in `Application.persistentDataPath`; checkpoint saves only | — |

- **Stage transitions**: MissionManager advances when all objectives of a stage report complete; it raises `StageChanged`; listeners (power, UI, analyzer) react. No system calls another directly except through events.
- **Progress storage**: `SaveData { stageId, objectiveProgress[], collectedIds[], suit, powerState, analyzerPercent, elapsedTime, score fields }`.
- **Duplicate prevention**: every pickup/objective has a stable string ID; managers ignore already-recorded IDs; pickups disabled on load when ID present.
- **Completion verification**: objective completes only through manager APIs that check inventory/state (e.g. GeneratorRepair requires `parts ≥ 3`).
- **Save/load**: save at checkpoints (lab terminal, analyzer, generator, dry station after airlock DryReady); load puts the player in the station with airlock reset to DryReady (avoids mid-flood states).
- **Airlock integration**: unchanged state machine; MissionManager listens to `AirlockController.StateChanged` for "exit station"/"return" objectives; power system marks airlock as backup-powered.
- **Power loss effects**: interior lights off/red emergency, screens emissive off, analyzer paused, doors and airlock unaffected, O₂ unaffected (life support on backup).

## Stage A — Foundation · M–L
Features: GameManager states, event bus, MissionDefinition/Manager/Objective tracker, Inventory, HUD v2 (objective panel, notifications, counters) at 1280×720, UI input map + EventSystem, lab spawn marker, save-ready data model.
Reuse: `GameplayEvents`, `GameplayHUD`, markers, Phase 1 static-reset pattern, `Phase1Tests` harness.
New scripts: GameManager, GameEvents, MissionDefinition, MissionManager, ObjectiveTracker, InventoryManager, HUD v2 components.
Scene changes: managers object, HUD rebuild, EventSystem, lab spawn marker.
Tests: objective progression unit tests (EditMode), duplicate-ID test, regression.
Acceptance: a dummy 2-objective mission completes once, survives Play restart without duplicate registration.

## Stage B — First Expedition · L
Features: lab start, ResearchTerminal + UI, 5 sample pickups, oxygen system (needed before long swims), guidance (compass + objective marker), analyzer deposit.
Reuse: `Sample_01..05`, `Terminal_Lab_Wall`, suit station, airlock, oxygen tanks.
Scene: add trigger colliders + components to samples/tanks/terminal.
Tests: automated route test (teleport + pickup hooks) for all 5 samples, reachability capsule test, O₂ drain/refill test.
Acceptance: full loop lab → suit → airlock → 5 samples → return → deposit in < 15 min with no deaths at default O₂.

## Stage C — Emergency · M
Features: ResearchAnalyzer progress → power failure at 60–70 %, PowerFailureController (flicker, blackout, emergency lights ≤ 4, alarm), flashlight pickup + F toggle + headlamp, DiagnosticTerminal (3 missing parts objective).
Reuse: light groups, emergency fixture meshes, `PowerActivationConsole`, humanoid bones.
Tests: airlock fully operational during blackout (regression subset), flashlight follows suit switch, FPS in station blackout ≥ baseline.
Acceptance: no soft-lock; station navigable with flashlight; ≥ 30 FPS.

## Stage D — Repair Expedition · L
Features: map screen, repair part pickups (3), generator repair interaction (broken → repaired swap), power restored event.
Reuse: `RepairPart_01..03`, `Generator_Broken/Repaired_Visual`, `Mission03_Generator`, markers.
Tests: reach test for parts (cave/ship/industrial), repair requires 3 parts, power restore re-enables lights exactly once.
Acceptance: map shows player + objectives; generator repaired; lights restored.

## Stage E — Ending · M
Features: final analyzer resume + discovery panel, ScoreManager (time, samples, repair, O₂ incidents → rank S/A/B/C), ending cinematic (tour segment / Timeline), results screen.
Tests: score determinism, ending shown once, return to menu.

## Stage F — Presentation · M–L
Features: splash, main menu (New/Continue/Settings/Exit), pause, settings (quality tier High/Optimized, volume, mouse sensitivity, invert Y, resolution), SaveManager + Continue, audio pass (ambience, alarm, generator, breathing, UI), subtitle system, intro cinematic.
Tests: scene transitions ×3 without duplicate statics, save/load at every checkpoint, build launch.

## Most efficient order
**0 → A → B (with oxygen) → C → D → E → F**, with two adjustments: build the **UI input map/EventSystem in A** (needed by terminals), and start the **audio sourcing in parallel** from Stage B (no code dependency). Splash/menu can be done last because Gameplay can boot directly during development.
