# UI & Input Changes

## Input asset (`OceanSecrets_Gameplay.inputactions`)
| Map | Action | Binding | Status |
|---|---|---|---|
| Gameplay | Move, Look, Sprint, Interact (E), Ascend, Descend, ToggleMovement (G) | unchanged | existing |
| Gameplay | ReleaseCursor | Esc (unchanged) | only used by scenes **without** a GameManager |
| Gameplay | **Map** | M | new — raises `MapToggleRequested` (UI in Stage B) |
| Gameplay | **Flashlight** | F | new — raises `FlashlightToggleRequested` (light in Stage C) |
| **System** | **Pause** | Esc, Gamepad Start | new — always enabled |

## Input modes
| Situation | Gameplay map | System map | Cursor |
|---|---|---|---|
| Playing, no modal | enabled | enabled | locked (camera; click re-locks after alt-tab) |
| Paused | disabled | enabled | free + visible |
| Modal open (`GameManager.OpenModal(key)`) | disabled | enabled | free + visible |
Esc: closes the top modal if any, otherwise toggles pause. Map/Flashlight requests are ignored while paused or modal.
`PlayerInputReader` self-heal only re-enables the gameplay map when it was not intentionally disabled.

## EventSystem
One `EventSystem` with `InputSystemUIInputModule` (default UI actions assigned) — ready for buttons in pause/menu/terminal UIs. `GraphicRaycaster` added to the HUD canvas; all HUD graphics have `raycastTarget = false`.

## HUD (single Screen-Space-Overlay canvas)
CanvasScaler: Scale With Screen Size, reference **1280×720**, match 0.5.

| Region | Anchor | Content |
|---|---|---|
| MissionPanel 470×92 | top-left | cyan accent bar, MISSION TITLE (cyan, bold), objective (2 lines), progress `3 / 5` (right) |
| StatusPanel 470×66 | top-left, below | ModeText / EnvText / AirlockText — one row each, no wrapping (**fixes the old ModeText/EnvText overlap**) |
| NotificationPanel 380×44 | top-right | queued toasts (max 3 pending, oldest dropped) |
| MessageText | bottom-centre (y 150) | interaction feedback (`GameplayEvents.Message`) |
| PromptText | bottom-centre (y 108) | interaction prompt |
| HintsText | bottom-centre (y 14) | key hints ("Esc pause" when a GameManager exists) |
| VitalsPanel 230×64 | bottom-left | reserved: oxygen, flashlight status |
| MinimapSlot 200×200 | bottom-right | reserved for the Stage B static minimap |
| PausePanel | full screen, hidden | "PAUSED / Esc Resume" |

Palette: navy `#0B1426` (85 %/60 %), deep blue `#123A5A`, cyan `#3FE0FF`, text `#E6F4FF`, secondary `#8FB3CC`. Font: TMP default (LiberationSans SDF) — a custom font is a Stage F polish item.

Scaling verification: analytic layout check at 1280×720, 1366×768, 1920×1080 (all 8 regions inside the screen, no overlaps) + rendered captures `Screenshots/StageA/hud_1280x720.png`, `hud_1366x768.png`, `hud_1920x1080.png`. Ultra-wide/4:3 ratios not tested.
