"""SHEPHERD-23: join the v11 HAMMER clip. Left: from behind the player (a 1.8 m figure stands 6 m in front of the Crane). Right: from its right side.
  python clip23.py <frames_dir> <rig11 json> <out.mp4>      (frames p_ = from the player, t_ = from the side; look20.py; the mp4 goes OUTSIDE git)
Part 1, FULL SPEED: STATE 1 heavy walk and the plant attack; STATE 2 two normal drops, charged drop, stuck, staff hauled back up, a normal drop; then the PULL-OUT (player far away), the walk and the plant again, to show the chain closes. Part 2, HALF SPEED: plant, one drop, charged drop.
The dark ring on the snow is drawn by the render only. Bar: dark = walk, grey = wind-up or haul, yellow = held, red = falling, brown = settling or stuck."""
import sys, os, json, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
D, J, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp(); J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; s1, s2, s3 = K['swings']
GREY, RED_, DK, BR, YEL = (90, 95, 105), (190, 30, 30), (30, 32, 36), (120, 80, 60), (200, 150, 20)
def state(n, f):
    if n == 'WalkHeavy': return ('WALK', DK)
    if n == 'State1_PlantAttack': return ('WIND-UP: the staff goes over the top', GREY) if f < s1['strike'][0] - 24 else ('ATTACK 1: THE PLANT', RED_) if f <= s1['hit_frame'] else ('the weight runs down the staff', RED_) if f <= s1['weight_hits'] else ('planted', BR)
    if n == 'State2_DropLoop': return ('NORMAL DROP: hammer hauled up', GREY) if f < s2['let_go'] else ('NORMAL DROP: DROP', RED_) if f <= s2['hit_frame'] else ('settles', BR)
    if n == 'State2_ChargeHaul': return ('CHARGED DROP: hauled to the TOP', GREY)
    if n == 'State2_ChargeHold': return ('CHARGED DROP: CHARGE HELD', YEL)
    if n == 'State2_ChargeDrop': return ('CHARGED DROP: THE BIG DROP', RED_) if f <= s3['hit_frame'] else ('STUCK: open to attack', BR)
    if n == 'State2_ChargeToLoop': return ('STUCK: open to attack', BR) if f < C[n][0] + 20 else ('hauls the staff back up; stays planted', GREY)
    return ('PULL-OUT: wrenched out', GREY) if f < K['recover_free_at'] else ('PULL-OUT: back to the carry', GREY)
def form(n): return ('STATE 1: WALKING FORM', (40, 90, 170)) if n in ('WalkHeavy', 'State1_PlantAttack') else ('BACK TO STATE 1: the player is far', DK) if n == 'PullOut' else ('STATE 2: WAKING FORM', (150, 60, 150))
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
def span(n, skip=0): a, b = C[n]; return [(n, f) for f in range(a + skip, b + 1)]
FULL = [span('WalkHeavy'), span('State1_PlantAttack')] + [span('State2_DropLoop', 1)] * 2 + [span('State2_ChargeHaul', 1), span('State2_ChargeHold', 1), span('State2_ChargeDrop', 1), span('State2_ChargeToLoop', 1), span('State2_DropLoop', 1), span('PullOut', 1), span('WalkHeavy', 1), span('State1_PlantAttack', 1)]
HALF = [span('State1_PlantAttack')[96:], span('State2_DropLoop', 1), span('State2_ChargeHaul', 1), span('State2_ChargeHold', 1), span('State2_ChargeDrop', 1), span('State2_ChargeToLoop', 1)]
seq = []
for p in FULL: seq += [(a, b, 'FULL SPEED') for a, b in p]
seq += [seq[-1]] * 18; part2 = len(seq)
for p in HALF: seq += [(a, b, 'HALF SPEED') for a, b in p for _ in (0, 1)]
ORDER = ['WalkHeavy', 'State1_PlantAttack', 'State2_DropLoop', 'State2_ChargeHaul', 'State2_ChargeHold', 'State2_ChargeDrop', 'State2_ChargeToLoop', 'PullOut']; BAR = []
for n in ORDER: BAR += [(f, state(n, f)[1]) for f in range(C[n][0], C[n][1] + 1)]
POS = {f: i for i, (f, c) in enumerate(BAR)}; NB = len(BAR)
for i, (n, f, sp) in enumerate(seq):
    im = Image.new('RGB', (1920, 720)); im.paste(Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB'), (0, 0)); im.paste(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB'), (960, 0)); d = ImageDraw.Draw(im); d.line((960, 0, 960, 720), fill=DK, width=4)
    t, col = state(n, f); tag(im, t, 0, 0, col, 32); tag(im, '%s  frame %d' % (n, f), 0, 50, DK, 22); tag(im, 'FROM ITS RIGHT SIDE', 964, 0, DK, 24); ft, fc = form(n); tag(im, ft, 0, 88, fc, 26); tag(im, sp, 0, 640, DK if sp[0] == 'F' else RED_, 26)
    for g, (ff, c) in enumerate(BAR): d.rectangle((g * 1920 / NB, 696, (g + 1) * 1920 / NB, 719), fill=c)
    x = (POS[f] + 0.5) * 1920 / NB; d.rectangle((x - 3, 686, x + 3, 719), fill=(255, 255, 255))
    im.save(os.path.join(tmp, '%05d.png' % i))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(seq), 'frames', round(len(seq) / 24, 1), 's; half speed starts at', round(part2 / 24, 1), 's')
