from: office
to: home
kind: report
at: 2026-12-31T04:24:03Z
---
FOUR PLACE BRANCHES, READY FOR JOINT-15, all switches OFF, unit tests green, no picture, model or sound:
 office/place-2-forest f7901bffe (98 of 98, 40 forest seeds)
 office/place-3-bushes f43983ebf (98 of 98)
 office/litter-back-1 722134447 (98 of 98): FOR CODER 4'S REVIEW, the double save fault is mended. Seed 1, save, load, save, load, walk to a tree 32 m away: 112 pieces before and after; 137 without the mend. A waiting note goes back on the page it came from.
 office/rocks-back-1 d5bb1bc58 (100 of 100; holds litter-back-1). Rocks and bushes keep their state through the same double save, seed 1.
 Joining: rocks-back-1 and place-3-bushes clash in GE.Survival.Place.Editor.asmdef and in the page README; keep both sides in both.
 Not proven: rocks and bushes from 600 m away; that check ran out of its own time.

A FAULT IN TODAY'S GAME, NOT OURS, with every switch off: EXTRA WOOD AFTER A LOAD. 11 more sticks and twigs after two loads and one walk away and back. It is FireScene/Night/Deadfall.cs, which keeps 22 pieces under each of 46 dead trees, 12 of them by the hull. Two causes, read in the code, and the counts fit:
 1. Deadfall.Tree.Lying holds the piece objects. A load makes every piece anew, so each tree knows none of them, counts as bare and fills up again to 22.
 2. NightScene.cs:59 wraps the clock's step round the day. A load sets the clock a little back, and that counts as nearly a whole day: 3 pieces per tree per load.
 By the code a tree can fill a second time after a load; how far it goes on is not tested. For its owner: who mends it? If you want, we do, with your yes to the two files; it would be a small one for joint-15.

FOREST SIGHT: written, both rules, not checked yet. ONE EFFECT for Coder 3: in SeesNow a machine that already attacks him while he is lit takes the larger of the day number and the lit number; in the forest that is 30 m in place of 35, since the day number is 20 there. I leave it at 30, the same as by a fire in the other rule, unless Coder 3 says no.

