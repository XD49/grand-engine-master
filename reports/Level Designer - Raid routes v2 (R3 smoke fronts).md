# Level Designer: raid routes v2, R3 smoke fronts and the court wall (plan)

Level Designer, 2026-12-02. The director picked **R3** on ld-raid-routes:
> "it will be the hardest and I like it."

This replaces the R2 plan in `Level Designer - Raid routes v1.md`; the old roads are dropped. It's built on L2 (locked) and start area v2 (the symmetric court).
**Picture:** `reports/board/img/Level Designer - R3 fronts and the court wall.png`, three moments: A no walls yet, B walled all round, C one gate left open. The script is `tools/level/ld_court.py`.

**Names (GM, 2026-12-02):**
- On screen, a smoke front is **the Blow-by** (Cold Smoke leaking past the Gasket). If that name is dropped, "smoke front" stays a team-only word.
- The court wall is **the Gasket**. Its centre gates are **intake ports** and its corner openings are **exhaust ports**.
- For Art: the bank thins at the warm ring, so raiders step out of the fog near the base, then pour in through the ports.

## What a smoke front is
- **A fog bank about 40 m wide** (`front_w_m`), in the Cold Smoke at the map edge.
  - It sits only in the sector of a face that is open: in Milestone 1, the south half of the map.
  - **Sealed faces send nothing,** as before.
- **A raid comes out of 1 front.** The big raids use 2 (Loop v3: the big raid at about 1 h 47 comes from two directions).
  - Its groups (Systems' stream: 1–6 raiders, 4–25 s apart) appear at random points along the front's width.
- **Each surge, the front moves** 30–60° along the edge from where it was (`front_shift_deg`). It never comes back to the same spot twice in a row. A standing nest pulls the front toward itself (see below).
- **Walk-in:** from the map edge to the first drill is about 70 m, so **about 14 s** at Siphon speed (agreed with Systems: no extra tell time).

## How a front meets the court wall
The court wall has 8 gaps and is knee-high. Raiders can't step over it, but you can see and shoot over it. Three rules decide where a raid gets in:

1. **Straight at the target.** Each group walks a straight line at its target (Siphons: ore, then drill buffers, then drills; Knockers: the engine).
2. **Gap-seek.** Where that line meets the foundation or a wall, the group uses **an open gap within 20 m** (`gap_seek_m`) along the wall. If it finds none, it chews.
3. **One hole per front (the chew-tile rule for wide fronts).** Wall v3 picks the first wall tile on the group's line. With a 40 m front that would make up to 6 holes, and the wall would be paper.
   - **Change:** a group joins any hole **its own front** is already chewing within **12 m** (`front_gather_m`; wall v3's `wall_gather_m` is 6). It chews a new tile only if there's none.
   - **Result: one front makes 1–3 holes, not 6.**
   - The off-line group (1 in 4, from 30–60° off, `group_offline_share`) opens its own hole, where you aren't looking.
   - **Knockers** walk straight at the engine and make their own hole (as wall v3).
   - **Hunters** don't chew. They come through the first gap or hole and go for you.

## What the wall is for, when fronts are wide
The wall can't stop a 40 m front. It can **shape** it:

| Stage | What happens | What the player learns |
|---|---|---|
| **A. No walls yet** (lessons 13–15, the first raids) | the foundation alone funnels the front: every line ends at the nearest gate or corner opening. **A 40 m front becomes 1–2 streams.** | where they come in: "the gaps" |
| **B. Walled all round** (after lesson 15, walls half price on the foundation) | the front gathers into 1–3 holes, plus a Knocker hole and the off-line group's surprise hole | the wall buys you 10–15 s per hole and tells you where to stand |
| **C. A gate left open on purpose** | gap-seek pulls the near half of the front (anything within 20 m) to the open gate. **A kill funnel.** The far end still chews its own hole | Helldivers and tower-defence craft: leave a door, guard the door. Because the front moves each surge, no one gate covers every raid |

- **Hardest, as the director wants:** the front moves, so you can't learn one spot; the court has 8 gaps to cover; the off-line group always opens one more hole. The court wall turns that from chaos into something you can read, without making it easy.
- **Ring 1 outposts** sit outside the court, so they get the front in full. Walling them is your choice.

## The nest
- From tier 1 (about 50 min), a nest digs in **in the danger band**, in an open face's sector, 70–90 m from the engine edge.
- **While it stands, fronts form within 30° of it** (`nest_front_pull_deg` 30): it stops the front from wandering, which makes it the target to clear.
- Clear it and the fronts wander again.

## The tell
The world tell (Systems, round 7) comes **from the front's whole width**, not from a point: a wide rumble, the fog thickening and rolling forward, dust along the front. The fronts should read from the court, and best from the Pulpit (3.9 m up).

## Asks, concrete (held by the Lead until this card is answered)

**Systems** (numbers and pacing)
1. `front_w_m` 40, `front_shift_deg` 30–60, `front_count` 1 (2 in the big raids): confirm or retune against raid points.
2. `front_gather_m` 12 and `gap_seek_m` 20: are 1–3 holes per front the hardness you want at tier 1?
3. Does the off-line group (1 in 4) still fit, or should R3 make it 1 in 3 (harder)?
4. `nest_front_pull_deg` 30: confirm.
5. The open-gate funnel (C) makes defence easier for a skilled player. Is that the reward you want, or should gap-seek have a cap on raiders per gap?

**Coder** (only after this card is locked)
1. **Fronts:**
   - spawn groups at random points on a 40 m arc in the Cold Smoke, in the open faces' sectors only;
   - move the front each surge by `front_shift_deg`, pulled toward a standing nest.
2. **Gap-seek:**
   - where a group's straight line meets the foundation or a wall, check for an open gap within `gap_seek_m` along that face;
   - if there is one, path to it (2 waypoints, the gap's outside then its inside); if not, chew.
3. **Chew per front:** keep a list of holes per front. A group joins any within `front_gather_m`, otherwise it starts one (wall v3's tile pick).
4. **The court:**
   - the foundation as low colliders (0.6 m, blocking walking, not bullets or sight), 8 gaps, fixed positions from the 1.5× square;
   - walls snap onto foundation tiles at `foundation_wall_cost_mult` 0.5.
5. **The sealed faces:** ring-0 slots with frozen ore that can't be mined or drilled until the face opens.
6. **The bot:**
   - reads the court and the fronts;
   - a bot pass with no walls, one fully walled, and one with one gate open, so Systems can compare losses.

**Art** (stage 0 first)
1. **The front:** a fog bank about 40 m wide and 10–15 m deep, darker than the Cold Smoke so it reads from the court. It rolls forward as a raid starts and thins after.
2. **The foundation** (already asked, numbers in start area v2).
3. **The frost crust** on sealed-face ore.

**Sound**
1. **The front's tell** comes from a wide source: a rumble spread across the front's width (stereo or several emitters), not one point.
2. **Ambience in the Cold Smoke** that thickens when a front forms, so you hear it before you see it.
3. Siphons chewing a wall tile should be audible from the court, so the player can find a hole by ear.

## Needs the director's decision (one card with start area v2)
1. **Start area v2**, the symmetric court: does it look right?
2. **Ore on the sealed faces:** the same 4 frozen slots as the south (my pick), or L2's 2 pockets?
3. **R3 with the court wall:** fronts gather into 1–3 holes per front, and a gate left open becomes a kill funnel. Is that the "hardest" you want, or harder still (more holes, no gap-seek)?
