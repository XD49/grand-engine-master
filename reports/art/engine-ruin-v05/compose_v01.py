"""Engine ruin v05: the board sheet (GM spec section D) and the six see-behind mock-up frames (B6), full size.
Run (ComfyUI venv python: Pillow + numpy) in this folder after tools/blender/make_art_engine_ruin_v05.py.
  args: [renders dir] (default ArtSource/Environment/EngineGreyBox/renders)  [tag] (default v01; a test run passes e.g. test)
Writes (refuses to overwrite): ruin_v05_sheet_<tag>.png and pv_<frame>_<tag>.png for the 6 frames.
The whole-engine pairs use the approved v03b v03 renders (same cameras); the black masks of both states come from the v05 script.
"""
import os, sys, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
RD = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
TAG = sys.argv[2] if len(sys.argv) > 2 else "v01"
FR = ["lookround_hidden", "lookround_turned", "chalk_line", "high_35", "high_70", "plan_cut"]
OUT = os.path.join(HERE, "ruin_v05_sheet_%s.png" % TAG); OUTF = {k: os.path.join(HERE, "pv_%s_%s.png" % (k, TAG)) for k in FR}
for p in [OUT] + list(OUTF.values()):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
RV = lambda n: os.path.join(RD, "ART_EngineRuinV05_OpenBore_%s_v01.png" % n)
WH = lambda n: os.path.join(RD, "ART_EngineV03b_%s_v03.png" % n)
J = json.load(open(os.path.join(RD, "ART_EngineRuinV05_OpenBore_check_v01.json"), encoding="utf-8"))
F = J["function_check"]; LAB = J.get("labels_px", {}); RP = J["ruin_v05"]
FT = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=16); FB = ImageFont.load_default(size=30); FL = ImageFont.load_default(size=17); FH = ImageFont.load_default(size=24)
YEL, WHT, DARK, RED, GRN = (242, 178, 38), (232, 226, 210), (18, 18, 20), (240, 90, 70), (120, 210, 120)
CHALK, GHOST = (236, 232, 218), (150, 225, 165)
W = 2400; PAD = 16; BAR = 30

def load(p, rgba=False):
    if not os.path.exists(p):
        im = Image.new("RGBA" if rgba else "RGB", (1536, 1024), (60, 20, 20, 255) if rgba else (60, 20, 20)); ImageDraw.Draw(im).text((40, 40), "MISSING " + os.path.basename(p), fill=RED, font=FB); return im
    return Image.open(p).convert("RGBA" if rgba else "RGB")
def labels(im, view, scale):
    d = ImageDraw.Draw(im, "RGBA")
    for k, (x, y) in LAB.get(view, {}).items():
        if k.startswith("dot") or k in ("master", "cursor"): continue
        x, y = x * scale, y * scale
        if not (0 <= x < im.width and 0 <= y < im.height): continue
        d.ellipse((x - 5, y - 5, x + 5, y + 5), fill=YEL, outline=DARK)
        tw = d.textlength(k, font=FL); tx = min(max(4, x + 10), im.width - tw - 6); ty = max(2, y - 26)
        d.rectangle((tx - 4, ty - 2, tx + tw + 4, ty + 20), fill=(18, 18, 20, 200)); d.text((tx, ty), k, fill=YEL, font=FL)
    return im
def tile(S, im, x, y, w, h, lab, col=WHT, view=None, foot=None):
    if view: im = labels(im.copy(), view, im.width / 1536.0)
    r = min(w / im.width, (h - (BAR if foot else 0)) / im.height); im = im.resize((int(im.width * r), int(im.height * r)), Image.LANCZOS)
    d = ImageDraw.Draw(S); d.rectangle((x, y, x + w, y + BAR), fill=DARK); d.text((x + 8, y + 5), lab, fill=col, font=FT)
    S.paste(im, (x + (w - im.width) // 2, y + BAR))
    if foot:
        fy = y + BAR + im.height; d.rectangle((x, fy, x + w, fy + BAR), fill=(40, 34, 26)); d.text((x + 8, fy + 6), foot, fill=YEL, font=FS)
def black(p):
    im = load(p, rgba=True); a = im.split()[3].point(lambda v: 255 if v > 127 else 0)
    out = Image.new("RGB", im.size, (255, 255, 255)); out.paste((0, 0, 0), (0, 0), a); return out

# ======================= the six see-behind frames (full size) =======================
base = load(RV("bv35")); s = base.width / 1536.0
def ring(mask_path, k):
    a = load(mask_path, rgba=True).split()[3].point(lambda v: 255 if v > 40 else 0)
    return ImageChops.subtract(a.filter(ImageFilter.MaxFilter(k)), a)
# 1. Look round, hidden: the edge arrow plate (forged steel, bolted, plain grey, dark outline, no glow) on the edge nearest the hidden Master
lr = base.copy(); d = ImageDraw.Draw(lr); mx_, my_ = LAB.get("bv35", {}).get("master", [768, 512])
pw, ph = int(150 * s), int(104 * s); px0 = lr.width - pw - int(14 * s); py0 = int(min(max(my_ * s - ph / 2, 10), lr.height - ph - 10))
d.rounded_rectangle((px0, py0, px0 + pw, py0 + ph), radius=int(10 * s), fill=(128, 130, 132), outline=(34, 34, 36), width=max(2, int(4 * s)))
for bx, by in ((px0 + 12 * s, py0 + 12 * s), (px0 + pw - 12 * s, py0 + 12 * s), (px0 + 12 * s, py0 + ph - 12 * s), (px0 + pw - 12 * s, py0 + ph - 12 * s)):
    r_ = 5 * s; d.ellipse((bx - r_, by - r_, bx + r_, by + r_), fill=(70, 70, 72), outline=(30, 30, 32)); d.ellipse((bx - 2 * s, by - 2 * s, bx + 2 * s, by + 2 * s), fill=(150, 150, 152))
cx, cy = px0 + pw / 2, py0 + ph * 0.42
d.polygon([(cx - 44 * s, cy - 10 * s), (cx + 10 * s, cy - 10 * s), (cx + 10 * s, cy - 26 * s), (cx + 46 * s, cy), (cx + 10 * s, cy + 26 * s), (cx + 10 * s, cy + 10 * s), (cx - 44 * s, cy + 10 * s)],
          fill=(52, 52, 54), outline=(24, 24, 26))
fs = ImageFont.load_default(size=max(10, int(17 * s))); tw = d.textlength("Look round", font=fs); d.text((cx - tw / 2, py0 + ph - 30 * s), "Look round", fill=(30, 30, 32), font=fs)
lr.save(OUTF["lookround_hidden"])
load(RV("bv135")).save(OUTF["lookround_turned"])
# 2. Chalk line: the Master a solid 2 px chalk outline; the cursor and the Wall ghost a dashed outline in the ghost's valid tint; chalk dots at the tile corners
ch = base.copy(); k = max(3, int(round(2 * s)) * 2 + 1)
mr = ring(RV("bv35_mmask"), k); ch.paste(Image.new("RGB", ch.size, CHALK), (0, 0), mr)
gr = np.array(ring(RV("bv35_gmask"), k)); yy, xx = np.mgrid[0:gr.shape[0], 0:gr.shape[1]]
gr[((xx + yy) // max(4, int(9 * s))) % 2 == 1] = 0; ch.paste(Image.new("RGB", ch.size, GHOST), (0, 0), Image.fromarray(gr))
d = ImageDraw.Draw(ch)
for kk, (x, y) in LAB.get("bv35", {}).items():
    if kk.startswith("dot"): x, y = x * s, y * s; r_ = max(2, 3 * s); d.ellipse((x - r_, y - r_, x + r_, y + r_), fill=CHALK)
ch.save(OUTF["chalk_line"])
base.save(OUTF["high_35"]); load(RV("bv70")).save(OUTF["high_70"]); load(RV("plancut")).save(OUTF["plan_cut"])

# ======================= the sheet =======================
C4 = (W - 5 * PAD) // 4; H4 = C4 * 2 // 3 + BAR
C2 = (W - 3 * PAD) // 2; H2 = C2 * 2 // 3 + BAR
C3 = (W - 4 * PAD) // 3; H3 = C3 * 2 // 3 + 2 * BAR
HEAD = 150; SEC = 46
FLINES = [(k, v) for k, v in F.items() if isinstance(v, dict)]
HF = 40 + 24 * (len(FLINES) + 6)
Htot = HEAD + SEC + 4 * (H4 + PAD) + SEC + 2 * (H2 + PAD) + SEC + 2 * (H3 + PAD) + SEC + HF
S = Image.new("RGB", (W, Htot), (28, 28, 31)); d = ImageDraw.Draw(S)
d.text((PAD, 14), "Engine ruin v05 on v03b Open Bore: the broken silhouette + the see-behind mock-ups (GM spec d53ee992)", fill=YEL, font=FB)
cr = RP.get("corners", {})
d.text((PAD, 58), "A. Corner notches (each at its own height): " + "; ".join("%s %.1f-%.1f m, %.1f m deep" % (k, v["from_z"], v["to_z"], max(v["depth_at_foot_m"])) for k, v in cr.items()) +
       ".  Summit line stepped down over ~15 of 24 m of edge stone; seat centre kept, edges bitten.", fill=WHT, font=FS)
d.text((PAD, 80), "Slumps on N and W: a scoop and a fan of Choke-size blocks on the body's courses. Breaks in light fresh stone. All above the 4.4 m landing and behind o -6.2; "
       "no collider change (COL_Engine stays the old body); nothing new looks walkable.", fill=WHT, font=FS)
d.text((PAD, 102), "Kept from v04 as is: the Choke, the frozen S engine, the stubs, the cracked S tower, the bare seat and the Turn, the Governor pieces, stairs A, one set per face "
       "(+ Ruin_corners, restored last with the crown). Grey box: the Master is a placeholder; no AI images.", fill=WHT, font=FS)
y = HEAD
d.text((PAD, y + 8), "1. Silhouette pairs, whole | ruin (shaded, then flat black; black masks leave out everything below the 4.4 m landing)", fill=YEL, font=FH); y += SEC
SIL = F.get("8_black_silhouette", {}).get("views", {})
NAMES = {"far_s": "110 m from S", "far_e": "110 m from E", "plaza": "plaza corner", "iso": "iso build view 35 / 45"}
for v in ("far_s", "far_e", "plaza", "iso"):
    x = PAD; sv = SIL.get(v, {})
    for im, lab, col in ((load(WH(v)), "WHOLE  %s (v03b)" % NAMES[v], WHT), (load(RV(v)), "RUIN v05  %s" % NAMES[v], YEL),
                         (black(RV(v + "_wblk")), "whole, black", WHT), (black(RV(v + "_blk")), "ruin, black  (-%s%% of the outline area)" % sv.get("removed_pct", "?"), YEL)):
        tile(S, im, x, y, C4, H4, lab, col); x += C4 + PAD
    y += H4 + PAD
d.text((PAD, y + 8), "2-4. Corner notch close-up | N slump with the lanes | the summit edge from the plaza | summit plan", fill=YEL, font=FH); y += SEC
for i, (r, lab) in enumerate((("corner_se", "SE corner notch: broken course ends, fresh stone, soot and frost round it"), ("slump_n", "N slump: scoop + debris fan; lanes, feed rows, stair feet overlaid"),
                              ("summit_edge", "Summit edge from the plaza: the skyline steps down under the stubs"), ("summit", "Summit plan: seat centre and the Turn kept, edges bitten"))):
    tile(S, load(RV(r)), PAD + (i % 2) * (C2 + PAD), y + (i // 2) * (H2 + PAD), C2, H2, lab, view=r)
y += 2 * (H2 + PAD)
d.text((PAD, y + 8), "5. See behind the engine (Heart view is out): the Master on the N court, the build camera from the S side. Names PROPOSED. Nothing glows; no hole through the body.", fill=YEL, font=FH); y += SEC
PV = RP.get("see_behind_frames", {})
def seen(k): v = PV.get(k, {}).get("master_seen", {}); return "Master seen %s / %s rays" % (v.get("seen", "?"), v.get("rays", "?"))
FRL = [("lookround_hidden", "A1. Look round: hidden 0.4 s -> the edge arrow (bolted steel plate)", "Systems cost: LOW.  " + seen("bv35")),
       ("lookround_turned", "A1. Look round: one tap turns 90 deg to the clear side", "Systems cost: LOW.  " + seen("bv135")),
       ("chalk_line", "A2. Chalk line: Master solid, cursor + ghost dashed, 3-tile dots", "Systems cost: LOW-MED.  Stone stays whole; shows where, not what"),
       ("high_35", "B. High view: the build view at 35 deg (hidden)", "Systems cost: LOW.  " + seen("bv35")),
       ("high_70", "B. High view: eased to 70 deg, same ortho size", "Systems cost: LOW.  " + seen("bv70")),
       ("plan_cut", "C. Plan cut: stone and cast sliced level at 4.6 m", "Systems cost: MED.  Dark cap, bronze section line, 13% course-line ghost")]
for i, (k, lab, foot) in enumerate(FRL):
    tile(S, Image.open(OUTF[k]).convert("RGB"), PAD + (i % 3) * (C3 + PAD), y + (i // 3) * (H3 + PAD), C3, H3, lab, foot=foot)
y += 2 * (H3 + PAD)
d.text((PAD, y + 8), "6. Function check (spec C) - ALL PASS: %s" % F.get("ALL_PASS"), fill=GRN if F.get("ALL_PASS") else RED, font=FH); y += SEC
for k, v in FLINES:
    ok = v.get("PASS"); d.text((PAD, y), ("PASS  " if ok else "FAIL  ") + k, fill=GRN if ok else RED, font=FS)
    d.text((PAD + 330, y), str(v.get("note", ""))[:230], fill=WHT, font=FS); y += 24
S.save(OUT); print("WROTE", OUT, S.size)
for k in FR: print("WROTE", OUTF[k])
