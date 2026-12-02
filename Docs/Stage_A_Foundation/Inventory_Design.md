# Inventory Design

## Model
- Key: stable string id (never renamed after release). Value: `ItemCategory` (ResearchSample, RepairPart, Tool, OxygenTank, Misc).
- `collected` (id → category) is **append-only**: once an id is collected it can never be added again, even after it is consumed → no duplicate pickups, including after load.
- `consumed` set marks used items (e.g. parts installed in the generator); `CountOf(category)` = held, unconsumed items.
- No Update loop, no allocations per frame.

## API
| Member | Behaviour |
|---|---|
| `TryAdd(id, category)` | false for empty or already-collected ids (`DuplicateAddsBlocked++`); otherwise raises `ItemCollected` then `InventoryChanged` |
| `HasCollected(id)` / `Holds(id)` | ever collected / collected and not consumed |
| `CountOf(category)` | held count |
| `Consume(category, n)` | marks up to n held items as used; raises `InventoryChanged` |
| `HasFlashlight` | `Holds("tool.flashlight")` |
| `Capture()` / `Restore(state)` | `InventorySaveState {itemIds[], categories[]}` (consumed encoded as negative category), sorted ids |

## World collectibles (`CollectibleItem`, data-only in Stage A)
| Scene object | Item id | Category | Navigation id |
|---|---|---|---|
| Sample_01 (reef) | sample.reef | ResearchSample | loc.sample.reef |
| Sample_02 (cave hidden chamber) | sample.cave | ResearchSample | loc.sample.cave |
| Sample_03 (shipwreck bridge) | sample.shipwreck | ResearchSample | loc.sample.shipwreck |
| Sample_04 (open seabed) | sample.seabed | ResearchSample | loc.sample.seabed |
| Sample_05 (open ocean) | sample.openocean | ResearchSample | loc.sample.openocean |
| RepairPart_01 (industrial) | part.industrial | RepairPart | loc.part.industrial |
| RepairPart_02 (shipwreck engine room) | part.shipwreck | RepairPart | loc.part.shipwreck |
| RepairPart_03 (cave cavern) | part.cave | RepairPart | loc.part.cave |

`Collect(inventory)` adds once, hides the object and posts a toast; `SyncFrom(inventory)` hides already-collected items after a load.
`CollectibleItem` is deliberately **not** an `Interactable` yet, so the Interactable registry stays at 7 and existing prompts/tests are unchanged. Stage B adds a pickup interaction that calls `Collect`.

Reserved ids: `tool.flashlight` (`ItemIds.Flashlight`), `oxygen.tank1..5` (linked by navigation, no component yet).
