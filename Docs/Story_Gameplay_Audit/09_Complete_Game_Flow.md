# 09 — Complete Game Flow (proposed, grounded in existing content)

Locations/props referenced exist in `OceanSecrets_Gameplay.unity` unless marked NEW.

## 1. Player journey

| # | State | Player sees / does | Objective text (HUD) | Completion trigger | Existing content |
|---|---|---|---|---|---|
| 1 | Splash | Logo → "OCEAN SECRETS" → loading bar | — | async load done | NEW |
| 2 | Main menu | New / Continue / Settings / Exit | — | button | NEW |
| 3 | Intro (skippable) | Camera glides through station (tour `01_StationInterior` WP001–WP012) and frames the scientist in the lab; 3–4 subtitle lines | — | sequence end / skip | Tour waypoints, look-at targets |
| 4 | Lab start | Scientist at lab table; E on `Terminal_Lab_Wall` | "Check the research terminal" | terminal opened | Lab room, terminal mesh |
| 4b | Terminal | Panel: "Sample analysis requires 5 specimens" | "Collect 5 research samples (0/5)" | panel closed | NEW UI |
| 5a | Suit up | Walk hub → airlock; inner door panel; suit station | "Put on your diving suit in the airlock" | `Mode == Diver` | Airlock, suit station |
| 5b | Exit | Close inner door → flood → open outer gate | "Flood the airlock and exit" | `Environment == OpenOcean` | Airlock state machine |
| 5c | Collect | Follow compass to S1 reef, S2 cave, S3 shipwreck, S4 seabed, S5 open ocean; refill O₂ at tanks | "Samples 3/5 — Oxygen 62 %" | inventory samples = 5 | 5 sample meshes, 5 tanks |
| 5d | Return | Back through outer gate → drain → remove suit | "Return to the laboratory" | in lab zone, Mode == Lab | Airlock |
| 5e | Deposit | E on analyzer (`Specimen_Tank_01`) | "Place samples in the analyzer" | deposit done | Specimen tanks |
| 6 | Analysis | Progress 0 → 65 %; optional mini-task (match 3 readings) | "Analysis in progress… 48 %" | 65 % reached | Displays |
| 7 | Power failure | Lights flicker 1.5 s → blackout → red emergency lights + alarm; airlock lamps stay lit (backup) | "Power failure! Find a light source" | flashlight picked up | Light groups, emergency fixture meshes |
| 8 | Flashlight | Pick up flashlight (Dive prep / emergency kit `EmergencyKit_Hub_01`); F toggles; becomes headlamp in suit | "Check the power diagnostics" | flashlight owned | Emergency kit mesh, bones |
| 9 | Diagnosis | E on `PowerActivationConsole` → "3 generator modules missing" + map unlocked | "Recover 3 generator modules (0/3)" | panel closed | Console mesh, `Mission01_PowerConsole` |
| 10 | Repair trip | Suit up, airlock out; map shows cave (RP3), shipwreck engine room (RP2), industrial platform (RP1) | "Modules 2/3 — Oxygen 40 %" | parts = 3 | Repair part meshes, markers |
| 11 | Generator | Return, drain, walk to generator room; E on `Generator_Broken` (requires 3) → swap to `Generator_Repaired_Visual` → lights restore | "Repair the generator" | repaired | Generator states, `Mission03_Generator` |
| 12 | Final research | Analyzer resumes 65 → 100 %; final E confirms discovery | "Complete the analysis" | 100 % | Analyzer |
| 13 | Ending | Discovery panel → short flyover (`11_FinalShowcase`) → results screen | — | results confirmed → menu | Tour waypoints |

## 2. Objective transitions (state machine)
`Intro → LabBriefing → Expedition1(SuitUp → Exit → Collect5 → Return → Deposit) → Analysis → PowerFailure → Flashlight → Diagnosis → Expedition2(SuitUp → Exit → Collect3Parts → Return) → GeneratorRepair → FinalResearch → Ending`
Each arrow fires once (`StageChanged`), guarded by stage ID. Optional objectives (oxygen refills) never block progression.

## 3. Interactions
| Interaction | Input | Rule |
|---|---|---|
| Terminals / analyzer / diagnostic / generator | E (LOS + range, existing framework) | Modal UI; gameplay map disabled while open |
| Pickups (samples, parts, flashlight, O₂ tanks) | E | Unique ID, one-time |
| Flashlight | F (NEW action) | Only after pickup |
| Map | M or Tab (NEW action) | Pauses nothing; HUD overlay |
| Pause | Esc (re-assigned) | Cursor release moves into pause |
| Airlock / suit | E (existing) | Unchanged |

## 4. Failure & recovery paths
- **Oxygen depleted**: screen fades, respawn in the dry airlock (DryReady, inner door closed), suit kept, collected items kept, O₂ refilled, penalty to score. Never lose story progress.
- **Lost / disoriented**: compass + map; objective marker always points to the nearest uncollected target.
- **Stuck in geometry**: "Return to station" option in pause menu (teleport to airlock, safe state).
- **Blackout**: airlock, suit station, door panels and their lamps remain on backup power; emergency lights mark the route hub → airlock → lab.
- **Generator without parts**: interaction prompt shows "Modules 2/3 required" – no partial state change.
- **Quit/load mid-expedition**: load from last checkpoint (dry station), collected IDs preserved.

## 5. Score calculation (recommendation)
```
Base                      1000
Samples collected         +100 each (max 500)
Modules recovered         +150 each (max 450)
Time bonus                max(0, 600 - minutes*20)   (≤ 30 min target)
Oxygen incidents          -150 per respawn
Low-oxygen warnings       -25 each
Optional research task    +100 (mini-task perfect)
Rank: S ≥ 2300 · A ≥ 1900 · B ≥ 1500 · C otherwise
```
Show on results: completion time, samples 5/5, modules 3/3, respawns, rank, discovery text.
