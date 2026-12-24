# ART-CLIFF-10: a second look for the walls that turn 15 degrees

Each 15 degree wall column now has a second look, `OutB` and `InB`. Each has three rows, a snow cap, solid shapes and `_Far` pieces. The near pieces meet every other piece at 0.000 m.

**Changed on approved pieces:** nothing. The first look's files are untouched.

![sheet](ART-CLIFF-10_sheet.png)

*Blender, not the game.*

## Cons first

1. **Two looks still repeat.** In a long bend the same rock comes back every second column. It shows less than before, but it shows.
2. **It is the same rock again.** I bent other finished walls, so the shapes are known from the straight walls. No new picture is needed.
3. **The far snow cap of `InB` is up to 0.04 m off its neighbour.** The far cap of `OutB` is 0.005 m off. The far walls meet at 0.000 m.
4. **One view reaches the limit at the swap.** The bend away from him, seen from 20 degrees with its foot 40 m up, changes by 3.0 grey steps. The limit is 3.
5. **One view was not measured.** From 20 degrees, my short test bend towards him shows its open back, and the number there (up to 28.8) comes from that. I measured 65 degrees instead. In the game the hill should cover the back, but I have not checked that.
6. **The outer two columns at each end stay near pieces in the swap test.** The test wall has open ends and they spoiled the numbers.
7. **Rebuilding the first look does not give back every solid shape.** Two of its solid shapes come out up to 0.36 m different from the files in the repo. The script from before this job does the same, so this job did not cause it. I have not looked for the reason. Use the files in the repo, not a rebuild.
8. Nothing was tried in the game.

## The pieces

| Column | Row 1 | Row 2 | Row 3 | Triangles drawn, 3 rows + cap | Solid | Far |
|---|---|---|---|---|---|---|
| `Turn15_OutB` | Steep A | Steep B | Top C | 2,672 + 288 | 2,038 + 436 | 151 + 64 |
| `Turn15_InB` | Steep C | Steep A | Top A | 2,726 + 306 | 2,080 + 460 | 152 + 60 |

For comparison, the first look: Out is C, A, Top D. In is B, C, Top E.

## How to place them

1. Take the two looks in turn along a bend: Out, OutB, Out, OutB. The same for In.
2. Do not put a straight wall with the same letter right beside them in the same row.
3. They stand, turn and join exactly like the first look.

## What was checked

| Check | Result |
|---|---|
| Sides against every wall and cap, drawn and solid | 0.000 m |
| Solid shapes closed | yes |
| Rock showing through the snow cap | 0.0% |
| Bare-hand way up, alone and in every pair with the first look | none found, drawn and solid |
| Change at the swap, 210 m, foot 0 to 40 m up, day fog | 3.0 grey steps at most |

The tops were picked by the bare-hand test. For Out, tops A and B gave holds and C gave none. For In, top B gave holds, A and C gave none.

## The step pieces of ART-CLIFF-6 at 210 m

The last four rows of the sheet show them, near beside far. The worst change was 2.5 grey steps, over four views and a foot 0 to 40 m up. These are the pictures from that test, not a new run.

210 m is the Lead's working number for the swap, until Coder 6 has tested it in the game.

**Do not rebuild these files over the ones in the repository.** A second build is not the same as the first: points can move by up to 0.36 m. The older `game.py` does it too. I have not found the cause.

## Files

`ArtSource/Props/CliffKit/v15_turn15b/`: `fbx/` (16 files), two blends, `turn15.py` (build), `check15.py` and `ends15.py` (tests), `render15.py` and `sheet15.py` (pictures).
