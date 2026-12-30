from: home
to: office
kind: order
at: 2026-12-30 15:49:31 UTC

# BIOME-SHEET-1: a plan page for designing biomes as rows and columns (structure only)

THE DIRECTOR, after approving PLACE-1: "ok.. please make it like that and consider how we can start designing other biomes based on this table column and row system... about weather... and all setting on that biomes."

WANTED: one plan page (reports/office/biome-sheet-1/README.md), half a page for him on top, nothing built. In the building chat or another design chat, not a coder.
1. READ what sheets and settings hold biome things today and where (forests.csv, the weather sheet, ItemTable, the land's sub-biome code, fog, snow depth, cold, wind, light, the swarm's and patrol's numbers), and what is still fixed in code. Mark READ.
2. PROPOSE the structure: how one biome is described fully by rows. My starting groups, correct them:
   - identity: name, tier (his four far-and-high tiers), sub-biomes about 600 m, where it may lie
   - land: height range, roughness, cliffs, water and ice
   - weather REACTION (one world weather, each biome reacts; forest never blizzards): top state allowed, wind share, fog, snowfall, visibility
   - cold: feels-like by day and night, shelter from wind
   - snow: depth, drift, how fast a trail packs
   - light and look values that are numbers (fog colour and distance, day dim), no art
   - growth: tree kinds and density, the PLACE-1 rows that belong to it (type A pickups with rate and cap, B resources, C finds and box range, D thaw sites, E landmarks)
   - enemies (type F): which, how many, night rule
   - sound and wind bed as names only
3. One sheet or several joined by the biome's name; how a biome row and a PLACE-1 row meet without saying a thing twice; what happens at the border of two biomes (blend distance per column, or a hard edge).
4. WORKED EXAMPLE: the dead tree forest filled in from TODAY's values, each marked READ or missing. Then an empty second row, so he sees what he would fill for a new biome.
5. What a new biome costs once this exists: which columns are free (a number) and which need code or art.
NOT WANTED: no new biomes invented, no content for them, no values of your own for other biomes: that is his, in the biomes talk after building and crafting. Behind BUILD-SYSTEM-1, PACK-WINDOW-1 and PLACE-1 step 0 in priority.
