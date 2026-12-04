# Art, 2026-12-04: ENGINE v03 "TALL GOD" blockout v02 board, GM round 1 fixes (GM vision spec c11d3f3e + amendment 1 d47aac83, option A). S1 (dry and hot) first.
# 3D is Blender only (Eevee), no AI on this sheet.
# Run after tools/blender/make_art_engine_tallgod_v02.py (TG_MODE=tg). The terraces v02 side is the unchanged milestone: its v01 renders are reused.
#   python tools/art2d/compose_engine_tallgod_v02.py
# env TG_RD=<dir> TG_OUT=<png> for a test compose.
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.environ.get("TG_RD") or os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.environ.get("TG_OUT") or os.path.join(ROOT, "reports", "board", "img", "Art - Engine v03 Tall God blockout v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN, LAB = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130), (255, 214, 90)
TG = lambda v: os.path.join(RD, "ART_EngineTallGod_%s_v02.png" % v)
TR = lambda v: os.path.join(RD, "ART_EngineTallGod_terr_%s_v01.png" % v)
REP = json.load(open(os.path.join(RD, "ART_EngineTallGod_function_check_v02.json"), encoding="utf-8"))
TRR = json.load(open(os.path.join(RD, "ART_EngineTallGod_terr_check_v01.json"), encoding="utf-8"))
FC, RP, LBL = REP["function_check"], REP["tallgod_v02"], REP["labels_px"]
PAD, TW, TH, HEAD = 20, 900, 600, 360
W = PAD + 4 * (TW + PAD)
ROWS = 4
CHK_H = 520
H = HEAD + ROWS * (TH + PAD) + CHK_H + PAD + 150
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
A1 = FC["A1_profile"]
d.text((PAD, 20), "ENGINE v03 \"TALL GOD\" blockout v02 (S1, dry and hot): terraces v02 kept to 4.4 m, the body rises to 22 m", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 96),
    "GM vision spec (c11d3f3e) with amendment 1 (option A). Same 47 m footprint; the play floor has 0 changes. Terraces v02 is kept exactly up to the 4.4 m landing; the body starts\n"
    "there at o -6.2 (a 0.6 m tread) and rises %.1f deg overall to the summit edge at o %.1f, %.1f m (summit %.0f x %.0f m). Courses: Compression 8 x 0.70, Power 9 x 0.60,\n"
    "Exhaust 15 x 0.44 (32 courses), setback %.2f x height, double tread above each band top. Heart Court: x +-4.5, o -2 to -11, open to the sky, back wall %.1f m.\n"
    "Four towers on the summit (D 3, top 31 m, centres 4.5 m out, outer face flush with the summit edge), each with a crane well facing out; the crown is raised 8.8 m (Governor ~34 m).\n"
    "Hatches H2 / H3 / H4, cast head rungs, summit basins, falls straight down the flanks (3 dark channels each side), a tread line on every tread, haze toward the summit. 3D: Blender only, Eevee, no AI.\n"
    "Left of each pair: terraces v02 (milestone, unchanged) at the same camera. Right: Tall God v02. v02 = GM round 1: vertical dark falls, cranes folded except the crane moment, dot row on all four faces."
    % (A1["overall_deg"], A1["summit_edge_o"], A1["summit_z"], 2 * A1["summit_half"], 2 * A1["summit_half"], A1["setback_r"], A1["court_back_wall_top"]),
    font=F(25), fill=TXT, spacing=8)

opn = lambda p: Image.open(p).convert("RGB") if os.path.exists(p) else None
def tile(im, x, y, label=None, labels=None, src_w=1536):
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26))
    if im is None:
        d.text((x + 30, y + TH // 2 - 14), "(missing render)", font=F(26), fill=DIM)
    else:
        s = min(TW / im.width, TH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
        ox, oy = x + (TW - im.width) // 2, y + (TH - im.height) // 2; sheet.paste(im, (ox, oy))
        if labels:
            k = TW / src_w; boxes = []
            for n, (lx, ly) in labels.items():
                px_, py_ = ox + lx * k, oy + ly * k
                if not (x <= px_ <= x + TW and y <= py_ <= y + TH): continue
                tw = d.textlength(n, font=F(17, True)); right = px_ < x + TW * 0.62
                tx = px_ + 34 if right else px_ - 34 - tw
                tx = max(x + 4, min(x + TW - tw - 8, tx)); ty = py_ - 11
                for _ in range(12):                      # step down until it clears the labels already placed
                    if not any(tx < bx1 and tx + tw > bx0 and ty < by1 and ty + 24 > by0 for bx0, by0, bx1, by1 in boxes): break
                    ty += 26
                boxes.append((tx - 4, ty - 2, tx + tw + 4, ty + 22))
                d.line((px_, py_, tx - 3 if right else tx + tw + 3, ty + 11), fill=LAB, width=2)
                d.ellipse((px_ - 3, py_ - 3, px_ + 3, py_ + 3), fill=LAB)
                d.rectangle((tx - 3, ty - 2, tx + tw + 3, ty + 22), fill=(18, 18, 20)); d.text((tx, ty), n, font=F(17, True), fill=LAB)
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)

X = [PAD + i * (TW + PAD) for i in range(4)]
Y = [HEAD + r * (TH + PAD) for r in range(ROWS)]
pairs = [("far_s", "1. 110 m, from the south"), ("far_n", "1. 110 m, from the north"), ("far_e", "1. 110 m, from the east"),
         ("plaza", "1. plaza corner, eye height"), ("iso", "1. iso build view, 35 / 45 deg")]
slots = [(0, 0), (0, 2), (1, 0), (1, 2), (2, 0)]
for (v, lab), (r, c) in zip(pairs, slots):
    tile(opn(TR(v)), X[c], Y[r], "terraces v02  |  " + lab.split(". ", 1)[1])
    tile(opn(TG(v)), X[c + 1], Y[r], "Tall God v02  |  " + lab.split(". ", 1)[1])
tile(opn(TG("iso_fade")), X[2], Y[2], "1. iso build view, occlusion fade (one frame, cursor behind)")
tile(opn(TG("elev")), X[3], Y[2], "2. south face elevation up the centre line (ortho)", LBL.get("elev"))
tile(opn(TG("section")), X[0], Y[3], "3. section, north face centre line (x-ray parts in orange)", LBL.get("section"))
tile(opn(TG("summit")), X[1], Y[3], "4. summit plan from above (north up): the Turn", LBL.get("summit"))
tile(opn(TG("crane")), X[2], Y[3], "5. crane moment: south crane out, chain 22 m", LBL.get("crane"))

# 6. the function check table
x0, y0 = X[0], Y[3] + TH + PAD
d.rectangle((x0, y0, x0 + 4 * TW + 3 * PAD - 1, y0 + CHK_H - 1), fill=(26, 26, 28))
d.text((x0 + 18, y0 + 12), "6. FUNCTION CHECK (spec section 4)  ->  %s" % ("ALL PASS" if FC.get("ALL_PASS") else "FAIL"), font=F(28, True), fill=GRN if FC.get("ALL_PASS") else RED)
it = FC["5_iso_build_view"]["targets"]; itr = TRR["function_check"]["5_iso_build_view"]["targets"]
xr = FC["4_rev_xray"]
rows = [
    ("1 play floor unchanged", FC["1_play_floor_unchanged"]["PASS"], "0 moved, 0 removed, 0 inside the body (trays, shelf, stairs, Pulpit, lever, Turntable, bot spots...)"),
    ("2 stairs stone A", FC["2_stairs_stone_A"]["PASS"], "untouched; the stair top (+-3.18 at 4.4 m) opens into the Heart Court mouth"),
    ("3 the 1-3-4-2 rite", FC["3_rite_1342"]["PASS"], "dot row on the 1st Power course of ALL FOUR faces (two dots each side of the court); H2-H4 on all faces"),
    ("4 REV x-ray", xr["PASS"], "0 cylinder parts moved; + rocker columns, manifold; cyl. 1 open in the court"),
    ("5 iso build view", FC["5_iso_build_view"]["PASS"], "new body blocks 0 rays: plates %d/%d, bar mouths %d/%d, lever %d/%d (terraces v02: %d/%d, %d/%d, %d/%d)" % (
        it["plates_near"]["visible"], it["plates_near"]["of"], it["shelf_bar_mouths"]["visible"], it["shelf_bar_mouths"]["of"], it["lever"]["visible"], it["lever"]["of"],
        itr["plates_near"]["visible"], itr["plates_near"]["of"], itr["shelf_bar_mouths"]["visible"], itr["shelf_bar_mouths"]["of"], itr["lever"]["visible"], itr["lever"]["of"])),
    ("4b court open to the sky", FC["4b_court_open_to_sky"]["PASS"], "nothing over the Heart Court / Pulpit camera arc: all four cranes folded (the crane moment's jib passes at 27-30 m only while working)"),
    ("6 names, sides, Drive End", FC["6_names_sides_drive_end"]["PASS"], "nothing renamed or moved"),
    ("7 heat rule", FC["7_heat_rule"]["PASS"], "terraces heat parts below 4.4 m unchanged (S0 / S2 come after approval)"),
    ("8 110 m reads a pyramid", FC["8_pyramid_outline_110m"]["PASS"], "every course narrower than the one below; 0 cuts on the corners"),
    ("colliders (Systems)", FC["9_colliders_plan"]["PASS"], "plan: one stepped box per course (32), never a smooth ramp; none at the corners"),
    ("A1 profile targets", A1["PASS"], "summit %.1f m at o %.1f (half %.1f); towers flush (outer face %.1f)" % (A1["summit_z"], A1["summit_edge_o"], A1["summit_half"], A1["tower_outer_face"])),
]
yy = y0 + 58
for name, ok, note in rows:
    d.text((x0 + 18, yy), name, font=F(22, True), fill=TXT)
    d.text((x0 + 330, yy), "PASS" if ok else "FAIL", font=F(22, True), fill=GRN if ok else RED)
    d.text((x0 + 420, yy), note, font=F(19), fill=DIM); yy += 36
hid = RP.get("beauty_hidden_xray", [])
import re
hb = sorted({re.sub(r"(_\d+)?(_[NESW])?$", "", n.split(".")[0]) for n in hid if not n.startswith(("Bolt", "TG_"))})
d.text((X[3] + 18, Y[3] + 14), "FOR GM", font=F(26, True), fill=AMB)
NOTES = ['v02 (GM round 1, re-render, shape unchanged):', '1. Falls run straight down the fall line: 3 narrow', '    channels per flank (u 5.6 / 8.3 / 11.6), between', '    court and corner; dark green-grey stain with a', '    grey salt rim. Tread lines still cross them.', '2. Cranes folded in every view; only the crane', '    moment shows the south jib out.', '3. Dot row on all four faces, 1st Power course,', '    two dots each side of the court (u 6.6 / 10).', '', 'Accepted in round 1: (a) x-ray parts hidden in the', '    beauty views: %s, bolts;', '    (b) crane head 0.6 m over the tower; (c) setback', '    %.2f x h; (e) fade frame; (f) tread lines.']
d.multiline_text((X[3] + 18, Y[3] + 56), chr(10).join(NOTES) % (", ".join(hb) if hb else "none", A1["setback_r"]), font=F(22), fill=TXT, spacing=8)
d.text((PAD, H - 110), "Board items: 1 blockout views (pairs) / 2 elevation / 3 section / 4 summit plan / 5 crane moment / 6 function check.  S1 first; S0 and S2 follow after GM approves.",
       font=F(24), fill=DIM)
d.text((PAD, H - 70), "Files: tools/blender/make_art_engine_tallgod_v02.py -> ART_EngineTallGod_v02.blend and renders/ART_EngineTallGod_*_v02.png (terraces side: _terr_*_v01); this sheet: compose_engine_tallgod_v02.py",
       font=F(22), fill=DIM)
sheet.save(OUT); print("SAVED", OUT, sheet.size)
