# Stage D1 + D2 — Completion

## Features
- **D1 Repair expedition.** `repair_prep` is now a sequential stage: put on the suit at the existing suit station, then exit into the ocean. That leads to `exp2_collect`, "Collect 3 generator repair parts." (0/3 → 3/3), and the 3 repair-part markers unlock on the full map and minimap.
- **Repair parts.** The existing objects at their original positions get E pickups (`CollectiblePickup`, range 3.2 m + line of sight, only while the stage requests parts, once each):
  - `RepairPart_01` industrial = **Power Regulator** (`part.industrial`)
  - `RepairPart_02` shipwreck = **Circuit Module** (`part.shipwreck`)
  - `RepairPart_03` cave = **Generator Coupling** (`part.cave`)

  Any collection order works. On pickup: a toast, the object is hidden (kept for save), and the map markers disappear. A manual waypoint on a collected part clears and guidance picks another part. Cave and shipwreck parts route via their entrances. After 3/3 the objective is "Return to the research station." and guidance points to the station entrance. Oxygen, refills and depletion → Retry keep the collected parts (tested).
- **D2 Generator repair.** New `GeneratorRepair` on a `GeneratorRepairPoint` anchor at the existing generator.
  - Repair stage (sequential): return to the station → remove the suit → repair the generator.
  - E opens the panel with the 3 parts ✓/✗. With parts missing it lists them and refuses.
  - When ready: START REPAIR (new optional action button on the shared panel) → 4 s progress (configurable).
  - On success, exactly once: parts consumed (records kept), `Generator_Broken` → `Generator_Repaired_Visual`, `PowerFailureController.Restore()` (all station lights, original colours, fixture materials, alarm stopped; guarded to run once), HUD notification "POWER RESTORED — RESEARCH SYSTEMS ONLINE".
  - Afterwards the generator shows ONLINE only, and the diagnostics and research terminals show powered states.
- **Resume analysis.** Stage "Complete Research Analysis": the analyzer offers "Resume analysis", which continues from the saved 65 % to 100 % (12 s, configurable) and shows "RESEARCH ANALYSIS COMPLETE". It cannot restart or complete twice. The mission then stops at the `ending` stage (Stage E content not implemented).
- **Save-ready state.** `GeneratorRepair.Capture/Restore`, `AnalysisSaveState.resumed`, inventory ids for the parts, `PowerFailureController.Restored`.

## Important files
- **New:** `Missions/GeneratorRepair.cs`, `Gameplay/StageDTests.cs`
- **Modified:** `ResearchAnalysis.cs` (resume/complete), `PowerFailureController.cs` (restore once + alarm stop), `ResearchAnalyzer.cs`, `ResearchTerminal.cs`, `ResearchPanelUI.cs` (action button), `Editor/StageASetup.cs` (mission data + `StageDSetup`), `Phase1Tests`/`StageATests`/`PlaytestRunner` (counts/flags), mission asset, scene (part pickups and names, generator point, panel action button).
- **Backups:** `Backups/StageD1D2/`.

## Tests (automated: mission/analysis API fast-forward through B1–C, then the real suit station, E/M hooks, UI onClick and teleports — NOT physical keyboard/mouse, NOT continuous swim traversal)
| Suite | Result |
|---|---|
| Stage D | **37/37**, 0 console errors (`Screenshots/StageD/stageD_run2.txt`; run1 36/1 — a test expectation error: oxygen is not refilled in the lab, so "full" was wrong; fixed to "not draining") |
| Stage C (affected) | **36/36** |
| Stage A (affected) | **66/66** |
| Phase 1 (interactable counts 22 → 26) | **158/159**, 0 errors — only the known A5; L1/F1 pass with 26 interactables (`regression_phase1hook_run8.txt`) |

Reachability (edit-mode free-space search, diver capsule): a geometric path was found to all 3 parts (`Docs/Stage_B1_First_Expedition/reachability_raw.txt`). Real traversal is not verified.

## Known issues
- Phase 1 A5 animation-smoothness regression (postponed to optimisation).
- Not verified manually: real input, swim routes to the parts, and the visual result of power restoration.
- No audio assets (procedural alarm only).
- Leaving the airlock for the repair expedition is not re-tested in D (airlock flow covered by B1); the test teleports out after suiting up.

## Remaining for Stage E
Discovery result and ending cinematic for the `ending` stage (flag `ending.viewed`), score, time and rank, results screen, return to menu.
