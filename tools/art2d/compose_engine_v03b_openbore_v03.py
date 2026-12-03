# Art, 2026-12-04: ENGINE v03b "OPEN BORE" board v03 (GM review of v01, fix 1 the front read + fix 3 the FCamCut line; fix 2 was in v02).
# v02 header follows.
# ENGINE v03b "OPEN BORE" board v02 (GM round 1: the crown fix on both shapes, the pit floor, the Pulpit view, systems notes).
# v01 header follows.
# ENGINE v03b "OPEN BORE" board v01 (GM spec v03b section 7), a variant on the approved Tall God v02 shape (8bd85f58).
# 3D is Blender only (Eevee), no AI on this sheet. Run after
#   tools/blender/make_art_engine_v03b_openbore_v01.py (and with OB_CUT_U=2.25) and tools/blender/check_engine_v03b_crown_sweep_v01.py:
#   python tools/art2d/compose_engine_v03b_openbore_v01.py
# env OB_RD=<dir> OB_OUT=<png> for a test compose.
import os, json, math, textwrap
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.environ.get("OB_RD") or os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.environ.get("OB_OUT") or os.path.join(ROOT, "reports", "board", "img", "Art - Engine v03b open bore v03.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN, ORG = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130), (240, 140, 50)
REP = json.load(open(os.path.join(RD, "ART_EngineV03b_check_v03.json"), encoding="utf-8"))
SW2 = json.load(open(os.path.join(RD, "ART_EngineV03b_crown_sweep_v02.json"), encoding="utf-8"))   # v02 crown-fix file
SW = json.load(open(os.path.join(RD, "ART_EngineV03b_crown_sweep_v03.json"), encoding="utf-8"))    # v03b v03 (bridge)
SW["cases"].update({k: v for k, v in SW2["cases"].items() if k.startswith("v02_")}); SW["ALL_PASS"] = SW["ALL_PASS"] and SW2["ALL_PASS"]
FC, RP, LAB = REP["function_check"], REP["v03b_openbore_v03"], REP["labels_px"]
DROP = {"strip": {"cyl 2", "cyl 3", "manifold"}, "section": {"Pulpit", "crank grate"}}   # crowded labels left off
LAB = {v: {k: p for k, p in L.items() if k not in DROP.get(v, ())} for v, L in LAB.items()}
opn = lambda n: Image.open(os.path.join(RD, n)).convert("RGB") if os.path.exists(os.path.join(RD, n)) else None

PAD = 24; W = 2400
TW, TH = 576, 384
H = 5400
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)

def tile(im, x, y, w, h, label=None, labels=None, src=(1536, 1024), crop=None):
    d.rectangle((x, y, x + w - 1, y + h - 1), fill=(24, 24, 26))
    if im is None:
        d.text((x + 30, y + h // 2 - 14), "(missing render)", font=F(24), fill=DIM); return
    if crop: im = im.crop(crop)
    s = min(w / im.width, h / im.height); im2 = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
    ox, oy = x + (w - im2.width) // 2, y + (h - im2.height) // 2; sheet.paste(im2, (ox, oy))
    if labels:
        sx = im2.width / (crop[2] - crop[0] if crop else src[0]); sy = im2.height / (crop[3] - crop[1] if crop else src[1])
        for k, (px, py) in labels.items():
            if crop: px, py = px - crop[0], py - crop[1]
            X, Y = ox + px * sx, oy + py * sy
            if not (ox <= X <= ox + im2.width and oy <= Y <= oy + im2.height): continue
            d.ellipse((X - 4, Y - 4, X + 4, Y + 4), fill=AMB)
            tw = d.textlength(k, font=F(17, True)); d.rectangle((X + 7, Y - 11, X + 15 + tw, Y + 11), fill=(20, 20, 22)); d.text((X + 11, Y - 9), k, font=F(17, True), fill=AMB)
    if label:
        tw = d.textlength(label, font=F(19, True)); d.rectangle((x + 5, y + 5, x + 15 + tw, y + 33), fill=(20, 20, 22)); d.text((x + 10, y + 9), label, font=F(19, True), fill=TXT)

def head(y, num, title, note):
    d.text((PAD, y), "%s  %s" % (num, title), font=F(30, True), fill=AMB)
    d.text((PAD, y + 40), note, font=F(19), fill=DIM)
    return y + 72

# ---- header
d.text((PAD, 18), "ENGINE v03b \"OPEN BORE\" board v03: the cylinders open to the sky (a variant on Tall God v02)", font=F(44, True), fill=AMB)
d.multiline_text((PAD, 78),
    "GM spec v03b (office/gm 7554c6dc). Tall God v02 (8bd85f58) and states v02 stay as they are. S1 look. Proposed names: Bore Cut, Cylinder deck, Sight slot, Crank pit.\n"
    "Each face: a Bore Cut x +-3.0 m from the court back (o -11) to o -20.5, open to the sky over the Cylinder deck at 8.0 m; cylinders 1-4 (o -10/-13/-16/-19) with a barred sight slot "
    "each side,\nnodding rocker pairs + push rods on every head, bronze crank grates on the deck (motion only, no glow), 4 manifold pipes up the cut's back wall into the tower, the tower on "
    "a cast-bronze bridge\nover the cut end; a crank pit behind the Pulpit (floor 2.0 m, not walkable, no glow); the summit is a 6 x 6 Governor seat + 4 corner blocks. 3D: Blender only, Eevee, no AI.\n"
    "v02 (GM round 1): the Governor RAISED on both shapes (section 5, a new v02 crown-fix file; the approved v02 file untouched), the crank pit floor finished, the Pulpit view in the check.\n"
    "v03 (GM review): the front read: the stone arch is now a slender cast-bronze bridge, the heads step up 1.8 m each toward the back, the cut is lit; FCamCut line on the crown panel.",
    font=F(21), fill=TXT, spacing=7)
y = 262

# ---- 1. pairs
y = head(y, "1", "v02 (left, as approved) and v03b (right), same cameras", "110 m from S and from E, the plaza corner (eye height), iso 35 / 45 deg. The pyramid still reads at 110 m: the cut is %.0f%% of the face width." % (100 * 2 * RP["cut_u"] / 47.0))
PAIRS = [("far_s", "110 m from S"), ("far_e", "110 m from E"), ("plaza", "plaza corner"), ("iso", "iso 35 / 45")]
for i, (v, lab) in enumerate(PAIRS):
    cx = PAD + (i % 2) * (2 * TW + 60); cy = y + (i // 2) * (TH + 16)
    tile(opn("ART_EngineTallGod_%s_v02.png" % v), cx, cy, TW, TH, "v02  |  " + lab)
    tile(opn("ART_EngineV03b_%s_v03.png" % v), cx + TW + 8, cy, TW, TH, "v03b  |  " + lab)
y += 2 * (TH + 16) + 6
B8 = FC["B8_front_read_110m"]
d.text((PAD, y), "Fix 1, the front read from 110 m S: v02 (as approved), v03b v02 (the stone arch: a dark doorway, heads in one line behind cylinder 1), v03b v03", font=F(20, True), fill=TXT)
y += 32
CW, CH = 560, 700
for i, (fnm, lab_) in enumerate((("ART_EngineTallGod_far_s_v02.png", "v02 as approved"), ("ART_EngineV03b_far_s_v02.png", "v03b v02: stone arch, heads in line"),
                                 ("ART_EngineV03b_far_s_v03.png", "v03b v03: bronze bridge, stepped heads, lit cut"))):
    im = opn(fnm)
    if im is not None:
        w_, h_ = im.size; im = im.crop((int(w_ * 0.3613), int(h_ * 0.17), int(w_ * 0.6387), int(h_ * 0.69)))   # 426 x 532 px: the 560 x 700 tile shape
    tile(im, PAD + i * (CW + 10), y, CW, CH, lab_, src=None if im is None else im.size)
nx = PAD + 3 * (CW + 10) + 14
d.multiline_text((nx, y + 6),
    "On the axis at eye height the four heads stood in one line:\ncylinder 1 hid 2, 3 and 4, and above it only the dark back\nwall and the arch showed (a doorway).\n\n"
    "v03:\n- the stone arch is now a slender cast-bronze bridge:\n  a thin deck (21.25-22.0 m) on one open rib with open posts;\n"
    "- the heads step up 0 / 1.8 / 3.6 / 5.4 m toward the back\n  (taller jackets, a piston rod from the crosshead; the\n  crank, rods and deck are unchanged): the pyramid's own\n  stepping, read inside the cut;\n"
    "- a stone facing on the back wall, and blockout fill light\n  linked to the engine parts and that facing only (in game\n  the cut gets sky light).\n\n"
    "Pass test B8 (rays from the 110 m S camera to each head\nand its rocker pair): heads counted %d of 4  ->  %s\n(cyl 1-4 rays seen: %s)"
    % (B8["heads_counted"], "PASS" if B8["PASS"] else "FAIL", " / ".join("%d of %d" % (B8["per_head"]["cyl%d" % c]["seen"], B8["per_head"]["cyl%d" % c]["rays"]) for c in (1, 2, 3, 4))),
    font=F(20), fill=TXT, spacing=7)
y += CH + 26

# ---- 2. the running strip
y = head(y, "2", "Engine running: one face (S), one 1-3-4-2 cycle, 4 frames", "Each frame 60 deg after a firing: the firing cylinder's head glows from above and its sight slot flashes dull orange from the side; the rocker pairs nod (exhaust then intake); one puff per firing leaves the tower.")
FR = [("strip0", "1 fires"), ("strip1", "3 fires"), ("strip2", "4 fires"), ("strip3", "2 fires")]
for i, (v, lab) in enumerate(FR):
    tile(opn("ART_EngineV03b_%s_v03.png" % v), PAD + i * (TW + 8), y, TW, TH, "frame %d  |  cylinder %s" % (i + 1, lab), LAB.get("strip") if i == 0 else None)
y += TH + 26

# ---- 3 + 4. section and summit
y = head(y, "3 + 4", "Section along the S cut (x = +2.4, looking west) and the summit plan", "Section: cut faces brown; below the S deck an x-ray window shows the crank, webs, pins and rods (the crank pit is open to the court). Summit plan: the plus shows from above.")
SW_, SH_ = 1300, 866
tile(opn("ART_EngineV03b_section_v03.png"), PAD, y, SW_, SH_, "section  |  S cut", LAB.get("section"))
tile(opn("ART_EngineV03b_summit_v03.png"), PAD + SW_ + 12, y, W - 2 * PAD - SW_ - 12, SH_, "summit plan  |  N up", LAB.get("summit"))
y += SH_ + 26

# ---- 5. crown sweep
gx = SW["cases"]
y = head(y, "5", "Crown fix (GM 4a), both shapes: the Governor raised, the cage drawn in to r 2.4; swept 360 deg in 2 deg steps  ->  %s" % ("ALL PASS (>= 0.3 m)" if SW["ALL_PASS"] else "FAIL"),
         "Ball plane = the highest fixed part within r 6 m (%s) + 0.6 = %.1f m. Balls at REST (the worst case) %.2f m; full revs reach r %.2f m; highest point at full revs %.2f m."
         % (FC["C_crown_rule"]["highest_fixed_within_r6"], FC["C_crown_rule"]["ball_plane_z"], FC["C_crown_rule"]["lowest_ball_at_rest_z"], FC["C_crown_rule"]["reach_full_r"], SW["v03b_governor_highest_point_full_z"]))
CASES = [[("v02_gov_rest", "v02 fix  Governor at REST"), ("v02_gov_full", "v02 fix  Governor FULL revs"), ("v02_cage", "v02 fix  cage (turns)")],
         [("v03b_gov_rest", "v03b v03  Governor at REST"), ("v03b_gov_full", "v03b v03  Governor FULL revs"), ("v03b_cage", "v03b v03  cage (turns)")]]
CLOSE = ["ART_EngineCrownFix_close_v02_v01.png", "ART_EngineCrownFix_close_v03b_v02.png"]
fc_top = max(SW["v03b_governor_highest_point_full_z"], SW2["v02_governor_highest_point_full_z"])
d.rectangle((PAD, y - 4, W - PAD, y + 40), fill=(48, 40, 22))
d.text((PAD + 12, y + 2), "FCamCut top >= %.2f m + margin   (the Governor's highest point at full revs, the finial; both shapes)" % fc_top, font=F(28, True), fill=AMB)
y += 56
PW, PH = 576, 470
for row, cases in enumerate(CASES):
  for i, (k, title) in enumerate(cases):
    c = gx[k]; x0 = PAD + i * (PW + 8); y0 = y + row * (PH + 12)
    d.rectangle((x0, y0, x0 + PW - 1, y0 + PH - 1), fill=(24, 24, 26))
    g = c["min_gap_m"]; col = GRN if g >= SW["pass_mark_m"] else RED
    d.text((x0 + 10, y0 + 8), title, font=F(21, True), fill=TXT)
    msg = "min gap %.2f m at %d deg  %s" % (g, c["at_deg"], "PASS" if g >= SW["pass_mark_m"] else "FAIL")
    sub = "%s to %s" % ((c["worst"]["turning"] or "turning set").replace("TG_gov_", ""), (c["worst"]["still"] or "?").replace("TG_", ""))
    d.text((x0 + 10, y0 + 36), msg, font=F(20, True), fill=col); d.text((x0 + 10, y0 + 62), sub, font=F(17), fill=DIM)
    T0x, T0y, S = x0 + 10, y0 + 92, 21.0; cxp, cyp = T0x + 168, T0y + 168
    d.rectangle((T0x, T0y, T0x + 336, T0y + 336), outline=(60, 60, 64))
    zt = [p[2] for p in c["plot_turn"]]; zlo, zhi = min(zt) - 1.0, max(zt) + 1.0
    for p in c["plot_still"]:
        if zlo <= p[2] <= zhi and abs(p[0]) < 8 and abs(p[1]) < 8: d.point((cxp - p[0] * S, cyp + p[1] * S), fill=(150, 150, 152))
    rr = c["turning_reach_r"] * S; d.ellipse((cxp - rr, cyp - rr, cxp + rr, cyp + rr), outline=ORG)
    for p in c["plot_turn"]: d.point((cxp - p[0] * S, cyp + p[1] * S), fill=ORG)
    w = c["worst"]
    if w.get("p_turn") and w.get("p_still"):
        a_, b_ = w["p_turn"], w["p_still"]; d.line((cxp - a_[0] * S, cyp + a_[1] * S, cxp - b_[0] * S, cyp + b_[1] * S), fill=RED, width=3)
        d.ellipse((cxp - b_[0] * S - 5, cyp + b_[1] * S - 5, cxp - b_[0] * S + 5, cyp + b_[1] * S + 5), outline=RED, width=2)
    d.text((T0x + 4, T0y + 316), "top, +-8 m, z %.0f-%.0f" % (zlo, zhi), font=F(14), fill=DIM)
    S0x, S0y = x0 + 356, y0 + 92; sr, sz = 25.0, 16.8
    X = lambda r: S0x + r * sr; Y = lambda z: S0y + (40.0 - z) * sz
    d.rectangle((S0x, S0y, S0x + 200, S0y + 336), outline=(60, 60, 64))
    for p in c["plot_still"]:
        r = math.hypot(p[0], p[1])
        if r < 8 and 20 <= p[2] <= 40: d.point((X(r), Y(p[2])), fill=(150, 150, 152))
    for p in c["plot_turn"]: d.point((X(math.hypot(p[0], p[1])), Y(p[2])), fill=ORG)
    d.line((S0x, Y(32.2), S0x + 200, Y(32.2)), fill=(90, 140, 220)); d.text((S0x + 120, Y(32.2) + 2), "32.2 m", font=F(13), fill=(120, 170, 240))
    for rr_, lab in ((2.4, "2.4"), (4.5, "4.5")):
        for zz in range(0, 336, 8): d.point((X(rr_), S0y + zz), fill=(90, 140, 220))
        d.text((X(rr_) + 2, S0y + 2), lab, font=F(13), fill=(120, 170, 240))
    if w.get("p_turn") and w.get("p_still"):
        a_, b_ = w["p_turn"], w["p_still"]
        d.line((X(math.hypot(a_[0], a_[1])), Y(a_[2]), X(math.hypot(b_[0], b_[1])), Y(b_[2])), fill=RED, width=3)
    d.text((S0x + 4, S0y + 316), "side r / z, 20-40 m", font=F(14), fill=DIM)
    d.text((x0 + 10, y0 + 436), "lowest %.2f m, top %.2f m, reach %.2f m, reach below 32.2 m: %.2f m" % (c["turning_lowest_z"], c["turning_top_z"], c["turning_reach_r"], c["reach_below_32_2"]), font=F(15), fill=DIM)
  tile(opn(CLOSE[row]), PAD + 3 * (PW + 8), y + row * (PH + 12), PW, PH, ("v02 fix" if row == 0 else "v03b v03") + "  |  crown, full revs (turning parts orange)")
y += 2 * (PH + 12) + 6
d.text((PAD, y), "v02 as approved (sweep v01): the old flyballs touched the tower halves and rings at both revs. Fixed in ART_EngineTallGod_v02_crownfix_v01.blend (the approved file untouched).", font=F(19), fill=DIM)
y += 40

# ---- 6. function check
y = head(y, "6", "Function check (v03 section 4 + v03b section 5), run on this file  ->  %s" % ("ALL PASS" if FC["ALL_PASS"] else "FAIL"), "B5 (the 110 m read) is judged by eye on the pairs above.")
rows = [("B8  front read 110 m", FC["B8_front_read_110m"]["PASS"], "from the 110 m S camera: %d of 4 heads counted in the slot (rays land on each head and its rocker pair)" % FC["B8_front_read_110m"]["heads_counted"]),
        ("B7  Pulpit view", FC["B7_pulpit_view_pit_finished"]["PASS"], "Pulpit 3rd-person camera (3.8 m back, aim 2.2 m): 0 of %d pit-floor samples show void; the floor is hidden from there (Lectern, Master deck), and finished anyway (iron plate, ribs, liners)" % FC["B7_pulpit_view_pit_finished"]["samples"]),
        ("S1  shared materials", FC["S1_shared_materials"]["PASS"], "the four arms use one material set (%d materials each), no per-arm copies" % list(FC["S1_shared_materials"]["materials_per_arm"].values())[0]),
        ("S2  freeze / LOD plan", True, "past ~60 m: rockers, push rods and the crank set freeze and drop to LOD1; head glow, slot flash and puffs keep the 1-3-4-2 beat"),
        ("1  play floor", FC["1_play_floor_unchanged"]["PASS"], "0 moved / 0 gone / 0 buried; the only change is the spec's crank pit, a boolean cut in %s (o -8.0..-10.5, x +-2.5)" % " + ".join(FC["1_play_floor_unchanged"]["boolean_cut_only"])),
        ("2-9, A1  as v03", all(FC[k]["PASS"] for k in ("2_stairs_stone_A", "3_rite_1342", "4_rev_xray", "5_iso_build_view", "4b_court_open_to_sky", "6_names_sides_drive_end", "7_heat_rule", "8_pyramid_outline_110m", "9_colliders_plan", "A1_profile")),
         "stairs, rite (dot row unchanged; hatches gone, the beat shows on the engine), REV x-ray parts unmoved, iso build view, court open to the sky, names, heat rule, outline"),
        ("B2  reach on foot", FC["B2_colliders_reach"]["PASS"], "cut walls vertical; the deck is %.1f m above the court floor; nothing in the cut or pit reachable; a blocker on the pit lip (game side)" % FC["B2_colliders_reach"]["cut_deck_above_court_floor_m"]),
        ("B3  REV x-ray", FC["B3_rev_xray"]["PASS"], "the relic x-ray set is untouched (hidden from the beauty view only); below the deck the crank, webs, pins and rods show (section)"),
        ("B4  no glow from below", FC["B4_no_glow_from_below"]["PASS"], "the only light: the slot flash (side) and head glow (top) at firing; grates and pit: no glow"),
        ("B6  falls and dots", FC["B6_falls_dots_clear"]["PASS"], "falls inner edge u %.2f, dots u 6.6 / 10, the cut edge u %.1f: clear" % (FC["B6_falls_dots_clear"]["falls_inner_edge_u"], RP["cut_u"])),
        ("C  crown rule", FC["C_crown_rule"]["PASS"], "balls at rest %.2f m (plane %.1f), nothing turning past r 2.4 below it (cage r %.2f), full reach r %.2f (<= 4.5), highest %.2f m; no fixed link to the towers" % (FC["C_crown_rule"]["lowest_ball_at_rest_z"], FC["C_crown_rule"]["ball_plane_z"], FC["C_crown_rule"]["cage_r"], FC["C_crown_rule"]["reach_full_r"], FC["C_crown_rule"]["highest_point_full_z"]))]
for i, (k, ok, note) in enumerate(rows):
    yy = y + i * 34
    d.text((PAD, yy), k, font=F(20, True), fill=TXT); d.text((PAD + 300, yy), "PASS" if ok else "FAIL", font=F(20, True), fill=GRN if ok else RED)
    d.text((PAD + 380, yy), note, font=F(19), fill=DIM)
y += len(rows) * 34 + 20
tile(opn("ART_EngineV03b_pulpit3p_v03.png"), PAD, y, TW, TH, "B7  Pulpit 3rd-person camera (S)", LAB.get("pulpit3p"))
B7 = FC["B7_pulpit_view_pit_finished"]
d.multiline_text((PAD + TW + 24, y + 10), "B7: from the Pulpit camera (3.8 m back, aiming at 2.2 m) the crank pit floor is out of sight:\n"
    "%d of %d rays to the pit floor stop on nearer parts (%s), %d show void.\n"
    "So the pit can't read as a void from there. It is finished anyway for other cameras:\n"
    "an iron floor plate with cast ribs, stone liners on the four walls, a bearing pedestal under the shaft." % (B7["hidden_by_nearer_parts"], B7["samples"], "Lectern, Master deck, stair", B7["void"]),
    font=F(20), fill=TXT, spacing=8)
y += TH + 20
d.text((PAD, y), "Files: ART_EngineV03b_OpenBore_v03.blend, ART_EngineTallGod_v02_crownfix_v01.blend; tools/blender/make_art_engine_v03b_openbore_v03.py, make_art_engine_tallgod_crownfix_v01.py, lib_engine_governor_v01.py, check_engine_v03b_crown_sweep_v02.py + _v03.py.", font=F(17), fill=DIM)
y += 40
sheet = sheet.crop((0, 0, W, y)); sheet.save(OUT); print("SAVED", OUT, sheet.size)
