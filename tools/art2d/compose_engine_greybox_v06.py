# Art, 2026-12-03: ENGINE GREY BOX v06 sheet: pick 4 towers + crown E at 3 heights (v05, +25%, +50%).
# Run after tools/blender/make_art_engine_greybox_v06.py (and its v06b pass):  python tools/art2d/compose_engine_greybox_v06.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine grey box v06.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
NUM = json.load(open(os.path.join(RD, "ART_EngineGreyBox_numbers_v06.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)

PAD, HEAD, CW, CH = 24, 300, 1000, 625
W = PAD + 3 * (CW + PAD)
ROWS = [("thirdp", "v06b", "FROM THE GROUND (third person, v05 camera aimed higher)"),
        ("pulpit", "v06b", "FROM THE PULPIT (v05 camera aimed higher)"),
        ("far", "v06", "FAR FRONT, 110 m, eye height"),
        ("farbeam", "v06", "FAR FRONT, 110 m, beam on (shift): does the beam still read?"),
        ("sil", "v06", "FAR FRONT SILHOUETTE, all black (blue = 1.8 m Masters): do towers and crown fight?")]
H = HEAD + len(ROWS) * (44 + CH + PAD) + 100
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE GREY BOX v06: pick 4 towers + crown E taller   (Blender, Eevee)", font=F(56, True), fill=AMB)
T = NUM["tower"]
d.multiline_text((PAD, 96),
    "Director: \"keep crown E and take pick 4's tall towers\" + \"the crown can be higher as well, but same design\". Base = the SIGNED v05 at 1.25x, unchanged.\n"
    "TOWERS (DRAFT, pick 4): same 4 corners (8.5, 8.5 m), still down to step 2 (6.6 m); round shafts r %.1f m (v05: 1.6), 5 bands, wide flat caps r %.1f m; TOP %.1f m.\n"
    "CROWN E (signed design, only taller): ribs, wide base, 4 hoops, hollow post unchanged; the ribs stretch, the collar, cap and Governor ride up.\n"
    "Beam (D4) and Governor balls (D3b) unchanged and still DRAFT. Pyramid top 13.2 m. Heights are from the ground." % (T["r"], T["cap_r"], T["top"]),
    font=F(27), fill=TXT, spacing=8)
COLS = [("c100", "v05 HEIGHT"), ("c125", "+25%  (Art pick)"), ("c150", "+50%")]
y = HEAD
for v, ver, title in ROWS:
    d.text((PAD, y), title, font=F(30, True), fill=AMB)
    for i, (h, lab) in enumerate(COLS):
        o = NUM["options"][h]; x = PAD + i * (CW + PAD)
        im = Image.open(os.path.join(RD, "ART_EngineGreyBox_%s_%s_%s.png" % (h, v, ver))).convert("RGB").resize((CW, CH), Image.LANCZOS)
        sheet.paste(im, (x, y + 44))
        t = "%s: crown %.2f m tall, top %.2f m; towers %.2f m above" % (lab, o["crown_height"], o["crown_top"], o["tower_above_crown"])
        tw = d.textlength(t, font=F(26, True))
        d.rectangle((x + 8, y + 52, x + 22 + tw, y + 90), fill=(20, 20, 22))
        d.text((x + 15, y + 56), t, font=F(26, True), fill=AMB if h == "c125" else TXT)
    y += 44 + CH + PAD
d.multiline_text((PAD, H - 88), "READ: +25%% is Art's pick: the crown stands clear between the towers, %.2f m below the tower caps. At +50%% the crown top comes within %.2f m of the caps "
       "and the Governor balls touch the back towers' outline from the front.\nThe beam reads at all 3. From the Pulpit the crown sits mostly behind the crosshead stack at every height. "
       "Art, 2026-12-03. DRAFT: towers, beam, Governor balls." % (NUM["options"]["c125"]["tower_above_crown"], NUM["options"]["c150"]["tower_above_crown"]), font=F(24), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
