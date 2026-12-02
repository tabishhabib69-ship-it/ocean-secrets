# Testing Results

Test kinds (never mixed up):
- **API / hook tests** — systems called through their public API and `PlayerInputReader` test hooks (`TestPressPause/Map/Flashlight`, `testMove`). This is what ran.
- **Device simulation** — NOT run (Editor not focused: injected events are dropped, see Phase 1).
- **Physical keyboard/mouse** — NOT run.
- **Standalone build** — NOT run (no build in Stage A).

## Stage A suite — `StageATests.cs` (flag `stageA`)
| Run | Result | File |
|---|---|---|
| run1 | 64 PASS / 1 FAIL / 0 errors | `Screenshots/StageA/stageA_run1.txt` |
| run2 (after fix) | **66 PASS / 0 FAIL / 0 errors** | `Screenshots/StageA/stageA_run2.txt` |

run1 failure A5.8: test toasts never surfaced because mission/pickup toasts had queued up (a real UX issue: 5 quick pickups would back up for ~15 s). Fix: queue capped at 3 pending (oldest dropped) + `ClearNotifications()`; new check A5.9 verifies the cap.

| Area | Checks | Highlights |
|---|---|---|
| A1 Game state | 11 | illegal/same-state refused; pause → timeScale 0, gameplay map off, System map on, cursor free, panel shown; Esc hook resumes; exactly 4 transitions for 4 requests; duplicate GameManager self-destroys |
| A4 Events | 4 + Z1 | exact listener counts; HUD/MissionManager disable→enable restores counts; 3 toggles do not accumulate; Message has 1 subscriber; counts back to baseline after test |
| A6 UI input | 9 | one EventSystem + UI module; Map/Flashlight/Pause actions exist; M/F raise one request each; modal disables gameplay map + frees cursor; modal idempotent; M ignored in modal; Esc closes modal before pausing; cursor re-locked after close |
| A2/A3 Mission + inventory | 15 | definition valid; auto-start stage 0; flag completes once, stage advances once; partial stage does not advance; 8 unique collectibles; HUD 3/5; duplicates blocked; collected object hidden; 5/5 completes once → next stage; inventory + mission capture/restore; consume keeps ids collected |
| A5 HUD | 11 | scaler 1280×720/0.5; all fields wired; 1 canvas; layout at 3 resolutions; status rows fit without wrapping (longest airlock text 400/446 px); Phase 1 HUD contract intact; toast order + cap |
| A7 Navigation | 11 | registry valid; manifest bounds; 5+3 linked items; all objective markers resolve; projection + inverse; cave/shipwreck guidance via entrances; route ≥ straight line; bearing helper |
| A10 Guardrails | 3 | cameras 2, lights 32 (unchanged); Interactable registry 7; `PC_Optimized` active |

Note A6.9 (info): test hooks bypass the action map, so hook-driven movement is not blocked by a modal (0.84 m in 0.4 s). Real WASD comes from the disabled gameplay map, so it should be blocked; that path is not testable here (device injection blocked) → manual check listed in Remaining_Issues.

## Phase 1 regression (unchanged suite, hook mode)
**159 PASS / 0 FAIL / 0 console errors**, staticInteractables 7, messageSubscribers 2, domain reload enabled, `PC_Optimized` tier active.
File: `Screenshots/Phase1/regression_phase1hook_run1.txt` (2026-11-14).
⚠ The run counter lives in `Temp/` and had been reset, so this run **overwrote** the historical Phase 1 file `regression_phase1hook_run1.txt` (the 145/14 first run from 2026-11-12, whose results are summarised in `Docs/Phase_1_Stabilization/Phase1_Test_Results.md`). Runs 3/4 are untouched.

## Restart stability
Stage A suite ran in two separate Play sessions (domain + scene reload on): listener baseline identical (7) and single GameManager both times.

## Console
0 errors in all runs. One expected warning per Stage A run: `[GameManager] Duplicate instance destroyed.` (produced on purpose by test A1.10).
