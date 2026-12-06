# Siphon wreckers v01 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL: numbers for Locked sys-siphon-take-ore (19:13).**
- **The rule:** Siphons take the nearest loot; with nothing left to steal, they wreck the nearest factory building.
- **Never the Master.** The Engine and its trays are not a building here (I agree with the Lead's reading: the warm-ring lock's "no dead save" needs the Engine standing).

## Answer first
| Question | Answer |
|---|---|
| **Unanswered raid 1** | **~1:40 = the first-timer's yard is gone** (1 drill, 14 belts, 2 inserters, 1 chest). Raid 2's bigger yard goes in **~2:00** |
| **A player who fights** | Raid 1: **1-3 buildings lost** (a first-timer). The optimum player loses 0 |
| **Refund** | **None.** The building is gone and leaves a ruin to rebuild at full price (`ghost_on_death` 1). **Its contents spill as loot**, and the next Siphon takes them |
| **Age-out** | **No. Wreckers stay until killed.** They go home only when there's no loot and no building within `kindler_seek_m`-style reach (40 m) |
| **Turrets and walls** | **Like any other building, nearest first.** No effect on raid 1 (no wall before 10 kills, no turret before ~0:20). From raid 2 a wall across the lane is the nearest thing, so they chew it first: the wall buys time, Factorio's way |
| **Raid 1 at minute ~10 too hard?** | **No, if the wrench works on wreckers** (4 bashes; a wrecker doesn't hit back unless it's cornered with a full sack). A dry first-timer can still finish 2-4 wreckers by hand |

## 1. Numbers
**The Siphon:**
- Its wreck hit is separate from its claw on the Master (`fight_siphon_hit` 25 stays).
- **`siphon_wreck_dmg` 5, `siphon_wreck_period_s` 2.5 → 2 dps per Siphon** (Coder 2's placeholder 10 / 1.5 s = 6.7 dps would wipe the yard in ~30 s).

**Building hp** (Factorio's ratios × ~0.6; replaces the flat `building_hp` 25 for these kinds):

| Building | hp | One Siphon alone | 8 Siphons |
|---|---|---|---|
| Belt piece | **100** | 50 s | 6 s |
| Inserter | **80** | 40 s | 5 s |
| Drill | **200** | 100 s | 13 s |
| Chest | **150** (`chest_hp` 15 → 150) | 75 s | 9 s |
| Smelter / other machines | **200** | 100 s | 13 s |
| Turret | **300** (it shoots back) | 150 s | 19 s |
| Wall tile | **180** (`wall_hp` 60 → 180) | 90 s | 11 s |

The wall change keeps the Wall v3 intent ("a Siphon ~60-90 s alone, a pack of 8 ~8-11 s") at the new damage.

## 2. Unanswered, by the numbers
**Raid 1 (24 Siphons):**
- Loot at the face + line ≈ 24 ore + ~40 on belts and buffers, so ~8 Siphons fill their sacks and go home.
- **~16 wreck:** 16 × 2 dps × ~60% (walking, piling onto the same target) ≈ 19 dps.
- Yard ≈ 1,400 (belts) + 200 (drill) + 160 (inserters) + 150 (chest) = 1,910 hp → **~100 s**.

**Raid 2 (28 Siphons):** yard ~30 pieces ≈ 3,000 hp; ~20 wreck ≈ 24 dps → **~125 s**.

**The spills soften it a little:** a wrecked chest or belt drops loot, so some wreckers turn back into thieves and leave. That's honest, not a mercy rule.

## 3. First-timer check (M1 on one page v04 §8)
**Raid 1:**
- He kills ~16 of 24; ~6 leave with loot; **~2-4 wreck** for ~30 s while he finishes them (the last ones with the wrench).
- ≈ 2-4 × 2 dps × 30 s ≈ 120-240 hp → **1-3 belt pieces or an inserter.**

**Raid 2:**

| Clips crafted | Siphons killed | Wreckers | Buildings lost |
|---|---|---|---|
| 6 | ~15 | ~2-4 | **1-3** |
| 3 | ~5 | ~12 | **~5-7** (he wrenches for ~60 s) |

- With 3 clips it's hard, but not a wipe. The lesson is the same as v04: make clips.

**The optimum player:** holds the lane and kills the Siphons before the loot runs out. 0 lost.

## 4. Clashes and links to locks
1. **The raid-lost rule** (`raid_held_escape` 0.34; the bot calls a raid LOST on 1 building destroyed): with wreckers, every first-timer raid is "lost".
   - **Proposed [NL]:** held = stayed up, AND ≤ 34% escaped with loot, AND **≤ 3 buildings wrecked** (`raid_lost_wrecks` 3, new).
   - `strain_per_wreck` 5: keep.
   - **No card:** it's a telemetry label; nothing in play reads it since the spiral rest was cut.
2. **Frozen buildings ARE wreckable.** The warm-ring lock says the *cold* never destroys; raiders can.
   - A frozen yard has dead turrets and its items are loot, so COLD during a raid is the worst case. That's the brutal combo the director asked for (and "a cold Engine is easier to rob" in the kneel call).
   - **No clash.**
3. **lead-enemy-attacks-v01** ("thief only"): amended by the director in sys-siphon-take-ore. The "never hunts the Master" and the corner claw stay. **No clash.**
4. **Not a Locked row:** `building_hp` 25 / `chest_hp` 15 (Raid addendum B) and `wall_hp` 60 (Wall v3) are knobs only. Changing them needs no card.
5. **Out of M1:** `ranged_bld_dmg` 20 (the ranged raider) is tuned against a 60 hp wall. Re-check it when the ranged raider comes back.

**Knobs for Coder 2:**
- Siphon wreck: `siphon_wreck_when_empty` 1, `siphon_wreck_dmg` 5, `siphon_wreck_period_s` 2.5.
- Building hp: `hp_belt` 100, `hp_inserter` 80, `hp_drill` 200, `hp_machine` 200, `hp_turret` 300, `chest_hp` 150, `wall_hp` 180.
- Raid: `raid_lost_wrecks` 3; and `siphon_idle_leave_s` 12 applies only when no building is within 40 m.
