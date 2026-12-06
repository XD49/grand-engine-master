# M1 raid retune v02: harder, not earlier (Systems)
Systems Designer, Sun 6 Dec 2026. **PROPOSED** unless a row says LOCKED/APPROVED. This is the ROADMAP NOW item "M1 numbers: the raid retune, harder not earlier".

> **12-06 13:15 update:** the M1 roster is now Siphon + a Kindler pair + Swarf, then Kindler packs (the Lead's working assumption). §3's Caller, ranged raider and Knocker rows are out of M1; the re-cut raid sizes are in `Systems - M1 on one page v01.md` §2. §1, 2, 4, 5 and 7 still stand.

**The rule this sheet follows (director 12-05):** start hard. **100% = the stage's optimum**: a perfect defence at that point only just holds, and everything else loses something.

**What exists already:**
- `reports/explore/Systems - Fight specs E3 ammo turrets v01.md` (12-05) has E3a-h and the §15 hard start. The director approved E3a-h with the playtest plan on 12-05.
- This sheet doesn't repeat those rules. It does four things:
  1. shows what is on `main` today;
  2. closes the "not earlier" gap;
  3. gives the raid-by-raid sizes needed to switch the Caller and the ranged raider on (`caller_in_raids` / `ranged_in_raids` are 0 "until the director approves raid sizes");
  4. cuts the last mercy and gift knobs.

---

## 1. Where it stands on `main` (5de2841c knobs.csv)
| Part | Approved | On main? |
|---|---|---|
| §15 hard start: Siphon 6.5 m/s, bash 1, evo 25 / 0.7, raid gap ≤ 8 min, 16 Swarmlings in raid 1 | yes (12-05) | **partly.** Siphon speed, evo, gap: yes. `start_clips` is 6 (the director's later number). The `coder2/*` branches hold the rest |
| E3a arrive together (2 groups, 20-40 s) | yes | **no**: `first_raid_groups` 6, `raid_span_min_s` 60 |
| E3b no mercy (no hold, no shrink, no softeners) | yes | **no**: `wave_hold_strain` 80, `wave_shrink` 0.3, `first_raid_hunter_dmg_mult` 0.75 |
| E3c more/tougher (24 Siphons + 5 Glowplugs, Siphon hp 4, points ×1.8) | yes | **no**: `first_raid_siphons` 10, `first_raid_hunters` 3, `fight_siphon_hp` 3, no `raid_points_mult` |
| Caller / ranged raider in live raids | waiting for raid sizes (§3) | **off** (0 / 0) |

**So:**
- The raid on main is still the soft 12-04 raid, with a faster Siphon.
- E3a/b/c are knobs only, plus one multiplier. They should go in as **one push**, so the next bot and human runs see the whole hard raid and not half of it.

## 2. "Not earlier": close the gap
- **Locked:** `first_raid_by_min` 12. The first raid comes by minute 12 even if Noise is low.
- **The gap:** `first_raid_min` is **4**. If a player ships fast, Noise reaches 100 and raid 1 can land at minute 4-6. That is "earlier", which the director ruled out.

| Knob | Now | New | Why |
|---|---|---|---|
| `first_raid_min` | 4 | **10** | Raid 1 lands between 10:00 and 12:00, whatever you ship |
| `smelt_raid_max_gap_min` | 8 | 8 (kept) | After raid 1 the clock is the gap cap, or Noise if you ship faster |

## 3. Raid sizes, raid by raid (the Caller and ranged switch-on)
- Points: Siphon 1, Glowplug 2, Knocker 14, Swarmling 0.25, Caller 4, ranged 5 (E3c).
- Times are for an average shipper on the 8-min cap; a faster shipper meets each raid sooner.
- Evolution (grown raiders) runs on top, from 25 points.

| Raid | ~Time | Points | Siphons | Glowplugs | Knocker | Swarmlings | Caller | Ranged | What's new for you |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 0:10-0:12 | **38** | 24 | 5 | - | 16 | - | - | A real fight with the pistol only (E3c + §15 #10) |
| 2 | ~0:20 | 44 | 24 | 5 | - | 24 | **1** | - | The Caller: kill it in 6 s or the next raid grows (`caller_from_raid` 2, as built) |
| 3 | ~0:28 | 50 | 20 | 6 | **1** | - | 1 | - | First Knocker in a raid (it goes for turrets first; turrets land ~0:20-0:25) |
| 4 | ~0:36 | 54 | 20 | 6 | - | 32 | 1 | **2** | The ranged raider: it outranges your turrets, so you must leave the wall |
| 5 | ~0:44 | 60 | 18 | 6 | 1 | 24 | - | 2 | Knocker + shelling together |
| 6+ | ~0:52 on | shipping formula ×1.8 | | | 1 per 2 raids, then every raid (nest timers) | | 1-2 | 1-3 | The curve from E3c: 70-85 at ~1:20, 80-95 at ~1:45 |

**Rules for the code (knobs or Director.cs):**
- `caller_in_raids` 0 → **1**, from raid 2. At most 1 Caller per 30 points.
- `ranged_in_raids` 0 → **1**, `ranged_from_raid` (new) **4**. At most 1 per 25 points, cap 3. Why raid 4: by then the turrets are in, and the ranged raider exists to punish a player who hides behind them.
- **Swarmlings:** in every raid without a Knocker. A Knocker raid swaps its Swarmlings for the Knocker, so each raid has one headline.

## 4. Is it hard enough? The 100% = optimum check
**Raid 1, pistol only:**
- Clearing it takes 24 × 4 + 5 × 6 + 16 × 1 = **142 hits**. With ladder B on (Glowplug 10 hp) it's 162.
- **The supply:** `start_clips` 6 × `clip_rounds` 45 = **270 rounds**.

| Player | Accuracy | Rounds needed | Clips | Result |
|---|---|---|---|---|
| **Optimum (100%)** | 70% (a clean human under fire) | ~205-230 | ~5 | Holds on the start stock **with ~1 clip spare**, and only if they also stand at a choke and keep the Siphons off the feed |
| Good | 55% | ~260-295 | ~6-7 | Must hand-craft 1-2 clips before 0:12, or lose ore |
| Average | 40% | ~355-405 | ~8-9 | Must have crafted ~3 clips (3 iron bars); otherwise the raid is lost: ore stolen, a building broken |

**Pass marks (the stage optimum, not average comfort):**
- **Human:** an optimum player holds raid 1 with **0 ore lost and ≤ 1 down**. A first-time player loses something. That's correct, and nobody softens it.
- **Bot (PC1):** raid 1 = **0.5-1 down** per run (§15 #1); raids 2-6 = 0.3-0.6. The 12-05 bot20 run, at partial hardness, already lost raid 1 in 2 of 3 runs, because the bot doesn't turn to fight Swarmlings or hunt Callers (BotPlayer, Coder 1's file). **Until the bot fights properly, it can't judge "too hard".** It can only judge "too easy" (a lost raid 0 times in 7 = too easy).
- **If it is too hard (human):** soften in this order, one at a time: §15 #3 (half-clip drop) → the Swarmling speed 7.0 → raid 1 Siphons 24 → 20. Never the first-raid time.

## 5. Cut the last mercy and gifts (no gifts, director 12-04; no mercy, E3b)
These three weren't in E3b; they are the same kind of thing.

| Knob | Now | New | Why |
|---|---|---|---|
| `raid_bounty_x3` | 0.1 | **0** | A 1-in-10 triple prize is a luck roll. Omens and gifts are cut, so this goes too |
| `raid_bounty_min` / `_max` | 8 / 16 | **0 / 0** ★, or keep 8/16 | Factorio pays nothing for surviving a raid. Holding is its own reward (you kept your ore). ★ cut |
| `spiral_rest_s` | 240 | **0** | A 4-min free rest after you lose a quarter of your base is mercy. The rest of shape B stays: `relax_s` 120 after every raid is the surge-and-rest rhythm the director locked |
| `first_down_soft` | 1 | **0** | The first down spills clips and ore like any other. The tutorial teaches the down; the raid doesn't forgive it |

**Kept, because it's earned and not given:** `nest_clear_relief` 0.2 for 2 raids. You walked out and killed a nest, so fewer come.

## 6. The one Coder push (proposal; the Lead briefs)
1. **Knobs only:**
   - E3a: `first_raid_groups` 2, `raid_span_min_s` 20, `raid_span_max_s` 40;
   - E3b: `wave_hold_strain` 999, `wave_shrink` 0, `first_raid_hunter_dmg_mult` 1;
   - E3c: `first_raid_siphons` 24, `first_raid_hunters` 5, `fight_siphon_hp` 4;
   - §2: `first_raid_min` 10;
   - §5: the four knobs.
2. **Small code:** `raid_points_mult` 1.8 after raid 1 (E3c); `caller_in_raids` 1; `ranged_in_raids` 1 with `ranged_from_raid` 4 and the caps in §3; the Swarmling/Knocker swap.
3. **Test:** bot raid-1 log (downs, ore lost, held/lost, clips used), then **a human plays raid 1-3** before anyone changes a number.

## 7. Fix to my own numbers (Storyline v07 raid clock)
- I gave the GM a raid clock with **step 1 (Siphons) at ~1:30 h**. That breaks the lock "first raid by ~12 min".
- **Corrected:**
  - step 1 = **0:10-0:12** (Siphons + Glowplugs + Swarmlings, as §3);
  - step 2 (Kindler packs) **~0:45-1:00**;
  - steps 3-5 keep the v07 times (~6:00 / ~8:30 / ~11:30).
- The GM moves S1.11 back to match. The full-game ladder (Whistle, Stoker, Old Knocker) and the M1 roster (Caller, ranged, Swarmling) are the same jobs under different names; the GM maps them, and the numbers here don't change.
