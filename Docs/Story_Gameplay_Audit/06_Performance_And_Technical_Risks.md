# 06 — Performance & Technical Risks

## 1. Phase 2 measured performance (real data)

Method: standalone **Development** build, 1280×720 windowed, VSync off, Intel UHD 620 / i5-8250U / D3D11, warm-up 4 s, sample 10 s, `Phase2Bench.cs`. Raw: `Docs/Phase_2_Performance/raw/`.

| Location | Baseline FPS (`before_run1`) | Baseline GPU ms | Optimized FPS (`after_run1` / `after_run2`) | Opt. GPU ms (run1) | 1 % low opt. (run1) |
|---|---|---|---|---|---|
| 1 Station interior | 11.3 | 88.2 | 25.9 / 28.7 | 38.0 | 21.6 |
| 2 Airlock closed | 17.3 | 57.2 | 34.7 / 38.1 | 28.3 | 29.5 |
| 3 Airlock flooding | 15.3 | 64.4 | 31.6 / 32.9 | 31.0 | 26.3 |
| 4 Open ocean near station | 18.9 | 52.1 | 30.9 / 31.0 | 31.8 | 23.9 |
| 5 Coral reef | 42.9 | 22.6 | 61.1 / 61.8 | 15.8 | 46.3 |
| 6 Cave | 24.5 | 40.0 | 31.1 / 30.9 | 31.6 | 27.0 |
| 7 Shipwreck | 37.6 | 25.8 | 55.9 / 57.3 | 17.3 | 39.1 |
| 8 Industrial | 45.7 | 21.2 | 66.4 / 66.4 | 14.5 | 54.8 |

- "Optimized" here = `PC_Optimized` tier **with SSAO downsampled**. The tier was afterwards switched to **SSAO off**; its 8-location runs (`final_after_run1/2`) **did not complete** → final configuration performance is **UNVERIFIED** (single-location variant data suggests +15–20 %).
- Memory (Total Used, profiler): ≈316 MB baseline → ≈295 MB optimized; Gfx ≈113 → ≈100 MB; texture ≈90 → ≈79 MB. System used 415–572 MB (baseline) → 311–528 MB. No memory pressure on 8 GB.
- CPU main-thread work ≈ 7–12 ms; every location is **GPU-bound**.
- Bottleneck evidence: Forward+ with 30 overlapping point lights (all lights off: station 11 → 25.6 FPS); switching to Forward with an 8-lights-per-object cap gave the largest gain; shadow map 2048 → 1024 +10–35 %; SSAO ≈ 16–24 %; aniso/HDR/opaque texture: no measurable gain.
- Visual cost of the optimized tier: per-object light selection drops the teal light pools on airlock walls/ceiling (`shots_x_fwd8ssaods_sh1024/2_AirlockClosed.png` vs `shots_w_base/…`). GPU Resident Drawer is disabled in builds once a Forward renderer is configured.
- Target (≥ 30 FPS) status: **met** in airlock, flooding, ocean, reef, cave, shipwreck, industrial; **not met** in the station interior (26–29 FPS with SSAO downsampled).

## 2. Future-feature cost assessment (ESTIMATED, not measured)

| Feature | Risk | Reasoning | Efficient approach |
|---|---|---|---|
| Power failure transitions | LOW (cost goes down) | Disabling interior lights removes per-pixel work | Toggle `Light.enabled` per group + swap emissive materials via `MaterialPropertyBlock`; flicker for ≤ 2 s with coroutine, no per-frame allocations |
| Emergency lights | MEDIUM | Each additional point light competes for the 8-per-object budget in Forward and adds GPU cost | 2–4 red **spot** lights max (hub, lab, generator corridor, airlock) + emissive red on existing `Fixture_Emergency_*` meshes; no shadows |
| Scientist flashlight / Diver headlamp | MEDIUM | One spot light following the camera touches every visible object; with shadows it would add a shadow pass | Single spot light, **no shadows**, range 12–15 m, angle 50–60°, optional cookie; disabled when not in use; counts toward 8-light cap → set `LightRenderMode.ForcePixel` (important) so it is never culled |
| Map UI | LOW | Static texture + a few icons | Pre-rendered top-down map (offline orthographic capture), icons moved per frame; no live render texture camera |
| Mission markers | LOW–MEDIUM | World-space UI canvases each frame | Single screen-space compass/marker layer updated from 1–3 targets; avoid many world canvases |
| Inventory | LOW | Data only | Event-driven UI refresh |
| Oxygen system | LOW | Float timer | Update UI at 5–10 Hz |
| Research terminal UI | LOW | Overlay canvas | Separate canvas to avoid HUD rebuilds |
| Cinematic intro | MEDIUM | Wide shots of station + exterior = highest triangle counts (733–786 k visible) | Keep shots inside 1–2 areas, short duration, skippable; Timeline + existing tour |
| Ending sequence | MEDIUM | `11_FinalShowcase` flies high over whole map (all zones visible) | Fade to results earlier or restrict to station exterior |
| Audio | LOW | CPU-side | Compressed Vorbis, ≤ 16 voices, streamed ambience |

## 3. Risk register (technical)

| ID | Severity | Type | Issue | Evidence | Mitigation |
|---|---|---|---|---|---|
| R-01 | CRITICAL | Future design | Power failure could disable airlock/doors → soft-lock | Airlock is independent today; any naive "power off" would need to exempt it | Backup-power flag: airlock, suit station, life support always operational; doors never locked by power state |
| R-02 | HIGH | Confirmed state | Editor + Standalone default now `PC_Optimized` (Forward, SSAO off) **without** post-change regression or full benchmark | `QualitySettings.asset` m_CurrentQuality=2, Standalone=2; incomplete `final_after_*` | Run Phase 1 regression + 8-location benchmark once before new features |
| R-03 | HIGH | Future design | Oxygen + long swims (≈100 m) + 7.8 s airlock cycle → unfair death | distances §04 | O₂ budget ≥ 2× longest round trip, refill tanks (already placed), warning at 30 %, respawn at airlock with items kept |
| R-04 | HIGH | Performance | Station interior below 30 FPS in measured optimized tier | table above | Verify SSAO-off tier; optionally reduce interior light ranges/overlap (11 lights, range 11–16) |
| R-05 | MEDIUM | Visual | Forward per-object light limit loses airlock/hub light pools | screenshots | Accept, or split large wall/ceiling meshes, or keep Forward+ for "High" tier |
| R-06 | MEDIUM | Input | Esc already used for cursor release; menus need Esc/E; no UI map | input asset | Add UI map, input-mode switching |
| R-07 | MEDIUM | Physics | 714 non-convex MeshColliders, duplicate terrain colliders; pickups need triggers | Project_Audit B-04 | Use simple sphere triggers for pickups; collider optimization later |
| R-08 | MEDIUM | Data | Collectible reachability for the 0.8 m diver capsule (cave hidden chamber, ship bridge/engine room, buried S4) unverified | positions §04 | Automated reach test per collectible before release |
| R-09 | LOW | Build | `Phase2Bench.cs` and test hooks ship in builds (inert without flag) | code | Wrap in `DEVELOPMENT_BUILD || UNITY_EDITOR` before release |
| R-10 | LOW | Process | Git repo has no commits | `git log` | Create a baseline commit (with user approval) before story work |

## 4. Audio & cinematic readiness (Section 9)

| Asset | Available | Evidence / note |
|---|---|---|
| Ocean ambience, lab ambience, alarm, power-failure, generator, breathing, footsteps, UI sounds, analyzer sounds | **NONE** – 0 `.wav/.mp3/.ogg` files; `Assets/OceanSecrets/Audio/` empty; 0 AudioSources in scene | filesystem + MCP |
| Audio listeners | Gameplay Camera (active) + Trailer Camera (inactive) | MCP |
| Intro camera sequences | **Available**: `TrailerCameraTour` (Catmull-Rom spline, auto-fit duration, look-at blending, collision avoidance), waypoint groups `01_StationInterior` (37 WPs), `02_ExitAndOrbit` (12) | scene |
| Ending camera sequences | **Available**: `11_FinalShowcase` (19 WPs, rises to y≈56 and returns to the station) | scene |
| Cinemachine / Timeline | Installed (6.6.0 / 6.6.0), **unused** | `Packages/manifest.json` |
| Dialogue / subtitle infrastructure | **NONE** (only `GameplayEvents.ShowMessage` one-line message) | code |

Recommendations (no downloads performed): use CC0 libraries (e.g. Freesound CC0 filter, Kenney audio packs, Sonniss GDC bundles – license check per file) or record/synthesize originals: underwater ambience = filtered brown noise + slow LFO; breathing = recorded regulator loop; alarm = synthesized two-tone square wave; UI = short sine blips. Subtitles: simple `SubtitleSequence` ScriptableObject (line, duration, speaker) displayed by one TMP panel.

## 5. Bugs, risks & dependencies (Section 10)

Confirmed = observed in project data. Hypothetical = future risk.

| ID | Severity | Kind | Evidence | Affected files | Gameplay impact | Recommended fix | Dependency |
|---|---|---|---|---|---|---|---|
| SG-01 | HIGH | Confirmed | Final `PC_Optimized` tier (SSAO off) never fully benchmarked; regression not re-run after Phase 2 | `QualitySettings.asset`, `PC_Optimized_*` | Unknown regressions/visual issues on the default tier | Run regression + benchmark; finish Phase 2 docs; release build | none |
| SG-02 | HIGH | Confirmed | No release build exists | `Builds/Windows/` | Nothing shippable | Build via `OceanSecrets/Build/Windows Release` | SG-01 |
| SG-03 | MEDIUM | Confirmed | HUD text overlaps at 1280×720 | `GameplayHUD` canvas | Readability | Rebuild HUD at 1280×720 reference | UI stage |
| SG-04 | MEDIUM | Confirmed | Story props have no colliders/triggers/scripts | `OceanSecrets_GameplayRoot/*`, `PowerActivationConsole` | Cannot be collected/used | Add trigger + Interactable subclasses | Mission/Inventory |
| SG-05 | MEDIUM | Confirmed | Real keyboard/mouse path never verified (hooks only) | `PlayerInputReader.cs` | Possible input bugs on release | Execute `Phase1_Manual_QA_Checklist.md` | none |
| SG-06 | MEDIUM | Confirmed | Forward tier loses wall light pools in airlock/hub | renderer assets | Atmosphere | Accept/tune or keep High tier | SG-01 |
| SG-07 | LOW | Confirmed | Player spawns in hub, story starts in lab | `Player` transform, `PlayerSpawn_Station` | Story start position | Add lab spawn marker; spawn from marker (audit B-21) | GameManager |
| SG-08 | LOW | Confirmed | Esc = cursor release, no pause | input asset | Conflict when menus arrive | UI map + pause state | UI stage |
| SG-09 | CRITICAL | Hypothetical | Power failure locks doors/airlock → soft-lock | — | Player trapped | Backup-power exemption + test | PowerFailure |
| SG-10 | HIGH | Hypothetical | Oxygen depletion far from refill | distances | Frustrating deaths | Generous O₂, refills, checkpoint respawn | Oxygen |
| SG-11 | HIGH | Hypothetical | Duplicate mission events (double pickup, re-trigger on load) | — | Broken progression | Idempotent objective IDs, collected-ID set in save | Mission/Save |
| SG-12 | MEDIUM | Hypothetical | Save/load inconsistency (airlock flooded, suit on, power off at save time) | — | Corrupt state | Save only at safe checkpoints (dry station, airlock DryReady) | Save |
| SG-13 | MEDIUM | Hypothetical | Collectibles unreachable for diver capsule | §04 | Progress blocker | Automated reachability test | Pickups |
| SG-14 | MEDIUM | Hypothetical | Flashlight culled or too costly in Forward | renderer | Dark areas unplayable / FPS drop | ForcePixel, no shadows, single light | Flashlight |
| SG-15 | MEDIUM | Hypothetical | Scene transitions (menu ↔ gameplay) re-trigger statics | Phase 1 statics | Duplicate registrations | Existing SubsystemRegistration resets + scene-load test | Menu |
| SG-16 | LOW | Hypothetical | Missing navigation in fog (visibility ≈ 20–40 m) | fog density 0.016–0.026 | Player gets lost | Compass + objective markers + map | Map |
