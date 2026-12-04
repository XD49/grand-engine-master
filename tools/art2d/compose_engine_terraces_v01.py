# Art, 2026-12-04: COOLING TERRACES v01 sheet (GM spec v03, office/gm bd58fc4; director signed). 3D is Blender only (Eevee), no AI.
# Rows: before (the milestone, cd7c982) / S0 frozen ruin / S1 dry and hot / S2 coolant runs, each at the same cameras;
# outline change at 110 m; the heat strip (one riser, before and after T5); the function check; the course table.
# Run after tools/blender/make_art_engine_terraces_v01.py:  python tools/art2d/compose_engine_terraces_v01.py
import os, json
from PIL import Image, ImageDraw, ImageFont, ImageChops

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.environ.get("TR_TESTDIR") or os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(os.environ.get("TR_TESTDIR") or os.path.join(ROOT, "reports", "board", "img"), "Art - Engine cooling terraces v01.png")
if os.path.exists(OUT) and not os.environ.get("TR_TESTDIR"): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130)
P = lambda n: os.path.join(RD, "ART_EngineTerraces_%s_v01.png" % n)
CHK = json.load(open(os.path.join(RD, "ART_EngineTerraces_function_check_v01.json"), encoding="utf-8"))["terraces_v01"]
PAD, TW, TH, HEAD, SIDE = 20, 900, 600, 330, 1000
W = PAD + 4 * (TW + PAD) + SIDE
SW, SH_ = 560, 373
H = HEAD + 5 * (50 + TH + PAD) + 2 * (50 + SH_ + 40) + 420
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE COOLING TERRACES v01: the stepped pyramid as four bands of low courses, cooled by falls (east face shown)", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 98),
    "GM's Cooling terraces spec v03 (office/gm bd58fc4), director signed. On a NEW milestone file, ART_Engine_milestone_terraces_v01.blend; the milestone (cd7c982) and ruin v03 are untouched.\n"
    "25 courses: Intake 0.4 footing + 2 x 0.9 | Compression 3 x 0.73 | Power 4 x 0.55 | Exhaust 5 x 0.44 + course lines on the two top tiers (5 + 5). Every landing stays on its locked height.\n"
    "Each course has a vertical face and steps back, cut out of the riser only; each course is a slightly different stone in the shader (a texture-pass proposal). Corner buttress strips stay whole, so the corner ridges run unbroken to the towers. Fins in hand-span rows on every course face.\n"
    "Stone stairs A replace the steel flights on all four faces: each step its own stone, stone cheek walls, the gold rub as polished stone, the Master's steel only resting loose at two broken foot treads.\n"
    "The cooling falls are built on the east face only for this board. 3D: Blender only, Eevee, no AI. Steam and shimmer are drawn as soft shapes so they read in a still.",
    font=F(26), fill=TXT, spacing=8)
def tile(im, x, y, label=None, w=TW, h=TH):
    d.rectangle((x, y, x + w - 1, y + h - 1), fill=(24, 24, 26))
    if im is None: d.text((x + 30, y + h // 2 - 14), "(not rendered)", font=F(26), fill=DIM)
    else:
        s = min(w / im.width, h / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
        sheet.paste(im, (x + (w - im.width) // 2, y + (h - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)
opn = lambda p: Image.open(p).convert("RGB") if os.path.exists(p) else None
mask = lambda p: Image.open(p).convert("L").point(lambda q: 255 if q < 128 else 0)
def diff(a, b):
    A, B = mask(a), mask(b); out = Image.new("RGB", A.size, (255, 255, 255))
    out.paste((0, 0, 0), mask=ImageChops.multiply(A, B)); out.paste((215, 40, 30), mask=ImageChops.subtract(A, B)); out.paste((40, 90, 235), mask=ImageChops.subtract(B, A))
    return out
def px(a, b):
    A, B = mask(a), mask(b); n = lambda im: sum(im.histogram()[255:])
    return n(ImageChops.subtract(A, B)), n(ImageChops.subtract(B, A)), n(A)

ok = CHK["FUNCTION_CHECK"] == "PASS"
CHECK = ["FUNCTION CHECK: " + CHK["FUNCTION_CHECK"], "(Blender BVH + exact solid test)",
         "%d locked parts: %d moved" % (CHK["locked_parts_checked"], len(CHK["locked_parts_moved"])),
         "seats lost: %d   contact lost: %d" % (len(CHK["locked_parts_seat_lost"]), len(CHK["locked_parts_contact_lost"])),
         "newly buried in new stone: %d" % len(CHK["locked_parts_newly_buried"]),
         "stair surfaces at old height: " + CHK["stairs_A"]["walking_surface_at_old_height"],
         "%d stair / Pulpit / people points:" % CHK["walk_points_checked"], "   %d blocked; lever spot: %d blocked" % (len(CHK["walk_points_blocked"]), len(CHK["lever_spot_blocked"])),
         "new solids in tower footprints: %d" % len(CHK["new_solids_in_tower_footprints"]), "new solids standing free in the", "   crane swing: %d (flush details: %d)" % (CHK["new_solids_standing_free_in_crane_swing"], CHK["new_flush_details_in_crane_zone"]),
         "", "Full-height piers (locked parts there):"]
for k, v in CHK["full_height_piers_for_locked_parts"].items():
    CHECK.append("  %s: %s" % (k.replace(" riser", ""), ", ".join(v)[:44]))
VIEWS = [("east110", "110 m EAST"), ("ground", "Ground corner (SE)"), ("close", "Riser close-up, east"), ("far", "110 m SOUTH")]
ROWS = [("BEFORE: the milestone (cd7c982), steel flights, plain risers", "before", CHECK),
        ("S0 FROZEN RUIN: rimed fins, ice-choked channels, ice curtains, ice in the basins, green stains below the drains, north worst", "S0",
         ["S0: the engine before the first", "fire. FROST shows on every", "up-facing face, heavier north.", "Ice curtains hang where the", "falls were; the basins and", "drains are iced over."]),
        ("S1 DRY AND HOT: dry channels with salt lines and green stains; no water, so no steam; heat as shimmer and a fin-root glow", "S1",
         ["S1: awake, before T5.", "The fin roots glow (heat", "reads at the riser, not the", "landing). Shimmer bands over", "the Power and Exhaust bands", "stand in for a screen effect."]),
        ("S2 COOLANT RUNS (T5, coolant_on): thin pale-green falls cascade course to course, steam where they meet hot fins", "S2",
         ["S2: from T5. Each band has a", "fall per flank, spout at the", "head, a covered drain at the", "foot; the water passes under", "each landing to the next", "band's spout, then to the basins", "at the Intake foot and out by", "the drains."])]
y = HEAD
for title, st, side in ROWS:
    d.text((PAD, y), title, font=F(30, True), fill=AMB)
    for i, (v, lab) in enumerate(VIEWS):
        name = "%s_%s" % (st, v)
        if v == "far" and st not in ("before", "S1"): im = None; lab2 = lab + " (S1 only)"
        else: im = opn(P(name)); lab2 = lab
        tile(im, PAD + i * (TW + PAD), y + 50, lab2)
    nx, yy = PAD + 4 * (TW + PAD) + 10, y + 60
    for ln in side:
        col = GRN if ln.endswith("PASS") else (RED if ln.endswith("FAIL") else TXT)
        d.text((nx, yy), ln, font=F(25, ln.startswith("FUNCTION")), fill=col); yy += 36
    y += 50 + TH + PAD
# outline row
d.text((PAD, y), "OUTLINE CHANGE milestone -> terraces (S1): black = both, RED = removed, BLUE = added. Still a pyramid.", font=F(30, True), fill=AMB)
lines = ["Outline change in pixels, as a", "share of the milestone's outline:"]
for i, (v, lab) in enumerate((("east110", "110 m EAST"), ("far", "110 m SOUTH"))):
    a, b = P("beforeblack_" + v), P("afterblack_" + v)
    if os.path.exists(a) and os.path.exists(b):
        tile(diff(a, b), PAD + i * (TW + PAD), y + 50, lab)
        r, bl, n = px(a, b); lines.append("%s: -%.2f%% +%.2f%%" % (lab, 100.0 * r / max(n, 1), 100.0 * bl / max(n, 1)))
    else: tile(None, PAD + i * (TW + PAD), y + 50, lab)
tile(opn(P("S1_far")), PAD + 2 * (TW + PAD), y + 50, "110 m SOUTH, S1 (stone stairs from the far camera)")
tile(opn(P("before_far")), PAD + 3 * (TW + PAD), y + 50, "110 m SOUTH, before (steel flights)")
nx, yy = PAD + 4 * (TW + PAD) + 10, y + 60
for ln in lines: d.text((nx, yy), ln, font=F(25), fill=TXT); yy += 36
y += 50 + TH + PAD
# heat strip
d.text((PAD, y), "HEAT STRIP, one Intake riser (east, south flank), the A1 heat value read for display only: BEFORE T5 (no coolant)", font=F(30, True), fill=AMB)
HN = [("cold", "COLD"), ("base", "BASE"), ("hot", "HOT"), ("nearred", "NEAR THE RED LINE"), ("meltdown", "MELTDOWN")]
for row, (t, tt) in enumerate((("pre", "BEFORE T5"), ("post", "AFTER T5 (coolant_on)"))):
    if row == 1:
        d.text((PAD, y), "HEAT STRIP, the same riser: AFTER T5 (coolant_on): the falls run; steam grows with the heat; the glow is held down", font=F(30, True), fill=AMB)
    for i, (h, lab) in enumerate(HN):
        tile(opn(P("heat_%s_%s" % (h, t))), PAD + i * (SW + 30), y + 50, lab, SW, SH_)
    y += 50 + SH_ + 40
nx = PAD + 5 * (SW + 30); yy = y - 2 * (50 + SH_ + 40) + 60
for ln in ["Before T5: cold = rime and ice;", "base = dry, salt, a faint root glow;", "hot = glow + shimmer; near red =", "red glow climbing the fins;",
           "meltdown = the fins white-hot.", "", "After T5: cold = thin falls, some", "ice left; base -> meltdown = steam", "grows from a wisp to a cloud while", "the glow stays lower than before.",
           "", "('Cooling' is the after-T5 row read", "as the heat falls back.)"]:
    d.text((nx, yy), ln, font=F(25), fill=TXT); yy += 36
# course table and flags for GM
B = CHK["bands"]
tbl = ["COURSES: " + "  |  ".join("%s %s: %d x %s m, back %.2f m a course, band %.2f m, ~%.0f deg" % (k, v["tier"], v["courses"], "/".join("%.2f" % c for c in v["course_heights_m"]), v["setback_per_course_m"], v["band_setback_m"], v["batter_deg"]) for k, v in B.items()),
       "FOR GM: (1) the Intake can't round 2.2 m to 0.9 m courses within 0.1 m, so it is a 0.4 footing (level with the mural shelf) + 2 x 0.9. (2) 0.35 m back on EVERY course would make the 0.44 m",
       "Exhaust courses a 38 deg stair and pull the Exhaust landing edge in 1.4 m; Art scaled the step back with the course height (0.35 / 0.29 / 0.21 / 0.17) so every band reads one ~20 deg batter and no",
       "landing edge moves in more than %.2f m. Landings keep their heights; their outer edges move in by: %s. Your call: keep this, or 0.35 everywhere." % (max(CHK["landing_outer_edge_moved_in_m"].values()), ", ".join("%s %.2f m" % kv for kv in CHK["landing_outer_edge_moved_in_m"].items())),
       "(3) The two top tiers get course lines only (no setback), so the crown seat shoulder and the Turn on it are unchanged. Frame: +y south, -y north, -x east, +x west."]
for i, ln in enumerate(tbl): d.text((PAD, y + 10 + i * 40), ln, font=F(26, i == 0), fill=TXT if i else AMB)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
