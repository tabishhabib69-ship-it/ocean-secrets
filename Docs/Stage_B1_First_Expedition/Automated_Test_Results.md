# Automated Test Results (API / test-hook driven — not physical keyboard)
| Suite | Result | Evidence |
|---|---|---|
| Stage B1 | **58/58**, 0 console errors | `Screenshots/StageB1/stageB1_run3.txt` (run1 52/2, run2 54/0 before the layout checks were added) |
| Stage A | **66/66**, 0 errors (same count as baseline) | `Screenshots/StageA/stageA_run4.txt` |
| Phase 1 | **159/159**, 0 errors | `Screenshots/Phase1/regression_phase1hook_run2.txt` (13:18). It ran before the final layout-only HUD change and was not re-run. |

Run1 findings fixed:
- A duplicate check used `Interact()`, which bypasses range; it now runs only after a real E pickup.
- The approach now matches player behaviour (swim directly above the item).

Layout fixes found by screenshots: mission title truncation and a guidance/mission panel overlap (now covered by checks B7.1/B7.2 at 1280×720, 1366×768 and 1920×1080).

## Test changes (coverage kept)
- **Phase 1 L1/F1:** "exactly 7 interactables" → exactly 7 baseline (airlock panels, suit station, console) + 7 mission (terminal, analyzer, 5 pickups), no duplicates.
- **Phase 1 A1:** asserts spawn at `PlayerSpawn_Lab` (dry, Lab, walking), then teleports to the original hub start, so all later checks are unchanged.
- **Stage A A2.x:** runs on an in-memory copy of the original Stage A mission (same ids). A5.1 expects the "MISSION: " prefix, A10.2 uses the baseline/mission split, and A7.4 checks the story mission markers.
