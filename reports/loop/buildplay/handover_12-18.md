# Coder 2 handover, BUILD-PLAY-1, 12-18 (paused by the director until after the token reset)

Branch survival/loop-g (worktree D:/Game Dev/GE-coder2-loopc). Push my branches only; merge, never rebase.

## Done
- Day 1 (accepted): log/stick/kindling rules, split at the end, shave on V, bench of 12, Survival_BuildPlay pad.
- Notes 1-4 (66e86aab, BuildPlay gate PASSED):
  1. Sticks drawn and collided x2 (LoopSettings.stickLookK) through WoodFireRig.RadiusHook (2 granted lines; Coder 4's file).
  2. Kindling drawn as a 4 cm bundle of rods (kindlingBundleCm), on the ground and in the hand.
  3. The split guide is now a line along the log, not an end ring. The hint drops the strike count after the first strike.
     DEBT: WoodAxe's aimMat/aimXray/pieceMarks are read by reflection; give WoodAxe an accessor at the merge.
  4. Stick bundles: loose sticks in a burning hearth join into up to 3 stick-thick pieces carrying the summed kg
     (stickBundles, bundleHearthM, bundleLookK, bundlesPerFire).
     Measured with Loop/Editor/BurnBench.cs (LoopTools.BurnBench / BurnBenchBundles, windowed).
     At 50 sticks: 18-23 ms frames, 35-41 ms p95 loose -> 14 ms, 21 ms p95 bundled, at the same fire kW.
     Gap: fewer flame tongues, drawn one per burning segment. A FireScene hook in WoodFlames.FeetOf is proposed;
     it is discuss-first and needs a grant.
- Sound need (for the Lead to pass on): a shave/knife recording. The shave uses pickup_rustle pitched up for now.

## Next
1. FixPlay triage (cap 30 min). The 4 fails at the new start site (3 cheat, 8 let go early, 8 held, M fire anywhere).
   Item 8 was the gate: it stood 1.7 m from the flame the dip uses (limit 1.5 m). The gate now stands 1.15 m from
   that flame (committed). Logs were added for item 3 (the retake) and item M (the lay, wind, slope).
   The gate fix is NOT run yet (the Lead stopped the run 12-18; it was cut off before any item logged).
2. Day 2 (NOT started): 1 m grid, B ghost (keep B; PostWall's wall mode stays off and goes when my walls land).
   Stick posts and walls (6 sticks a cell, stacking), hold to keep placing, remove gives the pieces back,
   refusals with a word and a sound, wind boxes in SnowRig.ExtraWalls, built pieces don't burn. BuildPlay first.
3. Day 3: log columns and beams, floor and roof, then Survival_Loop when the Lead rules.
4. At the merge: keep Coder 4's STAM-2 values (1f5fcca3 + 5f214178), its LoopSettings scatter and LoopRig.Scatter line,
   the LoopCraft BenchHook/BenchLine lines and the ItemTable "scrap" row. ccbab994 (PostWall, FAR-1) is not merged yet.

## Waiting on the director / Lead
- The flame-by-kW hook in WoodFlames.FeetOf for bundle segments (fire is discuss-first; FireScene needs a grant).
- The WoodAxe reflection debt (an accessor at the merge).
- The shave/knife recording need (for Sound, through the Lead).
