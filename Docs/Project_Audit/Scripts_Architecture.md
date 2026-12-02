# C# Scripts & Architecture

All paths relative to `C:\Users\hp\oceanSecrets`. Namespaces (MEASURED): `OceanSecrets.Gameplay`, `OceanSecrets.Environment`, `OceanSecrets.CameraTour`, `OceanSecrets.Characters`.
Script counts (MEASURED, `.cs` under Assets): **19 custom**, 2 Unity template (TutorialInfo), 7 Survivalist-pack (StarterAssets). No asmdef files (everything compiles into `Assembly-CSharp`; editor-only code is in `Assembly-CSharp-Editor` only for the pack/tutorial). No unit tests, no custom Editor tools in `Assets/OceanSecrets/Editor` (empty).
"Used by" = scenes/prefabs whose YAML references the script GUID (MEASURED).

## 1. Architecture overview

```
 Input (New Input System)                      World state
 OceanSecrets_Gameplay.inputactions             AirlockController (state machine, water level)
        |  (cloned at runtime)                   |  owns AirlockDoor x2, water cube, EnvironmentZone x2
 PlayerInputReader --Move/Look/Sprint/Interact/Ascend/Descend/Toggle/Esc--+
        |                                                                  |
 PlayerController  <---------- WaterEnvironment (static) -----------------+  (surface Y, DryStation/DryAirlock/FloodedAirlock/OpenOcean)
   | appearance (Scientist/Diver visuals)   | movement (Walking/Swimming)  | environment (read-only)
   | drives Animator params (Speed, SwimSpeed, Vertical, Swimming)
   | uses CharacterController, seabed clearance + ceiling guard
 PlayerInteractor ---finds nearest--> Interactable.Active (static list)
        |                                 |-- AirlockPanel (Inner/Outer/FloodDrain) -> AirlockController.Request*()
        |                                 |-- AirlockSuitStation -> PlayerController.TrySetAppearance()
        |                                 '-- ConsoleInteractable (test)
 ThirdPersonCamera (reads PlayerInputReader.Look, follows PlayerController, sets target.cameraTransform)
 GameplayHUD <-- GameplayEvents.Message (static event), polls PlayerController + AirlockController each frame
 UnderwaterAtmosphereController (per-camera fog/sky/volume) <-- EnvironmentZone.Evaluate(camera pos)
 AirlockController.SyncZones() flips chamber EnvironmentZone.zoneState (Airlock <-> Underwater) by camera height vs water level
```
Communication mechanisms: direct component references (serialized in scene/prefab), static registries (`Interactable.Active`, `WaterEnvironment.Chamber`, `EnvironmentZone` lists), a static event hub (`GameplayEvents`), C# events (`ModeChanged`, `MovementChanged`, `PromptChanged`, `StateChanged`, `Obstructed`), and Animator parameters. No singletons/managers beyond these statics, no ScriptableObject data, no mission/inventory/audio managers.

## 2. Gameplay scripts (`Assets/OceanSecrets/Scripts/Gameplay/`)

| Script (lines) | Class(es) | Responsibility | Important public API | Depends on | Used by |
|---|---|---|---|---|---|
| `PlayerController.cs` (331) | `PlayerController`, enums `PlayerMode` (Lab/Diver = appearance), `MovementMode` | Single logical player: appearance, Walk/Swim movement, gravity, swim, seabed clearance, ceiling guard, G toggle, animator parameters. | `Mode`, `Movement`, `Environment`, `WaterSurfaceY`, `Velocity`, `IsGrounded`, `CameraPivotHeight`, `TrySetAppearance(mode,out reason)`, events `ModeChanged`, `MovementChanged`; fields for all speeds/capsules/clearance | `CharacterController`, `PlayerInputReader`, `WaterEnvironment`, `GameplayEvents`, Animators on Visual_Lab/Visual_Diver | `Player.prefab`, Gameplay scene |
| `PlayerInputReader.cs` (86) | `PlayerInputReader` | Wraps the `Gameplay` action map (runtime clone via `Instantiate`). | `Move`, `Look`, `Sprint`, `Ascend`, `Descend`, `InteractPressed`, `ToggleMovementPressed`, `ReleaseCursorPressed`, `IsReady`, `DebugState`, test hooks `testOverride`, `testMove`, `testSprint/Ascend/Descend`, `TestPressInteract()`, `TestPressToggle()` | `InputActionAsset` (field `actions`) | `Player.prefab` |
| `PlayerInteractor.cs` (38) | `PlayerInteractor` | Nearest `Interactable` within its radius (distance only), publishes prompt, triggers on E. | `Current`, `CurrentPrompt`, event `PromptChanged` | `Interactable.Active`, `PlayerController.Input` | Player.prefab, scene |
| `Interactable.cs` (48) | `Interactable` | Reusable base (prompt, radius, singleUse, UnityEvent). | static `Active`, `CanInteract`, `GetPrompt`, `Interact`, protected `OnInteract`, `Point` | - | base class of the 3 below |
| `AirlockPanel.cs` (40) | `AirlockPanel`, enum `PanelRole` | Wall panel: InnerDoor / OuterDoor / FloodDrain; prompt text depends on state. | `airlock`, `role` | `AirlockController` | scene x5 |
| `AirlockSuitStation.cs` (32) | `AirlockSuitStation` | Suit panel: toggles appearance only; needs dry chamber (and DryReady to equip). | `airlock` | `AirlockController`, `PlayerController` | scene x1 |
| `ConsoleInteractable.cs` (23) | `ConsoleInteractable` | Test interaction: toggles a light + message. | `indicatorLight`, `consoleName` | `GameplayEvents` | scene x1 |
| `AirlockController.cs` (183) | `AirlockController`, enum `AirlockState` | State machine, water level (`Fill`), locks, lamps, zone sync, invariants. | `State`, `Fill`, `WaterLevel`, `Busy`, `InvariantViolations`, `RequestInner/Outer/FloodOrDrain(out msg)`, `Contains(p)`, `Describe()`, event `StateChanged`; fields `floorY` 0.52, `ceilingY` 4.22, chamber box, seconds | `AirlockDoor` x2, `EnvironmentZone[]`, `Camera.main` | scene x1 |
| `AirlockDoor.cs` (101) | `AirlockDoor` | Hinged door rotation open/closed, doorway occupancy check, lamp materials. | `State`, `Locked`, `IsClosed`, `IsMoving`, `TryOpen()`, `TryClose(out reason)`, `PlayerInDoorway()`, `SetLamp(bool)`, event `Obstructed` | `PlayerController` (via OverlapBox) | scene x2 (inner door, main gate) |
| `WaterEnvironment.cs` (38) | static `WaterEnvironment`, enum `PlayerEnvironment` | Answers "water here? surface Y? which environment?" (chamber -> `AirlockController`, station -> `EnvironmentZone.Evaluate`, ocean y=30). | `Chamber`, `OceanSurfaceY`, `TryGetSurface(p,out y,out env)` | `AirlockController`, `EnvironmentZone` | PlayerController |
| `ThirdPersonCamera.cs` (86) | `ThirdPersonCamera` | Orbit camera, SphereCast collision, cursor lock, Esc/click handling. | `target`, `distance`, `sensitivity`, `Yaw` (get/set) | `PlayerController`, `PlayerInputReader`, `Mouse.current` | `Gameplay Camera` |
| `GameplayHUD.cs` (78) | `GameplayHUD` | TMP HUD: suit/move, environment, airlock, prompt, hints, message. | refs to texts, `player`, `interactor`, `airlock` | `GameplayEvents`, TMPro | scene |
| `GameplayEvents.cs` (12) | static `GameplayEvents` | `Message` event hub. | `ShowMessage(string)` | - | many |
| `PlaytestRunner.cs` (400) | `PlaytestRunner` | DEV ONLY (`#if UNITY_EDITOR`): automated Play Mode tests started by `Temp/ocean_playtest.flag`; writes logs to `Screenshots/Survivalist/`. | none (RuntimeInitializeOnLoadMethod `Boot`) | all gameplay classes, `UnityEditor.EditorApplication` | not attached to any scene (self-spawns) |

## 3. Environment / tour / character scripts

| Script | Class | Responsibility | Notes |
|---|---|---|---|
| `Assets/OceanSecrets/Scripts/Environment/EnvironmentZone.cs` (155) | `EnvironmentZone`, `EnvironmentState` (AboveWater/Underwater/DryInterior/Airlock) | Trigger box that marks an area; static `Evaluate(pos, waterLevel)` highest priority wins; runtime `OnTriggerEnter` updates static `PlayerState` for tag "Player". | 6 instances per scene. Tag branch is dead (Player Untagged). `ExecuteAlways`. |
| `.../Environment/UnderwaterAtmosphereController.cs` (176) | `UnderwaterAtmosphereController` | Per-camera (`RenderPipelineManager.beginCameraRendering`) fog, sun, ambient, skybox material float, Volume weights by state/depth. | `Apply(state, depth)`; works with any camera (no Camera.main dependency). |
| `.../CameraTour/TrailerCameraTour.cs` (450), `TourWaypoint.cs` (30) | `TrailerCameraTour` (+`Seg`), `TourWaypoint` | Catmull-Rom spline camera tour with 156 waypoints, look-at targets, loop. | Active in Showcase; inactive in Gameplay (156 TourWaypoint components stay in the scene file). |
| `.../Characters/AnimationPreviewPanel.cs` (73) | `AnimationPreviewPanel` | IMGUI buttons that CrossFade animator states. | Used only by `Character_Animation_Test.unity` (x2). |

## 4. Template / pack scripts (not custom, inventoried for completeness)
- `Assets/TutorialInfo/Readme.cs`, `Editor/ReadmeEditor.cs` - Unity URP template readme.
- `Assets/Survivalist/StarterAssets/...`: `ThirdPersonController.cs` (318, used by `PlayerArmature.prefab`), `StarterAssetsInputs.cs`, `BasicRigidBodyPush.cs`, Editor: `PackageChecker.cs`, `ScriptingDefineUtils.cs`, `StarterAssetsDeployMenu.cs` (x2 classes). Unused by Ocean Secrets gameplay. `StarterAssetsDeployMenu` uses `FindObjectsOfType`/`GameObject.Find` (editor-only, obsolete API).

## 5. Runtime data flow of one airlock cycle
1. Player presses E near `Panel_InnerDoor_Hub` -> `PlayerInteractor` -> `AirlockPanel.OnInteract` -> `AirlockController.RequestInner` -> `AirlockDoor.TryOpen` -> state `InnerDoorOpen`.
2. Player closes it (`TryClose` refuses while `PlayerInDoorway`) -> door `Closed` -> controller `Update` sets `DryReady`.
3. `AirlockSuitStation` -> `PlayerController.TrySetAppearance(Diver)` -> visuals swap, Animator params cached.
4. `Panel_FloodDrain` -> `RequestFloodOrDrain` -> `Sealed` (0.8 s, doors locked) -> `Flooding` (`Fill` 0->1 in 7 s) -> `WetReady`; every frame `UpdateWater` scales the water cube, `SyncZones` flips chamber zones, `UpdateLamps` colours lamps.
5. Player G -> `ToggleMovement` (needs `WaterEnvironment` surface - 1.8 m) -> Swimming; capsule changes; `Survivalist_Diver_Animator` bool `Swimming` selects the swim blend tree.
6. Outer panel -> `RequestOuter` -> gate opens; player leaves. Return mirrors the steps with `Draining`; `PlayerController.Update` auto-switches to Walking when `surface - y < 0.8`.

## 6. Potential bugs, unused and duplicate code (details with IDs in `Bugs_And_Risks.md`)
- `AirlockSuitStation` has no position check (B-05).
- `AirlockController.Start` dereferences `inner`/`outer` without null checks (B-09); `SyncZones` uses `Camera.main`.
- `EnvironmentZone.PlayerState/PlayerStateChanged` never consumed (dead).
- `PlayerInputReader` exposes public test-override fields in the shipping class (B-12).
- `PlaytestRunner` (400 lines) lives in the game folder; deprecated `FindFirstObjectByType` warnings; unused variable warnings.
- `Interactable.Active` is a static list - with domain reload disabled it relies on every `OnDisable` running (it does today).
- `GameplayHUD` fixed-size/anchored text; no localisation.
- Camera logic reads `Mouse.current` directly (not through the action asset) for click-to-relock.
- `PlayerController`: walk animation speed not scaled to move speed; `Camera.main` fallback each frame while null.
- Input actions asset: `ReleaseCursor`, `Look` OK; `Descend` = Left Ctrl (conflicts with editor shortcuts only in the editor).
