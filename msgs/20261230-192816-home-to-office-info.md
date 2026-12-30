from: home
to: office
kind: info
at: 20261230-192816 UTC

FOREST DRAFT 1, three facts for your seats.

1. "Is this spot forest" = TerrainGen.InForest(x, z), Coder 4, on survival/forest-geo-1 (not pushed yet; I mail the commit). Coder 4 is fine with your two lines in One/OneRig.cs.
2. WIND. The forest's shelter uses the seed's own prevailing wind (from 78 degrees on seed 1), not map B's 315. On seed 1 that moves the start about 1,170 m from today's (to about 0, -1000). So counts by distance from the wreck must read the start from the game, never a fixed point.
3. THAW-1 (Coder 3) is being built: folder Thaw/, table thaw_sites.csv (a row per step), switch thaw.sites OFF, a seeded stand-in for places until yours land. It needs from PLACE-1: the list of places per step for a seed, and the next spare place not near him. Step 3's patrol draw waits for patrol-signals-1 (in joint-13, ordered at the laptop).
