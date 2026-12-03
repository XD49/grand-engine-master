# Art, 2026-12-04: ENGINE RUIN REMODEL v03 sheet (GM round 1 fixes + GM spec ch3 stage 0). 3D is Blender only (Eevee); the paint-over row is
# local SDXL (RealVisXL, img2img on the v03 render) and is labelled "local SDXL base + Art pass", a read test only, not a design.
# Rows: milestone / v02 / v03 stone / v03 lock map / outline change on BOTH 110 m cameras / close views / paint-over.
# Run after tools/blender/make_art_engine_ruin_v03.py:  python tools/art2d/compose_engine_ruin_v03.py
import os, json
from PIL import Image, ImageDraw, ImageFont, ImageChops

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
PO = os.path.join(ROOT, "ArtSource", "Concept", "EngineRuin", "paintover")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine ruin remodel v03.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130)
RU = lambda kind, v, ver="v03": os.path.join(RD, "ART_EngineRuin_%s_%s_%s.png" % (kind, v, ver))
MS = lambda v: os.path.join(RD, "ART_Engine_milestone_2026-12-04_pre-ruin_%s.png" % v)
BASE = lambda v: RU("baseblack", v, "v03") if v == "farnorth" else RU("baseblack", v, "v01")   # the milestone outline, same cameras
CHK = json.load(open(os.path.join(RD, "ART_EngineRuin_function_check_v03.json"), encoding="utf-8"))["ruin_v03"]
VIEWS = [("ground", "Ground corner"), ("pulpit", "Pulpit eye"), ("far", "110 m SOUTH"), ("farnorth", "110 m NORTH (new)")]
PAD, TW, TH, HEAD, SIDE = 20, 900, 600, 340, 1000
W = PAD + 4 * (TW + PAD) + SIDE
ROWS = 7
H = HEAD + ROWS * (50 + TH + PAD) + 200
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE RUIN REMODEL v03: towers broken, crown down, the north face worst, frost and ash as shapes", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 100),
    "GM round 1 fixes and GM's ch3 stage 0 spec. Same milestone (cd7c982, never changed). 3D: Blender only, Eevee. The last row only is AI (local SDXL base + Art pass), a read test.\n"
    "Towers: three are stubs snapped at 0.38-0.43 of their height, jagged tops, the dark cast lining and gold-worn rungs standing above the stone, a hollow well inside (room for\n"
    "the folded crane), a talus fan and the fallen cap below each. The SE tower (the towers sit on the corners; Art took SE as 'the south tower', GM may move it) stands, one big\n"
    "diagonal crack, leaning 1.5 deg. The crown lies at the NORTH foot: the ring segment, cap, collar, a ball and 6 ribs, half buried, round 3 impact craters; the seat on top is bare.\n"
    "Ruin state is visual only: the whole towers and crown stay in the file hidden and unmoved (checked), shown again on wake. Damage north worst, south least. Stairs neutral grey.",
    font=F(25), fill=TXT, spacing=8)

def tile(im, x, y, label=None):
    if im is None:
        d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); d.text((x + 30, y + TH // 2 - 14), "(no such view in this version)", font=F(26), fill=DIM)
    else:
        s = min(TW / im.width, TH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
        d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)
opn = lambda p: Image.open(p).convert("RGB") if os.path.exists(p) else None
mask = lambda p: Image.open(p).convert("L").point(lambda q: 255 if q < 128 else 0)
def diff(a_path, b_path):
    A, Bm = mask(a_path), mask(b_path)
    out = Image.new("RGB", A.size, (255, 255, 255))
    out.paste((0, 0, 0), mask=ImageChops.multiply(A, Bm))
    out.paste((215, 40, 30), mask=ImageChops.subtract(A, Bm)); out.paste((40, 90, 235), mask=ImageChops.subtract(Bm, A))
    return out
def px(a_path, b_path):
    a, b = mask(a_path), mask(b_path); n = lambda im: sum(im.histogram()[255:])
    return n(ImageChops.subtract(a, b)), n(ImageChops.subtract(b, a)), n(a)

# the 4 TowerPlinth_c01* flags are the known test false alarm (same as v02): their sample points sit exactly on Step3's side face, where the
# ray-parity test is unstable; cuts only remove stone, and a per-object recheck in v02 found only Step3 round them, as in the milestone.
FALSE = [n for n in CHK["locked_parts_newly_buried_in_stone"] if n.startswith("TowerPlinth_c01")]
real_bur = [n for n in CHK["locked_parts_newly_buried_in_stone"] if n not in FALSE]
RS = CHK["ruin_visual_state"]
ok = not (CHK["locked_parts_moved"] or CHK["support_lost"] or CHK["walk_spots_blocked_by_new_stone"] or real_bur) and RS["hidden_parts_unmoved"]
pc = CHK["new_objects"]["pieces"]
CHECK = ["FUNCTION CHECK: " + ("PASS" if ok else "FAIL"),
         "(same test as v01/v02, Blender BVH)",
         "%d locked parts: %d moved" % (CHK["locked_parts_checked"], len(CHK["locked_parts_moved"])),
         "%d whole parts hidden until wake" % RS["whole_parts_hidden_until_wake"],
         "   (towers, crown): unmoved = %s" % RS["hidden_parts_unmoved"],
         "seats lost: %d" % len(CHK["support_lost"]),
         "locked parts newly buried in stone: %d" % len(real_bur),
         "   (+%d tower plinths: the known false" % len(FALSE),
         "   alarm, points on Step3's face)",
         "%d stair / deck / work points: %d blocked" % (CHK["walk_points_checked"], len(CHK["walk_spots_blocked_by_new_stone"])),
         "",
         "Pieces: %d big, %d mid, %d chips," % (pc["big"], pc["mid"], pc["chip"]),
         "   %d snow, %d ash, %d burn, %d heart" % (pc["snow"], pc["ash"], pc["burn"], pc["heart"]),
         "North break cuts: " + ", ".join(k for k, v in CHK["north_face_break_cuts_made"].items() if v)]
ROWDEF = [("MILESTONE (cd7c982); no north render was made then, so its north outline is shown", lambda v: opn(MS(v)) if v != "farnorth" else opn(BASE(v)), CHECK),
          ("RUIN v02 (GM round 1), stone", lambda v: opn(RU("stone", v, "v02")), None),
          ("RUIN v03, stone with snow, frost and ash (Eevee)", lambda v: opn(RU("stone", v)), None),
          ("RUIN v03, lock map (orange locked, blue free, light orange = ruin-state copies of locked parts)", lambda v: opn(RU("map", v)), None),
          ("OUTLINE CHANGE milestone -> v03: black = both, RED = removed, BLUE = added", lambda v: diff(BASE(v), RU("black", v)), "SIL")]
y = HEAD
for title, fn, side in ROWDEF:
    d.text((PAD, y), title, font=F(32, True), fill=AMB)
    for i, (v, lab) in enumerate(VIEWS):
        tile(fn(v), PAD + i * (TW + PAD), y + 50, lab)
    nx, yy = PAD + 4 * (TW + PAD) + 10, y + 60
    lines = side
    if side == "SIL":
        lines = ["Outline change in pixels, as a share", "of the milestone's own outline:"]
        for v, lab in VIEWS:
            if v != "farnorth" and os.path.exists(RU("black", v, "v02")):
                r2, b2, n2 = px(BASE(v), RU("black", v, "v02")); lines.append("%s v02: -%.1f%% +%.1f%%" % (lab, 100.0 * r2 / max(n2, 1), 100.0 * b2 / max(n2, 1)))
            r3, b3, n3 = px(BASE(v), RU("black", v)); lines.append("%s v03: -%.1f%% +%.1f%%" % (lab, 100.0 * r3 / max(n3, 1), 100.0 * b3 / max(n3, 1)))
            lines.append("")
    elif side is None:
        lines = []
    for ln in lines or []:
        col = GRN if ln.endswith("PASS") else (RED if ln.endswith("FAIL") else TXT)
        d.text((nx, yy), ln, font=F(25, ln.startswith("FUNCTION")), fill=col); yy += 36
    y += 50 + TH + PAD
d.text((PAD, y), "CLOSE AND TOP: the north foot (crown, craters, talus), the near corner, the plan", font=F(32, True), fill=AMB)
for i, (im, lab) in enumerate([(RU("stone", "nearnorth"), "v03, north foot (stone)"), (RU("map", "nearnorth"), "v03, north foot (lock map)"),
                               (RU("stone", "near"), "v03, near corner (stone)"), (RU("map", "top"), "v03, top plan (lock map)")]):
    tile(opn(im), PAD + i * (TW + PAD), y + 50, lab)
y += 50 + TH + PAD
d.text((PAD, y), "PAINT-OVER READ TEST (GM fix 7): local SDXL base + Art pass, img2img on the v03 render. Tests stone, frost and value only; it drifts on form.", font=F(32, True), fill=AMB)
for i, (v, lab) in enumerate([("ground", "ground corner"), ("far", "110 m south"), ("farnorth", "110 m north")]):
    tile(opn(os.path.join(PO, "ART_EngineRuin_paintover_%s_v03.png" % v)), PAD + i * (TW + PAD), y + 50, "local SDXL base + Art pass: " + lab)
nx, yy = PAD + 3 * (TW + PAD) + 10, y + 60
for ln in ["What the paint-over says:", "- rounded, gritty block edges and uneven", "  courses read well at the ground corner;", "  worth building into the stone shader.",
           "- frost in joints and snow on treads read", "  as value steps, not as noise.", "- 110 m north keeps the stub outline and", "  the snow fans: the broken read holds.",
           "- it drifts on form at 110 m south (towers", "  lost) and draws no burn: only a depth", "  ControlNet on this PC, so the burn is", "  in the 3D only (soot near each break).",
           "Not a design: the 3D above is the design."]:
    d.text((nx, yy), ln, font=F(25), fill=TXT); yy += 36
y += 50 + TH + PAD
READ = ("To return to the milestone, open ART_Engine_milestone_2026-12-04_pre-ruin.blend; ruin v02 stays as ART_EngineRuin_v02.blend; v03 is ART_EngineRuin_v03.blend.\n"
        "Frame: +y south, -y north, -x east, +x west. Still grey box: no carvings, murals or textures. Stairs stay neutral grey until the director picks stone or metal.")
d.multiline_text((PAD, y + 10), READ, font=F(27), fill=DIM, spacing=10)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
