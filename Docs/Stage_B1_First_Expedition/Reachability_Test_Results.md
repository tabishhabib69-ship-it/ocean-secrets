# Reachability
- **Method 1 (edit mode, `StageB1Setup.RunReachability`):** free-space BFS for the diver capsule (r 0.36 + 0.06 m) with capsule sweeps between cells. It runs from open water at the station gate to the entrance, then to the item. Goal: in pickup range with line of sight. Raw output: `reachability_raw.txt`.
- **Method 2 (Play mode, B1 tests):** teleport near the item, then the real PlayerController (seabed clearance) and a real E interaction.

| Sample | BFS path | Play-mode pickup | Notes |
|---|---|---|---|
| reef | found (114 m) | swim above → collected | mesh 50 % embedded in the seabed (visual only; reachable, so not moved) |
| cave | found (120 m to the mouth + 63 m inside, 0.5 m grid) | swim above → collected | |
| shipwreck | found (104 m + 18 m inside) | swim above → collected | through-wall pickup from outside the hull correctly refused |
| seabed | found (70 m) | swim above → collected | |
| open ocean | found (75 m) | swim above → collected | |

No placements were changed. **UNVERIFIED:** continuous physical swimming along these routes, including narrow cave and ship passages with seabed-clearance behaviour. This needs a manual playthrough.
