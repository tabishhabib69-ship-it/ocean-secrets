# Gameplay Functionality Audit

Status vocabulary: IMPLEMENTED & VERIFIED / IMPLEMENTED BUT UNVERIFIED / PARTIALLY IMPLEMENTED / BROKEN / NOT IMPLEMENTED / UNKNOWN.
"Evidence A" = `Screenshots/Survivalist/airlock_test.txt` (2026-11-11 19:50, newer than all current code; input via `PlayerInputReader` test hooks; 3 full cycles; `FAILED CHECKS=0`, `CONSOLE ERRORS=0`).
"Evidence B" = `playtest.txt` / `clearance_test.txt` (2026-11-10, code BEFORE the 11-11 refactor - historical only).
Scene = `Assets/OceanSecrets/Scenes/OceanSecrets_Gameplay.unity`. Scripts are in `Assets/OceanSecrets/Scripts/Gameplay/` unless noted.

## 1. Player & movement

### 1.1 Player spawning - IMPLEMENTED & VERIFIED
- Scripts/assets: `Player.prefab` (`Assets/OceanSecrets/Prefabs/Gameplay/`), scene object `OceanSecrets_GameplaySystems/Player`, marker `OceanSecrets_Markers/Markers_player_spawn/PlayerSpawn_Station` (0, 0.5, -7.5).
- How: the Player instance is placed by hand at (0, 0.55, -7.5) in the Hub (Floor_Hub top y=0.52). No spawn script - the position is serialized in the scene.
- Evidence A line `A1 start: Lab/Walking/DryStation pos=(0.0, 0.6, -7.5)` (PASS "Scientist walking at spawn").
- Problems: no respawn/checkpoint; spawn is not driven by the marker (hard-coded copy of its coordinates).

### 1.2 Scientist walking - IMPLEMENTED & VERIFIED (current build)
- `PlayerController.UpdateWalk`, `PlayerInputReader`, `ThirdPersonCamera` (camera-relative), `Scientist_Lab_Animator` blend "Locomotion" (Speed 0/0.5/1 = Idle/Walk/Run).
- Walk 1.3 m/s, acceleration 14, deceleration 18, gravity -20, turn 540 deg/s, CharacterController (height 1.9, r 0.3, step 0.35, slope 50).
- Evidence A: "A2 walked toward CLOSED inner door ... z=-9.1" and the in-cycle walks (`B2 walked into chamber`, `D4 back in station`) with PASS lines; `grounded while walking as diver` PASS.
- Problems: walk speed 1.3 m/s vs clip authored at ~1.0 m/s (foot-slide risk, INFERRED); no jump.

### 1.3 Running - IMPLEMENTED BUT UNVERIFIED (current build)
- Shift -> `runSpeed` 3.4 m/s; animator Speed -> 1.0.
- Evidence B (old build): `RUN planarSpeed=3.40 animSpeedParam=1.00`. The 11-11 airlock test never holds Shift while walking. UpdateWalk logic is unchanged in intent but the file was rewritten.

### 1.4 Scuba Diver walking (incl. underwater) - IMPLEMENTED & VERIFIED
- `PlayerController` (appearance Diver + MovementMode.Walking uses the walking capsule/gravity), `Survivalist_Diver_Animator` state "Walk Locomotion".
- Evidence A: `B3 ... Diver/Walking/DryAirlock`, "diver may still walk in flooded chamber (grounded)", `C1 ... Diver/Walking/OpenOcean`, "diver walks on ground underwater (grounded=True)".
- Problems: Walk Locomotion reuses the Scientist idle/walk/run clips (no wet/heavy gait); animation correctness visually UNVERIFIED in Play Mode (previous editor-mode renders only).

### 1.5 Swimming, ascend/descend - IMPLEMENTED & VERIFIED
- `PlayerController.UpdateSwim` (camera-relative 3D movement, speeds 2.0/3.6 m/s, acceleration 6, drag 3.5, max height = water surface - 0.7), `Survivalist_Diver_Animator` state "Swim Locomotion" (2D blend SwimSpeed x Vertical).
- Evidence A: "chamber swim: clearance from floor >= 1.3 (lowest point 1.50)", "swim clearance >= 1.3 m above seabed" (clearance=1.52), "ascend works (dy=6.0)", Space/Ctrl logic exercised via `HoldFor(... Key.Space/LeftCtrl)`.
- Problems: swimming speed and Vertical animation blend not visually verified; cannot surface/exit the ocean (clamped 0.7 m under y=30; `AboveWater` state unused).

### 1.6 Walk/Swim toggle (G) - IMPLEMENTED & VERIFIED (via hook)
- `PlayerController.ToggleMovement`, `PlayerInputReader.ToggleMovementPressed` (action `ToggleMovement`, key G + Gamepad West).
- Rules (code): diver only; swim needs `surface - rootY >= 1.8`; auto-walk when depth <0.8 or no water; swim->walk needs a floor within 2.2 m below (raycast), never teleports.
- Evidence A: PASS "G refused for scientist", "G refused in dry chamber", "G -> Swim mode in deep flooded chamber", "G -> Walk (floor within reach)", "G refused when floor too far below; still swimming, no teleport" (position moved <1.5 m).
- Not confirmed: the physical G keypress through a keyboard device (hook used). The binding is configured in the asset.

### 1.7 Seabed clearance - IMPLEMENTED & VERIFIED
- `PlayerController.ApplySeabedClearance` / `TryGetFloorBelow`: 2 SphereCasts (r 0.6, look-ahead 0.7 s) + smooth rise (max 2.5 m/s), `seabedClearance` 1.5, `diverLowestOffset` -0.05; swimming only.
- Evidence A (lowest-point clearance 1.50-1.52 m in the chamber and at sea), Evidence B (5 uneven sites 1.50-1.54).
- Problems: values tuned for the horizontal pose bounds; deep caves/overhangs rely on the ceiling guard only.

### 1.8 Ceiling collision guard - IMPLEMENTED BUT UNVERIFIED (current build)
- Same method: `Physics.Raycast` up 4 m; `minY = min(minY, ceiling - diverHeadroom 1.7)`. In the chamber the guard keeps the diver between ~2.0 and 2.5 m (ceiling 4.22). Evidence A shows clearance 1.50 in the chamber but no explicit ceiling assertion.

### 1.9 CharacterController / collisions - IMPLEMENTED & VERIFIED
- Walking capsule 1.9 x 0.3; swimming capsule 0.8 x 0.36 (centre 0.99); switched on movement mode (not on appearance). Evidence A: closed doors stop the player (z=-9.1). An earlier-session CharacterController sweep (not re-run in this audit) blocked all 5 lanes (x=-2..2) at the closed gate (z~-18.0) and inner door (z~-9.0).

## 2. Suit switching & dual movement

### 2.1 Suit switching (appearance only) - IMPLEMENTED & VERIFIED
- `AirlockSuitStation` (object `OceanSecrets_GameplaySystems/AirlockSuitStation` at (-3.0, 1.2, -12), radius 2.6), `PlayerController.TrySetAppearance`.
- Equip needs state DryReady (both doors closed, dry chamber); remove needs a dry chamber; swim->scientist refused ("Switch to walk mode first").
- Evidence A: "appearance=Diver, movement=Walking (suit does not auto-swim)", "suit removed -> Scientist", repeated 3 cycles.
- Problem (MEDIUM): `OnInteract` does not check that the player is INSIDE the chamber; the 2.6 m radius reaches through the west wall into the DivePrep room (INFERRED from coordinates: panel x=-3.0, wall x=-4.15). See Bugs_And_Risks B-05.

### 2.2 Scientist -> Diver transition - IMPLEMENTED & VERIFIED
Flow in Evidence A cycles: hub panel E -> inner door opens -> walk in -> close inner door -> suit panel E -> Diver (walking) -> flood panel E -> flooding -> WetReady -> G (swim) -> outer panel -> gate opens -> exit. All PASS x3.

### 2.3 Diver -> Scientist transition - IMPLEMENTED & VERIFIED
Re-enter flooded chamber -> close outer gate (WetReady) -> drain panel -> Draining -> DryReady (auto-walk when water < 0.8 m) -> suit panel E -> Scientist -> inner door -> hub -> close inner. PASS x3. Evidence includes "drained -> DryReady, diver walking, still wearing suit".
Removing the suit in open ocean: prevented by design (the only suit panel is inside the chamber and requires a dry chamber) - plus Evidence A step "OPEN OCEAN" was in the 11-10 test only (UNVERIFIED on current build).

## 3. Camera, input, interaction

### 3.1 Camera follow - IMPLEMENTED BUT UNVERIFIED
- `ThirdPersonCamera` on `Gameplay Camera` (MainCamera): yaw/pitch orbit, distance 3.6, pivot SmoothDamp 0.05, SphereCast collision (r 0.25), pitch limits -35..65 (walking) / -80..80 (swimming).
- Evidence B only: `camDist=4.3-4.4` during walking (old build). Camera collision, jitter and walls clipping UNVERIFIED; sensitivity 0.12 deg/px.

### 3.2 Mouse look / cursor lock - IMPLEMENTED BUT UNVERIFIED
- Look action `<Mouse>/delta` + gamepad right stick; cursor locks at start, Esc releases, left click re-locks (`Mouse.current`). Cursor state `Locked` was logged in Evidence B. Mouse rotation itself never exercised (tests set `ThirdPersonCamera.Yaw` directly).

### 3.3 Input System - IMPLEMENTED; device path VERIFIED only historically
- `PlayerInputReader` clones `OceanSecrets_Gameplay.inputactions` at runtime. Evidence B (11-10) proved device -> action -> movement. Later (11-11) device injection returned `mapEnabled=False, bindings=0` for the shared asset while domain reload is disabled; the clone fix and test hooks were added; device path on the CURRENT build: UNKNOWN. See Controls_And_Testing.md.

### 3.4 Interaction system - IMPLEMENTED & VERIFIED (prompts, panels); console UNVERIFIED
- `Interactable` (static registry), `PlayerInteractor` (nearest in radius, distance only, E), `GameplayEvents`, `GameplayHUD` prompt text. Evidence A: prompts and every panel action (inner/outer/flood/suit). `ConsoleInteractable` (TestInteraction_MainConsole at (0,1.1,1.4), toggles a green light) was not exercised in the current build.
- Problems: no line-of-sight/facing check (interaction through walls), single prompt, no hold-to-interact.

## 4. Airlock & water

### 4.1 Airlock doors - IMPLEMENTED & VERIFIED
- `AirlockDoor` on `Door_Airlock_Inner` (closedYaw 180) and `Door_MainEntrance` (outer gate, closedYaw 0); hinge rotation 1.4 s; MeshCollider rotates with the mesh (animation = collision); `PlayerInDoorway()` OverlapBox (3.4 x 3.2 x 1.4 m) blocks closing and reopens a closing door.
- Evidence A: "cannot close door on player", "outer gate closed safely", violations=0, trapped=0 (x3). Closed doors blocked the walker at z=-9.1.
- Note: the middle `Door_Airlock_Outer` (z=-14) stays open (decorative); the chamber is airlock + vestibule (z -9.65..-17.35).

### 4.2 Airlock state machine - IMPLEMENTED & VERIFIED
- `AirlockController`: DryReady, InnerDoorOpen, Sealed, Flooding, WetReady, OuterDoorOpen, Draining; requests `RequestInner/RequestOuter/RequestFloodOrDrain`; locks (`ApplyLocks`), invariant counter `InvariantViolations`.
- Evidence A TOTAL: `doors-simultaneously-open frames=0 controllerInvariant=0 playerInsideClosedDoor frames=0 FAILED CHECKS=0`.

### 4.3 Flooding / draining - IMPLEMENTED & VERIFIED (logic); water visual UNVERIFIED in engine
- 7 s each + 0.8 s seal; `Fill` 0..1 mapped to `waterVolume` scale (cube, material `Airlock_Water`, alpha 0.35, 2-sided). Evidence A: mid-flood fill 0.59, WetReady fill 1.00, drain fill 0.40-0.41 at 4.5 s.
- The look of the water and of the atmosphere switch when the camera is below the waterline (`SyncZones` flips the two chamber `EnvironmentZone`s to Underwater) has not been seen in Play Mode (only editor-time renders of the sealed doors exist: `Screenshots/Airlock/sealed_airlock.png`).

### 4.4 Dry/wet zones & environment classification - IMPLEMENTED & VERIFIED
- `WaterEnvironment.TryGetSurface` -> DryStation / DryAirlock / FloodedAirlock / OpenOcean; `EnvironmentZone.Evaluate` for visuals. Evidence A logs all four environments. `EnvironmentZone` runtime tag triggers do not function (Player is Untagged) - unused (see Bugs B-06).

### 4.5 Water visuals (ocean) - IMPLEMENTED BUT UNVERIFIED
- `OceanSecrets_WaterSurface.shader` plane at y=30, `OceanSecrets_UnderwaterSkybox.shader`, `UnderwaterAtmosphereController` (per-camera). Looked at in editor earlier sessions; not part of this audit's measured evidence.

### 4.6 Collision boundaries - PARTIALLY VERIFIED
- 714 mesh colliders + 30 box colliders; station sealed (gate and inner door closed -> verified by Evidence A and earlier sweeps). Cave/shipwreck/industrial/reef collision never walked by the player (UNKNOWN). Probable duplicate terrain collider.

## 5. Not implemented (verified absent: no script, no component, no asset)
| Feature | Status | Evidence |
|---|---|---|
| Mission system | NOT IMPLEMENTED | No mission script; only `Markers_mission` transforms (Mission01_PowerConsole, Mission02_Start/Completion, Mission03_Generator, MissionFinal_Start/Completion). |
| Research samples | NOT IMPLEMENTED (visual placeholders) | 5 `Sample_0x` FBX instances under `01_ResearchSamples`; no collider/script/pickup. |
| Repair parts | NOT IMPLEMENTED (placeholders) | 3 `RepairPart_0x` FBX instances. |
| Oxygen system | NOT IMPLEMENTED | No oxygen script/UI; 8 `OxygenRefill_*` markers + tank FBX only. |
| Health/damage | NOT IMPLEMENTED | none. |
| Shark AI | NOT IMPLEMENTED | `Shark_Hazard_Master.fbx` static; 4 `SharkPatrol_*` markers; no NavMesh/AI. |
| Hazards | NOT IMPLEMENTED | `PressureHazard_Assets` FBX + 3 markers, no logic. |
| Inventory | NOT IMPLEMENTED | none. |
| HUD | IMPLEMENTED BUT PARTIALLY VERIFIED | `GameplayHUD`: suit/move, environment, airlock text, prompt, hints, message (Evidence A reads messages; layout never screenshotted in Play). |
| Pause / menu | PARTIALLY IMPLEMENTED | Esc only releases the cursor; no pause, menu or settings. |
| Save / load | NOT IMPLEMENTED | none. |
| Audio | NOT IMPLEMENTED | 0 audio files; Audio/Music and Audio/SFX folders empty; no AudioSource in any scene (only AudioListeners). |
| Win / lose | NOT IMPLEMENTED | none. |
| Marine life animation | NOT IMPLEMENTED | `Marine_Life.fbx` static. |
| Jump / climb / ladder | NOT IMPLEMENTED | none. |
| Power console / generator repair gameplay | NOT IMPLEMENTED | FBX only; the only working console is the `TestInteraction_MainConsole` light toggle. |

## 6. Additional features discovered
- Showcase camera tour (`TrailerCameraTour`, 156 waypoints, ~300 s loop) - works in Showcase; present but inactive in Gameplay.
- `UnderwaterAtmosphereController` + `EnvironmentZone` visual system (fog density by depth, volume/skybox swap).
- `AnimationPreviewPanel` IMGUI preview in Character_Animation_Test.
- `PlaytestRunner` (dev-only automated tests, enabled by `Temp/ocean_playtest.flag`; modes: default, `clearance`, `airlock`).
