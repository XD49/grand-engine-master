"""Inserter options v03 (GM round 2: D close-up re-shot side-on; A, B, C reused from ../inserter-options-v02 unchanged).
Writes here: inserter_close_v03_D.gif/.mp4 and inserter_options_v03_sheet.png.
v02 doc:: labelled close-up GIF + mp4 per option (main set), wide GIF + mp4 (second set), one comparison sheet.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after inserter_options_v02.py has rendered A, B, C and D.
Writes (refuses to overwrite): inserter_close_v02_<opt>.gif/.mp4, inserter_wide_v02_<opt>.gif/.mp4, inserter_options_v02_sheet.png
Sheet rows: 1 hero close-up at mid-transfer (Master beside it, 1.6 m line, measured peak height), 2 wide third person, 3 build view.
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); V2 = os.path.join(HERE, "..", "inserter-options-v02"); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
OPTS = "ABCD"
def src(o): return (HERE, "v03") if o == "D" else (V2, "v02")
OUTS = [os.path.join(HERE, "inserter_close_v03_D.%s" % e) for e in ("gif", "mp4")] + [os.path.join(HERE, "inserter_options_v03_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15); FB = ImageFont.load_default(size=26)
except TypeError: F = FS = FB = ImageFont.load_default()
LAB = {"A": "A  JIB: short swing crane, hook + tongs, swings 180 deg",
       "B": "B  RAM: bolted cylinder, rod punches the item straight across",
       "C": "C  WHEEL: six-bucket wheel, turns steadily, scoops low, tips past the top",
       "D": "D  NODDER: see-saw beam, tongs + counterweight, rocks over and drops"}
HERO = {"A": "load swinging", "B": "rod fully out, item crossing", "C": "bucket tipping", "D": "rocking over, side-on"}
PH = "grey-box Master = PLACEHOLDER figure  |  reach 1, 0.9 s per item"
META = {o: json.load(open(os.path.join(src(o)[0], "meta_%s_%s.json" % (src(o)[1], o)))) for o in OPTS}
def peak(o):
    m = META[o]["max_z"]; return max(v for k, v in m.items() if k not in ("Port",))
def gauge(im, o):
    u, v = META[o]["gauge_label_uv"]; x, y = int(u * im.width), int(v * im.height); d = ImageDraw.Draw(im, "RGBA")
    t = "1.6 m"; d.rectangle((x - 62, y - 12, x - 6, y + 10), fill=(18, 18, 20, 200)); d.text((x - 58, y - 10), t, fill=(240, 240, 240), font=FS); return im
def label(im, o, close):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215))
    d.text((10, 5), LAB[o] + ("   close-up" if close else "   wide") + "   v03", fill=(242, 178, 38), font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200))
    d.text((10, im.height - 21), PH + "  |  peak height %.2f m (rule: under 1.6 m)" % peak(o), fill=(225, 225, 225), font=FS)
    return gauge(im, o) if close else im
for o in "D":
    for k, sd in (("close", "frames_close_v03_%s" % o),):
        sd = os.path.join(HERE, sd); fr = sorted(f for f in os.listdir(sd) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="ins02_")
        for f in fr: label(Image.open(os.path.join(sd, f)).convert("RGB"), o, k == "close").save(os.path.join(tmp, f))
        pat = os.path.join(tmp, "f%03d.png")
        subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-filter_complex",
                        "scale=720:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0",
                        os.path.join(HERE, "inserter_%s_v03_%s.gif" % (k, o))], check=True)
        subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20",
                        os.path.join(HERE, "inserter_%s_v03_%s.mp4" % (k, o))], check=True)
        shutil.rmtree(tmp); print("WROTE", k, o, len(fr), "frames")
# sheet: one column per option; row 1 hero close-up (the frame to judge), row 2 wide third person, row 3 build view
TW, CH, TH, IH = 640, 360, 270, 300; HEAD = 74
S = Image.new("RGB", (TW * 4, HEAD + 24 + CH + 24 + TH + IH), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((10, 6), "Inserter options v03 (GM r2: D close-up now side-on to its rocking plane; A-C as v02). TOP ROW = the frame to judge: close-up at mid-transfer, grey-box Master beside it, thin line at 1.6 m.", fill=(235, 225, 200), font=FS)
d.text((10, 26), "Same loop for all four: flat walkable slat belt -> inserter -> 2x2 machine -> inserter -> out belt. Reach 1, 0.9 s per item. Forged grey bolted steel, stripe at danger + hand points only.", fill=(235, 225, 200), font=FS)
d.text((10, 46), "Wheel (C) was 1.64 m at its top in v01: in-wheel trimmed (R 0.65 -> 0.61 m), now %.2f m. Peak heights are measured from the mesh over the whole loop." % peak("C"), fill=(242, 178, 38), font=FS)
for i, o in enumerate(OPTS):
    x = i * TW; y = HEAD
    d.rectangle((x, y, x + TW, y + 24), fill=(18, 18, 20)); d.text((x + 8, y + 4), LAB[o].split(":")[0] + ": " + HERO[o] + "  (peak %.2f m)" % peak(o), fill=(242, 178, 38), font=FS)
    D_, V_ = src(o); hero = gauge(Image.open(os.path.join(D_, "close_%s_%s.png" % (V_, o))).convert("RGB"), o)
    S.paste(hero.resize((TW, CH), Image.LANCZOS), (x, y + 24)); y += 24 + CH
    d.rectangle((x, y, x + TW, y + 24), fill=(18, 18, 20)); d.text((x + 8, y + 4), "wide third person at 2.7 s  /  build view below", fill=(200, 200, 200), font=FS)
    S.paste(Image.open(os.path.join(D_, "frames_%s_%s" % (V_, o), "f040.png")).convert("RGB").resize((TW, TH), Image.LANCZOS), (x, y + 24)); y += 24 + TH
    S.paste(Image.open(os.path.join(D_, "iso_%s_%s.png" % (V_, o))).convert("RGB").resize((TW, IH), Image.LANCZOS), (x, y))
    d.line((x, HEAD, x, S.height), fill=(60, 56, 52), width=2)
S.save(OUTS[-1]); print("WROTE", OUTS[-1], S.size)
