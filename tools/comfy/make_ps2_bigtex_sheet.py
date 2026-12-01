# Board sheet for art-ps2-try revise (round 7): big-object texture test + material set. Art, 2026-12-01.
# Run: python tools/comfy/make_ps2_bigtex_sheet.py   (after tools/blender/make_ps2_bigtex.py)
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(p, w, h): return Image.open(p).convert("RGB").resize((w, h), Image.NEAREST)
def cap(d, xy, t, s=18, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)

# 1. the test
img = Image.new("RGB", (1600, 900), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Yes: big objects can carry detail that exists only in the texture (test on the engine's SE corner)", font=F(26), fill=ORANGE)
W, H = 640, 361
for r, n in enumerate(("close", "iso")):
    for c, (tag, t) in enumerate((("A_tiles", "Today: one 1 m tile repeated"), ("B_sheets", "New: 4 m painted detail sheets"))):
        x, y = 6 + c * (W + 6), 52 + r * (H + 8)
        img.paste(ld(os.path.join(C, "bigtex", "BT_%s_%s_v13.png" % (n, tag)), W, H), (x, y)); cap(d, (x + 10, y + 8), t, 18, ORANGE if c else TXT)
x0 = 1300
d.text((x0, 54), "The 3 test sheets", font=F(19), fill=ORANGE)
img.paste(ld(os.path.join(C, "tex", "v13", "SHEET_step.png"), 140, 140), (x0, 84)); d.text((x0 + 148, 90), "step wall", font=F(16), fill=TXT)
d.text((x0 + 148, 112), "4 x 4 m", font=F(15, False), fill=GREY)
img.paste(ld(os.path.join(C, "tex", "v13", "SHEET_tower.png"), 140, 280), (x0, 236)); d.text((x0 + 148, 242), "tower", font=F(16), fill=TXT)
d.text((x0 + 148, 264), "4 x 8 m", font=F(15, False), fill=GREY)
img.paste(ld(os.path.join(C, "tex", "v13", "SHEET_steel.png"), 140, 140), (x0, 528)); d.text((x0 + 148, 534), "steel", font=F(16), fill=TXT)
d.text((x0 + 148, 556), "4 x 4 m", font=F(15, False), fill=GREY)
for j, t in enumerate(("Same pixel size (128 px/m),", "same 16 colours, same dirt.", "The sheet is 4 m, not 1 m,",
                       "so it can paint blocks, rivets,", "vents, bands, a hatch, runes,", "with no extra polygons.")):
    d.text((x0, 690 + j * 28), t, font=F(17, False), fill=TXT)
img.save(os.path.join(IMG, "Art - PS2 big-object texture test.png"))

# 2. the material set
img = Image.new("RGB", (1600, 900), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Material set to translate the look onto every model (proposal)", font=F(28), fill=ORANGE)
d.text((16, 58), "1. Base tiles: 1 m, 128 px, repeat anywhere (small parts, floors, creatures)", font=F(21), fill=TXT)
tiles = [("stone", "P_stone_albedo", "v11", "have"), ("rock", "P_rock_albedo", "v11", "have"), ("frost", "P_frost_albedo", "v11", "have"),
         ("forged steel", "P_steel_albedo", "v11", "have"), ("dark iron", "P_liner_albedo", "v11", "have"), ("scrap", "P_scrap_albedo", "v11", "have"),
         ("hide", "P_Hide_albedo", "v11", "have"), ("ruin stone", None, None, "new"), ("blued steel", None, None, "new"),
         ("brass", None, None, "new"), ("ground ash", None, None, "new"), ("brick", None, None, "new")]
for i, (n, f, v, st) in enumerate(tiles):
    x, y = 16 + i * 131, 92
    p = os.path.join(C, "tex", v, f + ".png") if f else None
    if p and os.path.exists(p): img.paste(ld(p, 120, 120), (x, y))
    else: d.rectangle([x, y, x + 120, y + 120], outline=GREY, width=2); d.text((x + 34, y + 50), "new", font=F(18), fill=GREY)
    d.text((x, y + 126), n, font=F(15), fill=TXT)
d.text((16, 270), "2. Detail sheets: 4 m wide, 512 px, same 128 px/m (any face wider than about 3 m)", font=F(21), fill=TXT)
sh = [("temple step wall", "SHEET_step", 140), ("tower wall", "SHEET_tower", 140), ("forged steel", "SHEET_steel", 140),
      ("machine housing", None, 140), ("factory wall", None, 140), ("apex crown", None, 140)]
for i, (n, f, w) in enumerate(sh):
    x, y = 16 + i * 200, 304; hgt = 140
    if f: img.paste(ld(os.path.join(C, "tex", "v13", f + ".png"), w, hgt), (x, y)); s = "tested"
    else: d.rectangle([x, y, x + w, y + hgt], outline=GREY, width=2); d.text((x + 44, y + 60), "new", font=F(18), fill=GREY); s = "new"
    d.text((x, y + hgt + 6), n, font=F(15), fill=TXT); d.text((x, y + hgt + 26), s, font=F(14, False), fill=ORANGE if s == "tested" else GREY)
d.text((16, 500), "3. Trims: 4 m x 0.5 m strips for edges and bands", font=F(21), fill=TXT)
for i, n in enumerate(("rune frieze", "rivet band", "heat band (glows when hot)", "worn edge lip")):
    x = 16 + i * 300; d.rectangle([x, 534, x + 270, 568], outline=GREY, width=2); d.text((x + 8, 576), n, font=F(15), fill=TXT)
for j, t in enumerate(("Packed into 3 atlases per area (tiles, sheets + trims, glow), so the engine stays at about 3 materials (few draw calls).",
                       "Every texture is made the same way: real photo, graded, baked light, painted detail, shrunk to 128 px/m, 16 colours,",
                       "point-filtered, then the per-model baked dirt map on top. That way every model shares the approved look.",
                       "Next if approved: make the 5 new tiles, 3 new sheets and 4 trims, then re-run the 'other models' test (engine, buildings, Home).")):
    d.text((16, 630 + j * 34), t, font=F(19, False), fill=TXT)
img.save(os.path.join(IMG, "Art - PS2 material set.png"))
print("done")
