# WATER-1, step B: the water takes strength, pulls, and carries things

Branch `survival/water-1b`. It now holds the play branch up to join 18 (5aae90aa2), Coder 5's swim clips and the core words.
Game code as run: **097643e61**. Later commits change only gates and this page.
Not merged into the play branch. Numbers: Systems' SYS-WATER-1. No balance number of the director's was changed.
Step B gate: seed 1 PASS (45 ok). **Seed 2: 1 RED, left red** (38 ok, with parts marked NOT TESTED). See weak point 1.
The Checker passed the version before the merge with notes (main 5a680db65). This page answers those notes. It passed the merged version with notes too (main 4b6367261); its word on the jump check is followed here.

## Weak points first

1. **On seed 2 his place jumps up in one frame at the steep bank. Open, not mended, older than step B.** The gate read 48 cm against his place and 0 cm in the world. It is the last frame of a climb down the bank: his place is put back under his body. He does not swim yet.
   - Traced on five walks: his place goes up 45 cm, the camera moves 1 cm down in that frame. So the picture does not follow the jump. Nobody has watched it.
   - The play branch without step B gives the same: 45 cm and 1 cm, five times of five.
   - It belongs to the climbing. The gate's check stays red on seed 2 until that is mended or the check is told apart from a climb.
2. **Nobody has played it, seen it move or heard it.** All runs are batch runs. There is no new sound.
3. **No river today can sweep him off his feet.** The rule works with a forced flow, but no open river stretch on seeds 1, 2 or 3 is both past his waist and at 1 m/s. See the count below.
4. **A river can stop a raid.** Small machines now treat water over 0.21 m as a wall. If water closes the only way to him, they gather on the shore. This is not tested with a real raid over a river.
5. **He keeps almost nothing in deep water.** Wood of any size, bundles of wood and a core all leave him. A single stick counts as "log". That is my reading of the rule.
6. **A core that stops in the middle of a still lake cannot be taken back.** He cannot take things while swimming, and still water does not bring it in. It is lost for good. This needs the director's word.
7. **The picture for "under" is weak.** The camera stays over the water. On the still `3_under` only one small dark tip shows over the water. The dark edges, the stagger and the sounds in Systems' page are not built.
8. **Two swim clips are in, six gaps are not.** He treads water and he swims on, both from Coder 5. Wading at the waist, wading at the chest, walking in, getting out on a bank, getting out over ice and going under still use the old poses. Coder 5 owns those. I have seen the clips only as stills.
9. **The live rows have not been seen on a screen.** They are built (F12, Watcher panel, "Water numbers") and compile, nothing more.
10. **The land has steps in its water.** On seed 2, 189 m from the crash, a lake stands 1.60 m higher than the river that runs into it. The flow there still points into the lake. This is older than step B and I did not touch it. See the count below.
11. **Dead soldiers, crates and clothes boxes are not moved by water.** I read that they lie on dry land only. Not tested.
12. **He can float too high against a steep side.** The lake's own flow pressed him there and he hung at 1.17 m, not 1.30 m. The swimming gate now uses still water for that leg, so it no longer shows this. The fault is still in the game.
13. **A floating core should call the machines after it.** The code renews the call after each 5 m. No gate reads it.
14. **On seed 2 the sun makes a hard white spot on the water.** It shows on `swimb_seed2_13_treads`. I did not look into it.

## What he meets now

| In the water | What happens |
|---|---|
| Below the knee | As on land. |
| Knee to waist | The flow pushes him a little. No jump, no dodge. |
| Past 0.28 of his height (0.50 m) | Soaked at once. |
| Past the waist | Strength does not come back. At 1 m/s for 1 s the flow takes his feet. |
| Swimming | 1 strength a second, moving or not. The full flow carries him. The rifle is on his back, a reload is dropped, nothing is lost from it. |
| Strength at 0 | His head goes under and he loses 12.5 health a second, about 8 s from full health. Over an edge he still gets out. |
| Carrying wood or a core | He stops before the water is over his chest (1.30 m). Pushing on for 0.7 s lets it go. On a steep bed he stops earlier: at 0.90 m on seed 1, because the rule looks at least 0.35 m ahead. If he falls in, it goes at once. |
| Ice he just climbed onto | It holds for 2 s, then cracks if it is thin. |

## What the water does to things

| Thing | In the water |
|---|---|
| Wood, bundles of only floating things, a core | Float, at 0.9 of the flow. They stop at the edge and never go under the ice. |
| Fire | Goes out. The wood is soaked. |
| Metal, scraps, a bundle with any metal in it | Lie on the bed and roll at 0.2 of the flow. |
| A small machine | Will not walk in. Put in, it goes dark and its body floats off at 0.7 of the flow. It is gone after 8 s, as on land. |
| The breaker | Wades as before. The flow does not move it (read in the code, not run). |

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
- F does nothing while he swims, pressed or held.
- Near open water, machines look for a shore up to 40 cells away, not 4.

## Two faults in the game found and mended on the way

1. Ten of ten small machines walked into the lake. Their escape move did not ask whether a cell was closed. Now none goes deeper than 0.21 m.
2. The river finder could name a lake as a river. It now skips lakes.

## The two swim clips

| He | Clip | What the gate read |
|---|---|---|
| Keeps still | `swim tread` | His head stays 0.18 m over the water. |
| Moves | `swim forward` | He lies flat, faces the way he swims, his head stays over the water. |

- Between the two clips no hand, foot, head or hips moves more than 17 cm in a frame against his place, 18 cm in the world. The 16 cm on this page before was the smaller of the two numbers.
- Walking in and getting out, seed 1: at most 27 cm against his place. The limit is 35 cm.
- A live switch `swimClips` turns them off. With it off no swim pose shows.
- On land none of the pose is left.

## Ice he just climbed onto

The old line proved nothing: the ice there was too thick to crack. Now the ice is forced to 5.5 cm and the leg is run twice.

| Rule | First crack after he stood, seed 1 | Seed 2 |
|---|---|---|
| On (2 s) | 2.30 s | 2.30 s |
| Forced off | 0.30 s | 0.30 s |

## The gates

All batch, no window, real keys. **Forced in the step B gate:** noon, every start place, warmth and strength back to 100 at every start (never held), no patrol, 30 frames a game second, still water unless a line names a flow. Each line of the output says what else was forced.

| Gate | Commit | Seed 1 | Seed 2 |
|---|---|---|---|
| Step B (`-cwSwimB`) | dcd19906e | PASS, 45 ok | **1 RED**, 38 ok |
| Swimming, step A (`-cwSwim`) | 097643e61 | PASS, 91 ok | PASS, 42 ok |
| Ice (`-cwIce`) | 097643e61 | PASS, 26 ok | not run |
| F hold on the core (`-cwCoreF`) | 652fde25b | PASS, 157 ok | not run |
| Death, restart, thaw, raid (`-cw29 -cw36 -cw19 -cwSleeper 0`) | 097643e61 | PASS, 78 ok | not run |
| Night (`-cw34`) | 097643e61 | PASS, 7 ok | not run |
| Rifle (`-cw31 -cw38 -cw19`) | 097643e61 | PASS, 20 ok | not run |

No exceptions in the runs in this table. Seed 3 was only counted, never run.

**Not tested on seed 2.** Its lake has sides too steep to stand on. So there: standing past the waist, being swept, below the knee, and the stop at the chest with wood or a core. He lets go at the edge there, and the core stays on the edge. Only 3 machines fitted on that bank, not 10.

**Seed 2 proves little about a real river.** The slope there is 0.000 and he meets only the lowest flow, 0.30 m/s. Seed 1 is the proof: 1.98 m/s, downhill all the way.

**Only a forced flow swept him.** No natural river did, on any seed.

### What was red, and why

After the merge. All but the jump were the gate's faults; the jump is the climbing's. No game code changed for any of them.

- Step B seed 1, 097643e61: 1 red. Six seconds of W took him out of the lake, so the gate looked at a man on the snow. He now swims the way with the most deep water.
- Step B seed 2, 097643e61: 4 reds. One is the same. Two are the thin ice: he came out on the bank, not on ice. The gate now looks for ice on any side. The fourth is the 42 cm jump. I first changed that check so that it went green (4fb5d5f3f). That hid the jump, and I had the cause wrong: his place does not drop, it jumps up. The check is back as it was, and it is red. The trace is in `jump_seed2_...` (`-cwSwim -cwJump`); the run without step B is from my branch `coder4/jump-trace`, the play branch at e0e19ed41 plus the trace file.
- Step B seed 2, 9c84070af, 8ae2fb66c and 496d11551: 1 red each, the ice leg with the rule off. The first leg had broken the ice. In 8ae2fb66c the gate laid it again while he stood in the hole. My reading, not traced: it lifted him and broke once more. In 496d11551 he swam 7.2 m and got out on land. The gate now moves him away first, and prints that no point is open.
- F hold on the core, 097643e61: stopped with an exception. The gate looked for a private function that step B made public.

Before the merge:


- Seed 1, 72d5f5e35: 1 red. The gate read the soaking while his feet were not in the water yet.
- Seed 2, df5942873: 6 reds. Five came from the steep lake. The sixth is the step in the land's water. In 9de2fea5e that one was still red. **I changed that check:** it now follows the river's own line and leaves lakes out, and the steps are counted apart.
- Swimming, 851565edd: 5 reds. The gate swam leg after leg without rest. Swimming costs strength now, so he drowned in it. **I changed the gate:** strength is 100 at every start, never held, and the lowest value is printed. The two long crossings cost him 23 and 20 of 100.
- Swimming, df5942873: 1 red. The lake's flow pressed him against a steep side, and he hung 0.13 m too high. He starts to slip at 0.15 m. **I changed the gate:** the water stands still for that one leg on seed 1, and the output says so.

All outputs are in `stepB/`; the red ones start with `red_`. `old_` marks the two runs with the check that hid the jump. Those from before the merge have older shas in their names. Commit 7815399b4 does not compile; 4fb5d5f3f mends it.

### Stills

Fourteen stills in `stepB/`, the same seven on seed 1 and seed 2, all from dcd19906e.
What was forced stands on each. On `12_afloat` and `3_under` the last words of that line are cut off. In `5_core_afloat` the core is close to the camera and looks huge.
