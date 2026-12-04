# Board pictures for first look v02-v03 (#21/#22) and palette v2 (#23). Art Director, 2026-12-01.
# Run from the repo root: python tools/comfy/make_board_sheets_v02.py
# Output: reports/board/img/Art - *.png, 1000 px wide, labelled (never overwritten).
import os
from PIL import Image, ImageDraw, ImageFont

FLD = "ArtSource/Concept/FirstLook/"
SD = FLD + "sdxl/"
OUT = "reports/board/img/"
W = 1000
try:
    F = ImageFont.truetype("arial.ttf", 22); FS = ImageFont.truetype("arial.ttf", 16)
except OSError:
    F = FS = ImageFont.load_default()

def fit(p, w=W):
    im = Image.open(p).convert("RGB"); return im.resize((w, round(im.height * w / im.width)), Image.LANCZOS)

def label(im, text):
    d = ImageDraw.Draw(im); d.rectangle((0, 0, 12 + d.textlength(text, font=F), 34), fill=(20, 22, 26))
    d.text((6, 5), text, font=F, fill=(235, 232, 225)); return im

def stack(items, name, w=W, gap=6):
    ims = [label(fit(p, w), t) for p, t in items]
    c = Image.new("RGB", (w, sum(i.height for i in ims) + gap * (len(ims) - 1)), (20, 22, 26)); y = 0
    for i in ims: c.paste(i, (0, y)); y += i.height + gap
    save(c, name)

def save(im, name):
    p = OUT + name
    if os.path.exists(p): print("EXISTS", p); return
    im.save(p); print("WROTE", p)

# --- first look v02 -------------------------------------------------------------------------------
stack([(SD + "FL_wilds_A_v02b_s2.png", "A  Cold desert (GM's pick): tan-grey dust, salt crust, grey snow in patches"),
       (SD + "FL_wilds_B_v02_s2.png", "B  Snow tundra: sooty snow everywhere, dull green ice"),
       (SD + "FL_wilds_C_v02_s2.png", "C  Hot desert: ochre sand, harsh sun")], "Art - first look v02 Wilds A B C.png")
stack([(SD + "FL_home_dusk_v02b_init_s1.png", "Home at dusk: the Grand Engine running, fire is the only warm light"),
       (SD + "FL_home_stalled_v02_s1.png", "Home at night, engine stalled: no fire, frost creeping in")], "Art - first look v02 Home dusk and stalled.png")
stack([(SD + "FL_strip1_home_v02b_s1.png", "1  Home: tan-grey dust, the engine's warm ring"),
       (SD + "FL_strip2_outskirts_v02b_s2.png", "2  Outskirts: frozen dirt, dead orchard rows, cart ruts"),
       (SD + "FL_strip3_wilds_v02_s2.png", "3  Wilds: grey snow, tower ring, a steaming warm crater"),
       (SD + "FL_strip4_deep_v02_s2.png", "4  Deep: iron plateau, open shafts, a rimed giant temple"),
       (SD + "FL_strip5_edge_v02_s1.png", "5  The Last Exhaust: buried engine parts, smoke ceiling")],
      "Art - first look v02 region strip.png", w=W)
stack([(SD + "FL_wilds_A_depth_s1.png", "Before: toy-like (green sky, blue plastic)"),
       (SD + "FL_wilds_A_v02b_s2.png", "After: muted paint, same layout from our grey box")], "Art - first look v02 colour fix.png")

# --- palette v2: sky through the day (draft values for the game) ---------------------------------
SKY = [("Dawn", "PAL_sky_dawn_v02_s1.png", [("zenith", "#5F6F8A"), ("horizon", "#D9A985"), ("sun", "#F0C49A"), ("fog", "#9C948F"), ("ground", "#A8927E")]),
       ("Day", "PAL_sky_day_v02_s1.png", [("zenith", "#8AA2BE"), ("horizon", "#D2D3D0"), ("sun", "#F5EFE3"), ("fog", "#B3B2AC"), ("ground", "#9A9283")]),
       ("Dusk", "PAL_sky_dusk_v02_s1.png", [("zenith", "#48556E"), ("horizon", "#A97B63"), ("sun", "#E08A5A"), ("fog", "#6A6670"), ("ground", "#6E6862")]),
       ("Night", "PAL_sky_night_v02_s1.png", [("zenith", "#343C52"), ("horizon", "#474A5C"), ("moon", "#BFC9DA"), ("fog", "#40465A"), ("ground", "#4A4C5A")])]
FIXED = [("engine fire", "#FF7A2E"), ("smoke band", "#6B5A4A"), ("enemy hide", "#6A2E28"), ("lantern", "#FFB04A")]
TH, SW = 252, 104
c = Image.new("RGB", (W, len(SKY) * (TH + 8) + 96), (20, 22, 26)); d = ImageDraw.Draw(c); y = 0
for name, f, sw in SKY:
    c.paste(label(fit(SD + f, 440), name), (0, y))
    for k, (n, h) in enumerate(sw):
        x0 = 452 + (k % 5) * SW; d.rectangle((x0, y + 10, x0 + SW - 8, y + 180), fill=h)
        d.text((x0, y + 188), n, font=FS, fill=(235, 232, 225)); d.text((x0, y + 208), h, font=FS, fill=(170, 168, 160))
    y += TH + 8
d.text((6, y + 4), "Stays the same all day:", font=FS, fill=(235, 232, 225))
for k, (n, h) in enumerate(FIXED):
    x0 = 200 + k * 200; d.rectangle((x0, y + 4, x0 + 40, y + 44), fill=h)
    d.text((x0 + 48, y + 6), n, font=FS, fill=(235, 232, 225)); d.text((x0 + 48, y + 26), h, font=FS, fill=(170, 168, 160))
d.text((6, y + 60), "Nothing darker than 0.25 value, even at night (night zenith 0.32). Pictures: SDXL mood paintings, same view.", font=FS, fill=(170, 168, 160))
save(c, "Art - palette v2 day and night sky.png")

# --- first look v03: the GM's lore notes (fire only in the engine, round not spiky, salt pan, ice lake, edge snow, frost)
stack([(SD + "FL_home_dusk_v03c_glow.png", "Home at dusk: fire only inside the engine (mouths, pit, stacks), none on the ground"),
       (SD + "FL_home_stalled_v03b_s2.png", "Home stalled: smooth round engine, frost has taken the ground")], "Art - first look v03 Home dusk and stalled.png")
stack([(SD + "FL_wilds_A_v03_s2.png", "Wilds A: salt crust lines on the cold desert"),
       (SD + "FL_strip4_deep_v03_s1.png", "Deep: a frozen coolant lake, open dark water at its centre"),
       (SD + "FL_strip5_edge_v03_s2.png", "The Last Exhaust: soot-snow drifts over the buried gear and walls")], "Art - first look v03 fixes.png")
stack([(SD + "FL_strip1_home_v02b_s1.png", "1  Home: tan-grey dust, the engine's warm ring"),
       (SD + "FL_strip2_outskirts_v02b_s2.png", "2  Outskirts: frozen dirt, dead orchard rows, cart ruts"),
       (SD + "FL_strip3_wilds_v02_s2.png", "3  Wilds: grey snow, tower ring, a steaming warm crater"),
       (SD + "FL_strip4_deep_v03_s1.png", "4  Deep: iron plateau, a frozen coolant lake, a rimed giant temple"),
       (SD + "FL_strip5_edge_v03_s2.png", "5  The Last Exhaust: soot-snow over buried engine parts")], "Art - first look v03 region strip.png")

# --- palette v2, 5th state: deep night with a flashlight and lantern-carrying enemies (Blender lighting mockup, no AI)
dn = label(fit(FLD + "FL_wilds_deepnight_grey_v01.png"), "Deep night: the flashlight cone and Siphon lanterns are the light; dead towers stay dark")
DN = [("sky top", "#1C2130"), ("horizon", "#3A4050"), ("moon (faint)", "#9EB2E6"), ("flashlight", "#FFF2D9"), ("lantern", "#FFB04A")]
c = Image.new("RGB", (W, dn.height + 120), (20, 22, 26)); c.paste(dn, (0, 0)); d = ImageDraw.Draw(c); y = dn.height + 10
for k, (n, h) in enumerate(DN):
    x0 = 10 + k * 198; d.rectangle((x0, y, x0 + 44, y + 44), fill=h)
    d.text((x0 + 52, y + 2), n, font=FS, fill=(235, 232, 225)); d.text((x0 + 52, y + 22), h, font=FS, fill=(170, 168, 160))
d.text((10, y + 62), "Breaks the 0.25 floor on purpose: only the sky and unlit ground. Lit things stay readable.", font=FS, fill=(170, 168, 160))
save(c, "Art - palette v2 deep night mockup.png")
