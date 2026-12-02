# Remaining Issues & Stage B Prerequisites

## Open items
| ID | Severity | Item | Notes |
|---|---|---|---|
| SA-01 | MEDIUM | Physical keyboard/mouse not verified (Esc pause, M, F, cursor relock, WASD blocked while paused) | Automated tests use hooks; device injection blocked when the Editor is not focused. Manual check: Play → Esc (pause panel, cursor free, no movement) → Esc (resume, cursor locks) → M/F (no errors) |
| SA-02 | LOW | Mission shows "Check the research terminal" but no terminal interaction exists yet | Stage B implements the terminal and the flag sources; until then the mission stays at stage 0 in normal play |
| SA-03 | LOW | Collectibles are data-only (no E pickup) | Intentional to keep the Interactable registry at 7 and Phase 1 tests unchanged; Stage B adds pickup and must update Phase 1 checks L1/F1 (expected count 7) |
| SA-04 | LOW | Pause panel has no buttons (Resume/Settings/Main Menu) | EventSystem/GraphicRaycaster ready; buttons in Stage F |
| SA-05 | LOW | Minimap / oxygen / flashlight slots are placeholders | Stage B/C |
| SA-06 | LOW | HUD uses TMP default font | Custom font in Stage F |
| SA-07 | LOW | Phase 1 historical log `regression_phase1hook_run1.txt` overwritten by the new 159/0 run | Counter in `Temp/`; consider moving run counters out of Temp |
| SA-08 | LOW | Shipwreck interior routes only have the entrance waypoint | Add interior waypoints after verifying diver paths (Stage B) |
| SA-09 | INFO | Phase 2 work (final benchmark, reports, release build) postponed by decision | Graphics tier untouched |
| SA-10 | INFO | No git commit made | Awaiting permission |

## Exact Stage B prerequisites
1. **Static map texture**: one-time orthographic top-down capture (Editor tool, not runtime) of the world bounds **x −125..125, z −125..125**, +Z up, square (e.g. 1024 px) → `Assets/OceanSecrets/UI/Map/OceanSecrets_Map.png`. Must match `NavigationRegistry.bounds` exactly.
2. **Icon set** (small sprites): player arrow, station, landmark, entrance, sample, repair part, oxygen, objective, collected-state variant.
3. **Pickup interaction**: `CollectiblePickup : Interactable` calling `CollectibleItem.Collect(inventory)`, gated by `MissionManager.IsCategoryRequested(category)`; update Phase 1 L1/F1 to count only airlock/console interactables (or the new total).
4. **Flag sources**: research terminal (`terminal.research_checked`), suit on (`player.suit_on` from `PlayerModeChanged`), exit/return (`player.left_station` / `player.returned_station` from environment changes), analyzer deposit.
5. **Oxygen system** before the first expedition (fills `oxygenText`; drains in FloodedAirlock/OpenOcean; refills in dry areas and at `loc.oxygen.*`).
6. **Reachability test** for the 8 collectibles and 5 oxygen tanks with the diver capsule (0.8 m tall, r 0.36).
7. **Manual QA** of SA-01 on real hardware before building on the input layer.
