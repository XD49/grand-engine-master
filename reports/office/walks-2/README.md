# Walks 2 and the panel: office, 12-25

**Build:** survival/sleeper-1 @ db08a6aed, with the office tests on top: office/walks-2 @ 48f4f5501 (test code only, no game code changed). Windowed editor, seed 1 (cw43, 14 walks) and seed 2 (cw42, 5 there and back).
Real inputs only. The one FORCED step: cw42 puts him at his hull place once, before the first walk (a measuring test, as before).

## How each walk is sorted

- **HELD**: he is stopped (no 0.3 m in 2.5 s), or he is moving while touching something solid other than the ground and gets no closer to his point for 3 s ("not closing, touching"). The touch counts if it is in that moment or in the 2 s before.
- **WAY LOST**: moving but getting no closer for 3 s, touching only the ground. The script then aims at the next point. This is a fault of the script's way, not of the game.
- **ARRIVED**: he reached the end and nothing above happened on the way.

A walk is put under the worst thing that happened on it. Every HELD and WAY LOST is printed in full in the two text files: the place, the 2 s before (what he asked, his speed, what he touched), the point he could not reach, and the S test after a stop.

## Seed 1, cw43: 14 walks from the pile to his hull place

Result line: `with the lath 8 of 10 arrived, held 14 times; in all 12 of 14 arrived, held 19 times` (the "held" count is stops only; the not-closing-while-touching cases are in the rows).
Every walk here passed within 0.12 m of a nose spot, (-23.2, -151.6) or (-22.8, -151.7), so every one is a test of the nose.

| walk | the way | end | sorted | what happened (x, z) | nearest the nose spots |
|---|---|---|---|---|---|
| walk 1 | the pile -> his place, the LATH in his hands, along the route rule's way, -0.30 m to the side | ARRIVED in 15.0 s | HELD | WAY LOST (-25.45, -152.09); HELD (not closing, touching) (-22.74, -151.77) by COL_BERM_Wedge_Nose_Open, HULL_Nose; HELD (not closing, touching) (-22.31, -152.35) by COL_BERM_Wedge_Nose_Open | 0.00 m |
| walk 2 | the pile -> his place, the LATH in his hands, through (-22.8, -151.7) toward (-22.6, -152.3), -0.15 m to the side | NOT arrived in 29.9 s | HELD | HELD (-23.28, -151.64) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-23.28, -151.64) by COL_BERM_Wedge_Nose_Open, HULL_Nose; HELD (-25.81, -156.52) by HULL_Nose; S frees | 0.01 m |
| walk 3 | the pile -> his place, the LATH in his hands, along the route rule's way, 0 m to the side | ARRIVED in 18.2 s | HELD | HELD (not closing, touching) (-25.60, -152.13) by ; HELD (-23.07, -151.57) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-22.22, -152.72) by COL_BERM_Wedge_Nose_Open | 0.02 m |
| walk 4 | the pile -> his place, the LATH in his hands, through (-22.8, -151.7) toward (-22.6, -152.3), +0.15 m to the side | ARRIVED in 23.0 s | HELD | HELD (-23.85, -152.08) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (-23.04, -151.59) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-22.21, -153.23) by COL_BERM_Wedge_Nose_Open | 0.05 m |
| walk 5 | the pile -> his place, the LATH in his hands, along the route rule's way, +0.30 m to the side | ARRIVED in 22.5 s | HELD | HELD (not closing, touching) (-25.80, -152.26) by COL_BERM_E_08; HELD (-23.19, -151.60) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-23.00, -153.32) by COL_BERM_Wedge_Nose_Open; HELD (not closing, touching) (-23.07, -153.14) by COL_BERM_Wedge_Nose_Open, HULL_Nose | 0.00 m |
| walk 6 | the pile -> his place, the LATH in his hands, through (-22.8, -151.7) toward (-22.6, -152.3), -0.30 m to the side | ARRIVED in 18.2 s | HELD | HELD (-23.28, -151.64) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-22.33, -152.91) by COL_BERM_Wedge_Nose_Open | 0.09 m |
| walk 7 | the pile -> his place, the LATH in his hands, along the route rule's way, -0.15 m to the side | ARRIVED in 18.4 s | HELD | WAY LOST (-25.31, -151.99); HELD (-22.79, -151.71) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-21.75, -152.00) by COL_BERM_Wedge_Nose_Open | 0.01 m |
| walk 8 | the pile -> his place, the LATH in his hands, through (-22.8, -151.7) toward (-22.6, -152.3), 0 m to the side | ARRIVED in 23.2 s | HELD | HELD (-23.81, -151.99) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (-22.91, -151.65) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-22.08, -152.87) by COL_BERM_Wedge_Nose_Open | 0.12 m |
| walk 9 | the pile -> his place, the LATH in his hands, along the route rule's way, +0.15 m to the side | ARRIVED in 21.2 s | HELD | HELD (not closing, touching) (-25.87, -152.37) by COL_BERM_E_08; HELD (-23.22, -151.61) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-23.07, -153.21) by COL_BERM_Wedge_Nose_Open, HULL_Nose; HELD (not closing, touching) (-23.02, -153.06) by COL_BERM_Wedge_Nose_Open, HULL_Nose | 0.02 m |
| walk 10 | the pile -> his place, the LATH in his hands, through (-22.8, -151.7) toward (-22.6, -152.3), +0.30 m to the side | NOT arrived in 29.1 s | HELD | HELD (-23.90, -152.18) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (-23.15, -151.57) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (-22.68, -151.86) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees | 0.02 m |
| walk 11 | the pile -> his place, hands EMPTY, along the route rule's way, -0.30 m to the side | ARRIVED in 13.1 s | HELD | WAY LOST (-25.00, -152.00); HELD (not closing, touching) (-23.45, -151.57) by COL_BERM_Wedge_Nose_Open | 0.02 m |
| walk 12 | the pile -> his place, hands EMPTY, through (-22.8, -151.7) toward (-22.6, -152.3), -0.15 m to the side | ARRIVED in 23.3 s | HELD | HELD (-23.28, -151.64) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (-22.91, -151.64) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-22.30, -153.52) by COL_BERM_Wedge_Nose_Open | 0.10 m |
| walk 13 | the pile -> his place, hands EMPTY, along the route rule's way, 0 m to the side | ARRIVED in 21.1 s | HELD | HELD (not closing, touching) (-25.81, -152.37) by COL_BERM_E_08; HELD (-22.95, -151.63) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-21.86, -152.31) by COL_BERM_Wedge_Nose_Open; HELD (not closing, touching) (-22.82, -153.11) by COL_BERM_Wedge_Nose_Open | 0.01 m |
| walk 14 | the pile -> his place, hands EMPTY, through (-22.8, -151.7) toward (-22.6, -152.3), +0.15 m to the side | ARRIVED in 22.4 s | HELD | HELD (-23.85, -152.08) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (-23.02, -151.58) by COL_BERM_Wedge_Nose_Open, HULL_Nose; S frees; HELD (not closing, touching) (-22.69, -154.20) by COL_BERM_Wedge_Nose_Open | 0.07 m |

**What this says:**
- All 14 walks were HELD at the nose. Most stops are at about (-23.0 to -23.3, -151.6), touching **COL_BERM_Wedge_Nose_Open** and **HULL_Nose** together, asking toward +x or toward the south-east, with a speed of 0.00 m/s.
- The odd walks are less often fully stopped there, but they still slide along COL_BERM_Wedge_Nose_Open around (-22.2 to -23.1, -152.0 to -153.3) without getting closer.
- Walk 2 was also stopped at (-25.81, -156.52) against HULL_Nose, 2.8 m from the end. It did not arrive.
- Walk 10 was stopped three times between (-23.9, -152.2) and (-22.7, -151.9). It did not arrive (5.1 m short).
- **S frees him every time**: after 1 s of S he moves back 0.9 to 1.7 m, then W takes him on again.
- The way was lost four times (walks 1, 7, 11 and the start of 3). Each was at about (-25.0 to -25.6, -152.0), the first point next to the pile, touching only the ground. The script's first point lies in the pile's edge.

## Seed 2, cw42: 5 walks from his hull place to the pile and back

Result line: `5 of 5 walks along cw33's way arrived at the pile; held 1 times`.
None of these walks went near the nose: he was never closer than 49.3 m to a nose spot, **NOT a test of the nose** (seed 2 is a different wreck place).

| walk | the way | end | sorted | what happened (x, z) | nearest the nose spots |
|---|---|---|---|---|---|
| walk 1 | his place -> the pile, W and the mouse | ARRIVED in 31.6 s | HELD | HELD (not closing, touching) (26.24, -127.96) by HULL_Mid; HELD (not closing, touching) (27.26, -127.83) by HULL_Mid; HELD (27.11, -127.66) by HULL_Mid; S frees; HELD (not closing, touching) (29.61, -130.77) by COL_BERM_Wedge_Mid_Front; WAY LOST (23.90, -135.03) | 49.29 m NOT a test of the nose |
| back 1 | the pile -> his place | ARRIVED in 18.5 s | WAY LOST | WAY LOST (24.74, -134.94) | - |
| walk 2 | his place -> the pile, W and the mouse | ARRIVED in 23.1 s | HELD | HELD (not closing, touching) (27.39, -127.77) by HULL_Mid; HELD (not closing, touching) (29.62, -130.75) by COL_BERM_Wedge_Mid_Front; WAY LOST (23.92, -135.00) | 49.29 m NOT a test of the nose |
| back 2 | the pile -> his place | ARRIVED in 18.1 s | WAY LOST | WAY LOST (24.74, -135.02) | - |
| walk 3 | his place -> the pile, W and the mouse | ARRIVED in 23.6 s | HELD | HELD (not closing, touching) (26.18, -128.03) by HULL_Mid; HELD (not closing, touching) (27.18, -127.89) by HULL_Mid; WAY LOST (23.98, -134.94) | 49.30 m NOT a test of the nose |
| back 3 | the pile -> his place | ARRIVED in 18.0 s | WAY LOST | WAY LOST (24.73, -134.94) | - |
| walk 4 | his place -> the pile, W and the mouse | ARRIVED in 20.7 s | HELD | HELD (not closing, touching) (26.48, -128.09) by HULL_Mid; WAY LOST (23.92, -135.01) | 49.30 m NOT a test of the nose |
| back 4 | the pile -> his place | ARRIVED in 17.9 s | WAY LOST | WAY LOST (24.76, -135.05) | - |
| walk 5 | his place -> the pile, W and the mouse | ARRIVED in 23.5 s | HELD | HELD (not closing, touching) (26.19, -128.02) by HULL_Mid; HELD (not closing, touching) (27.04, -127.89) by HULL_Mid; WAY LOST (23.96, -134.98) | 49.29 m NOT a test of the nose |
| back 5 | the pile -> his place | ARRIVED in 18.9 s | WAY LOST | WAY LOST (24.75, -134.98) | - |

**What this says:**
- Every walk out slid along **HULL_Mid** at about (26.2 to 27.4, -127.8 to -128.1) without closing, mostly for 3 s each time.
- Walks 1 and 2 also slid along **COL_BERM_Wedge_Mid_Front** at about (29.6, -130.75).
- Walk 1 was fully stopped once at (27.11, -127.66) against HULL_Mid; S freed him (0.5 m back).
- The ground-only "way lost" at about (23.9, -135.0) and (24.7, -135.0) is the pile's edge, where the script's last and first points lie.
- The ways back were never held.
- A script fault was mended on the way: in the first try, ways back 3 and 4 started facing exactly away from their point. The aim never turned him, so he walked away for 40 s, and walk 5 never started. Each way back now begins with a turn to its first point, as the walks out do. The numbers above are from the run after that mend (office test 48f4f5501).

## The settle lines, one start per seed

seed 1:
```
CW charred stand settled 15 s after the scene loaded: 48 trees cleared, 18 stumps, 26 snags, 4 trunks, 48 parts under its root; 0 second lays taken away
CRASHWATCH cover rocks settled 15 s after the lay: 70 rocks in 30 groups; the sum of their places (3299.52, -5658.81); places code -214361739348241997
```
seed 2:
```
CW charred stand settled 15 s after the scene loaded: 48 trees cleared, 26 stumps, 19 snags, 3 trunks, 48 parts under its root; 0 second lays taken away
CRASHWATCH cover rocks settled 15 s after the lay: 79 rocks in 33 groups; the sum of their places (5013.31, 3550.25); places code 4805475014990379178
```
The seed 1 lines are the same as in the db08 panel run.

## The panel (sent to the Lead earlier; here for the record)

- **What it is:** 'MoveRig/Move/Snow prints sheet 2,-20', a MeshRenderer of the fine snow-prints layer. Its mesh is 'Snow prints sheet' (720 verts), material SurvivalGround, shader GE/Survival/GroundVertexLit. It has **no collider**, layer 0.
- **Size:** bounds 2.0 x 0.80 x 2.5 m. Its highest point is +0.47 m above the ground collider, straight down, at (22.50, 13.90, -153.80).
- **When it appears:** it comes only after he walks to the foot of the face at (22.6, -154.9). It goes when its renderer is switched off, or with SnowPrints.SetDrawn(false).
- **Others like it:** only one, 'Snow prints sheet 2,-17' at (20, -133), 3.35 m tall in bounds, +0.26 m. None by the hull.
- **On db08a6aed:** the same.
- **After about 115 s of pushing at the face:** its bounds grow to 2.50 x 2.21 x 3.00 m (y 13.30 to 15.50). That is the standing dark rectangle in rise still 02.

Stills (Game view, his camera):
- `stills/panel_03_with_the_sheet.png`: the spot of the foot, after he walked there and back (db08a6aed).
- `stills/panel_04_the_sheet_switched_off.png`: the same frame with that one renderer off (FORCED, to name it).
- `stills/push_03_after_pushing_at_the_face.png`: the same spot after the 115 s of pushing.

The print plate has a second job of its own on Coder 2's fix: office/plate-2.
