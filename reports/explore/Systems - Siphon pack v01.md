# Siphon pack v01 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL: numbers for Locked dir-siphon-pack-v01.** Buildable by Coder 2. Wreckers v01 stands.

## Answer first
- **A Siphon never hunts unprovoked.** Hurt one and up to 4 friends within 12 m turn on you for 8 s.
- **At most 8 are angry at once, and only 2 claw at a time** (25 per claw, every 2 s, 0.4 s tell).
- **At 1 hp a Siphon goes down**: one friend drops its sack and drags it home.
- **6 kills seen within 10 s, or half the raid dead = a rout**: they drop their sacks and run.
- **Raid 1 for a first-timer:** ~1-1.5 downs (was ~0.5-1), but less is lost, because a rout drops the loot.

## Rules + knobs
1. **Go home only when the yard is gone:** loot → wreck nearest → home when **no factory building is left** (Engine and trays excluded). This replaces wreckers v01's "nothing within 40 m". `siphon_home_when_yard_gone` 1.
2. **Provoked:** a Siphon hit by the Master (a shot, a bash, the wrench) turns **angry** at him. It **finishes a kneel first** (locked: a hit doesn't break the kneel). `siphon_anger_on_hit` 1.
3. **Friends join:**
   - When a Siphon turns angry, up to **`pack_join_max` 4** friends within **`pack_call_m` 12 m** that can see it turn angry too (nearest first).
   - Each Siphon calls only once (`pack_call_once` 1).
   - **`pack_angry_cap` 8** angry Siphons at most, across the whole raid.
   - Anger ends **`pack_angry_s` 8 s** after the Master last hit that Siphon or a friend near it. Then it goes back to work, still carrying its sack.
4. **Melee on the Master:**
   - The claw does 25 (locked fight numbers v1). It attacks within 1.6 m, every **`siphon_claw_period_s` 2.0**, with a **`siphon_claw_tell_s` 0.4** wind-up (a roll dodges it).
   - **`pack_melee_slots` 2**: only 2 claw at once; the rest circle at 3 m.
   - 2 in contact = 25 dps = **down in 4 s from full**. Good play: shoot from range, roll out of the circle, don't wake a crowd at close range.
5. **Downed / helped:**
   - The hit that brings a Siphon to **1 hp** (of 4) **downs it** instead (`siphon_down_hp` 1); the next hit kills it.
   - It lies **`siphon_down_s` 6** s.
   - The nearest friend that isn't angry, within **`pack_help_m` 10 m**, **drops its sack** (spilled loot) and **drags it home at ×0.5 speed** (`help_drag_mult` 0.5). One helper only.
   - If nobody comes in 6 s, it gets up with 1 hp and flees home.
   - **The cost to the pack:** the helper stops stealing, drops its loot and moves at half speed, which makes it an easy kill. A dragged Siphon that reaches home counts as escaped empty.
6. **Fear:**
   - A Siphon that **sees `fear_kills` 6 Siphon deaths within `fear_window_s` 10 s, within `fear_see_m` 25 m**, flees home.
   - **Rout:** when **`rout_share` 0.5** of the raid's Siphons are dead, every Siphon flees.
   - Fleeing Siphons **drop their sacks** (`flee_drop_loot` 1), ignore anger, and don't come back this raid. Fear beats rule 1.

## Raid 1 (24 Siphons, minute ~10) and RaidHeld
- **The first-timer** (35%, 270 rounds, v04 §8):
  - His first shots wake 4-8 angry Siphons. ~2-3 claws per crowd ≈ 50-75 hp, plus the Kindlers' ~110 → **~1-1.5 downs**.
  - Killing ~12 of 24 (half) routs the rest, and they drop their sacks. **Loot lost ~0-30** (was ~45), and wrecks 0-2.
- **The optimum player:** shoots at range and kills 6 in 10 s → a local fear. 0 downs, 0 lost.
- **RaidHeld:** stayed up, AND ≤ 34% escaped *with loot* (fleeing with a dropped sack and being dragged home don't count), AND ≤ 3 wrecked (wreckers v01 `raid_lost_wrecks` 3).
- **If a first-timer goes down ≥ 2 times in raid 1:** soften in this order: `pack_join_max` 4 → 3, then `pack_angry_cap` 8 → 6. **Never the claw.**

## Lock clashes
1. **lead-enemy-attacks-v01, "never hunts the Master":** replaced by dir-siphon-pack-v01. **It still never hunts unprovoked.** The corner claw (full sack, cornered) stays.
2. **Wreckers v01:** "a wrecker doesn't hit back" is now wrong. The wrench provokes too, so a dry first-timer wrenching wreckers meets ≤ 2 claws at a time. Still survivable with rolls.
3. **The kneel lock:** kept. Anger starts when the kneel ends.
