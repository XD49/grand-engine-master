"""SHEPHERD-27: join the v13c lamp clip.   python clip27.py <frames dir (c_0402.png ..)> <out.mp4>      (the mp4 goes OUTSIDE git)
Part 1 the whole act at full speed. Part 2 walk to plant at half speed. Part 3 drop hit and charged drop at half speed."""
import sys, os, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
import imageio_ffmpeg
D, OUT = sys.argv[1:3]; tmp = tempfile.mkdtemp(); F = lambda s: ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf', s); n = 0
CL = [(402, 570, 'WALK'), (571, 760, 'PLANT'), (761, 825, 'DROP LOOP'), (826, 904, 'CHARGE HAUL'), (905, 935, 'CHARGE HOLD'), (936, 1004, 'CHARGED DROP'), (1005, 1049, 'BACK TO LOOP'), (1050, 1200, 'PULL-OUT')]
def put(f, title, rep):
    global n
    im = Image.open(os.path.join(D, 'c_%04d.png' % f)).convert('RGB'); d = ImageDraw.Draw(im); d.rectangle((0, 0, im.width, 44), fill=(28, 30, 34)); d.text((10, 7), title, font=F(26), fill=(255, 255, 255))
    lab = [c[2] for c in CL if c[0] <= f <= c[1]][0]; d.text((10, im.height - 40), '%s   frame %d' % (lab, f), font=F(24), fill=(28, 30, 34))
    for k in range(rep): im.save(os.path.join(tmp, '%05d.png' % n)); n += 1
for f in range(402, 1201): put(f, 'v13c LAMP: simulated swing, full speed', 1)
for f in range(630, 761): put(f, 'WALK TO PLANT, half speed', 2)
for a, b in ((785, 825), (936, 1004)):
    for f in range(a, b + 1): put(f, 'THE HITS, half speed', 2)
subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', OUT], check=True); print('clip', OUT, n, 'frames', round(n / 24, 1), 's')
