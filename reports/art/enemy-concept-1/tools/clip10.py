"""SHEPHERD-10: join the Crane clip. Part 1: v01 Walk above v02 WalkHeavy, each at its own speed. Part 2: v02 heavy walk, wind-up, swing, plant, hammer.
  python clip10.py <cmp_v01_dir> <cmp_v02_dir> <clip_dir> <out.mp4>      (frame folders from look10.py cmp / clip; the mp4 goes OUTSIDE git)"""
import sys, os, glob, subprocess, tempfile
import sys as _s; VER = _s.argv[5] if len(_s.argv) > 5 else 'v02'
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
A, B, C, OUT = sys.argv[1:5]; tmp = tempfile.mkdtemp(); n = 0
def tag(im, t, y, col=(30, 32, 36)):
    d = ImageDraw.Draw(im); f = F(34, True); w = d.textlength(t, font=f); d.rectangle((0, y, w + 28, y + 50), fill=col); d.text((14, y + 5), t, font=f, fill=(255, 255, 255))
fa, fb = sorted(glob.glob(os.path.join(A, '*.png'))), sorted(glob.glob(os.path.join(B, '*.png'))); assert len(fa) == len(fb) and fa
for a, b in zip(fa, fb):
    im = Image.new('RGB', (1280, 720)); im.paste(Image.open(a).convert('RGB'), (0, 0)); im.paste(Image.open(b).convert('RGB'), (0, 360)); ImageDraw.Draw(im).line((0, 360, 1280, 360), fill=(30, 32, 36), width=4)
    tag(im, 'v01 BLOCK: OLD WALK  0.75 m/s', 0, (90, 95, 105)); tag(im, VER + ': HEAVY WALK  0.51 m/s', 364, (190, 30, 30)); im.save(os.path.join(tmp, '%05d.png' % n)); n += 1
for c in sorted(glob.glob(os.path.join(C, '*.png'))):
    im = Image.open(c).convert('RGB'); tag(im, VER + ': HEAVY WALK, SWING, PLANT, HAMMER', 0, (190, 30, 30)); im.save(os.path.join(tmp, '%05d.png' % n)); n += 1
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, n, 'frames', round(n / 24, 1), 's')
