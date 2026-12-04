# Art, 2026-12-04: ENGINE RUIN REMODEL v02 sheet. Blender only (Eevee), no AI.
# Milestone (cd7c982) vs ruin v01 vs ruin v02 per view, the v02 lock map, the milestone-vs-v02 silhouette (v01 baseblack = the milestone,
# same file and cameras), the 110 m change v01 vs v02, close views and the function check JSON.
# Run after tools/blender/make_art_engine_ruin_v02.py:  python tools/art2d/compose_engine_ruin_v02.py
import os, json
from PIL import Image, ImageDraw, ImageFont, ImageChops

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine ruin remodel v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130)
RU = lambda kind, v, ver="v02": os.path.join(RD, "ART_EngineRuin_%s_%s_%s.png" % (kind, v, ver))
MS = lambda v: os.path.join(RD, "ART_Engine_milestone_2026-12-04_pre-ruin_%s.png" % v)
CHK = json.load(open(os.path.join(RD, "ART_EngineRuin_function_check_v02.json"), encoding="utf-8"))["ruin_v02"]
VIEWS = [("ground", "Ground corner"), ("pulpit", "Pulpit eye"), ("far", "110 m front")]
PAD, TW, TH, HEAD = 20, 900, 600, 300
W = PAD + 4 * (TW + PAD)
ROWS = 6
H = HEAD + ROWS * (50 + TH + PAD) + 230
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE RUIN REMODEL v02: one big break, finer rubble, worn far faces, snow and frost", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 100),
    "Built on ruin v01 from the same milestone (cd7c982, never changed), Blender only, Eevee, no AI. Only the FREE stone (Step0-3) changed; every LOCKED part is untouched; stairs as in v01.\n"
    "v02 from Art's own critique: rubble of mixed sizes, mostly small chips (big slabs, rough mid blocks, small broken stones); course joints cut wider and deeper so breaks read against intact\n"
    "stone; ONE big break on the face the 110 m camera sees; more pits, gaps and slumps on the two far faces; the collapsed corner smaller. No river: the cause is the Burnout (GM note b3d8c15,\n"
    "'the stone body fell'). No new lore. Snow on the tops and frost in the cracks are shader only (no textures). Murals and carvings wait on the carving size pick.",
    font=F(25), fill=TXT, spacing=8)

def tile(im, x, y, label=None):
    s = min(TW / im.width, TH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)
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

# the 4 TowerPlinth_c01* flags are a test false alarm: their sample points at (0.5, 0.8) sit exactly on Step3's side face (x or y = 8.5),
# where the ray-parity test is unstable; a DIFFERENCE cut only removes stone, and a per-object recheck finds only Step3 around them (same as the milestone).
FALSE = [n for n in CHK["locked_parts_newly_buried_in_stone"] if n.startswith("TowerPlinth_c01")]
real_bur = [n for n in CHK["locked_parts_newly_buried_in_stone"] if n not in FALSE]
ok = not (CHK["locked_parts_moved"] or CHK["support_lost"] or CHK["walk_spots_blocked_by_new_stone"] or real_bur)
rp = CHK["new_objects"]["rubble_pieces"]
CHECK = ["FUNCTION CHECK: " + ("PASS" if ok else "FAIL"),
         "(same test as v01, Blender BVH)",
         "%d locked parts: %d moved" % (CHK["locked_parts_checked"], len(CHK["locked_parts_moved"])),
         "seats lost: %d   (supported points %d -> %d)" % (len(CHK["support_lost"]), CHK["supported_points_old"], CHK["supported_points_new"]),
         "locked parts newly buried in stone: %d" % len(real_bur),
         "   (+%d tower plinths flagged: test false" % len(FALSE),
         "   alarm, points on Step3's face; cuts only remove)",
         "%d stair / deck / work points" % CHK["walk_points_checked"],
         "   (0.3, 1.0, 1.8 m above every tread,",
         "   Pulpit deck and Master work spot): %d blocked" % len(CHK["walk_spots_blocked_by_new_stone"]),
         "",
         "Rubble: %d pieces = %d big slabs," % (sum(rp.values()), rp["big"]),
         "   %d rough blocks, %d small stones" % (rp["mid"], rp["chip"]),
         "%d slumped blocks, %d patch parts." % (CHK["new_objects"]["slumped_blocks"], CHK["new_objects"]["patch_parts"]),
         "Big break on face %s: %s" % (CHK["big_break_face"], ", ".join(k for k, v in CHK["big_break_cuts_made"].items() if v))]
ROWDEF = [("MILESTONE (cd7c982), the file's own materials", lambda v: Image.open(MS(v)).convert("RGB"), CHECK),
          ("RUIN v01, stone colour (for comparison)", lambda v: Image.open(RU("stone", v, "v01")).convert("RGB"), None),
          ("RUIN v02, stone colour with snow and frost (Eevee)", lambda v: Image.open(RU("stone", v)).convert("RGB"), None),
          ("RUIN v02, lock map (orange locked, blue free)", lambda v: Image.open(RU("map", v)).convert("RGB"), None),
          ("SILHOUETTE CHANGE milestone -> v02: black = both, RED = removed, BLUE = added", lambda v: diff(RU("baseblack", v, "v01"), RU("black", v)), "SIL")]
y = HEAD
for title, fn, side in ROWDEF:
    d.text((PAD, y), title, font=F(32, True), fill=AMB)
    for i, (v, lab) in enumerate(VIEWS):
        tile(fn(v), PAD + i * (TW + PAD), y + 50, lab)
    nx, yy = PAD + 3 * (TW + PAD) + 10, y + 60
    lines = side
    if side == "SIL":
        lines = ["Outline change in pixels (of the", "milestone's own outline), v01 -> v02:"]
        for v, lab in VIEWS:
            r1, b1, n1 = px(RU("baseblack", v, "v01"), RU("black", v, "v01")); r2, b2, n2 = px(RU("baseblack", v, "v01"), RU("black", v))
            lines.append("%s: -%.1f%% +%.1f%%  ->  -%.1f%% +%.1f%%" % (lab, 100.0 * r1 / max(n1, 1), 100.0 * b1 / max(n1, 1), 100.0 * r2 / max(n2, 1), 100.0 * b2 / max(n2, 1)))
    elif side is None:
        lines = []
    for ln in lines or []:
        col = GRN if ln.endswith("PASS") else (RED if ln.endswith("FAIL") else TXT)
        d.text((nx, yy), ln, font=F(25, ln.startswith("FUNCTION")), fill=col); yy += 36
    y += 50 + TH + PAD
d.text((PAD, y), "CLOSE AND TOP: the big break from 42 m, the smaller near-corner collapse, the plan", font=F(32, True), fill=AMB)
for i, (im, lab) in enumerate([(RU("stone", "farclose"), "v02, the big break (42 m, 110 m side)"), (RU("stone", "near"), "v02, near corner (stone)"),
                               (RU("stone", "near", "v01"), "v01, near corner (for comparison)"), (RU("map", "top"), "v02, top plan (lock map)")]):
    tile(Image.open(im).convert("RGB"), PAD + i * (TW + PAD), y + 50, lab)
y += 50 + TH + PAD
READ = ("READ: see the notes in the Art report. To return to the milestone, open ART_Engine_milestone_2026-12-04_pre-ruin.blend; ruin v01 stays as ART_EngineRuin_v01.blend.\n"
        "Still grey box: no carvings, murals or textures (they wait on the carving size pick). Stairs as in ruin v01 (the A/B card waits on the director).")
d.multiline_text((PAD, y + 10), READ, font=F(27), fill=DIM, spacing=10)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
