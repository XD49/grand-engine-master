# Level Designer: the start area for the 15 tutorial lessons (v1, proposal)

> **2026-12-02:** S2 picked; the court is now symmetric on every face. See `Level Designer - Start area v2.md`. The lesson table below still holds for the south face.

Level Designer, 2026-12-02. Serves `Systems - Tutorial series v1.md`.
- **Built on:** the L2 ring distances (`Level Designer - Ore rings and map size.md`), and the round 8 engine face: the Stroke Pulpit, the stair, the tray and the mouths (`engine-brief/Systems - Engine layout options.md` §1d).
- **Pictures:**
  - `reports/board/img/Level Designer - start area options.png` (S1, S2 and S3 side by side);
  - `reports/board/img/Level Designer - start area S2 lessons.png` (where each lesson happens).

## The idea
The first 20 minutes happen in **the south forecourt**, the ground in front of the open face.
- **It's the same in every world.** Seeds change only what lies past ring 0, like Factorio's fixed start area.
- **It has to read at a glance from the wake-up spot.** Everything lessons 1–12 need is in view without moving the camera.

**What every option keeps:**
- **The wake spot and the spilled pile** (20 coal + 10 ore, `start_coal_pile`) sit between the fuel mouth (+5) and the east ore mouth (+10), 3–5 m out.
  - Lessons 1–2 are about 2 m of walking.
  - The pile stays off every mouth's belt line.
- **The stair foot is west at −7..−8**, as the GM placed it, with its no-build apron.
  - From the pile to the lever is about 15 m (~4 s).
  - The bars are on the tray, 8 m from the stair foot.
- **Ring 0 is fixed:** 1 coal, 2 iron and 1 copper pair, all inside the start power field and past the yard edge (14.5 m).
- **The first thieves (lesson 13) come from the south-east,** from the raid spawn arc to your first drill: about 48 m at 5 m/s, so **about 10 s in view**. That's the "rumble from that direction", and it plays with no text.

## The three options

| | **S1 Straight Lines, open ground** | **S2 Straight Lines + old forecourt ruin** ★ | **S3 Fan** |
|---|---|---|---|
| Coal pair (lessons 6–9) | dead ahead on the fuel mouth's line, 17 m out | same | far to the east side, 15 m out |
| First belt (lesson 9) | **straight, about 20 tiles, no turns** | same | about 40 tiles, 2 turns |
| Iron pairs (lesson 11) | east at +18 (1 turn into the +10 mouth); west at −13 (1 turn into −11) | same | west side and south-east |
| Copper | far west, 20 m out (for later) | same | south-west |
| The first wall (after lesson 15) | open ground; you pick the line | **a ruined, knee-high foundation of the Ancients' forecourt wall**, 25 m out, running back to the engine corners. **3 gaps** (S, SE, SW) and a side gap east | open ground |
| Raids | come from anywhere on the arc | **funnel through the gaps**: the thieves use the S gap, the hunters flank through the SE gap | come from anywhere on the arc |
| Teaches | the cleanest first belt | the same, plus **where a wall makes sense, with no text**: you build on the old line and close the gaps | belt planning and turns early |
| Risk | the forecourt is a blank square, nothing hand-made about it | the ruin could feel like a level, not a world. It's only knee-high, so you can see and walk over it | the belt lesson gets harder (40 tiles, 2 turns) and the first-belt target of ~5:00 slips |

### My pick: S2
- **The straight first belt keeps lessons 8–10 on time.** About 20 tiles is just enough for the `belt 20 tiles` trigger that unlocks the inserter, so the coal pair sits at 17 m on purpose.
- **The old foundation gives the start its "hand-made" feeling** (job description item 4) and tells the lore without a word: the Ancients walled this court.
- **It's job 5 (raids in the world) at a small scale.** Raids come through gaps, so the first breach happens somewhere you can read. That's "something happening, not a wave" (round 7).
- **It's knee-high,** so the iso camera and third person both see over it, and it blocks no shots. Raiders walk through the gaps; they don't climb it.
- After lesson 15, **walls on the foundation tiles cost half** (Systems, `foundation_wall_cost_mult` 0.5), and rebuilding there is half too, so "a rebuild costs the same as the build" still holds. It's a rigged-start gift that hints where walls go. You can wall anywhere.

## Lesson by lesson (S2), with walk times at 4.5 m/s

| # | Where | Walk |
|---|---|---|
| 1–2 | gather the pile, feed at the fuel and ore mouths | 1–3 m |
| 3–4 | to the stair foot, up to the pulpit, rev and shift | 15 m + stair, ~4 s |
| 5 | down to the tray, pick up the bars | 8 m, ~2 s |
| 6–8 | the coal pair, straight ahead: mine by hand, then the drill | 17 m, ~4 s |
| 9–10 | belt straight into the fuel mouth; inserter at a mouth | ~20 belts |
| 11 | the east iron pair, in view; its belt has one turn into the +10 mouth | ~23 belts |
| 12 | research desk on the marked flat spot in the east yard (a suggestion; any spot works) | — |
| 13 | the thieves come through the S gap to the coal drill | ~10 s in view |
| 14 | the hunters flank through the SE gap | — |
| 15 | rebuild; walls unlock and the foundation shows where | — |

## Changes asked of others
- **Systems:**
  - Lesson 6 text now says 17 m (done by Systems). `start_belts` 24.
  - Confirm `belt 20 tiles` still fits; if the coal pair moves, the trigger moves with it.
  - Foundation walls at half price (answered: `foundation_wall_cost_mult` 0.5).
- **GM:** what the forecourt wall was, and its name (draft: "the old forecourt wall").
- **Art:** the knee-high ruin at stage 0 (size and collision only): 0.6 m high, 1 m thick, about 70 m of foundation in 5 pieces.
- **Coder (after lock):**
  - a fixed ring-0 layout (`start_area` S1/S2/S3), replacing the random ring 0 on the open side;
  - the ruin as low colliders with gaps;
  - raid spawns weighted toward the gaps' bearings.

## Needs the director's decision
1. **S1, S2 or S3** (my pick: S2).
2. **The ruin:** a knee-high foundation that hints at the wall line, or open ground?
