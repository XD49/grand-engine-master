"""Inserter options v01: labelled GIF + mp4 per option and one comparison sheet.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after inserter_options_v01.py has rendered A, B, C and D.
Writes (refuses to overwrite): inserter_v01_<opt>.gif (720 px, 15 fps, 5.4 s loop = 6 items), inserter_v01_<opt>.mp4 (960 px),
inserter_options_v01_sheet.png (per option: third person at 0 s and 2.7 s, build view).
"""
import os, sys, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
OPTS = "ABCD"
OUTS = [os.path.join(HERE, "inserter_v01_%s.%s" % (o, e)) for o in OPTS for e in ("gif", "mp4")] + [os.path.join(HERE, "inserter_options_v01_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
LAB = {"A": "A  JIB: short swing crane, hook + tongs, swings 180 deg",
       "B": "B  RAM: squat cylinder box, ram punches the item straight across",
       "C": "C  WHEEL: six-bucket wheel, turns steadily, scoops low, tips past the top",
       "D": "D  NODDER: see-saw beam, tongs + counterweight, rocks over and drops"}
PH = "grey-box Master = PLACEHOLDER figure  |  reach 1, 0.9 s per item, all under 1.6 m"
def label(im, o):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), LAB[o] + "   v01", fill=(242, 178, 38), font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), PH, fill=(225, 225, 225), font=FS); return im
for o in OPTS:
    src = os.path.join(HERE, "frames_v01_%s" % o); fr = sorted(f for f in os.listdir(src) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="ins01_")
    for f in fr: label(Image.open(os.path.join(src, f)).convert("RGB"), o).save(os.path.join(tmp, f))
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-filter_complex",
                    "scale=720:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0",
                    os.path.join(HERE, "inserter_v01_%s.gif" % o)], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20",
                    os.path.join(HERE, "inserter_v01_%s.mp4" % o)], check=True)
    shutil.rmtree(tmp); print("WROTE", o, len(fr), "frames")
# sheet: one column per option, third person at 0 s and 2.7 s, then the build view
TW, TH, IH = 560, 315, 350; HEAD = 70
S = Image.new("RGB", (TW * 4, HEAD + TH * 2 + IH), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((10, 6), "Inserter options v01 (same style as logistics v03): ore on a flat walkable riveted slat belt -> inserter -> 2x2 machine -> inserter -> out belt.", fill=(235, 225, 200), font=FS)
d.text((10, 26), "Forged grey bolted steel, stripe only at danger + hand points, rims bare steel, frost + ash beyond the yard.  " + PH, fill=(235, 225, 200), font=FS)
for i, o in enumerate(OPTS):
    x = i * TW
    for k, f in enumerate(("f000.png", "f040.png")):
        S.paste(Image.open(os.path.join(HERE, "frames_v01_%s" % o, f)).convert("RGB").resize((TW, TH), Image.LANCZOS), (x, HEAD + k * TH))
    S.paste(Image.open(os.path.join(HERE, "iso_v01_%s.png" % o)).convert("RGB").resize((TW, IH), Image.LANCZOS), (x, HEAD + 2 * TH))
    d.rectangle((x, 48, x + TW, HEAD), fill=(18, 18, 20)); d.text((x + 8, 50), LAB[o].split(":")[0] + "  (third person 0 s / 2.7 s, build view)", fill=(242, 178, 38), font=FS)
S.save(OUTS[-1]); print("WROTE", OUTS[-1], S.size)
