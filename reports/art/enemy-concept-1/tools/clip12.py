"""SHEPHERD-12: join the half-speed clip. Left: v03 (old speed). Right: v04 (about half speed). Both start together; the old one is done long before.
  python clip12.py <seq_v03_dir> <seq_v04_dir> <out.mp4>      (frame folders from look10.py mode seq; the mp4 goes OUTSIDE git)"""
import sys, os, glob, subprocess, tempfile
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F
A, B, OUT = sys.argv[1:4]; tmp = tempfile.mkdtemp()
def tag(im, t, x, y, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((x, y, x + w + 24, y + sz * 1.45), fill=col); d.text((x + 12, y + sz * 0.16), t, font=f, fill=(255, 255, 255))
fa, fb = sorted(glob.glob(os.path.join(A, '*.png'))), sorted(glob.glob(os.path.join(B, '*.png'))); assert len(fa) == len(fb) and fa, (len(fa), len(fb))
for n, (a, b) in enumerate(zip(fa, fb)):
    im = Image.new('RGB', (1280, 720)); im.paste(Image.open(a).convert('RGB'), (0, 0)); im.paste(Image.open(b).convert('RGB'), (640, 0)); ImageDraw.Draw(im).line((640, 0, 640, 720), fill=(30, 32, 36), width=4)
    tag(im, 'v03: OLD SPEED', 0, 0, (90, 95, 105)); tag(im, 'walk 0.51 m/s', 0, 44, (90, 95, 105), 24); tag(im, 'v04: ABOUT HALF SPEED', 642, 0, (190, 30, 30)); tag(im, 'walk 0.26 m/s', 642, 44, (190, 30, 30), 24)
    im.save(os.path.join(tmp, '%05d.png' % n))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', OUT], check=True)
print('clip', OUT, len(fa), 'frames', round(len(fa) / 24, 1), 's')
