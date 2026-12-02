# OCEAN SECRETS — PROJECT HANDOVER

Written: 2026-11-09 (end of Phase 6C Step 2). Every fact below was checked against the real project files, the open Blender file or the running Unity Editor (through Unity MCP) while writing this document. Items that were **not** verified are marked **(NOT VERIFIED)**.

---

## 1. Project overview and game objectives

**Ocean Secrets** is a 3D underwater adventure/simulation game made with Unity and C# (university project, Game Programming Using C#, 2026). Team (from the PDF): Alishba Murtaza (0058), Rehan Asghar (0047), Warda Zahid (0048), Tabish Ahmad (0036). The owner of this machine/project is a complete Blender beginner, so explain technical steps simply.

Source of requirements: `C:\Users\hp\Downloads\Ocean_Secrets_Complete_Guide.pdf` (19 pages, "Complete Development Guide"). Core requirements taken from it:

- 3D environment: fully modelled underwater research station + open ocean.
- Walking on the floor + fluid 3D swimming; a trigger zone switches walk ↔ swim.
- Oxygen: 100 units, -5/sec underwater, refill at oxygen tanks; at 0 it drains health 5/sec; slider flashes red under 20.
- Health: 100; hazards (sharks 10/hit, pressure zones 5/sec, zero oxygen 5/sec); `OnPlayerDeath` event.
- 5 research samples (press E to collect, "Samples: X / 5").
- 3 machine/repair parts + one broken generator to repair (2-second repair, then green state).
- 4 levels: Level 1 Research Station (activate power), Level 2 Ocean Exploration (5 samples), Level 3 Machine Repair (3 parts, repair the generator), Final Mission Station Rescue.
- HUD (health, oxygen, score, mission checklist, interaction prompt), sound (ambient, oxygen alarm), Victory and Game Over screens.
- Unity setup: third-person camera, blue-green fog (~0.04), dim blue ambient light, low-angle directional light.
- The PDF names Unity 2022/2023; the actual project uses **Unity 6000.6.2f1** (see section 5).

Important: C# gameplay scripts are **not** part of the Blender/FBX work. None have been written yet.

---

## 2. Completed Blender phases (all in `C:\Users\hp\oceanSecrets\`)

Blender version: **5.2.3 LTS**, units = metres, 1 Blender unit = 1 m. Master collection: `OceanSecrets_Environment`.

| Phase | Result | Blender file |
|---|---|---|
| 1 – Terrain | 250 × 250 m seabed (`Ocean_Terrain`, 15,876 vertices, 31,250 tris), 272 rocks/cliffs/stones, sand paths, 5 zones (station centre, reef N, shipwreck E, cave W, industrial S), zone markers, preview lighting | `OceanSecrets_Environment.blend` (+ `_Phase1_BACKUP`) |
| 2 – Research station | ~38.8 m foundation (35 m footprint), 10 rooms (vestibule, airlock, hub, control room, lab, generator room, storage, oxygen area, dive-prep, electrical), 8 separate hinged doors (open by default), exterior (pillars, roof, antennas, sign "OCEAN SECRETS"), furniture, machinery, `Generator_Broken`, `PowerActivationConsole`, `OxygenTank_Station_01`, lights, 6 markers. Interior verified walkable by script (0.3 m radius) | `OceanSecrets_Phase2_ResearchStation.blend` (+ `_BACKUP`) |
| 3 – Coral reef | 5 coral types + anemones (reusable procedural meshes with LOD1 versions), seaweed, kelp, seagrass, glowing plants, reef rocks/arches, 7 marine-life models, decorations, sand paths. Reef centre ≈ (0, 76) | `OceanSecrets_Phase3_CoralReef.blend` (+ `_BACKUP`) |
| 4 – Exploration zones | Hollow underwater cave at **(-80, 26)** (not at the zone marker (-85, 0)), 36 m shipwreck (root `Shipwreck_Root` at (88, 0, -4.2)), industrial repair zone around (0, -90), 3 sand routes, markers | `OceanSecrets_Phase4_ExplorationZones.blend` (+ `_BACKUP_before_Phase5`) |
| 5 – Gameplay assets | 5 research samples, 3 repair parts, `OxygenTank_Portable_Master` + 5 instances, `Shark_Hazard_Master` (8 child parts), 3 pressure-hazard sets, 4 shark patrol + 5 oxygen refill + mission markers, `Generator_Repaired_Visual` (hidden) | `OceanSecrets_Phase5_GameplayAssets.blend` |
| 6A – Unity preparation | Box-projected UVs on 406 meshes (1 UV unit = 2 m); 35 procedural materials baked to PNG; 15 meshes with zero-area faces fixed (given real thickness); `Shell_Scallop_01` normals fixed; `Cliff_137` lowered (z 12.07 → 6.75) to clear the cave; `COL_Terrain_LowPoly` (7,938 tris) collision proxy created; collision + material manifests | `OceanSecrets_Phase6A_UnityReady.blend` — **latest Blender file** |
| 6B – FBX export | 38 FBX files, 35 textures, manifests, README | `UnityExport\` |

Blender scene totals (Phase 6A): 1,744 mesh objects (1,743 exported + a hidden default Cube), 50 empties, 75 Blender lights, 5 cameras, 74 materials, ≈346k visible triangles. Phase 6A reports: `Phase6A_Reports\`.

Rule of thumb: older Blender files are history/backups. **Never overwrite them.**

---

## 3. Completed Unity integration steps

1. **Connection verified** through Unity MCP (project `oceanSecrets`, Unity 6000.6.2f1).
2. **Folders created** under `Assets\OceanSecrets\` (Gameplay, Collision, Editor, Manifests, Models\<area>).
3. **Test import** (terrain + `Station_Exterior`) in `OceanSecrets_ImportTest.unity`. Found that Unity imports Blender FBX content rotated 180° about Y (section 8).
4. **URP activated**: `Assets/Settings/PC_RPAsset` assigned in Graphics and Quality (before this the project was on the Built-in pipeline).
5. **74 URP/Lit materials created** from `unity_material_manifest.json` and all 38 FBX importers remapped to them.
6. **`OceanSecrets_MainScene`** built and saved: environment root, gameplay root, 50 markers. All 1,743 mesh objects were compared with Blender world bounds: max difference 0.1 mm, 0 objects over 1 cm.
7. Console after import: 0 errors, 6 warnings (section 11).

---

## 4. Exact paths of important files

**Project root (Unity project AND Blender files):** `C:\Users\hp\oceanSecrets`

| What | Path |
|---|---|
| Latest Blender file | `C:\Users\hp\oceanSecrets\OceanSecrets_Phase6A_UnityReady.blend` |
| Earlier Blender files | `OceanSecrets_Phase5_GameplayAssets.blend`, `..._Phase4_ExplorationZones.blend`, `..._Phase3_CoralReef.blend`, `..._Phase2_ResearchStation.blend`, `OceanSecrets_Environment.blend` (+ `.blend1` auto-backups and `_BACKUP` copies) |
| FBX export package | `C:\Users\hp\oceanSecrets\UnityExport\` (README.md, 38 FBX, `Textures\`, `Manifests\`) |
| Export manifests | `UnityExport\Manifests\` – `export_report.json`, `export_settings.json`, `placement_manifest.json` (1,743 objects), `marker_manifest.json` (50), `gameplay_prefab_manifest.json`, `unity_material_manifest.json` (74), `collision_manifest.json` |
| Copies used by Unity | `Assets\OceanSecrets\Manifests\` (same JSON files + `README_UnityExport.md` + `blender_world_bounds_unity_axes.json`, used for verification) |
| Baked textures (source) | `C:\Users\hp\oceanSecrets\Textures\OceanSecrets_Phase6A\` (35 PNG) |
| Phase 6A reports | `C:\Users\hp\oceanSecrets\Phase6A_Reports\` (collision + material manifest) |
| Unity assets | `C:\Users\hp\oceanSecrets\Assets\OceanSecrets\` – `Models\{Environment,ResearchStation,CoralReef,Cave,Shipwreck,IndustrialZone,MarineLife}`, `Gameplay` (15 FBX), `Collision` (1 FBX), `Materials` (74 `.mat`), `Textures` (35 PNG), `Scenes`, `Manifests`; empty so far: `Animations`, `Audio`, `Editor`, `Fonts`, `Prefabs`, `Scripts`, `UI`, `Models\Player`, `Models\Creatures`, `Models\Props`, `Models\Station` |
| Main scene | `Assets/OceanSecrets/Scenes/OceanSecrets_MainScene.unity` |
| Test scene | `Assets/OceanSecrets/Scenes/OceanSecrets_ImportTest.unity` |
| Default scene (user's, unsaved edits) | `Assets/Scenes/SampleScene.unity` |
| URP assets | `Assets/Settings/PC_RPAsset.asset`, `Mobile_RPAsset.asset` |
| Settings backup (before URP) | `C:\Users\hp\oceanSecrets\Backups\Phase6C_before_URP\` (GraphicsSettings, QualitySettings, ProjectSettings, EditorBuildSettings) |
| Older loose backups in the root | `manifest.json.bak`, `QualitySettings.asset.bak`, `SampleScene.unity.bak` (not made by Claude in this work – leave alone) |
| Project document (PDF) | `C:\Users\hp\Downloads\Ocean_Secrets_Complete_Guide.pdf` |
| This handover | `C:\Users\hp\oceanSecrets\OCEAN_SECRETS_HANDOVER.md` |

There is **no git repository** in the project folder (verified). Consider creating one (the PDF recommends it) — only with the owner's approval.

---

## 5. Unity version and render pipeline (verified live)

- Unity **6000.6.2f1**, project name `oceanSecrets`.
- Render pipeline: **Universal Render Pipeline** (`UniversalRenderPipelineAsset`). Graphics default = `PC_RPAsset`; Quality level "PC" → `PC_RPAsset`; level "Mobile" → `Mobile_RPAsset`. Current quality level: PC. Color space: Linear.
- Installed packages of interest (`Packages/manifest.json`): `com.unity.render-pipelines.universal 17.6.0`, `com.unity.inputsystem 1.20.0`, `com.unity.cinemachine 6.6.0`, `com.unity.ai.navigation 2.0.14`, `com.unity.probuilder 6.1.2`, `com.unity.timeline 6.6.0`, `com.unity.ugui 2.6.0`, `com.unity.ai.assistant 2.21.0-pre.2` (this is what provides Unity MCP).
- All Ocean Secrets materials use `Universal Render Pipeline/Lit`.

---

## 6. MCP connection details

**Blender MCP** (Claude Desktop "desktop" connector named `Blender`)
- Blender 5.2.3 LTS must be running with the MCP add-on enabled (add-on file: `C:\Users\hp\AppData\Roaming\Blender Foundation\Blender\5.2\extensions\user_default\mcp\mcp_to_blender_server.py`).
- Main tool: `execute_blender_code` (Python with `bpy`; set a dict called `result` to return data). Others: `get_objects_summary`, `get_screenshot_of_window_as_image`, `render_viewport_to_path`, object/datablock inspection tools.
- Gotchas learned: `result` must be a dict; very long stdout can exceed the output limit (redirect FBX logs); objects hidden in the viewport do not have an updated `matrix_world` and cannot be selected (compute world matrices from `matrix_basis`/parents, or unhide temporarily and restore); Eevee renders time out with many shadow-casting lights (use low samples).

**Unity MCP** (user stdio server named `unity-mcp`)
- Needs the Unity Editor open on `C:\Users\hp\oceanSecrets` with the `com.unity.ai.assistant` package. Relay program: `C:\Users\hp\.unity\relay\relay_win.exe` (exists). At first the server showed "connected" with **0 tools** until the Editor bridge was ready; the tools then appeared as deferred tools (load them with ToolSearch).
- Tools available: `Unity_RunCommand` (compile and run C# – class must be `internal class CommandScript : IRunCommand` with `Execute(ExecutionResult result)`; use `result.RegisterObjectCreation/Modification`, `result.DestroyObject`, `result.Log`), `Unity_GetConsoleLogs`, `Unity_SceneView_CaptureMultiAngleSceneView`, `Unity_SceneView_Capture2DScene`, `Unity_Camera_Capture`, `Unity_AssetGeneration_GenerateAsset`, `Unity_AssetGeneration_GetModels`.
- Gotchas learned: the code is wrapped in a namespace `Unity.AI.Assistant...`, so write `UnityEngine.Mesh` (plain `Mesh` clashes); `System.Text.RegularExpressions` and `JsonUtility` on these manifests did not work – parse text manually or embed data; `RunCommand` runs `AssetDatabase.Refresh`; Unity logs a harmless warning "Failed to collect Windows signature..." for the MCP relay on every connection.
- Check connection with the connector status tool: `unity-mcp` must show tools (tool_count > 0).

---

## 7. Current Unity scene hierarchy and asset structure (verified live)

Open in the Editor: `SampleScene` (dirty, user's unsaved edits – see section 14) and **`OceanSecrets_MainScene`** (clean, saved, active).

```
OceanSecrets_MainScene
├─ OceanSecrets_EnvironmentRoot   (rotation 0,180,0)   1,699 meshes
│  ├─ 01_Terrain_Seabed     Terrain_Ocean, Seabed_SandAndPaths(19), Rocks_Natural(272)
│  ├─ 02_ResearchStation    Station_Exterior(53), _Interior(30), _Doors(8), _Furniture(59), _Machinery(15), _LightFixtures(10)
│  ├─ 03_CoralReef          Reef_Corals(303), Reef_SeaweedKelpSeagrass(189), Reef_Bioluminescent(36), Reef_RocksAndDecor(213), Reef_LOD1_Library(16, INACTIVE)
│  ├─ 04_Cave               Cave_Structure(33), Cave_Decorations(214)
│  ├─ 05_Shipwreck          Shipwreck_Exterior(11), _Interior(6), _Debris(84)
│  ├─ 06_IndustrialZone     Industrial_Structure(5), Industrial_Equipment(42)
│  ├─ 07_MarineLife         Marine_Life(79)
│  └─ 08_Collision          COL_Terrain_LowPoly (renderer disabled, NO collider yet)
├─ OceanSecrets_GameplayRoot      (rotation 0,180,0)   44 meshes
│  ├─ 01_ResearchSamples    Sample_01 … Sample_05
│  ├─ 02_RepairParts        RepairPart_01 … RepairPart_03
│  ├─ 03_OxygenTanks        OxygenTank_Portable_Master, OxygenTank_Portable_Instances(5)
│  ├─ 04_SharkHazard        Shark_Hazard_Master (8 child parts)
│  ├─ 05_PressureHazards    PressureHazard_Assets (15 parts)
│  ├─ 06_GeneratorStates    Generator_Broken (active), Generator_Repaired_Visual (INACTIVE, 4 parts)
│  └─ 07_StationInteractive PowerActivationConsole
└─ OceanSecrets_Markers           (rotation 0,0,0)     50 empty markers in 11 groups
```

Totals in the scene: 1,743 mesh objects, 872 unique meshes, 357,431 triangles including instances (248,265 unique), 74 materials, 0 colliders, 0 scripts, no camera and no lights of its own.

---

## 8. THE 180-DEGREE ENVIRONMENT ROTATION CORRECTION (critical)

- The FBX files were exported with Blender axes forward = -Z, up = Y, `bake_space_transform` on. Unity imports them so that Blender position (x, y, z) appears at **(-x, z, -y)** instead of the (x, z, y) used in the manifests. That is exactly a 180° turn about the vertical (Y) axis (not a mirror, text stays readable).
- **Fix:** every imported FBX root lives under a parent rotated **(0, 180, 0)** — `OceanSecrets_EnvironmentRoot` (environment) and `OceanSecrets_GameplayRoot` (gameplay). Children keep identity transforms. **Apply the 180° once only; never rotate a child as well.**
- **Markers** are outside the rotated parents (`OceanSecrets_Markers`, identity) and use the manifest Unity world coordinates (x, z, y).
- **Do not trust the manifest Euler/quaternion rotations for placing objects.** For objects that have their own rotation, the manifest rotation differs by 180° about the object's local Y while the geometry is in the right place. Verify against geometry (renderer bounds), not Euler values. The file `Assets/OceanSecrets/Manifests/blender_world_bounds_unity_axes.json` holds world bounds of all 1,743 objects (mapped to Unity axes) for this check.
- **Single-object gameplay FBX lose their root transform on import** (Unity ignores it). The 12 affected files (Sample_01–05, RepairPart_01–03, OxygenTank_Portable_Master, Shark_Hazard_Master, Generator_Broken, PowerActivationConsole) were placed by hand: local position = (-X, Y, -Z) of the manifest Unity position under the rotated parent, local rotation = (-qx, qy, -qz, qw). Result verified: max error 0.1 mm. The two master assets are intentionally at their Blender staging spots outside the map (x = 140).
- Result: all 38 FBX instances reproduce the Blender layout (max bounds difference 0.1 mm).

---

## 9. Export package contents

**38 FBX files** (all in `UnityExport\<folder>\`, copied to `Assets\OceanSecrets\`):

- Environment (3): `Terrain_Ocean`, `Seabed_SandAndPaths`, `Rocks_Natural`
- ResearchStation (6): `Station_Exterior`, `Station_Interior`, `Station_Doors`, `Station_Furniture`, `Station_Machinery`, `Station_LightFixtures`
- CoralReef (5): `Reef_Corals`, `Reef_SeaweedKelpSeagrass`, `Reef_Bioluminescent`, `Reef_RocksAndDecor`, `Reef_LOD1_Library`
- Cave (2): `Cave_Structure`, `Cave_Decorations`
- Shipwreck (3): `Shipwreck_Exterior`, `Shipwreck_Interior`, `Shipwreck_Debris`
- IndustrialZone (2): `Industrial_Structure`, `Industrial_Equipment`
- MarineLife (1): `Marine_Life`
- GameplayAssets (15): `Sample_01`–`Sample_05`, `RepairPart_01`–`RepairPart_03`, `OxygenTank_Portable_Master`, `OxygenTank_Portable_Instances`, `Shark_Hazard_Master`, `Generator_Broken`, `Generator_Repaired_Visual`, `PowerActivationConsole`, `PressureHazard_Assets`
- Collision (1): `COL_Terrain_LowPoly`

FBX settings (`export_settings.json`): binary FBX 7.4, mesh objects only, selection export, scale 1.0 + `FBX_SCALE_ALL`, forward -Z, up Y, `bake_space_transform` true, smoothing by face, no cameras/lights/empties/animation, `path_mode STRIP` (texture file names only), custom properties only for gameplay files.

**35 textures:** 34 tiling base-colour maps (512×512, seamless, 1 UV unit = 2 m) + `Terrain_Seabed_BaseColor_2048.png` (2048×2048, uses the terrain's own 0–1 UV over 250 m). Only base colour was baked; metallic/smoothness/emission are numeric values in the material manifest.

**74 materials** (`Assets/OceanSecrets/Materials/*.mat`, URP/Lit): 35 with a base-map texture, 16 emissive, 2 transparent (`Reinforced_Glass`, `Specimen_Liquid`), many with Render Face = Both (manifest flag `double_sided_recommended`).

**50 markers** (in `OceanSecrets_Markers`, grouped): zone (10), entrance_exit (5), oxygen (8: `OxygenRefill_01–05`, `OxygenRefill_Station`, `Cave_OxygenTankSpawn`, `Industrial_OxygenTankSpawn`), repair_part_spawn (3), sample_spawn (5), mission (6: `Mission01_PowerConsole`, `Mission02_Start`, `Mission02_Completion`, `Mission03_Generator`, `MissionFinal_Start`, `MissionFinal_Completion`), shark_patrol (4), pressure_hazard (3), hazard (1), player_spawn (1: `PlayerSpawn_Station` at (0, 0.5, -7.5)), other (4: `Cave_CentralChamber_Marker`, `Generator_Repaired_Visual`, `Shipwreck_CargoArea_Marker`, `Shipwreck_Root`). Note: the marker `Generator_Repaired_Visual` is only an empty position marker; the visual model of the same name is the inactive FBX instance.

---

## 10. Gameplay assets and their status

| Asset | Status |
|---|---|
| `Sample_01–05` (coral specimen, deep-sea mineral, biological specimen, ancient artifact, data capsule) | Models placed in MainScene at their spawn positions (reef, cave hidden chamber, ship bridge, open seabed, open ocean). No pickup logic. Pickup colliders not added. |
| `RepairPart_01–03` (power core, regulator, circuit module) | Placed (industrial platform, ship engine room, cave cavern). No logic. |
| `OxygenTank_Portable_Master` + 5 instances, 5 `OxygenRefill_0X` markers | Models + markers only. Station tank `OxygenTank_Station_01` is inside `Station_Machinery`. |
| `Shark_Hazard_Master` (8 child parts, ≈4 m with tail) + 4 patrol markers | Model only, not rigged, no AI. Master sits off-map at staging. |
| 3 pressure hazards (`PressureHazard_Assets` + 3 markers) | Visuals (buoy, damaged pipe, 3 signs each); no trigger/damage. |
| `Generator_Broken` (active) / `Generator_Repaired_Visual` (inactive, same size/position) | Models done; no repair logic; repaired visual must stay inactive until a repair script enables it. |
| `PowerActivationConsole` | Model only. |
| Human player, scuba equipment, animations | **Do not exist** (audit confirmed: no character, rig or animation in Blender or Unity; `Models\Player` and `Animations\Player` are empty). |

---

## 11. Known problems and unfinished features

**Not built yet**
- No player character, no scuba gear, no rig, no idle/walk/swim animations.
- No C# scripts of any kind (movement, oxygen, health, samples, repair, missions, HUD, audio, victory/game over).
- No colliders anywhere in the scene; `COL_Terrain_LowPoly` has no MeshCollider yet (renderer is disabled).
- `OceanSecrets_MainScene` has no camera, no lights, no volume/fog; it currently borrows SampleScene's camera and light while both scenes are open. No water volume/tag, no underwater look.
- No prefabs (`Assets/OceanSecrets/Prefabs` empty), no audio, no UI, nothing in `Build Settings` (not checked/changed).
- Shark has no rig/AI; pressure zones have no triggers; Level/mission scenes not created.

**Known quality issues**
- Textures are baked base colour only (512 px tiling, box-projected UVs): no normal maps, no lightmap UVs, tiling repeats; some looks differ slightly from the Blender procedural originals.
- Blender lights and cameras were not exported; Unity lighting still has to be built.
- 53 objects have names with a `.001`-style suffix from earlier phases (for example `Seagrass_03_007.001`).
- Many modular station meshes (walls, floors, ceilings, cladding) have their origin at world (0,0,0).
- Cave route from the station is steep in one section (up to ≈45° grade); the cave entrance is 4–5 m above the slope; the cave is ~26 m from its zone marker.
- Phase 1 sand paths look flat/pale; hundreds of linked rocks/plants have non-uniform instance scales.
- Scene size: ≈357k triangles, 1,743 mesh objects (performance on the 8 GB laptop **NOT VERIFIED** in Unity; static batching/occlusion not set).
- Unity console (verified): 0 errors, 6 warnings — 2 MCP-relay signature warnings (harmless), 4 "inconsistent LOD naming (_LOD1 found but no _LOD0)" for `Reef_LOD1_Library` and `Shipwreck_Debris` (objects whose names contain `_LOD1`; no LOD groups are wanted, safe to ignore or rename later).
- The duplicate-name marker `Generator_Repaired_Visual` (empty) vs the model of the same name can confuse `GameObject.Find`.

---

## 12. SUIMONO Water System 2 — MISSING

- At the start of this work the folder `Assets/SUIMONO - WATER SYSTEM 2` existed on disk (≈844 files, 115 MB, with demo scenes, shaders and `Water`/`Suimono_*` layers still present in `TagManager`).
- On 2026-11-09, when the full import was verified, the folder was **gone** (`Test-Path` = False, Unity `AssetDatabase` could not find it). **Claude did not delete it**; the only operations performed by Claude were copying files into `Assets\OceanSecrets`, creating materials and changing the render pipeline assets. Cause is unknown (user removal or Unity/package action) — **(NOT VERIFIED who/what removed it)**.
- Consequences: no water asset is available; the earlier SUIMONO URP-compatibility question is moot. Layers/tags (`Water`, `Suimono_Water`, `Suimono_Depth`, `Suimono_Screen`) may still exist in `ProjectSettings/TagManager.asset`.
- Do **not** re-import or restore it without the owner deciding (it may not support Unity 6/URP). Underwater look should be planned with built-in URP features first (fog, Volume, caustics decal/light cookie) and a simple water volume trigger.

---

## 13. Next planned phase

Owner-defined next work: **underwater water effects, dry research lab, airlock, lighting and colliders.** Suggested order (suggestion, not yet agreed):

1. **Safety first** — back up `OceanSecrets_MainScene.unity`; do all new work in a new scene copy or a new scene; never touch `SampleScene` without asking.
2. **Colliders** — use `collision_manifest.json`: `COL_Terrain_LowPoly` MeshCollider, station walls/floors Mesh/Box, cave/ship hull MeshCollider, pickups Sphere triggers, hazards triggers, vegetation/decor none. Keep door openings clear (doors are open by default).
3. **Lighting** — add a Directional Light (low angle), URP Volume with blue-green fog (PDF density ≈0.04), dim blue ambient; rebuild interior/cave/wreck lights from the Blender light positions (Blender lights were not exported); use the emissive materials for glowing items.
4. **Water volume + underwater effects** — a trigger volume covering the ocean (tag `Water`), underwater post-processing/fog switch, optional caustics/particles (keep cheap for 8 GB RAM).
5. **Dry research lab / station interior** — the station interior must be an air-filled (dry) space: no underwater fog/volume inside, walking surface, interior lighting; decide how water is excluded (water volume with cut-outs or separate volume per room).
6. **Airlock** — the airlock (vestibule + chamber with `Door_MainEntrance`, `Door_Airlock_Outer`, `Door_Airlock_Inner`) as the transition zone between dry interior and underwater; doors currently open and have no animation/script.
7. Then (later phases): human player + diving gear (Mixamo / asset store / Blender), Animator, movement and walk↔swim switching, oxygen/health, samples, repair, missions, HUD, audio, victory/game over.

---

## 14. Safety rules for preserving the project

1. **Never overwrite** older Blender files, `OceanSecrets_Phase6A_UnityReady.blend`, or anything in `UnityExport` (the source of truth for the export). Work on copies (`..._Phase7...`), keep backups.
2. **`SampleScene` has unsaved changes that belong to the owner** (it showed unsaved changes before Claude's first edit). Do **not** save, discard, close without saving, or overwrite it without asking. Do all new scene work in other scenes.
3. Do not delete or rename existing objects/assets; keep object names exactly (scripts and manifests rely on them).
4. Back up `ProjectSettings` before changing Graphics/Quality/Player settings (done once in `Backups\Phase6C_before_URP`).
5. Keep the 180° correction in the parents only (section 8); never apply it twice.
6. Do not modify third-party assets; do not re-import SUIMONO without asking.
7. Ask before: deleting anything, changing render pipeline/project settings, enabling/disabling packages, saving a scene that Claude did not create, or large imports.
8. Report honestly: say "NOT TESTED/NOT VERIFIED" for anything not actually checked in Unity/Blender. Don't claim gameplay works from models alone.
9. Keep gameplay objects separate from static environment; keep `Generator_Repaired_Visual` inactive until repaired.
10. Work in small, verified steps, check the Unity Console after each batch, and save only scenes you created.

---

## 15. How to continue in a NEW Claude conversation

1. Open **Unity** with the project `C:\Users\hp\oceanSecrets` and **Blender** (file `OceanSecrets_Phase6A_UnityReady.blend`) before starting, so both MCP connections are live.
2. Start the new conversation (in the Claude Desktop Code tab, working folder `C:\Users\hp\oceanSecrets`) and paste:

```
Read C:\Users\hp\oceanSecrets\OCEAN_SECRETS_HANDOVER.md fully before doing anything.
Then: (1) check the connector status — Blender MCP and unity-mcp must both be connected with tools available
(load Unity tools with ToolSearch "unity"); (2) through Unity MCP confirm project name oceanSecrets,
Unity 6000.6.2f1, URP active, and that OceanSecrets_MainScene exists; (3) report what you see and WAIT for my instruction.
Rules: do not modify, save, or discard SampleScene (it has my unsaved changes); do not overwrite any existing Blender
file or the UnityExport folder; do not delete anything; back up before changing project settings; work in a new scene
copy; verify every step and report honestly. I am a Blender/Unity beginner — explain simply.
Task: <describe the next phase here, e.g. "Start the next planned phase from section 13 of the handover, step 1 and 2 only.">
```

3. In the new conversation Claude should: read this file, list `C:\Users\hp\oceanSecrets`, verify the Unity scene hierarchy (section 7) with a read-only `Unity_RunCommand`, and only then act.
4. If `unity-mcp` shows 0 tools: make sure the Editor is open on this project and the `com.unity.ai.assistant` package is installed, wait for the Editor to finish compiling, then restart the Claude session.
5. If this document and the real files disagree, **trust the real files** and tell the owner.
