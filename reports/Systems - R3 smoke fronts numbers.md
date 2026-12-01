# Systems: R3 smoke fronts, the numbers (LOCKED with ld-court-r3, port B, 2026-12-02)

Systems Designer, 2026-12-02. Answers the Systems asks in `Level Designer - Raid routes v2 (R3 smoke fronts).md`. It follows the raid addendum in `Systems - First raid fight.md`: raids come as groups with no visible waves, the base can be destroyed, and the numbers are hardcore.

## 1. Front size and count
**Confirmed:**
- `front_w_m` 40.
- `front_shift_deg` 30–60, never the same spot twice in a row.
- `front_count` 1.

**Two retunes against raid points:**
- **Big raids:** `front_count` 2, with the raid points split **60/40** (`front_split` 0.6). The second front opens **at least 90° away** (`front2_min_deg` 90), so one wall face can't cover both. Each of the two fronts is **30 m wide**, so the total stays close to one 40 m front, spread out.
- **Front width grows with raid points:** `front_w_m` = 30 + 1 m per 10 raid points, from 30 up to `front_w_max_m` 60. Small early raids are about 30–35 m wide; late raids reach 60 m.

## 2. Holes per front: hardness by tier
**Kept:** `front_gather_m` 12 and `gap_seek_m` 20.

**New:** a cap on chewed holes per front, `front_holes_max`, that rises with the tier:

| Tier | `front_holes_max` | Holes in a full-wall raid (front + off-line group + Knocker) |
|---|---|---|
| 0–1 | 2 | 2–4 |
| 2 | 3 | 3–5 |
| 3+ | 4 | 4–6 |

**How the cap works:** a group that can't start a new hole joins the nearest hole of its own front, even one more than 12 m away.

**Why:** at tier 1 the player has a gun and a few walls. The wall should buy them time, so they learn that holes are "where to stand". Later raids spread wider.

## 3. The off-line group
- **Kept:** 1 in 4 (`group_offline_share` 0.25) for tiers 0–1.
- **Harder later:** it rises to **0.33 from tier 2**, through a new knob `group_offline_share_t2`.
- **Where it comes from:** the off-line group spawns 30–60° off the front, inside the open faces' sectors only. It never comes out of a sealed face.

## 4. The nest
- **Confirmed:** `nest_front_pull_deg` 30.
- **New:** while a nest stands, the front's `front_shift_deg` is cut to 0–30, so it still moves a little.
- **Clearing the nest:** raid points drop **20%** for the next 2 raids (`nest_clear_relief` 0.2), so destroying it feels like a reward.

## 5. The open gate: a kill funnel, with a cap
**Yes, it's the reward.** It's the skill Helldivers and tower-defence games teach: leave a door, guard the door.

**Cap:** at most **6 raiders inside one gap's funnel at a time** (`gap_cap` 6). Past that:
- extra raiders chew the nearest wall tile within `front_gather_m`, which counts as a new hole under the `front_holes_max` cap;
- **Hunters** ignore the cap. They come through the gate and go for you.
- **Knockers** never gap-seek. They walk straight at the engine, as in wall v3.

The gate then takes the bulk of a raid, but not all of it. A 40 m front with 20+ raiders still opens 1–2 holes beside it.

## Pass check: losses against the bot passes
These fold into the raid addendum's hardcore numbers. The Coder's bot runs three passes: no walls, fully walled, and one gate left open.

| Pass (tier 1 raid, player not defending) | Buildings destroyed |
|---|---|
| No walls | 6–10 (as the raid addendum) |
| Fully walled | 3–6 |
| Port narrowed to one 8 m opening | 4–7 (the funnel only pays if you are at it) |

| Pass (bot defending) | Buildings destroyed |
|---|---|
| No walls | 1–3 |
| Fully walled | 0–2 |
| Port narrowed, bot at the opening | 0–1 |

**If walled and undefended loses fewer than 3:** the wall is too strong. Raise `front_holes_max` by 1 or cut `WallHp` 60 → 45.

## New and changed knobs (`knobs.csv`, Raid section)
`front_w_m` 40, `front_w_max_m` 60, `front_shift_deg` 30–60, `front_count` 1, `front_split` 0.6, `front2_min_deg` 90, `front_gather_m` 12, `gap_seek_m` 20, `front_holes_max` 2/3/4 by tier, `group_offline_share` 0.25, `group_offline_share_t2` 0.33, `nest_front_pull_deg` 30, `nest_clear_relief` 0.2, `gap_cap` 6.

## For the director's card (the Level Designer's question 3)
The Systems view to put on it:
- **The pick:** "gate funnel with a cap, holes rising by tier". It's hard from the start, gets harder with tiers, and skill is always rewarded.
- **Option "harder still":** `front_holes_max` 4 from tier 0 and no gap-seek.

## Retune for port B (locked 2026-12-02): one wide 24 m port per face
**The court:**
- 97 × 97 m.
- Each face has **one 24 m intake port, symmetric at −12..+12**, so it also takes the symmetric trays. Note: the Level Designer drew B at −13..+11; the symmetric trays need −12..+12.
- **4 corner exhaust ports, 6 m each.**
- Sealed faces have the same wall and port, but no front comes from a sealed face.

**What changes with a wide port:**
- **gap-seek** finds the port almost always: a 40 m front aimed at a face is within 20 m of the port. So the court wall alone doesn't narrow a raid much.
- **The player narrows it:**
  - wall tiles can be built **inside the port** on the foundation at half price (`foundation_wall_cost_mult` 0.5), as long as each belt lane is left open (belt tiles block walls on that tile);
  - so the player's own belt layout decides how wide the opening is, and the kill funnel is something you make, not a given.
- **The cap now scales with the opening's width:** `gap_cap_per_8m` 6. An open 24 m port takes 18 raiders at once; narrowed to 8 m, 6.
  - The overflow chews the nearest wall tile within `front_gather_m`, under `front_holes_max`.
  - This replaces the flat `gap_cap` 6.
- **Corner exhaust ports:** 6 m, so they take 4–5 raiders at once (6 × 6/8 rounded). A front off a corner uses them.
- **Unchanged:** fronts, holes per front, the off-line share, the nest, and the loss targets.

## Final R3 knob values (sent to the Coder)
| Knob | Value | Notes |
|---|---|---|
| `front_w_m` | 30 + 1 per 10 raid points | |
| `front_w_max_m` | 60 | |
| `front_shift_deg` | 30–60 | 0–30 while a nest stands |
| `front_count` | 1 | 2 in big raids |
| `front_split` | 0.6 | |
| `front2_min_deg` | 90 | |
| `front_gather_m` | 12 | |
| `gap_seek_m` | 20 | |
| `front_holes_max` | 2 / 3 / 4 | tier 0–1 / tier 2 / tier 3+ |
| `group_offline_share` | 0.25 | |
| `group_offline_share_t2` | 0.33 | |
| `nest_front_pull_deg` | 30 | |
| `nest_clear_relief` | 0.2 | for the next 2 raids |
| `gap_cap_per_8m` | 6 | |
| `port_w_m` | 24 | |
| `corner_port_w_m` | 6 | |
| `front_tell_far_s` | 30 | 20 from tier 2 (`front_tell_far_s_t2`) |
| `front_tell_near_s` | 10 | |

- **No far beat** for the off-line group.
- **Kept:** `foundation_wall_cost_mult` 0.5, `wall_hp` 60, `building_hp` 25, and `ghost_on_death` 1.

## Bot passes on 11e0244 (PC1, logs b4a2e84): verdict 2026-12-02
- **On target:** first raid at 12.0 ✓; the bot-defended passes are held and lose 0–2 buildings ✓.
- **Off target:**
  - Undefended passes wreck only 2 buildings, against targets of 6–10 / 3–6 / 4–7. The raids win by carrying ore away (43 / 26).
  - The narrowed port held with no defender.
  - There was only 1 raid in 40 min, because the bot ships too little (4–11 burns; 30 bars in hold1 wall2).
- **Changes:**
  - `front_holes_max` 2 → **3** (tier 0–1); `wall_hp` stays 60. Rerun the same six passes.
  - Waiting on the Coder: do Siphons attack buildings that aren't blocking them? If not, add a small wreck share instead of cutting `building_hp`.

## Coder answers 2026-12-02 (R3 passes on 11e0244 are void)
- **The bot froze in all 6 passes.** At last action 8.9–15.6 of 40 min the bar tray was 40/40 and ReadyToBurn ignored it, so nothing burned. Fixed (ReadyToBurn false when TrayFull; also Mine() stopped retrying frozen veins). The "too little wrecked" verdict waits for the rerun on the fixes, with front_holes_max 3.
- **Siphons already go for buildings that aren't in their way** (Gleaner.Think, nearest first: spills, then chests with items, then drills with a buffer, then any drill if not Calm; 1 dmg/s). The low loss came from having few drills by 14 min, not from building_hp. **No wreck-share spec needed**; judge on the clean rerun.
- **Clean burn rhythm before the freeze** (hold1 wall2): ignite to ship 0.2–0.4 min, 9–15 bars a burn, about 1 burn per 0.6 min; stage 1 done at 8.4 min. On target.
