"""SHEPHERD-20: join the v10 GROUND STRIKES clip. Left: from behind the player (a 1.8 m figure stands 6 m in front of the Crane). Right: from its right side.
  python clip20.py <frames_dir> <rig10 json> <out.mp4>      (frames p_ = from the player, t_ = from the side; look20.py; the mp4 goes OUTSIDE git)
Part 1, FULL SPEED: call slam, three pulses, charged slam, rest, back to the pulse, one pulse, back to the carry. Part 2, HALF SPEED: call slam, one pulse, charged slam.
The dark ring on the snow is drawn by the render only. Bar at the bottom: grey = raise, red = drop, brown = stuck or settling, dark = rest."""
import sys, os, json, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
D, J, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp(); J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; K = J['combo']; OFF = K['combo_frame_of']; s1, s2, s3 = K['swings']
GREY, RED_, DK, BR = (90, 95, 105), (190, 30, 30), (30, 32, 36), (120, 80, 60)
def state(n, f):
    if n == 'Ground_CallWindUp': return ('STOPS AND BRACES', GREY) if f < C[n][0] + 14 else ('CALL: the hammer is hauled up', GREY) if f < s1['held_from'] else ('CALL: held', GREY)
    if n == 'Ground_CallStrike': return ('CALL SLAM', RED_) if f <= s1['hit_frame'] else ('STUCK IN THE GROUND: the rollers are called', BR)
    if n == 'Ground_PulseLoop': return ('PULSE: hauled up', GREY) if f < s2['strike'][0] else ('PULSE: drop', RED_) if f <= s2['hit_frame'] else ('PULSE: settles', BR)
    if n == 'Ground_ChargeWindUp': return ('CHARGE: wrenched out, hauled over the top', GREY) if f < s3['held_from'] else ('CHARGE: held at the top', GREY)
    if n == 'Ground_ChargeStrike': return ('CHARGED SLAM', RED_) if f <= s3['hit_frame'] else ('STUCK: the hammer has bitten in', BR)
    return dict(Ground_ChargeRest=('REST: open to attack', DK), Ground_ChargeToPulse=('wrenched out, set down again for the pulse', GREY), Ground_Recover=('PLAYER GONE: back to the carry', GREY))[n]
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
def span(n, skip=0): a, b = C[n]; return [(n, f) for f in range(a + skip, b + 1)]
FULL = [span('Ground_CallWindUp'), span('Ground_CallStrike', 1)] + [span('Ground_PulseLoop', 1)] * 3 + [span('Ground_ChargeWindUp', 1), span('Ground_ChargeStrike', 1), span('Ground_ChargeRest', 1), span('Ground_ChargeToPulse', 1), span('Ground_PulseLoop', 1), span('Ground_Recover', 1)]
HALF = [span('Ground_CallWindUp'), span('Ground_CallStrike', 1), span('Ground_PulseLoop', 1), span('Ground_ChargeWindUp', 1), span('Ground_ChargeStrike', 1), span('Ground_ChargeRest', 1)]
seq = [('Ground_CallWindUp', C['Ground_CallWindUp'][0], 'FULL SPEED')] * 18
for p in FULL: seq += [(a, b, 'FULL SPEED') for a, b in p]
seq += [seq[-1]] * 18; part2 = len(seq)
for p in HALF: seq += [(a, b, 'HALF SPEED') for a, b in p for _ in (0, 1)]
BAR = {}                                           # one colour per file frame, for the bar
for n in C:
    if n.startswith('Ground'):
        for f in range(C[n][0], C[n][1] + 1): BAR[f] = state(n, f)[1]
F0, F1 = C['Ground_CallWindUp'][0], C['Ground_Recover'][1]
for i, (n, f, sp) in enumerate(seq):
    im = Image.new('RGB', (1920, 720)); im.paste(Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB'), (0, 0)); im.paste(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB'), (960, 0)); d = ImageDraw.Draw(im); d.line((960, 0, 960, 720), fill=DK, width=4)
    t, col = state(n, f); tag(im, t, 0, 0, col, 32); tag(im, '%s  frame %d' % (n, f), 0, 50, DK, 22); tag(im, 'FROM ITS RIGHT SIDE', 964, 0, DK, 24); tag(im, sp, 0, 640, DK if sp[0] == 'F' else RED_, 26)
    for g in range(F0, F1 + 1): d.rectangle(((g - F0) * 1920 / (F1 - F0 + 1), 696, (g - F0 + 1) * 1920 / (F1 - F0 + 1), 719), fill=BAR[g])
    x = (f - F0 + 0.5) * 1920 / (F1 - F0 + 1); d.rectangle((x - 3, 686, x + 3, 719), fill=(255, 255, 255))
    im.save(os.path.join(tmp, '%05d.png' % i))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(seq), 'frames', round(len(seq) / 24, 1), 's; half speed starts at', round(part2 / 24, 1), 's')
