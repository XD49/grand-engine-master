# Check: CLOTH-WIND-1, second read (096710581)

**PASS.** All seven notes are answered. The stills can go to the director.

Checked at `096710581`: the new page and all 11 stills. Pictures and text only; no code changed. I ran no Unity.

- Every still says on the picture what the bench forced: the wind, the turned wind, the clock, the 200 cloths.
- The page lists the cons first, with the stronger winds not tried, the v01 cloth, and the wind at the cloth's height.
- Its numbers match the gate log.

**One thing to watch:** the clip has no words on it. Whoever shows it must say that the bench set its wind to 1.2, 2 and 4 m/s. The page does not say where the clip is: `GE-merge-12-13/GrandEngine/Logs/cloth_wind.mp4`, on this PC only.

**For the Lead, still open:** which cloth goes on, v01 as tested or v02? v02 needs a new wind mesh from Art.

---

## Older check

### Check: CLOTH-WIND-1, a torn cloth moved by the game's wind (with ART-CLOTH-WIND-1)

**PASS WITH NOTES.** Everything the order asked for is there and the numbers match the gate log. Write the forced wind on the stills before the director sees them.

Checked at `ad5750e74` (Coder 4) and `2522cd962` (Art): all the code, the last gate log `cg.log`, the 11 stills, 18 frames of the clip, and Art's own mesh check run again. I ran no Unity.

1. **The stills do not say that the wind is forced.** The bench sets the wind for every still and for the clip. The two at 1.2 m/s are close to the game's own 1.22. The game was not blowing 0.3, 2 or 4. `along_the_bar_2_0` also has the wind turned by 90 degrees, and `night_2_0_10m` has the clock set. The rule: anything forced is written on the still. The file name gives the speed only.
2. **The game's stronger winds were not tried, and the report does not say so.** The world's weathers are 0.5, 1, 5 and 15 m/s (`OneSnowSettings.asset:23-50`). The test stops at 4. By the code's own formula (`ClothWind.cs`, `leanK`) the lean is 79 degrees at 4, 83 at 5 and 89 at 15, and the hard flap is already full at 3.5. So above 4 only the speed of the flapping changes: about 4 flaps a second at 5, and 11 at 15. Nobody has seen how that looks. It matters because the Lead's reason for the test is that cloth shows a blizzard coming (memory `cloth-reacts-to-wind`).
3. **The cloth is the older one.** The picture is the one in `TornCloth/v01`, and Art's mesh is built from v01. The finer v02 (ART-CLOTH-2, 13:38) was already on main when Art made this mesh (15:31). Neither delivery says so. The rough torn edges of con 5 are therefore not v02's. Picture and mesh must change together, because the tears moved.
4. **The graphics card cost of 200 cloths is not shown.** The log gives 1.14 ms with none, 1.28 with one and 1.22 with 200. One costs more than 200, so all of it is noise. "About 0.1 ms" should read "too small to measure here". The main thread number holds: 6.52 to 8.16 ms.
5. **The changed check is sound, but its degrees are seen from the camera.** It measures from the tie to the cloth's middle in a picture taken from low down. It gives 25, 57 and 84, where the formula gives 25, 52 and 79. Call them "as seen from the side". It can still fail: each wind must hang at least 8 degrees more than the one before.
6. **The cloth shows the wind up at the cloth, not at his feet.** The report gives both, 1.22 and 0.67 m/s, but does not list it as a con. A player who reads the cloth reads almost twice the wind that he feels there.
7. **There is no page in the repo.** The cons and the numbers are only in the message.

**Holds up:**
- The wind is the cold rules' own number at the cloth's middle, and the game's own direction.
- The gate log: passed, 0 errors, two Plays, the moved number kept.
- 60 m: 1.2 and 2 look close to each other, 4 is clearly different.
- Night outline, near black by day, thread-thin outer strip: all as the report says.
- Art's mesh: 476 triangles, 6.39 m deep, red 0 at the tie and 1 at the lowest tip. The bench uses the same file, byte for byte.
- It is off unless the bench is started, so it cannot change the game.

**For the Lead:** which cloth goes on, v01 as tested or v02? With v02 Art must make the wind mesh again. The director is still owed the stills and the clip. The clip is only on this PC.

**Not proved:** the earlier failed runs and the old form of the check, because their logs are gone. Fog, blizzard, other places and the real 16 m mast were not tried; the report says so.
