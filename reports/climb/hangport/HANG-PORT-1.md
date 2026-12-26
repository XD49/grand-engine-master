# HANG-PORT-1: he hangs on a slope with W held

Branch `survival/hang-port-1`, code commit **e3e52a707**, on 3c907c0f7. It merges onto the play commit 321f8f238 without a conflict (tried only; not compiled or run there). Two files: `FreeClimber.cs` (+13/-3) and `FreeClimberSlope.cs` (+62/-2).

## What is not good, first

1. **S does not put him on his feet on the long slopes.** On trodden snow he stood after 5 of 24 hangs within 20 s of S. He does climb down. Left Ctrl put him on his feet in all 48 tries there.
2. **One kind of hang is left.** It came once in 180 walks on trodden snow, at about (-7.9, -125.7), after 20 s of S and then W. He looked half along and half down the slope (113 degrees off straight up) and packed snow stopped him. The fix acts only when W points nearly straight along the slope. S and Ctrl were not tried at that spot. `runs/trace_last_hang.txt`
3. **Seeds 1 and 3 are not searched yet.** The slope walks on seeds 1, 3 and 2 are running; their counts come as an addendum.
4. **It is a small change of a climb rule:** where the side and up are both refused, holding W takes him down over packed snow, which refused him before. Ice, overhang and too steep still refuse. Packed snow refuses him to the side and upward as before.
5. **It works with climbing gear on too**, on slopes bare hands can hold. On those slopes the hangs with gear go from 15 of 18 walks to 0 of 18.
6. **It does nothing for the seed 1 bank.** He still takes hold there (20 of 20), with and without the fix. That is BANK-PORT-1.
7. Nobody has played it by hand yet. All of this is by test keys.

## What it does

Looking along a slope, W is a way sideways. Where the side was refused he hung with W held. Now W takes him up past the place, S down. Where up gets nowhere for 0.8 s as well, W takes him down past it.

## Why "packed snow" depends on how often he walked there

The climb refuses snow with less than 3 cm loose as packed. His own feet press the snow. On fresh snow the place (-6.0, -132.4) never hangs, **without the fix either**, so only trodden snow can prove the fix there. In the trodden runs the snow is never put back between walks.

## W alone, seed 2 (10 walks a heading; passes 24)

| place, heading | snow | without | with |
|---|---|---|---|
| (-4.5, -138.4) W 11 | put back before every walk | 8 of 10 | 0 of 10 |
| (-4.5, -138.4) W 11 | trodden | 8 of 10 | 0 of 10 |
| (-4.5, -138.4) W 11 | six passes in his own tracks | 18 of 24 | 0 of 24 (first version e3b0342b6) |
| (-6.0, -132.4) W 176 | put back | 0 of 10 | 0 of 10 |
| (-6.0, -132.4) W 176 | trodden | **10 of 10** | **0 of 10** |
| (-6.0, -132.4) W 6 | put back | 0 of 10 | 0 of 10 |
| (-6.0, -132.4) W 6 | trodden | **6 of 10** | **0 of 10** |

The first version (e3b0342b6) still hung 2 of 10 and 3 of 10 on the trodden snow: side, up and down were all refused there.

## Each key at the hang, trodden snow, seed 2

Hung / on his feet (off the wall and so through 2 s with no key) / hangs again with W on. With the fix in, the hang is made the old way first.

| key | place | without | with |
|---|---|---|---|
| S, 20 s at most | (-4.5, -138.4) W 11 | 8 / 0 / 6 | 8 / 0 / 0 |
| | (-6.0, -132.4) W 176 | 10 / 0 / 10 | 10 / 5 / **1** |
| | (-6.0, -132.4) W 6 | 6 / 0 / 0 | 6 / 0 / 0 |
| left Ctrl, W let go | W 11 | 8 / 8 / 0 | 8 / 8 / 0 |
| | W 176 | 10 / 10 / 0 | 10 / 10 / 0 |
| | W 6 | 6 / 6 / **6** | 6 / 6 / 0 |
| left Ctrl, W kept down | W 11 | 8 / 8 / 0 | 8 / 8 / 0 |
| | W 176 | 10 / 10 / 0 | 10 / 10 / 0 |
| | W 6 | 6 / 6 / 0 | 6 / 6 / 0 |
| Space, W let go | W 11 | 8 / 0 / 8 | 8 / 0 / 0 |
| | W 176 | 10 / 0 / 10 | 10 / 0 / 0 |
| | W 6 | 6 / 0 / 6 | 6 / 0 / 0 |
| W let go for 2 s | W 11 | 8 / 0 / 8 | 8 / 0 / 0 |
| | W 176 | 10 / 0 / 10 | 10 / 0 / 0 |
| | W 6 | 6 / 0 / 6 | 6 / 0 / 0 |

"Held again within 3 m" is in the logs for every try.

**Seed 1 bank (19.7, -121.0), W 60 and 64:** the same with and without the fix. He takes hold 20 of 20. S: on his feet 20 of 20. Ctrl: 20 of 20, both ways. Space and letting go of W: 0 of 20. Never hung again.

**The earlier 22 hangs on 3c907c0f7, recounted by this measure:** S 0 of 22 on his feet, left Ctrl 17 of 17 tried.

## What it could break

- **W straight up, 20 slopes of 44 to 53 degrees, seed 2:** as high on 20 of 20, never turned down.
- **W 45 and 60 degrees off, the same slopes:** as high on 37 of 40, higher on 2, lower on 1. The lower one is (-4.5, -151.9) at 45: 3.33 m against 2.49 m, and he goes over the top in both. I do not know whether the fix or the spread causes it.
- **In climbing gear, 6 real faces of 62 to 64 degrees:** W, A, D and a turned view give the same numbers with and without; the fix was at work in 0 frames.
- **Down the hull's steep skin, seed 1, 20 walks:** 15 the same. 5 end up to 0.2 m apart, all with gear on.
- **Ledges, seed 1 (legs gate):** passed with and without.
- **Edges, seed 1:** the gate is **red with the same 3 lines with and without the fix** (Space at the top of a slope jumps 2 of 6 and, in gear, 3 of 6; W alone takes the slope from its top 6 of 6). Not from this fix, not mended here.
- Not run: ledges and edges on seeds 2 and 3.

## Faults in my own tests

- The first seed 2 run was void: the test moved him before the start's black lifted and his keys stayed dead. The test now waits for the keys and stops with an error if they are not read.
- "Freed" was first counted by distance. It is now counted as on his feet, off the wall, for 2 s with no key.
- W was not read in 7 to 23 frames of each named run (of 60 walks a heading).

Logs are in `runs/`, the test's source in `test/`.
