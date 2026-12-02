# 01 — Master Project Audit (Story-Driven Gameplay Readiness)

Audit date: 2026-11-14 · Unity 6000.6.2f1 · URP 17.6 · Input System 1.20 · Target: Intel UHD 620 / 8 GB / Windows 11
Mode: **READ-ONLY** (inspection via filesystem + Unity MCP read queries; no Play Mode, no builds, no benchmarks).

Status labels used throughout: **COMPLETE** · **PARTIAL** · **NOT STARTED** · **UNVERIFIED** · **CONFIRMED BUG** · **RISK (hypothetical)**.

---

## 1. Executive summary

Ocean Secrets is a **solid traversal/airlock vertical slice wrapped in a large, fully modelled environment**, but it is **not yet a game**: there is no game state, no missions, no collectibles logic, no inventory, no oxygen, no audio, no menus and no save system.

| Area | Readiness |
|---|---|
| Environment art (station, reef, cave, shipwreck, industrial zone, marine life) | **High** – all zones exist, are reachable and lit |
| Core player traversal (walk/run/swim/ascend/descend/G toggle/seabed clearance) | **High** – implemented, scene-integrated, 159/159 automated hook tests (Phase 1) |
| Airlock + suit switching + interaction framework | **High** – deterministic state machine, interlock, LOS-validated interactions |
| Story gameplay (missions, samples, analyzer, power failure, flashlight, repair, oxygen, map, score) | **Very low** – only *visual* props and *marker transforms* exist |
| Presentation (splash, menu, pause, settings, save, ending) | **None** |
| Audio | **None** (0 audio files in the project) |
| Performance on UHD 620 | **PARTIAL** – optimized quality tier exists and measured 26–66 FPS, but the final tier configuration was changed after the last full measurement |

**Estimated overall story-game readiness: ~25 %** (environment + traversal ≈ done; all narrative/game-state systems absent).

## 2. Phase status (detail in 03 and 06)

### Phase 1 — Stabilization: **COMPLETE (automated) / PARTIAL (manual)**
- Input lifecycle, static resets, LOS interaction, door safety, airlock validation, EnvironmentZone cleanup: implemented (`Docs/Phase_1_Stabilization/`).
- Last regression: `Screenshots/Phase1/regression_phase1hook_run4.txt` → **159 pass / 0 fail / 0 console errors**, domain reload enabled.
- Real keyboard/mouse path: **UNVERIFIED** (hook-driven only; manual checklist never executed and recorded).
- **Not re-run after Phase 2 settings changes** → current regression state **UNVERIFIED**.

### Phase 2 — Performance & Build: **PARTIAL (interrupted)**
- COMPLETE: baseline profiling (8 locations, standalone dev build), bottleneck isolation (point lights under Forward+ / SSAO / shadow res), new `PC_Optimized` quality tier, Build Settings fixed to the gameplay scene, protected scene hashes unchanged.
- PARTIAL: before/after comparison (measured for the SSAO-downsampled tier; final tier later switched to SSAO OFF and its full 8-location runs did not complete).
- NOT STARTED: Phase 2 reports (`Docs/Phase_2_Performance/` contains only raw data + sweep scripts), final release build (`Builds/Windows/OceanSecrets_Phase2/` does not exist), collider optimization, post-Phase-2 regression, visual comparison write-up.

## 3. Major findings

1. **All story props already exist as art, none are interactive.** 5 research samples, 3 repair parts, 6 oxygen tanks, broken + repaired generator (repaired variant inactive), `PowerActivationConsole`, lab terminal/displays/specimen tanks, emergency light fixtures, 11 mission/entrance markers. They have **no colliders and no scripts**.
2. **Marker infrastructure maps almost 1:1 onto the proposed story** (`Mission01_PowerConsole`, `Mission02_Start/Completion`, `Mission03_Generator`, `MissionFinal_Start/Completion`, sample/repair/oxygen spawn markers, shark patrol, pressure hazards).
3. **Interaction framework is reusable** (`Interactable` → eligibility = range + side + line-of-sight; `PlayerInteractor`; `GameplayEvents.ShowMessage`; HUD prompt). New story objects can subclass `Interactable` with no framework changes.
4. **Lighting is the dominant GPU cost.** 30 realtime point lights; Forward+ baseline 11 FPS in the station; Forward/8-lights tier 26–29 FPS (station), 31–66 elsewhere. A blackout *reduces* cost; flashlight/emergency lights must stay within the per-object light budget.
5. **No presentation layer**: one canvas (HUD), no EventSystem, no UI map in the input asset, empty `Assets/OceanSecrets/UI`, `Fonts`, `Audio` folders.
6. **Cinematic tooling exists**: `TrailerCameraTour` (spline tour, 156 waypoints, 39 look-at targets) + Cinemachine 6.6 + Timeline 6.6 packages installed → intro/ending can reuse tour segments.
7. **Swimming is clamped below the ocean surface (y=30)**; whole map is submerged; story does not require surfacing (OK).
8. **Project hygiene**: git repo initialized with **zero commits**; 3 dev-only runners in gameplay folder; ~800 MB of benchmark builds in `Builds/` (git-ignored).

## 4. Top risks (full list in 06)
- **R-01 CRITICAL (future)**: power-failure soft-lock — airlock/doors must stay on backup power.
- **R-02 HIGH (confirmed state)**: Phase 2 left the editor and Standalone default on the new `PC_Optimized` tier (Forward renderer, SSAO off) without a regression or full benchmark of that final configuration.
- **R-03 HIGH (future)**: oxygen depletion + 7.8 s airlock cycle + long swims (cave ≈ 100 m away) → unfair deaths without refill/grace rules.
- **R-04 HIGH (future)**: GPU budget for flashlight/headlamp/emergency lights in Forward (8 lights per object).

## 5. Recommended order (detail in 07)
A Foundation (GameManager/Mission/Objective/Inventory/HUD v2, save-ready state) → B First Expedition (terminal, samples, analyzer) → C Emergency (power failure, flashlight, diagnostics) → D Repair Expedition (oxygen, map/markers, repair parts, generator) → E Ending (final research, score) → F Presentation (splash, menu, pause, settings, save/load, audio).
Pre-requisite "Stage 0": finish Phase 2 closure (regression on the final tier, full benchmark, release build) — 1 short session.

## 6. Report index
02 Asset inventory · 03 Gameplay status · 04 Story feasibility · 05 UI/UX · 06 Performance & risks · 07 Roadmap · 08 Feature matrix (CSV) · 09 Game flow · 10 Evidence index.
