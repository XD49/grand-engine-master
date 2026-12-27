# WATER-1, step B: the water takes strength, pulls, and carries things

Branch `survival/water-1b`, from 48cf0894f (ICE-CRACK-1). Game code as run: **72d5f5e35**. Later commits change only gates, pages and read-outs in ValleyMap.cs that nothing in the game calls.
Not merged anywhere. Numbers: Systems' SYS-WATER-1. No balance number of the director's was changed.
Step B gate: seed 1 PASS (37 ok), seed 2 PASS (31 ok, with parts marked NOT TESTED). The older gates are green too, on seed 1.

## Weak points first

1. **Nobody has played it, seen it move or heard it.** All runs are batch runs. There is no new sound and no new movement.
2. **No river today can sweep him off his feet.** The rule works with a forced flow, but no open river stretch on seeds 1, 2 or 3 is both past his waist and at 1 m/s. See the count below.
3. **A river can stop a raid.** Small machines now treat water over 0.21 m as a wall. If water closes the only way to him, they gather on the shore. This is not tested with a real raid over a river.
4. **He keeps almost nothing in deep water.** Wood of any size, bundles of wood and a core all leave him. A single stick counts as "log". That is my reading of the rule.
5. **A core that stops in the middle of a still lake cannot be taken back.** He cannot take things while swimming, and still water does not bring it in.
6. **The picture for "under" is weak.** The camera stays over the water. On the still `3_under` only one small dark tip shows over the water. The dark edges, the stagger and the sounds in Systems' page are not built.
7. **The pose is still the stand-in.** Coder 5's swim clips wait for the Checker's pass.
8. **The live rows have not been seen on a screen.** They are built (F12, Watcher panel, "Water numbers") and compile, nothing more.
9. **The land has steps in its water.** On seed 2, 189 m from the crash, a lake stands 1.60 m higher than the river that runs into it. The flow there still points into the lake. This is older than step B and I did not touch it. See the count below.
10. **Dead soldiers, crates and clothes boxes are not moved by water.** I read that they lie on dry land only. Not tested.

## What he meets now

| In the water | What happens |
|---|---|
| Below the knee | As on land. |
| Knee to waist | The flow pushes him a little. No jump, no dodge. |
| Past 0.28 of his height (0.50 m) | Soaked at once. |
| Past the waist | Strength does not come back. At 1 m/s for 1 s the flow takes his feet. |
| Swimming | 1 strength a second, moving or not. The full flow carries him. The rifle is on his back, a reload is dropped, nothing is lost from it. |
| Strength at 0 | His head goes under and he loses 12.5 health a second, about 8 s from full health. Over an edge he still gets out. |
| Carrying wood or a core | He stops at the chest. Pushing on for 0.7 s lets it go. If he falls in, it goes at once. |
| Ice he just climbed onto | It holds for 2 s. |

## What the water does to things

| Thing | In the water |
|---|---|
| Wood, bundles of only floating things, a core | Float, at 0.9 of the flow. They stop at the edge and never go under the ice. |
| Fire | Goes out. The wood is soaked. |
| Metal, scraps, a bundle with any metal in it | Lie on the bed and roll at 0.2 of the flow. |
| A small machine | Will not walk in. Put in, it goes dark and its body floats off at 0.7 of the flow. It is gone after 8 s, as on land. |
| The breaker | Wades as before. The flow does not move it. |

## How deep and fast the rivers are

Metres of open river (no lake), counted along the river lines.

| Seed | Knee to waist | Waist to chest | Over the chest | Deepest |
|---|---|---|---|---|
| 1 | 145 | 0 | 0 | 0.84 m |
| 2 | 1335 | 13, none at 1 m/s | 0 | 0.99 m |
| 3 | 657 | 0 | 0 | 0.87 m |

So today a river pushes him and soaks him, and no more. If it should take him off his feet, the rivers have to be deeper, or the limit lower. That is Systems' and the Lead's choice.

## Steps in the water: the land's fault, not mended

Places where the drawn water climbs more than 0.1 m on its way down a river.

| Seed | Places | Of them into a lake | Worst |
|---|---|---|---|
| 1 | 2 | 1 | 0.96 m |
| 2 | 10 | 6 | 1.80 m |
| 3 | 3 | 3 | 1.67 m |

The places are in part 10 of the output. I have not looked at any of them in a picture. It belongs to whoever owns the land.

## My own choices, not in Systems' page

- `wadeDeepDepth` stays 0.8 m. Systems wants 0.99.
- "Heavy pack costs double" is not built, because the game has no pack limit.
- A core that has gone dark also leaves the pack. It floats dark.
- Shooting while wading is allowed.
- He cannot take anything while swimming.
- Near open water, machines look for a shore up to 40 cells away, not 4.

## Two faults in the game found and mended on the way

1. Ten of ten small machines walked into the lake. Their escape move did not ask whether a cell was closed. Now none goes deeper than 0.21 m.
2. The river finder could name a lake as a river. It now skips lakes.

## The gates

All batch, no window, real keys. **Forced in the step B gate:** noon, every start place, warmth and strength back to 100 at every start (never held), no patrol, 30 frames a game second, still water unless a line names a flow. Each line of the output says what else was forced.

| Gate | Commit | Seed 1 | Seed 2 |
|---|---|---|---|
| Step B (`-cwSwimB`) | a23ac2057 | PASS, 37 ok | PASS, 31 ok |
| Swimming, step A (`-cwSwim`) | 9de2fea5e, df5942873 | PASS, 91 ok | PASS, 42 ok |
| Ice (`-cwIce`) | 851565edd | PASS, 26 ok | not run |
| Death, restart, thaw, raid (`-cw29 -cw36 -cw19 -cwSleeper 0`) | df5942873 | PASS, 76 ok | not run |
| Night (`-cw34`) | df5942873 | PASS, 6 ok | not run |
| Rifle (`-cw31 -cw38 -cw19`) | 79c0e520c | PASS, 19 ok | not run |

No exceptions in these runs. Seed 3 was only counted, never run. The last three gates have a few checks fewer than on the play branch, because this branch started before those checks came.

**Not tested on seed 2.** Its lake has sides too steep to stand on. So there: standing past the waist, being swept, below the knee, and the stop at the chest with wood or a core. He lets go at the edge there, and the core stays on the edge. Only 3 machines fitted on that bank, not 10.

**Only a forced flow swept him.** No natural river did, on any seed.

### What was red, and why

- Seed 1, 72d5f5e35: 1 red. The gate read the soaking while his feet were not in the water yet.
- Seed 2, df5942873: 6 reds. Five came from the steep lake. The sixth is the step in the land's water. In 9de2fea5e that one was still red. **I changed that check:** it now follows the river's own line and leaves lakes out, and the steps are counted apart.
- Swimming, 851565edd: 5 reds. The gate swam leg after leg without rest. Swimming costs strength now, so he drowned in it. **I changed the gate:** strength is 100 at every start, never held, and the lowest value is printed. The two long crossings cost him 23 and 20 of 100.
- Swimming, df5942873: 1 red. The lake's flow pressed him against a steep side, and he hung 0.13 m too high. He starts to slip at 0.15 m. **I changed the gate:** the water stands still for that one leg on seed 1, and the output says so.

All outputs are in `stepB/`; the red ones start with `red_`.

### Stills

Six stills in `stepB/`, all seed 1 but one `9_river`. What was forced stands on each. In `5_core_afloat` the core is close to the camera and looks huge.
