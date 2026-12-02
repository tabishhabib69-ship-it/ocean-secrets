# Stage C1 + C2 — Completion

## Features
- **Analysis (C1)** — `ResearchAnalysis`: after the deposit the analyzer offers "Start analysis" (E). The progress panel shows a bar and percentage from 0 → 65 % over 20 s (configurable). It cannot be started twice and stops at 65 %; completion is left for Stage D.
- **Power failure** — `PowerFailureController`, triggered once at 65 %:
  - station lights flicker for 1.6 s, then go off;
  - 3 *existing* lights (lab, control room, hub west) are re-used as dim red emergency lights, so no new lights and no shadows;
  - 9 emergency fixtures switch once to a red emissive material;
  - airlock and vestibule lights stay on (backup power); doors, collision and oxygen are untouched;
  - a procedural alarm plays (no audio assets exist).

  GameManager power state goes Flickering → Blackout → Emergency. Terminal and analyzer show "POWER FAILURE — ANALYSIS INTERRUPTED AT 65%". The mission changes to **Investigate the Power Failure**. `Restore()` is ready for Stage D.
- **Diagnostics** — `DiagnosticTerminal` on the existing `PowerActivationConsole`: generator OFFLINE, analysis PAUSED AT 65%, emergency power ACTIVE, repair required, 3 missing components. Closing it completes the investigation once and moves the mission to **Prepare for Generator Repair**. Stage D is not started.
- **Flashlight (C2)** — yellow flashlight prop on the lab island table: E picks it up (inventory `tool.flashlight`, once) and switches it on. F toggles it; it is refused before pickup and ignored while modals are open. One spot light on the gameplay camera (range 18, 55°, no shadows, ForcePixel) works in the lab and underwater. The HUD shows "LIGHT ON/OFF". On/off state is saveable.
- **Mission data** — stage `power_failure` (sequential: find the flashlight → diagnostics) and new stage `repair_prep` (replaces the old `diagnosis` stage). Repair-part markers stay locked until `exp2_collect`.

## Files
- **New:** `Missions/ResearchAnalysis.cs`, `Missions/PowerFailureController.cs`, `Missions/DiagnosticTerminal.cs`, `Survival/FlashlightPickup.cs`, `Survival/FlashlightController.cs`, `Gameplay/StageCTests.cs`, materials `Materials/Gameplay/M_EmergencyRed.mat` and `M_FlashlightBody.mat`.
- **Modified:** `ResearchAnalyzer`, `ResearchTerminal`, `ResearchPanelUI` (`SetBody`), `StageASetup.cs` (mission data + `StageCSetup`), test runners (counts and expectations), mission asset, scene. Backups: `Backups/StageC1C2/`.

## Tests (automated: mission API fast-forward to the deposit, then E/F/M test hooks + teleports — NOT physical keyboard/mouse)
| Suite | Result |
|---|---|
| Stage C | **36/36**, 0 console errors (`Screenshots/StageC/stageC_run1.txt`) |
| Stage A | **66/66** (A10.1 light count 32 → 33 = the flashlight spot) |
| Stage B1 | **58/58** (B6.7 now expects the second analyzer use to start the analysis; still no second deposit) |
| Phase 1 | **158/159**, 0 errors — only the known A5 (postponed); L1/F1 pass with 22 interactables (`regression_phase1hook_run7.txt`) |

## Known issues
- Phase 1 A5 animation-smoothness regression (postponed to optimisation).
- No real audio assets; the alarm is a generated tone. Emergency lighting has not been visually reviewed by a human.
- Not verified manually: real keyboard/mouse, the blackout look, and flashlight brightness.

## Remaining for Stage D
Repair expedition stage (`exp2_collect`): repair-part pickups (reuse `CollectiblePickup`), raise `repair.expedition_ready` to start it, generator repair interaction, `PowerFailureController.Restore()`, then resume the analysis 65 → 100 % (`ResearchAnalysis` state Interrupted → Complete).
