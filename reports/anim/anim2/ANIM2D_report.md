# ANIM-2d: the scramble made proper

Branch `claude/coder5-anim-34c05c`, on top of the ANIM-2c2 hot fix `a32813e84`.
Gate file: `anim2_gate.txt` (full run; sections 6 and 7 are new). Stance windows read from the clips: `anim2d_stance.txt`.
Sheets (real follow camera, 8 stills each): `anim2d_entry.png`, `anim2d_up.png`, `anim2d_down.png`, `anim2d_across.png`, `anim2d_exit.png` (over the top), `anim2d_exit_foot.png`, `anim2d_rock_up.png`, `anim2d_keys.png`.

## Gaps first

1. **Not shown on generated land.** The playground's land patch is walk 87 %, hands 8 %, refused 5 %, and its longest stretch of hands ground straight up a slope is 0.50 m. There is nowhere on it to scramble, so the gate line is red ("no hands ground found"). It is shown on the 45 lane and on the tall rock's back (slope up to 53 degrees).
2. **Only one lane is in the band.** The yard has lanes at 30, 35, 40, 45, 50, 55. The move rules put him on his hands at 45 only (50 and 55 are refused), so "42-50" is tested at 45 plus the rock.
3. **The sheets are from behind.** The real camera looks up his back, so hands and feet on the slope are hard to see in them. The numbers carry that claim: every held limb slides 0.0 cm (limit 5), held 36-79 % of the time, 2-5 cm over the surface. I have not judged the pose from the side.
4. **Going down plays the way-up loop backwards, not "Crawling Backwards".** That clip turned out to be a belly crawl with two strokes and a 30 % rest, so its limbs cannot be planted in step. This is a change from the plan. The clip is still selectable (`handsDownReverse` off).
5. **On or off, no more blend by slope.** The plan blended the hands in from 36 to 42 degrees. Planted limbs cannot be half on, so it is now one state with a way in (0.62 s) and a way out (0.53 s): on at 85 % of the rules' share, off at 35 %. Lane 40 therefore walks upright now.
6. **Three rock lines are new red from this.** After the climb onto RockSlot_Waist (front) and RockSlot_1p6m (left side) he stands on ground steep enough for the hands state, goes down onto them and turns to face up the slope: left knee 27-31 cm in a frame and the camera 84-85 degrees off his back. Tall rock approach: right toe 18.8 cm at 1.45 s.
7. **Walking, not mine, but red in the new lines:** on lanes 35 and 40 the walk's own foot lock moves a toe 25-32 cm in one frame at a plant; walking backwards on the level after the way out at the foot, 26.8 cm. Lane 35 never had the hands in it, so this was there before.
8. **Speed: the rules' hands speed is applied as speed over the map.** At 45 degrees 0.25 m/s over the map is 0.35 m/s along the slope, about 14.8 m of height a minute, not the 10.5 the rules' table reads as. The animation follows what the walker does. For the Lead (Move/ is read-only for me).
9. **Stamina going down and across reads 0.0.** The rules only charge the hands state going uphill. Down and across he is held to the hands speed by a cap from the animation side (`handsCapSpeed`), since the rules would let him walk at full speed there.
10. **Hips sit low in the picture:** 16-22 % up from the bottom edge on the slope (never out: 0.00 s on every line). Camera lowered 0.9 m on his hands (`handsCamDrop`).

## Coder 2's three crawl items

- (a) Head jump turning back near 40 degrees: lane 40 head 6.0 cm a frame at most, lane 45 turn-back 5.2 cm (limit 10; was 20-25). The toe line on lanes 35/40 is gap 7.
- (b) Rifle in front of his head on the way in: 0.00 s on every line. The hands do not start down until the rifle is on his back.
- (c) Hips under the picture edge: 0.00 s out of the picture on every line; see gap 10.

## Real keys in the gate (section 7)

A keyboard device in the Input System, nothing sets the walker's move directly. W held 8 s climbed 1.61 m on the 45 lane, S held 4 s came down 0.98 m, keys up 0.00 m/s half a second later. W then Space at the 1.6 m block: the climb started and ends 1.64 m up.

## What was built

- `MixBodyHands.cs` (new, part of `MixBody`): the hands state; body laid on the slope's normal; each hand and toe planted on the cast surface for its stance window and held there until the body has moved past its reach; swing with a lift; hips ride the limbs that are down; the loop's time kept by the code so backing down and stopping do not jump.
- `MixImport.HandsStance`: reads each crawl clip's stance windows and limb speed (`anim2d_stance.txt`).
- `MixClimberWorld`: the cast the limbs use (LedgeFind.Ray, called as it is) and the down/across speed cap. No public method of LedgeFind or the top-out was renamed or changed.
- Gate: `PlaygroundClimbHands.cs`, sections 6 (scramble: way in, up, down, way out at the foot, standing still, across both ways, way out over the top, turn back on lanes 35/40/45, land, rock) and 7 (real keys).

## Gate

Full run: 177 red lines (2c2: 171). New: gap 6 (5 lines), lanes 35/40 and the foot (gap 7, 3 lines), generated land (gap 1). Gone: 3 old limb lines on the same rocks and the hull. Bench gate and bench exit gate: output identical to 2c.
