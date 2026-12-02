# Phase 1 - Test Results

Runner: `Phase1Tests.cs` (dev-only, flag file `Temp/ocean_playtest.flag`). Logs: `Screenshots/Phase1/`. Screenshots: `flooding_midway.png`, `flooded_chamber.png`, `draining_midway.png`, `drained_dry.png`.

## Important limitation - input method
All movement/E/G in the automated regression is driven through **PlayerInputReader test hooks, NOT real or virtual device input** (log line: "INPUT METHOD: ... NOT device input"). Injecting virtual Keyboard/Mouse events through the Input System did not reach the actions while the Unity Editor was not the active OS window (focus filtering; even `runInBackground` layouts and a clean edit-mode clone failed). **Real key/mouse mapping is therefore NOT TESTED automatically** - see `Phase1_Manual_QA_Checklist.md`. Binding table was read from the runtime clone and matches the intended mapping (WASD/Arrows, Shift, Space, Left Ctrl, E, G, Esc, mouse delta; gamepad alternates).

## Final runs (0 failures)
| Run | Play Mode config | Result |
|---|---|---|
| regression_phase1hook_run3 | reload disabled (static resets) | 159 pass / 0 fail / 0 console errors |
| regression_phase1hook_run4 | **reload enabled (final config)** | 159 pass / 0 fail / 0 console errors |
Earlier run1: 145/14 fail - failures were test-side (G1 yaw-180 assumed a fixed hub z-range; cycle 3 swam along a leftover camera pitch). Tests corrected (line-of-sight check, pitch reset); no game code changed for them.

## Scenarios
| Scenario | Result |
|---|---|
| A Player (spawn, idle/walk/run anims, facing, floor, camera follow, door blocks, HUD) | PASS (hook input) |
| B Suit (prompt in chamber only, Scientist<->Diver, keeps suit through drain) | PASS |
| C Movement (walk/swim, G toggle rules, seabed clearance, ascend, no teleport) | PASS (hook input) |
| D Airlock (lock rules, flood/drain 7.8 s incl. 0.8 s seal, lamps, obstruction during opening AND closing, doorway block, spam-E, both-doors-open frames = 0) | PASS |
| E Interactions (10-position eligibility matrix, no prompt/E through DivePrep/Electrical walls, console works) | PASS |
| F Repeatability (3 full cycles, Interactable.Active = 7 constant, 0 invariant violations, 0 console errors, restart in separate Play sessions with static state intact) | PASS |
| G Camera (hub corridor 4 yaws no wall penetration, swim pitch +-70 stays above seabed) | PASS |
| Lifecycle static checks (Interactables 7, HUD subscribers 1, Chamber assigned, zones OK) | PASS (lifecycle runs 1-5) |

## NOT TESTED
- Real/virtual device input pipeline (WASD, Arrows, mouse look, Shift, Space, Ctrl, E, G, Esc, left-click relock) - manual checklist.
- Cursor lock/unlock behaviour with a real mouse.
- Visual quality of water/tint/lamps/HUD layout: screenshots captured and inspected only by Claude (consistent blue tint underwater, dry chamber after drain, lamps visible); needs human judgement.
- Gamepad.
- Standalone build.
- Intermittent input-map disabling: with the runtime clone, the Input System occasionally disabled the map in the Editor during device-injection experiments (mitigated by self-heal re-enable). Root cause not isolated; real-use occurrence NOT TESTED.

Console errors across final runs: 0.
