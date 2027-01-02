"""SHEPHERD-20: one picture of the v10 GROUND STRIKES: weak points, the key poses of the three strikes, where the hammer lands (drawn from the json), the numbers.
  python shep20.py <frames_dir> <rig10 json> <out.jpg> [weak points text file, one per line]     (frames p_ = from the player, t_ = from the side; look20.py)"""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import F
D, J, OUT = sys.argv[1:4]; WEAK = [l.strip() for l in open(sys.argv[4], encoding='utf-8') if l.strip()] if len(sys.argv) > 4 else []
J = json.load(open(J)); K = J['combo']; s1, s2, s3 = K['swings']; FPS = K['fps']
DK, RED_, GREY, BR, BG = (30, 32, 36), (190, 30, 30), (90, 95, 105), (120, 80, 60), (236, 238, 242); WID = 1920
def tag(im, t, col, sz=30, x=0, y=0):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 22, y + sz * 1.4), fill=col); d.text((x + 11, y + sz * 0.14), t, font=f, fill=(255, 255, 255)); return im
def side(f, t, col, w): im = Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB').crop((120, 0, 840, 720)); im = im.resize((w, w)); return tag(im, t, col, 26)
def player(f, t, col, w): im = Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB').crop((0, 60, 960, 720)); im = im.resize((w, int(w * 660 / 960))); return tag(im, t, col, 26)
def rowof(ims, gap=6):
    h = max(i.height for i in ims); r = Image.new('RGB', (sum(i.width for i in ims) + gap * (len(ims) - 1), h), BG); x = 0
    for i in ims: r.paste(i, (x, 0)); x += i.width + gap
    return r
def text(lines, sz=30, col=DK, pad=16, bold=False):
    f = F(sz, bold); d0 = ImageDraw.Draw(Image.new('RGB', (4, 4))); out = []
    for l in lines:
        cur = ''
        for wd in l.split(' '):
            if d0.textlength(cur + ' ' + wd, font=f) > WID - 2 * pad and cur: out.append(cur); cur = '    ' + wd
            else: cur = (cur + ' ' + wd).strip() if cur.strip() else cur + wd
        out.append(cur)
    im = Image.new('RGB', (WID, int(len(out) * sz * 1.38 + pad)), BG); d = ImageDraw.Draw(im)
    for i, l in enumerate(out): d.text((pad, i * sz * 1.38 + pad / 2), l, font=f, fill=col)
    return im
def head(t, col=DK): im = Image.new('RGB', (WID, 64), col); ImageDraw.Draw(im).text((16, 10), t, font=F(36, True), fill=(255, 255, 255)); return im
def plan():                                                    # from above, metres: forward is up
    S = 62.0; im = Image.new('RGB', (WID, 900), (246, 247, 250)); d = ImageDraw.Draw(im); cx, cy = 960, 700
    def P(right, fwd): return (cx + right * S, cy - fwd * S)
    for r_ in range(-14, 15):
        x = cx + r_ * S; d.line((x, 0, x, 900), fill=(226, 228, 234))
    for r_ in range(-3, 12):
        y = cy - r_ * S; d.line((0, y, WID, y), fill=(226, 228, 234))
    toe = K['front_toe_forward_of_root_m']
    for sw, rad, col, lab in ((s3, s3['ring_radius_m'], RED_, 'CHARGED SLAM: ring %.1f m' % s3['ring_radius_m']), (s1, 3.0, GREY, 'CALL SLAM and PULSE land here (grey ring 3 m: my placeholder)')):
        L = sw['lands']; x, y = P(L['right_of_root_m'], L['forward_of_root_m']); r = rad * S
        d.ellipse((x - r, y - r, x + r, y + r), outline=col, width=6); d.ellipse((x - 12, y - 12, x + 12, y + 12), fill=col)
        d.text((24, 40 if sw is s1 else 110), lab, font=F(26, True), fill=col)
        d.text((24, 74 if sw is s1 else 144), '%.2f m forward of the root, %.2f m to its right, %.2f m ahead of the front toe' % (L['forward_of_root_m'], L['right_of_root_m'], L['forward_of_front_toe_m']), font=F(24), fill=col)
    for sx in (-0.72, 0.72):                                   # feet (rough footprint) and the body
        x0, y0 = P(sx - 0.38, toe); x1, y1 = P(sx + 0.38, toe - 1.5); d.rectangle((x0, y0, x1, y1), fill=DK)
    x0, y0 = P(-1.35, 0.9); x1, y1 = P(1.35, -1.1); d.rectangle((x0, y0, x1, y1), outline=DK, width=5); d.text((x0 + 10, y1 - 34), 'the Crane, from above (root at the cross)', font=F(22, True), fill=DK)
    x, y = P(0, 0); d.line((x - 16, y, x + 16, y), fill=RED_, width=5); d.line((x, y - 16, x, y + 16), fill=RED_, width=5)
    x, y = P(0, 6.0); d.ellipse((x - 14, y - 14, x + 14, y + 14), fill=(40, 90, 170)); d.text((x - 250, y - 14), 'player in the clip, 6 m', font=F(22, True), fill=(40, 90, 170))
    x, y = P(-12.5, -2.2); d.line((x, y, x + S, y), fill=DK, width=5); d.text((x, y - 30), '1 m', font=F(22, True), fill=DK); d.text((P(12.0, 10.6)), 'FORWARD is up', font=F(24, True), fill=GREY)
    return im
c1, c2, c3 = s1['windup'][0], s2['loop'][0], s3['windup'][0]; w4 = (WID - 18) // 4
parts = [head('SHEPHERD-20   CRANE v10: GROUND STRIKES (no swings, no waist turn)')]
if WEAK: parts += [head('WEAK POINTS FIRST', RED_), text(WEAK, 30)]
parts += [head('1  CALL SLAM   raise %.1f s, drop %.2f s, lands %.1f m in front' % (s1['windup_s'], s1['strike_s'], s1['lands']['forward_of_root_m'])),
          rowof([side(c1, 'from the stand', GREY, w4), side(s1['held_from'] + 4, 'hauled up: %.1f m' % s1['top_of_hammer_m'], GREY, w4), side(s1['hit_frame'], 'HIT', RED_, w4), side(s1['weight_hits'] + 4, 'weight slams down the staff', BR, w4)]),
          head('2  PULSE   one beat %.2f s, loops' % s2['beat_s']),
          rowof([side(c2, 'staff rests in its hole', BR, w4), side(s2['strike'][0], 'lifted %.1f m' % s2['top_of_hammer_m'], GREY, w4), side(s2['hit_frame'], 'HIT', RED_, w4), side(s2['weight_hits'] + 2, 'settles, body jolts', BR, w4)]),
          head('3  CHARGED SLAM   charge %.1f s, drop %.2f s, ring %.1f m' % (s3['windup_s'], s3['strike_s'], s3['ring_radius_m'])),
          rowof([side(c3 + 30, 'wrenched out', GREY, w4), side(s3['held_from'] + 6, 'HELD: %.1f m high' % s3['top_of_hammer_m'], GREY, w4), side(s3['hit_frame'], 'HIT', RED_, w4), side(s3['stuck_to'] - 10, 'stuck: open to attack', BR, w4)]),
          head('WHAT THE PLAYER SEES (player 6 m in front; the dark ring is drawn by the render only)'),
          rowof([player(s1['held_from'] + 4, 'call: raised', GREY, 636), player(s3['held_from'] + 6, 'charge: held', GREY, 636), player(s3['hit_frame'] + 7, 'charged slam: ring 5.7 m', RED_, 636)]),
          head('WHERE THE HAMMER LANDS (from above)'), plan(),
          head('NUMBERS (all in the json, key "combo")'),
          text(['%-13s raise frames %d to %d (%.2f s)   drop %d to %d (%.2f s)   HIT frame %d   weight arrives %d   lands %.2f m forward' % (s['name'].upper(), s['windup'][0], s['windup'][1], s['windup_s'], s['strike'][0], s['strike'][1], s['strike_s'], s['hit_frame'], s['weight_hits'], s['lands']['forward_of_root_m']) for s in (s1, s2, s3)]
               + ['Clips: ' + ', '.join('%s %d-%d' % (c['name'], c['first'], c['last']) for c in J['clips'] if c['name'].startswith('Ground'))], 26)]
H = sum(p.height for p in parts) + 6 * len(parts); sheet = Image.new('RGB', (WID, H), BG); y = 0
for p in parts: sheet.paste(p, (0, y)); y += p.height + 6
sheet.save(OUT, quality=88); print('sheet', OUT, sheet.size)
