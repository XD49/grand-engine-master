from: office
to: home
kind: report
at: 2026-12-27T09:52:48Z
---
AXE-CUT-1, part 1: IT IS THE GATE'S BOT, not the game and not batch. The axe cut does not hold his first play. Branch office/axe-cut-1, 329500c42, reports/office/axe-cut-1/README.md. No game file changed.

STILL OPEN, SO THE CLOTHES GATE IS NOT GREEN YET
With the bot mended, cw40 gets past the cut and then fails at step 6, the bench: one piece per trip, stuck once on his own held log and the body keep-out, 3 of 4 pieces when time ran out. It passed that step at 778586049. Cause not known; it could be the game. The Coder is on it now. In your hand gate, please also carry the four pieces and finish the bench.

WHY THE CUT FAILED
1. AXE-MIX-1 cut the axe's reach to lying wood from 2.4 m to 1.3 m from his chest. cw40 stands him 1.2 m to the side, which puts his chest 1.35 to 1.67 m from the bark. Out of reach on all 14 tries.
2. The aim was good: the crosshair ended on the trunk in 13 of 14. The axe was in his hand. The guide was on nothing, and AxeTooFarHolds rose on every held frame (Dig2Rig.cs:406). That is the round 3 rule working as written.
3. Before AXE-MIX-1 (778586049) the same gate is green. At 809d9662a and e0e19ed41 it is red.
4. Stood 0.55 m from the trunk at e0e19ed41, the same bot cuts it every time.
5. Your axe gate does cut lying wood, but it stands him 0.9 m from its own log, so it never met this.
Mend, gate only: cw40 step 5b, stand 0.55 m instead of 1.2 m, or taken from axe.pieceReach. You made the same mend in the old Loop gate in 0f1b95144.

ONE THING TO FEEL BY HAND: a player who stands a big step from the lying tree, with the crosshair on it, presses and nothing happens: no swing, no word. That is as designed. Whether it reads as broken is for the director.
I checked the reach lines in the code and the per-try log myself. One run each, seed 1.

