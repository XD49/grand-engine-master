# Art, 2026-12-03: DETAIL SCALE AND RUIN TEST v01 (design language Step B).
# One corner of the LOCKED engine (grey box v07, towers 19.5 m, Blender Eevee) painted over by Codex:
# 3 detail scales (rows) x 3 ruin levels (columns), each with 1.8 m people for scale, plus one shot from 110 m.
# Blender stays the master for shape: the paint-overs test detail SIZE and WEAR only.
# Run after the Art pass:  python tools/art2d/compose_detail_scale_ruin_test_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
AP = os.path.join(ROOT, "reports", "art", "codex", "design_language")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Detail scale and ruin test v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)

COLS = [("light", "RUIN: LIGHT (weathered, whole)"), ("heavy", "RUIN: HEAVY (cracked, blocks fallen)"),
        ("patched", "RUIN: COLLAPSED + PATCHED by the Master")]
ROWS = [("s1", "S1  COARSE (the v01 scale, a control): 1 m blocks, 40 cm glyph rows, 30 cm bolt heads"),
        ("s2", "S2  THE RULE: 2 m courses, 3-5 m blocks, ONE 2.5 m glyph per face, bronze bands 60 cm+, 3 cm rivets"),
        ("s3", "S3  MONUMENTAL: 4 m courses, blocks up to 8 m, one 5 m glyph, broad bronze bands, almost smooth")]
NOTE = {("s1", "light"): "Toy: 30 cm bolt heads ring every cap; the engine shrinks",
        ("s1", "heavy"): "Glyph wallpaper: reads as a tiled model, not a ruin",
        ("s1", "patched"): "Busy everywhere: the Master's steel gets lost",
        ("s2", "light"): "One glyph per face reads; tower stones still drawn too small",
        ("s2", "heavy"): "Drift: fluted tower shafts; the grey box wins",
        ("s2", "patched"): "ART PICK: big stone + one glyph, thin steel tells the story",
        ("s3", "light"): "Calm and huge, but almost blank close up",
        ("s3", "heavy"): "Best ruin read: corner fallen, ice in the cracks",
        ("s3", "patched"): "Strong; steel plates over broad bronze bands",
        ("far", "s2"): "Drift: crown redrawn, people too big; read the wear, not the shape"}
PAD, CW, CH = 24, 1100, 733
W = PAD + 3 * (CW + PAD)
HEAD = 240
TOPH = 44 + CH + PAD
H = HEAD + TOPH + len(ROWS) * (44 + CH + PAD) + 190
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "DETAIL SCALE AND RUIN TEST v01: one corner of the locked engine   (Codex base + Art pass)", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 96),
    "Answers the director on paint-overs v01: \"rivets and details that big make the engine look like a toy\" and \"it looks too new, not a ruined engine\".\n"
    "Same locked shape in every picture (grey box v07, towers 19.5 m). The 1.8 m figures are the ruler: detail size against a person is what tells the eye how big the engine is.\n"
    "Rows = how big the detail is. Columns = how ruined. Stone + dark bronze (the director liked it); Master's repairs in plain grey steel; coats dark, stripe band only.", font=F(27), fill=TXT, spacing=8)

def put(im, x, y, label, note=None):
    s = min(CW / im.width, CH / im.height)
    im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
    d.rectangle((x, y, x + CW - 1, y + CH - 1), fill=(24, 24, 26))
    sheet.paste(im, (x + (CW - im.width) // 2, y + (CH - im.height) // 2))
    tw = d.textlength(label, font=F(24, True))
    d.rectangle((x + 8, y + 8, x + 22 + tw, y + 44), fill=(20, 20, 22)); d.text((x + 15, y + 12), label, font=F(24, True), fill=TXT)
    if note:
        nw = d.textlength(note, font=F(22, True))
        d.rectangle((x + 8, y + CH - 44, x + 22 + nw, y + CH - 8), fill=(20, 20, 22)); d.text((x + 15, y + CH - 40), note, font=F(22, True), fill=AMB)

ld = lambda p: Image.open(p).convert("RGB")
y = HEAD
d.text((PAD, y), "THE BASE (Blender grey box, the locked shape) and THE 110 m CHECK", font=F(30, True), fill=AMB)
put(ld(os.path.join(RD, "ART_EngineCorner_corner_v01.png")), PAD, y + 44, "CORNER, eye height: grey box v07 at 19.5 m (Eevee)")
put(ld(os.path.join(RD, "ART_EngineCorner_far_v01.png")), PAD + (CW + PAD), y + 44, "FAR FRONT 110 m: grey box v07 (Eevee)")
put(ld(os.path.join(AP, "codex_corner_far_s2_heavy_artpass_v01.png")), PAD + 2 * (CW + PAD), y + 44,
    "110 m: S2 + HEAVY ruin   Codex base + Art pass", NOTE.get(("far", "s2")))
y += TOPH
for row, title in ROWS:
    d.text((PAD, y), title, font=F(30, True), fill=AMB)
    for i, (col, ct) in enumerate(COLS):
        put(ld(os.path.join(AP, "codex_corner_%s_%s_artpass_v01.png" % (row, col))), PAD + i * (CW + PAD), y + 44,
            "%s   Codex base + Art pass" % ct, NOTE.get((row, col)))
    y += 44 + CH + PAD
READ = ("READ: the detail size against the 1.8 m people is what sets the scale. S1 (the v01 scale) turns the engine into a toy in all 3 columns; S2 and S3 make it huge again.\n"
        "ART PICK: S2 THE RULE + COLLAPSED AND PATCHED, with S3's broad plain bronze bands and smoother tower shafts. One big glyph per face, courses taller than a person, and the Master's\n"
        "thin grey steel, straps and cribbing on a fallen corner: one look says 'ancient ruin, being repaired'. HEAVY is the default wear for the rest of the engine; LIGHT looks too new (the director's note).\n"
        "Codex redraws freely: fluted towers (S2 heavy) and the far crown are drift; the grey box shape wins. Codex base + Art pass (texel 2 px), Art, 2026-12-03. Prompts CS_* in the Art source log.")
d.multiline_text((PAD, H - 175), READ, font=F(25), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
