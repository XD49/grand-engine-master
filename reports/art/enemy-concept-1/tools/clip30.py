"""SHEPHERD-30: join the neck clips.   python clip30.py <frames dir (c_0402.png ..)> <out dir>      (the mp4s go OUTSIDE git)
  shepherd30_neck_act.mp4    the whole act 402-1200: hang, swing up, fight, pull-out
  shepherd30_neck_clips.mp4  the four neck-only clips, each named; the idle twice"""
import sys, os, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
import imageio_ffmpeg
D, OUT = sys.argv[1:3]; F = lambda s: ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf', s)
CL = [(402, 570, 'WALK: lamp hangs and swings'), (571, 660, 'PLANT: eye wakes, neck swings up'), (661, 760, 'PLANT'), (761, 825, 'DROP LOOP'), (826, 904, 'CHARGE HAUL: cranes up'), (905, 935, 'CHARGE HOLD'), (936, 1004, 'CHARGED DROP'), (1005, 1049, 'BACK TO LOOP'), (1050, 1200, 'PULL-OUT: back to the hang'),
      (1201, 1309, 'Neck_SwingUp'), (1310, 1509, 'Neck_WatchIdle: eye first, neck follows'), (1510, 1709, 'Neck_LookDown: player 3 m away'), (1710, 1840, 'Neck_PullOut')]
def make(name, title, seq):
    tmp = tempfile.mkdtemp(); n = 0
    for f in seq:
        im = Image.open(os.path.join(D, 'c_%04d.png' % f)).convert('RGB'); d = ImageDraw.Draw(im); d.rectangle((0, 0, im.width, 40), fill=(28, 30, 34)); d.text((10, 7), title, font=F(22), fill=(255, 255, 255))
        d.text((10, im.height - 36), '%s   frame %d' % ([c[2] for c in CL if c[0] <= f <= c[1]][0], f), font=F(22), fill=(28, 30, 34)); im.save(os.path.join(tmp, '%05d.png' % n)); n += 1
    o = os.path.join(OUT, name); subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', '24', '-i', os.path.join(tmp, '%05d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', o], check=True); print('clip', o, n, 'frames', round(n / 24, 1), 's')
make('shepherd30_neck_act.mp4', 'v14: LAMP NECK on the LEFT shoulder, the whole act', list(range(402, 1201)))
make('shepherd30_neck_clips.mp4', 'v14: the four neck-only clips (body held still)', list(range(1210, 1301)) + [1300] * 12 + list(range(1310, 1502)) * 2 + [1501] * 12 + list(range(1510, 1701)) + [1700] * 12 + list(range(1710, 1841)) + [1840] * 24)
