# Art, 2026-12-03: CROWN OPTIONS v01, the centre post made partly see-through (director note on grey box v02: "too closed in").
# Run after tools/blender/make_art_engine_greybox_v03.py (renders ART_EngineGreyBox_crown<k>_<tp|close>_v03.png):
#   python tools/art2d/compose_engine_crown_options_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "art", "engine_greybox", "engine_crown_options_v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
OPTS = [("A", "RIB CAGE", "12 flat ribs and 3 hoops round the beam.",
         "+ Most open: the light comes out in tall stripes\n+ Simple, strong silhouette from far off\n- Reads a little like a cage or a fence", "ART PICK"),
        ("B", "WINDOW SLOTS", "The v02 pipe, cut with 3 rows of 8 tall windows.",
         "+ Keeps the solid pipe the director liked\n+ The sleeve slides over the middle row\n- The least light out; closest to 'closed in'", ""),
        ("C", "TAPERED LOUVRES", "Wide at the base (5.2 m), narrowing to the pipe at 4 m up;\nstacked rings with open gaps between them.",
         "+ Heavy base, reads as part of the pyramid\n+ Light spills out in flat bands, like a stove\n- More parts; the sleeve rides on the top part only", ""),
        ("D", "LATTICE", "Diamond bracing between 3 hoops.",
         "+ Reads as built steel, a riveted tower\n+ Light all round in small diamonds\n- Busy up close; thin bars get lost far off", "")]
CW, CH = 1180, 738; CH2 = 738; PAD = 24; HEAD = 190; TXH = 250
W = PAD + 4 * (CW + PAD); H = HEAD + 50 + CH + PAD + CH2 + PAD + TXH + 70
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "CROWN OPTIONS v01: the centre post made partly see-through, light from inside", font=F(56, True), fill=AMB)
d.text((PAD, 96), "Director's note on grey box v02: the post is 'too closed in'. All 4 options in the SHIFT state: beam lit, light spilling out "
       "between the parts. Same governor (4 balls, sleeve, collar, cap) on every option.", font=F(28), fill=TXT)
d.text((PAD, 136), "No glow from below (L14): the lights sit INSIDE the post, 1.6 to 7.2 m above the 13.2 m pyramid top. "
       "Dusk sky here only so the light reads; Blender Eevee grey box. Art, 2026-12-03. DRAFT D3.", font=F(28, True), fill=TXT)
for i, (k, name, what, pros, tag) in enumerate(OPTS):
    x = PAD + i * (CW + PAD); y = HEAD
    d.text((x, y), "%s  %s" % (k, name), font=F(40, True), fill=AMB)
    if tag:
        tw = d.textlength(tag, font=F(26, True)) + 20
        d.rectangle((x + CW - tw, y + 4, x + CW, y + 42), fill=AMB); d.text((x + CW - tw + 10, y + 9), tag, font=F(26, True), fill=(20, 20, 20))
    y += 50
    sheet.paste(Image.open(os.path.join(RD, "ART_EngineGreyBox_crown%s_tp_v03.png" % k)).convert("RGB").resize((CW, CH), Image.LANCZOS), (x, y))
    d.text((x + 12, y + 10), "third person, ground, eye height (2 Masters on the stair)", font=F(22, True), fill=TXT)
    y += CH + PAD
    sheet.paste(Image.open(os.path.join(RD, "ART_EngineGreyBox_crown%s_close_v03.png" % k)).convert("RGB").resize((CW, CH2), Image.LANCZOS), (x, y))
    d.text((x + 12, y + 10), "closer: a Master's eye on step 2 (6.6 m)", font=F(22, True), fill=TXT)
    y += CH2 + PAD
    d.multiline_text((x, y), what, font=F(26, True), fill=TXT, spacing=6); y += 36 * (what.count("\n") + 1) + 10
    d.multiline_text((x, y), pros, font=F(25), fill=DIM, spacing=8)
d.text((PAD, H - 50), "Art's pick: A (ribs), the most light out with the plainest shape. Mix to try next: A's ribs on C's wide base. "
       "Model: tools/blender/make_art_engine_greybox_v03.py.", font=F(26), fill=TXT)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
