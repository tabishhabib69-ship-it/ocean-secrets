# Collectible System
| Object | Item id | Location (unchanged) |
|---|---|---|
| Sample_01 | sample.reef | Coral reef (-7.25, 2.05, 78.70) |
| Sample_02 | sample.cave | Cave hidden chamber (-105.0, 16.22, 14.80) |
| Sample_03 | sample.shipwreck | Shipwreck bridge (85.48, 1.37, -9.07) |
| Sample_04 | sample.seabed | Open seabed (48.0, -0.43, -48.0) |
| Sample_05 | sample.openocean | Open ocean (-52.0, 1.62, -50.0) |

`CollectiblePickup` (Interactable): radius 3.2 m (covers the diver's 1.5 m seabed clearance), line of sight required, interaction point = mesh bounds centre, no collider added. Collectable only while the mission requests ResearchSample (no early pickup) and the id is not yet collected. Collect → `InventoryManager.TryAdd` (unique) → HUD x/5 + toast; the object is deactivated, not destroyed (save restore). Repair parts stay data-only until a later stage.
