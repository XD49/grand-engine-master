---
name: one-building-kit
description: 26 Dec DECIDED - one building system for the world and the player; giant landmarks may use the same system but cannot be mined through
metadata:
  type: project
---

**26 Dec DECIDED (director):** "Yes one building system for the world and the player. With the giant landmark ( might be the same system.. but you cant mine through it )"

- World structures (daughter foundries, rebel works) are made of the same pieces, on the same grid, as what the player builds with. The player takes them apart for material and can build with it.
- Giant landmarks (the mother's wall, the gate, the summit tower) MAY be made in the same system, but the player cannot mine through them.
- Lead's proposals, not yet confirmed by him: art directions become material families (wood, rebel bolted steel, machine poured concrete and cast steel); a running daughter's heart cannot be taken apart; pieces, not single blocks.

**Why:** one system instead of several art sets and two building rule sets; it joins the building system, the procedural daughters ([[story-holy-foundry]]) and the one shared rail system.

**How to apply:** Art draws every world piece on the building grid from the first day. Nothing of this goes to departments until the world idea is checked ([[concept-art-leads]]). Costs to watch: many loose pieces (far ones must merge), the crumbling rule at foundry size ([[floor-and-structure-decisions-12-20]]).

**26 Dec ~14:00, director on cards art-sides-1 + art-daughter-1 (REVISE, yes to every question):** "The looks is ok but is it possible to have design the whole look from 1x1x1 block ? Develop the building system from the wall mechanic we already build ? We can add new types of block for it. So this means the works need 2 parts. The blocks design and the combination of blocks to create the looks" and "Right concept but it should have more smaller modules doing certain task so we can swap the modules around in the procedule generation of the daughter". Lead's reading: the one building kit = BLOCKS on the 1 m grid of the built wall mechanic; work in two parts (block types, then combinations); the daughter = small one-task modules a generator can swap. Art ordered ART-BLOCKS-1; it replaces the kit pieces.

**26 Dec ~15:50, director on Art's block pictures (ART-BLOCKS-2):** "I thinkn the foundry need to be more like dungeon where we dont know what to see next. It can be large and could have multiple buildings and connecting path way. Outdoors indoor. Please think of minecraft village ( with each house work as one production station.. so it need to be bigger than one minecraft village) is there a possibility that the daughter itself is one types of small biomes. Current layout is too uniform. However i like the box set of foundry and like that it can create this shape."
- DECIDED: the block kit is liked and stays. The single square building with a grid of rooms is rejected (too uniform). The 33x34 vs 27x28 size question is void.
- Direction: daughter = a compound of separate station buildings (one production task each), connecting ways, outdoors and indoors alternating, laid by rule from a seed, bigger than a Minecraft village; he must not know what comes next.
- His question, the Lead said yes (my view, not yet his decision): the daughter is its own small biome (fits "boss has its own biome").
- Ordered: ART-COMPOUND-1 (Art: stations, three layouts from three seeds, 150-250 m, 8-12 stations) and LD-DAUGHTER-BIOME-1 (LD: what the land holds at 150/200/250 m, landform shapes the compound, biome ground rule).
- Open (Lead's, to put to him): where "entering" is for the big raid in a spread compound; cost of 24 compounds (blocks, streaming).

**26 Dec DECIDED (director):** "I think the whole compound is walled up. So entering is entering the walled compound" -> one outer wall round the whole daughter compound; crossing it starts the big raid; the wall is the biome edge. Passed to Art and the LD.

**26 Dec, director's REQUIREMENT (his word):** "is there away to optimized block placing like minecraft that we can have whole building system be like this and all other land mark" / "inside the compound it needs to have rail loading and all working foundry system. And the walled compound needs its own security system" / "we can go in detail with the mechanic later but notes that this is my requirement and we should try have this one pass".
- Requirement: the compound is a WORKING foundry with RAIL LOADING, and the wall has its own SECURITY SYSTEM. Mechanic details later; build it in one pass, not piecemeal.
- Block tech (Lead's answer, not built): yes, the Minecraft way: blocks stored as grid data in chunks, each chunk drawn as one merged mesh with hidden faces dropped, only the touched chunk rebuilt when a block changes, shaped pieces drawn as instanced copies, far chunks as simpler meshes, chunks loaded near the player only. Landmarks = the same data with an unbreakable flag. Owed: a coder's study of how today's building system stores pieces and what moving to chunks costs (after the combined world push; no code before he has played).
- Ordered on paper: SYS-DAUGHTER-2 (Systems: foundry flow, what the player can do at each station, wall security, build order); Art told to show the loading yard, production order and security as built things, and to count plain cubes vs shaped pieces.

**26 Dec DECIDED (director):** "study block technique later after the combined world" -> BLOCK-TECH-1 (coder paper study of chunked blocks) waits until the combined world is pushed.

**26 Dec DECIDED (director):** "Compound size 250" and "higher daughter need different configuration. Not compound butbcould be more like fortress".
- The walled compound is about 250 m across (low daughters, tiers 1 and 2, wide ground).
- HIGH daughters (Lead reads this as tiers 3 and 4, steep ground) are a FORTRESS from the same blocks: tight, stacked, stepped up the slope. Still a working foundry with rail loading and security.
- Lead's reading, not yet his word: steep landforms (Lone Hill, Wind Gap) take the fortress form instead of cut steps. Ordered: one fortress layout from Art; LD-FORTRESS-1 (footprint, slope rule, counts).

**26 Dec DECIDED (director):** compound or fortress is picked by the TERRAIN, not the tier: "It depend on the terrain available.. if tier 3/4 have more place that slope but can work then we can change the rule to build on slope too". Lone Hill and Wind Gap take the fortress form: "Yes". He asks: "Should we allow building in slope too ? Cannwe discuss ideas for this ?" -> OPEN, in discussion (Lead gave options 26 Dec; older open trap: level vs stilts, foundation-terrain-decisions).

**26 Dec DECIDED (director):** "I agree with post and step together and digging is player free choice" -> building on slopes: POSTS (level floor, posts down to the ground) + STEPS (building follows the slope in levels); digging flat is optional. Holds for the world (daughters, fortress) and the player. Open: the steepest slope that can be built on (Lead proposed ~35 degrees; LD counts 25/35/45), post length and weakness (fits the crumbling-floor rule), cost. No code until he has played the combined world.

**26 Dec DECIDED (director):** "I think we need similar system to valheim where post need to dig into the ground to be stable and we later can have something like foundation block" -> a post must stand IN the ground to be stable (Valheim-like support); a foundation block comes later. Ordered on paper: SYS-POSTS-1 (Systems).

**26 Dec ~22:45, state of Art's block work (session Art):** ART-COMPOUND-1 v4 pushed (page `reports/art/art-compound-1/`, older versions in v01-v03). Working files `ArtSource/Buildings/Blocks/compound_v03` and `fortress_v03`. Done: station order from the seed (up to 3 stations left out), seeded fortress on poured walls + machine beams (lone posts max 4 m, no foundation block), front with outline, boss ceiling on the beam (Art's stand-in rule: 16 m span, floor reaches 3 m), one daughter running/crippled/dead. Weak: fortress 305-432k tris (beams dearest, need a far piece), walls can be bitten (worst 1,088 blocks fall), crippled reads too like running from above, no scorch. Waits on the director: SYS-FORTRESS-1's two foundation block questions, the 1.5 m flap/drain against the 2.4 m rule. Not done: starved kind, dead rebels, smoke, iced doors, lift, goods routes; post and beam pieces not in the kit's .blend, import list or `place()`.

**26 Dec DECIDED (director, "Agree with ur slope verdict"):** slope limit for what stands on the ground = **35 degrees**, no cut into the rock; split of the 24 daughters = **14/6/2/2** (tiers 1-4). On the study lands 49 of 50 seeds hold 24 so; the one seed out is the Lead stand-in to leave out of offered seeds. Fortress posts: Art's v4 fortress has none longer than 4 m alone; see the state note above.

**26 Dec DECIDED (director):** "I think we need a few hand made module that connect to gether like minecraft. I think whatvyou have is correct soncontinue onward" -> daughters (and other built landmarks) = a few HAND-MADE modules (station insides, 2-3 variants each) joined by RULE + seed (which stations, order, place, turn, yards, ways, wall, gates, state, footing). Not block-by-block generation of rooms. Lead prefers 24 daughters over 16 (told him, with the condition that layouts vary and other layers fill gaps); he has not said the number again, 24 stands.

**26 Dec late, director (idea, not detailed):** scout TOWERS on the ground so the enemy holds the high ground; "maybe it is random some daughter have tower". Lead reading: which daughters carry a tower is set by rule + seed (never chance). Not designed; goes to Art with the security system. Shown on the world deck.

**27 Dec ~00:30, state of Art's block work (session Art):** ART-COMPOUND-1 v5 on main (page `reports/art/art-compound-1/`, v01-v04 kept). Files `ArtSource/Buildings/Blocks/compound_v04`; fortress unchanged in `fortress_v03`. Done: the CONNECTION rule (door 3x3 m at floor height, 5 m from corners, 13 at the melt house; pipe end 14 m up; rail end at the loading yard) with a test, `joints.py`; three hand-made variants each of loading yard, melt house, joining hall (`variants.py`); seeds 2, 12, 22 show all nine. Any new variant must pass `python -B joints.py`. Weak: layouts slow (up to 18 min a seed, pipes find no way), only 3 of 11 stations vary, melt variants share furnace + boss room, joining halls alike from outside. Next if wanted: variants of the other eight stations; fortress with variants after the foundation block answers. Scout tower idea not started. `CACHE` folder must be emptied after rule changes.
