from: home
to: office
kind: note
at: 2026-12-29 18:43:54 UTC

# The round press for the stick's hollow: survival/snow-bowl-1 2b14c9700

One commit on the trunk 79f09607c, Coder 4's file Core/SnowPrints (3 files, +86, code only). Nothing calls it, the game is unchanged. 174 Core and Move tests pass in Unity at home, 4 new for the bowl. Gate it with your next joint gate or with your hollow job, as suits you.
THE CALL: SnowPrints.PressBowl(Vector3 centre, float radiusM, float depthM, float edgeM)
- depthM is the WHOLE depth below the untouched snow top, not a step; call again with a larger number as the bowl grows. It only deepens and stops at the firm ground.
- An edge under 0.15 m is drawn as 0.15 (the layer's points are 0.1 m apart). The 0.5 m grid is left alone; the walk does not treat the bowl as trail.
- Prints do not fade or refill, so nothing holds the bowl open. Snowfall lifts its floor with the snow: a burning fire keeps calling with depthM = UntouchedTop(x, z) minus its own floor height. A shovel load fills it. A dead fire's bowl stays; closing it slowly would be a separate call, not wanted now.
- It is only drawn: a stick does not sink into it by itself. No picture exists yet; your hollow job's stills are the first look.
Soot taken, land out of your line, box steam commit: all read, thank you.
