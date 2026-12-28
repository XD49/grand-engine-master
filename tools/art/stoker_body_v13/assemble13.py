# MOB-BODY-1: copy + crop the renders into ArtSource/Board/Mob/stoker_body_v13/ (joint 2x2 sheets with labels, game crops, run strips).
# usage: python assemble13.py <renders dir> <pack dir> <run dir> <board dir>
import sys, os
from PIL import Image, ImageDraw, ImageFont
R, PK, RUN, OUT = sys.argv[1:5]; os.makedirs(OUT, exist_ok=True)
try: F = ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", 30)
except Exception: F = ImageFont.load_default()
def save(im, n): im.convert("RGB").save(os.path.join(OUT, n + ".jpg"), quality=88); print("BOARD", n, im.size)
def label(im, t):
    d = ImageDraw.Draw(im); w = d.textlength(t, font=F); d.rectangle((0, 0, w + 20, 44), fill=(20, 21, 24)); d.text((10, 4), t, font=F, fill=(235, 235, 235)); return im
COPY = {"01_front": "front", "01_side": "side", "01_back": "back", "01_q34": "q34", "02_shut_lit": "see_through_shut_lit", "02_see_through": "see_through_open",
        "02_open_q34": "q34_open", "02_open_close": "open_close", "03_bend_yaw25": "bend_yaw25", "03_bend_fwd18": "bend_fwd18", "03_bend_back15": "bend_back15",
        "03_bend_roll12": "bend_roll12", "05_stride": "stride", "05_crouch": "crouch", "05_feed": "feed", "06_dead_open": "dead_open", "06_dead_top": "dead_top"}
for n, s in COPY.items(): save(Image.open(os.path.join(R, s + ".jpg")), n)
for pn, tag in (("stand", "stand"), ("mid_stride", "stride"), ("sit", "sit"), ("dead", "dead")):
    S = Image.new("RGB", (1200, 1200))
    for k, j in enumerate(("shoulder", "hip", "waist", "neck")):
        im = Image.open(os.path.join(R, f"j_{pn}_{j}.jpg")).resize((600, 600)); S.paste(label(im, j), ((k % 2) * 600, (k // 2) * 600))
    save(S, "04_joints_" + tag)
for o in ("FULL", "CUT"):
    t = o.lower()
    save(Image.open(os.path.join(PK, f"{o}_game.jpg")).crop((340, 230, 760, 650)), f"07_{t}_game")
    save(Image.open(os.path.join(PK, f"{o}_side.jpg")), f"07_{t}_side")
    save(Image.open(os.path.join(PK, f"{o}_back34.jpg")), f"07_{t}_back34")
    fr = sorted(f for f in os.listdir(RUN) if f.startswith(f"run_{o}_") and f.endswith(".jpg"))
    S = Image.new("RGB", (910, 1300))
    for k, f in enumerate(fr[:4]):
        im = Image.open(os.path.join(RUN, f)).crop((400, 210, 680, 610)).resize((455, 650)); S.paste(im, ((k % 2) * 455, (k // 2) * 650))
    save(label(S, "one full running step"), f"07_{t}_run")
