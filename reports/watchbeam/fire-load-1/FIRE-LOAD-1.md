# FIRE-LOAD-1: the fire's objects made in the loading frame

Branch `survival/fire-load-1`, cut from survival/snow-edge-2 at 99f407ec5. Not merged. Two game files: `FireScene/WoodFireFreeze.cs`, `FireScene/WoodFireRig.cs` (one line).
**Left out by the Lead on 26 Dec; this page is the record.**
**Result:** it works, and it is worth very little. The first frame after a load stays near 60 ms.

## Weak points first
1. **The gain is within the noise.** Middle of 5 loads each way, in turn, in a development build at 1280x720:

| Save | Run 1: before, after | Run 2 (the pushed code): before, after |
|---|---|---|
| day, 0 raids | 59.1, 56.1 ms | 57.6, 56.0 ms |
| night, 0 raids | 62.3, 60.1 ms | 65.4, 66.1 ms |
| night, 16 raids | 66.0, 59.1 ms | 67.6, 65.8 ms |

2. **I named the wrong cause before.** The SNOW-EDGE-2 page says the fire builds "its lights and flames again" after a load. It does not: 11 flame sets before and 11 after, every time. Only the bodies of the wood are made again (96 to 120 pieces).
3. **Making those bodies takes 5 to 8 ms (the middle of each set; single loads 4.7 to 10.9).** The fire's Update was 19 to 24 ms in that frame, with 5 to 10 ms more for adding components. So most of it is not objects. It is probably the fire's first step after a load; I have not measured its parts in this frame. No step was moved: the grant was for objects.
4. **The save "night, 16 raids" has almost no fire: 0.03 kW in every load.** So its slow frame does not come from a big fire. The other two saves have 174 and 159 kW.
5. The probe's own clock on the fire's Update did not work in the build ("-1.0" in the files). The whole frame was measured instead.
6. A development build only. Loads by the probe, not by a person.

## What it does
At the end of the frame that loads (LateUpdate), the wood's bodies are made by the same call the next Update would have made. The fire takes no step there. `WoodFireRig.LoadOldWay` gives the old way back, to compare.

## Checked
- 36 loads in each run, 0 exceptions. New way: all bodies there at the end of the loading frame. Old way: none.
- 3 s after each load both ways have the same pieces and kg. The heat differs by at most 0.05 kW of 174 by day and 0.11 kW of 159 at night, over all loads of both ways.
- Two tests and two lines of the world check are red. All are red without the change too, or known before (`checks.txt`).

Files: `run1.txt`, `run2_final.txt`, `checks.txt`.
