"""SHEPHERD-5: captions the rendered frames, writes the mp4 clips OUTSIDE git, and builds the key-frame strips.
Run: python clip5.py <frames_root> <clip_dir>      (frames_root holds r_anim_side, r_anim_tq, r_ids_anim)"""
import os, sys, glob, subprocess
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F, ROOT
SRC, DST = sys.argv[1], sys.argv[2]; os.makedirs(DST, exist_ok=True); FPS = 24
PH = [(0.0, 'WALK: two steps. The rail foot drags and cuts the groove. The hammer rides low on its back.'),
      (3.0, 'STOP AND BRACE: the rear sled steps back, the knees settle.'),
      (3.7, 'RAIL SLIDES UP through the sleeve on its back. The foot leaves the snow.'),
      (4.6, 'PISTON PULLS THE CRANK: the sleeve turns, the rail swings upright. The heavy foot passes between the legs.'),
      (6.6, 'RAIL DROPS through the sleeve. The spike bites the ground.'),
      (7.1, 'HOIST: the winch at the top pulls the hammer up. 1.2 s.'),
      (8.3, 'DROP.'), (8.7, 'BLOW 1: the ground thumps. One shell in the snow lights and rolls out.'),
      (9.1, 'HOIST again. 1.2 s.'), (10.3, 'DROP.'), (10.7, 'BLOW 2, two seconds after the first. The next shell wakes.')]
def cap(t): return [c for a, c in PH if t >= a][-1]
KEYS = [(1.2, 'WALK, rail dragging'), (4.5, 'RAIL SLID UP, foot free'), (5.7, 'PISTON TIPS IT UPRIGHT'), (7.0, 'SPIKE IN THE GROUND'), (8.3, 'HAMMER AT THE TOP'), (9.3, 'BLOW: shell lit, rolling out')]
def run(name, out, label):
    fs = sorted(glob.glob(os.path.join(SRC, name, 'f*.png'))); tmp = os.path.join(SRC, name + '_cap'); os.makedirs(tmp, exist_ok=True)
    for i, f in enumerate(fs):
        t = i / FPS; im = Image.open(f).convert('RGB'); c = Image.new('RGB', (1280, 800), (24, 25, 28)); c.paste(im, (0, 0)); d = ImageDraw.Draw(c)
        d.text((24, 734), cap(t), font=F(28, True), fill=(245, 245, 240)); d.text((24, 12), '%s   %4.1f s' % (label, t), font=F(24, True), fill=(60, 62, 66))
        c.save(os.path.join(tmp, 'f%04d.png' % i))
    mp4 = os.path.join(DST, out + '.mp4')
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-framerate', str(FPS), '-i', os.path.join(tmp, 'f%04d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '18', mp4], check=True)
    cells = []
    for t, lab in KEYS:
        im = Image.open(os.path.join(tmp, 'f%04d.png' % int(t * FPS))).crop((0, 0, 1280, 720)).resize((960, 540), Image.LANCZOS); d = ImageDraw.Draw(im)
        tx = '%.1f s  %s' % (t, lab); d.rectangle((0, 0, d.textlength(tx, font=F(30, True)) + 30, 48), fill=(24, 25, 28)); d.text((14, 6), tx, font=F(30, True), fill=(245, 245, 240)); cells.append(im)
    st = Image.new('RGB', (1920, 540 * 3 + 90), (24, 25, 28)); d = ImageDraw.Draw(st); d.text((24, 20), 'SHEPHERD-5 KEY FRAMES: ' + label + '  (my own block animation, no AI)', font=F(40, True), fill=(255, 170, 90))
    for i, im in enumerate(cells): st.paste(im, ((i % 2) * 960, 90 + (i // 2) * 540))
    for p in (os.path.join(DST, out + '_keyframes.jpg'), os.path.join(ROOT, 'SHEPHERD5_' + out.split('carrier_')[1] + '_keyframes.jpg')): st.save(p, quality=90)
    print('wrote', mp4, len(fs), 'frames')
run('r_anim_side', 'cross_carrier_side', 'SIDE VIEW, our fog, 11 m'); run('r_anim_tq', 'cross_carrier_threequarter', 'THREE-QUARTER VIEW, our fog, 11 m'); run('r_ids_anim', 'cross_carrier_mechanism_flat', 'MECHANISM, flat side view (orange = the parts that raise the rail)')
