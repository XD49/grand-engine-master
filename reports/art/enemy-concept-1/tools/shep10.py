"""SHEPHERD-10 item 1: the picture sheet, the ArtSource note and the HIT_SHAPES section for the Crane game model.
Reads work/crane_rig.json and work/r10_*.png made by crane_rig.py."""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F, ROOT
from shep4 import R_, fit, tag, row
J = json.load(open(os.path.join(WORK, 'crane_rig.json'))); O = J['objects']
NOTE = os.path.join(ROOT, '..', '..', '..', 'ArtSource', 'Creatures', 'Shepherd', 'PH_ShepherdCrane_s0_v01_NOTE.md')
HAND = 'MY OWN 3D BLOCK MODEL (no AI)'
SHORT = dict(Core='CORE', Module_ArmDrive='ARM DRIVE', Module_WalkDrive='WALK DRIVE', Plate_1_Hood='1', Plate_2_BodyFront='2', Plate_3_BodyBack='3', Plate_4_FlankRight='4', Plate_5_FlankLeft='5', Plate_6_ShoulderGuard='6', Plate_7_HipGuardLeft='7')
COL = dict(Core=(200, 30, 20), Module_ArmDrive=(0, 110, 85), Module_WalkDrive=(0, 110, 85))
def pic(n, keys, crop=(0, 180, 1300, 1180)):
    im = R_(n).convert('RGB'); d = ImageDraw.Draw(im); L = json.load(open(os.path.join(WORK, n + '.json')))
    for k in keys:
        x, y = L[k]; t = SHORT[k]; f = F(40, True); tw = d.textlength(t, font=f); col = COL.get(k, (20, 60, 140))
        d.rectangle((x - tw / 2 - 10, y - 24, x + tw / 2 + 10, y + 24), fill=col); d.text((x - tw / 2, y - 21), t, font=f, fill=(255, 255, 255))
    return fit(im.crop(crop), W)
def strip(names, caps, crop=(150, 100, 850, 1000)):
    ims = []
    for n, c in zip(names, caps): ims.append(tag(R_(n).convert('RGB').crop(crop), c))
    return row(ims)
P7 = ['Plate_1_Hood', 'Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft', 'Plate_6_ShoulderGuard', 'Plate_7_HipGuardLeft']
p = Page(40000)
p.title('SHEPHERD-10: THE CRANE AS A GAME MODEL', 'Block model for the fight room. Blue = plate. Green = the two machines. Red = core. Shape, size and hit areas; not the look.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Not opened in Unity', 'I exported the FBX and read it back in Blender: every part and every frame lands where it should. Unity is the Coder\'s; nobody has imported it there yet.'),
           ('7 plates, not 8', 'My pick for the right hip is NO guard, only a bare bearing cap. It opens the view to the right body plate, which the old guard hid. If 8 must stay, the eighth can be an arm guard.'),
           ('The clips are one long timeline', 'Seven clips sit one after another in one take. The Coder cuts them by frame numbers from my table.'),
           ('The hammer loop is changed a little', 'In the film each blow drove the staff deeper. In the loop the staff is hauled back up 0.16 m while the weight rises, so the loop closes.'),
           ('"Arm dead" and "crippled" are my own poses', 'Nobody has seen them. Arm dead: the arm hangs and the staff lies in the snow. Crippled: it sinks on its legs and leans on the planted staff.'),
           ('No break animation', 'A plate is one solid block. How it cracks and falls is for the game to do. Still blocks, same drums as before: the new shapes are item 2.')], sz=38)
p.bar('ITS LEFT SIDE: the walk drive sits here, under hip guard 7')
p.paste(tag(pic('r10_left_on', P7[:3] + P7[4:5] + P7[6:]), HAND))
p.bar('ITS LEFT SIDE, plates off')
p.paste(pic('r10_left_off', ['Core', 'Module_WalkDrive']))
p.bar('ITS RIGHT SIDE: the arm, the arm drive under shoulder guard 6. No hip guard.')
p.paste(pic('r10_right_on', ['Plate_1_Hood', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_6_ShoulderGuard']))
p.bar('ITS RIGHT SIDE, plates off')
p.paste(pic('r10_right_off', ['Core', 'Module_ArmDrive']))
p.bar('THE CLIPS, one frame of each')
p.paste(strip(['r10_clip_walk', 'r10_clip_windup', 'r10_clip_swing', 'r10_clip_plant'], ['WALK', 'WIND-UP', 'SWING', 'PLANT']))
p.paste(strip(['r10_clip_hammer', 'r10_clip_blow', 'r10_clip_armdead', 'r10_clip_crippled'], ['HAMMER: weight up', 'HAMMER: blow', 'ARM DEAD', 'CRIPPLED']))
p.bar('WHAT IS IN THE FILE')
p.table([['What', 'How many'], ['Plates, each its own object', '7'], ['Machines (arm drive, walk drive)', '2'], ['Core', '1'], ['Moving parts on pivots (legs, arm, staff, weight, lamp)', '12'], ['Triangles, all of it', str(J['tris'])], ['Clips', '7']], [1300, 620], sz=34)
p.save('SHEPHERD10_crane_game_model.jpg')

# ------------------------------------------------------------------ numbers: right / up / forward, metres from the feet
def ruf(v): return '%+.2f / %.2f / %+.2f' % (-v[0], v[2], -v[1])
UNDER = dict(Core='the thing to kill', Module_ArmDrive='KINETIC MODULE 1: turns the arm', Module_WalkDrive='KINETIC MODULE 2: drives both legs',
             Plate_1_Hood='nothing', Plate_2_BodyFront='the core, from the front', Plate_3_BodyBack='the core, from behind', Plate_4_FlankRight='the core, from its right', Plate_5_FlankLeft='the core, from its left',
             Plate_6_ShoulderGuard='the ARM DRIVE', Plate_7_HipGuardLeft='the WALK DRIVE')
HITS = ['Core', 'Module_ArmDrive', 'Module_WalkDrive'] + P7
BLOCK = ['Cage', 'Thigh_L', 'Shin_L', 'Foot_L', 'Thigh_R', 'Shin_R', 'Foot_R', 'UpperArm', 'Forearm', 'Staff', 'Weight']
def own(n):
    e = O[n]; s = e.get('size_along_body') or e.get('size')
    if n == 'Core': return 'ball, 0.54 across'
    if n in ('Module_ArmDrive',): return 'drum, 1.00 across, 0.86 long'
    if n == 'Module_WalkDrive': return 'wheel, 1.09 across, 0.16 thick'
    if n == 'Plate_6_ShoulderGuard': return 'disc, 1.35 across, 0.14 thick'
    if n == 'Plate_7_HipGuardLeft': return 'disc, 1.41 across, 0.10 thick'
    if n == 'Plate_1_Hood': return 'wedge, about %.2f long, %.2f wide, %.2f deep' % (s[2], s[0], s[1])
    if n in ('Plate_4_FlankRight', 'Plate_5_FlankLeft'): return 'slab, %.2f long, %.2f wide, %.2f thick' % (s[2], s[1], s[0])
    return 'slab, %.2f long, %.2f wide, %.2f thick' % (s[2], s[0], s[1])
def posetable(names):
    out = []
    for pn, pv in J['poses'].items():
        out += ['', '### ' + pn.upper() + ' (frame %d)' % pv['frame'], '', '| Object | Centre: right / up / forward | Box: width / height / depth |', '|---|---|---|']
        for n in names: b = pv['boxes'][n]; out.append('| `%s` | %s | %.2f / %.2f / %.2f |' % (n, ruf(b['centre']), b['size'][0], b['size'][2], b['size'][1]))
        lo, hi = pv['whole']['lo'], pv['whole']['hi']; out.append('| WHOLE MACHINE | %s | %.2f / %.2f / %.2f |' % (ruf([(a + b) / 2 for a, b in zip(lo, hi)]), hi[0] - lo[0], hi[2] - lo[2], hi[1] - lo[1]))
    return out
clips = ['| Clip | First frame | Last frame | Seconds | Loop | What |', '|---|---|---|---|---|---|']
WHAT = dict(Stand=('no', 'rest pose: standing, staff carried, its foot dragging behind'), Walk=('yes', 'heavy walk, in place. Move the root 0.75 m/s. The left foot lands at frame %d, the right at %d' % (J['clips'][1]['first'] + 10, J['clips'][1]['first'] + 39)),
            WindUp=('no', 'stops, steps back, sinks, pulls the staff back. Starts where Walk ends'), SwingPlant=('no', 'the twirl over the top, the stab, then the first drop of the weight. Follows WindUp'),
            HammerLoop=('yes', 'one blow every 2.0 s. The blow is the FIRST and the LAST frame: wake one roller there'), ArmDead=('yes', 'arm drive broken: arm hangs, staff lies in the snow, the lamp sways'), Crippled=('no', 'walk drive broken: sunk and leaning on the planted staff (a held pose)'))
for c in J['clips']: clips.append('| `%s` | %d | %d | %.2f | %s | %s |' % (c['name'], c['first'], c['last'], (c['last'] - c['first']) / J['fps'], *WHAT[c['name']]))
blow = J['clips'][3]; stab = blow['first'] + round((4.72 - 3.5) * 24)
tree = ['```', 'Crane                      root, at the feet, never moves', '  Hips                     rises and sinks with each step', '    HipShaft               mesh, frame', '    Module_WalkDrive       the flywheel on the LEFT hip; spins in Walk',
        '    Plate_7_HipGuardLeft   covers the walk drive', '    Thigh_L > Shin_L > Foot_L', '    Thigh_R > Shin_R > Foot_R', '    Body                   the torso tilt', '      Cage                 mesh, frame: the torso cage', '      Core',
        '      Rags                 strips under the breastplate; hide them with plate 2 if you like', '      Plate_1_Hood, Plate_2_BodyFront, Plate_3_BodyBack, Plate_4_FlankRight, Plate_5_FlankLeft', '      Module_ArmDrive      the drum at the RIGHT shoulder', '      Plate_6_ShoulderGuard  covers the arm drive',
        '      UpperArm', '        Censer > Censer_Fire   the lamp on its chain', '        Forearm', '          Staff', '            Weight         slides along the staff', '```']
objs = ['| Object | Parent | Pivot at rest: right / up / forward | Own size | Triangles |', '|---|---|---|---|---|']
for n, e in O.items():
    s = e.get('size_along_body') or e.get('size'); objs.append('| `%s` | %s | %s | %s | %d |' % (n, e['parent'] or '-', ruf(e['pivot']), own(n) if n in HITS else ('%.2f / %.2f / %.2f' % (s[0], s[2], s[1]) if s else 'empty, a pivot only'), e['tris']))
hide = ['| Object | What it is | Under it / what it does | Shape |', '|---|---|---|---|']
for n in HITS: hide.append('| `%s` | %s | %s | %s |' % (n, 'core' if n == 'Core' else 'kinetic module' if n.startswith('Module') else 'armour plate', UNDER[n], own(n)))
note = ['# PH_ShepherdCrane_s0_v01: the Shepherd "Crane", block model for the fight room', '',
        'Art 2, 1 Jan 2027, order SHEPHERD-10 item 1. Stage 0: plain blocks. Shape, size and hit areas are right; the look is not made yet.', '',
        'Files in this folder (models stay on disk, git ignores them): `PH_ShepherdCrane_s0_v01.fbx`, `PH_ShepherdCrane_s0_v01.blend`. Made by `reports/art/enemy-concept-1/tools/crane_rig.py`; run it again to rebuild both.', '',
        '## Weak points first', '',
        '- NOT opened in Unity. I read the FBX back into Blender and every part and frame matched (0.00 m off). If the import looks wrong, tell the Lead.',
        '- The clips are ONE take on one timeline. Cut them in the Unity import settings with the frame table below.',
        '- 7 plates, not 8: the right hip has no guard, only a bare bearing cap (part of `HipShaft`). This is my proposal; the director has not seen it.',
        '- `ArmDead` and `Crippled` are my own poses, not seen by the director.',
        '- No break animation. A plate is one solid object: hide it, or swap it for your own falling pieces.',
        '- The walk is in place. The film moved at 0.75 m/s.', '',
        '## Import', '',
        '- Metres. Scale 1. In Blender it faces -Y with Z up, the usual way, so it should face +Z in Unity. Tick "Bake Axis Conversion" if the root comes in turned.',
        '- Animation type Generic. No bones, no skin: every part is a rigid object in a tree. 24 frames a second.',
        '- Every hinge turns about the part\'s own left-right axis (local X) only. `Weight` only slides along the staff. `Hips` only moves.',
        '- Five materials, flat colours, so you can tell the groups apart: `M_Crane_Frame`, `M_Crane_Plate`, `M_Crane_Module`, `M_Crane_Core`, `M_Crane_Fire`.',
        '- %d triangles in all, %d objects.' % (J['tris'], len(O)), '',
        '## The tree', ''] + tree + ['',
        '## What breaks, and which plate hides what', ''] + hide + ['',
        '- Core: ONE. Behind four body plates. Breaking a body plate opens a window on that side only.',
        '- Kinetic modules: TWO. Arm drive at the RIGHT shoulder, walk drive at the LEFT hip.',
        '- Arm drive broken: play `ArmDead`. No more blows, no more rollers woken. It can still walk.',
        '- Walk drive broken: it cannot walk. `Crippled` is the held pose. It can still hammer from there (no clip for that yet).',
        '- Hit shapes: use each object\'s own mesh as a convex collider (12 to 124 triangles each), or the boxes in `reports/art/enemy-concept-1/HIT_SHAPES.md`.', '',
        '## Clips', ''] + clips + ['',
        '- The staff hits the ground in `SwingPlant` at frame %d. Shake and snow there.' % stab,
        '- Order in a fight: `Walk` (loop) > `WindUp` > `SwingPlant` > `HammerLoop` (loop).',
        '- Nothing plays the way back from planted to walking. Blend to `Stand` for now.', '',
        '## Every object', '', 'Right / up / forward in metres from the point between the feet, at the rest pose. + right is the machine\'s own right.', ''] + objs + ['']
os.makedirs(os.path.dirname(NOTE), exist_ok=True); open(NOTE, 'w', encoding='utf-8').write('\n'.join(note))
hit = ['## SHEPHERD-10: the CRANE game model, 7 plates, 1 core, 2 modules (10 hit shapes). NEWEST; replaces SHEPHERD-6 below', '',
       'The decided body: one arm on its right, core behind four body plates, walk drive on the LEFT hip only, arm drive at the RIGHT shoulder. Model and note: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v01.fbx`, `PH_ShepherdCrane_s0_v01_NOTE.md`. Numbers measured from that model by `tools/crane_rig.py` (`work/crane_rig.json`).', '',
       'Weak points: the best hit shape is the object itself (each plate, module and the core is its own small mesh in the FBX; use it as a convex collider and it follows the animation). The upright boxes below are the fallback and are bigger than the tilted plates. 7 plates, not 8, because I propose no guard on the right hip. Not checked in Unity.', '',
       'Metres. **Right** = the machine\'s own right (+) or left (-). **Up** = height of the centre above the feet. **Forward** = in front (+) or behind (-) of the point between the feet. Box = width (left-right) / height / depth (front-back), upright.', '',
       '### The ten, their own shape', ''] + hide + ['', '### Upright boxes in four poses: the ten hit shapes'] + posetable(HITS) + ['', '### Upright boxes in four poses: the parts that only block shots'] + posetable(BLOCK) + ['']
H = os.path.join(ROOT, 'HIT_SHAPES.md'); s = open(H, encoding='utf-8').read()
if '## SHEPHERD-10:' in s: a = s.index('## SHEPHERD-10:'); b = s.index('## Shepherd (stands, 2.7 m)'); s = s[:a] + s[b:]
b = s.index('## Shepherd (stands, 2.7 m)'); s = s[:b] + '\n'.join(hit) + '\n' + s[b:]
s = s.replace('## SHEPHERD-6: the CROSS CARRIER, 8 plates', '## (OUT OF DATE, replaced by SHEPHERD-10 at the top) SHEPHERD-6: the CROSS CARRIER, 8 plates') if '(OUT OF DATE, replaced by SHEPHERD-10 at the top) SHEPHERD-6' not in s else s
open(H, 'w', encoding='utf-8').write(s); print('note', len(note), 'hit', len(hit))
