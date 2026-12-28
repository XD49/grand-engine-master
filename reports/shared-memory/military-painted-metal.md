---
name: military-painted-metal
description: 12-23 metal look target = the Frontier v01 mood pictures (dark frosted industrial steel, warm light on cold); the Metal Slug / military idea was withdrawn minutes later
metadata:
  type: project
---

12-23, director, during the Material Maker trial order (ART-MM-1). First: "Dont need to be dark steel now. Now its more military style metalslug style metal." Minutes later he WITHDREW it: "In sorry. Just try to have this looks", linking his artifact "Frontier v01: trips, outposts, siren, blizzard" (https://claude.ai/artifact/VtQ4WfCQD5dySwJ4n8uet7). Same pictures are in the repo: `reports/explore/world/frontier_v01/` (02_outpost, 03_siren_board, 04_blizzard show the metal best).

So the target look for metal and props is those mood pictures. Lead's reading (mine): dark grey to blue-grey bare and old-painted industrial steel, almost no colour; local brown-red rust at seams and bolts; frost and packed snow on top faces; thick bolted plate, pipes, cables; the only colour is light (orange fire, small red/green lamps), so roughness matters more than hue.

**Why:** he wants art judged against pictures he already likes, not a new style word. Fits [[washed-out-look]], [[elden-ring-cyberpunk]] and [[dark-world-light-is-the-tool]].

**How to apply:** art briefs point at the Frontier v01 pictures and put the matching picture beside each render. Do not brief "military / Metal Slug". Art trial ART-MM-1 runs in session art-crash-props.

**12-23 Material Maker verdict (director):** "Agree with wall yes, prop no and trying it on one real wall in unity." Material Maker (free, exports from the command line in ~13 s) = walls, floors, large plates. Props keep our paint script, darkened towards the Frontier pictures. Trial files: `ArtSource/Materials/MaterialMakerTrial/v2_frontier/`, report `reports/art/art-mm-1/`. Unity wall test = MAT-WALL-1 (coder-raider), `reports/art/mat-wall-1/`. ozz-animation was asked about and dropped (C++ runtime, no use on Unity).

**12-23 wall trial verdict (director, on MAT-WALL-1, branch survival/raid-fix-1 c4c982b62):** carry on. "During day time it must not looks too contrast. And check the scale. And I think the part that looks like column needs it own texture seperate from the wall part." Ordered: Art ART-MM-2 (lighter plate by day, scale check, own post/column material, more relief in the normal map); coder-raider MAT-WALL-2 (wall shader: world-metre mapping + snow on top faces, real wall parts, separate post slot, scale still, is the black from texture or lighting).

**12-23 wall tiers DECIDED (director):** "Stone should also be able to mine and haul later. So we should be able to build stone wall later as the upgrade from wood wall." Player-built wall tiers: wood (day one) -> stone (mined + hauled, later) -> steel (late). Art ART-MM-3 makes wood then a full stone set. Mining + stone hauling are not designed yet. See [[wood-and-building-rules-12-18]].

**12-23 (director):** asks whether pixel density is too high and wants different densities tried; and wall edges look "like texture been cut off": wants a horizontal detail on the top edge / where seams meet (wood bracing, metal rail). Art ART-MM-4: three densities (about 40/80/160 px per metre) side by side + trim pieces (top cap, base, seam cover, corner) as models for all three tiers.

**12-23 DECIDED (director):** "I choose 64 pixel/m" for walls (Art pick: 64 px/m, pieces fitted to the 1 m grid; ART-MM-4 5e6a2fc08). Trim pieces not yet judged; whether 64 applies beyond walls is open.

**12-23 DECIDED (director):** "64 for buildings and large area, 128 for small props" (px per metre; replaces the 12-01 lock of 64 then 128 for everything).
