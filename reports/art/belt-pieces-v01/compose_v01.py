"""Belt pieces v01: labelled orbit GIF + mp4 and one sheet (three piece stills, build view, orbit strip).
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after belt_pieces_v01.py has rendered.
Writes (refuses to overwrite): belt_orbit_v01.gif (720 px), belt_orbit_v01.mp4, belt_pieces_v01_sheet.png
"""
import os, sys, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
OUTS = [os.path.join(HERE, n) for n in ("belt_orbit_v01.gif", "belt_orbit_v01.mp4", "belt_pieces_v01_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
TOP = "Walkable belt pieces v01: riveted steel slat conveyor, flush top, ankle-high rails, rollers at the ends"
BOT = "straight -> corner -> ramp -> raised run  |  1 m/s  |  grey-box Master = PLACEHOLDER figure  |  neutral: no inserter"
def label(im):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), TOP, fill=(242, 178, 38), font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), BOT, fill=(225, 225, 225), font=FS); return im
src = os.path.join(HERE, "frames_orbit_v01"); fr = sorted(f for f in os.listdir(src) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="belt01_")
for f in fr: label(Image.open(os.path.join(src, f)).convert("RGB")).save(os.path.join(tmp, f))
pat = os.path.join(tmp, "f%03d.png")
subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-filter_complex",
                "scale=720:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0", OUTS[0]], check=True)
subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", OUTS[1]], check=True)
shutil.rmtree(tmp); print("WROTE orbit", len(fr), "frames")
# sheet: row 1 three piece stills; row 2 build view + 4 orbit frames
W3, H3 = 640, 360; HEAD = 50
S = Image.new("RGB", (W3 * 3, HEAD + 24 + H3 + 24 + 360), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((10, 6), TOP + ". Same mock-up style as the inserter options; kept neutral so it fits whichever inserter is picked.", fill=(235, 225, 200), font=FS)
d.text((10, 26), "Ore heaped on the slats, feed bin at the start, catch bin at the end. Forged grey bolted steel, bare rims. " + BOT.split("|")[2].strip() + ".", fill=(235, 225, 200), font=FS)
for i, (k, lab) in enumerate((("straight", "STRAIGHT piece (3 m), Master beside it for scale"), ("corner", "CORNER piece (90 deg, r 0.5 m), slats fan"), ("ramp", "RAMP piece (+0.5 m over 2 m) onto a raised run on lattice legs"))):
    x = i * W3; d.rectangle((x, HEAD, x + W3, HEAD + 24), fill=(18, 18, 20)); d.text((x + 8, HEAD + 4), lab, fill=(242, 178, 38), font=FS)
    S.paste(Image.open(os.path.join(HERE, "still_%s_v01.png" % k)).convert("RGB").resize((W3, H3), Image.LANCZOS), (x, HEAD + 24))
y = HEAD + 24 + H3; d.rectangle((0, y, S.width, y + 24), fill=(18, 18, 20))
d.text((8, y + 4), "build view (top-down 3/4)  |  turnaround frames", fill=(200, 200, 200), font=FS); y += 24
S.paste(Image.open(os.path.join(HERE, "iso_v01.png")).convert("RGB").resize((576, 360), Image.LANCZOS), (0, y))
n = len(fr); tw, th = (S.width - 576) // 2, 180
for j in range(4):
    f = fr[round(j * n / 4) % n]; S.paste(Image.open(os.path.join(src, f)).convert("RGB").resize((tw, th), Image.LANCZOS), (576 + (j % 2) * tw, y + (j // 2) * th))
S.save(OUTS[-1]); print("WROTE", OUTS[-1], S.size)
