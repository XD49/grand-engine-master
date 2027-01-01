"""SHEPHERD-11, Crane v03: the two phone pictures (v02 against v03) and the note for the Coder.
Reads work/v2_look_*, v3_look_*, v3b_look_*, v3_close_* made by look10.py, and work/crane_rig3.json."""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F, ROOT
from shep4 import R_, fit, row
J = json.load(open(os.path.join(WORK, 'crane_rig3.json'))); TR = J['tris']
def lab(im, items, sz=40):
    d = ImageDraw.Draw(im)
    for t, at, to, col in items:
        f = F(sz, True); tw = d.textlength(t, font=f); d.line((at[0], at[1], to[0], to[1]), fill=col, width=5); d.ellipse((to[0] - 9, to[1] - 9, to[0] + 9, to[1] + 9), fill=col)
        d.rectangle((at[0] - tw / 2 - 12, at[1] - sz * 0.62, at[0] + tw / 2 + 12, at[1] + sz * 0.62), fill=col); d.text((at[0] - tw / 2, at[1] - sz * 0.55), t, font=f, fill=(255, 255, 255))
    return im
def big(im, t, col):
    d = ImageDraw.Draw(im); f = F(64, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 40, 86), fill=col); d.text((20, 8), t, font=f, fill=(255, 255, 255)); return im
BL, OR, GR, DK, GY = (20, 60, 140), (200, 80, 10), (0, 110, 85), (30, 32, 36), (90, 95, 105)
N = 'MY OWN 3D MODEL AND PAINT (no AI, no photo in the armour). General kit-mecha style only: no design, head, emblem or marking set of any existing work was copied. Words and numbers are invented: unit CR-07 of Foundry 3.'
# ------------------------------------------------------------------ picture 1
p = Page(40000)
p.title('CRANE v03: KIT ARMOUR, MADE OLD', 'Left: v02. Right: v03. Same shape, same size, same moves.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('A first step to the kit look, not the whole way', 'Panels, vents, bosses and markings are there. But at %d triangles the plates are still simple shapes. A real kit look wants more cut edges and more small parts. Tell me how far to go.' % TR),
           ('Only the big 07 reads at play distance', 'The small words (WALK DRIVE, ARM DRIVE, CORE, LATCH, NO STEP, HOT, KEEP CLEAR, CR-07, FOUNDRY 3) read at about 5 m and are texture beyond. At 30 m in fog: colour blocks, hazard bands, red triangles, the 07.'),
           ('The hood is still a plain block', 'It only got paint. It needs its own panel pass.'),
           ('The walk drive is still half hidden', 'Its plate covers it. You see the yellow wheel rim turn above and behind the plate, and the smoke. The full wheel shows only when plate 7 is shot off.'),
           ('Green is new for us', 'Faded olive is the most "kit" choice. It is also the most "army". Scheme B (bone white) is closer to our frozen world. Your call.'),
           ('Wear is painted, not modelled', 'Dents and chips are in the paint. The plate edges are still straight.'),
           ('The fog is thinner here than in the game', '42 m, not our 19 m, so you can judge the model. Smoke, sparks and red light are hand-drawn here.'),
           ('Not opened in Unity', 'Read back in Blender: every part sits and moves exactly as in v02. No object added, renamed or moved.')], sz=36)
p.bar('THREE-QUARTER FRONT, day look, player for scale')
C = (30, 130, 1030, 1000)
p.paste(fit(row([big(R_('v2_look_tq').crop(C), 'v02', GY),
                 big(lab(R_('v3_look_tq'), [('KIT ARMOUR, WORN', (330, 250), (400, 400), BL), ('HAZARD BAND: WALK DRIVE BEHIND', (660, 930), (640, 790), OR), ('RED TRIANGLE: CORE BEHIND', (440, 860), (430, 640), RED)]).crop(C), 'v03', RED)]), W))
p.bar('ITS RIGHT SIDE (the arm side)')
C = (180, 200, 1100, 950)
p.paste(fit(row([big(R_('v2_look_right').crop(C), 'v02', GY),
                 big(lab(R_('v3_look_right'), [('HAZARD RING: ARM DRIVE BEHIND', (620, 340), (760, 440), OR), ('COPPER PIPES FROM THE CORE', (560, 830), (640, 560), GR)]).crop(C), 'v03', RED)]), W))
p.text(N, sz=30)
p.bar('COLOUR: my pick A, and B small')
p.paste(fit(row([big(R_('v3_look_tq').crop((130, 230, 830, 930)), 'A: FADED OLIVE', RED), big(R_('v3b_look_tq').crop((130, 230, 830, 930)), 'B: BONE WHITE', GY)]), W))
p.table([['', 'A: faded olive (my pick)', 'B: bone white'],
         ['Base / accent / marks', 'Olive, dark slate, bone marks', 'Bone, slate blue, black marks'],
         ['Good', 'Reads as painted war machine. Armour never blends with the black body or the snow.', 'Nearest to v02 and to our frozen world. Markings are sharpest on it.'],
         ['Bad', 'Green is new in our world. Darker, so it fades later in fog but shows less detail.', 'Pale plates fade first in fog (the v02 weak point).'],
         ['Both', 'Hazard yellow and black = a drive is behind. Red triangle = the core is behind. One panel in the wrong tone = a field repair.', '']], [330, 800, 790], sz=32)
p.save('SHEPHERD11_crane_v03_front_right.jpg')
# ------------------------------------------------------------------ picture 2
p = Page(40000)
p.title('CRANE v03: ARMOUR AND DRIVES, CLOSE', 'The markings tell him what is behind each plate.')
p.bar('THE ARMOUR AND ITS MARKINGS')
p.paste(fit(row([big(lab(R_('v3_close_armourF'), [('RAISED PANEL', (250, 930), (420, 600), BL), ('VENTS, FROST INSIDE', (700, 120), (620, 350), BL), ('CORE WARNING', (760, 930), (680, 460), RED)]), 'FRONT', DK),
                 big(lab(R_('v3_close_armourB'), [('WRONG-TONE REPAIR PANEL', (330, 930), (590, 470), BL), ('NOZZLE CUPS', (760, 800), (640, 520), BL), ('OUR SIGIL', (760, 150), (400, 335), DK)]), 'BACK', DK)]), W))
p.bullets([('Kit language', 'A chamfered main plate. Smaller raised plates on top. Vents, bosses, nozzle cups. Clear colour blocks.'),
           ('Then old', 'Paint chipped to bare metal at the rims and along panel lines. Rust runs down from the chips. Faded, blotchy colour. Dents. Frost in the vents and on ledges.'),
           ('Markings', 'Hazard stripes, chevrons, arrows at latches, tick scales, and one sigil of our own: the Crane itself, a staff with a hanging lamp.'),
           ('Words and numbers (allowed since today)', 'Big unit number 07 on the shoulder guard and the hip guard. Small stencils where a crew would paint them: WALK DRIVE, ARM DRIVE, CORE, LATCH, NO STEP, HOT, KEEP CLEAR, CR-07, FOUNDRY 3. All invented. Worn and half scraped.'),
           ('They help the fight', 'RED TRIANGLE = core behind this plate. YELLOW AND BLACK = a drive behind this plate. Arrows point at the latch to shoot.')], sz=36)
p.bar('WALK DRIVE (left hip): plate on, plate shot off')
p.paste(fit(row([big(lab(R_('v3_close_walk'), [('HAZARD BANDS', (300, 900), (480, 560), OR), ('YELLOW STACK COLLAR', (330, 130), (512, 286), OR)]), 'PLATE 7 ON', DK),
                 big(lab(R_('v3_close_walk_off'), [('WHEEL TURNS: YELLOW AND BLACK RIM', (420, 930), (500, 620), OR), ('HOT HUB', (800, 500), (560, 500), RED)]), 'PLATE 7 OFF', DK)]), W))
p.bar('ARM DRIVE (right shoulder): plate on, plate shot off')
p.paste(fit(row([big(lab(R_('v3_close_arm'), [('UNIT NUMBER', (250, 250), (480, 440), DK), ('HAZARD RING', (250, 900), (330, 620), OR), ('SPARKS', (760, 930), (600, 620), (170, 110, 0))]), 'PLATE 6 ON', DK),
                 big(lab(R_('v3_close_arm_off'), [('BRIGHT RING, STEADY', (330, 900), (330, 400), OR), ('YELLOW TEETH TURN', (700, 250), (560, 450), OR)]), 'PLATE 6 OFF', DK)]), W))
p.bar('HOW THE DRIVES READ AS IMPORTANT: what I used, and my pick')
p.table([['Idea', 'Used?', 'Why'],
         ['Hazard bands on the plates over them', 'YES (my pick)', 'Works with the plate still on. Also tells him where to shoot.'],
         ['Hazard paint on the moving part', 'YES (my pick)', 'Yellow and black blocks on a turning rim: the motion is seen at once.'],
         ['Pipes from the core to each drive', 'YES', 'Three copper pipes each side. Shows the core feeds them, so the core stays the boss.'],
         ['Brighter, steadier emit', 'PARTLY', 'Bigger hot hub on the wheel. The rest is the Coder\'s effect.'],
         ['Bigger housings', 'NO', 'Would change the approved outline. Say so if you want it.'],
         ['Cages and bracing', 'NO', 'Adds triangles and hides the moving part. I would rather show the motion.']], [640, 330, 950], sz=32)
p.text('The CORE stays the most vital: the only red, the only pulsing light, a red warning on all four plates round it, and every pipe starts at it.', sz=36)
p.bar('BUDGET')
p.table([['', 'Triangles', 'Note'],
         ['v01 block', '1200', ''], ['v02', '5928', ''], ['v03', str(TR), '+%d. With the eighth plate: 6472' % (TR - 5928)],
         ['Could drop', 'about 500', 'Bosses (-140), nozzle cups (-90), pipes (-120), raised panels to paint only (-150). The look loses depth close up.']], [330, 330, 1260], sz=32)
p.text('New texture: one 512 px armour sheet (128 px a metre, so the small marks hold) and one 128 px yellow tile. The rest is unchanged.', sz=34)
p.save('SHEPHERD11_crane_v03_armour_drives.jpg')
# ------------------------------------------------------------------ the note for the Coder
NOTE = os.path.join(ROOT, '..', '..', '..', 'ArtSource', 'Creatures', 'Shepherd', 'PH_ShepherdCrane_s0_v03_NOTE.md')
open(NOTE, 'w', encoding='utf-8').write('''# PH_ShepherdCrane_s0_v03: note for the Coder

A look pass on v02. **Everything in `PH_ShepherdCrane_s0_v02_NOTE.md` still holds**: same object names, same tree, same pivots, same clip frame table (Stand 0-1, Walk 2-60, WindUp 61-97, SwingPlant 98-153, HammerLoop 154-202, ArmDead 203-227, Crippled 228-229, WalkHeavy 230-314), same free ranges or slightly more, same 1 m step, same staff drag shoe.

Read back from the FBX: all 32 objects sit and turn exactly as in v02 on 17 test frames (worst difference 0).

## What is new or different

| What | v02 | v03 |
|---|---|---|
| Objects | 32 | 32, none added, renamed or moved |
| Triangles | 5928 | %d (8-plate file: 6472) |
| Materials | M_Crane_Frame, Plate, Module, Frost, Core, Glow, Fire | the same, plus **M_Crane_Armour** (texture `T_Crane_Armour.png`, 512 px) and **M_Crane_DrivePaint** (`T_Crane_Yellow.png`, 128 px) |
| Plates 2 to 7 (and 8) | M_Crane_Plate | mostly M_Crane_Armour; their inner face and bosses are M_Crane_Frame |
| Plate_1_Hood | M_Crane_Plate | M_Crane_Armour |
| Module_WalkDrive, Stack_WalkDrive, Module_ArmDrive | M_Crane_Module | some faces now M_Crane_DrivePaint (the rim blocks, the stack collar, the gear teeth) |
| Cage | as v02 | six copper feed pipes added to its mesh (core to each drive) |

- The armour texture is an atlas with its own UVs. Do not tile it. Point filter or bilinear both work; no mip bleeding guard was painted, so keep mips mild.
- `M_Crane_Plate` is no longer used by any face but is still in the file.
- Scheme B is the same model with `T_Crane_Armour_B.png` in place of `T_Crane_Armour.png` (file `PH_ShepherdCrane_s0_v03_schemeB.fbx`, for pictures only).
- `PH_ShepherdCrane_s0_v03_8plates.fbx` adds `Plate_8_HipGuardRight`, the mirror of plate 7, as in v02.

## What the markings mean (for hit feedback and tutorials)

- Words and numbers are in the paint (unit 07, CR-07, FOUNDRY 3, WALK DRIVE, ARM DRIVE, CORE, LATCH, NO STEP, HOT, KEEP CLEAR). All invented for this machine. The paint on the back plate, the right flank door and the left hip guard is laid flipped so it reads true from outside.
- Red triangle on plates 2, 3, 4, 5: the core is behind this plate.
- Yellow and black bands on plate 7 (and 8), yellow and black ring on plate 6: a drive is behind this plate.
- The flywheel rim and the gear teeth carry yellow blocks, so their spin is easy to see. They spin only because the clips turn the objects, as in v02.

Rebuild: `blender -b -P tools/crane_rig3.py -- <this folder> <work folder>`; textures: `python tools/tex11.py <textures folder>`.
''' % TR)
print('sheets and note done')
