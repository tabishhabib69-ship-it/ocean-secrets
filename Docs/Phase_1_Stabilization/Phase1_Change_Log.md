# Phase 1 - Change Log

Backups of every modified pre-existing file: `Backups/Phase1_Stabilization/` (verified byte-identical before editing). Original audit reports in `Docs/Project_Audit/` were not touched.

| File | Change | Audit ref |
|---|---|---|
| `Assets/OceanSecrets/Scripts/Gameplay/PlayerInputReader.cs` | Private runtime clone (`InputActionAsset.FromJson(asset.ToJson())`) per reader; enable/disable in OnEnable/OnDisable; clone destroyed in OnDestroy; self-heal re-enable if the Input System disables the map (logs one warning); diagnostics (`IsReady`, `MapEnabled`, `ReEnableCount`, `DebugState`); dev test hooks kept | B-01, B-10 |
| `.../Interactable.cs` | Static `Active` list reset at SubsystemRegistration; `IsAccessible`, `IsEligible`, `HasLineOfSight` (range + side/access + unobstructed ray, triggers ignored); `Interact` re-validates | B-01, B-05, B-07 |
| `.../PlayerInteractor.cs` | Picks nearest *eligible* interactable - same rule for prompt and E; state cleared on disable | B-05, B-07 |
| `.../AirlockPanel.cs` | `PanelRole` + `PanelSide` (Chamber/Hub/Ocean) access rules; offline-safe | B-05, B-07 |
| `.../AirlockSuitStation.cs` | Usable only inside the chamber, needs dry chamber / DryReady | B-05 |
| `.../GameplayEvents.cs` | Static reset, subscriber count | B-01 |
| `.../WaterEnvironment.cs` | Static reset for `Chamber`/`OceanSurfaceY` | B-01 |
| `.../AirlockDoor.cs` | Swing-area + doorway occupancy checks for opening AND closing; sweep pause/resume; `TryOpen/TryClose(out reason)`; `Obstructed` event; gizmos | B-20 |
| `.../AirlockController.cs` | `Validate()`: missing doors/invalid chamber => OFFLINE (doors locked, requests refused, clear error); missing water/zones/lamps => feature disabled + warning | B-09 |
| `Assets/OceanSecrets/Scripts/Environment/EnvironmentZone.cs` | Removed dead Player-tag trigger logic and duplicate static player state; kept dry/wet classification, `Evaluate`, zone transitions; registry reset | B-06 |
| `.../ThirdPersonCamera.cs` | Read-only diagnostics (`Pitch`, `CurrentDistance`, `CursorLocked`) | test support |
| `.../PlaytestRunner.cs` | Skips boot for `lifecycle`/`phase1*` modes | test support |
| `.../Phase1Tests.cs` (new) | Dev-only automated lifecycle + regression runner (flag-file driven, `Temp/ocean_playtest.flag`) | tests |
| `Assets/OceanSecrets/Scenes/OceanSecrets_Gameplay.unity` | Panel `side` values assigned, AirlockController validated (only scene modified) | B-05 |
| `ProjectSettings/EditorSettings.asset` | Enter Play Mode Options **disabled** => full domain + scene reload on Play (was DisableDomainReload+DisableSceneReload). Revert via backup | B-01, B-10 |
| `.gitignore` (new, project root) | Unity ignore rules; `Assets/Survivalist/` (217 MB third-party) and `Screenshots/` excluded | git |

Not modified: OceanSecrets_Showcase.unity, OceanSecrets_MainScene.unity, Blender sources, character source models, Survivalist pack, Trailer Camera, Build Settings, input bindings.

Git: local repo initialised (`git init`), no remote, no commit made, staging list reviewed (963 files, none > 5 MB, no secrets).
