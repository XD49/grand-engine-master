"""SHEPHERD-10 item 2: the two phone pictures, v01 block against v02. Reads work/v1_look_*, v2_look_*, v2_chk_* made by look10.py."""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F
from shep4 import R_, fit, tag, row
J = json.load(open(os.path.join(WORK, 'crane_rig2.json')))
def lab(im, items, sz=40):
    d = ImageDraw.Draw(im)
    for t, at, to, col in items:
        f = F(sz, True); tw = d.textlength(t, font=f); d.line((at[0], at[1], to[0], to[1]), fill=col, width=5); d.ellipse((to[0] - 9, to[1] - 9, to[0] + 9, to[1] + 9), fill=col)
        d.rectangle((at[0] - tw / 2 - 12, at[1] - sz * 0.62, at[0] + tw / 2 + 12, at[1] + sz * 0.62), fill=col); d.text((at[0] - tw / 2, at[1] - sz * 0.55), t, font=f, fill=(255, 255, 255))
    return im
def big(im, t, col):
    d = ImageDraw.Draw(im); f = F(64, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 40, 86), fill=col); d.text((20, 8), t, font=f, fill=(255, 255, 255)); return im
BL, OR, GR, DK = (20, 60, 140), (200, 80, 10), (0, 110, 85), (30, 32, 36)
def pair(a, b, crop, la=(), lb=()):
    return row([big(lab(R_(a), la).crop(crop), 'v01 BLOCK', (90, 95, 105)), big(lab(R_(b), lb).crop(crop), 'v02', RED)])
N = 'MY OWN 3D MODEL (no AI). Textures: the studio\'s CC0 photo sets. Smoke, sparks and the red light are drawn by hand here; in the game they are effects.'
SM, SP = (25, 25, 25), (170, 110, 0)
# ------------------------------------------------------------------ picture 1
p = Page(40000)
p.title('CRANE v02: OLD MACHINE, ARMOUR, EMITS', 'Left: the block model. Right: after the pass. Dark body, frozen armour, working machines.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Better, not finished', 'It reads as an old machine with armour hung on it. It is still a low model. "Cool" is your call, not mine.'),
           ('The armour is pale, not dark', 'I made the armour frozen white-grey and the body bare black, so they never blend. This is lighter than our usual dark steel. In heavy fog pale plates fade first.'),
           ('The emits are drawn, not real', 'Smoke, sparks and the pulsing light are hand-placed balls in my render. The Coder must build them as real effects. Mine only show the idea.'),
           ('The fog is thinner here than in the game', '42 m, not our 19 m, so you can judge the model.'),
           ('Still photo tiles', 'Rust runs and pits are in the tile, so they repeat. No hand-painted wear at the real edges yet.'),
           ('%d triangles (block: 1200)' % J['tris'], 'Bolts, standoffs, joints, teeth and spokes. About 3500 is reachable if we must.'),
           ('Not opened in Unity', 'Read back in Blender: all old parts sit and move exactly as in v01. 4 new objects were added, none renamed.')], sz=36)
p.bar('IN THE DAY LOOK, with the player for scale')
p.paste(fit(pair('v1_look_tq', 'v2_look_tq', (30, 130, 1030, 1000),
     lb=[('ARMOUR', (900, 540), (430, 430), BL), ('ARMOUR', (900, 700), (620, 650), BL), ('WALK DRIVE: black smoke', (740, 170), (700, 330), SM), ('ARM DRIVE: sparks', (250, 770), (265, 600), SP),
         ('CORE: red light in the gaps', (620, 960), (450, 545), RED), ('BODY', (340, 240), (190, 290), DK)], ), W))
p.text(N, sz=30)
p.bar('THREE KINDS: body, armour, machines')
im = row([big(lab(R_('v2_chk_fl'), [('ARMOUR: frozen, bolted, dark rim', (740, 1040), (640, 620), BL), ('BODY: bare black', (220, 960), (470, 870), DK)]), 'ARMOUR ON', DK),
          big(lab(R_('v2_chk_fl_off'), [('CORE', (900, 420), (570, 560), RED), ('WALK DRIVE', (830, 900), (640, 700), GR), ('ARM DRIVE', (760, 250), (480, 420), GR)]), 'ARMOUR SHOT OFF', DK)])
p.paste(fit(im, W))
p.text('The armour stands OFF the body on posts. The body is warm from its works, so it is bare and black. The armour is far from the heat, so it is frozen white. The machines are oily bronze.', sz=36)
p.bar('EMIT: three ideas, my pick is 3')
p.table([['Idea', 'Good', 'Bad'],
         ['1. Heat shimmer on all three', 'Fits our heat rule', 'Cannot be seen in fog at 30 m. All three look alike.'],
         ['2. Three coloured glows', 'Cheap, clear at night', 'All three are "a light". By day in fog they are weak.'],
         ['3. Three different things: RED LIGHT (core), BLACK SMOKE (walk drive), SPARKS (arm drive)', 'Three kinds, told apart at once. Black smoke shows in white fog. All three are heat.', 'Most work for the Coder: three effects.']], [640, 560, 720], sz=32)
p.save('SHEPHERD10_crane_v02_front.jpg')
# ------------------------------------------------------------------ picture 2
p = Page(40000)
p.title('CRANE v02: ITS RIGHT SIDE, AND THE EMITS', 'The arm side. Left: the block model. Right: after the pass. Same shape, same size, same moves.')
p.bar('IN THE DAY LOOK, with the player for scale')
p.paste(fit(pair('v1_look_right', 'v2_look_right', (180, 200, 1100, 950),
     lb=[('ARMOUR', (620, 250), (770, 470), BL), ('CORE LIGHT', (400, 650), (672, 535), RED), ('WALK DRIVE: smoke', (400, 530), (500, 410), SM), ('ARM DRIVE: sparks', (900, 760), (840, 600), SP)]), W))
p.text(N, sz=30)
p.bar('CLOSE, NO FOG: the armour is a layer of its own')
im = row([big(lab(R_('v2_chk_gap'), [('GAP + POSTS', (300, 1030), (560, 560), DK), ('BOLTS', (900, 980), (860, 560), DK)]), 'FROM THE FRONT', DK), big(lab(R_('v2_chk_legs'), [('NUT IT HANGS ON', (330, 1030), (740, 250), DK), ('OLD REPAIR', (240, 620), (560, 560), DK)]), 'HIP GUARD', DK)])
p.paste(fit(im, W))
im = row([big(lab(R_('v2_chk_right'), [('SHOULDER GUARD', (330, 250), (640, 430), BL)]), 'ARM SIDE', DK), big(lab(R_('v2_chk_plant'), [('WEIGHT', (820, 330), (610, 400), DK), ('ANVIL', (850, 900), (615, 960), DK)]), 'STAFF PLANTED', DK)])
p.paste(fit(im, W))
p.bar('WHAT EACH EMIT DOES')
p.table([['', 'Alive', 'Damaged', 'Dead'],
         ['CORE: red light', 'Slow pulse, like a heart. Leaks through every gap in the armour.', 'Pulse gets fast and uneven. Brighter.', 'Goes out. The machine is dead.'],
         ['WALK DRIVE: black smoke', 'A puff at every step, from the stack behind the hip guard. Thin trickle when it stands.', 'Thick smoke all the time, small flames at the stack.', 'No smoke. It sinks and leans on the staff.'],
         ['ARM DRIVE: sparks', 'Sparks fall from under the shoulder guard when the arm works. Burst at every blow.', 'Sparks all the time, the rim ring flickers.', 'No sparks, ring dark. The arm hangs.']], [380, 540, 480, 420], sz=30)
p.text('With the armour ON you still see each one: smoke above the hip guard, sparks below the shoulder guard, red in the gaps. So he knows something is under the plate.', sz=36)
p.bar('WHAT CHANGED, WHAT DID NOT')
p.table([['', 'v01 block', 'v02'], ['Triangles', '1200', str(J['tris'])], ['Old objects, names, tree, pivots', '28', 'the same 28'], ['New objects', '-', '4: the stack and 3 emit points'], ['Clip frames', '0 to 229', 'the same, none moved. One NEW clip after them: the heavy walk, 230 to 314'], ['Plates', '7', '7 (an 8-plate file is beside it)']], [700, 500, 720], sz=36)
p.save('SHEPHERD10_crane_v02_right.jpg')

# ------------------------------------------------------------------ the note for the Coder, beside the model
J1 = json.load(open(os.path.join(WORK, 'crane_rig.json'))); O1, O2 = J1['objects'], J['objects']
HITS = ['Core', 'Module_ArmDrive', 'Module_WalkDrive', 'Plate_1_Hood', 'Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft', 'Plate_6_ShoulderGuard', 'Plate_7_HipGuardLeft']
def sz(e):
    v = e.get('size_along_body') or e.get('size'); return (' x '.join('%.2f' % x for x in v) + (' (along the leaning body)' if 'size_along_body' in e else '')) if v else '-'
rows = '\n'.join('| `%s` | %s | %s | %d |' % (n, sz(O1[n]), sz(O2[n]), O2[n]['tris']) for n in HITS)
pivsame = all(O1[n]['pivot'] == O2[n]['pivot'] and O1[n]['parent'] == O2[n]['parent'] for n in O1)
NOTE = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', '..', 'ArtSource', 'Creatures', 'Shepherd', 'PH_ShepherdCrane_s0_v02_NOTE.md')
open(NOTE, 'w', encoding='utf-8').write('''# PH_ShepherdCrane_s0_v02: the Crane after the look pass

Art 2, 1 Jan 2027, order SHEPHERD-10 item 2 (+ the director's add: old machine, clear armour, modules emit). Updated 2 Jan 2027 for two more adds: it must walk on terrain and take a 1 m step, the staff must drag on any ground, and a heavier walk (see the last three sections). Same machine as v01. Read `PH_ShepherdCrane_s0_v01_NOTE.md` first: the tree, the pivots, the hinges and the clip frame table there all still hold. This note only says what is different.

Files here (models and pictures stay on disk, git ignores them): `PH_ShepherdCrane_s0_v02.fbx`, `.blend`, `textures/T_Crane_*.png`, and `PH_ShepherdCrane_s0_v02_8plates.fbx` (see the end). v01 is untouched. Made by `reports/art/enemy-concept-1/tools/crane_rig2.py` (model) and `tex10.py` (textures).

## Weak points first

- NOT opened in Unity. Read back into Blender: the 28 old objects sit and turn exactly as in v01 on 12 checked frames of the old clips (0.0000 off), same parents.
- FOUR NEW OBJECTS, nothing renamed: `Stack_WalkDrive` (mesh, child of `Hips`) and three empties `Emit_Core`, `Emit_ArmDrive` (children of `Body`), `Emit_WalkDrive` (child of `Hips`). None of them is animated; they ride their parent.
- The emits are NOT in the file. They are effects for you to build at the three empties (table below). My pictures and clip fake them with balls.
- The modules and the plates now carry bolts, teeth and spokes, so they are not strictly convex. A convex Mesh Collider wraps them, which is what you want.
- The body plates moved outward 5 to 9 cm (a gap and posts behind them) and are thicker. Pivots did not move. Sizes in the table below.
- The glow strips are part of `Cage`, `Module_ArmDrive` and `Module_WalkDrive`, as material `M_Crane_Glow`. They are not objects.

## What is the same as v01

- The 28 object names, parents, pivots: %s (checked by script against v01).
- The old clips: one take, frames 0 to 229, same table. No frame moved. The heavier walk is a NEW clip after them, `WalkHeavy` 230 to 314, so nothing you built on `Walk` breaks (last section).
- Metres, scale 1, faces -Y in Blender, feet at zero, local X hinges only.

## What changed

- %d triangles (v01: 1200). Smooth shading with sharp edges; the FBX carries the normals.
- Seven materials: `M_Crane_Frame` (body: bare black steel), `M_Crane_Plate` (armour: frozen pale steel), `M_Crane_Module` (oily bronze), `M_Crane_Frost` (textured), `M_Crane_Core`, `M_Crane_Glow`, `M_Crane_Fire` (these three should glow: core deep red, seam glow orange, lamp warm yellow). An object can carry two or three of them; every plate has a dark `M_Crane_Frame` rim and bolts.
- Four textures, 128 px, tiling every 2 m (64 px a metre), packed inside the FBX and also in `textures/`.
- `Staff`: the collar near the foot is now an anvil that ends 1.25 m from the tip, so the `Weight` lands on it.
- `HipShaft` carries the bare right bearing cap, and on the left the bolt and nut the hip guard hangs on (it pokes through `Plate_7_HipGuardLeft`; when the plate falls the stub stays).
- `Stack_WalkDrive`: a band over the flywheel and two exhaust stacks that stand up behind the hip guard. It is body, not a hit shape. Do not spin it. If you spin the flywheel in code, spin `Module_WalkDrive` about its local X.

## The three emitters

Place in the rest pose, metres: right / up / forward from the feet. Each empty has no rotation of its own; directions below are world directions.

| Empty | Parent | Place | What | Alive | Damaged | Dead |
|---|---|---|---|---|---|---|
| `Emit_Core` | `Body` | 0.00 / 2.51 / +0.53 | a RED LIGHT, inside the cage | slow pulse, one beat each 1.5 s (light and `M_Crane_Core` together); it leaks through the gaps between the four body plates | beat twice as fast and uneven, brighter | light off, core material black |
| `Emit_WalkDrive` | `Hips` | -0.96 / 3.07 / -0.56 (top of the tall stack; it is on its LEFT) | BLACK SMOKE, rising and drifting back | one thick puff at each footfall (`Walk` frames 12 and 41; `WalkHeavy` frames 242 and 284), a thin trickle otherwise | thick smoke all the time, small flames at the stack | nothing |
| `Emit_ArmDrive` | `Body` | +0.83 / 2.60 / +1.41 (under the front rim of the shoulder guard) | ORANGE SPARKS, falling | 2 a frame while the arm works (WindUp, SwingPlant to frame 126), 1 a frame while the weight is hauled (HammerLoop 161 to 190), a burst of about 14 at the stab (127) and at each blow (154, 202) | sparks all the time; flicker the ring in `M_Crane_Glow` | nothing; glow off |

- With the plates ON the emits still show: smoke above the hip guard, sparks below the shoulder guard, red in the gaps. That is on purpose (the director asked for a leak past the plate edge).
- `M_Crane_Glow` is one material for all glow strips. If the core seam glow and the arm ring must die separately, ask Art 2 to split it in two materials.
- Heat: all three are heat. The stack and the core are the natural heat points for the map.

## Hit shapes: size in the rest pose, metres (right x forward x up; body parts: across x thick x long, along the lean)

| Object | v01 | v02 | v02 tris |
|---|---|---|---|
%s

## The eighth plate

`PH_ShepherdCrane_s0_v02_8plates.fbx` is the same model plus one object: `Plate_8_HipGuardRight`, child of `Hips`, pivot at the right hip (right +1.11, up 1.83), a five-sided plate like the left one. Everything else is identical, so swapping the file is the whole change. To rebuild: run `crane_rig2.py` with the environment variable `EIGHT=1`.
''' % ('identical' if pivsame else 'DIFFERENT, ask Art 2', J['tris'], rows))
print('note written, pivots same:', pivsame)
