"""SHEPHERD-25: join the v12 clip (animation only: longer stride, overlapping weight, rubber-band charge, two ways to show the charge).
  python clip25.py <frames_dir> <rig12 json> <out.mp4>      (the mp4 goes OUTSIDE git)
frames_dir/w: a0 a1 = v11b walk cycle 1 and 2, b0 b1 = v12 (look25.py WALK=, the machine really travels, a post every metre)
frames_dir/m: p_ = from the player, t_ = from its right side (look25.py, frames 402 to 1200)
frames_dir/c: a_ = charge shown by the SPINNING weight only, b_ = by the LIGHT in the weight only (look25.py CAM=charge, frames 826 to 1004)
Parts: 1 the two walks side by side, full speed (two cycles) then half speed (one step). 2 the whole act, full speed (spin and light both on). 3 plant, drop and charged drop at half speed. 4 the two charge variants side by side, full then half speed."""
import sys, os, json, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
D, J, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp(); J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; s1, s2, s3 = K['swings']; V = J['v12']['walk']
GREY, RED_, DK, BR, YEL, BLU, BG = (90, 95, 105), (190, 30, 30), (30, 32, 36), (120, 80, 60), (200, 150, 20), (40, 90, 170), (203, 207, 214)
def state(n, f):
    if n == 'WalkHeavy': return ('WALK', DK)
    if n == 'State1_PlantAttack': return ('WIND-UP: the staff goes over the top', GREY) if f < s1['strike'][0] - 24 else ('ATTACK 1: THE PLANT', RED_) if f <= s1['hit_frame'] else ('the weight runs down the staff', RED_) if f <= s1['weight_hits'] else ('planted', BR)
    if n == 'State2_DropLoop': return ('NORMAL DROP: hammer hauled up', GREY) if f < s2['let_go'] else ('NORMAL DROP: DROP', RED_) if f <= s2['hit_frame'] else ('settles', BR)
    if n == 'State2_ChargeHaul': return ('CHARGED DROP: pulled up against the load', GREY)
    if n == 'State2_ChargeHold': return ('CHARGED DROP: AT THE TOP, straining', YEL)
    if n == 'State2_ChargeDrop': return ('CHARGED DROP: THE BIG DROP', RED_) if f <= s3['hit_frame'] else ('STUCK: open to attack', BR)
    if n == 'State2_ChargeToLoop': return ('STUCK: open to attack', BR) if f < C[n][0] + 20 else ('hauls the staff back up; stays planted', GREY)
    return ('PULL-OUT: wrenched out', GREY) if f < K['recover_free_at'] else ('PULL-OUT: back to the carry', GREY)
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
def span(n, skip=0): a, b = C[n]; return [(n, f) for f in range(a + skip, b + 1)]
def whichclip(f): return [n for n, (a, b) in C.items() if a <= f <= b and n.startswith(('State', 'Pull', 'WalkHeavy'))][0]
frames = []
def put(im): im.save(os.path.join(tmp, '%05d.png' % len(frames))); frames.append(1)
# ---- part 1: the walks
W0 = C['WalkHeavy'][0]; STEP = (C['WalkHeavy'][1] - W0) // 2
def walk(cy, f, sp):
    im = Image.new('RGB', (1920, 720), BG)
    for row, (pre, lab, col) in enumerate((('a', 'v11b (before)', GREY), ('b', 'v12 (new)', BLU))):
        im.paste(Image.open(os.path.join(D, 'w', '%s%d_%04d.png' % (pre, cy, f))).convert('RGB').resize((1440, 360) if False else (1080, 360), Image.LANCZOS), (840, 360 * row)); tag(im, lab, 20, 360 * row + 60, col, 40)
        m, v = (V['v11b_step_m'], V['v11b_speed_m_s']) if pre == 'a' else (V['step_m'], V['speed_m_s'])
        d = ImageDraw.Draw(im); d.text((24, 360 * row + 140), '%.1f m a step' % m, font=F(54, True), fill=DK); d.text((24, 360 * row + 210), '%.2f m/s, same %.1f s a step' % (v, V['step_s']), font=F(34), fill=DK); d.text((24, 360 * row + 262), 'walked so far: %.1f m' % (v * ((f - W0) / 24.0 + cy * 7.0)), font=F(34), fill=DK)
    d.line((0, 360, 1920, 360), fill=DK, width=4); tag(im, 'THE WALK, from its right side. A post every metre (tall one every 5 m)', 0, 0, DK, 28); tag(im, sp, 0, 668, DK if sp[0] == 'F' else RED_, 26); put(im)
for cy in (0, 1):
    for f in range(W0, C['WalkHeavy'][1]): walk(cy, f, 'FULL SPEED')
for f in range(W0, W0 + STEP + 1):
    for _ in (0, 1): walk(0, f, 'HALF SPEED: one step')
n1 = len(frames)
# ---- part 2 and 3: the whole act
FULL = [span('WalkHeavy'), span('State1_PlantAttack')] + [span('State2_DropLoop', 1)] * 2 + [span('State2_ChargeHaul', 1), span('State2_ChargeHold', 1), span('State2_ChargeDrop', 1), span('State2_ChargeToLoop', 1), span('State2_DropLoop', 1), span('PullOut', 1), span('WalkHeavy', 1)[:STEP]]
HALF = [span('State1_PlantAttack')[96:], span('State2_DropLoop', 1), span('State2_ChargeHaul', 1), span('State2_ChargeHold', 1), span('State2_ChargeDrop', 1), span('State2_ChargeToLoop', 1)]
seq = [(a, b, 'FULL SPEED') for p in FULL for a, b in p]; seq += [seq[-1]] * 12; seq += [(a, b, 'HALF SPEED') for p in HALF for a, b in p for _ in (0, 1)]
ORDER = ['WalkHeavy', 'State1_PlantAttack', 'State2_DropLoop', 'State2_ChargeHaul', 'State2_ChargeHold', 'State2_ChargeDrop', 'State2_ChargeToLoop', 'PullOut']; BAR = []
for n in ORDER: BAR += [(f, state(n, f)[1]) for f in range(C[n][0], C[n][1] + 1)]
POS = {f: i for i, (f, c) in enumerate(BAR)}; NB = len(BAR)
for n, f, sp in seq:
    im = Image.new('RGB', (1920, 720)); im.paste(Image.open(os.path.join(D, 'm', 'p_%04d.png' % f)).convert('RGB'), (0, 0)); im.paste(Image.open(os.path.join(D, 'm', 't_%04d.png' % f)).convert('RGB'), (960, 0)); d = ImageDraw.Draw(im); d.line((960, 0, 960, 720), fill=DK, width=4)
    t, col = state(n, f); tag(im, t, 0, 0, col, 32); tag(im, '%s  frame %d' % (n, f), 0, 50, DK, 22); tag(im, 'FROM ITS RIGHT SIDE', 964, 0, DK, 24); tag(im, 'v12: spin and light both on', 0, 88, BLU, 24); tag(im, sp, 0, 640, DK if sp[0] == 'F' else RED_, 26)
    for g, (ff, c) in enumerate(BAR): d.rectangle((g * 1920 / NB, 696, (g + 1) * 1920 / NB, 719), fill=c)
    x = (POS[f] + 0.5) * 1920 / NB; d.rectangle((x - 3, 686, x + 3, 719), fill=(255, 255, 255)); put(im)
n2 = len(frames)
# ---- part 4: the two ways to show the charge
ca, cb = C['State2_ChargeHaul'][0], C['State2_ChargeDrop'][1]
for rep, sp in ((1, 'FULL SPEED'), (2, 'HALF SPEED')):
    for f in range(ca, cb + 1):
        im = Image.new('RGB', (1920, 720), BG)
        for i, (pre, lab) in enumerate((('a', 'A: the weight SPINS, faster and faster'), ('b', 'B: LIGHT inside the weight grows'))):
            im.paste(Image.open(os.path.join(D, 'c', '%s_%04d.png' % (pre, f))).convert('RGB'), (120 + 960 * i, 0)); tag(im, lab, 960 * i, 0, BLU, 32)
        t, col = state(whichclip(f), f); tag(im, t, 0, 52, col, 24); tag(im, sp, 0, 668, DK if rep == 1 else RED_, 26); ImageDraw.Draw(im).line((960, 0, 960, 720), fill=DK, width=4)
        for _ in range(rep): put(im)
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(frames), 'frames', round(len(frames) / 24, 1), 's; whole act starts', round(n1 / 24, 1), 's; charge variants start', round(n2 / 24, 1), 's')
