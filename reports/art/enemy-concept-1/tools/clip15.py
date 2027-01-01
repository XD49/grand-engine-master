"""SHEPHERD-15: join the three-swing combo clip. Left: seen from behind the player (a 1.8 m figure stands 6 m in front of the Crane). Right: from above.
  python clip15.py <frames_dir> <rig7 json> <out.mp4>      (frames p_####.png and t_####.png from look10.py mode combo; the mp4 goes OUTSIDE git)
Part 1: the whole combo and the recovery. Part 2: the player stayed in range, so after the slam it goes straight round again (Combo1_WindUpAgain)."""
import sys, os, json, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
D, J, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp(); C = {c['name']: (c['first'], c['last']) for c in json.load(open(J))['clips']}
GREY, RED_, DK = (90, 95, 105), (190, 30, 30), (30, 32, 36)
LAB = dict(Combo1_WindUp='WIND-UP 1: staff laid out LOW on its right', Combo1_Strike='SWEEP 1: right to left', Combo2_WindUp='WIND-UP 2: staff end lifted HIGH on its left', Combo2_Strike='SWEEP 2: left to right',
           Combo3_WindUp='WIND-UP 3: staff UPRIGHT overhead', Combo3_Strike='SLAM', Combo_Recover='RECOVERY: slow, open to attack', Combo1_WindUpAgain='PLAYER STILL IN RANGE: round again, no recovery')
NSTRIKE = dict(Combo1_Strike=6, Combo2_Strike=6, Combo3_Strike=5)
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
def span(n): a, b = C[n]; return [(n, f) for f in range(a, b + 1)]
seq = [('Combo1_WindUp', C['Combo1_WindUp'][0])] * 24
for n in ('Combo1_WindUp', 'Combo1_Strike', 'Combo2_WindUp', 'Combo2_Strike', 'Combo3_WindUp', 'Combo3_Strike', 'Combo_Recover'): seq += span(n)
seq += [('Combo_Recover', C['Combo_Recover'][1])] * 24
part2 = len(seq)
for n in ('Combo3_WindUp', 'Combo3_Strike', 'Combo1_WindUpAgain', 'Combo1_Strike', 'Combo2_WindUp', 'Combo2_Strike'): seq += span(n)
for i, (n, f) in enumerate(seq):
    im = Image.new('RGB', (1920, 720)); im.paste(Image.open(os.path.join(D, 'p_%04d.png' % f)).convert('RGB'), (0, 0)); im.paste(Image.open(os.path.join(D, 't_%04d.png' % f)).convert('RGB'), (1280, 0)); ImageDraw.Draw(im).line((1280, 0, 1280, 720), fill=DK, width=4)
    k = f - C[n][0]; fast = n in NSTRIKE and k <= NSTRIKE[n]; lab = LAB[n] + ('' if not n in NSTRIKE else ' (%d frames)' % NSTRIKE[n] if fast else ': follow-through')
    tag(im, lab, 0, 0, RED_ if fast or (n in NSTRIKE and k <= NSTRIKE[n] + 6) else GREY, 34); tag(im, '%s  frame %d' % (n, f), 0, 52, DK, 22); tag(im, 'FROM ABOVE', 1284, 0, DK, 24)
    if i >= part2: tag(im, 'PART 2: the player did not leave', 0, 672, RED_, 28)
    im.save(os.path.join(tmp, '%05d.png' % i))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(seq), 'frames', round(len(seq) / 24, 1), 's; part 2 starts at', round(part2 / 24, 1), 's')
