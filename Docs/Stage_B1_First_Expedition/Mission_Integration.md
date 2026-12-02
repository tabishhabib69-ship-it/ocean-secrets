# Mission Integration
| Stage id | Title | Objectives (id → completion source) |
|---|---|---|
| lab_briefing | Initial Research | brief.terminal → flag `terminal.research_checked` |
| exp1_prepare (sequential) | Dive Preparation | exp1.enter_airlock → `airlock.player_inside`; exp1.close_inner → `airlock.inner_closed_inside`; exp1.suit → `player.suit_on`; exp1.flood → `airlock.flooded`; exp1.open_outer → `airlock.outer_open`; exp1.exit → `player.in_ocean` |
| exp1_collect | Underwater Expedition | exp1.samples → ResearchSample × 5 |
| exp1_return (sequential) | Return to the Lab | ret.station → `player.in_station`; ret.suit_off → `player.suit_off`; ret.deposit → flag `analyzer.samples_deposited` |
| analysis | Sample Analysis | analysis.run → flag `analysis.interrupted` (Stage C) |

Condition objectives are evaluated only while they are the open objective (`StoryProgressBridge`: on airlock and suit events, plus a 5 Hz check). Nothing done before the briefing counts, and the airlock order is enforced.

**Order deviation:** the brief listed "equip suit" before "close inner door". The existing `AirlockSuitStation` rule requires the inner door to be closed (DryReady) before suiting up, so the order is enter → close inner → suit → flood → open outer → exit. The safety rules themselves are unchanged.
