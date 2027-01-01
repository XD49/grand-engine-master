# DAY-LOOK-1: stamps every still with a compass mark and the clock, and lays the off/on sheets.
# use: python make_day_sheets.py <raw stills folder> <out folder>
import sys, os, csv, math
from PIL import Image, ImageDraw, ImageFont
raw, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
try: font = ImageFont.truetype("arial.ttf", 40); small = ImageFont.truetype("arial.ttf", 30)
except Exception: font = small = ImageFont.load_default()
def word(yaw):
    return ["N", "NE", "E", "SE", "S", "SW", "W", "NW"][int(((yaw + 22.5) % 360) // 45)]
rows = list(csv.DictReader(open(os.path.join(raw, "day_shots.csv"), encoding="utf-8")))
def stamp(r):
    im = Image.open(os.path.join(raw, r["file"])).convert("RGB"); d = ImageDraw.Draw(im)
    cam = float(r["camera looks toward (compass)"]); ly = float(r["light comes from (compass)"]); lh = float(r["light height deg"])
    cx, cy, R = 150, 150, 120
    d.ellipse((cx - R, cy - R, cx + R, cy + R), fill=(20, 24, 30), outline=(230, 230, 230), width=3)
    # the rose is drawn as the camera sees the ground: straight up on the rose = where the camera looks
    for yaw, name in ((0, "N"), (90, "E"), (180, "S"), (270, "W")):
        a = math.radians(yaw - cam); x, y = cx + math.sin(a) * (R - 24), cy - math.cos(a) * (R - 24)
        d.text((x - 10, y - 16), name, fill=(255, 90, 90) if name == "N" else (220, 220, 220), font=small)
    a = math.radians(0 - cam); d.line((cx, cy, cx + math.sin(a) * (R - 48), cy - math.cos(a) * (R - 48)), fill=(255, 90, 90), width=4)
    a = math.radians(ly - cam); rr = (R - 6) * max(0.15, math.cos(math.radians(max(lh, 0))))
    x, y = cx + math.sin(a) * rr, cy - math.cos(a) * rr
    d.ellipse((x - 9, y - 9, x + 9, y + 9), fill=(255, 215, 90), outline=(0, 0, 0))
    d.polygon([(cx, cy - R - 14), (cx - 8, cy - R - 2), (cx + 8, cy - R - 2)], fill=(230, 230, 230))
    label = r["file"].replace(".png", "").split("_", 3)
    t1 = f"clock {r['clock']}   {r['weather']}   set: {label[-1] if len(label) > 3 else r['file']}"
    t2 = f"camera looks {word(cam)} ({cam:.0f})   light from {word(ly)} ({ly:.0f}), {lh:.0f} deg high   shadow {float(r['shadow strength']):.2f}"
    d.rectangle((290, 28, 290 + 1560, 132), fill=(20, 24, 30))
    d.text((304, 34), t1, fill=(240, 240, 240), font=font); d.text((304, 86), t2, fill=(240, 240, 240), font=small)
    return im
by = {}
for r in rows:
    state, cam = r["file"].split("_")[0] + "_" + r["file"].split("_")[1], r["file"].split("_")[2]
    by.setdefault(state, {}).setdefault(cam, []).append(r)
for state, cams in by.items():
    sets = max(len(v) for v in cams.values()); w, h = 960, 540
    # one sheet a camera: the sets side by side, two to a row, so the marks stay readable on a phone
    for cam, rs in cams.items():
        rows_n = (len(rs) + 1) // 2; sheet = Image.new("RGB", (w * 2, h * rows_n), (20, 24, 30))
        for i, r in enumerate(rs): sheet.paste(stamp(r).resize((w, h)), ((i % 2) * w, (i // 2) * h))
        sheet.save(os.path.join(out, f"day_{state}_{cam}.png"))
    print(state, sets, "sets x", len(cams), "cameras")
