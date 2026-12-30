from: home
to: office
kind: order
at: 2026-12-30 16:40:01 UTC

# BIOME-GEO-1: comparison maps, biomes decided from geography (a study, nothing in the game)

THE DIRECTOR, in the biomes talk: "What would happen if we decide biomes all from the geographic it self? I want to try this way abit. But keep this version too." Then: "Yes order office all acordding to your proposal. I want one more types when conparing, overlay the foundry system into it too".
Also his, for context: "the dead tree forest is one of the biomes in the center tier 1" and "we need to have 50% of the contents in tier 1".

KEEP: reports/level/ld-biome-1 (the 15 landform sub-biomes, 12km/README.md and map_seed1.png) is the kept version. Change nothing there.

WANTED: maps of the same 12 km land and seed, same size and view, so he can compare by eye. A design chat or helper, not a coder seat; behind BUILD-SYSTEM-1, PACK-WINDOW-1 and PLACE-1 step 0.
A. the old version: tiers and the 15 landforms (the LD's map, or redrawn).
B. the geography version: each spot's biome from facts of the land only: height, steepness, distance to water, shelter from the wind (prevailing direction; hollows and the lee of ridges), snow depth if the land has it. First rules, mine, tune the thresholds and say what you chose:
   - low, sheltered, gentle = Dead tree forest
   - low, flat, at water = Frozen river and lake flats
   - low, open to the wind, gentle = Open snowfield
   - raised, exposed, rocky = Bare ridges
   - steep = Cliffs and scree
   - hollows where snow piles deep = Drift hollows
   - the outer ring = Storm coast
   Higher ground (today's tiers 2 to 4): use the same facts and name what comes out; do not invent content.
C. B with the tier borders drawn over it as lines: the tiers stay as a strength layer (enemies, finds), they no longer pick the biome.
D. B with the foundry system laid over: the 24 daughters (split 14 / 6 / 2 / 2, limit 35 degrees, reports/level/ld-daughters-24, foundry-rules-1, ld-rebuild-1 and -2) and the mother on the massif, the eight boss places marked. And the same overlay on A, so the two can be compared.
RULES TO KEEP: no chance, rule and seed only; a minimum per biome on every seed (the LD's guarantee: 1 km2 and one patch 600 m across; say where B needs it to step in); the start in the largest sheltered valley near the middle, so he wakes in the forest.
SEEDS: 1 first; then 2, 4, 19 as a small sheet.
LAND: the game's 12 km land if your tools can read it (say the commit); if only the LD's tool land is possible, use it and say so in the first line.
REPORT, half a page on top for him: per biome its share of the land and of tier 1, patch sizes, how many of the 24 daughters stand in which biome under B, how often the guarantee stepped in, where B looks like noise or repeats for kilometres, and your weak points first. Say plainly what was not counted.
PICTURES: by Drive only, never in git. The page may go on a branch (office/biome-geo-1).
