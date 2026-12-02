# Phase 1 - Manual QA Checklist (real keyboard/mouse)

Open `OceanSecrets_Gameplay.unity`, press Play, click the Game view first (focus!). Tick each box; note any Console warning/error.

## Lifecycle
- [ ] First Play: player moves immediately, no Console errors
- [ ] Stop, Play again (x3): input still works, no "action map disabled" warning, no duplicated prompts
- [ ] Press E on a panel once: exactly one action/message

## Input
- [ ] W/A/S/D move; Arrow keys move
- [ ] Mouse moves camera (yaw + pitch)
- [ ] Left Shift: run (Scientist) / fast swim (Diver)
- [ ] E interacts
- [ ] G toggles Walk/Swim (Diver only; refused in the dry chamber)
- [ ] Space ascends, Left Ctrl descends (swimming)
- [ ] Esc releases cursor; left click re-locks it

## Interaction through walls
- [ ] Hub, next to inner door: prompt "open inner door"
- [ ] Chamber: suit panel works; from DivePrep room (behind the wall) no prompt, E does nothing
- [ ] Electrical room: flood panel gives no prompt and E does nothing
- [ ] Outer gate panels: Chamber side and Ocean side only
- [ ] Control room console still works

## Doors
- [ ] Stand in door arc, press E: refused with message
- [ ] Walk into arc while door opens: door pauses, resumes when clear
- [ ] Stand in doorway while closing: door reopens / refuses
- [ ] Spam E on a door: ends in a legal state, never both doors open, never trapped

## Airlock visuals
- [ ] Flood takes ~7 s (+0.8 s seal), water rises smoothly, stays inside the chamber, station stays dry
- [ ] Underwater tint appears only when the camera is below the water
- [ ] Drain ~7 s, water disappears at the end
- [ ] Door lamps: green = usable door, red = locked
- [ ] HUD text matches state (suit, move mode, environment, airlock)

## Camera / animation
- [ ] Camera does not enter walls in the hub corridor; no clipping at seabed
- [ ] Scientist idle/walk/run blend smoothly; Diver walk/swim transitions; model not rotated oddly
