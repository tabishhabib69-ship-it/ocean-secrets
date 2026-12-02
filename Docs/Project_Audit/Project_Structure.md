# Project Structure (generated read-only audit)

Generated: 2026-11-12 18:52

Project root: `C:\Users\hp\oceanSecrets` - Unity 6000.6.2f1, URP 17.6, New Input System only (`activeInputHandler: 1`).

Excluded from listings (generated caches): `Library/` (Unity import cache + PackageCache), `Temp/`, `Logs/`, `obj/`, `UserSettings/`, `.vscode/`, `*.csproj/.slnx`.

## 1. File totals outside the caches (excluding .meta)

| ext | files | MB |
|---|---|---|
| .png | 255 | 265.76 |
| .fbx | 116 | 55.10 |
| .blend | 18 | 22.48 |
| .blend1 | 9 | 10.23 |
| .unity | 10 | 4.63 |
| .json | 25 | 3.51 |
| .bak | 17 | 2.75 |
| .asset | 51 | 2.62 |
| .prefab | 18 | 2.54 |
| .shadergraph | 4 | 1.13 |
| .mat | 220 | 0.89 |
| .ttf | 1 | 0.35 |
| .pdf | 1 | 0.33 |
| .csproj | 2 | 0.21 |
| .shader | 22 | 0.18 |
| .psd | 3 | 0.17 |
| .exr | 1 | 0.16 |
| .cs | 28 | 0.15 |
| .inputactions | 4 | 0.08 |
| .pyc | 6 | 0.06 |
| .controller | 4 | 0.04 |
| .md | 3 | 0.03 |
| .py | 6 | 0.03 |
| .txt | 9 | 0.02 |
| .wlt | 1 | 0.02 |
| .hlsl | 1 | 0.01 |
| .cginc | 4 | 0.01 |
| .slnx | 1 | 0.00 |
| .lighting | 1 | 0.00 |
| .uss | 3 | 0.00 |
| .csv | 2 | 0.00 |

## 2. Folder purposes

| Path | Purpose |
|---|---|
| `Assets/OceanSecrets` | All custom Ocean Secrets game content (scripts, models, materials, scenes, characters, settings). |
| `Assets/OceanSecrets/Scripts` | Custom C# (CameraTour, Characters, Environment, Gameplay). |
| `Assets/OceanSecrets/Scripts/Gameplay` | Player, camera, interaction, airlock, HUD, dev test runner. |
| `Assets/OceanSecrets/Scripts/Environment` | EnvironmentZone + UnderwaterAtmosphereController (fog/sky/volume switching). |
| `Assets/OceanSecrets/Scripts/CameraTour` | Showcase trailer camera (spline tour) used by Showcase scene. |
| `Assets/OceanSecrets/Scripts/Characters` | AnimationPreviewPanel (test-scene IMGUI buttons). |
| `Assets/OceanSecrets/Scenes` | Playable/showcase scenes; Backups/ holds the pre-Survivalist Gameplay scene copy. |
| `Assets/OceanSecrets/Models` | Blender-exported environment FBX (Cave, CoralReef, Environment, IndustrialZone, MarineLife, ResearchStation, Shipwreck). Creatures/Player/Props/Station are empty. |
| `Assets/OceanSecrets/Gameplay` | FBX placeholders for samples, repair parts, oxygen tanks, shark, pressure hazards, generator states, console (no logic attached). |
| `Assets/OceanSecrets/Collision` | COL_Terrain_LowPoly.fbx (terrain collision mesh). |
| `Assets/OceanSecrets/Materials` | 74 URP materials for the environment; Environment/ has Water_Surface and Underwater_Skybox; Gameplay/ has airlock water + lamp materials. |
| `Assets/OceanSecrets/Textures` | 46 environment textures (13 MB) + Caustics tiling. |
| `Assets/OceanSecrets/Shaders` | Custom Water surface and Underwater skybox shaders. |
| `Assets/OceanSecrets/Settings` | Volume profiles (Dry/Underwater) and OceanSecrets_Gameplay.inputactions. |
| `Assets/OceanSecrets/Characters` | Old Scientist/Diver (blocky-stylised) + Survivalist-based characters, test scenes. |
| `Assets/OceanSecrets/Characters/Survivalist` | Survivalist_Scientist/Diver FBX + their URP materials. |
| `Assets/OceanSecrets/Characters/Prefabs` | Legacy + current character prefabs (variants of FBX). |
| `Assets/OceanSecrets/Characters/TestScenes` | Character_Test / Character_Animation_Test scenes. |
| `Assets/OceanSecrets/Animations` | Imported (10 procedural FBX clips), Controllers (3). Player/ is empty. |
| `Assets/OceanSecrets/Prefabs/Gameplay` | Player.prefab (+ Backups/Player_OldVisuals_BACKUP.prefab). |
| `Assets/OceanSecrets/Manifests` | JSON manifests from the Blender->Unity export (placement, collision, markers, materials). |
| `Assets/OceanSecrets/Audio` | EMPTY (Music/, SFX/ folders only). |
| `Assets/OceanSecrets/Editor` | EMPTY. |
| `Assets/OceanSecrets/Fonts` | EMPTY. |
| `Assets/Survivalist` | Third-party Asset-Store pack 'Military Survivalist' (model, 208 MB textures, HDRP/URP materials, StarterAssets, demo scene). Only head/eyes/hands materials+textures are used by gameplay. |
| `Assets/Settings` | URP assets: PC_RPAsset (active), Mobile_RPAsset, renderers, global settings, volume profiles. |
| `Assets/Scenes` | SampleScene.unity - user's original template scene; the ONLY scene in Build Settings. |
| `Assets/TextMesh Pro` | TMP essentials (imported for the HUD). |
| `Assets/TutorialInfo` | Unity URP template readme editor tooling. |
| `Assets/Gizmos` | Gizmo icons gui_icon_*.psd (likely leftovers of the removed Suimono water asset - inferred from layer names/missing script). |
| `Packages` | manifest.json / packages-lock (package list). |
| `ProjectSettings` | Unity project settings (Quality, Physics, Tags/Layers, Input, Build scenes...). |
| `Characters` | Blender sources for characters (original, Animations working copies, Survivalist_Custom + build scripts) and FBX exports. |
| `Backups` | Manual backups (Phase6C URP settings, Phase6D MainScene, SwimHeightFix, AirlockSystem). |
| `Screenshots` | Test renders + automated test logs (Survivalist/*.txt). |
| `UnityExport` | Staging copy of the Blender->Unity export (FBX/manifests/textures) - source of Assets/OceanSecrets/Models. |
| `Phase6A_Reports` | Two JSON reports from export phase 6A. |
| `Textures` | OceanSecrets_Phase6A texture staging. |
| `Docs` | This audit. |

## 3. Tree (depth 4 under Assets; files counted, caches excluded)

```
Assets/
  Gizmos/  (3 files)
    gui_icon_buoy.psd
    gui_icon_fxobj.psd
    gui_icon_shore.psd
  OceanSecrets/  (269 files)
    Animations/  (13 files)
      Controllers/  (3 files)
        Scientist_Diver_Animator.controller
        Scientist_Lab_Animator.controller
        Survivalist_Diver_Animator.controller
      Imported/  (10 files)
        Diver_AscendUp.fbx
        Diver_DiveDown.fbx
        Diver_SwimFast.fbx
        Diver_SwimForward.fbx
        Diver_TreadWater.fbx
        Scientist_Idle.fbx
        Scientist_Run.fbx
        Scientist_TurnLeft.fbx
        Scientist_TurnRight.fbx
        Scientist_Walk.fbx
      Player/  (0 files)
    Audio/  (0 files)
      Music/  (0 files)
      SFX/  (0 files)
    Characters/  (63 files)
      Materials/  (26 files)
        [26 files, e.g. M_Accessory.mat, M_BCD.mat, M_Badge_Blue.mat, M_Belt.mat ...]
      Models/  (2 files)
        Scientist_Diver.fbx
        Scientist_Lab.fbx
      Prefabs/  (6 files)
        Scientist_Diver.prefab
        Scientist_Diver_Animated.prefab
        Scientist_Lab.prefab
        Scientist_Lab_Animated.prefab
        Survivalist_Diver.prefab
        Survivalist_Scientist.prefab
      Survivalist/  (16 files)
        Materials/  (14 files)
        Models/  (2 files)
      TestScenes/  (3 files)
        Character_Animation_Test.unity
        Character_Test.unity
        Character_Test_Floor.mat
      Textures/  (10 files)
        T_Accessory.png
        T_Belt.png
        T_Boots.png
        T_Hair.png
        T_Jacket.png
        T_Shirt.png
        T_Shoes.png
        T_Skin.png
        T_Trousers.png
        T_Wetsuit.png
    Collision/  (1 files)
      COL_Terrain_LowPoly.fbx
    Editor/  (0 files)
    Fonts/  (0 files)
    Gameplay/  (15 files)
      [15 files, e.g. Generator_Broken.fbx, Generator_Repaired_Visual.fbx, OxygenTank_Portable_Instances.fbx, OxygenTank_Portable_Master.fbx ...]
    Manifests/  (9 files)
      README_UnityExport.md
      blender_world_bounds_unity_axes.json
      collision_manifest.json
      export_report.json
      export_settings.json
      gameplay_prefab_manifest.json
      marker_manifest.json
      placement_manifest.json
      unity_material_manifest.json
    Materials/  (79 files)
      Environment/  (2 files)
        Underwater_Skybox.mat
        Water_Surface.mat
      Gameplay/  (3 files)
        AirlockLamp_Green.mat
        AirlockLamp_Red.mat
        Airlock_Water.mat
      [74 files, e.g. Artifact_Patina.mat, Buoy_Red.mat, Buoy_White.mat, Cable_Black.mat ...]
    Models/  (22 files)
      Cave/  (2 files)
        Cave_Decorations.fbx
        Cave_Structure.fbx
      CoralReef/  (5 files)
        Reef_Bioluminescent.fbx
        Reef_Corals.fbx
        Reef_LOD1_Library.fbx
        Reef_RocksAndDecor.fbx
        Reef_SeaweedKelpSeagrass.fbx
      Creatures/  (0 files)
      Environment/  (3 files)
        Rocks_Natural.fbx
        Seabed_SandAndPaths.fbx
        Terrain_Ocean.fbx
      IndustrialZone/  (2 files)
        Industrial_Equipment.fbx
        Industrial_Structure.fbx
      MarineLife/  (1 files)
        Marine_Life.fbx
      Player/  (0 files)
      Props/  (0 files)
      ResearchStation/  (6 files)
        Station_Doors.fbx
        Station_Exterior.fbx
        Station_Furniture.fbx
        Station_Interior.fbx
        Station_LightFixtures.fbx
        Station_Machinery.fbx
      Shipwreck/  (3 files)
        Shipwreck_Debris.fbx
        Shipwreck_Exterior.fbx
        Shipwreck_Interior.fbx
      Station/  (0 files)
    Prefabs/  (2 files)
      Gameplay/  (2 files)
        Backups/  (1 files)
        Player.prefab
    Scenes/  (5 files)
      Backups/  (1 files)
        OceanSecrets_Gameplay_BACKUP_before_Survivalist.unity
      OceanSecrets_Gameplay.unity
      OceanSecrets_ImportTest.unity
      OceanSecrets_MainScene.unity
      OceanSecrets_Showcase.unity
    Scripts/  (19 files)
      CameraTour/  (2 files)
        TourWaypoint.cs
        TrailerCameraTour.cs
      Characters/  (1 files)
        AnimationPreviewPanel.cs
      Environment/  (2 files)
        EnvironmentZone.cs
        UnderwaterAtmosphereController.cs
      Gameplay/  (14 files)
        AirlockController.cs
        AirlockDoor.cs
        AirlockPanel.cs
        AirlockSuitStation.cs
        ConsoleInteractable.cs
        GameplayEvents.cs
        GameplayHUD.cs
        Interactable.cs
        PlayerController.cs
        PlayerInputReader.cs
        PlayerInteractor.cs
        PlaytestRunner.cs
        ThirdPersonCamera.cs
        WaterEnvironment.cs
    Settings/  (3 files)
      Dry_VolumeProfile.asset
      OceanSecrets_Gameplay.inputactions
      Underwater_VolumeProfile.asset
    Shaders/  (2 files)
      OceanSecrets_UnderwaterSkybox.shader
      OceanSecrets_WaterSurface.shader
    Textures/  (36 files)
      Environment/  (1 files)
        Caustics_Tiling.png
      [35 files, e.g. Artifact_Patina_BaseColor.png, Cave_Rock_Dark_BaseColor.png, Cave_Sediment_BaseColor.png, Coral_Blue_BaseColor.png ...]
    UI/  (0 files)
  Scenes/  (1 files)
    SampleScene.unity
  Settings/  (7 files)
    DefaultVolumeProfile.asset
    Mobile_RPAsset.asset
    Mobile_Renderer.asset
    PC_RPAsset.asset
    PC_Renderer.asset
    SampleSceneProfile.asset
    UniversalRenderPipelineGlobalSettings.asset
  Survivalist/  (227 files)
    Basemesh/  (1 files)
      SK_Military_Survivalist.fbx
    Materials/  (30 files)
      [30 files, e.g. Backpack1_Skin1.mat, Backpack1_Skin2.mat, Backpack1_Skin3.mat, Backpack1_Skin4.mat ...]
    Materials HDRP/  (31 files)
      [31 files, e.g. HDRP_Backpack1_Skin1.mat, HDRP_Backpack1_Skin2.mat, HDRP_Backpack1_Skin3.mat, HDRP_Backpack1_Skin4.mat ...]
    Materials URP/  (30 files)
      [30 files, e.g. URP_Backpack1_Skin1.mat, URP_Backpack1_Skin2.mat, URP_Backpack1_Skin3.mat, URP_Backpack1_Skin4.mat ...]
    Prefab/  (10 files)
      Environment/  (1 files)
        Greybox.prefab
      FPS_Survivalist (1).prefab
      FPS_Survivalist (2).prefab
      HDRP.prefab
      PlayerArmature.prefab
      Survivalist (1).prefab
      Survivalist (2).prefab
      Survivalist (3).prefab
      Survivalist (4).prefab
      URP.prefab
    Settings/  (7 files)
      HDRPDefaultResources/  (1 files)
        HDRenderPipelineGlobalSettings.asset
      LightingData.asset
      New HDRenderPipelineAsset.asset
      New Lighting Settings.lighting
      New Universal Render Pipeline Asset.asset
      ReflectionProbe-0.exr
      UniversalRenderPipelineGlobalSettings.asset
    StarterAssets/  (47 files)
    Texture/  (70 files)
    Survivalist.unity
  TextMesh Pro/  (37 files)
    Fonts/  (2 files)
      LiberationSans - OFL.txt
      LiberationSans.ttf
    Resources/  (8 files)
      Fonts & Materials/  (4 files)
        LiberationSans SDF - Drop Shadow.mat
        LiberationSans SDF - Fallback.asset
        LiberationSans SDF - Outline.mat
        LiberationSans SDF.asset
      Style Sheets/  (1 files)
        Default Style Sheet.asset
      LineBreaking Following Characters.txt
      LineBreaking Leading Characters.txt
      TMP Settings.asset
    Shaders/  (27 files)
      [27 files, e.g. SDFFunctions.hlsl, TMP_Bitmap-Custom-Atlas.shader, TMP_Bitmap-Mobile.shader, TMP_Bitmap.shader ...]
  TutorialInfo/  (7 files)
    Editor/  (1 files)
      ReadmeEditor.cs
    Icons/  (1 files)
      URP.png
    StyleSheets/  (3 files)
      ReadmeEditor.uss
      ReadmeEditorDark.uss
      ReadmeEditorLight.uss
    Layout.wlt
    Readme.cs
  InputSystem_Actions.inputactions
  Readme.asset
```

## 4. Project root (non-cache)

```
Assembly-CSharp-Editor.csproj  (0.11 MB, 2026-11-10)
Assembly-CSharp.csproj  (0.11 MB, 2026-11-11)
Backups/  (20 files)
Characters/  (54 files)
Docs/  (0 files)
OCEAN_SECRETS_HANDOVER.md  (0.03 MB, 2026-11-09)
OceanSecrets_Environment.blend  (0.75 MB, 2026-11-09)
OceanSecrets_Environment.blend1  (0.75 MB, 2026-11-09)
OceanSecrets_Environment_Phase1_BACKUP.blend  (0.75 MB, 2026-11-09)
OceanSecrets_Phase2_ResearchStation.blend  (1.02 MB, 2026-11-09)
OceanSecrets_Phase2_ResearchStation.blend1  (0.86 MB, 2026-11-09)
OceanSecrets_Phase2_ResearchStation_BACKUP.blend  (1.02 MB, 2026-11-09)
OceanSecrets_Phase3_CoralReef.blend  (1.38 MB, 2026-11-09)
OceanSecrets_Phase3_CoralReef_BACKUP.blend  (1.38 MB, 2026-11-09)
OceanSecrets_Phase4_ExplorationZones.blend  (1.76 MB, 2026-11-09)
OceanSecrets_Phase4_ExplorationZones_BACKUP_before_Phase5.blend  (1.76 MB, 2026-11-09)
OceanSecrets_Phase5_GameplayAssets.blend  (1.84 MB, 2026-11-09)
OceanSecrets_Phase5_GameplayAssets.blend1  (1.76 MB, 2026-11-09)
OceanSecrets_Phase6A_UnityReady.blend  (2.40 MB, 2026-11-09)
OceanSecrets_Phase6A_UnityReady.blend1  (1.84 MB, 2026-11-09)
Packages/  (2 files)
Phase6A_Reports/  (2 files)
ProjectSettings/  (29 files)
QualitySettings.asset.bak  (0.00 MB, 2026-11-09)
SampleScene.unity.bak  (0.01 MB, 2026-11-09)
Screenshots/  (46 files)
Textures/  (35 files)
UnityExport/  (81 files)
manifest.json.bak  (0.00 MB, 2026-11-09)
oceanSecrets.slnx  (0.00 MB, 2026-11-09)
```

## 5. Blender sources and FBX exports

| File | Role |
|---|---|
| `OceanSecrets_Environment.blend` ... `OceanSecrets_Phase6A_UnityReady.blend` (+ _BACKUP, .blend1) | Environment phases 1-6A (Phase6A_UnityReady is the export source). |
| `Characters/Scientist_Character.blend`, `Scientist_Diver.blend`, `Scientist_Realistic.blend` | ORIGINAL stylised characters (legacy). Scientist_Realistic is an unused copy of the diver. |
| `Characters/Animations/*_Anim_Work.blend` + `anim_lib.py`, `scientist_clips.py`, `diver_clips.py` | Procedural animation authoring (10 clips) on the OLD rig. |
| `Characters/Survivalist_Custom/Survivalist_Base_Clean.blend`, `Survivalist_Scientist.blend`, `Survivalist_Diver.blend` + `build_*.py`, `sv_common.py` | Survivalist-based characters (current). |
| `Characters/Exports/*.fbx`, `Characters/Survivalist_Custom/Exports/*.fbx` | Raw FBX exports (copies live in Assets/OceanSecrets/Characters/...). |
| `Assets/Survivalist/Basemesh/SK_Military_Survivalist.fbx` | Original pack mesh (unmodified, importAnimation=1). |

## 6. Backups

- `Backups/Phase6C_before_URP/` (ProjectSettings/Graphics/Quality/EditorBuildSettings copies)
- `Backups/Phase6D_before_water/OceanSecrets_MainScene_before_6D.unity`
- `Backups/SwimHeightFix/` (scene, Player.prefab, PlayerController, PlaytestRunner)
- `Backups/AirlockSystem/` (scene, Player.prefab, 8 scripts, inputactions)
- Inside Assets (counted by Unity): `Assets/OceanSecrets/Scenes/Backups/OceanSecrets_Gameplay_BACKUP_before_Survivalist.unity`, `Assets/OceanSecrets/Prefabs/Gameplay/Backups/Player_OldVisuals_BACKUP.prefab`.
- Loose root files: `QualitySettings.asset.bak`, `SampleScene.unity.bak`, `manifest.json.bak`.

## 7. Documentation present before this audit

- `OCEAN_SECRETS_HANDOVER.md` (2026-11-09; OUTDATED - predates underwater system, tour, characters, gameplay).
- `C:\Users\hp\OceanSecrets_Project_Audit.md` (earlier audit, outside the project; outdated).
- `UnityExport/README.md`, `Assets/OceanSecrets/Manifests/README_UnityExport.md`.