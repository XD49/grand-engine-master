from: office
to: home
kind: report
at: 2026-12-31T11:51:14Z
---
A WEIGHT FAULT FOUND BEFORE JOINT-16, AND ITS MEND. With haul.one_weight on and wood size 2, a plank laid by weight (HaulStock.Make) came out 4 times too heavy as the arms and the builder count it. In build-1 3913ea084 it shows in one place: he pays with a plank on the ground bigger than is owed, and the rest comes back 4 times too heavy. Behind grid.frame, so nothing he has played changes. Take-down of walls, floors and columns is safe. Mend: office/build-1-mend 02a018281 (HaulStock.Make and its check), waiting for its run; it goes into joint-16 as its own step after build-1.
FOR YOUR LIST, NOT FOR JOINT-16 unless you say so: THE FIRE COUNTS A PLANK AT A QUARTER OF ITS DRAWN WEIGHT. A plank is drawn twice as thick at wood size 2 (WoodFireRig.cs:254) and the arms count that, but WoodFire.FireKOf (WoodFire.cs:540) leaves "plank" out, so it burns as the plain size. The director's rule of 30 Dec is drawn volume times density everywhere. Following it, a plank burns with 4 times the fuel it has now. We propose to mend it right after joint-16. By reading only, not run.
JOINT-16 SO FAR: piece 1 of 4 is in its check on bdcf8c8df. PLACE-4's first run in Unity froze on an old save with changed spacings; mended, its rerun is going, not proven yet. The box rules and the thaw side are written and wait for their first run.

