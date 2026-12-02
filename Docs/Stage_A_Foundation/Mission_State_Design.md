# Mission & Game-State Design

## Game states (GameManager)
| From | Allowed targets |
|---|---|
| Boot | Menu, Intro, Playing |
| Menu | Intro, Playing |
| Intro | Playing, Menu |
| Playing | Paused, Ending, Intro |
| Paused | Playing, Menu |
| Ending | Menu |

- `TryChangeState` refuses same-state and illegal transitions (returns false, no log, no side effects).
- Paused → `Time.timeScale = 0`; every other state → 1. `OnDestroy` restores 1.
- `initialState = Playing` in the Gameplay scene (no menu scene yet).
- Input/cursor policy is applied on every state change and modal open/close: gameplay map enabled only in Playing with no modal; cursor free otherwise.
- Esc order: close top modal → else toggle pause (Playing/Paused only).

## Mission data (`Data/Missions/MainStory_Mission.asset`)
| # | Stage id | Title | Objectives (id · type · completion) | Marker ids |
|---|---|---|---|---|
| 0 | lab_briefing | Research Briefing | brief.terminal · Flag `terminal.research_checked` | loc.lab_terminal |
| 1 | exp1_prepare | First Expedition | exp1.suit · Flag `player.suit_on`; exp1.exit · Flag `player.left_station` | loc.airlock, loc.station_entrance |
| 2 | exp1_collect | Research Samples | exp1.samples · CollectCategory ResearchSample × 5 | 5 sample locations |
| 3 | exp1_return | Return to the Lab | exp1.return · Flag `player.returned_station`; exp1.deposit · Flag `analyzer.samples_deposited` | loc.station_entrance, loc.analyzer |
| 4 | analysis | Sample Analysis | analysis.run · Flag `analysis.interrupted` | loc.analyzer |
| 5 | power_failure | Power Failure | pf.flashlight · CollectCategory Tool × 1 | — (flashlight location is Stage C) |
| 6 | diagnosis | Power Diagnosis | diag.console · Flag `diagnosis.complete` | loc.power_console |
| 7 | exp2_collect | Repair Expedition | exp2.parts · CollectCategory RepairPart × 3 | 3 part locations |
| 8 | repair | Generator Repair | repair.generator · Flag `generator.repaired` | loc.generator |
| 9 | final_research | Final Research | final.analysis · Flag `analysis.complete` | loc.analyzer |
| 10 | ending | Discovery | end.results · Flag `ending.viewed` | — |

The asset is authored by `StageASetup` (re-running it rewrites the stage list; ids are stable). `MissionDefinition.Validate()` checks unique stage/objective ids, flag ids and counts (0 problems).

## Runtime rules (MissionManager)
- Starts automatically when the game enters Playing (`autoStart`), once.
- **Flags** (`ReportFlag`) are remembered even if raised early; a stage entered later completes those objectives immediately.
- **CollectCategory** objectives re-evaluate on `InventoryChanged` (no polling).
- **One-time completion**: completed objective ids live in a HashSet; a repeat attempt increments `DuplicateCompletionsBlocked` and fires nothing.
- **Stage advance**: only when all non-optional objectives are complete; guarded against re-entrancy; fires `MissionStageChanged` exactly once per stage; last stage sets `MissionComplete`.
- **Save snapshot**: `Capture()` → `MissionSaveState {missionId, stageIndex, completedObjectives[], raisedFlags[], missionComplete}` (sorted, deterministic). `Restore()` re-applies without re-firing completion events.

## Events
`GameStateChanged(old,new)`, `MissionStageChanged(index,id)`, `ObjectiveChanged(id)`, `ObjectiveCompleted(id)`, `ItemCollected(id,category)`, `InventoryChanged()`, `PowerStateChanged(old,new)`, `PlayerModeChanged(mode,movement)`, `MapToggleRequested()`, `FlashlightToggleRequested()`, `Notification(text,seconds)` + original `Message(text)`.
Listener rule: subscribe in `OnEnable`, unsubscribe in `OnDisable` (verified by tests A4.3/A4.4/Z1).

## Who raises the flags (Stage B onward)
Stage A raises no story flags automatically (tests raise them through the API). Planned sources: research terminal → `terminal.research_checked`; suit station / `PlayerModeChanged` → `player.suit_on`; environment change to OpenOcean → `player.left_station`; etc.
