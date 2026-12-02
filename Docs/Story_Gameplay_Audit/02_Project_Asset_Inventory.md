# 02 — Project Asset Inventory

Counts exclude `.meta`. Sizes from `du`. Source: filesystem scan + Unity MCP scene query (2026-11-14).

## 1. Top-level folders

| Folder | Files / Size | Purpose | Notes |
|---|---|---|---|
| `Assets/OceanSecrets/` | 272 / 42 MB | All game content | Primary content root |
| `Assets/Survivalist/` | 227 / 217 MB | Third-party character pack (rig, textures, StarterAssets, demo scene, HDRP/URP prefabs) | Only rig/avatars used by gameplay characters; bulk unused (audit B-14); git-ignored |
| `Assets/Settings/` | 22 / 224 KB | URP assets, renderers, volume profiles | Contains Phase 2 `PC_Optimized_*` + `Phase2Variants/Archive` (measurement copies) |
| `Assets/TextMesh Pro/` | 37 / 4 MB | TMP essentials | Used by HUD |
| `Assets/Scenes/` | 1 | `SampleScene.unity` (template) | Legacy; has a missing script (audit B-08) |
| `Assets/TutorialInfo/`, `Assets/Gizmos/` | 7 / 3 | Template readme, gizmos | Legacy |
| `Backups/` | — | Phase backups: `AirlockSystem`, `SwimHeightFix`, `Phase1_Stabilization`, `Phase2_Performance`, `Phase6C_before_URP`, `Phase6D_before_water` | Keep |
| `Builds/Windows/` | ~800 MB | `Benchmark_Before_Dev`, `Benchmark_Variants_Dev`, `Benchmark_After_Dev` (development builds) | No release build; git-ignored |
| `Docs/` | — | `Project_Audit/`, `Phase_1_Stabilization/`, `Phase_2_Performance/` (raw only), this audit | |
| `Screenshots/` | 17 MB | Test/visual evidence (Phase1, Survivalist, etc.) | git-ignored |
| Root `.blend` files | 11 | Blender source scenes per art phase + backups | Do not modify |
| `Characters/`, `Textures/`, `UnityExport/`, `Phase6A_Reports/` | — | Art-pipeline exports and reports | Source material |

## 2. `Assets/OceanSecrets/` breakdown

| Subfolder | Contents | Purpose |
|---|---|---|
| `Scenes/` | `OceanSecrets_Gameplay.unity` (1.37 MB), `OceanSecrets_Showcase.unity`, `OceanSecrets_MainScene.unity`, `OceanSecrets_ImportTest.unity`, `Backups/OceanSecrets_Gameplay_BACKUP_before_Survivalist.unity` | Gameplay = only playable scene |
| `Scripts/Gameplay/` | 15 scripts (see §4) | Player, camera, airlock, interaction, HUD, tests |
| `Scripts/Environment/` | `EnvironmentZone.cs`, `UnderwaterAtmosphereController.cs` | Fog/sky/volume switching |
| `Scripts/CameraTour/` | `TrailerCameraTour.cs`, `TourWaypoint.cs` | Cinematic spline tour |
| `Scripts/Characters/` | `AnimationPreviewPanel.cs` | Test-scene helper |
| `Editor/` | `Phase2Build.cs` | Windows build helper (menu `OceanSecrets/Build/...`) |
| `Models/` | ResearchStation (6 FBX), CoralReef (5), Cave (2), Shipwreck (3), IndustrialZone (2), Environment (3), MarineLife (1); empty: Creatures, Player, Props, Station | Environment geometry |
| `Gameplay/` | `Sample_01..05`, `RepairPart_01..03`, `Generator_Broken`, `Generator_Repaired_Visual`, `OxygenTank_Portable_Master/Instances`, `PowerActivationConsole`, `PressureHazard_Assets`, `Shark_Hazard_Master` (FBX) | **Story props – directly reusable** |
| `Characters/` | `Scientist_Lab/Diver` (custom), `Survivalist_Scientist/Diver` (used), 6 prefabs, 26+14 materials, 10 textures, 2 test scenes | Player visuals |
| `Animations/` | Controllers: `Scientist_Lab_Animator`, `Survivalist_Diver_Animator` (used), `Scientist_Diver_Animator` (legacy); Imported clips: Scientist Idle/Walk/Run/TurnLeft/TurnRight, Diver TreadWater/SwimForward/SwimFast/AscendUp/DiveDown | Locomotion only |
| `Prefabs/Gameplay/` | `Player.prefab`, `Backups/Player_OldVisuals_BACKUP.prefab` | Player |
| `Settings/` | `OceanSecrets_Gameplay.inputactions`, `Dry_VolumeProfile`, `Underwater_VolumeProfile` | Input + post FX |
| `Materials/` (79), `Textures/` (36) | Environment materials | |
| `Shaders/` | `OceanSecrets_UnderwaterSkybox.shader`, `OceanSecrets_WaterSurface.shader` | |
| `Collision/` | `COL_Terrain_LowPoly.fbx` | Low-poly terrain collider |
| `Manifests/` | 8 JSON/MD export manifests (markers, placement, collision, materials) | Pipeline metadata – useful to regenerate marker data |
| `Audio/`, `UI/`, `Fonts/` | **EMPTY** | Placeholders |

## 3. Type totals (Assets, all packs)
220 materials · 121 PNG · 72 FBX · 31 C# · 22 shaders · 18 prefabs · 9 scenes · 4 controllers · 3 input-action assets · **0 audio files** · 1 TTF (TMP) · 0 custom ScriptableObject types (only URP/volume/TMP assets).

## 4. Scripts (game code)

| Script | Lines | Role | Status |
|---|---|---|---|
| `PlayerController.cs` | 330 | Appearance (Lab/Diver), movement (Walk/Swim), environment, seabed clearance | Production |
| `PlayerInputReader.cs` | 110 | Runtime InputAction clone, self-heal, test hooks | Production (+test hooks) |
| `ThirdPersonCamera.cs` | 88 | Orbit camera, collision, cursor lock | Production |
| `Interactable.cs` | 80 | Base class: range/side/LOS eligibility, static registry | Production – **extend for story** |
| `PlayerInteractor.cs` | 39 | Picks nearest eligible interactable, E key | Production |
| `AirlockController.cs` | 278 | Airlock state machine, validation, water, lamps | Production |
| `AirlockDoor.cs` | 142 | Door motion + sweep safety | Production |
| `AirlockPanel.cs` | 57 | Door/flood panels with side rules | Production |
| `AirlockSuitStation.cs` | 32 | Suit switch | Production |
| `ConsoleInteractable.cs` | 22 | Test console toggling a light | Placeholder (reusable pattern) |
| `GameplayEvents.cs` | 16 | Static message event | Production – seed for event bus |
| `GameplayHUD.cs` | 77 | TMP text HUD (mode/env/airlock/prompt/hints/message) | Production (minimal) |
| `WaterEnvironment.cs` | 43 | Surface/environment queries | Production |
| `EnvironmentZone.cs` / `UnderwaterAtmosphereController.cs` | 114 / 175 | Zones, fog, skybox, volumes | Production |
| `TrailerCameraTour.cs` / `TourWaypoint.cs` | 449 / 29 | Cinematic tour | Production (inactive in gameplay) |
| `Phase1Tests.cs` | 451 | Dev-only regression runner (`#if UNITY_EDITOR`) | Test |
| `PlaytestRunner.cs` | 401 | Legacy dev runner | Test (legacy) |
| `Phase2Bench.cs` | 395 | Dev benchmark runner (Editor + player via `-oceanbench`) | Test (ships in builds, inert without flag) |
| `Editor/Phase2Build.cs` | 64 | Build helper | Editor |

No Mission/GameManager/Inventory/Oxygen/Save/Menu/Audio scripts exist.

## 5. Gameplay-scene object inventory (MCP)
- Roots: `OceanSecrets_EnvironmentRoot` (1,699 renderers, 738 colliders), `OceanSecrets_GameplayRoot` (44 renderers, **0 colliders**), `OceanSecrets_Markers` (11 groups), `OceanSecrets_Atmosphere`, `OceanSecrets_Zones` (6), `OceanSecrets_Lighting` (30 point lights), `OceanSecrets_CameraTour` (inactive), `OceanSecrets_GameplaySystems` (Player, Gameplay Camera, AirlockSuitStation, TestInteraction_MainConsole, GameplayHUD), `OceanSecrets_AirlockSystem` (controller, 5 panels, 4 lamps, water volume).
- 714 MeshColliders (161,829 tris), 0 LODGroups, 0 reflection probes, 0 particle systems, 0 AudioSources, 1 Canvas, **0 EventSystem**, 2 cameras (gameplay + inactive trailer), no lightmaps, fog ExponentialSquared, `Underwater_Skybox`.

## 6. Unused / duplicate / legacy (do not delete — flagged only)
- `Assets/Scenes/SampleScene.unity` (template, missing script), `TutorialInfo/`.
- `Scientist_Lab.fbx/Scientist_Diver.fbx` + `Scientist_*` prefabs + `Scientist_Diver_Animator` (pre-Survivalist characters).
- `Survivalist/` demo scene, HDRP prefab, StarterAssets, PlayerArmature, ~208 MB 2048 px textures.
- `Reef_LOD1_Library` (inactive) — unused LOD meshes (could feed future LODGroups).
- In-Assets backups: `Scenes/Backups/…BACKUP_before_Survivalist.unity`, `Prefabs/Gameplay/Backups/Player_OldVisuals_BACKUP.prefab`.
- `Assets/Settings/Phase2Variants/Archive/` (7 RP + 4 renderer measurement copies).
- `Scientist_TurnLeft/TurnRight` clips (states present, never triggered).

## 7. Assets suitable for future features

| Feature | Reusable asset |
|---|---|
| Research samples | `Sample_01..05` already placed at reef/cave/shipwreck/seabed/open-ocean (matching `*_SampleSpawn` markers) |
| Generator repair | `Generator_Broken` (active) + `Generator_Repaired_Visual` (inactive, 4 parts) at (-8, 0.5, 11) in generator room |
| Repair parts | `RepairPart_01..03` at industrial / shipwreck engine room / cave |
| Oxygen | 5 placed portable tanks + `OxygenRefill_ControlPanel`, `OxygenTank_Station_01` in station |
| Power / diagnostics | `PowerActivationConsole` (-6.9, 0.5, 3.3), `Panel_Electrical_Gen_01..04`, `Panel_Electrical_SE_01..03`, `Transformer_Electrical_01` |
| Lab / analyzer | `Terminal_Lab_Wall`, `Display_Lab_01/02`, `Specimen_Tank_01/02`, `Table_Lab_*`, `Control_Console_Main`, `WallScreen_Control_01..03` |
| Emergency lighting | `Fixture_Emergency_*` (8 meshes) + `Fixture_ExitSign_Emergency` (meshes only – no lights) |
| Hazards | `Shark_Hazard_Master`, 3 pressure-hazard groups |
| Cinematics | `TrailerCameraTour` + 11 waypoint groups + 39 look-at targets, Cinemachine 6.6, Timeline 6.6 |
| Navigation | `OceanSecrets_Markers` (11 groups), AI Navigation 2.0 package (not used yet) |
| Flashlight attach | Humanoid bones `hand_r` / `head` on both avatars |
