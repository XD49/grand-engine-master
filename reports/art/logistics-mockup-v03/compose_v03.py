"""Logistics mock-up v03: labelled GIF + mp4 per option and one review sheet.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder, after logistics_mockup_v03.py has rendered A, B and C.
Writes (refuses to overwrite): logistics_mockup_v03_<opt>.gif (720 px, 15 fps, 5 s loop), logistics_mockup_v03_<opt>.mp4 (960 px), logistics_mockup_v03_sheet.png
Every frame carries the option name and "Master = placeholder figure".
"""
import os, sys, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
OUTS = [os.path.join(HERE, "logistics_mockup_v03_%s.%s" % (o, e)) for o in "ABC" for e in ("gif", "mp4")] + [os.path.join(HERE, "logistics_mockup_v03_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
LAB = {"A": "A  ore buckets on an overhead cable", "B": "B  ore carts on rails, tunnel portals", "C": "C  ore bin + pour chutes, wagon, yard crane"}
PH = "hooded Master = PLACEHOLDER figure (look waits on the director's story pick)"
def label(im, o):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), LAB[o] + "   v03", fill=(242, 178, 38), font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), PH, fill=(225, 225, 225), font=FS); return im
for o in "ABC":
    src = os.path.join(HERE, "frames_v03_%s" % o); fr = sorted(f for f in os.listdir(src) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="lgx03_")
    for f in fr: label(Image.open(os.path.join(src, f)).convert("RGB"), o).save(os.path.join(tmp, f))
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-filter_complex",
                    "scale=720:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0",
                    os.path.join(HERE, "logistics_mockup_v03_%s.gif" % o)], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20",
                    os.path.join(HERE, "logistics_mockup_v03_%s.mp4" % o)], check=True)
    shutil.rmtree(tmp); print("WROTE", o, len(fr), "frames")
# sheet: per option, third person at 0 s and 2.5 s, plus the build-mode iso
TW, TH, IH = 640, 360, 400; HEAD = 70
S = Image.new("RGB", (TW * 3, HEAD + TH * 2 + IH), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((10, 6), "Logistics mock-up v03 (GM round 1 fixes): forged grey steel, hazard stripe #F2B226 the only colour, no brass / rust / wood,", fill=(235, 225, 200), font=FS)
d.text((10, 26), "riveted plates + angle iron + lattice, frost and ash beyond a warm yard, ore heaped above the rims.  " + PH, fill=(235, 225, 200), font=FS)
for i, o in enumerate("ABC"):
    x = i * TW
    for k, f in enumerate(("f000.png", "f037.png")):
        S.paste(Image.open(os.path.join(HERE, "frames_v03_%s" % o, f)).convert("RGB").resize((TW, TH), Image.LANCZOS), (x, HEAD + k * TH))
    S.paste(Image.open(os.path.join(HERE, "iso_v03_%s.png" % o)).convert("RGB").resize((TW, IH), Image.LANCZOS), (x, HEAD + 2 * TH))
    d.rectangle((x, 48, x + TW, HEAD), fill=(18, 18, 20)); d.text((x + 8, 50), LAB[o] + "  (third person 0 s / 2.5 s, iso build mode)", fill=(242, 178, 38), font=FS)
S.save(OUTS[-1]); print("WROTE", OUTS[-1], S.size)
