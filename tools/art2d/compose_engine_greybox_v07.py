# Art, 2026-12-03: ENGINE GREY BOX v07 sheet: crown E at +25% (picked), pick 4 towers at 4 lower heights around the director's drawn height.
# Run after tools/blender/make_art_engine_greybox_v07.py:  python tools/art2d/compose_engine_greybox_v07.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
REF = os.path.join(ROOT, "reports", "board", "refs", "Director markup - grey box v06 tower height (crop).png")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine grey box v07.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
NUM = json.load(open(os.path.join(RD, "ART_EngineGreyBox_numbers_v07.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)

PAD, HEAD, CW, CH = 24, 420, 880, 550
W = PAD + 4 * (CW + PAD)
ROWS = [("thirdp", "FROM THE GROUND (third person, v06b aim)"),
        ("pulpit", "FROM THE PULPIT (v06b aim)"),
        ("far", "FAR FRONT, 110 m, eye height"),
        ("farbeam", "FAR FRONT, 110 m, beam on (shift)"),
        ("sil", "FAR FRONT SILHOUETTE, all black (blue = 1.8 m Masters): the view the director drew on")]
H = HEAD + len(ROWS) * (44 + CH + PAD) + 100
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE GREY BOX v07: crown E +25% with lower towers   (Blender, Eevee)", font=F(56, True), fill=AMB)
ct = NUM["crown_top"]
d.multiline_text((PAD, 96),
    "Director on v06: \"I like +25%% but I think the tower is too big; I drew the height I think is nice to try.\"\n"
    "CROWN E at +25%% (fixed): %.2f m tall, top %.2f m. TOWERS (DRAFT, pick 4 shape unchanged: r 2.0 m, wide caps r 2.6 m, same corners, from step 2 at 6.6 m), only shorter.\n"
    "THE DRAWING, measured over the v06 silhouette at the front towers' depth: the drawn tops sit at about 21.3 m (level on screen with the Governor balls).\n"
    "Shown: one step below (19.5 m), the DRAWN height (21.3 m), halfway to the crown top (23.2 m), and level with the crown top (%.2f m). v06 towers were 29.8 m.\n"
    "Bands drop off where a tower gets too short for them. Beam (D4) and Governor balls (D3b) unchanged and still DRAFT. Heights are from the ground." % (NUM["crown_height"], ct, ct),
    font=F(27), fill=TXT, spacing=8)
ref = Image.open(REF).convert("RGB"); ref = ref.resize((int(ref.width * 360 / ref.height), 360), Image.LANCZOS)
sheet.paste(ref, (W - PAD - ref.width, 20))
d.multiline_text((W - PAD - ref.width - 330, 30), "The director's drawing\n(red/blue, on v06 +25%) >", font=F(24, True), fill=AMB, spacing=6)
COLS = [("t195", "19.5 m, one step below"), ("t213", "21.3 m, AS DRAWN"), ("t232", "23.2 m, halfway"), ("t251", "%.2f m, crown top" % ct)]
y = HEAD
for v, title in ROWS:
    d.text((PAD, y), title, font=F(30, True), fill=AMB)
    for i, (h, lab) in enumerate(COLS):
        o = NUM["options"][h]; x = PAD + i * (CW + PAD)
        im = Image.open(os.path.join(RD, "ART_EngineGreyBox_%s_%s_v07.png" % (h, v))).convert("RGB").resize((CW, CH), Image.LANCZOS)
        sheet.paste(im, (x, y + 44))
        t = "TOWERS %s (%+.2f m vs crown top)" % (lab, o["tower_vs_crown_top"])
        tw = d.textlength(t, font=F(24, True))
        d.rectangle((x + 8, y + 52, x + 22 + tw, y + 88), fill=(20, 20, 22))
        d.text((x + 15, y + 56), t, font=F(24, True), fill=AMB if h == "t213" else TXT)
    y += 44 + CH + PAD
d.multiline_text((PAD, H - 88), "READ: AS DRAWN (21.3 m) is Art's pick: the caps sit level with the Governor balls from the front, the crown is clearly the tallest point, and the towers still frame it. "
       "At 23.2 m the caps crowd the Governor balls; at the crown top (25.07 m) towers and crown merge into one block, as v06 +50% did.\nAt 19.5 m the towers start to sink into the side frames. "
       "The beam reads at all 4. From the Pulpit the towers still fill the view at every height (they stand close). Art, 2026-12-03. DRAFT: towers, beam, Governor balls.", font=F(24), fill=DIM, spacing=8)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
