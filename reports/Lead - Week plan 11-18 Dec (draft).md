# Week plan, Fri 11 Dec to Fri 18 Dec (APPROVED 8 Dec, with the cold upgrade added)

Written by the Lead on Tue 8 Dec 2026. **Director, 8 Dec: "Agree with one addition. Cold upgrade. Same as Subnautica oxygen."** The design of every new mechanic is in `reports/Lead - Ring 1 mechanics (draft).md`. The player's walk-through and the 15 things it added are in `reports/Lead - Ring 1 player walkthrough (draft).md` (jobs R10 to R14, approved 8 Dec with the two cuts). Asked for by the director: "identify what makes 1 game loop possible for ring 1... next week we can code the whole game loop and leave some tokens for fine tuning... a branch for idea exploration... the whole system roughly coded up, so we know where things are right and wrong, or if we should drop the idea."

## The goal

By Mon 14 Dec the director can play **one whole ring 1 loop from the first minute to its end**, rough and ugly but complete. He then plays and judges for the rest of the week while a reserve of tokens pays for tuning.

## Where it lives

- A new branch, `explore/frontier-ring1`, cut from main.
- **Main is not touched.** The Factorio + Helldivers game stays as it is (PF-7, 480697c0), with a tag so we can always go back.
- At the end of the week the director decides: keep, change or drop. Nothing merges to main before that.

## What "one whole loop" means

The player must be able to do all of this in one sitting of 60 to 90 minutes:

1. Start in a small warm base with a scrap pile and build the first tools.
2. Walk out into the cold, lose warmth, and reach the ore field 80 m away.
3. Mine by hand and carry a sack home. Die if the warmth runs out.
4. Build the sledge and haul bigger loads.
5. Craft a better heater (the cold upgrade) and stay out longer.
6. Build a field burner at the ore to stay warm there.
7. Be visited by machines that come for heat, at the field and at home, and fight them with the gun and a turret.
8. Place several drills and pay for a belt home, tile by tile.
9. See the visits grow with the heat of the drills, and hold the field.
10. Reach a recipe that needs a key part that is not in this field. That is the end of the slice.

If any one of the ten is missing on Monday, the loop is not whole and the week has failed its goal.

## What we already have and what is new

| Needed | State in today's code |
|---|---|
| Ore deposits, burner drill, belts, smelting, crafting | Exists |
| Heat, heat buildings, ground shafts | Exists |
| Turret, walls, pistol and ammo | Exists |
| Small raiders, fog | Exists |
| Enemies that seek heat | Partly exists (a heat-seek part is in the code) |
| Warmth for the player | Partly exists; needs the drain, the death and the refill |
| First ore outside the warm area, scrap pile inside | New (placement and data) |
| Mining by hand and a sack with a load limit | New |
| The cart | New |
| The field burner | New (a small heat building) |
| A heat number on every machine; visits set by a site's heat | New (replaces raids on a clock, on this branch only) |
| Belts slow and paid per tile; belts not attacked | New (numbers and one rule) |
| The key part that ends the slice | New (one recipe) |
| One blizzard | New, and first to be cut |

Most of the loop is rewiring what exists. The truly new pieces are the cart, hand mining, the field burner and the heat-drawn visits.

## How we make sure the loop is whole this time

Last week we went deep on parts (speed work, the recode) and never closed a loop, so there was nothing to judge. This week the order is turned round:

- **Pass 1, whole and ugly.** Every one of the ten steps at its smallest working size before anything is improved. Grey boxes, placeholder numbers, today's models.
- **Pass 2, tune.** Only after the director has played pass 1.
- **Every job has a cap.** A job that runs over its cap is cut smaller, not extended.
- **Nothing outside the ten steps.** No new art, no new enemy models, no new sound, no speed work, no screens beyond a warmth bar and a heat number.

## Build rules for the coders (systemic base)

1. **Approved by the director, 8 Dec.** No behaviour may ask what a thing is; only what it gives off and what it reacts to. Heat lives in one shared field over the world; the player's warmth, the enemies and the raids all read that field. An enemy has no list of machine kinds.
2. **Lead's proposal, awaits the director.** Every thing that can fight or be hit has a side, and choosing a target and dealing damage use one shared routine for all. Ring 1 has two sides only (ours and the raiders), but nothing is written as "raider hits player". This keeps the door open for creatures that fight each other in the wild.

Later systems the director likes (not in this week): fire and fuel, cold and weather, sound, light, and enemies that attack each other in the wild as in Far Cry.

## Jobs

| Job | What | Who |
|---|---|---|
| R1 | Branch and tag; ore out of the warm area, scrap pile in, field at 80 m | Coder 1 |
| R2 | Warmth: drain in the cold, two warnings, refill at heat, death and return, one bar; heater II as the cold upgrade | Coder 2 |
| R3 | Hand mining and the sack | Coder 1 |
| R4 | The sledge (our own slow hauler) | Coder 1 |
| R5 | The field burner | Coder 2 |
| R6 | Heat number per machine; visits come for heat; belts are destroyed like any building (trial); no clock raids. One aggressive enemy kind by the director's rules of 8 Dec (mechanics sheet, section 8): destroys the nearest building, turns on the player in range, run / enemy / shoot-walk speeds | Coder 2 |
| R7 | Many drills per field; slow belts paid per tile | Coder 1 |
| R8 | The key part recipe that ends the slice | Coder 1 |
| R10 | The receiving hopper: sack, sledge ramp and belt all end in it; belt on to the smelter | Coder 1 |
| R11 | Fuel as the clock: home heat burns coal; coal seam at the field; a coal drill feeds the ore drills | Coder 1 |
| R12 | Hand making menu; recipes appear when a material is first held; pockets | Coder 1 |
| R13 | Field mast (build view near it); laying the long belt (simple rule first, spool only if ahead) | Coder 1 |
| R14 | Relight and repair; the bunk's warm spot; healing; wrecks give scrap | Coder 2 |
| F1 | Feedback for every mechanic at mockup level (table in the mechanics sheet): what you see and hear | Each coder with their own job; today's sounds reused |
| R9 | One blizzard | Coder 2, only if tokens allow |
| Q1 | A bot run that walks the ten steps, on every merge into the branch | QA on PC1 |

Coder 1 and Coder 2 work in separate files as before. The Lead reviews and merges into the branch.

## Tokens

| Share of the week | For |
|---|---|
| 55% | Pass 1 (R1 to R8, Q1) |
| 10% | The Lead: planning, review, merges |
| 25% | Tuning after the director plays |
| 10% | The director's website project (decided 8 Dec). It can rise to 20% if pass 1 lands inside its share by Mon 14 Dec. |

This is a plan, not a promise: I cannot measure a job's cost before it runs. The safeguards are the order (whole loop first), the caps, and the cut list. There is no held-back margin any more: if pass 1 runs over, it comes out of tuning.

## Cut list, in order, if pass 1 runs over

0. Already cut on 8 Dec to pay for R10 to R14: the blizzard (R9) and the belt spool (the simple belt rule is used).
1. The landmark pylon's lamp, wrecks giving scrap.
2. The key part (R8): the slice then ends when the belt runs.
3. The sledge's own model and physics: it becomes a bigger sack that slows the walk.
4. Growth of visits with heat (R6 keeps a fixed visit).

The ten steps stay; only their depth is cut.

## Days

| When | What |
|---|---|
| Fri 11 Dec 22:00 | Reset. Jobs go out. |
| Sat 12 and Sun 13 Dec | Pass 1. |
| Mon 14 Dec | A build the director can play from step 1 to step 10. |
| Mon 14 to Thu 17 Dec | He plays; tuning from his notes. |
| Fri 18 Dec | He decides: keep, change or drop. |

## What the director judges

1. Is going out into the cold for ore tense, not a chore?
2. Is defending a small separate place fun?
3. Does the belt at the end feel earned?
4. Keep, change or drop the direction.

## Team

Lead, Coder 1, Coder 2, QA on PC1. Art, Layout, UI, Sound, GM and Systems stay parked this week.

## Approved by the director on 8 Dec

1. The branch plan (main untouched, `explore/frontier-ring1`).
2. The ten steps as the definition of "whole".
3. The cut list and its order.
4. The token shares.
