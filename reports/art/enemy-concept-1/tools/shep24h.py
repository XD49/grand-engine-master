"""SHEPHERD-24h geometry sheet (pass 2, hard surface): python shep24h.py <stills_dir> <cover_before.json> <cover_now.json> <out.jpg> <weak file>     writes <out>a.jpg and <out>b.jpg"""
import sys, os, json, textwrap
from PIL import Image, ImageDraw
from sheets import F
D, CB, CN, OUT, WEAK = sys.argv[1:6]; W = 1920; cb, cn = json.load(open(CB)), json.load(open(CN))
def head(t, col=(28, 28, 32)):
    im = Image.new('RGB', (W, 64), col); ImageDraw.Draw(im).text((16, 12), t, font=F(34, True), fill=(255, 255, 255)); return im
def text(lines, size=28):
    ls = [l2 for l in lines for l2 in textwrap.wrap(l, 118, subsequent_indent='    ')]; im = Image.new('RGB', (W, len(ls) * (size + 12) + 28), (240, 240, 243)); d = ImageDraw.Draw(im)
    for i, l in enumerate(ls): d.text((16, 14 + i * (size + 12)), l, font=F(size), fill=(20, 20, 24))
    return im
def pics(items, h=None):
    n = len(items); w = W // n; h = h or w; im = Image.new('RGB', (W, h), (0, 0, 0)); d = ImageDraw.Draw(im)
    for i, (v, cap) in enumerate(items):
        s = Image.open(os.path.join(D, 'g_%s.png' % v)).convert('RGB'); im.paste(s.resize((w - 4, h)), (i * w + 2, 0)); tw = d.textlength(cap, font=F(26, True)); d.rectangle([i * w + 8, 8, i * w + 24 + tw, 46], fill=(30, 120, 60)); d.text((i * w + 16, 11), cap, font=F(26, True), fill=(255, 255, 255))
    return im
DIRS = ['front', 'front-left', 'left', 'back-left', 'back', 'back-right', 'right', 'front-right']
def cls(v): return ('hidden', (60, 130, 70)) if v < 2 else ('seam', (200, 150, 30)) if v < 12 else ('EXPOSED', (190, 30, 30))
def table():
    rh = 58; im = Image.new('RGB', (W, rh * 7 + 20), (240, 240, 243)); d = ImageDraw.Draw(im); x0 = 420; cw = (W - x0 - 10) // 8
    for k, n in enumerate(DIRS): d.text((x0 + k * cw + 6, 14), n, font=F(22, True), fill=(20, 20, 24))
    r = 1
    for key, nm in (('Core', 'CORE'), ('Module_ArmDrive', 'ARM DRIVE'), ('Module_WalkDrive', 'WALK DRIVE')):
        for lab, src in (('24g', cb), ('this pass', cn)):
            d.text((12, r * rh + 14), '%s, %s' % (nm, lab), font=F(24, lab == 'this pass'), fill=(20, 20, 24))
            for k, v in enumerate(src[key]['plates_on']): t, col = cls(v); d.rectangle([x0 + k * cw, r * rh + 4, x0 + (k + 1) * cw - 6, (r + 1) * rh - 4], fill=col); d.text((x0 + k * cw + 8, r * rh + 14), '%s %d%%' % (t, round(v)), font=F(22, True), fill=(255, 255, 255))
            r += 1
    return im
A_ = [head('SHEPHERD-24h GEOMETRY 2   CRANE: hard flat plates over the dark frame. PLAIN COLOURS, no texture'), head('WEAK POINTS FIRST', (190, 30, 30)), text(open(WEAK, encoding='utf-8').read().strip().split('\n')),
      pics([('tq', '3/4 front'), ('front', 'front')]), pics([('side', 'side'), ('back', 'back')]), pics([('tqb', '3/4 back'), ('head', 'head, close')])]
B_ = [head('SHEPHERD-24h, page 2: THE CORE CHAMBER, 20 m, and THE COVER TABLE'), pics([('coreC', 'core chamber, closed'), ('coreO', 'chest plate shot off')]), pics([('coreO2', 'opened, from front-left'), ('far', 'at 20 m, in the game fog')]),
      head('WHAT A PLAYER SEES, 8 directions at eye height, 10 m'), pics([('e%d' % k, DIRS[k]) for k in range(4)]), pics([('e%d' % k, DIRS[k]) for k in range(4, 8)]),
      head('HOW MUCH OF EACH WEAK POINT IS SEEN, plates on (hidden < 2 %, seam < 12 %)'), table(),
      head('WHAT THE CORE SHADER SHOULD DO LATER (proposal, nothing built)'), text(['1. Inner movement: two layers of slow noise scrolling against each other inside the core, so it looks like something turns in it.',
        '2. Fresnel rim: brighter at the edge, darker in the middle, so it reads as a lit sphere, not a flat disc.', '3. Pulse with health: a slow heartbeat at full health; faster, uneven and dimmer as the core is hurt; flicker and dark gaps at the last stage.',
        '4. A hit flash: white-hot for a few frames when the core is shot.', '5. It lights the cradle and the cables round it (a point light or emission spill), so the black chamber shows its depth.']),
      head('WHAT CHANGED'), text(['Against 24g (held: soft lumps): every plate is now a flat machined pan: front face, 7-8 cm chamfer, side walls, 5 cm rim. Same eight shoot-off objects and names.', 'ONE DESIGN LINE: a belt line round the body (upper plate over lower plate, 5 cm step), one rake angle on every lower edge and top corner, a raised ridge on chest and cowl.',
        'Mounts, fewer and bigger: two hinge knuckles over chest and back, one latch block under each, one big hub through each flank plate, the hip hinge bar in plain sight above the guard.', 'More frame: the flanks are small plates over the core only; the four torso corners are open and show a chamber rib, an actuator and a cable. Shoulder guard has a back wing; hip walls are deeper.',
        'Glow: only the core and the two kinetic modules. The glowing seams on the core structure are removed.', 'Core chamber: a cradle ring, four claws gripping the core, four thick cables that plug into collars on the core, two feed pipes, each side. Frame shown dark grey, not black, so it reads.',
        'Head: the same dark structure; the cowl is a ridged roof with a brow point and two cheek guards, the visor cut between them shows the sensor drum.', 'Kept: the crane work light and the hoist cable. Left out: the chest bars. Triangles %d -> %d.' % tuple(cn['tris'])])]
for part, rs in (('a', A_), ('b', B_)):
    H = sum(r.size[1] for r in rs); im = Image.new('RGB', (W, H)); y = 0
    for r in rs: im.paste(r, (0, y)); y += r.size[1]
    o = OUT.replace('.jpg', '%s.jpg' % part); im.save(o, quality=86); print('sheet', o, im.size)
