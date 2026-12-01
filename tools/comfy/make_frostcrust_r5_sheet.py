# Board card: frost crust step 5 = the locked O1 Blob as game models, one per frozen ore type (Iron, Coal, Copper), frozen and thawed,
# beside the round 4 O1 look the director locked. Art, 2026-12-02. Run after tools/blender/make_frostcrust_r5.py (v08).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders"); IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
VER = "v08"
def ld(n, w, h): return Image.open(os.path.join(RD, n)).convert("RGB").resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=13, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Frost crust, step 5: the locked O1 Blob as game models, one per frozen ore (Iron, Coal, Copper)", font=F(24), fill=ORANGE)
W, H = 448, 252
for i, ore in enumerate(("Iron", "Coal", "Copper")):
    y = 50 + i * (H + 10)
    img.paste(ld("crust_r5_%s_frozen_%s.png" % (ore, VER), W, H), (8, y)); cap(d, (18, y + 8), "%s, frozen" % ore, 14, ORANGE)
    img.paste(ld("crust_r5_%s_thawed_%s.png" % (ore, VER), W, H), (8 + W + 6, y)); cap(d, (18 + W + 6, y + 8), "%s, thawed (face open)" % ore, 14, ORANGE)
x = 8 + 2 * (W + 6) + 8; RW, RH = 1600 - x - 8, int((1600 - x - 8) * 9 / 16)
img.paste(ld("crust_r4_O1_frozen_v04.png", RW, RH), (x, 50)); cap(d, (x + 10, 58), "Round 4 O1, the look you locked", 14, CY)
img.paste(ld("crust_r5_game_%s.png" % VER, RW, RH), (x, 60 + RH)); cap(d, (x + 10, 68 + RH), "All 6 at factory distance (yellow = 1.8 m player)", 14, CY)
for j, s in enumerate(("Same outline rule as O1: the blob holds both 2 x 2 vein squares whole and spills at most 1 m; loose bits stay inside that 1 m too. Each patch has its own seed, so no two match.",
                       "Frozen ore only ever comes as the starter pair (two veins 3 m apart) in Iron, Coal or Copper, so these 3 cover every frozen patch in the game.",
                       "Thaw = the frost layer switches off in one go: the frost decal and the ice shards go, and the ore and loose stones stay.",
                       "Ore colours: iron is grey-blue metal with rust, coal is dark lumps on a pale bed (never near-black), copper is orange nuggets with green patina.",
                       "One file per ore: GrandEngine/Assets/_Game/Art/Ore/PH_OrePatch_<Ore>_s0_%s.fbx + its 2 decal PNGs (128 px/m). No colliders; drills still sit on the squares." % VER,
                       "Cost per patch: 924 verts / 1,548 tris, mostly ice (884 verts). The ice is denser than the style guide says; a thinner ice LOD can follow if needed.")):
    d.text((16, 844 + j * 25), s, font=F(15, False), fill=(TXT, TXT, TXT, TXT, GREY, GREY)[j])
p = os.path.join(IMG, "Art - Frost crust step 5 ore patches.png"); img.save(p); print("WROTE", p)
