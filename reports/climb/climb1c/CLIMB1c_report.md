# CLIMB-1c: picture on catches, hands on the edge, three new shapes (playground only)

Coder 6, 2026-12-22. Branch `claude/coder6-freeclimb-0f9443`, on ANIM-2c (d6c35f49e).
Only my own files were edited. `Core/` was not needed.
All checks ran on the bot at a fixed 60 frames a second. Nobody has played it by hand.

## Gaps first

1. The gate is red on 4 lines (it was 20).
2. Camera, falling with his back to face 90 and catching it: one frame changes by 8.0 cm, on the limit.
3. Camera, pressed too late, so he lands and then takes the face: 8.7 cm. The limit is 8.
4. Ridge, both ways: a foot is out of the picture for 0.10 s just after he reaches the far side.
5. At a catch behind him the camera swings round fast, up to 36 cm in a frame. The gate checks that it is smooth, not that it is slow. A person must judge it.
6. While he crosses the ridge his hands reach through the air (ridge sheet, frames 7 and 8). There is no clip for going over a sharp top.
7. In the hold from the top the block goes see-through for a moment (from-top sheets, frames 9 to 11). In those frames the sheet cannot show if a hand touches rock. The gate measured it instead.
8. Cliff 60,-54 still loses his head or hips for 0.12 s before he takes hold.
9. Cliff 89,-66 loses them for 0.20 s after he stands up on its top. The gate does not count time off the wall in these two.
10. Coder 5's newer ANIM-2c2 (a32813e84) is not merged in. A trial merge had no text conflicts. The merged code was not compiled or run.

## 1. Picture on catches

| Case | Before | Now |
|---|---|---|
| Catching a face behind him, head or hips out | up to 0.45 s | 0 |
| Backing onto a face, head or hips out | 0.30 s | 0 |
| Worst camera change in these | 11.3 cm | 8.7 cm |
| Hold from the top, feet or hands out | up to 0.15 s | 0.03 s at most |
| Lunge over the gap, foot out | 0.20 s | passes (limit 0.05 s) |

There were two causes. The camera ran into the face behind him before he had caught it. And the shared camera took every quick move down a wall for a fall and pulled in. I switch that second part off while he is on a wall, through the camera's own hook.

## 2. Hold from the top

His hands now stay on the edge through the whole turn, on all five faces.
The farthest any hand gets from rock is 9 to 16 cm, while it moves to its next hold. Before, it was up to 46 cm.
The hands leave the edge one at a time. The last one leaves 0.7 to 1.0 s after he takes the face, and only then does W or S move him.

## 3. New test shapes

| Shape | Where | Result |
|---|---|---|
| Sharp ridge, 3 m, 60 deg both sides | x 0 | he goes over the top, holds the far side and climbs down, both ways |
| Spire, 4.6 m, 80 deg, ends in a point | x 44.5 | he stops at hips 2.9 m, reaches, shakes his head |
| Wall, then a 115 deg overhang | x 50.5 | he stops at hips 2.5 m, reaches, shakes his head |

On the spire he stops where the rock gets too narrow for both hands. Without that rule he climbed on with his hands in the air.
Ice and loose snow above him now give the same sign.

## 4. Cliff 89,-66

The face there is turned 52 deg from the way he walked in. My limit was 50, so he was refused, and nothing on the screen said why.
The limit is now 60, and the screen says "not facing it" when it refuses. He takes hold, moves 0.3 m aside and stands on top at 4.3 m.

## 5. Laptop hand-over

`LAPTOP_HANDOVER_coder2.md`, in this folder: scene, keys, ten minutes, known reds. It asks Coder 2 for a hand pass before the director plays.

## Stamina

Tuning A is the default: move 6.5, hold 2, lunge 12. A full bar is 12.9 m up, 8.5 m sideways, or 6.7 lunges. Cold and wind stay at 1.

## Sheets (this folder)

`sheet_catch`, `sheet_from_top_65`, `sheet_from_top_90`, `sheet_ridge`, `sheet_spire`, `sheet_overhang`, and the older ones again. Full log: `climb1c_gate.txt`.
