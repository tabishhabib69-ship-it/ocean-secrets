# Development Roadmap (recommendations - nothing implemented)

Principle: finish and verify what exists before adding features. Phases are in dependency order. Priorities: P0 = do first, P1 = core game, P2 = needed for release, P3 = polish.
Bug IDs refer to `Bugs_And_Risks.md`; feature IDs to `Feature_Matrix.csv`.

## Phase 1 - Stabilise & verify the existing slice (P0)
- **Objective:** make the current airlock/player slice trustworthy and safe to build on.
- **Tasks:** (1) fix B-01 (domain reload / static resets) and re-run the device-input path incl. the G key (B-10); (2) fix B-05/B-07 (require the player to be inside the chamber, add facing/line-of-sight in `PlayerInteractor`); (3) fix B-20 (door opening vs player) and B-09 (null guards); (4) remove dead tag triggers (B-06); (5) Play Mode visual pass: water look, underwater tint inside the chamber, HUD layout, door/lamp look, camera collision and mouse look (B-19, F-camera); (6) put the project under git and move backups out of `Assets` (B-15, B-23); (7) update documentation (B-16).
- **Files/systems:** `AirlockSuitStation.cs`, `AirlockPanel.cs`, `PlayerInteractor.cs`, `AirlockDoor.cs`, `AirlockController.cs`, `EnvironmentZone.cs`, `ProjectSettings/EditorSettings.asset`, `PlaytestRunner.cs`.
- **Dependencies:** none.
- **Deliverables:** passing manual checklist (`Controls_And_Testing.md` section 3), updated `airlock_test` log, fresh visual screenshots in Play Mode.
- **Tests:** rerun `airlock` runner x3; add Play Mode tests for rules; manual keyboard pass.

## Phase 2 - Performance baseline & build setup (P0/P1)
- **Objective:** know the real frame cost on the 8 GB / UHD 620 laptop and get a build that starts in the game scene.
- **Tasks:** Profiler capture on the laptop (CPU, GPU, memory); decide quality tiers (PC vs Mobile asset); cut shadow casters and realtime lights (30 point lights, cave lights) / add baked lighting or light culling; remove duplicate terrain collider (B-04); reduce shadow cascades/resolution; consider disabling depth/opaque textures; decide Build Settings (B-02) with the owner; archive unused pack content (B-14).
- **Files:** `Assets/Settings/PC_RPAsset.asset`, `Mobile_RPAsset.asset`, Gameplay scene, `QualitySettings.asset`, `EditorBuildSettings.asset`.
- **Dependencies:** Phase 1 (stable scene).
- **Deliverables:** measured numbers (FPS, frame ms, RAM) in a report; an `OceanSecrets_Gameplay` Windows build that launches.
- **Tests:** build + run on the laptop; Profiler screenshots.

## Phase 3 - Core gameplay loop: pickups, oxygen, objectives (P1)
- **Objective:** turn the world into a game: why dive, what limits the dive.
- **Tasks:** minimal `MissionManager` (data-driven: ScriptableObject missions) using the existing markers (Mission01_PowerConsole, Mission03_Generator, MissionFinal_*); pickup system (research samples x5, repair parts x3, portable oxygen tanks) built on `Interactable`; simple inventory; oxygen system (drain only when Swimming or in OpenOcean/FloodedAirlock via `PlayerController.Environment`, refill at `OxygenRefill_*` markers and in the dry station); HUD oxygen bar; power console and generator-repair interactions replacing the placeholder FBX states (`Generator_Broken` -> `Generator_Repaired_Visual`).
- **Files/systems:** new `Scripts/Missions`, `Scripts/Inventory`, `Scripts/Survival`; `PlayerController` (environment events), `GameplayHUD`, Gameplay scene `OceanSecrets_GameplayRoot`.
- **Dependencies:** Phase 1 (environment classification is stable), Phase 2 optional.
- **Deliverables:** one complete mission chain playable from spawn to completion.
- **Tests:** Play Mode tests per mission step; manual run; save of the state (see Phase 5).

## Phase 4 - Hazards, health and AI (P1)
- **Objective:** risk and lose conditions.
- **Tasks:** health/damage component; pressure hazards (`PressureHazard_*` markers, depth/zone damage); shark AI (patrol along `SharkPatrol_01..04`, detect/chase using simple steering since the ocean is open water; optional NavMesh not suitable underwater), animation for `Shark_Hazard_Master` and marine life; death/respawn (use `PlayerSpawn_Station`); lose screen.
- **Files:** new `Scripts/AI`, `Scripts/Health`; `Marine_Life.fbx`/`Shark_Hazard_Master.fbx` rigging if needed (Blender).
- **Dependencies:** Phase 3 (oxygen/HUD, respawn flow).
- **Deliverables:** a shark that patrols and attacks; health UI; death -> respawn.
- **Tests:** deterministic AI tests (distance/aggro), long swim test, collision with terrain.

## Phase 5 - Menus, pause, save/load, audio (P2)
- **Objective:** a releasable shell.
- **Tasks:** main menu scene + pause menu (Esc currently only frees the cursor); settings (sensitivity - `ThirdPersonCamera.sensitivity`, invert Y); save/load of mission/inventory/oxygen/player state; audio: ambience (underwater vs dry), airlock doors/pumps, footsteps, swim, music, UI sounds (Audio folders are empty); win condition + credits.
- **Files:** new `Scripts/UI`, `Scripts/Save`, `Scripts/Audio`; `Assets/OceanSecrets/Audio/*`; Build Settings (menu scene first).
- **Dependencies:** Phases 3-4.
- **Tests:** save/load round trip, audio mixer levels, scene flow menu -> game -> win/lose.

## Phase 6 - Animation, character and camera polish (P3)
- **Objective:** quality of feel.
- **Tasks:** scale walk/run animation speed to velocity or retime clips (B-11); wire or remove turn clips; dedicated diver walk (heavy gear), swim transitions; surfacing/exit-water design (B-13); character textures for coat/suit (currently flat colours), eyes/mask details; camera polish (underwater/ airlock distance, shoulder offset, collision smoothing); marine-life ambient animation.
- **Dependencies:** Phase 1; independent of Phases 3-5.
- **Tests:** visual review in Play Mode; animation sliding check.

## Phase 7 - Content completion & release hardening (P2/P3)
- **Objective:** make every area reachable and meaningful.
- **Tasks:** walk/swim test of reef, cave, shipwreck, industrial zone for gaps and missing collision (UNKNOWN today); add props/interactions in those zones; LOD for reef; occlusion/culling; final optimisation pass; remove the tour root from the Gameplay scene (B-18); cleanup legacy characters/pack; final QA and build.
- **Dependencies:** Phases 2-4.
- **Deliverables:** release candidate build + test report.

## Recommended immediate next step
Phase 1 (stabilise & verify), then Phase 2 (measure performance) - both are short and protect everything that follows. After that Phase 3 (core loop) is the largest value step because the world and movement already exist but nothing in the world is playable as a game.
