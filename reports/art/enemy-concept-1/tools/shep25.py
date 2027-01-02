"""SHEPHERD-25: one picture of v12 (animation only): weak points, the two walks, when the body goes down (measured), the rubber-band charge (measured), the two ways to show the charge, the numbers.
  python shep25.py <frames_dir> <rig12 json> <measured v11b json> <measured v12 json> <out.jpg> <weak points text file>
frames_dir as for clip25.py; the measured files come from measure25.py (real object positions read out of the two .blend files)."""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import F
D, J, M11, M12, OUT = sys.argv[1:6]; WEAK = [l.strip() for l in open(sys.argv[6], encoding='utf-8') if l.strip()]
J = json.load(open(J)); K = J['combo']; s1, s2, s3 = K['swings']; C = {c['name']: (c['first'], c['last']) for c in J['clips']}; V = J['v12']['walk']; M11 = json.load(open(M11)); M12 = json.load(open(M12))
DK, RED_, GREY, BR, YEL, BG, BLU = (30, 32, 36), (190, 30, 30), (120, 125, 135), (120, 80, 60), (200, 150, 20), (236, 238, 242), (40, 90, 170); WID = 1920
def tag(im, t, col, sz=24, x=0, y=0):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 18, y + sz * 1.4), fill=col); d.text((x + 9, y + sz * 0.14), t, font=f, fill=(255, 255, 255)); return im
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
def chart(title, f0, f1, curves, marks, h=520, zero=None):
    """curves: [(label, colour, {frame: value}, width)], every curve drawn on its own 0..1 scale unless it shares 'grp'. marks: [(frame, label)]"""
    im = Image.new('RGB', (WID, h), (246, 247, 250)); d = ImageDraw.Draw(im); L, R_, T, B_ = 90, WID - 40, 70, h - 70; d.text((16, 12), title, font=F(30, True), fill=DK)
    X = lambda f: L + (R_ - L) * (f - f0) / (f1 - f0)
    for s_ in range(0, int((f1 - f0) / 12) + 1): x = X(f0 + 12 * s_); d.line((x, T, x, B_), fill=(215, 218, 224), width=1); d.text((x - 18, B_ + 8), '%.1f s' % (s_ / 2), font=F(20), fill=GREY)
    for f, lab in marks: x = X(f); d.line((x, T - 6, x, B_), fill=DK, width=3); d.text((x + 8, T - 8), lab, font=F(24, True), fill=DK)
    y = T + 34
    for lab, col, val, wd, rng in curves:
        lo, hi = rng; pts = [(X(f), B_ - (B_ - T - 40) * (val(f) - lo) / (hi - lo)) for f in range(f0, f1 + 1)]; d.line(pts, fill=col, width=wd, joint='curve')
    x = L + 14
    for lab, col, val, wd, rng in curves: w = d.textlength(lab, font=F(24, True)); d.rectangle((x, B_ + 36, x + 34, B_ + 58), fill=col); d.text((x + 42, B_ + 33), lab, font=F(24, True), fill=col); x += w + 80
    return im
def rng(M, k, f0, f1, pad=0.0): v = [M[str(f)][k] for f in range(f0, f1 + 1)]; return (min(v) - pad, max(v) + pad)
def wimg(pre, cy, f, lab, col):
    im = Image.open(os.path.join(D, 'w', '%s%d_%04d.png' % (pre, cy, f))).convert('RGB').resize((957, 319), Image.LANCZOS); return tag(im, lab, col, 26)
W0, W1 = C['WalkHeavy']; FF = 426                      # a left footfall (frame of the clip where Foot_L reaches the ground)
hr = (min(rng(M11, 'hips', W0, W1)[0], rng(M12, 'hips', W0, W1)[0]), 2.02)
c1 = chart('WHEN DOES THE BODY GO DOWN?  measured from the two files (left foot height, hip height)', 402, 474,
           [('foot coming down', GREY, lambda f: M12[str(f)]['footL'], 5, (0.22, 1.6)), ('v11b hips: start AFTER the foot has stopped', RED_, lambda f: M11[str(f)]['hips'], 6, hr), ('v12 hips: already going down as the foot falls', BLU, lambda f: M12[str(f)]['hips'], 6, hr)], [(FF, 'FOOT LANDS')])
nz = lambda k, sgn=1: (lambda f: sgn * M12[str(f)][k])
c2 = chart('v12: THE STEP TRAVELS UP THE MACHINE, each part a little later (each line on its own scale)', 402, 474,
           [('hips', BLU, nz('hips'), 5, rng(M12, 'hips', 402, 474)), ('body lean', (150, 60, 150), nz('lean', -1), 5, tuple(-x for x in rng(M12, 'lean', 402, 474)[::-1])), ('staff grip', (20, 130, 90), nz('grip'), 5, rng(M12, 'grip', 402, 474)), ('smoke stack', BR, nz('stack', -1), 5, tuple(-x for x in rng(M12, 'stack', 402, 474)[::-1]))], [(FF, 'FOOT LANDS')])
H0, H1 = C['State2_ChargeHaul'][0], C['State2_ChargeHold'][1]; gl = dict((a, b) for a, b in J['v12']['charge_show']['b_glow']['curve']); glv = lambda f: gl[f] if f in gl else (gl.get(f - 1, 0.0) + gl.get(f + 1, gl.get(f - 1, 0.0))) / 2
sp = lambda f: (M12[str(f + 1)]['spin'] - M12[str(f - 1)]['spin']) / (1.0 if f == C['State2_ChargeHold'][0] or f == C['State2_ChargeHold'][0] - 1 else 2.0)          # degrees a frame (the hold's first frame repeats the haul's last)
c3 = chart('THE CHARGE: height of the weight (measured). Rubber band = fast at first, slower and slower', H0, H1,
           [('v11b: two pulls with a rest', RED_, lambda f: M11[str(f)]['weight'], 6, (0.9, 4.6)), ('v12: one pull that fights the load', BLU, lambda f: M12[str(f)]['weight'], 6, (0.9, 4.6)), ('A spin speed', (20, 130, 90), sp, 4, (0, 60)), ('B light', (220, 110, 20), glv, 4, (0, 2.2))], [(C['State2_ChargeHold'][0], 'AT THE TOP (this part loops)')])
def unw(M, k, f0, f1):                                 # an angle read as -180..180: made continuous
    o = {}; prev = None
    for f in range(f0, f1 + 1):
        v = M[str(f)][k]
        if prev is not None:
            while v - prev > 180: v -= 360
            while v - prev < -180: v += 360
        o[f] = v; prev = v
    return o
P0, P1 = s1['hit_frame'] - 70, s1['hit_frame'] + 4; u11 = unw(M11, 'staff', P0, P1); u12 = unw(M12, 'staff', P0, P1); ur = (min(min(u11.values()), min(u12.values())) - 5, max(max(u11.values()), max(u12.values())) + 5)
c4 = chart('THE PLANT: how far the staff has turned (measured). v12 starts late, then has to catch up: a harder whip into the hit', P0, P1,
           [('v11b', RED_, lambda f: u11[f], 6, ur), ('v12: the heavy end drags behind', BLU, lambda f: u12[f], 6, ur)], [(s1['hit_frame'], 'HIT')], h=440)
Q0, Q1 = K['recover_free_at'] + 4, K['recover'][1]; v11 = unw(M11, 'staff', Q0, Q1); v12 = unw(M12, 'staff', Q0, Q1); vr = (min(min(v11.values()), min(v12.values())) - 5, max(max(v11.values()), max(v12.values())) + 5)
c5 = chart('THE PULL-OUT: the same. Late off the ground, fast over the top, the body takes it when it lands', Q0, Q1,
           [('v11b', RED_, lambda f: v11[f], 6, vr), ('v12', BLU, lambda f: v12[f], 6, vr), ('v12 body lean', (150, 60, 150), lambda f: M12[str(f)]['lean'], 4, (-40, 20)), ('v11b body lean', (200, 170, 200), lambda f: M11[str(f)]['lean'], 4, (-40, 20))], [], h=440)
def cimg(pre, f, lab): im = Image.open(os.path.join(D, 'c', '%s_%04d.png' % (pre, f))).convert('RGB').crop((60, 40, 660, 680)).resize((474, 506), Image.LANCZOS); return tag(im, lab, BLU if pre == 'a' else (200, 100, 20), 22)
CF = [(H0 + 30, 'early'), (H0 + 62, 'near the top'), (C['State2_ChargeHold'][0] + 12, 'at the top'), (s3['hit_frame'] + 2, 'the hit')]
def tside(f, t, col, w): im = Image.open(os.path.join(D, 'm', 't_%04d.png' % f)).convert('RGB').crop((230, 60, 730, 720)); im = im.resize((w, int(w * 660 / 500)), Image.LANCZOS); tag(im, 'frame %d' % f, DK, 18, 0, im.height - 26); return tag(im, t, col)
w5 = (WID - 24) // 5
r1 = [tside(FF - 8, 'foot falling: body going down', BLU, w5), tside(FF + 6, 'deepest', BLU, w5), tside(s2['hit_frame'] + 2, 'normal drop: hit', RED_, w5), tside(C['State2_ChargeHold'][0] + 10, 'charge: leaning back', YEL, w5), tside(s3['hit_frame'] + 2, 'big hit', RED_, w5)]
parts = [head('SHEPHERD-25   CRANE v12: ANIMATION ONLY (v11b model, same clip names and frames)'), head('WEAK POINTS FIRST', RED_), text(WEAK),
         head('1  LONGER STRIDE, SAME STEP TIME: %.1f m a step (was %.1f), %.2f m/s (was %.2f)' % (V['step_m'], V['v11b_step_m'], V['speed_m_s'], V['v11b_speed_m_s']), BLU),
         rowof([wimg('a', 0, W0, 'v11b start', GREY), wimg('a', 1, W1 - 1, 'v11b after 14 s: %.1f m' % (V['v11b_speed_m_s'] * 14), GREY)]), rowof([wimg('b', 0, W0, 'v12 start', BLU), wimg('b', 1, W1 - 1, 'v12 after 14 s: %.1f m' % (V['speed_m_s'] * 14), BLU)]),
         head('2  THE WEIGHT: body and footfall overlap', BLU), c1, c2, rowof(r1),
         head('3  THE HAMMER HAS WEIGHT: it drags behind every swing and the body fights it', BLU), c4, c5,
         head('4  CHARGED DROP AS A RUBBER BAND', (150, 60, 150)), c3,
         head('5  TWO WAYS TO SHOW THE CHARGE: pick A, B or both'), rowof([cimg('a', f, 'A spin: ' + t) for f, t in CF]), rowof([cimg('b', f, 'B light: ' + t) for f, t in CF]),
         head('NUMBERS (24 frames a second; FBX frames; nothing moved)'), text([
            'Walk: one step %.1f s as before. Step %.1f m -> %.1f m. Speed %.2f -> %.2f m/s (x%.2f). The game must move the root at the new speed or the feet slide.' % (V['step_s'], V['v11b_step_m'], V['step_m'], V['v11b_speed_m_s'], V['speed_m_s'], V['speed_m_s'] / V['v11b_speed_m_s']),
            'Body in the walk: starts down 0.45 s BEFORE the foot lands (as the foot starts to fall), deepest 0.22 s after. Behind the hips: body lean 0.09 s, arm and staff 0.18 s, smoke stack 0.26 s.',
            'Hammer blows: staff at once, body lean 0.05 s, hips 0.11 s, censer 0.12 s, smoke stack 0.18 s, each with a small rebound. Drop %d to %d (%.2f s), HIT %d. Charged: haul %d to %d, top %d to %d, let go %d, HIT %d. Pull-out %d to %d.' % (s2['loop'][0], s2['loop'][1], s2['beat_s'], s2['hit_frame'], s3['haul'][0], s3['haul'][1], s3['hold'][0], s3['hold'][1], s3['let_go'], s3['hit_frame'], K['recover'][0], K['recover'][1]),
            'Hammer follow-through (plant from the wind-up to the hit, pull-out, walk heave): the heavy end follows the old move on a soft spring. Most it is behind: %.2f m and %.0f degrees in the plant, %.2f m and %.0f degrees in the pull-out. The hit frames did not move.' % (J['v12']['hammer_follow']['most_m']['plant'], J['v12']['hammer_follow']['most_deg']['plant'], J['v12']['hammer_follow']['most_m']['pull_out'], J['v12']['hammer_follow']['most_deg']['pull_out']),
            'A: object Weight_Spinner (72 triangles). B: object Weight_ChargeGlow, material M_Crane_ChargeGlow (96 triangles); its brightness curve is in crane_rig12_combo.json. Both are children of Weight. Delete the one not picked.',
            'Also new: Stack_WalkDrive has rotation keys. Model 39 objects, 10,338 triangles (v11b 37 and 10,170).'], 28)]
H = sum(p.height for p in parts) + 6 * len(parts); s = Image.new('RGB', (WID, H), BG); y = 0
for p in parts: s.paste(p, (0, y)); y += p.height + 6
s.save(OUT, quality=86); print('sheet', OUT, s.size)
