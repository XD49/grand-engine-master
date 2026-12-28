# Check: ART-BANK-1, snow drifts at the crash

**PASS WITH NOTES.** The models do what the page says. One promise about the snow shader is only mostly true, and nobody has seen the drifts in Unity.

Checked at `19478d42c`: the page, the sheet, both board pictures, `drifts.py`, and `check_drifts.py`, run again in Blender. I added my own measurements, and read Coder 3's code on `coder3-crash-watcher` (`9a3eaa482`). Not run in Unity.

1. **Some steep faces may still draw as grey rock.** Step 3 says set 2 "keeps it from painting the steep sides as bare rock". The mark is missing on some of them. The crash world paints rock from 36 degrees, full at 46 (`LoopTerrainSettings.asset`), and only when he stands more than about 8-22 m away. By my sum from the shader's rule, these parts are at risk:

   | Part | At risk | Of |
   |---|---|---|
   | The nose bank | about 3.6 m2 | 74 m2 |
   | Each of the four open-end wedges | 1.5-1.9 m2 | about 50 m2 |
   | Trail banks E_03, 04, 05, 07 and W_04, 05 | 0.3-1.6 m2 | 40-60 m2 |

   The shader also adds noise, so only Unity can show the real patches. The nose bank and the wedges are what Coder 3 must look at from 25 m.
2. **"At most 0.5 m high" holds for about half of each open end.** That part is about 2.1 m wide. On the rest the snow rises to 1.5-1.65 m. The page should give the width.
3. **The test leaves out seven places from `CrashWatchSettings.cs`:** fires F8, F9 and F10, the galley locker, and the three thrown ammo cases. I tested them: no snow on any. The page says "the places" as if all were tested.
4. **Three places that the game picks itself are not on the page:** the small fire in the nose, his place beside it, and the wood pile. The nose wedges are close to them. Coder 3 must check these in Unity.
5. **The two board pictures carry no words.** Only the file names say Blender. Same note as on the cliff pictures.

Holds up:
- The old model Art started from is the same file as the one in Coder 3's branch. No other part changed.
- All 23 solid shapes are closed. The triangle counts are right. The longest edge is 1.83 m, so the game's cutting does not start.
- He can walk in at all four ends on the solid shapes too, not only on the drawn snow: at most 27 degrees up. The game lets him walk up to 45. (On the drawn snow I found 33 degrees at one spot, not 30.)
- The nose bank is 1.95 m high. From the west it is 20-25 degrees. The east side is 54-59 degrees, too steep to walk.
- No fire, body or loot point has snow on it. Within 0.9 m the most is 0.31 m, at the nose loot point.
- Coder 3's code does drop both UV sets today and does use a plain material, as the page says.
- The pictures use the game's 70 degree view, and the hulls stand 25 cm deep as in the game.

For the Lead: the trail banks are about 4 m wide now, not 2.4 m. The page says so. I did not find a yes for it.

Not proved, and the page says so: Unity, real ground, and the hull shelter once the wedges are solid.
