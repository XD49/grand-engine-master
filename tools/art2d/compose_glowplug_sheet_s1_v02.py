"""Glowplug s1 sheet v02: composes the Eevee renders from tools/blender/make_glowplug_sheet_s1_v02.py.
Office Art Director, 2026-12-02. Run: python tools/art2d/compose_glowplug_sheet_s1_v02.py
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Creatures", "Glowplug", "renders", "s1_v02")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Glowplug s1 v02.png")
if os.path.exists(OUT):
    sys.exit("exists, bump the version: " + OUT)
W, H = 2000, 1660
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY = (242, 166, 70), (236, 236, 236), (160, 160, 160)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))

def put(name, x, y, w, cap):
    im = Image.open(os.path.join(RD, "GP_s1_%s_v02.png" % name)).convert("RGB")
    h = round(im.height * w / im.width); im = im.resize((w, h), Image.LANCZOS)
    img.paste(im, (x, y))
    f = F(18, True); b = d.textbbox((x + 8, y + 6), cap, font=f)
    d.rectangle((b[0] - 6, b[1] - 4, b[2] + 6, b[3] + 4), fill=(20, 20, 22)); d.text((x + 8, y + 6), cap, font=f, fill=WHITE)
    return h

d.text((24, 14), "Glowplug s1 v02: the hunter, stage 1 look (World Book 05a, Art layer). Eevee + ray tracing.", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Name, role and numbers LOCKED (gm-hunter-name, sys-fight-numbers-v1). Look values, the hooked forelegs and the heat collar are PROPOSED (GM agrees).",
       font=F(17), fill=GREY)
y = 88
h = put("lineup", 24, y, 1330, "1  Line-up on a 1 m grid: Master 1.8 m, Siphon, Glowplug (1.8 m long, 0.9 m high), Knocker")
tx = 1380
notes = [("Silhouette", "Siphon = tall hunch; Glowplug = flat arrow."),
         ("PROPOSED A", "Forelegs end in hooked con-rod ends:"), ("", "the close claw (20 dps)."),
         ("PROPOSED B", "Heat collar: 3 rings behind the plug"), ("", "light tail to nose over the 0.5 s tell,"), ("", "a fuse you can read from the iso camera."),
         ("Eyes", "dim ember #B8452E, never danger red."),
         ("Light", "only from heat: eyes, collar, tip.")]
yy = y + 4
for k, t in notes:
    if k: d.text((tx, yy), k, font=F(18, True), fill=ORANGE)
    d.text((tx + 130, yy), t, font=F(18), fill=WHITE); yy += 30
y += h + 18
fw = 480
caps = ["2a  Tell starts: ring 1 lights", "2b  Tell full: 3 rings + tip (0.5 s)", "2c  Leap: white-hot, up to 10 m", "2d  Missed: stuck 1.5 s, tip dark"]
for i, nm in enumerate(["pounce_1_tell_a", "pounce_2_tell_b", "pounce_3_leap", "pounce_4_stuck"]):
    h = put(nm, 24 + i * (fw + 10), y, fw, caps[i])
y += h + 18
h1 = put("pack_day", 24, y, 640, "3  Pack of 3 circling at 7 m, iso camera; one in the tell")
put("pack_night", 674, y, 640, "4  Deep night: eyes, then one tell lights the ground")
put("death", 1324, y, 652, "5  Death: the crack, then sparks run home to the engine")
y += h1 + 22
d.text((24, y), "6  Palette (05a Art section 3)", font=F(20, True), fill=ORANGE)
sw = [("hide", "#6A2E28"), ("worn plate", "#8A4A3A"), ("recess", "#4A2620"), ("legs blued", "#4E5A6E"), ("rods", "#A39784"),
      ("plug iron", "#5C5852"), ("hex", "#7E7A72"), ("cable", "#4A4646"), ("copper", "#D9773A"), ("eye", "#B8452E"),
      ("tell", "#FF7040"), ("white heat", "#FFD98A"), ("spark", "#FF7A26")]
for i, (lab, c) in enumerate(sw):
    x = 24 + i * 150
    d.rectangle((x, y + 32, x + 138, y + 72), fill=hx(c), outline=(18, 18, 18))
    d.text((x, y + 76), lab, font=F(15, True), fill=WHITE); d.text((x, y + 96), c, font=F(14), fill=GREY)
y += 128
for t in ["Stage 1 = s0 shape kept, plain painted materials; PS2 photo textures (64 px/m, 4 verts/m creature rate) come at the texture pass.",
          "GAPS: tell readability from the factory camera needs a play look; Sound's hiss should rise in the same 3 steps as the collar; "
          "the 'Driver' label and 4 m leap on Glowplug v0 are retired."]:
    d.text((24, y), t, font=F(17), fill=GREY); y += 28
img.save(OUT); print("wrote", OUT)
