# Art, 2026-12-03: the ENGINE GREY BOX v04 sheet (director: "Try A's ribs on C's wide base"; Lectern moved back).
# Run after tools/blender/make_art_engine_greybox_v04.py (renders *_v04.png, labels *_v04.json):
#   python tools/art2d/compose_engine_greybox_v04.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "art", "engine_greybox", "engine_greybox_v04.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
LAB = json.load(open(os.path.join(RD, "ART_EngineGreyBox_labels_v04.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
CLEAR = [a["text"] for a in LAB["rev_stairs_top"] if a["kind"] == "dim" and a["text"].startswith("clear")]
CLEAR = CLEAR[0].split()[1] if CLEAR else "2.15"

def img(name, w, h, dims_key=None):
    im = Image.open(os.path.join(RD, name)).convert("RGB").resize((w, h), Image.LANCZOS)
    if dims_key:
        d = ImageDraw.Draw(im); f = F(24, True)
        for a in LAB[dims_key]:
            if a["kind"] != "dim": continue
            x0, y0, x1, y1 = a["x"] * w, a["y"] * h, a["x2"] * w, a["y2"] * h
            hot = a["text"].startswith("clear"); c = (255, 120, 60) if hot else AMB
            d.line((x0, y0, x1, y1), fill=(20, 20, 20), width=7); d.line((x0, y0, x1, y1), fill=c, width=4)
            for px, py in ((x0, y0), (x1, y1)): d.ellipse((px - 7, py - 7, px + 7, py + 7), fill=c, outline=(20, 20, 20), width=2)
            tw = d.textlength(a["text"], font=f) + 14; mx, my = (x0 + x1) / 2, (y0 + y1) / 2
            rc = (mx - tw / 2, my - 17, mx + tw / 2, my + 17)
            d.rectangle(rc, fill=c, outline=(20, 20, 20), width=2); d.text((rc[0] + 7, rc[1] + 4), a["text"], font=f, fill=(15, 15, 15))
    return im

PAD, HEAD = 24, 170
BW, BH = 1600, 1000          # big tiles
SW, SH = 784, 490            # small tiles (2 stacked = one big tile high)
W = PAD + BW + PAD + BW + PAD + SW + PAD
sheet = Image.new("RGB", (W, HEAD + 2 * (44 + BH + PAD) + 60), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE GREY BOX v04: crown E (A's ribs on C's wide base) + the Lectern moved back", font=F(54, True), fill=AMB)
d.text((PAD, 92), "Director on the crown options: \"Try A's ribs on C's wide base\". On the Lectern: move it back, it \"might fix the feeling of small space\". "
       "Built on grey box v03. Blender Eevee. Art, 2026-12-03.", font=F(28), fill=TXT)
d.text((PAD, 128), "Shift state, beam lit, light from INSIDE the post (1.6-7.2 m above the 13.2 m top), nothing from below (L14). Dusk sky so the light reads. DRAFT D3.",
       font=F(28, True), fill=TXT)
def cap(x, y, t, c=AMB, s=30): d.text((x, y), t, font=F(s, True), fill=c)
# row 1: the crown
y = HEAD; x = PAD
cap(x, y, "CROWN E, third person: ground, eye height"); sheet.paste(img("ART_EngineGreyBox_crownE_tp_v04.png", BW, BH), (x, y + 44))
x += BW + PAD
cap(x, y, "CROWN E, closer: a Master's eye on step 2 (6.6 m)"); sheet.paste(img("ART_EngineGreyBox_crownE_close_v04.png", BW, BH), (x, y + 44))
x += BW + PAD
cap(x, y, "was: v03 A ribs / C louvres", DIM, 26)
sheet.paste(img("ART_EngineGreyBox_crownA_tp_v03.png", SW, SH), (x, y + 44))
sheet.paste(img("ART_EngineGreyBox_crownC_tp_v03.png", SW, SH), (x, y + 44 + SH + 20))
d.text((x + 10, y + 52), "A (v03)", font=F(24, True), fill=TXT); d.text((x + 10, y + 52 + SH + 20), "C (v03)", font=F(24, True), fill=TXT)
# row 2: the Lectern
y = HEAD + 44 + BH + PAD; x = PAD
cap(x, y, "PULPIT, third person on the deck: the Lectern now at the back edge"); sheet.paste(img("ART_EngineGreyBox_rev_pulpit_tp_v04.png", BW, BH), (x, y + 44))
x += BW + PAD
cap(x, y, "PLAN (top down), v04: clear deck in front of the Lectern = %s m" % CLEAR)
sheet.paste(img("ART_EngineGreyBox_rev_stairs_top_v04.png", BW, BH, "rev_stairs_top"), (x, y + 44))
x += BW + PAD
cap(x, y, "was: v03 plan", DIM, 26)
sheet.paste(img("ART_EngineGreyBox_rev_stairs_top_v03.png", SW, SH), (x, y + 44))
ty = y + 44 + SH + 30
for t, c, f in (("WHAT CHANGED", AMB, F(30, True)),
                ("Crown E: 12 flat ribs on C's profile, 5.2 m\nwide at the base, in to the pipe (2.6 m) at\n4 m up, then straight. 4 hoops. Same\ngovernor, sleeve, collar, cap.", TXT, F(23)),
                ("Lectern, its slant, quadrant and lever moved\nback 0.55 m: the Lectern's back is on the\ndeck's back edge (y 21.1). Quadrant trimmed\nat the edge.", TXT, F(23)),
                ("FOR HOME LD (m)", AMB, F(30, True)),
                ("Clear deck in front of the Lectern: %s\n  (was 1.60; from the slant's front lip\n  to the deck's front edge)\nLectern body front to deck edge: 2.40\nDeck still 7.0 x 3.0, top 3.9" % CLEAR, TXT, F(23, True))):
    d.multiline_text((x, ty), t, font=f, fill=c, spacing=5); ty += (t.count("\n") + 1) * 29 + 14
sheet.save(OUT); print("SHEET", OUT, sheet.size)
