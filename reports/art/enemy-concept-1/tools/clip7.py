"""SHEPHERD-7: captions, mp4 (outside git) and 6-key-frame strips for the swing clips of cc7.py.
Run: python clip7.py <frames_root> <clip_dir>    frames_root holds A_anim_side, A_anim_tq, B_anim_side, B_anim_tq"""
import os, sys, glob, subprocess
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F, ROOT
SRC, DST = sys.argv[1], sys.argv[2]; FF = imageio_ffmpeg.get_ffmpeg_exe(); FPS = 24
PH = dict(A=[(0, 'WALK: the tower leans on its back'), (2.5, 'WIND-UP: it crouches, the tower tips back'), (3.4, 'THE SWING: one arm throws it over the top'), (4.72, 'HIT: the heavy head beats the ground'), (5.1, 'It lifts the head again, 1.2 s'), (6.2, 'DOWN'), (6.72, 'BLOW 1: a roller bursts out of flat snow'), (7.1, 'lift'), (8.72, 'BLOW 2: the next roller'), (9.1, 'lift'), (10.72, 'BLOW 3')],
          B=[(0, 'WALK: the staff drags behind'), (2.5, 'WIND-UP: it crouches and braces'), (3.4, 'THE TWIRL: the wrist spins the staff over the top'), (4.72, 'HIT: the foot of the staff stabs the ground'), (5.3, 'the weight drops'), (5.8, 'BLOW 1: a roller bursts out of flat snow'), (6.1, 'the weight is hauled up, 1.2 s'), (7.3, 'drop'), (7.8, 'BLOW 2: the next roller'), (8.1, 'haul'), (9.3, 'drop'), (9.8, 'BLOW 3')])
KEYS = dict(A=[(1.2, 'WALK'), (3.35, 'WIND-UP'), (4.2, 'OVER THE TOP'), (4.75, 'HIT'), (6.1, 'HEAD LIFTED'), (6.95, 'BLOW: roller bursts out')], B=[(1.2, 'WALK'), (3.35, 'WIND-UP'), (4.15, 'TWIRL'), (4.75, 'STAB'), (5.3, 'WEIGHT AT THE TOP'), (6.05, 'BLOW: roller bursts out')])
NAME = dict(A='A OX: the head beats the ground', B='B CRANE: twirl, stab, weight drops')
for v in 'AB':
    for view, vn in (('anim_side', 'side'), ('anim_tq', 'threequarter')):
        fs = sorted(glob.glob(os.path.join(SRC, '%s_%s' % (v, view), 'f*.png')))
        if not fs: print('no frames', v, view); continue
        cap = os.path.join(SRC, '%s_%s_cap' % (v, view)); os.makedirs(cap, exist_ok=True)
        for i, f in enumerate(fs):
            t = i / FPS; im = Image.open(f).convert('RGB'); out = Image.new('RGB', (1280, 800), (22, 23, 26)); out.paste(im, (0, 80)); d = ImageDraw.Draw(out)
            txt = [x for tt, x in PH[v] if t >= tt][-1]; d.text((20, 18), txt, font=F(38, True), fill=(250, 170, 90)); d.text((1130, 24), '%4.1f s' % t, font=F(30, True), fill=(200, 200, 200)); out.save(os.path.join(cap, 'f%04d.png' % i))
        mp4 = os.path.join(DST, 'cross_carrier_onearm_%s_%s.mp4' % (v, vn))
        subprocess.run([FF, '-y', '-loglevel', 'error', '-framerate', str(FPS), '-i', os.path.join(cap, 'f%04d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '18', mp4], check=True)
        strip = Image.new('RGB', (1280 * 2, 100 + 720 * 3), (22, 23, 26)); d = ImageDraw.Draw(strip)
        d.text((24, 22), 'SHEPHERD-7 KEY FRAMES: %s, %s view  (my own block animation, no AI)' % (NAME[v], vn), font=F(46, True), fill=(250, 170, 90))
        for k, (t, lab) in enumerate(KEYS[v]):
            im = Image.open(fs[min(len(fs) - 1, int(t * FPS))]).convert('RGB'); x, y = (k % 2) * 1280, 100 + (k // 2) * 720; strip.paste(im, (x, y))
            tw = d.textlength('%.1f s  %s' % (t, lab), font=F(40, True)); d.rectangle((x, y, x + tw + 40, y + 62), fill=(22, 23, 26)); d.text((x + 20, y + 8), '%.1f s  %s' % (t, lab), font=F(40, True), fill=(255, 255, 255))
        for pth in (os.path.join(DST, 'cross_carrier_onearm_%s_%s_keyframes.jpg' % (v, vn)), os.path.join(ROOT, 'SHEPHERD7_%s_%s_keyframes.jpg' % (v, vn))): strip.save(pth, quality=88)
        print('wrote', mp4, len(fs), 'frames')
