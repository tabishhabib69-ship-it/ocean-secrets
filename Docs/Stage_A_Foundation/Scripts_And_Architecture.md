# Scripts & Architecture

## Files

### New
| Path | Lines (approx.) | Purpose |
|---|---|---|
| `Assets/OceanSecrets/Scripts/Core/GameManager.cs` | 180 | Game state machine, pause, modal input blocking, cursor policy, input routing (Esc/M/F), player-mode bridge, power state |
| `Assets/OceanSecrets/Scripts/Missions/MissionDefinition.cs` | 85 | ScriptableObject: stages → objectives (Flag / CollectCategory), marker ids, validation |
| `Assets/OceanSecrets/Scripts/Missions/MissionManager.cs` | 200 | Runtime mission progress, one-time completion, stage advance, Capture/Restore |
| `Assets/OceanSecrets/Scripts/Inventory/InventoryManager.cs` | 110 | Unique-id inventory, category counts, consume, Capture/Restore, `ItemIds` |
| `Assets/OceanSecrets/Scripts/Inventory/CollectibleItem.cs` | 45 | Item identity on world props; `Collect(inventory)`, `SyncFrom(inventory)` |
| `Assets/OceanSecrets/Scripts/Navigation/NavigationRegistry.cs` | 150 | Locations, `MapBounds` projection, guidance/route/bearing helpers, validation |
| `Assets/OceanSecrets/Scripts/Gameplay/StageATests.cs` | 330 | Dev-only test runner (`#if UNITY_EDITOR`) |
| `Assets/OceanSecrets/Editor/StageASetup.cs` | 330 | Idempotent scene integration + mission asset authoring |
| `Assets/OceanSecrets/Data/Missions/MainStory_Mission.asset` | — | 11-stage story definition |

### Modified (backups in `Backups/StageA_Foundation/`)
| Path | Change |
|---|---|
| `Scripts/Gameplay/GameplayEvents.cs` | + enums `GameState`, `PowerState`, `ItemCategory`; + 11 events with Raise helpers; reset all at SubsystemRegistration; `StageASubscriberCount`. Original `Message`/`ShowMessage`/`MessageSubscriberCount` unchanged |
| `Scripts/Gameplay/GameplayHUD.cs` | Original fields/behaviour kept; + mission/objective/progress, toast queue (capped at 3), reserved slots, pause panel; event-driven + change-detected updates (no per-frame string building) |
| `Scripts/Gameplay/PlayerInputReader.cs` | + `System` map (Pause), `Map`/`Flashlight` actions (optional lookups), `SetGameplayEnabled` (self-heal respects it), test hooks for Pause/Map/Flashlight |
| `Scripts/Gameplay/ThirdPersonCamera.cs` | When a GameManager exists: cursor locked only while `WantsCursorLocked`, auto re-lock on resume; Esc no longer releases the cursor directly (it pauses). Legacy behaviour kept for scenes without GameManager |
| `Scripts/Gameplay/PlaytestRunner.cs` | 1 line: ignores the `stageA` flag |
| `Settings/OceanSecrets_Gameplay.inputactions` | + `Map` (M), `Flashlight` (F) in Gameplay; + map `System` → `Pause` (Esc, Gamepad Start). Existing bindings unchanged |
| `Scenes/OceanSecrets_Gameplay.unity` | + `OceanSecrets_GameSystems` (GameManager, MissionManager, InventoryManager, NavigationRegistry), + `EventSystem`, + `CollectibleItem` on 8 props, HUD canvas re-laid out (same text objects) |

Not modified: `PlayerController`, `AirlockController`, `AirlockDoor`, `AirlockPanel`, `AirlockSuitStation`, `Interactable`, `PlayerInteractor`, `Player.prefab`, `Phase1Tests`, environment objects, URP/quality assets.

## Architecture
```
            PlayerInputReader ──(Esc/M/F, gameplay map on/off)──► GameManager ──► GameplayEvents.GameStateChanged
                   ▲                                                  │  │            PowerStateChanged, PlayerModeChanged
                   │ SetGameplayEnabled                               │  └─ modal stack / cursor policy ◄── ThirdPersonCamera
                   └──────────────────────────────────────────────────┘
CollectibleItem.Collect ──► InventoryManager.TryAdd ──► ItemCollected / InventoryChanged ──► MissionManager (CollectCategory)
Story code (Stage B+) ────► MissionManager.ReportFlag ──► ObjectiveCompleted / ObjectiveChanged / MissionStageChanged ──► GameplayHUD
NavigationRegistry ◄── reads anchors (existing markers/props), InventoryManager (collected state); no Update loop
```
- **Execution order**: PlayerInputReader −100, GameManager −90, InventoryManager −60, MissionManager −50, default for the rest.
- **References** are wired by the setup script; GameManager falls back to one `FindAnyObjectByType` per missing reference in Awake only (never per frame).
- **Statics**: `GameManager.Instance` and all GameplayEvents are reset at `SubsystemRegistration` (works with or without domain reload).
- **Persistence**: GameManager is per-scene (no `DontDestroyOnLoad`) in Stage A; duplicates destroy themselves. A persistent boot object is a Stage F decision once menu scenes exist.

## Performance guardrails (A10)
- Per-frame work added: GameManager reads 3 actions; HUD compares a few enums/ints; no `Find*` in Update, no LINQ, no per-frame string allocation.
- No new cameras, lights or render textures (test A10.1: cameras 2, lights 32). Single canvas (A5.4).
- The temporary RenderTexture capture exists only inside the dev-only test runner.
- Graphics tier untouched.
