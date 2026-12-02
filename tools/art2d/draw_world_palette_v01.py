"""World palette board v01 (World Book ch 1, Art layer section 3). 2D, Pillow only, no GPU.
Office Art Director, 2026-12-02. Run: python tools/art2d/draw_world_palette_v01.py [out.png]
Values: palette v2 (locked, 4 sky states), deep night from tools/blender/make_night_mockup.py,
Style Guide v0, grey-box colour plan (locked), Inspection Port s0 bronze, Offering Table v02.
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "reports", "board", "img", "Art - World palette v01.png")
if os.path.exists(OUT):
    sys.exit("exists, bump the version: " + OUT)
W, H = 2000, 1300
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY = (242, 166, 70), (236, 236, 236), (160, 160, 160)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))

d.text((24, 16), "World palette v01: one board for the whole world (World Book ch 1)", font=F(34, True), fill=ORANGE)
d.text((24, 58), "Sky states 1-4 = palette v2 (LOCKED). Deep night = the 5th state (LOCKED as a state; values from the night mockup, PROPOSED). Smoke band, fire, enemy colours LOCKED.",
       font=F(17), fill=GREY)

# sky states: top, horizon, sun, fog, ground
STATES = [
    ("Dawn", "#5F6F8A", "#D9A985", "#F0C49A", "#9C948F", "#A8927E"),
    ("Day", "#8AA2BE", "#D2D3D0", "#F5EFE3", "#B3B2AC", "#9A9283"),
    ("Dusk", "#48556E", "#A97B63", "#E08A5A", "#6A6670", "#6E6862"),
    ("Night", "#343C52", "#474A5C", "#BFC9DA", "#40465A", "#4A4C5A"),
    ("Deep night", "#1C2130", "#3A4050", None, "#2A3040", "#3E4050"),
]
SMOKE, FIRE, STONE, FROST = hx("#6B5A4A"), hx("#FF7A2E"), hx("#8A8070"), hx("#D8DCE0")
TW, TH, X0, Y0, GAP = 376, 330, 24, 96, 18
for k, (name, top, hor, sun, fog, gnd) in enumerate(STATES):
    x = X0 + k * (TW + GAP); y = Y0
    top, hor, fog, gnd = hx(top), hx(hor), hx(fog), hx(gnd)
    hz = y + 200
    for yy in range(y, hz):                                   # sky gradient
        d.line((x, yy, x + TW, yy), fill=mix(top, hor, (yy - y) / (hz - y)))
    if sun:
        sc = hx(sun); d.ellipse((x + 280, y + 46, x + 318, y + 84), fill=sc)
    # the Cold Smoke: a low brown-black wall on the horizon, fog-tinted, with the R1 shadow in it
    sm = mix(SMOKE, fog, 0.35)
    d.polygon([(x, hz), (x, hz - 34), (x + 60, hz - 40), (x + 150, hz - 30), (x + 240, hz - 44), (x + TW, hz - 32), (x + TW, hz)], fill=sm)
    d.rectangle((x + 96, hz - 82, x + 112, hz - 36), fill=mix(sm, (20, 20, 24), 0.25))      # God Engine shadow (R1)
    d.rectangle((x + 88, hz - 70, x + 120, hz - 60), fill=mix(sm, (20, 20, 24), 0.25))
    # ground: frost far, warm fan near the engine
    for yy in range(hz, y + TH):
        t = (yy - hz) / (y + TH - hz)
        d.line((x, yy, x + TW, yy), fill=mix(mix(gnd, FROST, 0.35), gnd, t))
    d.ellipse((x + 60, hz + 40, x + TW - 60, y + TH + 70), fill=mix(gnd, (196, 168, 130), 0.18))  # thawed fan
    # the engine: small stepped pyramid, fire only in the mouths
    cx, base = x + TW // 2, hz + 70
    for i, (w2, h2) in enumerate(((78, 18), (58, 16), (38, 14), (20, 12))):
        b = base - sum(v for _, v in ((78, 18), (58, 16), (38, 14), (20, 12))[:i])
        d.rectangle((cx - w2, b - h2, cx + w2, b), fill=mix(STONE, gnd, 0.35 + 0.08 * i))
    for mx in (-30, 0, 30):
        d.rectangle((cx + mx - 4, base - 10, cx + mx + 4, base - 3), fill=FIRE)
    # enemy lights at night: Siphon lanterns, one Glowplug tell
    if k >= 3:
        for (lx, ly) in ((x + 50, hz + 100), (x + 320, hz + 92)):
            d.ellipse((lx - 4, ly - 4, lx + 4, ly + 4), fill=hx("#FFB04A"))
        d.ellipse((x + 268, y + TH - 46, x + 280, y + TH - 34), fill=hx("#FF7040"))
    d.rectangle((x - 2, y + TH + 1, x + TW + 2, y + TH + 90), fill=(34, 34, 36))      # clip the fan
    d.rectangle((x, y, x + TW, y + TH), outline=(20, 20, 20), width=2)
    d.text((x + 10, y + 8), name, font=F(22, True), fill=WHITE if k >= 2 else (30, 30, 30))
    # value strip under the thumb
    for j, (lab, c) in enumerate((("top", top), ("horizon", hor), ("fog", fog), ("ground", gnd))):
        sx = x + j * 94
        d.rectangle((sx, y + TH + 10, sx + 88, y + TH + 44), fill=c)
        d.text((sx, y + TH + 47), lab, font=F(13), fill=GREY)
        d.text((sx, y + TH + 63), "#%02X%02X%02X" % c, font=F(13), fill=GREY)
d.text((X0, Y0 + TH + 86), "Every state: fire only in the engine mouths; the Cold Smoke wall on the horizon with the God Engine shadow (R1); frost beyond the thawed south fan.",
       font=F(16), fill=GREY)

# material families
FAM = [
    ("Ancient (the god, temples)", [("stone", "#8A8070"), ("cast iron", "#5C5852"), ("bronze", "#A57A3E"), ("bronze dark", "#7A5A30"),
                                    ("aged brass", "#B08A48"), ("burnished", "#D8A24A"), ("verdigris", "#6F8A72")]),
    ("The Master's work", [("steel", "#6B6E78"), ("steel hi", "#8E9199"), ("steel lo", "#4C4F57"), ("blued", "#4E5A6E"),
                           ("belt", "#55575C"), ("yours", "#F2B226"), ("working", "#5ED16A")]),
    ("Enemies", [("hide", "#6A2E28"), ("Knocker", "#7A3A2E"), ("worn plate", "#8A4A3A"), ("recess", "#4A2620"),
                 ("lantern", "#FFB04A"), ("tell", "#FF7040"), ("danger (Knocker)", "#FF3B2E")]),
    ("Heat and light", [("ember", "#FF7A26"), ("engine fire", "#FF7A2E"), ("white heat", "#FFD98A"), ("top blue", "#73B3FF"),
                        ("hot crack", "#FF5A2E"), ("eye (Glowplug)", "#B8452E"), ("eye (Siphon)", "#F2F0E6")]),
    ("Ground and weather", [("dust", "#7A6C5A"), ("sand", "#9E8F73"), ("rock", "#5F5A54"), ("frost cap", "#D8DCE0"),
                            ("smoke band", "#6B5A4A"), ("wrecked", "#5E4E44"), ("coal", "#4A4A4E")]),
]
y0 = 540; cw = 380
for k, (title, sw) in enumerate(FAM):
    x = X0 + k * (cw + 14)
    d.text((x, y0), title, font=F(20, True), fill=ORANGE)
    for j, (lab, h) in enumerate(sw):
        yy = y0 + 34 + j * 64
        d.rectangle((x, yy, x + 120, yy + 54), fill=hx(h), outline=(18, 18, 18))
        d.text((x + 132, yy + 6), lab, font=F(17, True), fill=WHITE)
        d.text((x + 132, yy + 30), h, font=F(15), fill=GREY)

RULES = [
    "LOCKED  Nothing the player looks at is darker than #404040 (value 0.25), night included.",
    "LOCKED  Warm red = hostile. Danger red #FF3B2E is the Knocker's alone. \"Yours\" yellow #F2B226 is the player's alone.",
    "LOCKED  Light only from heat: engine mouths, lanterns, the tell. No glow from below.",
    "PROPOSED  Brass and bronze belong to the Ancients; the Master's machines never get brass trim. Bronze stays darker than the lever box brass.",
    "PROPOSED  Frost is capped at #D8DCE0, so frost never out-shines a night sky. Deep night values come from the night mockup.",
]
for i, t in enumerate(RULES):
    tag, rest = t.split("  ", 1)
    yy = 1018 + i * 52
    d.text((X0, yy), tag, font=F(19, True), fill=ORANGE if tag == "LOCKED" else (120, 200, 255))
    d.text((X0 + 130, yy), rest, font=F(19), fill=WHITE)
img.save(OUT); print("wrote", OUT)
