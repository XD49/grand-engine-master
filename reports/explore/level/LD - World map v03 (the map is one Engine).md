# World map v03: the map IS one Engine (Level Designer, 2026-12-06). PROPOSED

This replaces the Lead's World map v02, whose arm order was out of date (power W, squeeze S, exhaust E). Sources: GM Storyline v07 §0, §1 and the ending; Enemy bible v01 §7.
- Plan: `reports/explore/level/LD - World map v03 (the map is one Engine).png`
- Script: `tools/level/ld_world_v03_push_arena.py`

## From above: one Engine (the E4 pull-back shot)
| Engine part | On the map | Size |
|---|---|---|
| Hub + starter | **Home**: the Grand Engine in the Gasket court, warm ring r 150 | 0-150 m |
| Flywheel | **The bowl** (the crater) with its **rim** wall. **8 causeways** run dead straight to Home: they are the spokes. **The Line's ring** (r 650) is the flywheel's rim | rim 900 m |
| 4 strokes | **Four arm valleys** run out through gaps in the rim: N **intake, the Great Grille** (a cliff of grilles); E **compression, the Crushed Gate** (folded canyon pinch); S **power, the Drive Shaft** (the giant shaft); W **exhaust, the Stack Field** (dense stacks, deep Sumps) | ends at 2.25 km |
| Cylinders | **The Stacks**. Four in the bowl, one per quarter, off the spokes. **The rim Stack** sits in the crater wall (SW). **Each arm has a bank of 4**, staggered ±70 m like a cylinder bank. The Stack Field at the W end | bowl 480 m; arms 1.15-1.9 km |
| Sump | **The Deep**, under the whole hub. The ways down are the silent door (the split stack in the frozen lake) and the burst pits | below |
| Governor | **The Witness**: a mountain shape in the Smoke beyond the Grille, at the top of the map | ~2.6 km N |

## On the ground it must not read as a diagram
- **You never see more than ~1.5 km** (the fog, the plume), and the map only shows explored ground. You can't see the shape until the E4 shot.
- **Nothing is exactly symmetric:**
  - Stacks jitter ±40 m and stand at different heights and ruin states.
  - The rim wobbles and has one extra break, the **Overflow gap** (SE).
  - **One spoke is drowned** (NE, under the lake).
  - The Firewall, the Flywheel Hills, the Spall Fields and the marshes each sit in **one** quarter only.
- **The parts are natural forms:**
  - the arms are glacial troughs;
  - the rim is a crater wall;
  - the spokes are half-buried causeways;
  - the cylinders are ruined towers;
  - the Grille is a cliff face;
  - the Drive Shaft is a lone giant column.
- **The hints are allowed** (the story wants a careful player to suspect):
  - every causeway runs straight to the plume (S2.10);
  - from a Stack top you can see another Stack across the bowl at the same height and the same distance from Home.

## What's marked
- **Graphite seam ~350 m SE:** the Ancients' emptied pits, black scree (trip 1, S2.1).
- **Wakes (12):**
  - 8 in the bowl at 400-800 m;
  - 4 in the middle ring.
  - They sit near Stacks and spokes: the god heat leaks where the machine is.
- **Sumps (9):**
  - between the arms, 1.1-1.8 km;
  - plus 3 deep Sumps in the W Stack Field (the Mutes' siege).
- **The Line:**
  - the ring line at 650 m (the gun wagon's ring line in the final push);
  - four arm lines out to the ends;
  - stations at the Stacks.
  - The ring crosses the **frozen lake** (S3.5).
- **The Tender:**
  - It grazes Wakes in the **Spall Fields** (NE, beyond the rim). That is the "hill that wasn't there yesterday".
  - About every 40 min it walks the **drowned causeway** in under the lake ice. That is its shadow under the train (Deep tell 2) and its Line crossing.
  - At the end (E4) it walks the N causeway into the Grille.
- **Also marked:**
  - the burst pits (3, at 1.6-1.7 km);
  - the Flywheel Hills gear-towns (SE, via the Overflow gap);
  - the Radiator fin marshes (NW, SW);
  - the Nickel patches (Wilds, 1.25-1.4 km);
  - the Firewall across the N arm at 1.5 km. Its warding stones face out, toward the Witness, and the scree lies below it;
  - the dead engines frozen solid (NE and SW corners).

## What you see from the first Stack top (S2.6: NNE, 480 m out, ~60 m up; fog lifts ~900 m round it)
- **Home:**
  - the plume rising out of the hub;
  - two straight causeways pointing at it from this side, and one that dives into the lake.
- **The bowl and the rim:**
  - black Wake stains across the bowl floor;
  - the **frozen lake** with a **split stack** standing in it, 260 m off;
  - the **rim** curving all the way round, with a notch where the N and E arms leave.
- **Hints of the shape:**
  - **a second Stack across the bowl** at the same height, and a third on the far side;
  - beyond the rim (NE), a **hill in the Spall Fields** that wasn't there yesterday (the Tender);
  - far N in the Smoke, **a shape like a mountain** (the Witness).
- **You don't see the arms' banks, the Grille or the Shaft.** The shape stays hidden.

## The map screen must not spoil it (Lead question, 12-06)
Picture: `reports/explore/level/LD - Map spoiler check v01.png`
- **When it becomes readable:**
  - The Engine shape reads from above once the bowl plus 3 arms past ~1.5 km are explored. That is only **~30-35% of the map area**, a normal Side 3-4 player.
  - **Sooner, your own builds give it away.** The Line drawn on the map makes the ring plus the cross by itself, from ~14:00.
  - So "it isn't readable at ground detail" is not true. It needs a fix.
- **My pick: the map zooms out only to a 2 km window round the player.** Panning stays free.
  - 2 km is more than the 1.5 km plume sight, so one trip always fits on the screen.
  - The Engine needs ~4.5 km on screen to read, so it never shows in one view.
  - At the window the bowl reads as a crater with causeways. That's the allowed hint, not the reveal.
  - Players who pan and piece it together in their heads earn the suspicion. The ending still lands as the first time they *see* it.
  - Cost: one zoom clamp in the UI. No world change.
- **Rejected:**
  - A hand-drawn distorted map: rails, train times and the COLD-timer judgement need true distances.
  - Re-fogging old ground: it breaks the Valheim map promise.

## Open
1. The bowl at r 900 m and the arm ends at 2.25 km fit a 5 km map. The landmarks v1 rings (150/600/1400/2000 m) need to follow this. I'll redo them on a yes.
2. The Firewall across the N arm (my pick) puts "the land behind the Firewall" on the Witness side.
3. All positions are seed-free here. The seed should only jitter them, not move the arms.
