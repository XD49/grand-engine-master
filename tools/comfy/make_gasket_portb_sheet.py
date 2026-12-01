# Board sheet: the Gasket with port B (one 25 m intake port per face), stage-0 grey box. Art, 2026-12-02.
# Run after tools/blender/make_gasket_portb_s0.py. v02 = 25 m (card v0), v03 = locked 24 m + pier dots (card v1): python ... v03
import sys
VER = sys.argv[1] if len(sys.argv) > 1 else "v04"
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "Forecourt", "renders")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
def ld(n, w, h, box=None):
    im = Image.open(os.path.join(RD, "FC_%s_%s.png" % (n, VER))).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=15, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "The Gasket with port B: one wide intake port per face (24 m, locked), corners stay 6 m", font=F(26), fill=ORANGE)
PS = 560; plan = ld("plan", PS, PS); pd = ImageDraw.Draw(plan); k = PS / 108.0; P = lambda X, Y: (PS / 2 + X * k, PS / 2 - Y * k)
def dim(a, b, t, off):
    pd.line([a, b], fill=CY, width=2)
    for q in (a, b): pd.ellipse([q[0] - 3, q[1] - 3, q[0] + 3, q[1] + 3], fill=CY)
    if t:
        mx, my = (a[0] + b[0]) / 2 + off[0], (a[1] + b[1]) / 2 + off[1]; w = pd.textlength(t, font=F(14))
        pd.rectangle([mx - w / 2 - 4, my - 9, mx + w / 2 + 4, my + 10], fill=(20, 18, 20)); pd.text((mx - w / 2, my - 8), t, font=F(14), fill=CY)
dim(P(-12, -43), P(12, -43), "port 24 m (-12..+12 m)", (0, -16))
dim(P(12, -43), P(45.5, -43), "33.5 m", (0, 14))
dim(P(45.5, -43), P(48.5, -43), "", (0, 0)); pd.text(P(37, -38.5), "6 m", font=F(14), fill=CY)
dim(P(-48.5, 52), P(48.5, 52), "97 m", (0, 0))
img.paste(plan, (8, 50)); cap(d, (18, 50 + PS - 30), "Plan (north up)", 15, ORANGE)
RW = 1600 - PS - 24
img.paste(ld("port_iso", RW, 370, (0, 0, 1600, int(1600 * 370 / RW))), (PS + 16, 50)); cap(d, (PS + 26, 58), "South port, game camera: belts on the basin lanes, the player's walls narrow it to a 5 m funnel", 14, ORANGE)
hw = (RW - 8) // 2; hh = 182
img.paste(ld("port_east_iso", hw, hh, (0, 0, 1600, int(1600 * hh / hw))), (PS + 16, 428)); cap(d, (PS + 26, 436), "East port, untouched", 14, ORANGE)
img.paste(ld("eye", hw, hh, (0, 150, 1600, 150 + int(1600 * hh / hw))), (PS + 24 + hw, 428)); cap(d, (PS + 34 + hw, 436), "Eye level, Driver 1.8 m", 14, ORANGE)
if VER != "v02":
    img.paste(ld("dots", 400, 300), (1600 - 408, 628)); cap(d, (1600 - 398, 636), "Pier dots, 1-3-4-2", 14, ORANGE)
y = 630
for j, t in enumerate(("Port: -12..+12 m on every face (24 m, locked; basin belts centred at +-10 fuel and +-11 ore, spanning +-9.5..11.5 m). Eight wall pieces of 33.5 m, 268 m in all.",
                       "Sill: inside the port the old footing survives as a worn, flush sill of 1 m tiles (0.06 m). You walk over it; walls can be built on it at half price,",
                       "    but not on belt tiles, so you narrow the port into your own funnel (demo: 14 wall tiles, 3..9 each side, leave a 5 m gap).",
                       "Piers: two ruined piers (1.6 m square, 2.4-3.4 m) stand on the wall pieces just outside each port (+-12..13.6 m), so a port reads as a port from far away (lore: one port, two old piers).",
                       "    On each pier's port face: the four stroke dots in brass, 1-3-4-2 top to bottom, the first one bigger (GM's port detail).",
                       "Corners (exhaust ports) and the knee-high foundation are unchanged from v0.")):
    d.text((16, y + j * 24), t, font=F(15, False), fill=TXT)
d.text((16, 972), "Grey box (Workbench). Numbers: Level Designer - Phase 1 yard symmetric + port B.md. Files: tools/blender/make_gasket_portb_s0.py, ArtSource/Environment/Forecourt/ (%s; the 25 m v02 and v03 are kept)" % VER + ".", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - Gasket port B %s.png" % ("v0" if VER == "v02" else "v1")); img.save(p); print("WROTE", p)
