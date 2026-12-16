---
name: terrain-direction-12-14
description: 12-14 director's terrain answers - new seed each game, start at the centre of a bowl, ~200 m flat start with some up and down, general climb outward but with other valleys and rarer safe pockets, rivers traced down from the mountains
metadata:
  type: project
---

Director, Mon 14 Dec 2026 ~02:30, after the Minecraft terrain study (artifact "Minecraft terrain study", file reports/design/minecraft-terrain-study/index.html).

**Decided by him:**
- Sandbox like Minecraft/Valheim: start at the CENTRE of the map. Wants the map bigger than 3-5 km if possible.
- A NEW SEED each game.
- Flat start: first guess 200 m, but with "abit of up and down as the biome require" (not a table top).
- Not a constant climb: "generally it just keep going up", but you can walk up and sometimes down into another valley; other safe biomes exist farther out, less and less often, maybe flat land at a higher elevation.
- Asked: can water be traced from the mountains down into the bowl (Lead: yes, trace downhill so rivers join and end in the start pond).
- Asked for a study of real biomes that match the start and what is usually in them (Lead answered same night: winter boreal river valley / burned taiga; altitude zones above).

**Lead's technical notes given:** floating origin (moving zero point) + chunks so size is a number; height surface, no 3D block world; designer curves over noise; temperature from height.

**Still open:** which real biome he picks for the start; whether the first cliffs need the heat upgrade; the terrain plan itself needs his yes before anything is built. Related: [[next-mechanic-ideas-12-14]], [[foundation-terrain-decisions]], [[map-procedural-ground-handmade-places]], [[director-never-seen-snow]].

**DECIDED 12-14 ~03:00:** the start biome is "a burned northern river valley" (winter taiga valley floor; burned forest = the dead trees; ice fog; frozen river + cut-off ponds). Altitude order above it: thinner forest, tree line, tundra (no wood), scree and cliffs, permanent ice. Hanging valleys / cirques / plateaus = the rarer safe pockets. Art briefed with REF-2 photo board: ArtSource/Board/Reference/start_valley_v01.html. Lead still owes the starter terrain plan for his yes.

**APPROVED 12-14 ~03:30 ("Agree to the terrain plan"):** starter terrain plan draft 1. One generated patch ~1 km across, new seed each game. Four steps, each a build he walks: (1) shape: grey ground, valley floor with gentle rolls, walls, natural cliffs and rock replacing the ramp; (2) water: rivers traced downhill into a frozen pond; (3) dressing: boulders, burned forest by rules, camp placed by rule at a sheltered flat spot by the pond; (4) the Night1 loop on the new ground, air colder with height. Chunks + moving zero point built in from step 1. NOT in the plan: locations, items, scanner, heat upgrade, mob, other biomes (own plan after he walks step 4). Coder 4 briefed for TERRAIN-1 = an estimate first, no code until the Lead answers it; the Lead owes the director a date after that.

**APPROVED 12-14 morning:** the REF-2 photo board (ArtSource/Board/Reference/start_valley_v01_sheets/, 9 sheets, 54 photos, main 96923af7) is the look target for the start valley. His words: "I agree with all art. I believe some photos are used to explain certain aspect so use it according to what art meant. But all are approve." So each photo is a reference for the aspect its caption names, not for everything in it (e.g. the no-snow stand-ins show trunk density only).

**Idea, explore later (12-14):** director asks whether some biomes should have no snow, only fog. Lead's answer: yes for contrast; real cases = hot-spring / geothermal ground (thawed, steaming, foggy: fits his "rarer safe pocket", and heat there would draw the heat-seeking mob), wind-scoured ridges (bare rock, snow blown off), clear lake ice. Not decided.

**12-14, director FYI:** he plans to add VEHICLES; exploration game, so the map may go beyond 5 km; he wants the foundation ready for it. Lead's answer: moving zero point later is cheap if we keep the rules now (one World root, no stored absolute positions); chunked ground data later is possible but the port grows with every system built on the single grid. Lead proposed: do the chunk port right after his first terrain walk, before water/dressing (step 1b, 3-5 days); waiting for his yes.
**APPROVED 12-14 ("Agree with the first"):** chunk port + real moving zero point = step 1b, right after his Monday night terrain walk, BEFORE water and forest. Order now: 1 shape, 1b foundation (3-5 days), 2 water, 3 dressing, 4 Night1 loop. Coder 4 briefed.

## Director's first walk of Terrain1 (Mon 14 Dec, 368c098d) - discussion open, nothing locked
- Shaping by the live fields is "harder than I thought".
- Too symmetric. He pictures the start as the place where several things MEET: mountains you can walk up, a cliff, valleys.
- Must have: a flatter bare mountain foot you can simply walk up from the start (not every way out through a valley). "That's all" = the one firm ask.
- Keep the valleys (he likes choosing whether to go out) and keep a cliff nearby, combined with a gentler climb on another side.
- Each landform (flat plain, cliff, valley, mountain) should get its own things and its own sub-biome, so exploring is not always the same.
- Lead's proposal (not approved yet): split the surroundings into uneven sectors, each with a landform type and its own few fields; sub-biome dressing per landform comes in step 3.
- APPROVED 12-14 evening: the wedge method ("Yes brief coder 4"). Step 1c, ahead of the remaining 1b items. Landforms: open mountain foot, cliff face, wide valley, narrow valley; landform id + weights output as data for step 3.
- Director added: every biome/landform must carry its own materials and DENSE exploration landmarks, so the choice of way out is about what is there, not only the easy climb.
- Slope (director, 12-14): 30 deg is the most for a fair walk; 30 deg for a long stretch is unfair too. Mountain foot = uneven, some 30 deg here and there.

## Home basin (director's yes, Mon 14 Dec 2026 ~14:00)
- He asked whether the start should be its own biome, because the first 1c stills showed five landforms meeting at a point under the player (a star from above).
- AGREED: the start is its OWN landform with an IRREGULAR rim. Lead's proposal he agreed to: low sheltered uneven floor to build the camp on, other landforms start at the rim, rim about 80 m on one side to 300 m on another, player not in the exact centre, 2-3 ways out visible from the start, own look later (fits [[start-camp-dead-tree-forest]]). Size is a starting guess, he tunes on the laptop.
- 1c state: bc2f0158 on survival/terrain1c, gate passes on 4 seeds; Lead's open faults: mountain foot too smooth (wants visible 25-30 deg steps), cliff reads as a thin ribbon not a face. Briefed to Coder 4; basin fits before the Tue 08:00 build.
- Same talk (Mon 14 Dec ~14:30): Lead explained two layers, director: "True... Ok then I understand now" (understood and not objected; not a build order). Layer 1 landform = shape of the ground; layer 2 biome = what is on it (own large regions + height + distance from home); a small table of allowed pairs; near the start landform = biome, split farther out. Biome layer comes with the dressing step, after he judges landforms on bare grey ground.
- Director's idea (Mon 14 Dec ~14:40): the ground shape should also shape the biome: mountain tops usually barren because of wind, valleys have water. Lead agreed and gave real facts (wind-scoured ridges, drift on the sheltered side, tree line, bent trees, water and ice in valleys, avalanche gullies). Direction for the biome layer: it reads height, steepness and wind exposure, plus its own regions. Lead's suggestion, not answered: keep "height + wind = cold, valleys = shelter" and ignore real cold-air pooling in valleys. Nothing built.

## First walk of Survival_Terrain1b, Mon 14 Dec late (076e82fa)
- Director: land too wide for the slow walk; no trees = no sense of scale; wanted fog/snow options; snow path bug (fixed: tile transform after a window shift).
- VERDICT: "I like the 0.5 scale horizontal.. since I cant walk that fast". Horizontal only: "no height halve". He expects the same with Night1's loose snow (wants the starter weather of Night1 in this scene to judge).
- Numbers at x0.5 (heights kept): first 500 m only 55 % under 30 deg; flat start 50 m radius, 46 % under 5 deg. Lead's open proposal: keep the home basin floor ~100 m flat, shrink only beyond (offered as an F6 variant, not decided).
- Ruler trees at the start use Night1's distances (snags 8-28 m, stand 40-52 m).

## Second walk with Night1's snow (fc16bace), Mon 14 Dec late
- Width pick changed: "with the new speed.. I think I like 0.75 more". x0.75 horizontal, heights kept, is the default now.
- The general climb ("keep going up") "felt very intense", more so with deeper snow; revise later, and tune walk speed on slopes later. NOTE ONLY, "lets develop more from this".
- EXPLORATION BEATS (his design): the starter area needs a pond "and many things"; the beat comes from sight distance: at the start you see the thin trees, at the thin trees you see the big trees, there you see the next new thing, always something to walk to. Deliberate empty stretches where you think "should I push more", and those lead to something important, so important things sit further from other nodes.
- Numbers behind it (Night1): fog ends 38 m; snags at 8/14/21/28 m; stand 40-52 m; walk 1.16 m/s; full warmth lasts about 2 min in the cold.
- NOTE for later: find a shoe upgrade out there to walk uphill better.
- He asked whether the moving window causes too many problems vs a fixed 5 km world; Lead asked Coder 4 whether coordinate re-centring can be dropped.

## Answers Mon 14 Dec ~23:30
- World: "we can do 5 across first.. we expand later if we reach that" (code safe to 5 km radius).
- "ember hurt a little" (touching embers burns at a small rate; briefed to Coder 4, start 1 HP/s).
- Starter-area top-down sketch asked for ("lets do sketch of the top down"): reports/design/starter-area/starter_area_v01.html = Lead's proposal with the 38 m sight ring and 70 m warm-bar ring, 11 numbered things (pond at 68 m, empty stretch, important thing at 128 m needing a second fire). NOT judged by him yet.

**Update 12-15 late night (director):** he likes the look of the generated valley (net stage B2, seed 3). He saw the start is not the lowest place on the map and accepts it: "We don't need to keep going up all the time. We can have field or going down a bit too with limits." He wants to judge the valley carefully himself. **Hard rule: the temperature never goes higher than in the starting area** (the start is the warmest place). Lead's note: real air warms as you descend, so place-temperature must not follow height alone. He also asked whether rivers grow correctly downstream (small high, joining, bigger low); Coder 4 asked to prove it with a picture + count.

**12-15 late, director on the LD-vs-generated maps:** spruce = ISLANDS like the LD drawing, not strips along the banks (YES). A creek running through the spawn pond is fine. He noticed the river ribbon is not continuous; Lead reading (to be confirmed by Coder 4): steep stretches over netDrySlope 0.12 are dry; Lead proposal, NOT approved: steep stretch = narrow fast open water (rapids, last to freeze), ties to [[ice-and-wet-decisions-12-15]].

**12-15 late, waterfall:** director on the rapids proposal: "it could be a position for water fall too YAY" = he likes steep stretches staying wet, and wants waterfalls at the steepest ones. Coder 4 asked to cost three classes (normal / rapids / fall), sketch only, not built. Real-world facts given to him: a fall in deep cold freezes from the outside into ice columns while water still runs behind; spray freezes on nearby trees and rock (rime); the plunge pool often stays open; you hear it from far away.

**12-17 (replaces "200 m flat start"):** director: the flat start felt too big on his walks; home is in a valley now, not a bowl, and the long view down the valley already feels wide. Start flat area = 120 m across (ordered from Coder 4, live setting); he is open to loosening it "a lot". Home beside a river (no lake) is fine; home at least 1.5 m above the water (Lead).
