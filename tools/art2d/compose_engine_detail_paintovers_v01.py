# Art, 2026-12-03: ENGINE DETAIL PAINT-OVERS v01 (Job 2). The locked grey box v07 at 19.5 m towers, 3 standard views,
# painted over by Codex in 3 detail directions (Ancient stone + dark bronze, heavy cast iron, the mix), each with the Art pass.
# Blender stays the master for shape: the paint-overs design surface detail only.
# Run after the Art pass:  python tools/art2d/compose_engine_detail_paintovers_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
AP = os.path.join(ROOT, "reports", "art", "codex", "engine")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine detail paint-overs v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)

VIEWS = [("thirdp", "FROM THE GROUND (third person)"), ("pulpit", "FROM THE PULPIT"), ("far", "FAR FRONT, 110 m")]
ROWS = [("base", "THE LOCKED SHAPE: grey box v07, towers 19.5 m (Blender, Eevee). Shape master: the paint-overs change no outline."),
        ("a", "A  ANCIENT STONE + DARK BRONZE: carved stone blocks worn smooth, circles and plus signs; bronze crown, balls, caps and bands"),
        ("b", "B  HEAVY CAST IRON: flanged iron tower sections, bolt rows, cast ribs; plain stone steps with iron edges; rust and soot"),
        ("c", "C  THE MIX: old carved stone and bronze, repaired with bolted cast iron plates, straps, caps and hoops")]
NOTE = {("a", "thirdp"): "Codex painted the coats yellow: coats stay dark, the stripe band only",
        ("b", "thirdp"): "Codex painted the coats yellow: coats stay dark, the stripe band only",
        ("b", "far"): "Drift: fluted tower tops and a lost step; the grey box shape wins",
        ("a", "far"): "Glyph rows: some marks drift from circles and plus signs; hold to D8",
        ("c", "far"): "Art pick: stone + bronze vs bolted iron reads even at 110 m"}
PAD, HEAD, CW, CH = 24, 230, 1100, 733
W = PAD + 3 * (CW + PAD)
H = HEAD + len(ROWS) * (44 + CH + PAD) + 160
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE DETAIL PAINT-OVERS v01: 3 directions on the locked grey box   (Codex base + Art pass)", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 96),
    "LOCKED: crown E +25% (11.88 m, top 25.07 m), pick 4 towers at 19.5 m, the beam and the Governor balls, on the signed v05 base. Blender is the master for shape; these pictures design DETAIL only.\n"
    "Concept gallery look (Plainwork dropped). Each paint-over is Codex over our own render, then Art's PS2 pass (texel 2 px). Codex redraws freely, so where an outline drifted, the grey box wins.\n"
    "The director picks one direction (or a mix of parts); Art builds it back into Blender as modules and textures.", font=F(27), fill=TXT, spacing=8)

def tile(row, v):
    if row == "base":
        return Image.open(os.path.join(RD, "ART_EngineGreyBox_t195_%s_v07.png" % v)).convert("RGB")
    return Image.open(os.path.join(AP, "codex_engine_detail_%s_%s_artpass_v01.png" % (row, v))).convert("RGB")

y = HEAD
for row, title in ROWS:
    d.text((PAD, y), title, font=F(30, True), fill=AMB)
    for i, (v, vt) in enumerate(VIEWS):
        x = PAD + i * (CW + PAD)
        im = tile(row, v); s = min(CW / im.width, CH / im.height)
        im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
        d.rectangle((x, y + 44, x + CW - 1, y + 44 + CH - 1), fill=(24, 24, 26))
        sheet.paste(im, (x + (CW - im.width) // 2, y + 44 + (CH - im.height) // 2))
        t = vt if row == "base" else "%s   Codex base + Art pass" % vt
        tw = d.textlength(t, font=F(24, True))
        d.rectangle((x + 8, y + 52, x + 22 + tw, y + 88), fill=(20, 20, 22))
        d.text((x + 15, y + 56), t, font=F(24, True), fill=TXT)
        n = NOTE.get((row, v))
        if n:
            nw = d.textlength(n, font=F(22, True))
            d.rectangle((x + 8, y + 44 + CH - 44, x + 22 + nw, y + 44 + CH - 8), fill=(20, 20, 22))
            d.text((x + 15, y + 44 + CH - 40), n, font=F(22, True), fill=AMB)
    y += 44 + CH + PAD
READ = ("READ: Art's pick is C, the mix. It tells the story (an Ancient machine the Master is repairing), and the smooth stone and bronze against the rough bolted iron read from the ground, from the Pulpit and at 110 m.\n"
        "B reads as one dark iron mass, and from far the crown blends into the towers. A is calm and the bronze crown reads, but the body is all one stone, with little to catch the eye close up.\n"
        "Towers at 19.5 m: in all 3 paint-overs the wide caps still stand clear of the side frames, so the height reads; the grey box makes it look worse than it is.\n"
        "Codex base + Art pass (texel 2 px), Art, 2026-12-03. Prompts ED A/B/C in the Art source log. Idea only: nothing here goes into the game until it is built back in Blender.")
d.multiline_text((PAD, H - 145), READ, font=F(25), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
