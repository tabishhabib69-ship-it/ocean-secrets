# 04 — Environment Audit & Story Feasibility Analysis

Coordinates are Unity world positions from the Gameplay scene (MCP query 2026-11-14). Station interior floor ≈ y 0.5; ocean surface y = 30 (entire map submerged). Airlock outer gate z ≈ −17.5. Swim speed 2.0 m/s (fast 3.6 m/s).

## Part A — Environment audit (Section 4)

| # | Location | Exists | Visual | Reachable | Collision | Interaction points | Lighting | Story support | Missing |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Research station (hub, control, lab, generator, storage, oxygen, dive prep, electrical) | Yes – `02_ResearchStation` (175 renderers) | COMPLETE | Yes (hub→control, control→lab, control→generator lines clear; storage line blocked by `Wall_Int_GeneratorStorage` → **UNVERIFIED**) | MeshColliders on all parts (164) | 1 test console + airlock panels/suit station | 11 interior point lights | High | Story interactables, emergency light sources, audio |
| 2 | Scientist laboratory (≈ x −16..−8, z −1..5) | Yes – `Floor_Lab`, `Table_Lab_*`, `Cabinet_Lab_*`, `Specimen_Tank_01/02`, `Display_Lab_01/02`, `Terminal_Lab_Wall` | COMPLETE | Yes (stand test free at (−13, 0.6, 0)) | Yes | **None** | `Light_Laboratory` | High – natural start room | Terminal + analyzer scripts, analyzer UI |
| 3 | Computer terminals | `Terminal_Lab_Wall` (−8.3, 2.1, −3.8), `Control_Console_Main`, `WallScreen_Control_01..03`, `ControlPanel_Wall_East_01/02`, `PowerActivationConsole` (−6.9, 0.5, 3.3) | COMPLETE (meshes) | Yes | Yes (station furniture) / **No collider on PowerActivationConsole** | Only `TestInteraction_MainConsole` (0, 1.1, 1.4) | Yes | High | Terminal UI, screen material swaps |
| 4 | Airlock | Yes | COMPLETE | Yes | Yes | 5 panels + suit station | `Light_Airlock`, `Light_Vestibule` | COMPLETE | Backup-power behaviour |
| 5 | Dive preparation (x ≈ −10.6, z ≈ −13.4) | Yes – lockers, bench, `DivingSuit_Rack_01`, `DiveCylinder_01..03` | COMPLETE | Yes (zone exists) | Yes | None (suit station is in chamber) | `Light_DivePrep` | Medium | Optional: suit pickup here instead of chamber (would change airlock rule) |
| 6 | Coral reef (anchor 0, 2.7, 85) | Yes – 757 renderers | COMPLETE | Likely (~100 m from gate; camera tour passes) – player path **UNVERIFIED** | Rocks 37 colliders; corals/kelp **no colliders** (swim-through) | None | Bioluminescent meshes, no point lights | High (sample 1, oxygen 2) | Pickups |
| 7 | Underwater cave (entrance −58, 16.6, 26; central chamber −98, 16.8, 24) | Yes – 247 renderers, 247 colliders, 11 cave lights | COMPLETE | Likely (tour waypoints WP102–132 inside) – diver capsule **UNVERIFIED** | Yes (dense) | None | 11 point lights (int 9, range 13) | High (sample 2, repair part 3, oxygen) | Flashlight dependency if lights dim |
| 8 | Shipwreck (entrance 78.8, −0.2, 1.8) | Yes – exterior/interior/debris, 100 colliders | COMPLETE | Exterior likely; interior (bridge/engine room) **UNVERIFIED** for capsule | Yes | None | No local lights (relies on fog/ambient) | High (sample 3, repair part 2) | Headlamp recommended |
| 9 | Industrial zone (entrance 0, 0.1, −72; platform 0, 2, −90) | Yes – gantry, platform, stairs, walkway, 42 equipment | COMPLETE | Likely (~55 m south of gate) | Yes (47) | None | None local | High (repair part 1, oxygen 5, pressure hazard) | Pickups |
| 10 | Generator area (generator −8, 0.5, 11) | Yes – `Generator_Broken` (active), `Generator_Repaired_Visual` (inactive), `Support_Frame_Generator`, cooling units, 4 electrical panels | COMPLETE | Yes (line clear, stand free at −8, 0.6, 8.5) | Frame/panels yes; **generator meshes have no collider** | None | `Light_Generator` | **Very high** – broken→repaired swap ready | Repair interaction, state swap, VFX/audio |
| 11 | Research sample locations | 5 meshes placed at spawn markers: S1 reef (−7.2, 2.0, 78.7), S2 cave hidden chamber (−105, 16.2, 14.8), S3 shipwreck bridge (85.5, 1.4, −9.1), S4 open seabed (48, −0.4, −48), S5 open ocean (−52, 1.6, −50) | COMPLETE (meshes) | **UNVERIFIED** (S4 y −0.4 may be partially buried) | **No colliders/triggers** | None | — | High | Pickup component, highlight, collection feedback |
| 12 | Repair-part locations | RP1 industrial (7.4, 2.0, −92.4), RP2 shipwreck engine room (86.2, −1.6, −16.2), RP3 cave cavern (−100.5, 16.2, 29) | COMPLETE (meshes) | **UNVERIFIED** | None | None | — | Very high – matches Stage 10 areas exactly | Pickup logic |
| 13 | Oxygen tank locations | 5 portable tanks: (−38, 0.8, −38.5), (12.5, 2.5, 72.6), (−42.5, 1.1, 31), (73.5, −1.4, −14), (−10.5, −1.0, −74) + station refill panel/tank; master tank parked at (140, 0, 10) | COMPLETE (meshes) | **UNVERIFIED** | None | None | — | High | Oxygen system + refill interaction |
| 14 | Navigation markers | 11 groups in `OceanSecrets_Markers` (zone anchors, entrances, oxygen, repair, samples, hazards, mission, spawn, shark patrol) | COMPLETE (empty transforms) | n/a | n/a | n/a | n/a | Very high | Marker → objective binding, HUD compass/map |
| 15 | Mission placeholders | `Mission01_PowerConsole` (−5.4, 0.5, 3.3), `Mission02_Start` (0, 0.3, −26), `Mission02_Completion` (5, 0.3, −27), `Mission03_Generator` (−8, 0.5, 8.6), `MissionFinal_Start` (0, 0.5, −3.2), `MissionFinal_Completion` (4.5, 0.5, 0.5) | COMPLETE (transforms) | Yes | n/a | None | n/a | High | Mission system |

Other existing content: `Shark_Hazard_Master` (static mesh at 140, 1, −25, outside play area) + 4 shark-patrol markers; 3 pressure-hazard groups (buoy/pipe/signs); 8 emergency light **fixture meshes** (no Light components); `Fixture_ExitSign_Emergency`; `Door_EmergencyExit` (static, closed, z 17.5) + `StationExit_Marker` (−8, 0.5, 18.8).

Approximate one-way distances from the outer gate: reef ≈ 100 m (28 s normal / 17 s fast), cave chamber ≈ 105 m, shipwreck ≈ 90 m, industrial ≈ 75 m, S4 ≈ 60 m, S5 ≈ 60 m.

## Part B — Story stage feasibility (Section 5)

Effort: S (≤1 day) · M (1–3 days) · L (3–6 days) · XL (>6 days) for one developer.

| Stage | Existing support | Required work | Dependencies | Effort |
|---|---|---|---|---|
| **1 Splash** | Nothing (no logo art, no splash scene, Unity splash default) | Splash scene/canvas, logo + title art (TMP text acceptable), async load of Gameplay with progress | Build Settings (scene order), UI style | S |
| **2 Main menu** | No menu, no EventSystem, no UI input map, no save | Menu scene, New/Continue/Settings/Exit, EventSystem + UI action map, SaveManager (Continue disabled when no save) | SaveManager, Settings | M |
| **3 Cinematic intro** | `TrailerCameraTour` + waypoint group `01_StationInterior` (WP001–037) + look-at targets (`LT_ControlConsole`, `LT_LabTables`, `LT_SpecimenTanks`…); Cinemachine 6.6 + Timeline 6.6 installed | Short Timeline/tour segment (≈20–30 s) using existing waypoints, subtitle/caption text, input lock, skip, hand-off to gameplay camera | GameManager state, subtitle UI | M |
| **4 Lab start + terminal** | Lab room, `Terminal_Lab_Wall`, displays, `Interactable` framework, `GameplayEvents`, HUD message | Spawn player in lab (`PlayerSpawn_Station` is hub — new spawn marker or reuse `MissionFinal_Start`), `ResearchTerminal : Interactable`, terminal UI panel, objective HUD, mission activation | Mission/Objective system, UI | M |
| **5 First expedition (5 samples)** | Suit station + airlock (complete), 5 placed samples, markers, swim system | `CollectiblePickup` (trigger/LOS + E), `InventoryManager`, objective counter, guidance (marker/compass), oxygen system, analyzer deposit interaction | Inventory, Objectives, Oxygen, Navigation | L |
| **6 Research analysis** | Specimen tanks, displays, wall screens | `ResearchAnalyzer` (progress 0–100 %, optional mini-task), analyzer UI, trigger PowerFailure at 60–70 % | Inventory (samples), Mission | M |
| **7 Power failure** | 11 interior lights grouped under `Interior_Lights`; 8 emergency fixture meshes; airlock controller independent of lights | `PowerFailureController` (flicker → off → emergency state), emergency light sources (≤ 3–4, cheap), alarm audio, backup-power flag consumed by airlock (must stay operational) | Lighting groups, Audio, Airlock backup rule | M |
| **8 Flashlight / headlamp** | Humanoid bones `hand_r`/`head` on both avatars; no flashlight model; no F-key action | Flashlight pickup + model (simple mesh/ProBuilder), `FlashlightController` (one spot light re-parented hand↔head on `ModeChanged`), F action, HUD icon | Input asset change, Suit events | M |
| **9 Power diagnosis** | `PowerActivationConsole` + `Mission01_PowerConsole` marker, electrical panels | `DiagnosticTerminal : Interactable`, UI listing 3 missing parts, new objective set | Mission, UI | S |
| **10 Repair expedition** | 3 repair parts placed exactly in cave/shipwreck/industrial; oxygen tanks placed; markers | Pickups (reuse Stage 5), **map UI** (top-down image + player/objective icons), oxygen refills, headlamp | Map, Oxygen, Inventory, Flashlight | L |
| **11 Generator repair** | `Generator_Broken` + `Generator_Repaired_Visual` at same position, `Mission03_Generator` marker, generator light | `GeneratorRepair : Interactable` (requires 3 parts), state swap, power-restore event, simple VFX/audio | Inventory, PowerFailureController | S–M |
| **12 Final lab research** | Analyzer from Stage 6 | Resume analyzer at saved %, final interaction, discovery result panel | Analyzer, Mission | S |
| **13 Ending** | Tour segments for ending flyover (`11_FinalShowcase`), HUD canvas | Ending screen (results, time, samples, repair performance, rank), ScoreManager, return-to-menu | Score, Mission, Menu | M |

### Key feasibility conclusions
- **No environment rebuild is needed.** Every proposed location and nearly every prop already exists and is placed to match the story.
- **The critical path is software**: game state/mission framework, pickups/inventory, oxygen, UI screens, audio.
- **Story conflicts to resolve**: (a) suit can currently be equipped only inside the dry airlock chamber – keep this (it is the safe flow); (b) player spawn is in the hub, not the lab; (c) the analyzer and diagnostic terminal have no unique meshes – reuse `Specimen_Tank_*`/`Display_Lab_*` and `PowerActivationConsole`.
