# Navigation Data Design (prepared for the Stage B minimap / full map)

## Principles
- **No hand-typed coordinates**: every location anchors to an existing scene transform (marker, prop or zone); positions are read at runtime.
- **Map projection from data**: `MapBounds` = `Ocean_Terrain` entry of `Assets/OceanSecrets/Manifests/blender_world_bounds_unity_axes.json` → world x/z −125..125 (read by `StageASetup`, source recorded in `boundsSource`).
- **No live camera / RenderTexture**: Stage B will use a static top-down texture covering exactly these bounds plus lightweight icon overlays.

## Data (`NavigationRegistry` on `OceanSecrets_GameSystems/NavigationRegistry`)
`NavLocation { id, displayName, category, anchor, approachWaypoints[], linkedItemId, showOnMap }`

| Category | Locations (id → anchor) |
|---|---|
| Station | loc.station → Zone_Station_Dry_Main (route via StationEntrance_Marker); loc.airlock → Zone_Airlock |
| Entrance | loc.station_entrance → StationEntrance_Marker; loc.cave_entrance → Cave_Entrance_Marker; loc.shipwreck_entrance → Shipwreck_Entrance_Marker; loc.industrial_entrance → Industrial_Entrance_Marker |
| Landmark | loc.reef → Anchor_CoralReef_North; loc.cave → Anchor_Cave_West (via cave entrance); loc.shipwreck → Anchor_Shipwreck_East (via entrance); loc.industrial → Anchor_Industrial_South (via entrance) |
| Mission | loc.lab_terminal → Terminal_Lab_Wall; loc.analyzer → Specimen_Tank_01; loc.power_console → PowerActivationConsole; loc.generator → Generator_Broken |
| ResearchSample | loc.sample.reef/cave/shipwreck/seabed/openocean → Sample_01..05 (cave: Cave_Entrance_Marker → Cave_CentralChamber_Marker; shipwreck: Shipwreck_Entrance_Marker) |
| RepairPart | loc.part.industrial → RepairPart_01 (via industrial entrance); loc.part.shipwreck → RepairPart_02 (via shipwreck entrance); loc.part.cave → RepairPart_03 (via cave entrance + central chamber) |
| OxygenTank | loc.oxygen_station → OxygenRefill_ControlPanel; loc.oxygen.1..5 → OxygenTank_Portable_01..05 |
| Hazard | loc.hazard.industrial → Industrial_HazardMarker |

Total: **29 locations**, `Validate()` = 0 problems (anchors present, unique ids, all inside map bounds). Every objective `markerId` in the mission asset resolves (test A7.4).

## API for Stage B
| Member | Use |
|---|---|
| `TryGet(id, out loc)`, `PositionOf(loc)` | objective markers |
| `ToMap01(world)` / `bounds.Map01ToWorld(uv)` | icon placement on the static map / minimap (0..1, origin = world min x/z, +Z up) |
| `HeadingDegrees(transform)` | player arrow rotation |
| `RelativeBearing(from, forward, to)` | compass / off-screen arrow |
| `GuidancePoint(loc, from)` | next point to steer to: approach waypoints are ordered outside→inside; the first waypoint closer to the target than the player (and not yet reached, radius 4 m) is returned — prevents straight-line guidance into cave rock or ship hull |
| `RouteDistance(loc, from)` | distance shown in HUD (via waypoints) |
| `IsCollected(loc)` | hide/grey markers of collected items (inventory-backed) |

Verified: from outside, cave sample guidance → cave entrance (A7.7); inside the central chamber → the sample itself (A7.8); route 131.1 m vs straight 113.7 m (A7.9); shipwreck part → shipwreck entrance (A7.10).

## Known limits
- Shipwreck interior route (bridge / engine room) has only the entrance waypoint; interior waypoints should be added once the diver's path through the hull is verified in Stage B.
- Waypoints are static; selectable waypoint targets (user-picked) will be a Stage B UI feature using `TryGet` ids.
