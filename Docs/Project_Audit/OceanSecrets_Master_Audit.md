# Ocean Secrets - Master Audit (read-only)

Audit date: 2026-11-12. Project: `C:\Users\hp\oceanSecrets` - Unity 6000.6.2f1, URP 17.6, New Input System (`activeInputHandler: 1`).
Auditor method: direct inspection of the CURRENT files (scene/prefab YAML, C# source, ProjectSettings, Blender/FBX folders) plus read-only Unity MCP queries (open scene, prefab/mesh statistics, controllers, importer settings, console). Nothing was modified, saved, moved or generated except this `Docs/Project_Audit` folder.

## 0. How to read this audit - evidence rules

| Label | Meaning |
|---|---|
| **MEASURED** | Read from a file or from a read-only Unity query in this audit. |
| **LOG EVIDENCE** | A test log already stored in the project (`Screenshots/Survivalist/*.txt`). Its timestamp is compared with the code timestamps (see below). |
| **INFERRED** | Reasoned from code/data, not observed running. |
| **UNKNOWN** | Could not be verified (MCP limit or risk of changing the project). |

Not done on purpose: no Play Mode run, no scene switching (Unity currently has `OceanSecrets_Gameplay.unity` open, clean, not playing - left untouched), no performance benchmark. Therefore **no FPS/RAM numbers appear in this audit**.

Test-log freshness (MEASURED file times):
- `Screenshots/Survivalist/airlock_test.txt` - 2026-11-11 19:50. Newer than every gameplay script (latest 19:38/19:39), the scene (19:36) and Player.prefab (19:39) -> it describes the CURRENT code. Its input was injected through the `PlayerInputReader.testOverride` hooks, not through a keyboard device.
- `Screenshots/Survivalist/playtest.txt` - 2026-11-10 16:44 and `clearance_test.txt` 2026-11-10 17:11. They describe the code BEFORE the 11-11 rewrite of PlayerController / airlock. Treat as historical.

## 1. Executive summary

Ocean Secrets is currently a **technical vertical slice**: a large, lit underwater research-station world (station, seabed, reef, cave, shipwreck, industrial zone) with a playable third-person controller, two Survivalist-based characters, a two-door flooding/draining airlock, suit switching and a Walk/Swim toggle. It is **not yet a game**: there is no objective, mission, oxygen, health, enemy, inventory, audio, menu, save/load or win/lose logic.

Key numbers (MEASURED):
- 10 `.unity` files (9 under Assets: 6 OceanSecrets scenes incl. 1 backup copy, SampleScene, pack demo; 1 backup outside Assets) - see section 2.
- 28 `.cs` files under Assets: 19 custom OceanSecrets scripts + 2 Unity template (TutorialInfo) + 7 from the Survivalist pack (StarterAssets). 18 prefabs, 4 Animator controllers (3 custom), 10 custom animation clips, 4 `.inputactions` files (1 used by gameplay).
- Gameplay scene: 1,105 GameObjects, 1,778 renderers (1,756 active), 877 unique meshes, 94 unique materials, **380,304 active triangles**, 714 MeshColliders (**161,829 collider triangles, none convex**), 32 lights (30 point + 1 directional + 1 disabled point), 1 realtime-shadow-casting light.
- Machine in use: Intel UHD 620, ~4 GB shared VRAM, 8 GB system RAM (SystemInfo).
- Build Settings contain only `Assets/Scenes/SampleScene.unity`; the playable game scene is NOT in the build list.

No CRITICAL defect (blocks play in the editor) was confirmed. Two HIGH items can become blocking: (a) Enter Play Mode Options disable domain reload (stale static/asset state - a real-input failure was observed during testing), (b) iGPU performance risk of the scene (unmeasured).

## 2. Scene audit (all 10 `.unity` files)

| # | Path | Purpose | GOs | Roots | Cameras | Lights | Notes |
|---|---|---|---|---|---|---|---|
| 1 | `Assets/OceanSecrets/Scenes/OceanSecrets_Gameplay.unity` | **The actual playable game** (only scene with Player.prefab). Copy of Showcase + player, camera, HUD, airlock. | 1,105 | 9 | Gameplay Camera (MainCamera, active); Trailer Camera (inside inactive tour root) | 32 | Modified 11-11 19:36. 1 inactive object (`OceanSecrets_CameraTour`). |
| 2 | `Assets/OceanSecrets/Scenes/OceanSecrets_Showcase.unity` | Cinematic auto-tour (Trailer Camera + 156 waypoints) of the full world. Not playable. | 1,076 | 7 | Trailer Camera | 31 | Last modified 11-09 18:48 (unchanged since). Independent file from Gameplay. |
| 3 | `Assets/OceanSecrets/Scenes/OceanSecrets_MainScene.unity` | Earlier environment scene (phase 6). Fewer colliders (16 mesh + 30 box vs 714 + 30). | 161 | 7 | 5 `Preview_*` cameras, all disabled | 20 | No player, no tour. Modified 11-09 18:23. |
| 4 | `Assets/OceanSecrets/Scenes/OceanSecrets_ImportTest.unity` | Empty import test. | 0 | 0 | - | - | 8 KB, effectively empty. |
| 5 | `Assets/OceanSecrets/Characters/TestScenes/Character_Test.unity` | Static lineup of the OLD characters. | 4 | 4 | Test Camera | 1 | Unchanged 11-10 14:58. |
| 6 | `Assets/OceanSecrets/Characters/TestScenes/Character_Animation_Test.unity` | OLD characters + `AnimationPreviewPanel` buttons for the 10 clips. | 6 | 4 | Test Camera | 1 | Uses `Scientist_*_Animated` (legacy), not Survivalist. |
| 7 | `Assets/OceanSecrets/Scenes/Backups/OceanSecrets_Gameplay_BACKUP_before_Survivalist.unity` | Backup copy (state before Survivalist/airlock work). | 1,086 | 8 | Gameplay + Trailer | 32 | Lives inside Assets (Unity imports it). |
| 8 | `Assets/Scenes/SampleScene.unity` | User's template scene. **Only scene in Build Settings.** | 3 | 3 | Main Camera | 1 | **Missing script** `Suimono.Core.Suimono_UnderwaterFog` on one object (script not in project). |
| 9 | `Assets/Survivalist/Survivalist.unity` | Asset-pack demo scene. | 15 | 5 | MainCamera | 1 | Uses deprecated Cinemachine components. Unused. |
| 10 | `Backups/Phase6D_before_water/OceanSecrets_MainScene_before_6D.unity` | Backup outside Assets (not imported). | 79 | 3 | - | - | Historic. |

`Survivalist_Final_Test.unity` does NOT exist.

### 2.1 Gameplay scene roots (MEASURED from YAML + Unity query)
1. `OceanSecrets_EnvironmentRoot` (8 groups: 01_Terrain_Seabed, 02_ResearchStation, 03_CoralReef, 04_Cave, 05_Shipwreck, 06_IndustrialZone, 07_MarineLife, 08_Collision) - 329,327 active triangles.
2. `OceanSecrets_GameplayRoot` - placeholder FBX instances: 5 research samples, 3 repair parts, 2 oxygen-tank groups, 1 shark (`Shark_Hazard_Master`), 1 pressure-hazard group (15 objects), generator broken/repaired visuals, `PowerActivationConsole`. **No scripts attached to any of them.**
3. `OceanSecrets_Markers` - 11 marker groups (player spawn, entrances, oxygen refill points, sample/repair spawns, mission start/completion points, shark patrol points, pressure hazards). Pure Transforms (data).
4. `OceanSecrets_Zones` - 6 `EnvironmentZone` trigger boxes (Ocean_Underwater, Station_Dry_Main/DivePrep/Electrical, Airlock, Vestibule_Flooded) on layer `Ignore Raycast`.
5. `OceanSecrets_Atmosphere` - Ocean_Sunlight, Volume_Underwater, Volume_DryInterior, Ocean_WaterSurface (y=30), AtmosphereController.
6. `OceanSecrets_Lighting` - Interior_Lights (11), Exterior_Lights (8), Cave_Lights (11 point lights).
7. `OceanSecrets_GameplaySystems` - `Player` (Player.prefab instance at the PlayerSpawn), `Gameplay Camera`, `AirlockSuitStation`, `TestInteraction_MainConsole`, `GameplayHUD` (Canvas + 6 TMP texts).
8. `OceanSecrets_AirlockSystem` - AirlockController, water volume, 5 AirlockPanel + 5 panel meshes + 4 lamps.
9. `OceanSecrets_CameraTour` (INACTIVE) - Trailer Camera, CameraPath, 156 TourWaypoints, 39 LookAtTargets.
Doors are inside the Station_Doors FBX instance: `Door_Airlock_Inner` and `Door_MainEntrance` carry `AirlockDoor`; `Door_Airlock_Outer` (middle partition door) stays open and unused.

### 2.2 Differences
- Showcase vs Gameplay: Gameplay = Showcase + roots 7 and 8, tour root deactivated, vestibule zone state/priority changed, two doors rotated to the closed pose. They are separate scene assets (copy-on-create); only FBX assets, materials and scripts are shared. Editing one does not affect the other.
- MainScene is an older, lighter environment scene (16 mesh colliders) - not suitable for gameplay.

## 3. Gameplay functionality (summary - details in `Gameplay_Functionality.md`)
Verified in Play Mode (log of 2026-11-11, hooks): airlock state machine and all door rules, flooding/draining (7 s each), suit switching and Walk/Swim separation, swimming/ascend/descend, G toggle with refusal when floor too far, seabed clearance (~1.5 m), walking underwater, return flow, three full cycles with 0 simultaneous-door frames, 0 trapped frames, 0 console errors.
NOT implemented: missions, collectibles logic, oxygen, health/damage, shark AI, hazards logic, inventory, pause/menu, save/load, audio, win/lose, jump, marine-life animation.

## 4. Characters
| Character | Source | FBX / prefab | Meshes | Tris | Bones | Avatar | Controller | Used in gameplay? |
|---|---|---|---|---|---|---|---|---|
| Original Scientist ("Lab") | `Characters/Scientist_Character.blend` | `Assets/OceanSecrets/Characters/Models/Scientist_Lab.fbx`; prefabs `Scientist_Lab`, `Scientist_Lab_Animated` | 10 | 27,119 | 52 | Scientist_LabAvatar (valid, human) | `Scientist_Lab_Animator` (on *_Animated only) | NO (legacy, used by Character_Animation_Test) |
| Original Diver | `Characters/Scientist_Diver.blend` (+ unused `Scientist_Realistic.blend`) | `Models/Scientist_Diver.fbx`; prefabs `Scientist_Diver`, `Scientist_Diver_Animated` | 11 | 26,507 | 52 | Scientist_DiverAvatar (valid, human) | `Scientist_Diver_Animator` | NO (legacy) |
| Survivalist Scientist | `Characters/Survivalist_Custom/Survivalist_Scientist.blend` (from pack mesh `SK_Military_Survivalist.fbx`) | `Characters/Survivalist/Models/Survivalist_Scientist.fbx`; prefab `Characters/Prefabs/Survivalist_Scientist.prefab` | 6 (Head, Arms, Uniform, LabCoat+skirt, Trousers, Shoes) | 14,780 | 61 | Survivalist_ScientistAvatar (valid, human; Hips=pelvis) | `Scientist_Lab_Animator` | **YES** (Player.prefab > Visual_Lab) |
| Survivalist Diver | `Survivalist_Diver.blend` | `.../Survivalist_Diver.fbx`; prefab `Survivalist_Diver.prefab` | 18 (suit, gloves, BCD, tank, regulator, hose, mask, fins...) | 19,355 | 61 | Survivalist_DiverAvatar (valid, human; Hips=pelvis) | `Survivalist_Diver_Animator` (walk + swim) | **YES** (Visual_Diver) |
| Pack character | `Assets/Survivalist/Basemesh/SK_Military_Survivalist.fbx`, prefabs `Survivalist (1..4)`, `FPS_Survivalist`, `PlayerArmature` | pack | 14 | 43,950 | 61 | valid, human | `StarterAssetsThirdPerson` (pack) | NO (pack demo only) |
Player.prefab total = 24 skinned meshes / 34,135 tris loaded, only one visual active at a time. Materials: Survivalist characters use flat-colour URP/Lit materials in `Characters/Survivalist/Materials` + the pack's `URP_Head1`, `URP_Eyes1`, `URP_Hands1_Skin1`. Clothing skinning: all vertices weighted (0 unweighted at export; attachment gaps constant across test poses per the earlier Blender checks - not re-run here).
Animations: 10 procedural FBX clips (`Assets/OceanSecrets/Animations/Imported`): Scientist Idle/Walk/Run/TurnLeft/TurnRight, Diver TreadWater/SwimForward/SwimFast/DiveDown/AscendUp (all Humanoid; loops except turns). They were authored on the OLD rig and retarget through Humanoid. Turn clips are never triggered by code.

## 5. Environment (MEASURED unless stated)
All environment FBX are in `Assets/OceanSecrets/Models/*` (Blender source: `OceanSecrets_Phase6A_UnityReady.blend`), instantiated in the scene as FBX prefab instances.
- Research station: Station_Exterior/Interior/Furniture/Machinery/LightFixtures/Doors; footprint ~38.8 m square; rooms: Hub, Control, Lab, Oxygen, Electrical, DivePrep, Generator, Storage, Airlock (z -14..-9.5), Vestibule (z -17.5..-14). Doors: Inner z=-9.5, middle (open) z=-14, main gate z=-17.5; hinge pivots, 3 m wide gap x -1.5..1.5.
- Seabed/Terrain: `Terrain_Ocean.fbx` (250x250 m) + `COL_Terrain_LowPoly.fbx` collision + `Seabed_SandAndPaths`, `Rocks_Natural`.
- Coral reef (north, ~(0,2.7,85)): 5 FBX (Corals, Bioluminescent, LOD1 library, RocksAndDecor, SeaweedKelpSeagrass).
- Cave (west, ~(-85,14,0)): Cave_Structure + Cave_Decorations; 11 cave point lights.
- Shipwreck (east, ~(85,-2,0)): Exterior/Interior/Debris.
- Industrial zone (south, ~(0,-1,-85)): Structure/Equipment.
- Marine life: `Marine_Life.fbx` static meshes (no animation). Shark: `Shark_Hazard_Master.fbx` static, 4 patrol markers, no AI.
- Collectibles/repair/oxygen: FBX placeholders + markers; no pickup logic.
- Water/fog: `Ocean_WaterSurface` plane at y=30 with `OceanSecrets_WaterSurface.shader`; underwater skybox shader; `UnderwaterAtmosphereController` switches fog/volume/skybox per camera by zone; fog ExponentialSquared 0.006 (dry baseline).
- Colliders: 714 MeshColliders (non-convex) + 30 BoxColliders + 6 triggers. `Terrain_Ocean` and `COL_Terrain_LowPoly` both have mesh colliders at nearly identical bounds (centre y~10.5-10.6) - probable duplicate collision.
- Inaccessible/unverified areas: cave, shipwreck, industrial, reef have collision but were never walked/swum by the player in any recorded test (UNKNOWN).

## 6. Scripts
See `Scripts_Architecture.md` (every script inventoried).

## 7. Input
See `Controls_And_Testing.md`. Only one input asset is used by gameplay (`Assets/OceanSecrets/Settings/OceanSecrets_Gameplay.inputactions`, map `Gameplay`). The Unity default `Assets/InputSystem_Actions.inputactions` is registered as the project-wide actions asset (`EditorBuildSettings` key `com.unity.input.settings.actions`) and is unused by game code.

## 8. Unity configuration (MEASURED)
- Unity 6000.6.2f1; Windows64 build target; Linear colour space; `activeInputHandler: 1` (New Input System only); API compatibility 6.
- Render pipeline: URP 17.6 (`PC_RPAsset` for quality "PC", `Mobile_RPAsset` for "Mobile"; current level PC). PC asset: render scale 1, HDR on, MSAA setting 1 (=disabled/1x), main-light shadows 2048 px, shadow distance 50, 4 cascades, soft shadows on, additional lights per-pixel (limit 4/object), SRP Batcher on, **GPU Resident Drawer on**, depth + opaque texture ON, light layers on.
- Physics: gravity -9.81, fixed timestep 0.02, auto-sync transforms off, default solver iterations 6. Layer collision matrix: default except layer index 8 (collides with nothing) and layer index 16 (disabled for all) - names not resolved, probably leftovers of the removed Suimono asset; no custom player/environment layers exist.
- Tags: none custom. Layers: Default, TransparentFX, Ignore Raycast, Water, UI, `Suimono_Water`, `Suimono_Depth`, `Suimono_Screen` (leftovers of a removed Suimono asset). Player.prefab is Untagged, layer Default.
- **Enter Play Mode Options enabled (`m_EnterPlayModeOptions: 3` = domain reload OFF, scene reload OFF).** Static state persists between plays.
- Build Settings: 1 scene (`SampleScene`). Packages: URP 17.6, Input System 1.20, Cinemachine 6.6 (only used by the pack demo), Timeline 6.6, uGUI 2.6 (TMP), ProBuilder 6.1.2, AI Navigation 2.0.14 (unused), Visual Scripting (unused), Unity AI Assistant (editor tooling), Test Framework (no tests present).
- Console (MCP): 0 errors; 3 warnings (editor account/MCP signature warnings, unrelated to the game).

## 9. Performance & 8 GB laptop assessment
MEASURED load (Gameplay scene): 380k active triangles, 1,776 shadow-casting renderers, 94 materials, 877 meshes, 32 lights (30 point realtime, additional lights per-pixel), 4-cascade 2048 shadow map, opaque+depth textures, 161k non-convex collider triangles. Hardware: Intel UHD 620 (4 GB shared) / 8 GB RAM.
INFERRED risk: HIGH for sustained 60 FPS on this iGPU at "PC" quality; the "Mobile" asset (render scale 0.8, 1 cascade, no soft shadows) is the likely fallback. GPU Resident Drawer + SRP Batcher mitigate draw calls but not fill-rate/shadow cost. No frame-time was measured (UNKNOWN).
Textures: environment 46 files / 13 MB (good); pack textures 208 MB of 2048-px PNG (62 files) are mostly unused - editor import time/disk, and RAM only if referenced. Characters: 14.8k + 19.4k tris (light).
Colliders: 714 mesh colliders cook at load; moving doors are non-convex MeshColliders rotating without Rigidbody (physics rebuild per frame while moving - small).
Scripts: per-frame SphereCasts (2) + Raycast in swim mode, `Interactable.Active` linear scan, `AirlockController.Update` per frame - negligible.

## 10. Bugs / technical debt
See `Bugs_And_Risks.md`. Highlights: remote interaction through walls (suit panel and flood panel reachable from adjacent rooms), domain-reload-off hazards, Build Settings, SampleScene missing script, duplicate terrain colliders, dead EnvironmentZone tag triggers, legacy characters/pack content, runtime test hooks in shipping classes.

## 11. Completion estimate (SUBJECTIVE, not measured)
Criteria: % of what a releasable v1 of this concept would need in that area (existence + correctness + polish + tests).

| Area | % | Reason |
|---|---|---|
| Environment | 85 | All zones modelled, lit, collidable; no dressing/interactive props, unverified collision walk-through in remote zones. |
| Characters | 70 | Two usable humanoids; flat-colour clothing, no facial/animation polish; legacy duplicates remain. |
| Animation | 50 | 10 clips + 3 controllers; no jump/turn use/transitions beyond blends; procedural quality. |
| Player movement | 75 | Walk/run/swim/ascend/descend/toggle/clearance verified; no jump, no surface exit. |
| Camera | 60 | Orbit + collision implemented; mouse-look/collision not verified; no underwater/airlock camera tuning. |
| Airlock | 85 | Full state machine + visuals verified over 3 cycles; remote-use bug, no audio, water visual not seen in-engine. |
| Interactions | 40 | Generic system + 7 panels; only one test console; no pickups. |
| Missions | 5 | Markers only. |
| AI | 3 | Shark mesh + patrol markers only. |
| UI | 25 | Functional HUD; no menu/pause/settings. |
| Audio | 0 | No audio assets. |
| Optimization | 20 | Nothing measured or tuned. |
| Testing | 35 | Strong automated airlock test; no unit tests; hook-based input. |
| **Overall playable game** | **~32** | Strong foundation, missing the entire game loop. |

## 12. Roadmap
See `Development_Roadmap.md`.

## 13. Documentation
Reports: this file, `Project_Structure.md`, `Gameplay_Functionality.md`, `Scripts_Architecture.md`, `Bugs_And_Risks.md`, `Development_Roadmap.md`, `Controls_And_Testing.md`, `Feature_Matrix.csv`.
