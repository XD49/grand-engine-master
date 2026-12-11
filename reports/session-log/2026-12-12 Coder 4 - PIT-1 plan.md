# PIT-1 plan (Coder 4, 12 Dec): finer snow where the player digs

## Plan
1. **Start from what exists.** Dig2 already has a sparse fine edit layer (`FineGround`, option C) and `FineMesh`, which builds 1 m tiles with a mesh and a collider. The land chunks hide under it (`GroundChunks.HideUnder`). Today the game runs `OneGrid` (`FineGround.OnTheGrid`), so it is unused. PIT-1 revives it as a snow-only refinement of the one `SnowField`. There is no second snow store.
2. **The patch.** One 0.5 m coarse cell becomes 5x5 fine points at 0.1 m. A patch is made only when the shovel takes from a cell whose neighbours differ by more than ~0.25 m (a wall forms). Each fine point stores only its offset from the coarse cell's bilinear surface.
3. **Snow is conserved.** The coarse cell's loose and packed depth always equals the mean of its patch. The shovel writes the patch, then the coarse cell gets the mean. Melt, drift and packing write the coarse cell, and the patch spreads that change over its points, keeping each point's offset. So the drift, the fire melt and the packed base are never computed twice.
4. **Mesh.** `FineMesh` tiles draw the patch with a round rim: 0.1 m points, so a 1.5 m pit is 15 points across. The coarse chunk hides under its patch cells (`HideUnder`). Walking, prints, the sack and trunks ray against the patch collider, as they already do on `FineMesh`.
5. **Fire.** `FirePos` and the shelter rays read `SurfaceHeight`, which looks into the patch where one exists. The firelight on the walls is free, because the walls are lit geometry.
6. **Drop.** When every point's offset in a patch is under 3 cm (drift filled it, or it was levelled), the patch is removed and the coarse cell stays.
7. **Save.** Patches save as offsets per cell, with the cap and a version number. An old save loads with no patches.
8. **Cap and cost.** Target: at most 64 live patch cells (about 16 m² of dug detail) with the oldest flattened first; 25 floats + 1 tile of mesh/collider per cell (~1 KB); rebuild ≤ 0.3 ms per dug cell, inside the PerfCheck budget. These are measured numbers to report at the checkpoint.
9. **Checkpoint.** A real-keys run: dig a 1.5 m pit, lay and light a fire at dusk. Stills from the player camera and 70° down against the bonfire photo, then a blizzard drifting the pit in.
10. **Tests.** Conservation (sum before = after for dig, melt, drift), drop-when-flat, save/load round trip, and the walker/sack heights on a patch.

## Cons
- **The risky join** is where a 0.1 m patch meets the 0.5 m grid. The patch's edge points must equal the coarse bilinear surface exactly, or there will be cracks and steps. The fix is to pin the outer ring of offsets to 0 and only dig inside, and to have the chunk's hidden vertices drop under the patch.
  - A pit wall right at a patch edge gets a soft 0.5 m slope there. So a dig makes patches for the touched cells plus a 1-cell border.
- The drift spreading coarse changes over the patch keeps the pit's shape while it fills evenly (the floor rises, the walls stay). Real drift fills the upwind side first. That is good enough for now.
- Two colliders (chunk + patch) at the join may snag the walker. That needs a check in the run.
- Dig2's option-C code is older than the one grid (LEVEL-PACK, prints, packed base), so some of it will need rework, not reuse as is.
- My context in the current chat is high. I recommend the build starts in a fresh Coder 4 chat from this plan + the hand-over note.
