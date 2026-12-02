# 03 — Existing Gameplay Status

Evidence: source code, Gameplay-scene MCP queries (2026-11-14), `Screenshots/Phase1/regression_phase1hook_run3/run4.txt`, `Docs/Phase_1_Stabilization/*`, `Docs/Phase_2_Performance/raw/*`.

"Tested" = automated **hook-driven** test (PlayerInputReader test hooks) unless stated. Real keyboard/mouse = **UNVERIFIED** everywhere.

## 1. Phase completion

### Phase 1 — Stabilization
| Task | Status | Evidence |
|---|---|---|
| Input lifecycle (runtime InputAction clone, enable/disable/destroy, self-heal) | COMPLETE | `PlayerInputReader.cs`; lifecycle runs 1–5 |
| Static-state handling (resets + domain/scene reload enabled) | COMPLETE | `Interactable/WaterEnvironment/EnvironmentZone/GameplayEvents` resets; `EditorSettings` reload on; run4 `domainReloadWasDisabled=False` |
| Interaction line of sight / side rules | COMPLETE | `Interactable.IsEligible`, `AirlockPanel.side`; E1–E5 PASS |
| Airlock door safety (opening + closing sweep) | COMPLETE | `AirlockDoor.cs`; D1–D11 PASS |
| Environment detection (`WaterEnvironment.TryGetSurface`) | COMPLETE | C#.11/.18 PASS |
| Regression suite | COMPLETE for Phase 1 config (159/0) · **UNVERIFIED after Phase 2** | run4 log; not re-run since quality tier change |
| Manual testing (real keyboard/mouse) | NOT STARTED (checklist exists, no recorded results) | `Phase1_Manual_QA_Checklist.md` |
| Device-level input automation | BLOCKED (Editor not focused → injected events dropped) | Phase 1 test results |

### Phase 2 — Performance & Build
| Task | Status | Evidence |
|---|---|---|
| Baseline (8 locations, standalone dev build, 1280×720) | COMPLETE | `raw/bench_before_run1/run2_*` |
| Bottleneck isolation | COMPLETE | `raw/bench_v_*`, `w_*`, `x_*` |
| Optimizations applied | PARTIAL | New `Assets/Settings/PC_Optimized_RPAsset.asset` + `PC_Optimized_Renderer.asset` (Forward, 8 lights/object, 1024 shadow map, SSAO **off** in final state); QualitySettings level `PC_Optimized` (Standalone default, editor current); `bakeCollisionMeshes=1` |
| Before/after FPS | PARTIAL | Measured for SSAO-downsampled tier (`after_run1/2`); final SSAO-off tier runs `final_after_run1/2` **incomplete** (no summary files) |
| Lighting changes | NOT STARTED (no scene light edits; cost bounded via renderer) | scene: 30 point lights unchanged |
| Shadow settings | COMPLETE in optimized tier (2048→1024) | `PC_Optimized_RPAsset` |
| SSAO | COMPLETE in optimized tier (off); original tier unchanged (on) | renderer assets |
| Collider optimization | NOT STARTED (terrain-collider-off test invalid: player fell) | `raw/bench_v_terrcol_log.txt`; 714 MeshColliders unchanged |
| Final Windows build (`Builds/Windows/OceanSecrets_Phase2`) | NOT STARTED | folder absent; only dev benchmark builds |
| Build launch verification | PARTIAL – dev builds launched & ran benchmark, 0 console errors | player logs |
| Regression after Phase 2 | NOT STARTED | — |
| Visual comparison | PARTIAL – screenshots captured (`raw/shots_*`), no write-up; airlock teal light pools visibly lost under Forward | shots |
| Phase 2 reports | NOT STARTED | `Docs/Phase_2_Performance/` has raw only |
| Build Settings → gameplay scene only | COMPLETE | `EditorBuildSettings.asset` |
| Protected scenes unchanged | COMPLETE | MD5 equal to `Backups/Phase2_Performance/protected_scene_hashes.txt` |

## 2. Feature status

Legend: Impl = implemented in code · Scene = attached/configured in Gameplay scene · Test = automated evidence.

### Player
| Feature | Impl | Scene | Test | Limitations | Script |
|---|---|---|---|---|---|
| Scientist walk 1.3 m/s / run 3.4 m/s | Yes | Yes | PASS A4/A9 | Real-key untested | `PlayerController.cs` |
| Diver walk (dry chamber / flooded / seabed) | Yes | Yes | PASS C#.5/.12/.20 | | same |
| Swimming (2.0 / 3.6 m/s) | Yes | Yes | PASS C#.14/.21 | Clamped 0.7 m below y=30 (no surfacing) | same |
| Ascend (Space) / Descend (L-Ctrl) | Yes | Yes | PASS C#.23 | | same |
| Walk/Swim toggle (G) with rules (min depth 1.8 m, floor reach) | Yes | Yes | PASS C#.6/.19/.24/.25 | Diver only | same |
| Ground detection (CharacterController + probes) | Yes | Yes | PASS A11/C#.20 | | same |
| Seabed clearance 1.5 m | Yes | Yes | PASS C#.22 | | same |
| Environment restrictions (no swim in dry areas) | Yes | Yes | PASS C#.6 | | same + `WaterEnvironment.cs` |

### Character
| Feature | Status | Evidence |
|---|---|---|
| Scientist model (`Visual_Lab`, Survivalist rig, `Scientist_Lab_Animator`) | COMPLETE | scene query |
| Diver model (`Visual_Diver`, 18 skinned parts, `Survivalist_Diver_Animator`) | COMPLETE | scene query |
| Switching (`TrySetAppearance`, suit station in dry chamber) | COMPLETE | C#.5/.33 |
| Animations: idle/walk/run, tread/swim/fast swim | COMPLETE | A2/A4/A9/G3 |
| Interaction/pickup/typing/repair animations | **NOT STARTED** (no clips) | Animations folder |
| Turn-in-place (TurnLeft/Right) | PARTIAL – states exist, never triggered | audit B-11 |
| Suit state persistence | In-memory only (no save) | — |

### Camera
| Feature | Status |
|---|---|
| Third-person follow + smoothing | COMPLETE (A8) |
| Mouse look (Look action ×0.12) | Implemented; real mouse **UNVERIFIED** |
| Collision (sphere cast) | COMPLETE (G1, G2) |
| Cursor lock (Esc release / click relock) | Implemented; **UNVERIFIED** with real mouse |
| Indoor/outdoor pitch limits (lab −35..65°, diver −80..80°) | COMPLETE |

### Airlock
| Feature | Status | Evidence |
|---|---|---|
| Inner door (`Door_Airlock_Inner`) / outer gate (`Door_MainEntrance`) | COMPLETE | D2, C#.17 |
| Interlock (never both open) | COMPLETE | F2 violations=0 |
| Flood/drain 7 s + 0.8 s seal | COMPLETE | C#.10/.31 (7.8 s) |
| Water level visual (`Airlock_WaterVolume`) | COMPLETE | C#.9 |
| Suit station (chamber only, dry) | COMPLETE | E1, C#.4 |
| Status lamps (4) | COMPLETE | C#.11/.32 |
| Obstruction safety | COMPLETE | D1–D9 |
| Backup-power concept | **NOT STARTED** | — |
Note: `Door_Airlock_Outer` (static mesh at x=-1.5) is a decorative leaf; the functional outer door is `Door_MainEntrance`.

### Interactions
| Feature | Status |
|---|---|
| E interaction, nearest eligible | COMPLETE (E1–E5) |
| Prompts (HUD `PromptText`) | COMPLETE |
| Range / side / LOS / wall blocking | COMPLETE (10-position matrix) |
| Generic object eligibility (`CanInteract`, `IsAccessible`) | COMPLETE – extensible |
| Hold-to-interact, multi-step, item-requirement checks | NOT STARTED |

### Environment
| Feature | Status |
|---|---|
| Dry station (zones Main/DivePrep/Electrical, dry volume) | COMPLETE |
| Flooded airlock (zone + tint) | COMPLETE (C#.13) |
| Open ocean (fog ExpSquared, underwater skybox, volume) | COMPLETE |
| Lighting (30 point + sun) | COMPLETE visually; expensive (see 06) |
| Water visuals (airlock cube, ocean surface y=30 shader) | COMPLETE; human visual sign-off pending |

## 3. Missing functionality (summary)
Game state, missions/objectives, collectibles logic, inventory, oxygen, analyzer/research UI, power states, flashlight, map/navigation markers, score/time/rank, save/load, menus/pause/settings, audio (all), cinematic sequencing, ending.
