# 10 — Audit Evidence Index

Evidence quality: **A** = measured/queried directly this audit · **B** = existing test log/report (verified file exists) · **C** = inferred from names/positions (not executed) · **U** = UNVERIFIED.

| Finding | Evidence source | Quality |
|---|---|---|
| Gameplay scene clean (not dirty), editor not playing, current quality `PC_Optimized` | Unity MCP query (EditorSceneManager, QualitySettings) | A |
| Scene roots, renderer/collider/light counts | MCP hierarchy dump | A |
| Samples/parts/tanks/generator/console have no colliders or scripts | MCP component listing under `OceanSecrets_GameplayRoot` | A |
| `Generator_Repaired_Visual` inactive, broken active at (−8, 0.5, 11) | MCP | A |
| 30 point lights (11 interior, 8 exterior, 11 cave), no shadows; sun soft shadows; console indicator light disabled | MCP light query | A |
| Interior light colours/intensity/range | MCP | A |
| Non-airlock door leaves are static; control/lab/generator reachable (linecasts clear, capsule stand tests free) | MCP Physics.Linecast / CheckCapsule (edit-mode) | A (geometry), C (actual walking) |
| Storage room path blocked by `Wall_Int_GeneratorStorage` on the tested line | MCP linecast | A (line only) / U (room access) |
| Humanoid bones `head`, `hand_r`, `hand_l` on both avatars | MCP Animator.GetBoneTransform | A |
| 714 MeshColliders / 161,829 collider triangles; 0 LODGroups/probes/particles/AudioSources/EventSystems; 1 Canvas | MCP | A |
| Fog ExponentialSquared, skybox `Underwater_Skybox`, no lightmaps | MCP RenderSettings | A |
| 0 audio files; empty `Audio/`, `UI/`, `Fonts/` | filesystem | A |
| Script inventory and line counts | filesystem `wc -l` | A |
| Packages (Cinemachine 6.6, Timeline 6.6, AI Navigation 2.0.14, Test Framework 1.8, ai.inference 2.6.1) | `Packages/manifest.json` | A |
| Input map contents (8 actions) | `OceanSecrets_Gameplay.inputactions` (Phase 1 binding dump) | B |
| Phase 1: 159/0, reload enabled | `Screenshots/Phase1/regression_phase1hook_run4.txt` | B |
| Phase 1 manual checklist not executed | absence of results in `Docs/Phase_1_Stabilization/` | B |
| Phase 2 baseline numbers | `Docs/Phase_2_Performance/raw/bench_before_run1_summary.csv`, `_run2` | B |
| Phase 2 optimized numbers (SSAO downsampled tier) | `raw/bench_after_run1_summary.csv`, `_run2` | B |
| Final tier (SSAO off) not fully measured | `raw/` has `player_final_after_run1/2.log` but no `bench_final_after_*_summary.csv` | A |
| Original tier in final build: 13.8–46.4 FPS | `raw/bench_final_control_origtier_summary.csv` (GRD disabled build-wide) | B |
| Forward tier visual loss (airlock wall light pools) | `raw/shots_w_base/2_AirlockClosed.png` vs `raw/shots_x_fwd8ssaods_sh1024/2_AirlockClosed.png` | B (visual judgement) |
| HUD text overlap at 1280×720 | `raw/shots_w_base/1_StationInterior.png` | B |
| Terrain-collider-off makes player fall | `raw/bench_v_terrcol_log.txt` (camera y −6.4 at ocean) | B |
| No release build; 3 dev benchmark builds | `Builds/Windows/` listing, `Builds/_last_build_result.txt` | A |
| Build Settings = gameplay scene only | Phase 2 action + `EditorBuildSettings.asset` | B |
| Protected scenes unchanged | MD5 vs `Backups/Phase2_Performance/protected_scene_hashes.txt` | A |
| Git repo exists, no commits | `git log` ("does not have any commits yet") – Phase 2 session | B |
| Previous audit bug list B-01…B-23 | `Docs/Project_Audit/Bugs_And_Risks.md` | B |
| Distances / swim times | computed from marker coordinates and `swimSpeed` 2.0 / `fastSwimSpeed` 3.6 | C |
| Collectible reachability for diver capsule | not tested | U |
| Real keyboard/mouse behaviour | not tested | U |
| Visual quality of water/tint/lamps (human) | screenshots only | U |
| Cave/shipwreck interior navigability for player | camera tour passes through (tour has collision avoidance), player not tested | C/U |

## Unverified assumptions (explicit)
1. Story collectibles are reachable by the 0.8 m-tall, 0.36 m-radius diver capsule.
2. The final `PC_Optimized` tier (SSAO off) performs ≥ the measured SSAO-downsampled tier.
3. Phase 1 regression still passes under the Forward renderer tier.
4. Storage room is enterable.
5. `PowerActivationConsole` placement (−6.9, 0.5, 3.3) is accessible from the control room side (marker at −5.4, 0.5, 3.3 suggests yes).

## Read-only compliance
See the final section of the chat response; verification performed with a timestamp marker created in the session scratchpad before the audit started (`find -newer`).
