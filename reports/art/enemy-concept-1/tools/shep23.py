"""SHEPHERD-23: one picture of the v11 HAMMER strikes: weak points, the key poses, where the staff foot stands (drawn from the json), the numbers.
  python shep23.py <frames_dir> <rig11 json> <out.jpg> <weak points text file>     (frames p_ = from the player, t_ = from the side; look20.py)"""
import sys, os, json
from PIL import Image, ImageDraw
from sheets import F
D, J, OUT = sys.argv[1:4]; WEAK = [l.strip() for l in open(sys.argv[4], encoding='utf-8') if l.strip()]
J = json.load(open(J)); K = J['combo']; s1, s2, s3 = K['swings']; C = {c['name']: (c['first'], c['last']) for c in J['clips']}
DK, RED_, GREY, BR, YEL, BG = (30, 32, 36), (190, 30, 30), (90, 95, 105), (120, 80, 60), (200, 150, 20), (236, 238, 242); WID = 1920
def tag(im, t, col, sz=24, x=0, y=0):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 18, y + sz * 1.4), fill=col); d.text((x + 9, y + sz * 0.14), t, font=f, fill=(255, 255, 255)); return im
def side(f, t, col, w): im = Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB').crop((230, 60, 730, 720)); im = im.resize((w, int(w * 660 / 500)), Image.LANCZOS); tag(im, 'frame %d' % f, DK, 18, 0, im.height - 26); return tag(im, t, col)
def player(f, t, col, w): im = Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB').crop((0, 60, 960, 720)); im = im.resize((w, int(w * 660 / 960)), Image.LANCZOS); return tag(im, t, col, 26)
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
def plan():                                        # from above: forward is up. 60 px a metre
    W_, H_, s = WID, 760, 60; im = Image.new('RGB', (W_, H_), (246, 247, 250)); d = ImageDraw.Draw(im); ox, oy = 560, 520; f = F(24); fb = F(24, True)
    P = lambda fwd, right: (ox + right * s, oy - fwd * s); L = K['staff_foot']; c = P(L['forward_of_root_m'], L['right_of_root_m'])
    for rad, col, wd in ((5.7, RED_, 5),): d.ellipse((c[0] - rad * s, c[1] - rad * s, c[0] + rad * s, c[1] + rad * s), outline=col, width=wd)
    d.rectangle((P(0.6, -0.9)[0], P(0.6, 0)[1], P(0, 0.9)[0], P(-0.9, 0)[1]), outline=DK, width=3); d.text((P(0, -0.8)[0], P(-0.2, 0)[1]), 'body', font=f, fill=DK)
    toe = K['front_toe_forward_of_root_m']
    for right, fwd in ((-0.55, toe), (0.55, toe - 1.3)): x, y = P(fwd, right); d.rectangle((x - 22, y, x + 22, y + 58), fill=GREY)
    d.text((P(0, -0.55)[0] - 150, P(toe, 0)[1] + 10), 'front foot', font=f, fill=DK)
    d.ellipse((c[0] - 14, c[1] - 14, c[0] + 14, c[1] + 14), fill=RED_); d.text((c[0] + 22, c[1] - 14), 'STAFF FOOT: %.2f m to its right, %.2f m forward of the root, level with the front toe' % (L['right_of_root_m'], L['forward_of_root_m']), font=fb, fill=RED_)
    m = P(6.0, 0); d.ellipse((m[0] - 12, m[1] - 12, m[0] + 12, m[1] + 12), fill=(40, 90, 170)); d.text((m[0] + 20, m[1] - 14), 'a player 6 m in front (as in the clip): inside the ring', font=f, fill=(40, 90, 170))
    d.text((c[0] + 22, c[1] + 5.0 * s - 14), 'charged blast: 5.7 m round the staff foot', font=fb, fill=RED_)
    d.line((P(0, -8.5), P(1, -8.5)), fill=DK, width=4); d.text((P(0, -8.5)[0] + 10, P(0.8, 0)[1]), '1 m; forward is up', font=f, fill=DK); return im
w5 = (WID - 24) // 5; G = K['combo_frame_of']
r1 = [side(C['State1_PlantAttack'][0] + 60, 'carry, winds up', GREY, w5), side(s1['hit_frame'] - 26, 'over the top', GREY, w5), side(s1['hit_frame'] + 1, '1 PLANT HIT', RED_, w5), side(s1['weight_hits'] + 1, 'weight lands', RED_, w5), side(s2['let_go'] - 2, '2 hauled part way', GREY, w5)]
r2 = [side(s2['hit_frame'] + 1, '2 DROP HIT', RED_, w5), side(s3['hold'][0] + 6, '3 AT THE TOP, HELD', YEL, w5), side(s3['let_go'] + 14, '3 falling', RED_, w5), side(s3['hit_frame'] + 1, '3 BIG HIT', RED_, w5), side(K['recover'][0] + 100, 'pull-out', GREY, w5)]
w2 = (WID - 6) // 2
parts = [head('SHEPHERD-23b   CRANE v11b: HAMMER STRIKES + HOIST CABLE (same clip frames as v11)'), head('WEAK POINTS FIRST', RED_), text(WEAK),
         head('STATE 1 WALKING FORM (staff on the back): attack = THE PLANT', (40, 90, 170)), rowof(r1), head('STATE 2 WAKING FORM (staff planted): attack = the DROP HAMMER, normal and charged', (150, 60, 150)), rowof(r2),
         head('WHAT THE PLAYER SEES, 6 m in front'), rowof([player(s3['hold'][0] + 6, 'charge held at the top', YEL, w2), player(s3['hit_frame'] + 3, 'the big hit', RED_, w2)]),
         head('WHERE THE STAFF FOOT STANDS (all three hits are centred here)'), plan(),
         head('NUMBERS (24 frames a second; FBX frames)'), text([
            'Plant: wind-up %d to %d, HIT %d, the weight lands %d, settled %d.' % (s1['windup'][0], s1['windup'][1], s1['hit_frame'], s1['weight_hits'], s1['settle_to']),
            'Drop (loops %d to %d, %.2f s a beat): haul %d to %d, let go %d, HIT %d. The weight travels %.1f m.' % (s2['loop'][0], s2['loop'][1], s2['beat_s'], s2['haul'][0], s2['haul'][1], s2['let_go'], s2['hit_frame'], s2['weight_travel_m']),
            'Charged drop: haul %d to %d, HELD %d to %d (the hold loops, so the game can stretch it), let go %d, HIT %d, stuck to %d. Charge %.1f s in the clip; the weight travels %.1f m and falls for %.2f s.' % (s3['haul'][0], s3['haul'][1], s3['hold'][0], s3['hold'][1], s3['let_go'], s3['hit_frame'], s3['stuck_to'], s3['charge_s'], s3['weight_travel_m'], s3['fall_s']),
            'After a charged drop the arm hauls the staff back up (%d to %d) and the drops go on. PULL-OUT (player beyond its keep range) %d to %d; the staff is free at %d.' % (s3['back_to_loop'][0], s3['back_to_loop'][1], K['recover'][0], K['recover'][1], K['recover_free_at']),
            'CHANGED SINCE v11: hoist cable added (Cable_Hoist_Run, Cable_Hoist_Drop_A, Cable_Hoist_Drop_B; +36 triangles). Normal drop drives the staff in 14 cm with a harder jolt. Pull-out starts slow and stops slow. New empty FX_Staff_Ground = where the staff meets the snow, for the ground effects. No frame number changed.',
            'Old clips reused: WindUp + SwingPlant (plant), HammerLoop (both drops), SwingPlant + WindUp backwards (pull-out). Old clips still sit on frames 0 to 570.'], 28)]
H = sum(p.height for p in parts) + 6 * len(parts); s = Image.new('RGB', (WID, H), BG); y = 0
for p in parts: s.paste(p, (0, y)); y += p.height + 6
s.save(OUT, quality=86); print('sheet', OUT, s.size)
