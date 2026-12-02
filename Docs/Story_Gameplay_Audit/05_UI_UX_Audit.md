# 05 — UI / UX Audit

## 1. Current UI (verified)

| Item | State | Evidence |
|---|---|---|
| Canvases | **1** – `GameplayHUD` (Screen Space Overlay, `CanvasScaler`) | MCP: Canvases=1 |
| HUD elements | 6 TMP texts: `ModeText` (suit/move), `EnvText`, `AirlockText`, `PromptText`, `MessageText`, `HintsText` | scene |
| HUD script | `GameplayHUD.cs` (77 lines) – reads player/interactor/airlock, shows `GameplayEvents.Message` | code |
| Scaling | Fixed pixel anchors on 1920×1080 reference (audit B-22) | Project_Audit |
| EventSystem | **None** in Gameplay scene → no clickable UI possible yet | MCP |
| UI input map | **None** – `OceanSecrets_Gameplay.inputactions` has one map `Gameplay` (Move, Look, Sprint, Interact, Ascend, Descend, ReleaseCursor, ToggleMovement) | input asset |
| UI art / fonts / icons | `Assets/OceanSecrets/UI/` and `Fonts/` **empty**; TMP default font (LiberationSans SDF) only | filesystem |
| Menus (splash/main/pause/settings/ending) | **NOT STARTED** | — |
| Map / compass / markers | **NOT STARTED** | — |
| Terminal / analyzer UI | **NOT STARTED** | — |

### Observed HUD issues (benchmark screenshots, 1280×720)
- `ModeText` wraps ("SUIT: SCIENTIST MOVE:" / "WALK") and **overlaps `EnvText`** at 1280×720 (`raw/shots_w_base/1_StationInterior.png`) → CONFIRMED layout bug at the target resolution.
- HUD is plain debug text (no panels, icons or colour hierarchy).

## 2. Readiness per required screen

| Screen | Readiness | Reusable | Missing |
|---|---|---|---|
| Splash (logo, loading, transition) | 0 % | TMP | Scene/canvas, logo art, async loader, fade |
| Main menu (New/Continue/Settings/Exit) | 0 % | — | Menu scene, EventSystem, UI map, SaveManager hook |
| Gameplay HUD: objective, O₂ bar, samples, parts, flashlight icon, prompt, navigation, notifications | 15 % (prompt + message only) | `GameplayHUD`, `GameplayEvents.ShowMessage`, `PromptText` | Objective panel, O₂ bar, counters, icons, compass/markers, toast queue |
| Map (station, reef, cave, shipwreck, industrial, objective, player) | 0 % | Marker transforms + `blender_world_bounds_unity_axes.json` (world bounds for map projection) | Top-down map texture (orthographic render once), icons, toggle key |
| Pause (Resume/Settings/Main Menu) | 0 % | — | Pause state (timeScale + input map switch) |
| Lab terminal UI (status, sample needs, analyzer %, diagnostics) | 0 % | `Terminal_Lab_Wall`, `Display_Lab_*` meshes | World-space or overlay panel, progress bar |
| Ending (complete, results, score, rank, time) | 0 % | Tour `11_FinalShowcase` for backdrop | Results panel, ScoreManager |

## 3. Recommended navigation

```
Splash ──(auto 2–3 s, async load)──► Main Menu
Main Menu: New Game ─► Intro cinematic (skippable) ─► Gameplay
           Continue ─► Gameplay (restored checkpoint)   [disabled if no save]
           Settings ─► Settings (back)
           Exit     ─► Quit
Gameplay: Esc ─► Pause (Resume / Settings / Main Menu) ; Tab/M ─► Map ; E ─► interact/terminal
Terminal/Analyzer panels: modal, cursor unlocked, Esc/E closes
Ending ─► Results ─► Main Menu
```
Input: add a `UI` action map (Navigate/Submit/Cancel/Point/Click) and switch maps when a modal opens; keep `Gameplay` disabled while menus/terminals are open to avoid E/Esc conflicts (Esc currently releases the cursor – it must become Pause, with cursor release handled by the pause state).

## 4. Visual design guidance
- Palette: background dark navy `#0B1426` (85 % opacity panels), deep ocean blue `#123A5A` (panel fill), cyan highlight `#3FE0FF` (focus, progress, objective markers), warning amber `#FFB547`, danger red `#FF4D5E`, text `#E6F4FF` / secondary `#8FB3CC`.
- Typography: one sans-serif TMP font (e.g. an OFL font such as Exo 2 / Rajdhani / Inter) – body 22–24 px, headings 32–40 px at 1280×720 reference; avoid text < 18 px.
- Shapes: thin 1–2 px cyan outlines, 4–6 px corner radius, subtle top-edge glow; no heavy blur (UHD 620 cost).
- Motion: 150–250 ms fades/slides (unscaled time), objective toasts slide in from top-right, analyzer progress with smooth fill.
- Layout (1280×720): objective top-left, O₂ + inventory bottom-left, prompt bottom-centre, notifications top-right, compass top-centre.
- Scaling: `CanvasScaler` Scale With Screen Size, reference **1280×720**, match 0.5; anchor every element to a corner; test 1280×720, 1366×768, 1920×1080.
- Accessibility: colour + icon for states (not colour alone), subtitles for all voice/alarms, remappable keys later.
