"""World Book ch 7 (Look), Art sheet v03: the look at a glance. Office Art Director, 2026-12-03 (v03: the 12-03 metal order, Ancient stone and iron, then dark bronze, brass only where hands wear it; v02: floor #383838 and amber lanterns DECIDED 12-02). v01, v02 kept. Pillow only, no GPU.
Row 1: value check of the whole palette against the #383838 floor (v02) | the four material families and how they meet.
Row 2: the PS2 texture method (chain + the existing 'how a texture is made' picture) | density numbers | light rules.
Row 3: the sheet index: every place and creature sheet, with its status.
Run: python tools/art2d/draw_ch7_look_v03.py
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
IMG = os.path.join(ROOT, "reports", "board", "img")
OUT = os.path.join(IMG, "Art - Ch7 look at a glance v03.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
W, H = 2000, 2400
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
def lum(c):  # relative luminance in sRGB value terms (Rec.709 weights on gamma values, good enough for a value check)
    return (0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]) / 255

d.text((24, 14), "World Book ch 7: the look at a glance, Art sheet v03 (2D)", font=F(32, True), fill=ORANGE)
d.text((24, 54), "One page that every other sheet obeys. Palette values: World palette v01 (ch 1). Locked rules in white, PROPOSED in blue.", font=F(16), fill=GREY)

# ---------- row 1 left: value check ----------
Y1 = 96
FLOOR = 0.22  # #383838, DECIDED director 12-02 (was 0.25 = #404040)
d.text((24, Y1), "1  Value check: every palette colour as grey, against the #383838 floor (DECIDED, director 12-02)", font=F(20, True), fill=ORANGE)
FAM = [("Ancient", ["#8A8070", "#5C5852", "#6E5236", "#5A4230", "#86673F", "#B08A48", "#6F8A72"]),
       ("Master", ["#6B6E78", "#8E9199", "#4C4F57", "#4E5A6E", "#55575C", "#F2B226", "#5ED16A"]),
       ("Enemies", ["#6A2E28", "#7A3A2E", "#8A4A3A", "#4A2620", "#FFB04A", "#FF7040", "#FF3B2E"]),
       ("Heat/light", ["#FF7A26", "#FF7A2E", "#FFD98A", "#73B3FF", "#FF5A2E", "#B8452E"]),
       ("Ground", ["#7A6C5A", "#9E8F73", "#5F5A54", "#D8DCE0", "#6B5A4A", "#5E4E44", "#4A4A4E"])]
bx, by, bw, bh = 24, Y1 + 34, 1060, 380
d.rectangle((bx, by, bx + bw, by + bh), fill=(28, 28, 30))
floor_y = by + bh - 20 - int(FLOOR * (bh - 50))
cx = bx + 20
for name, cols in FAM:
    d.text((cx, by + bh - 18), name, font=F(13, True), fill=WHITE)
    for c in cols:
        col = hx(c); v = lum(col); top = by + bh - 20 - int(v * (bh - 50))
        g = int(v * 255)
        d.rectangle((cx, top, cx + 22, by + bh - 22), fill=(g, g, g))
        d.rectangle((cx, top - 10, cx + 22, top - 2), fill=col)
        if v < FLOOR: d.rectangle((cx - 2, top - 12, cx + 24, by + bh - 20), outline=(255, 80, 60), width=2)
        cx += 27
    cx += 26
d.line((bx, floor_y, bx + bw, floor_y), fill=(255, 90, 70), width=2)
d.text((bx + bw - 330, floor_y - 22), "floor: value 0.22 (#383838), was #404040", font=F(14, True), fill=(255, 120, 100))
low = [c for _, cols in FAM for c in cols if lum(hx(c)) < FLOOR]
d.multiline_text((24, by + bh + 8),
    "Bar height = brightness. Red box = below the floor as a flat albedo: %s.\n"
    "These are only allowed in recesses and small parts (enemy recess, Siphon body under its lantern), never as a big face; at night the\n"
    "light rig lifts them, the albedo never goes darker. Rule (DECIDED, director 12-02): floor lowered from #404040 to #383838, so the raider body #6A2E28 passes as it is." % ", ".join(low),
    font=F(14), fill=WHITE, spacing=4)

# ---------- row 1 right: material families ----------
MX = 1110
d.text((MX, Y1), "2  Four material families, and where they meet", font=F(20, True), fill=ORANGE)
rows = [("Ancient structure", "stone + cast iron", ["#8A8070", "#5C5852", "#6E6862"], "steps, walls, towers; huge and plain; cut C script"),
        ("Ancient holy/working", "dark bronze (brass only where hands wear it)", ["#6E5236", "#5A4230", "#86673F", "#B08A48"], "wheels, grates, crown in bronze; brass on grips and the Lectern only"),
        ("The Master's", "bolted steel", ["#6B6E78", "#8E9199", "#F2B226", "#1E1E1E"], "every build: plates, bolts, welds, hazard stripes"),
        ("Raiders'", "rust + stolen scrap", ["#6A2E28", "#8A4A3A", "#4E5A6E", "#A39784"], "hoses, pistons, sacks, lantern glass; spikes, asymmetry")]
for i, (fam, what, cols, use) in enumerate(rows):
    y = Y1 + 34 + i * 74
    d.rectangle((MX, y, 1976, y + 66), fill=(46, 46, 50))
    for k, c in enumerate(cols): d.rectangle((MX + 8 + k * 34, y + 8, MX + 38 + k * 34, y + 58), fill=hx(c))
    d.text((MX + 160, y + 8), fam + ": " + what, font=F(16, True), fill=WHITE)
    d.text((MX + 160, y + 34), use, font=F(14), fill=GREY)
y = Y1 + 34 + 4 * 74 + 6
d.multiline_text((MX, y), "Meeting rules (PROPOSED, ch 2 + ch 3 Art):\n1. Never two families on one part.\n2. Steel is BOLTED ONTO stone (yellow/black band at the join), never carved into it.\n3. The Master never uses the Ancients' bronze or brass; raiders never use clean steel or Ancient shapes.\n4. Ancient = huge and plain; the Master's = small, steel and busy.",
                 font=F(15), fill=BLUE, spacing=5)

# ---------- row 2: PS2 method | density | light ----------
Y2 = Y1 + 34 + bh + 90
d.text((24, Y2), "3  The PS2 texture method (LOCKED round 4 + full set at 'between' grime)", font=F(20, True), fill=ORANGE)
chain = ["real photo", "graded to palette", "baked light", "painted detail", "128 px/m", "16 colours", "point filter", "baked dirt map"]
x = 24
for i, t in enumerate(chain):
    w = d.textlength(t, font=F(15, True)) + 20
    d.rounded_rectangle((x, Y2 + 36, x + w, Y2 + 70), radius=6, fill=(60, 52, 40), outline=ORANGE)
    d.text((x + 10, Y2 + 44), t, font=F(15, True), fill=WHITE); x += w + 6
    if i < len(chain) - 1: d.text((x - 4, Y2 + 42), ">", font=F(18, True), fill=ORANGE); x += 12
src = Image.open(os.path.join(IMG, "Art - PS2 calib v2 how a texture is made.png")).convert("RGB")
src.thumbnail((760, 620)); img.paste(src, (24, Y2 + 84)); d = ImageDraw.Draw(img)
d.text((24, Y2 + 88 + src.size[1]), "From 'PS2 calib v2 how a texture is made' (locked method).", font=F(13), fill=GREY)
fs = Image.open(os.path.join(IMG, "Art - PS2 texture full set.png")).convert("RGB")
fs.thumbnail((560, 360)); img.paste(fs, (800, Y2 + 84)); d = ImageDraw.Draw(img)
d.text((800, Y2 + 88 + fs.size[1]), "The engine full set (LOCKED look).", font=F(13), fill=GREY)
TX = 1390
d.text((TX, Y2 + 84), "Density (LOCKED art-density)", font=F(17, True), fill=WHITE)
tab = [("", "texels", "curves", "creatures"), ("stage 0", "flat colour", "1 v/m", "-"), ("stage 1", "64 px/m", "2 v/m", "4 v/m"), ("stage 2", "128 px/m", "3 v/m", "4 v/m")]
for r, row in enumerate(tab):
    for k, cell in enumerate(row):
        d.text((TX + k * 145, Y2 + 114 + r * 26), cell, font=F(15, r == 0 or k == 0), fill=WHITE if r else GREY)
d.multiline_text((TX, Y2 + 230), "- close-only things (player, lever box): stage 2\n- far props: may drop to 32 px/m\n- nearest filter, mipmaps on\n- one chamfer, no smoothing; cylinders 6-16 sides\n- grime starts at an element (ledge, clamp, vent);\n  baked per model, never a floating decal\n- metallic 0.5-0.8 so steel never mirrors black",
                 font=F(15), fill=WHITE, spacing=5)
d.text((TX, Y2 + 430), "Light (LOCKED)", font=F(17, True), fill=WHITE)
d.multiline_text((TX, Y2 + 458), "- light only from heat: mouths, vents, lanterns,\n  the tell, the beam; no glow from below\n- fire is the colour: the world is greys, umbers\n  and steel; bright = fire, ore, beam, enemy light\n- one warm key + one cool fill + soft fog\n- bloom on fire and beam only\n- 4 sky states + deep night (palette v2)",
                 font=F(15), fill=WHITE, spacing=5)
d.text((TX, Y2 + 640), "DECIDED (director 12-02): Siphon lanterns amber #FFB04A,", font=F(15), fill=WHITE)
d.text((TX, Y2 + 662), "never the tell orange #FF7040.", font=F(15), fill=WHITE)

# ---------- row 3: sheet index ----------
Y3 = Y2 + 770
d.text((24, Y3), "4  Sheet index: every place and creature (ch 7 points to these; one sheet per subject)", font=F(20, True), fill=ORANGE)
IDX = [("Art - Ch1 key image v01.png", "Home at dusk (key image)", "ch 1, paint-over v02 s11"),
       ("Art - World palette v01.png", "World palette", "ch 1, LOCKED + PROPOSED"),
       ("Art - Ch2 history and the Ancients v02.png", "Five ages + styles A/B/C", "ch 2, DRAFT"),
       ("Art - Ch3 the Grand Engine v02.png", "The Grand Engine", "ch 3, DRAFT"),
       ("Art - Ch4 places v02.png", "Regions, court, Gasket", "ch 4, DRAFT"),
       ("Art - Ch5 creatures v02.png", "Line-up, swarm, Knocker, nest", "ch 5, DRAFT"),
       ("Art - Glowplug s1 v02.png", "Glowplug stage 1", "ch 5a, Eevee"),
       ("Art - Frost crust step 5 ore patches.png", "Frozen ore patches", "LOCKED, in game")]
tw, th = 470, 300
for i, (f, t, st) in enumerate(IDX):
    c, r = i % 4, i // 4
    x, y = 24 + c * (tw + 18), Y3 + 36 + r * (th + 70)
    im = Image.open(os.path.join(IMG, f)).convert("RGB"); im.thumbnail((tw, th))
    d.rectangle((x, y, x + tw, y + th), fill=(24, 24, 26)); img.paste(im, (x + (tw - im.size[0]) // 2, y + (th - im.size[1]) // 2)); d = ImageDraw.Draw(img)
    d.text((x, y + th + 6), t, font=F(16, True), fill=WHITE); d.text((x, y + th + 28), st, font=F(13), fill=GREY)
yy = Y3 + 36 + 2 * (th + 70)
d.text((24, yy), "Still missing (GAPS): Siphon s1, Knocker s1, the Master, points of interest sheet, the Cold Smoke edge, a 3D court top view. All need a GPU clearance.", font=F(15), fill=BLUE)
img = img.crop((0, 0, W, yy + 36)); img.save(OUT); print("wrote", OUT, img.size)
