# Controls & Testing

## 1. Configured controls (MEASURED from `Assets/OceanSecrets/Settings/OceanSecrets_Gameplay.inputactions`, map `Gameplay`)

| Action | Type | Keyboard / Mouse | Gamepad | Used by | Confirmed working? |
|---|---|---|---|---|---|
| Move | Value (Vector2) | W A S D (2DVector) and Arrow keys (2DVector) | Left stick | Walk and Swim, camera-relative | Device path confirmed ONLY on 2026-11-10 (`playtest.txt`: `move=(0,1)`, walk 1.30 m/s). Current build: via test hook only (airlock_test). |
| Look | Value (Vector2) | Mouse delta | Right stick (scaled 600*dt) | `ThirdPersonCamera` yaw/pitch (sens 0.12 deg/px) | NOT confirmed (tests set `Yaw` directly). |
| Sprint | Button | Left Shift | Left stick press | Run (3.4 m/s) / fast swim (3.6 m/s) | Run confirmed on old build; fast swim speed 3.60 confirmed on the 11-10 build; current build via hook. |
| Interact | Button | E | Button South | `PlayerInteractor` -> panels/suit/console | Device press (WasPressedThisFrame) confirmed on 11-10 (E toggled suit); current tests use `TestPressInteract()` (one-frame press). |
| Ascend | Button | Space | Right shoulder | Swim up | Hook only (dy=+6.0 in airlock_test). |
| Descend | Button | Left Ctrl | (none) | Swim down | Hook only. |
| ToggleMovement | Button | G | Button West | Walk <-> Swim (Diver only) | **Configured; never pressed through a device**; hook only. |
| ReleaseCursor | Button | Esc | (none) | Frees the mouse (`ThirdPersonCamera`) | Cursor lock logged `Locked` on 11-10; Esc release not tested. |
| (direct device) | - | Left mouse click | - | Re-locks cursor (`Mouse.current` in `ThirdPersonCamera`) | Not tested. |

Not bound: jump, crouch, inventory, map, pause, quick-save, turn-in-place, flashlight, sprint toggle.
Other input assets: `Assets/InputSystem_Actions.inputactions` (Unity default Player/UI maps; registered as the project-wide actions in `EditorBuildSettings` but no game code reads it), `Assets/Survivalist/**/StarterAssets*.inputactions` (pack, used only by the `PlayerArmature` demo prefab). No legacy `Input.GetKey/GetAxis` calls exist in custom scripts (MEASURED - grep of all 19 scripts; `activeInputHandler: 1`).
In-game hints shown by the HUD: Walk "WASD walk | Shift run | G swim (deep water) | E interact | Esc cursor"; Swim "WASD swim | Shift fast | Space up | Ctrl down | G walk | E interact | Esc cursor".

## 2. Test assets present in the project
| File | What | Date | Valid for current code? |
|---|---|---|---|
| `Screenshots/Survivalist/airlock_test.txt` | 3-cycle airlock/suit/swim test, all checks PASS (`FAILED CHECKS=0`, 0 violations, 0 console errors) | 2026-11-11 19:50 | YES (newer than all scripts/scene/prefab) - input via hooks |
| `Screenshots/Survivalist/playtest.txt` | Spawn/walk/run/suit/swim test (old controller) | 2026-11-10 16:44 | NO (historic) |
| `Screenshots/Survivalist/clearance_test.txt` | Seabed clearance at 5 sites | 2026-11-10 17:11 | NO (historic; behaviour re-covered by airlock_test) |
| `Assets/OceanSecrets/Scripts/Gameplay/PlaytestRunner.cs` | The runner. Start: create `Temp/ocean_playtest.flag` containing `airlock` or `clearance` (empty = default), enter Play Mode; runner writes the log and exits Play Mode. | - | - |
| `Screenshots/Airlock/sealed_airlock.png` | Editor-time render of the closed gate/inner door | 11-11 | visual only |
Limits of the automated tests: input via test hooks (not device), some E presses fell back to calling the controller when the test position was out of panel range (the log marks "requesting via controller"), teleports used for positioning, no screenshots in Play Mode, no performance measurement.

## 3. Manual verification checklist (to confirm what is only hook-tested)
Preparation: open `OceanSecrets_Gameplay.unity`, click the Game view, press Play. (Recommended first: re-enable domain reload or restart the editor - B-01.)
1. [ ] WASD moves the Scientist camera-relative; mouse rotates the camera; Esc frees the cursor; click re-locks.
2. [ ] Hold Shift: running; release: smooth stop; idle/walk/run animations blend; no foot sliding obvious.
3. [ ] Walk into the closed inner door (blocked). At the hub panel (right of the door, x~2.2) HUD prompt "Press E - open inner door"; press E; door opens; outer gate stays closed.
4. [ ] Walk into the chamber; at the chamber-side panel close the inner door (standing in the doorway must refuse with a message).
5. [ ] Suit panel (west wall, x~-3.7): E puts on the diving suit; HUD shows SUIT: DIVER, MOVE: WALK; you still walk (no swimming in the dry chamber, G shows "Water is too shallow to swim").
6. [ ] Flood panel (east wall): E -> "Sealing chamber", water rises ~7 s (verify the water look and the underwater tint when the camera is below the surface).
7. [ ] Press G: SWIM; Space up / Ctrl down; Shift fast; the diver stays ~1.5 m above the floor; G returns to walking only when the floor is close, otherwise a message.
8. [ ] Outer-gate panel inside the chamber: gate opens; leave; walk on the seabed and swim; G toggles; seabed clearance holds on uneven ground.
9. [ ] Re-enter, close the gate (not while standing in the gateway), drain: water falls ~7 s, diver auto-switches to walking, still wearing the suit.
10. [ ] Suit panel again: Scientist appearance; open the inner door; walk to the hub; close the door. Repeat 3 times.
11. [ ] Try interacting with the suit/flood panel from the neighbouring rooms (B-05/B-07) - report if it works.
12. [ ] Console (hub, x=0,z~1.4): E toggles the green light + message.
13. [ ] Check the Console window: no new errors.
14. [ ] Optional: Profiler/stats on the target laptop (B-03).

## 4. Suggested automated tests to add later (no code written in this audit)
Play Mode tests (Unity Test Framework) for: airlock invariants, swim/walk toggle rules, suit rules, input-device path (with `InputTestFixture`), door obstruction (opening and closing), spawn position from marker, scene loads without missing scripts.
