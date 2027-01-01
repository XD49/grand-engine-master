"""SHEPHERD-18: join the v09 WEIGHT combo clip (A mecha only). Left: from behind the player (a 1.8 m figure stands 5 m in front of the Crane). Right: from above.
  python clip18.py <frames_dir> <rig9 json> <out.mp4>      (frames p_ = from the player, t_ = from above; look10.py mode combo; the mp4 goes OUTSIDE git)
Part 1, FULL SPEED: one round, then the recovery. Part 2, HALF SPEED: one round. Part 3, FULL SPEED: the rest into the next round.
The bar at the bottom is the beat: grey = wind-up, red = strike, brown = follow-through or stuck, dark = rest."""
import sys, os, json, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
D, J, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp(); J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; OFF = K['combo_frame_of']; s1, s2, s3 = K['swings']
GREY, RED_, DK, BR = (90, 95, 105), (190, 30, 30), (30, 32, 36), (120, 80, 60); TOT = 382.0
LAB = dict(Combo1_WindUp='WIND-UP 1: brace step, over the top, staff lands on its right', Combo1_Strike='SWEEP 1: flat, along the ground', Combo2_WindUp='WIND-UP 2: the first swing carries the staff up on its left', Combo2_Strike='SWEEP 2: the rebound, coming down',
           Combo3_WindUp='WIND-UP 3: hauled upright, then HELD', Combo3_Strike='SLAM', Combo_Rest='REST: open to attack', Combo_Recover='PLAYER GONE: wrenched free, back to the carry', Combo1_WindUpAgain='PLAYER STILL IN RANGE: round again')
ROUND = ('Combo1_WindUp', 'Combo1_Strike', 'Combo2_WindUp', 'Combo2_Strike', 'Combo3_WindUp', 'Combo3_Strike', 'Combo_Rest')
BEAT = [(0, 76, GREY), (76, 94, RED_), (94, 114, BR), (114, 146, GREY), (146, 164, RED_), (164, 184, BR), (184, 294, GREY), (294, 306, RED_), (306, 346, BR), (346, 382, DK)]
def state(n, f):
    k = f - OFF[n] if n in OFF else None
    if n == 'Combo1_Strike': return ('SWEEP 1', RED_) if k <= 94 else ('FOLLOW-THROUGH: the mass drags the body round, a foot catches it', BR)
    if n == 'Combo2_Strike': return ('SWEEP 2: the rebound', RED_) if k <= 164 else ('FOLLOW-THROUGH: catching step', BR)
    if n == 'Combo3_Strike': return ('SLAM', RED_) if k <= 309 else ('STUCK: the staff has bitten in', BR)
    return (LAB[n], GREY if n != 'Combo_Rest' else DK)
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
def span(n): a, b = C[n]; return [(n, f) for f in range(a, b + 1)]
seq = [('Combo1_WindUp', C['Combo1_WindUp'][0], 'FULL SPEED')] * 24
for n in ROUND + ('Combo_Recover',): seq += [(a, b, 'FULL SPEED') for a, b in span(n)]
seq += [('Combo_Recover', C['Combo_Recover'][1], 'FULL SPEED')] * 12; part2 = len(seq)
for n in ROUND: seq += [(a, b, 'HALF SPEED') for a, b in span(n) for _ in (0, 1)]
part3 = len(seq)
for n in ('Combo_Rest', 'Combo1_WindUpAgain', 'Combo1_Strike'): seq += [(a, b, 'FULL SPEED') for a, b in span(n)]
for i, (n, f, sp) in enumerate(seq):
    im = Image.new('RGB', (1920, 720)); im.paste(Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB'), (0, 0)); im.paste(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB'), (1280, 0)); d = ImageDraw.Draw(im); d.line((1280, 0, 1280, 720), fill=DK, width=4)
    t, col = state(n, f); tag(im, t, 0, 0, col, 32); tag(im, '%s  frame %d' % (n, f), 0, 50, DK, 22); tag(im, 'FROM ABOVE', 1284, 0, DK, 24); tag(im, sp, 0, 640, DK if sp[0] == 'F' else RED_, 26)
    for a, b, c_ in BEAT: d.rectangle((a * 1280 / TOT, 692, b * 1280 / TOT - 1, 719), fill=c_)
    if n in OFF and n != 'Combo_Recover': x = (f - OFF[n]) * 1280 / TOT; d.rectangle((x - 3, 684, x + 3, 719), fill=(255, 255, 255))
    im.save(os.path.join(tmp, '%05d.png' % i))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(seq), 'frames', round(len(seq) / 24, 1), 's; half speed starts at', round(part2 / 24, 1), 's; round again at', round(part3 / 24, 1), 's')
