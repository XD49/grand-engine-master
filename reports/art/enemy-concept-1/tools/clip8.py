"""SHEPHERD-8: captions, mp4 (outside git) and 6-key-frame strips for the CRANE clips (variant B, heavy walk, heavier drop) of cc7.py.
Run: python clip8.py <frames_root> <clip_dir>    frames_root holds side/ and tq/"""
import os, sys, glob, subprocess
from PIL import Image, ImageDraw
import imageio_ffmpeg
from sheets import F, ROOT
SRC, DST = sys.argv[1], sys.argv[2]; FF = imageio_ffmpeg.get_ffmpeg_exe(); FPS = 24
PH = [(0, 'WALK: slow planted steps, the body sinks on each, the staff drags'), (5.2, 'WIND-UP: it sinks, pulls back, braces'), (6.9, 'THE TWIRL: the heavy staff lags, then whips over the top'), (8.12, 'STAB: the foot of the staff goes into the ground'), (8.85, 'the weight drops'), (9.35, 'BLOW 1: a roller bursts out of flat snow'), (9.75, 'the weight is hauled up, 1.2 s'), (10.95, 'drop'), (11.43, 'BLOW 2: the staff goes deeper, the next roller'), (11.85, 'haul'), (13.05, 'drop'), (13.51, 'BLOW 3')]
KEYS = [(1.75, 'STEP: the body sinks'), (6.8, 'WIND-UP'), (7.8, 'TWIRL'), (8.2, 'STAB'), (8.85, 'WEIGHT AT THE TOP'), (9.55, 'BLOW: roller bursts out')]
for view, vn in (('side', 'side'), ('tq', 'threequarter')):
    fs = sorted(glob.glob(os.path.join(SRC, view, 'f*.png')))
    if not fs: print('no frames', view); continue
    cap = os.path.join(SRC, view + '_cap'); os.makedirs(cap, exist_ok=True)
    for i, f in enumerate(fs):
        t = i / FPS; im = Image.open(f).convert('RGB'); out = Image.new('RGB', (1280, 800), (22, 23, 26)); out.paste(im, (0, 80)); d = ImageDraw.Draw(out)
        txt = [x for tt, x in PH if t >= tt][-1]; d.text((20, 18), txt, font=F(38, True), fill=(250, 170, 90)); d.text((1130, 24), '%4.1f s' % t, font=F(30, True), fill=(200, 200, 200)); out.save(os.path.join(cap, 'f%04d.png' % i))
    mp4 = os.path.join(DST, 'cross_carrier_crane_heavy_%s.mp4' % vn)
    subprocess.run([FF, '-y', '-loglevel', 'error', '-framerate', str(FPS), '-i', os.path.join(cap, 'f%04d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '18', mp4], check=True)
    strip = Image.new('RGB', (1280 * 2, 100 + 720 * 3), (22, 23, 26)); d = ImageDraw.Draw(strip)
    d.text((24, 22), 'SHEPHERD-8 KEY FRAMES: the CRANE, heavy walk and heavier drop, %s view  (my own block animation, no AI)' % vn, font=F(40, True), fill=(250, 170, 90))
    for k, (t, lab) in enumerate(KEYS):
        im = Image.open(fs[min(len(fs) - 1, int(t * FPS))]).convert('RGB'); x, y = (k % 2) * 1280, 100 + (k // 2) * 720; strip.paste(im, (x, y))
        tw = d.textlength('%.1f s  %s' % (t, lab), font=F(40, True)); d.rectangle((x, y, x + tw + 40, y + 62), fill=(22, 23, 26)); d.text((x + 20, y + 8), '%.1f s  %s' % (t, lab), font=F(40, True), fill=(255, 255, 255))
    for pth in (os.path.join(DST, 'cross_carrier_crane_heavy_%s_keyframes.jpg' % vn), os.path.join(ROOT, 'SHEPHERD8_crane_heavy_%s_keyframes.jpg' % vn)): strip.save(pth, quality=88)
    print('wrote', mp4, len(fs), 'frames')
