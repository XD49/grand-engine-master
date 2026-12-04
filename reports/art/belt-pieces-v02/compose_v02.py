"""Belt pieces v02: labelled orbit GIF + mp4 and one sheet (piece stills, the two Turntable reach checks, build view, orbit strip).
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after belt_pieces_v02.py has rendered.
Writes (refuses to overwrite): belt_orbit_v02.gif (720 px), belt_orbit_v02.mp4, belt_pieces_v02_sheet.png
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
OUTS = [os.path.join(HERE, n) for n in ("belt_orbit_v02.gif", "belt_orbit_v02.mp4", "belt_pieces_v02_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
M = json.load(open(os.path.join(HERE, "meta_v02.json")))
YEL, WHT = (242, 178, 38), (235, 225, 200)
TOP = "Walkable belt pieces v02: riveted steel slat conveyor, flush top, ankle-high rails, rollers at the ends; fits the Turntable"
BOT = "straight -> corner -> ramp -> raised run  |  1 m/s  |  2 Turntables, 3 tongs, 2.5 s per turn  |  grey-box Master = PLACEHOLDER"
def label(im):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), TOP, fill=YEL, font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), BOT, fill=(225, 225, 225), font=FS); return im
src = os.path.join(HERE, "frames_orbit_v02"); fr = sorted(f for f in os.listdir(src) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="belt02_")
for f in fr: label(Image.open(os.path.join(src, f)).convert("RGB")).save(os.path.join(tmp, f))
pat = os.path.join(tmp, "f%03d.png")
subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-filter_complex",
                "scale=720:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0", OUTS[0]], check=True)
subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", OUTS[1]], check=True)
shutil.rmtree(tmp); print("WROTE orbit", len(fr), "frames")
# sheet: row 1 three piece stills; row 2 the two Turntable reach checks; row 3 build view + 4 orbit frames
W3, H3 = 640, 360; W2, H2 = 960, 540; HEAD = 100; BAR = 24
S = Image.new("RGB", (W3 * 3, HEAD + BAR + H3 + BAR + H2 + BAR + 360), (24, 22, 22)); d = ImageDraw.Draw(S)
lines = [TOP + ". GM APPROVED v01; v02 carries GM's notes.",
         "Stripe only at the pinch points: one short stripe at each roller end, nowhere else on the belt. Rails ankle-high (0.09 m) on every piece, the corner's outer rail included.",
         "TURNTABLE CHECK: hub %.2f m, peak %.2f m (limit 1.6). The tong reaches the slat top at both heights: straight %.2f m and raised run %.2f m (riding height %.2f m). No flag to Systems needed." % (
             M["hub_z"], M["tt_peak_z"], M["grab_z"]["straight"], M["grab_z"]["raised"], M["rest_tong_z"]),
         "Ore heaped on the slats, feed bin at the start, catch bin at the end; each Turntable drops 180 deg into a bin. Forged grey bolted steel."]
for i, t in enumerate(lines): d.text((10, 6 + i * 23), t, fill=YEL if i == 2 else WHT, font=FS)
def bar(x, y, w, t): d.rectangle((x, y, x + w, y + BAR), fill=(18, 18, 20)); d.text((x + 8, y + 4), t, fill=YEL, font=FS)
y = HEAD
for i, (k, lab) in enumerate((("straight", "STRAIGHT piece (3 m), Master beside it for scale"), ("corner", "CORNER piece (90 deg, r 0.5 m), slats fan, rails ankle-high all round"), ("ramp", "RAMP piece (+0.5 m over 2 m) onto a raised run on lattice legs"))):
    bar(i * W3, y, W3, lab); S.paste(Image.open(os.path.join(HERE, "still_%s_v02.png" % k)).convert("RGB").resize((W3, H3), Image.LANCZOS), (i * W3, y + BAR))
y += BAR + H3
for i, (k, lab) in enumerate((("tt_straight", "TURNTABLE beside the straight: tong down on the ore at slat top %.2f m" % M["grab_z"]["straight"]),
                              ("tt_raised", "TURNTABLE beside the raised run: tong down on the ore at slat top %.2f m" % M["grab_z"]["raised"]))):
    bar(i * W2, y, W2, lab); S.paste(Image.open(os.path.join(HERE, "still_%s_v02.png" % k)).convert("RGB").resize((W2, H2), Image.LANCZOS), (i * W2, y + BAR))
y += BAR + H2; d.rectangle((0, y, S.width, y + BAR), fill=(18, 18, 20))
d.text((8, y + 4), "build view (top-down 3/4)  |  turnaround frames (7.5 s loop = 3 Turntable turns)", fill=(200, 200, 200), font=FS); y += BAR
S.paste(Image.open(os.path.join(HERE, "iso_v02.png")).convert("RGB").resize((576, 360), Image.LANCZOS), (0, y))
n = len(fr); tw, th = (S.width - 576) // 2, 180
for j in range(4):
    f = fr[round(j * n / 4) % n]; S.paste(Image.open(os.path.join(src, f)).convert("RGB").resize((tw, th), Image.LANCZOS), (576 + (j % 2) * tw, y + (j // 2) * th))
S.save(OUTS[-1]); print("WROTE", OUTS[-1], S.size)
