"""SHEPHERD-21b: the cover sheet: each weak point from 8 directions at eye height, before and after, and with its plate shot off.
  python shep21b.py <stills_dir> <cover_before.json> <cover_after.json> <out.jpg> <tris_before> <tris_after> [weak points text]     (stills from armour21.py, numbers from cover21.py)"""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import F
D, CB, CA, OUT, T0, T1 = sys.argv[1:7]; WEAK = [l.strip() for l in open(sys.argv[7], encoding='utf-8') if l.strip()] if len(sys.argv) > 7 else []
cb, ca = json.load(open(CB)), json.load(open(CA)); DK, RED_, BG, WID = (30, 32, 36), (190, 30, 30), (236, 238, 242), 1920
DIRS = ['front', 'front-left', 'left', 'back-left', 'back', 'back-right', 'right', 'front-right']
def cls(v): return ('hidden', (60, 130, 70)) if v < 2 else ('seam only', (200, 150, 30)) if v < 12 else ('EXPOSED', (190, 30, 30))
def tag(im, t, col, sz=26):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((0, 0, w + 18, sz * 1.4), fill=col); d.text((9, sz * 0.14), t, font=f, fill=(255, 255, 255)); return im
def pic(n, t, col, w): im = Image.open(os.path.join(D, n + '.png')).convert('RGB'); return tag(im.resize((w, int(im.height * w / im.width)), Image.LANCZOS), t, col)
def rowof(ims, gap=6):
    r = Image.new('RGB', (WID, max(i.height for i in ims)), BG); x = 0
    for i in ims: r.paste(i, (x, 0)); x += i.width + gap
    return r
def head(t, col=DK): im = Image.new('RGB', (WID, 64), col); ImageDraw.Draw(im).text((16, 10), t, font=F(36, True), fill=(255, 255, 255)); return im
def text(lines, sz=30, pad=16):
    f = F(sz); d0 = ImageDraw.Draw(Image.new('RGB', (4, 4))); out = []
    for l in lines:
        cur = ''
        for wd in l.split(' '):
            if d0.textlength(cur + ' ' + wd, font=f) > WID - 2 * pad and cur: out.append(cur); cur = '    ' + wd
            else: cur = (cur + ' ' + wd) if cur else wd
        out.append(cur)
    im = Image.new('RGB', (WID, int(len(out) * sz * 1.38 + pad)), BG); d = ImageDraw.Draw(im)
    for i, l in enumerate(out): d.text((pad, i * sz * 1.38 + pad / 2), l, font=f, fill=DK)
    return im
def table():
    rows = []
    for key, nm in (('Core', 'CORE'), ('Module_ArmDrive', 'ARM DRIVE'), ('Module_WalkDrive', 'WALK DRIVE')):
        rows += [(nm + '  before', cb[key]['plates_on']), (nm + '  AFTER', ca[key]['plates_on']), (nm + '  its plate shot off', ca[key]['plate_off'])]
    c0, cw, rh = 430, (WID - 430) // 8, 62; im = Image.new('RGB', (WID, rh * (len(rows) + 1) + 8), BG); d = ImageDraw.Draw(im)
    for k, n in enumerate(DIRS): d.text((c0 + k * cw + 8, 16), n, font=F(25, True), fill=DK)
    for r, (nm, vals) in enumerate(rows):
        y = rh * (r + 1); d.text((12, y + 14), nm, font=F(26, 'AFTER' in nm), fill=DK)
        if r % 3 == 0: d.line((0, y - 2, WID, y - 2), fill=DK, width=3)
        for k, v in enumerate(vals):
            t, col = cls(v); d.rectangle((c0 + k * cw + 2, y + 2, c0 + (k + 1) * cw - 2, y + rh - 2), fill=col); d.text((c0 + k * cw + 8, y + 5), t, font=F(22, True), fill=(255, 255, 255)); d.text((c0 + k * cw + 8, y + 32), '%d %%' % round(v), font=F(20), fill=(255, 255, 255))
    return im
w8 = (WID - 42) // 8; w3 = (WID - 12) // 3
parts = [head('SHEPHERD-21b   ARMOUR COVERS THE WEAK POINTS FROM EVERY SIDE   %s > %s triangles' % (T0, T1))]
if WEAK: parts += [head('WEAK POINTS FIRST', RED_), text(WEAK)]
parts += [head('HOW MUCH OF EACH WEAK POINT A PLAYER SEES  (eye 1.65 m, from 10 m, 8 directions)'), table(),
          text(['hidden = under 2 % of it shows.   seam only = under 12 %.   EXPOSED = more.   Left and right are the machine\'s own.'], 26),
          head('BEFORE: the 8 directions'), rowof([pic('b_e%d' % k, DIRS[k], DK, w8) for k in range(8)]),
          head('AFTER: the 8 directions'), rowof([pic('a_e%d' % k, DIRS[k], RED_, w8) for k in range(8)]),
          head('WALK DRIVE (left hip):  before  |  after, the guard wraps it  |  guard shot off'), rowof([pic('r_hip', 'BEFORE', DK, w3), pic('p_hip', 'AFTER', RED_, w3), pic('q_hip', 'Plate_7 shot off', DK, w3)]),
          head('ARM DRIVE (right shoulder):  before  |  after, a cowl round it  |  guard shot off'), rowof([pic('r_sh', 'BEFORE', DK, w3), pic('p_sh', 'AFTER', RED_, w3), pic('q_sh', 'Plate_6 shot off', DK, w3)]),
          head('CORE:  before  |  after  |  front plate, left flank and hood shot off'), rowof([pic('b_core', 'BEFORE', DK, w3), pic('a_core', 'AFTER', RED_, w3), pic('o_core', 'three plates off', DK, w3)])]
H = sum(p.height for p in parts) + 6 * len(parts); sheet = Image.new('RGB', (WID, H), BG); y = 0
for p in parts: sheet.paste(p, (0, y)); y += p.height + 6
sheet.save(OUT, quality=86); print('sheet', OUT, sheet.size)
