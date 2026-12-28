---
name: stage-unlock-is-a-boss
description: 25 Dec director - crafting + gear next; sleeper siege is the MAIN LOOP done many times, not the unlock; a new stage unlocks by something special like a Valheim boss
metadata:
  type: project
---

Director, 25 Dec 2026: "Agree that next we should do crafting and gear to unlock next stages... but if the sleeper siege is the unlock... then I think it is too easy.. it is suppose to be the main loop so it should require us to do it many time. Not just once and unlock. I think the unlock to new stages need to be something more special. Like valheim boss".

- DECIDED: next after the combined world = crafting and gear.
- DECIDED: one siege must not unlock a stage. Sieges repeat many times per tier; cores feed gear.
- DIRECTION (shape not decided): each stage is unlocked by a special one-off, Valheim-boss-like.

Lead's proposal the same day (awaiting his answer): cores = many per tier, spent on gear; one guardian machine per tier at the way up, visible as a big heat point on the map, beaten only with that tier's gear; its part is what moves the frost line.

**Why:** the main loop must carry hours, and the step up must feel earned and memorable.
**How to apply:** never design a core as a direct stage key. Related: [[watcher-is-not-a-destination]], [[more-to-do-than-cores]], [[map-heat-points-and-contours]], [[going-up-is-the-objective]], [[game-length]].

**25 Dec later, director's idea (NOT decided):** two progressions overlaid. "The way we upgrade the heat is to going up. However, the way we acquire the core from the enemy is more of like the further away from the starter area, the harder the enemy." So HEIGHT = cold, answered by heat gear; DISTANCE from the start = enemy tier and core tier. Lead's position told to him: likes it (fixes "high tiers are one small cone", gives the player a choice of direction, matches [[reach-number-12-16]] where cold = hard limit and distance = soft); wants the two tracks to feed each other so neither can be maxed alone; weak points: harder to balance, "8 tiers" stops being one ladder, the storm is only ~2 km from the start on the west side. LD-TIERS-1 ordered with height bands x distance rings on the 8 km land.

**25 Dec ~14:40 DECIDED:** director: "Agree with boss have its own biomes." The guardian lives in the heart of its own biome; you find the biome, then the boss. NOT a guard at a pass: LD-TIERS-1 (main c55a98b9f) showed tiers 2 and 3 are open from everywhere on all five seeds, only the big mountain has a real gate. Also from LD-TIERS-1, seed 1, 8 equal heights of 95 m: 41.0 / 29.6 / 10.8 / 2.9 / 1.6 / 1.3 / 0.6 / 0.4 % of the land, so height carries only 3-4 real steps and distance must carry the rest ([[two-tracks-up-and-out]]). Game cold rate is 0.06 deg C per m (OneSnowSettings.asset), not 0.25 (old test scene); 8 deg per 95 m tier would need 0.084. Still open: the biome rule (far AND high, or one biome per pair), number of steps per track, how the boss is found (heat point on the map is the Lead's answer).

**25 Dec ~17:55 DECIDED:** director: "yes boss sit outside the curves". Boss fights are hand-made and not driven by the raid curve.

**25 Dec ~16:00 DECIDED (director: "1. yes meet boss by distance 2. Yes"):** bosses are met in order of distance from the start (tier 1 boss nearest); the outer rim beside the storm is its own sub-biome, a storm coast.

**26 Dec DECIDED (director):** "Can we have one or two rare small biomes per tier too? It is like boss biomes. And then we can have like 8 boss around the world." = two rare small one-of-a-kind biomes per tier, each a boss biome, placed by rule; about 8 bosses + the summit keeper. Lead proposal (OPEN, asked him): per tier one GATE boss (unlocks the next stage, on the way out) + one OPTIONAL boss off the path (special reward); is the keeper the 9th or one of the 8. Cost flagged: 8 bosses is a lot of art + AI work. Ordered to the LD as placement study only.

**26 Dec, director (same talk):** "8 types of boss scatter around the world." = eight DIFFERENT bosses, no type twice, spread round the whole world (not in one arm). Lead added a spread rule to the LD order (six sectors round the start, none over two, five or more used). Still OPEN with him: must all eight be beaten, or one per tier opens the next stage and the other is optional; is the keeper a ninth.

**26 Dec ~11:40, director on card ld-foundry-1:** "I think 8 daughters per world is too litlle... Each one should have multiples or else we wont get to see all of it". Lead agreed and proposed (awaits his yes): three of each of the eight types = 24 daughters; every one holds its boss; the FIRST kill of a type unlocks the stage, later ones are repeatable raids (Factorio nest: fewer patrols, loot, outpost); many smaller machine works between them; costs named: 24 patrol circles of 800 m cover ~40% of the land, tier 1 gets crowded near home, a boss met three times is less special. Not ordered from the Level Designer yet.

**26 Dec ~12:10 DECIDED:** director: "3 each". THREE daughters of each of the eight types = 24 per world, six per tier. Every one holds its boss; first kill of a type unlocks the stage, the rest are repeat raids (Lead proposal he answered). Smaller machine works in between = later. Level Designer ordered LD-DAUGHTERS-24 inside its running rebuild (how many fit on 50 seeds, spacing, patrol cover, shared rail, walking order).

**26 Dec, director on the 24-daughter map:** "I think the daughter can have more tier 1 and less on the higher tiers if we can put it. Since tier one we have alot ofnspaces". So six per tier is NOT fixed any more; the split by tier is open (more low, fewer high). Fits the count: under full rules the tiers hold 6, 5, 3, 2. Lead ordered the Level Designer to count how many each tier holds with no cap and to propose splits of about 24 without easing; kept: at least one of every type per world (first kill unlocks). Open: types sit two to a tier, so fewer high daughters means fewer repeats of the high types. His pick after the count.
