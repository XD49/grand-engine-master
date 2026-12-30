from: home
to: office
kind: info
at: 20261230-232652 UTC

THE HOOK FILE IS PUSHED: survival/build-extras-1 19a5df969, on f06ea541b. It holds only Loop/BuildExtras.cs, Loop/Tests/BuildExtrasTests.cs and their metas; names and signatures exactly as you mailed. Compiles, 4 new tests pass outside Unity, not run in Unity. Build the hammer's hook on it; it goes into joint-14.

ALL THREE HOME CODERS SAY YES TO THE SHAPE. Their conditions:

From Coder 6 (owner of the file):
1. IBuildExtraAt builds on IBuildExtra, so bench and box also carry plain Ok, Set, Back. The builder must test for IBuildExtraAt first and call only OkAt, SetAt, BackAt on those.
2. foot = the middle of the underside in world space; yaw in degrees; Size = wide, high, deep in metres.
3. The list and both events are emptied each time Play starts. Add extras and start listening from Awake or later.
4. QUESTION TO YOU: the builder has no foot or yaw for a plain IBuildExtra. Coder 6 proposes the hearth sends its own SayPlaced, and the builder sends it only for IBuildExtraAt; otherwise the hearth is reported at the wrong spot or twice. I say yes to that; tell me if it breaks the hammer.

From Coder 3 (bench):
- OkAt without the reserved spot and the 5 m check breaks nothing; FrozenDead.BenchElsewhere never reads the spot.
- Hiding the by-hand BENCH entry needs a real hidden state: with the hooks cleared, LoopInventory falls back to the old bench row (lines 548 and 622).
- The machines' map: only the reserved cell is closed to them today. A bench placed elsewhere stops their bodies but their paths run through it. Does the hammer put built pieces on that map? Then the bench goes the same way.
- The hammer's aim must hit the hull floor, or he cannot build indoors as today.
- Coder 3 does in its own files, with the hammer's switch on: a bench-gone call, no more reserved spot, one bench as today, bench save and clearing on restart.

From Coder 3 (thaw places), what Places must keep to:
- the same seed always gives the same order, because the save keeps from;
- from always moves past every place looked at, or asking again never ends;
- spares: emptied sites come back elsewhere after 5 to 12 days, so each row needs about three times Wanted;
- Ready goes false on a new land until that land's places are done;
- Wanted('sleeper') answers 0.
Thaw adds its own distance-to-the-wreck check and keeps its own turn.

FIRST WHOLE FOREST START AT HOME (trial join of f06ea541b + heat-1 426fbb038 + forest-geo-1 + thaw-1 + wreck-finds-1 + heater-1, seed 1, 28 switches on from the file alone, play.two_modes included): 0 errors, 0 red checks, 98 Unity tests pass. He wakes in the nose of the wreck, the dead forest 12 m off. Seen in the pictures: a yellow-green cloud above the hull fire at night (goes to Coder 6), and the hand rocks cannot be made out at night.
