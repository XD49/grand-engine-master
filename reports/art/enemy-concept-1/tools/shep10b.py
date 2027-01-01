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
N = 'MY OWN 3D MODEL (no AI). Textures: the studio\'s CC0 photo sets.'
# ------------------------------------------------------------------ picture 1
p = Page(40000)
p.title('CRANE v02: ONE PASS BETTER', 'Left: the block model. Right: the same machine after one pass. Three-quarter front.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Better, not finished', 'It now reads as a machine with joints and armour. It is still a low model made in one pass, not a final enemy.'),
           ('The fog is thinner here than in the game', 'In our real fog it is a dark shape at this distance. I thinned the fog so you can judge the model. Close-ups below have no fog.'),
           ('The steel is one repeating photo tile', 'Frost and rust are spread evenly. No drawn rivets, weld lines or streaks yet. That needs a hand-made texture: a second pass.'),
           ('%d triangles, up from 1200' % J['tris'], 'Most of it is the joints, the gear teeth and the wheel spokes. It can go down to about 3000 if we need.'),
           ('Not opened in Unity', 'Read back in Blender: every part sits and moves exactly as in v01. Nobody has imported v02 in Unity.')], sz=38)
p.bar('IN THE DAY LOOK, with the player for scale')
p.paste((fit(pair('v1_look_tq', 'v2_look_tq', (30, 130, 1030, 1000),
     lb=[('HOOD', (640, 250), (380, 400), BL), ('FRONT PLATE', (800, 400), (500, 545), BL), ('SEAM GLOW', (760, 500), (462, 585), OR), ('HIP GUARD', (820, 600), (610, 640), BL)]), W)))
p.text(N, sz=32)
p.bar('CLOSE, NO FOG: what the plates hide')
im = row([big(lab(R_('v2_chk_fl'), [('SEAM GLOW', (830, 330), (610, 560), OR), ('GLOW AT THE RIM', (250, 700), (300, 530), OR)]), 'PLATES ON', DK),
          big(lab(R_('v2_chk_fl_off'), [('CORE', (900, 420), (570, 560), RED), ('WALK DRIVE', (830, 880), (640, 700), GR), ('ARM DRIVE', (760, 250), (480, 420), GR)]), 'PLATES SHOT OFF', DK)])
p.paste(fit(im, W))
p.text('Core = a red ball in two iron hoops. Walk drive = a spoked wheel with a crank. Arm drive = a drum and a toothed ring. Three different shapes, so he knows what he is shooting.', sz=38)
p.save('SHEPHERD10_crane_v02_front.jpg')
# ------------------------------------------------------------------ picture 2
p = Page(40000)
p.title('CRANE v02: ITS RIGHT SIDE', 'The arm side. Left: the block model. Right: after one pass. Same shape, same size, same moves.')
p.bar('IN THE DAY LOOK, with the player for scale')
p.paste((fit(pair('v1_look_right', 'v2_look_right', (180, 200, 1100, 950),
     lb=[('SHOULDER GUARD', (560, 330), (760, 470), BL), ('SEAM GLOW', (480, 500), (672, 535), OR), ('ANVIL', (330, 660), (380, 785), DK)]), W)))
p.text(N, sz=32)
p.bar('CLOSE, NO FOG: the joints')
im = row([big(R_('v2_chk_legs'), 'HIP, KNEE, ANKLE', DK), big(R_('v2_chk_arm'), 'SHOULDER, ELBOW', DK)])
p.paste(fit(im, W))
im = row([big(lab(R_('v2_chk_right_off'), [('ARM DRIVE', (330, 250), (640, 430), GR)]), 'GUARD SHOT OFF', DK), big(lab(R_('v2_chk_plant'), [('WEIGHT', (820, 330), (610, 400), DK), ('ANVIL', (850, 900), (615, 960), DK)]), 'STAFF PLANTED', DK)])
p.paste(fit(im, W))
p.bar('WHAT CHANGED, WHAT DID NOT')
p.table([['', 'v01 block', 'v02'], ['Triangles', '1200', str(J['tris'])], ['Objects, names, tree, pivots', '28', 'the same 28'], ['Clip frames', '0 to 229', 'the same, none moved'], ['Plates', '7', '7 (an 8-plate file is beside it)'], ['Textures', 'none', '4 tiles, 128 px, 64 px a metre']], [700, 500, 720], sz=38)
p.text('I did not retime the clips. The walk and the blow already carry the weight; the new parts are the same size. The weight now lands on an anvil on the staff instead of passing through a collar.', sz=38)
p.save('SHEPHERD10_crane_v02_right.jpg')

# ------------------------------------------------------------------ the note for the Coder, beside the model
J1 = json.load(open(os.path.join(WORK, 'crane_rig.json'))); O1, O2 = J1['objects'], J['objects']
HITS = ['Core', 'Module_ArmDrive', 'Module_WalkDrive', 'Plate_1_Hood', 'Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft', 'Plate_6_ShoulderGuard', 'Plate_7_HipGuardLeft']
def sz(e):
    v = e.get('size_along_body') or e.get('size'); return (' x '.join('%.2f' % x for x in v) + (' (along the leaning body)' if 'size_along_body' in e else '')) if v else '-'
rows = '\n'.join('| `%s` | %s | %s | %d |' % (n, sz(O1[n]), sz(O2[n]), O2[n]['tris']) for n in HITS)
pivsame = all(O1[n]['pivot'] == O2[n]['pivot'] and O1[n]['parent'] == O2[n]['parent'] for n in O1)
NOTE = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', '..', 'ArtSource', 'Creatures', 'Shepherd', 'PH_ShepherdCrane_s0_v02_NOTE.md')
open(NOTE, 'w', encoding='utf-8').write('''# PH_ShepherdCrane_s0_v02: the Crane after one look pass

Art 2, 1 Jan 2027, order SHEPHERD-10 item 2. Same machine as v01, better shapes and first textures. Read `PH_ShepherdCrane_s0_v01_NOTE.md` first: the tree, the pivots, the hinges and the clip frame table there all still hold. This note only says what is different.

Files here (models and pictures stay on disk, git ignores them): `PH_ShepherdCrane_s0_v02.fbx`, `.blend`, `textures/T_Crane_*.png`, and `PH_ShepherdCrane_s0_v02_8plates.fbx` (see the end). v01 is untouched. Made by `reports/art/enemy-concept-1/tools/crane_rig2.py` (model) and `tex10.py` (textures).

## Weak points first

- NOT opened in Unity. Read back into Blender: all 28 objects sit and turn exactly as in v01 on 12 checked frames (0.0000 off), same tree.
- The modules are NOT convex meshes (gear teeth, wheel spokes). A convex Mesh Collider wraps them to a drum and a disc, which is what you want. The plates and the core are convex as built.
- The plates are thinner and have new outlines, so their sizes changed a little (table below). Pivots did not move.
- The glow strips are part of `Cage`, `Module_ArmDrive` and `Module_WalkDrive`, as a second material. They are not objects. To dim the seam glow when a plate falls, or light it when one cracks, change `M_Crane_Glow`.

## What is the same as v01

- Object names, parents, pivots: %s (checked by script against v01).
- The clips: one take, frames 0 to 229, same table. No frame moved. No retime.
- Metres, scale 1, faces -Y in Blender, feet at zero, local X hinges only.

## What changed

- %d triangles (v01: 1200). Smooth shading with sharp edges; the FBX carries the normals.
- Seven materials: `M_Crane_Frame`, `M_Crane_Plate`, `M_Crane_Module`, `M_Crane_Frost` (textured), `M_Crane_Core`, `M_Crane_Glow`, `M_Crane_Fire` (these three should glow: core deep red, seam glow orange, lamp warm yellow). An object can carry two or three of them.
- Four textures, 128 px, tiling every 2 m (64 px a metre), packed inside the FBX and also in `textures/`. Unity: extract them, Filter Mode Bilinear or Point to taste, no compression needed at this size.
- `Staff`: the collar near the foot is now an anvil that ends 1.25 m from the tip, so the `Weight` lands on it and no longer passes through.
- `HipShaft` still carries the bare right bearing cap.

## Hit shapes: size in the rest pose, metres (right x forward x up; body parts: across x thick x long, along the lean)

| Object | v01 | v02 | v02 tris |
|---|---|---|---|
%s

## The eighth plate

`PH_ShepherdCrane_s0_v02_8plates.fbx` is the same model plus one object: `Plate_8_HipGuardRight`, child of `Hips`, pivot at the right hip (right +1.11, up 1.83), a plain five-sided plate, 16 triangles. Everything else is identical, so swapping the file is the whole change. To rebuild: run `crane_rig2.py` with the environment variable `EIGHT=1`.
''' % ('identical' if pivsame else 'DIFFERENT, ask Art 2', J['tris'], rows))
print('note written, pivots same:', pivsame)
