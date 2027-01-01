"""SHEPHERD-10 item 2, the two later adds: terrain + 1 m step + the staff drags on any ground, and the heavier walk.
Third phone picture, and three more sections on the end of the Coder's note. Run after shep10b.py (that one writes the note afresh).
Reads work/v2_step_*, v2_fit_* (look10.py step, fit), work/range10.json (range10.py), work/crane_rig2.json."""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F
from shep4 import R_, fit, row
from shep10b import lab, big, BL, GR, DK, NOTE
J = json.load(open(os.path.join(WORK, 'crane_rig2.json'))); RG = json.load(open(os.path.join(WORK, 'range10.json')))
WH = [c for c in J['clips'] if c['name'] == 'WalkHeavy'][0]; WK = [c for c in J['clips'] if c['name'] == 'Walk'][0]
ST, SW = RG['steps'], RG['sweeps']
def up(nm, dy, hips=0.0): return ST['%s fwd %.1f hips -%.2f' % (nm, dy, hips)]['foot_up_m']
worst = min(up(nm, dy) for nm in 'LR' for dy in (-0.4, 0.0, 0.5, 0.9))
assert worst >= 1.0, worst
p = Page(40000)
p.title('CRANE v02: TERRAIN, STAFF, HEAVY WALK', 'Your three asks: walk on terrain and a 1 m step, staff drags on any ground, heavier walk.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('These are poses, not the game', 'I posed the step and the bump by hand to prove the model CAN do it. The Coder makes it happen in the game. Not tested there.'),
           ('A 1 m step is the limit, not easy', 'Foot up %.1f m is clean in every place I tested with the hips at normal height. If the body also sinks 25 cm, some places stop at 0.8 m.' % worst),
           ('The shoe is cut for flat ground', 'On a bump or in a dip the shoe tips 10 degrees, so it rides on its toe or heel and digs in a little.'),
           ('The heavy walk is slow: 0.51 m/s', 'The old walk was 0.75. You asked for heavy, but the player now out-walks it even more easily. Tell me if this is too slow.'),
           ('Old walk: two small faults stay', 'In the OLD walk and the swing, the forearm grazes the shoulder guard and the lamp passes the arm drive for a few frames. I may not change those moves. The new heavy walk is clean.'),
           ('The walk is now close to the staff drop in weight', 'The body sinks 0.25 m at a footfall and 0.26 m at a hammer blow. The blow still pitches more and hits faster. If the walk steals the drop\'s weight, I lower the walk.'),
           ('%d triangles (was 5572)' % J['tris'], 'The forked legs, forked heels and the drag shoe cost about 350.')], sz=36)
p.bar('1. A 1 m STEP, AND THE STAFF ON A 1 m BUMP')
p.paste(fit(big(lab(R_('v2_step_up'), [('LEFT FOOT ON A 1 m BLOCK', (1010, 900), (760, 650), DK), ('STAFF SHOE ON A 1 m BUMP', (330, 480), (400, 640), DK)]), 'POSED BY HAND', DK), W))
p.text('Grey blocks are 1 m high. The player stands beside it for scale.', sz=34)
im = row([big(lab(R_('v2_step_leg'), [('KNEE FOLDS, NOTHING TOUCHES', (500, 930), (640, 560), GR)]), 'THE STEP, CLOSE', DK), big(lab(R_('v2_step_shoe'), [('DRAG SHOE', (330, 250), (640, 470), BL)]), 'THE SHOE, CLOSE', DK)])
p.paste(fit(im, W))
p.bar('2. WHAT I CHANGED SO THE LEG CAN FOLD')
im = row([big(lab(R_('v2_fit_legsB'), [('THIGH IS A FORK', (300, 850), (330, 525), GR), ('HEEL IS A FORK', (660, 230), (600, 640), GR)]), 'LEGS, FROM BEHIND', DK),
          big(lab(R_('v2_fit_shoe'), [('WORN RUNNERS, BOLTED ON', (500, 860), (480, 560), BL)]), 'DRAG SHOE', DK)])
p.paste(fit(im, W))
p.text('Before: the shin went through the thigh at a 0.3 m step, and the weight cut the shoulder guard. Now the thigh and the heel are forks, and the shoulder is slimmer. Same size, same outline, same thick legs.', sz=36)
p.bar('3. THE HEAVY WALK')
p.table([['', 'Old walk', 'Heavy walk'], ['Speed', '0.75 m/s', '%.2f m/s' % (1.8 / 3.5)], ['One full cycle (two steps)', '2.4 s', '3.5 s'], ['Foot lift', '0.42 m', '0.50 m, slow up, dropped fast'],
         ['Body sinks at each footfall', '0.20 m', '0.25 m, then a small shudder'], ['Both feet down, waiting', 'none', 'about 0.5 s each step'], ['Staff', 'glides', 'sticks, then jerks forward 0.45 m'], ['Lamp', 'swings with the step', 'swings late']], [600, 480, 760], sz=34)
p.text('The staff drop: the hammer blow sinks the body 0.26 m and the stab 0.34 m, with more pitch. The clip shows the old walk above the heavy walk.', sz=36)
p.save('SHEPHERD10_crane_v02_terrain_walk.jpg')

# ------------------------------------------------------------------ the note: three more sections
def sw(n, k): e = SW[n][k]; return '%d (%s)' % (e['free_deg'], ('stops on ' + ', '.join(x.replace('/', ' against ') for x in e['stops_on'])) if e['stops_on'] else 'free all the way')
L = RG['lengths']
steps = '\n'.join('| %s | %+.1f | %.1f | %.1f |' % ('left' if nm == 'L' else 'right', dy, up(nm, dy), up(nm, dy, 0.25)) for nm in 'LR' for dy in (-0.4, 0.0, 0.5, 0.9))
open(NOTE, 'a', encoding='utf-8').write('''
## Terrain and the 1 m step (add of 2 Jan)

The director: "Make sure the shepherd can walk on terrain and walk up 1 meter step". You own the motion; this is what the model allows. All numbers are from `tools/range10.py` (it turns the parts and tests the meshes for overlap; contact within 0.5 m of a pivot is the joint itself and is not counted). NOT tested in Unity.

Weak points: a 1 m step is the edge of what the leg can do, not the middle. Lowering the hips makes it worse, not better (second table). The right thigh stops on `Plate_3_BodyBack` when it swings back and up.

Every joint is one hinge about its local X. Lengths, metres: thigh %.2f, shin %.2f, ankle pivot %.2f above the sole, hip pivot %.2f above the ground at rest. The knee points BACK (a bird leg).

Free turn from the rest pose, degrees, moving that one joint alone:

| Pivot (object) | One way | The other way |
|---|---|---|
| Hip `Thigh_L` | knee back and up: %s | knee forward and down: %s |
| Hip `Thigh_R` | knee back and up: %s | knee forward and down: %s |
| Knee `Shin_L` | opening (leg straighter): %s | closing (foot to the front and up): %s |
| Knee `Shin_R` | opening: %s | closing: %s |
| Ankle `Foot_L` | %s | %s |
| Ankle `Foot_R` | %s | %s |
| Waist `Body` | %s | %s |

How high one foot can be put, foot kept level, the other foot on the ground (solved with two-bone IK, then tested for overlap, 0.1 m steps):

| Foot | Foot moved forward, m | Highest clean lift, hips at rest height | Hips lowered 0.25 m |
|---|---|---|---|
%s

- On the step the foot can also tip to the slope: on flat ground 60 degrees both ways; with the foot 1 m up, left foot 28 toe-up / 60 toe-down, right foot 32 / 24.
- What changed in the mesh for this (pivots and names did not move): the lower thigh is a FORK and the shin folds into it; the heel is a FORK and the shin drops into it; the right shin's splint moved to the outer face; the heel spurs are shorter; the flywheel, its stack and `Plate_7_HipGuardLeft` sit 3.5 cm further out.

## The staff drags on any ground (add of 2 Jan)

The director: "The staffs need to drag on every ground terrain".

- Hand pivot: `Staff` (child of `Forearm`), a hinge about local X at the grip. It turns FREE ALL THE WAY ROUND, both ways, in the rest pose: nothing touches. The grip is 6.00 m from the tip and 3.00 m above the ground at rest; the staff lies 30 degrees from the ground.
- Tip up 1 m (a bump): turn `Staff` +10.5 degrees. Tip down 1 m (a dip): -11.8 degrees. Both clean, with the arm left as it is. So you can solve it with ONE angle: aim the staff from the grip at the ground point under the shoe.
- Shoulder `UpperArm` (child of `Body`): free %s one way (hand forward and down), %s the other (back and up).
- Elbow `Forearm`: free %s with the hand going forward and down; only %s the other way (hand back and up, towards the shoulder).
- ONE RULE for the arm: keep the grip at least 0.9 m from the shoulder pivot. Nearer than that, the wrist axle enters `Plate_6_ShoulderGuard`. In the rest pose it is already near that limit, so move the hand away from the shoulder, not toward it. Lengths: upper arm %.2f m, forearm to the grip %.2f m.
- The dragged end is now a DRAG SHOE, part of `Staff`: a wedge under the spike, its sole flat on the ground at the 30 degree drag angle, two worn runners bolted on each side. The spike still pokes out in front of it for the stab. On a bump or in a dip the sole tips about 10 degrees, so it rides on its toe or heel; that is meant.
- The `Weight` is slimmer across (0.32 m, was 0.48) so it passes the shoulder guard with air. Its pivot and its slide did not move.
- Old clips, known small faults I may not fix without changing v01's motion: `Forearm` grazes `Plate_6_ShoulderGuard` on 5 frames of `Walk`, and the lamp (`Censer`) passes `Module_ArmDrive` on 11 frames between 104 and 177. `WalkHeavy` has no such frame.

## The heavier walk: clip `WalkHeavy` (add of 2 Jan)

The director: "Make the walk animation heavier too". It is a NEW clip on the end of the same take, so the old `Walk` (2 to 60) still plays as before. Use `WalkHeavy` as the walk from now on.

| | `Walk` (old) | `WalkHeavy` |
|---|---|---|
| Frames | 2 to 60 | %d to %d |
| Loop | 58 frames, 2.42 s | 84 frames, 3.5 s; frame %d is the same pose as frame %d, so play %d to %d and loop |
| Ground covered per loop | 1.8 m | 1.8 m (0.9 m a step) |
| Speed | 0.75 m/s | 0.514 m/s |
| FOOTFALL frames | 12 (left), 41 (right) | 242 (left), 284 (right); that is frames 12 and 54 counted from the clip's start |

- Hook the snow print, the thud, the camera shake and the smoke puff on 242 and 284.
- What it does: the foot is lifted slowly to 0.50 m and dropped fast; at each footfall the body sinks 0.25 m and pitches forward, then shudders (two small bounces in the next half second); both feet stand about 0.5 s before the next lift; the staff's shoe stays stuck while the body walks on, then the arm jerks it forward 0.45 m between frames 7 and 15 after each footfall; the lamp swings late.
- Balance rule kept: the walk sinks 0.25 m; the hammer blow sinks 0.26 m and the stab 0.34 m, with more pitch. Shake the camera harder on 127, 154 and 202 than on the footfalls.
- The machine stays in place in the clip (no root motion); move it at 0.514 m/s. The staff jerk is real arm motion in the clip; if you drive the staff end from the ground, keep the stuck-then-jerk beat.
- `WindUp` (61) was built to start from the end of the OLD walk. From `WalkHeavy` cross-fade about 8 frames (0.33 s); my clip does the same.
- `Rags` and the icicles are one rigid object and do not swing; only the lamp swings late. If the rags must swing, that is an effect or a small job for Art 2.
''' % (L['thigh'], L['shin'], L['ankle_above_sole'], L['hip_height'], sw('Thigh_L', 'plus'), sw('Thigh_L', 'minus'), sw('Thigh_R', 'plus'), sw('Thigh_R', 'minus'), sw('Shin_L', 'plus'), sw('Shin_L', 'minus'), sw('Shin_R', 'plus'), sw('Shin_R', 'minus'),
       sw('Foot_L', 'plus'), sw('Foot_L', 'minus'), sw('Foot_R', 'plus'), sw('Foot_R', 'minus'), sw('Body', 'plus'), sw('Body', 'minus'), steps, sw('UpperArm', 'plus').split(' (')[0], sw('UpperArm', 'minus').split(' (')[0], sw('Forearm', 'minus').split(' (')[0], sw('Forearm', 'plus').split(' (')[0],
       L['upper_arm'], L['forearm_to_grip'], WH['first'], WH['last'], WH['last'], WH['first'], WH['first'], WH['last'] - 1))
print('picture 3 and the note sections written')
