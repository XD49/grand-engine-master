# The thaw sites at the land's own places

Branch `office/thaw-places-1`: `office/place-4` with joint-15 (f65ee5428) merged in. Switches `thaw.sites` and `place.fill`, both off.
**State: written; its tests are green in Unity; run in the game on seeds 1, 2 and 7 (below).**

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

## Proven, 31 Dec, seed 1

- **Tests in Unity:** all 118 of `Thaw` and `Place` (97c1d92e4).
- **`place.fill` off is joint-15:** the thaw probe on joint-15 (f65ee5428) and here (97c1d92e4), `thaw.sites` on: the same 12 sites at the same places, the same places after the coming back, 0 failed in both. The saved text has 837 and 834 letters: it holds the clock with all its digits, its layout is the same.
- **In the game, both switches on** (ca3a12452, 71aefaa43), no exception, no refused sheet:
  - round him lie just the land's own sites (four places looked at), no ice hangs, no tree stands in one;
  - a real fire melts a soldier; thawed, it can be searched; emptied, it stays while he is near;
  - its days over and he 200 m off: it is gone and one lies elsewhere;
  - saved and loaded: one half thawed and one emptied are as they were, the same trees stand, none is there twice; the days of the emptied one go on (71aefaa43: due at 3654 s of the thaw clock before and after).

- **Seeds 2 and 7, the same evening** (04f5fc6a1): the places' own check and the thaw check, both green on both seeds, no exception, no refused sheet. The first thaw run on seed 2 was stopped half way by the memory guard (under 4 GB free on the PC); the second went through.

The check gives the days and most of the thaw by hand.

## Not proven

1. Whether a fire's wood stays put at 15 degrees. At 9.9 degrees the farthest piece lay 0.7 m from the fire's middle. Until a run shows it, soldier and crate stay at 12.
2. What the look twice a second costs in frame time.
3. Any seed but 1, 2 and 7 in the game.

Berry bushes and old hulls are not laid by this branch.
