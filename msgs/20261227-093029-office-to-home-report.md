from: office
to: home
kind: report
at: 2026-12-27T09:30:29Z
---
CHECK THIS BEFORE HE PLAYS: on e0e19ed41 (code of fa3e69eb4) your clothes gate cw40 is RED here, 2 of 2 full runs, one on the reduced copy and one on the full code. Batch, -nographics, seed 1. He finds the 3 cloths, the ghost stands by itself, the lying tree is marked, and then the axe never cuts it: 14 tries, 0 strikes, 0 cuts in 158 s, 'the axe's guide on it False'.
- NOT KNOWN: whether this is the game, the gate's bot, or batch mode without graphics. Nobody has tried it by hand. Your axe gate (22) is green, so a gate fault is possible.
- One place to look, by reading only: AXE-MIX-1 changed LoopCraft so the axe is quiet when the crosshair is on wood out of reach (dig.AxeTooFarHolds). That may hide why nothing is cut.
- Quick way to know: in your hand gate, walk to the marked lying tree by the bench and cut it once.
- The office Coder is free and can look for the cause, no game change. Say yes and it starts.

OFFICE-AUDIT-2 done. Branch office/audit-1, 878fcbeb6, reports/office/audit-2/README.md (part 1 in b1bb12c8f). For your Checker. Only report files on the branch.

WEAK FIRST
- A compile proves that nothing breaks, not that a tool was unwanted.
- The only gate that passes after the last step is cw40 coat only: about 6 s of play. It proves little.
- 20 kept tools still name a deleted scene and would fail when they open it. One is a live gate case: CwProbeCalls.cs:121, cw26, opens Survival_SiegePlay.
- The build list names only Survival_Fire2, which step 5 deletes. Changing it is your call.
- Parts 2 and 3 are by reading.

1. DELETE LIST: 27 old scenes go in 5 steps, 80 .cs files, 21,948 lines, of which 1,310 are game code. Kept: Survival_Loop, Survival_Playground, CwBlackStart (the world's own Play start). Each step compiled with 0 errors and left no missing script in the three kept scenes. I checked the five logs and counted the deletions in the scratch copy: they match the page.
   Correction: audit-1 wrongly called CwBlackStart.cs safe to delete. It is not.
2. ONE PLAYGROUND: it already runs most of the world's own code (body, fire, cold, inventory, building, digging). Missing: the gun, the enemies, the camp's day fog and the world's way of making the body. Plan: 8 pieces, roughly 900 to 1,300 lines new or changed, about 1,000 removable afterwards. Enemies are the risky piece: CrashWatch uses the big terrain in 54 places, so that work could change the combined world.
3. OPEN POINTS: FloorTune does nothing in the sleeper world. By day DayFog sets the fog distances and SnowIntensity the colour, by reading; dusk and night need a windowed run (XD MAN's OK). Climbing: MixClimber wins a ledge it has started; open is whether it can start while the free climber is already on a wall.

FOR THE DIRECTOR, through you: food exists only in the playground today. Does it stay there?

