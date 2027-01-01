"""SHEPHERD-16: join the three-rhythm combo clip. Left: from behind the player (a 1.8 m figure stands 5 m in front of the Crane). Right: from above.
  python clip16.py <frames_dir> <rig8 json> <out.mp4>      (frames p_ = A mecha, k_ = B knight, t_ = from above; look10.py mode combo; the mp4 goes OUTSIDE git)
Part 1, FULL SPEED, A mecha: the combo, the rest, round again, the rest, the recovery. Part 2, HALF SPEED, B knight: one round.
The bar at the bottom is the beat: grey = wind-up, red = strike, dark = rest."""
import sys, os, json, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
D, J, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp(); J = json.load(open(J)); C = {c['name']: (c['first'], c['last']) for c in J['clips']}; OFF = J['combo']['combo_frame_of']
GREY, RED_, DK = (90, 95, 105), (190, 30, 30), (30, 32, 36)
LAB = dict(Combo1_WindUp='WIND-UP 1 (1.5 s): staff end in the snow, on its right', Combo1_Strike='SWEEP 1: flat, along the ground', Combo2_WindUp='WIND-UP 2 (0.9 s, quick): staff end HIGH on its left', Combo2_Strike='SWEEP 2: back-hand, coming down',
           Combo3_WindUp='WIND-UP 3 (2.2 s): staff UPRIGHT, then HELD', Combo3_Strike='SLAM', Combo_Rest='REST (1.5 s): open to attack', Combo_Recover='PLAYER GONE: back to the carry', Combo1_WindUpAgain='PLAYER STILL IN RANGE: round again (1.5 s)')
ST = ('Combo1_Strike', 'Combo2_Strike', 'Combo3_Strike'); ROUND = ('Combo1_WindUp', 'Combo1_Strike', 'Combo2_WindUp', 'Combo2_Strike', 'Combo3_WindUp', 'Combo3_Strike', 'Combo_Rest')
BEAT = [(0, 36, GREY), (36, 41, RED_), (41, 70, GREY), (70, 75, RED_), (75, 135, GREY), (135, 140, RED_), (140, 152, GREY), (152, 188, DK)]
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
def span(n): a, b = C[n]; return [(n, f) for f in range(a, b + 1)]
seq = [('Combo1_WindUp', C['Combo1_WindUp'][0], 'p')] * 24
for n in ROUND + ('Combo1_WindUpAgain',) + ROUND[1:] + ('Combo_Recover',): seq += [(a, b, 'p') for a, b in span(n)]
seq += [('Combo_Recover', C['Combo_Recover'][1], 'p')] * 12; part2 = len(seq)
for n in ROUND: seq += [(a, b, 'k') for a, b in span(n) for _ in (0, 1)]
for i, (n, f, who) in enumerate(seq):
    im = Image.new('RGB', (1920, 720)); im.paste(Image.open(os.path.join(D, '%s_%04d.png' % (who, f))).convert('RGB'), (0, 0)); im.paste(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB'), (1280, 0)); d = ImageDraw.Draw(im); d.line((1280, 0, 1280, 720), fill=DK, width=4)
    k = f - C[n][0]; fast = n in ST and k <= 5
    tag(im, LAB[n] + (' (5 frames)' if fast else ''), 0, 0, RED_ if n in ST and k <= 9 else GREY, 32); tag(im, '%s  frame %d' % (n, f), 0, 50, DK, 22); tag(im, 'FROM ABOVE', 1284, 0, DK, 24)
    tag(im, 'FULL SPEED  A mecha' if who == 'p' else 'HALF SPEED  B knight', 0, 640, DK if who == 'p' else RED_, 26)
    for a, b, col in BEAT: d.rectangle((a * 1280 / 188.0, 692, b * 1280 / 188.0 - 1, 719), fill=col)
    if n in OFF and n != 'Combo_Recover': x = (f - OFF[n]) * 1280 / 188.0; d.rectangle((x - 3, 684, x + 3, 719), fill=(255, 255, 255))
    im.save(os.path.join(tmp, '%05d.png' % i))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(seq), 'frames', round(len(seq) / 24, 1), 's; half speed starts at', round(part2 / 24, 1), 's')
