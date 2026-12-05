# Coder 2 - swarm v02 (Swarmling behaviour + the swarm master in the Fight Gym)

Coder 2, Sat 5 Dec 2026. Branch `coder2/swarm-behaviour`, cut from main 6c1e9402. **Not merged.** The sha is in the mail to the Lead.
- **Briefs:**
  - the Lead: build A, then D, then B, then the fish split and the bee bite mark;
  - then the master, **Fight Gym only**, with Defend me as a living shield (the director confirmed it);
  - spec: Systems "Swarmling behaviour + swarm master v02".
- **Parked, not built:**
  - the master's place in the progression (first sighting, roamers, side boss raid, `master_debut_tier`);
  - any master in live raids;
  - the Caller summoning a master;
  - the escapee carry-over (`swarm_fled_carry`), which only matters in live raids.
- **Live raids are unchanged in their numbers:** raid 1 is still 40 loose Swarmlings with no master. They now behave as A + D + B. The fish split and the bite mark start from raid 2.

## 1. What a Swarmling does now (all knobs `swarm_*`)
| | What it does | Knobs |
|---|---|---|
| **A spacing** | They push off neighbours closer than 1.4 m. Each runs ±15% faster or slower. | `swarm_sep_m` 1.4, `swarm_sep_w` 1.5, `swarm_speed_var` 0.15 |
| **A weave** | Each weaves ±20° on its own phase. The weave fades out inside 3-9 m, so the bite lands. | `swarm_weave_deg` 20, `swarm_weave_hz` 0.5 |
| **A obstacle flow** | They look 4 m ahead and slide round solid buildings, keeping to one side (wall following). Boxed in for 2 s, they climb over at half speed. | `swarm_avoid_m` 4, `swarm_climb_after_s` 2, `swarm_climb_s` 1.5, `swarm_climb_mult` 0.5 |
| **A starlings** | Each aligns with its **7 nearest** neighbours, so the pack turns as one. Flankers on the way to their slot don't align. | `swarm_nn` 7, `swarm_align_w` 0.5 |
| **A flinch wave** | Shoot one and its neighbours within 2.4 m flinch outward. The farther ones flinch later (a ripple). | `swarm_flinch_m` 2.4, `swarm_flinch_s` 0.35, `swarm_flinch_lag_s` 0.08, `swarm_flinch_push` 5 |
| **D the lunge** | Inside 4 m: a **tell** (it stops, swells, glows orange, hisses) of 0.35 s. Then a **leap** at 13 m/s at the spot you stood on **when the tell began**, then a 0.8 s **recover** (slow, no bite). At most 4 lunge at once. | `swarm_lunge_m` 4, `_tell_s` 0.35, `_speed` 13, `_cd_s` 2.5, `_recover_s` 0.8, `_bite` 1 (x `fight_swarm_hit`), `_max` 4 |
| **B flank** | 40% of a pack take a slot 70-160° off the direct line, 9 m out, then collapse in inside 6 m. | `swarm_flank_share` 0.4, `_min_deg` 70, `_max_deg` 160, `_r_m` 9, `swarm_collapse_m` 6 |
| **Fish split** | Sprint (over 5.6 m/s) into them, and those within 5 m of your run line are pushed aside. They close in behind you. They don't lunge while parting. | `swarm_split_from_raid` 2, `swarm_split_speed` 5.6, `swarm_split_r_m` 5, `swarm_split_push` 9 |
| **Bee bite mark** | A bite marks that player for 3 s. Swarmlings within 14 m drop their flank slot and come straight in. It's per player (co-op), so solo it reads as "a bite pulls the flankers in". | `swarm_mark_from_raid` 2, `swarm_mark_s` 3, `swarm_mark_m` 14 |

- **Placeholders:**
  - the lunge hiss is `Sfx.Squeal`, limited to one every 0.12 s;
  - the tell glow is orange emissive;
  - burrow dirt is a brown mound.
  - Sound and Art cues come later through the Lead.

## 2. The swarm master (Fight Gym only)
- **In the Gym (F4), Swarm arena:**
  - **master+40 @30 / @45 / @60** spawns a master and its brood.
  - **order now** forces Rush, Defend me, Split or Burrow.
  - A status line shows the master's hp, its order and any pending tell, how many of the brood are linked, the guards, and the kills, fled and lunge counts.
- **Body (grey box):** a 2.5 m capsule with a bone-coloured front plate and a crest.
  - The crest pulses slowly, then flashes fast through every order's 0.6 s tell. The call is a placeholder `Sfx.Squeal(true)`.
- **Leads from the back:** it holds 22 m from you and drifts round at 6°/s. Brood within 30 m is linked; the rest run on instinct (A + D + B).
- **Health:** hp 40, and front hits do x0.5 (within 60° of its facing).
- **Locusts:** brood within 10 m of it run x1.1.

| Order | Trigger | What the brood does |
|---|---|---|
| Surround | the default, and the 5 s cycle | 50% of the linked brood re-take flank slots on the master's side |
| Rush | the cycle, or **you reload** within 25 m | straight in at x1.15 for 3 s, no flanking |
| Split | **you sprint at it** (within 35°, 18 m) | the brood parts 7 m wide round your run line for 2 s |
| Burrow | every 12 s | the 6 linked Swarmlings farthest from you dive, then come up 10-14 m **behind** you after 1 s underground + a 1 s dirt tell |
| **Defend me** | it's hit (8 s cool-down) | the **living shield**, below |

**Defend me, the living shield** (my knob names; I'll line them up with Systems' names later):
1. **The guards:** 33% of the linked brood, plus everyone within 10 m of the master. They rear up 1.8 m in a **240° arc** at 3.5 m between it and you, and the arc turns to face you. **They block bullets** (an upright capsule). **Its back stays open**, so flank it.
2. **The burst:** come within **10 m** and every guard lunges at once (each with the normal tell, so it's dodgeable). Then they **reform**. 2.5 s between bursts.
3. Guards **don't bite** while guarding. Only the burst's lunges bite.
4. It lasts **5 s**, then an **8 s cool-down**. While it lasts, the master backs off to 27 m at 6 m/s.

- **Knobs:** `master_guard_share` 0.33, `master_guard_near_m` 10, `master_guard_m` 3.5, `master_guard_arc_deg` 240, `master_guard_h_m` 1.8, `master_guard_s` 5, `master_defend_cd_s` 8, `master_burst_m` 10, `master_burst_cd_s` 2.5.

- **Death:** a 3 s **frenzy** (red, x1.3 speed, the lunge cool-down drops to 0.8 s and comes at once), then the brood **flees** at 8 m/s.
  - A fleer you shoot counts as a kill.
  - One past 45 m from you has escaped.
  - Telemetry: `master_killed` (time since its first order, distance, guards alive, side or front) and `swarm_flee`.
- **Other knobs:** `master_hp` 40, `_front_mult` 0.5, `_speed` 4.5, `_hurt_speed` 6, `_keep_m` 22, `_hurt_keep_m` 27, `_drift_dps` 6, `_link_m` 30, `_order_s` 5, `_tell_s` 0.6, `_surround_share` 0.5, `_rush_s` 3, `_rush_mult` 1.15, `_rush_reload_m` 25, `_split_m` 18, `_split_s` 2, `_split_r_m` 7, `_burrow_s` 12, `_burrow_n` 6, `_burrow_min_m` 10, `_burrow_max_m` 14, `_burrow_travel_s` 1, `_burrow_tell_s` 1, `_frenzy_s` 3, `master_brood` 40, `swarm_push_m` 10, `swarm_push_mult` 1.1, `swarm_frenzy_speed` 1.3, `swarm_frenzy_lunge_cd_s` 0.8, `swarm_flee_speed` 8, `swarm_flee_gone_m` 45.
- **Telemetry:** `master_order` (type, trigger), `master_guards`, `master_burst`, `master_burrow`, `master_killed`, `swarm_flee`, `swarm_lunge_bite` (from_deg, frenzy).

## Checks (Play mode, Fight Gym, editor on this PC, god mode)
| Check | Result |
|---|---|
| A: 40 running in | nearest neighbour 1.95 m on average; heading order 0.93 (they flow as one) |
| A: the flinch | one hit in the pack: 4 flinch |
| D: standing still for 5 s | 13 lunges, 11 bites |
| D: the dodge | a 3 m sidestep during the tell: **0 bites**. Standing still: 1 bite |
| B: 40 at 30 m, within 12 m of you | at 4 s: front 28, right 5, back 4, left 0. **At 6 s: front 10, right 9, back 12, left 9** |
| Master | holds 22.4 m. Orders cycle (Rush came 5 s in) |
| Defend me | a front hit of 2 does 1. 14 guards ring it. **A shot at the master hits a GUARD** |
| The burst | walk in to 8 m: 1 burst, 14 lunges |
| Death | killed side-on, then a 3 s frenzy, then 40 flee. 37 escaped within 6 s |
| Burrow | 6 dive and come up ~11 m behind you |
| Perf | 120 alive + a master: the swarm sim costs **0.34 ms a frame** (it was 0.085 before behaviour). Editor ~80 fps on this PC, not the director's PC |
| Edit-mode tests | 54 passed, 0 failed |
| Tutorial | PASS |
| bot20 | below |

## Files
- **Mine:** `Swarm.cs` (rewritten), `SwarmMaster.cs` (new), `FightGym.cs` (the master row), `Fight.cs` and `TurretFire.cs` (1 line each: the bash and turrets skip burrowed Swarmlings), `knobs.csv` (76 rows appended, no duplicates).
- **No shared-file hooks.**

## Not done / notes
- **Systems' knob names for Defend me:** I used my own; I'll line them up later.
- **Placeholder sound and glow** throughout: Sound and Art cues via the Lead.
- **The bot doesn't dodge lunges or fight Swarmlings.** That's Coder 1's BotPlayer, so the bot's raid-1 downs measure the swarm against a bot that doesn't fight back.
- **The master doesn't path round buildings** (the Gym is flat). It will need obstacle flow before it goes into a real base.
- **Not played by a human.**

## bot20 (seeds 1-3; the previous run, on fight-feel, in brackets)
| Seed | Raid 1 | Killed | Ore lost | Downs | Lunge bites | Gun hits | Ships |
|---|---|---|---|---|---|---|---|
| 1 | LOST | 4/13 (6) | 40 (19) | **21** (18) | 168 | 27/135 | 5 (4) |
| 2 | LOST | 7/13 (10) | 40 (10) | **21** (10) | 172 | 36/135 | 4 (5) |
| 3 | LOST | 10/13 (9) | 24 (22) | **12** (20) | 119 | 50/135 | 5 (5) |

- **Downs in raid 1:** 18 on average (was 16), against the 0.5-1 target.
  - The bot doesn't fight Swarmlings or sidestep lunge tells; that's Coder 1's BotPlayer.
  - So these numbers say "the swarm is harder", not how a player fares.
  - Not softened.
- **No master events in any bot run** (`master_*` = 0): the live raids are master-free, as briefed.
- **Raid 2 on seeds 2-3:** 21 Swarmlings, as before.

## Pass 2: the shield knobs use Systems' v02 §3.5 names (Lead, Sat 5 Dec)
- **Renamed or replaced:**
  - `master_guard_s` 5 → `master_guard_s_min` 4 / `master_guard_s_max` 6 (each ring lasts a random time in that range);
  - `master_defend_cd_s` → `master_guard_cd_s` 8;
  - `master_guard_arc_deg` 240 → `master_guard_bunch` 0.6 (the ring covers 0.6 of the circle, 216°, centred toward you);
  - `master_burst_cd_s` → `master_burst_tell_s` 0.35 + `master_burst_reform_s` 1.5 (guards reform 1.5 s after the leap; no new burst before).
- **New:**
  - `master_guard_block` 1 (guards block bullets);
  - `master_guard_bite` 0 (guards don't bite while guarding);
  - `master_guard_turn_dps` 25: the ring turns toward you at only 25°/s.
- **Kept:** `master_burst_m` 10, plus `master_guard_share`, `_near_m`, `_m` and `_h_m`.
- **My reading of `master_guard_bunch`:** the arc's share of the circle. Systems' commit 0dcbb1ef wasn't on origin when I checked, so this is to confirm.
- **Check** (Play mode, the master held still): step 90° round at 15 m.
  - In 1 s the ring turned 25°, and **a shot reached the master**.
  - After 3 more s it had turned the full 90°, and a shot hit a guard.
  - So a flank buys you about 3 s on the open side.
- Tests 54/0. Tutorial PASS. No bot20 for this (a knob rename, per the Lead).

## Pass 3: the ring as Systems wrote it (spec 0dcbb1ef)
- **The ring is a full circle** at `master_guard_m` 3.5.
  - `master_guard_bunch` 0.6 = the share of the guards on your half; the rest sit thin on the far half.
  - The ring still turns toward you at only 25°/s.
  - (This replaces my pass-2 reading of bunch as the share of the circle the ring covers.)
- **Guard count:** `master_guard_share` 0.33 of the linked brood guards, the nearest to the master first (14 of 40). The rest keep following orders.
  - I dropped my `master_guard_near_m` (everyone within 10 m guarding too), per the Lead's message.
  - Note: the spec's §3.1 line still says "plus everyone within 10 m".
- **New knob:** `master_guard_hit_r_m` 0.45, a guard's hit radius (it was hard-coded).
- **Check** (Play mode, master and ring held still): 14 guards, 9 on your half and 5 on the far half.
  - Aimed shots at the master from 15 m (63 aim points across its body) that reach it:

| Angle off your side | 0° | 45° | 90° | 135° | 180° |
|---|---|---|---|---|---|
| Shots through | 22/63 (35%) | 24/63 | 43/63 | 63/63 | 30/63 |

- **For Systems:** at these numbers your half isn't a solid wall. About a third of aimed shots slip between 8-9 guards spread over 180° at 3.5 m.
  - The far side is easier (up to 100% at 135°, ~50% straight behind, where one guard stands dead centre).
  - If "break the ring" should be the only way through on your side, raise `master_guard_hit_r_m` (~0.7 closes it), `master_guard_share`, or `master_guard_bunch`. I haven't changed any of them.
- Tests 54/0. Tutorial PASS.

## Pass 4: Systems' ring call (hit radius 0.7)
- **Hit radius:** `master_guard_hit_r_m` 0.45 → 0.7 (a Swarmling's body). Guards are now drawn the same width.
  - Unchanged: share 0.33, turn 25°/s, far-centre guard.
- **Slots stay fixed** for the whole shield.
  - A guard's slot (`GuardK`) is set once when Defend starts and moves with the agent when the arrays compact. A killed guard leaves a real hole; nobody refills it.
- **Check method fix:** my pass-3 check fired 2.5 s after Defend, while the far guards were still walking in (up to 6 m off their slots).
  - By 3.5 s every guard is within 0.36 m of its slot. The check now waits 4 s, and the numbers repeat exactly run to run.
  - The pass-3 table was taken too early, so treat it as noise.
- **Ring check** (master held still, 15 m, 63 aim points, 3 runs each, identical):

| Bunch | Near / far guards | 0° | 45° | 90° | 135° | 180° |
|---|---|---|---|---|---|---|
| 0.6 | 8 / 6 | 0/63 (0%) | 0/63 | 9/63 | **0/63 (0%)** | 21–24/63 |
| **0.7** | 10 / 4 | **0/63 (0%)** | **0/63** | 9–12/63 | **63/63 (100%)** | 63/63 |

  - At 0.6, 135° misses the target: with 6 far guards, one sits on the 135° line. So, per Systems' rule, `master_guard_bunch` goes **0.6 → 0.7**, not a smaller radius. At 0.7 the far slots are 112.5/157.5/202.5/247.5°, so 135° and 180° are open lanes.
  - **Hole check (bunch 0.7):** killing the guard nearest the 0° slot (at ±9°) opens 0° to 9/63 (14%) and the shot at the dead guard's own angle to 15–16/63. The other 13 guards hold their slots.
- Tests 54/0. Tutorial PASS.
