# ART-CLIFF-8: the bare strip behind the notch is closed

The dark strip of rock along both sides of the notch is gone, in way A and way B. The snow on the steep sides now comes out to the rock's edge.

**Changed on approved pieces:** only `Cliff_Snow_Cap_Hand_A` and `Cliff_Snow_Cap_Hand_B`. The rock did not change.

![sheet](ART-CLIFF-8_sheet.png)

## Cons first

1. **The floor of the notch still shows a strip of rock with thin snow on it,** at the very edge. I left it on purpose. It is the last hold, and it shows him where the edge is.
2. **In way B one small dark chip is left** at the foot of the right side, seen from higher up.
3. **The snow now hangs up to about 0.5 m over the rock on the notch's sides.** From below it makes the gap look a little whiter.
4. Small creases where the snow piece meets the hill are my test hill, not the piece. The real ground must meet it at the Level Designer's height.
5. Nothing was tried in the game.

## Checked

- Climb tests again on the read-back files, at 3.2 m and 2.9 m reach, with the top at 19.4 m (now the limit inside `v05_way/check5.py`). Both ways reach the top. No floor is reached outside the hand column. Both control walls fail as they should.
- No rock shows through the snow from above on Hand_A3 and B3.
- All 44 near files read back with no fault. Cap ends meet at 0.000 m.
- Triangles did not change: 486 and 504 drawn, 700 and 724 in the solid shape.
- The far caps were made again to match.

Files: `ArtSource/Props/CliffKit/v08_game/fbx/Cliff_Snow_Cap_Hand_A.fbx` and `_B.fbx`, `v10_far/fbx/` the same with `_Far`, script `v08_game/game.py`.
