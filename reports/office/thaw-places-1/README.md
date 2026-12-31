# The thaw sites at the land's own places

Branch `office/thaw-places-1`: `office/place-4` with joint-15 (f65ee5428) merged in. Switches `thaw.sites` and `place.fill`, both off.
**State: written, tested outside Unity. Not run in Unity, not run in the game.**

## What it does

| `thaw.sites` | `place.fill` | Result |
|---|---|---|
| off | either | no frozen thing, as today |
| on | off | as today: rows and counts of `places.csv`, the thaw side's own ground test |
| on | on | the frozen things lie at the places of `places_fill.csv`, all over the land |

With both on:

- **Where:** `ThawWorld` asks the two calls of PLACE-4 and has no places of its own. Untouched sites come and go with him; one he has changed stays known wherever he is.
- **How steep:** only the slope rows of `places_fill.csv` count (soldier and crate 12 degrees). The 12 in `CrashWatchThaw.Ground` is read only with `place.fill` off.
- **Ground not worked out yet** is asked again at the next look, twice a second. Nothing waits for it.
- **An emptied one** stands dark where it is until its days are over and he is 140 m away, then it lies at the nearest free spare place. Today that is 80 m, but things are drawn up to 110 m, so he could have seen it go or come. No free place in the whole land: it stays empty and asks again each minute.
- **Not on what he built:** his wood and fires, and now his leaning roofs, floors, walls and stairs.
- **The save** holds the sites he has changed: how far thawed, what is left in it, how long until it is back. A site he only looked at costs nothing. An emptied one that only the land knows counts its days from the load.
- **A world without places** (the sheet refused): no sites, and the log says why. The old rows do not step in.

## Proven

- The thaw tests outside Unity: 18 of 19, 7 of them new. The last one reads the sheet of things, which the runner outside Unity does not load.
- New tests: only what is near him is kept, and what he changed stays; ground not worked out loses nothing; back at the nearest spare after its days, not near him, never at its old place; no spare; the state as text; one that only the land knows; with `place.fill` off the text is laid out as before.

## Not proven, runs ready

1. All tests of `Thaw` and `Place` in Unity.
2. In the game (`PlaceLandCheck -plMode thaw`): a real fire, one half thawed, one emptied, save, load, back elsewhere. The check gives the days and most of the thaw by hand.
3. **`place.fill` off is today:** the thaw probe (`-cw19 -cwThaw`) on joint-15 and on this branch, side by side.
4. Whether a fire's wood stays put at 15 degrees. Until then soldier and crate stay at 12.
5. What the look twice a second costs in frame time.

Berry bushes and old hulls are not laid by this branch.
