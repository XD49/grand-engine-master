# HULL-OPEN-1: the machines come in through the open side of the hull

Switch `crash.hull_open`, OFF by default (reports/gate/SWITCHES.md). Seven runs on ONE commit, 38c09735a, his full set of 57 rows,
1 January 2027, 06:31 to 08:24. ON: seeds 4, 1, 19, 7, 2. OFF: seeds 7 and 1. All seven passed. No row and no sheet refused, no exception.
The commits after 38c09735a change only this page and the switch list.

## Weak points first

1. **The way OUT is shown with machines under a roof on seed 1 only** (4 inside when he left, all out within 150 s). The other four
   wrecks have no roofed place open to them, so there was little to get stuck in. None was stuck on any seed.
2. **OFF on seed 1 did not show the fault this time.** The map was right from the start and he was bitten at the bench after 5.5 s.
   On 31 December the same seed, switch off, with his older 51 rows, gave 0 bites in 40 s. OFF on seed 7 does show it: 99 cells wrongly
   closed, no bite in 40 s. So with the switch off it depends on the run whether the map is read too early. Likely the order
   in which things load; not proven.
3. **The straight way in was used by only one seed at the bench** (7), and at the built wall by seeds 1 and 4. On the others the normal
   way already reached him.
4. **They come very near:** middle of the machine to the middle of him, 0.03 m (seed 4) and 0.13 m (seed 1) at the nearest, in the built wall
   test. It is not only the straight way in: in the round before, on open ground, 5 of 603 bites had a machine under 0.4 m; on closed
   ground 8 of 52. No clean comparison with the switch off was made. A stop at 0.4 m would be a few lines in SwarmRig.cs and would touch
   every bite in the game. Not built.
5. **Not tested:** the question at the start (the check goes round it with a save file that does not exist), more than one player,
   a windowed game, the laptop.
6. **Do not read "over 0.5 ms in N of them" in these logs.** That counter of the check adds several frames together. "The most in one
   frame" is the game's own number and is right. How many frames passed 0.5 ms is not known.
7. The four tries that low memory stopped (seed 19 once, seed 7 once, seed 7 OFF twice) count as not run; each was run again. On the last try
   of seed 7 OFF the compile step before the play was stopped; the play then compiled the code itself (its log says so).

## What is proven

| seed | map after the second reading | bite at the bench after | bites in 40 s where he wakes, after a restart |
|---|---|---|---|
| 4 | right at once, none needed | 11.1 s | 36 |
| 1 | 111 cells opened | 5.9 s | 33 |
| 19 | 49 cells opened | 7.1 s | 37 |
| 7 | 101 cells opened | 14.0 s | 19 |
| 2 | 99 cells opened | 5.5 s | 32 |
| 7 OFF | not read again, 99 cells wrong | no bite in 40 s | not asked |
| 1 OFF | not read again, already right | 5.5 s | not asked |

With the switch ON, on all five seeds:

- The map is what the rule says at the first start, after a loaded save and after a restart.
- No machine ends inside steel, a rock or a built wall, on the way in or out (every machine within 10 m of him is watched).
- No bite through steel in the whole run. With the hull's wall between them, each machine's bites were stopped; the bites that did land had a clear line.
- One built wall before him: nobody goes through it; on seeds 1 and 4 they come round and bite (9 and 8 bites).
- A shut hut round him: nobody goes straight in, nobody is inside, no bite.

**Cost.** Small map for the last metres: at most 0.48, 0.47, 1.13, 0.46 and 0.46 ms in one frame (seeds 4, 1, 19, 7, 2). The search for
the ways in: at most 0.71 ms, 4 times in a run. Body tests: 1 to 8 a second, at most 0.23 ms a second. The second reading of
the map: 0.3 to 0.4 s, once, behind the black as the world starts.

**Felled trunk cells:** 0 in all seven runs, ON and OFF. Cells closed where a felled trunk became a real log (14 on seed 7): for after 2 January.

## How it works

- The wreck is read onto the machines' map once more when the heights of the hull's floor are known.
- Where the map calls his place closed, a small map of 25 cm steps within 5 m of him is made, a little each frame (budget 0.4 ms), only
  with a hunter within 20 m. A whole body is tried at each step, against steel, rocks and the built walls' own shape. The last
  whole map is used until the new one is done.
- There is one small map, for the one player the machines hunt. With more players each needs his own.

## Why the check was changed on the way

- It calls the machines again when none hunts him, and puts the machine of the wall test on open ground behind the wall.
- In the wall test the machine is held in biting reach for 4 s, then let go; on seed 19 it walked off before it could try.
- The bench is set the hammer's way and the pack opens with its own key, as his full set asks.
- The middle of the bench counts as the bench: its top is floor, and the check looked over it.
- Any machine within 8 m is taken away before the hut or wall goes up. On seed 4 one of the world's own stood beside him already.

## What the director should look at

With the row on: stand at the bench in the hull with machines after him. They should come in by the open side and bite, and not through steel.
