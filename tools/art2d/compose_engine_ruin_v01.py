# Art, 2026-12-04: ENGINE RUIN REMODEL v01 sheet. Blender only (Eevee), no AI pass.
# Milestone (cd7c982, ART_Engine_milestone_2026-12-04_pre-ruin) vs ruin v01 (ART_EngineRuin_v01.blend), per view,
# the old-vs-new silhouette (black = both, RED = milestone only (removed), BLUE = ruin only (added)) and the function check JSON.
# Run after tools/blender/make_art_engine_ruin_v01.py:  python tools/art2d/compose_engine_ruin_v01.py
import os, json
from PIL import Image, ImageDraw, ImageFont, ImageChops

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine ruin remodel v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130)
RU = lambda kind, v: os.path.join(RD, "ART_EngineRuin_%s_%s_v01.png" % (kind, v))
MS = lambda v: os.path.join(RD, "ART_Engine_milestone_2026-12-04_pre-ruin_%s.png" % v)
MS_TOP = os.path.join(RD, "ART_EngineSilPass_base_top_shade_v01.png")  # same base state as the milestone (v07 + towers 19.5 m), top plan
CHK = json.load(open(os.path.join(RD, "ART_EngineRuin_function_check_v01.json"), encoding="utf-8"))["ruin_v01"]
VIEWS = [("ground", "Ground corner"), ("pulpit", "Pulpit eye"), ("far", "110 m front")]
PAD, TW, TH, HEAD = 20, 900, 600, 300
W = PAD + 4 * (TW + PAD)
ROWS = 5
H = HEAD + ROWS * (50 + TH + PAD) + 260
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE RUIN REMODEL v01: the blue (free) stone remodelled as a ruin, in Blender only", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 100),
    "Director 12-04: keep the current silhouette as a milestone, no AI pass, remodel the blue part in Blender from the concepts. Milestone = commit cd7c982, ART_Engine_milestone_2026-12-04_pre-ruin.blend (never overwritten).\n"
    "Only the FREE stone changed (the stepped pyramid D10, Step0-3). Every LOCKED part (orange) is the milestone object, untouched. S2 scale: 2 m courses, 3-5 m blocks; joint grooves, tread pits,\n"
    "chipped edges, missing and slumped blocks, broken corners; the near corner collapsed into a rubble slope, a smaller fall at the back corner. The Master's patches: thin grey steel shoring frame,\n"
    "timber cribbing, straps, plates and a narrow steel stair with one black and yellow stripe. Carvings wait (K not picked). Map colours: orange = locked, blue = free stone, purple = draft, grey/brown/yellow = patches.",
    font=F(25), fill=TXT, spacing=8)

def tile(im, x, y, label=None):
    s = min(TW / im.width, TH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)
def diff(v):
    a = Image.open(RU("baseblack", v)).convert("L"); b = Image.open(RU("black", v)).convert("L")
    A = a.point(lambda p: 255 if p < 128 else 0); Bm = b.point(lambda p: 255 if p < 128 else 0)
    out = Image.new("RGB", a.size, (255, 255, 255))
    out.paste((0, 0, 0), mask=ImageChops.multiply(A, Bm))
    out.paste((215, 40, 30), mask=ImageChops.subtract(A, Bm)); out.paste((40, 90, 235), mask=ImageChops.subtract(Bm, A))
    return out
def px(v):
    a = Image.open(RU("baseblack", v)).convert("L").point(lambda p: 255 if p < 128 else 0)
    b = Image.open(RU("black", v)).convert("L").point(lambda p: 255 if p < 128 else 0)
    n = lambda im: sum(im.histogram()[255:])
    return n(ImageChops.subtract(a, b)), n(ImageChops.subtract(b, a)), n(a)

ok = not (CHK["locked_parts_moved"] or CHK["support_lost"] or CHK["walk_spots_blocked_by_new_stone"] or CHK["locked_parts_newly_buried_in_stone"])
CHECK = ["FUNCTION CHECK: " + ("PASS" if ok else "FAIL"),
         "(same test as the silhouette pass, Blender BVH)",
         "%d locked parts: %d moved" % (CHK["locked_parts_checked"], len(CHK["locked_parts_moved"])),
         "seats lost: %d   (supported points %d -> %d)" % (len(CHK["support_lost"]), CHK["supported_points_old"], CHK["supported_points_new"]),
         "locked parts newly buried in stone: %d" % len(CHK["locked_parts_newly_buried_in_stone"]),
         "%d stair / deck / work points" % CHK["walk_points_checked"],
         "   (0.3, 1.0, 1.8 m above every tread,",
         "   Pulpit deck and Master work spot): %d blocked" % len(CHK["walk_spots_blocked_by_new_stone"]),
         "",
         "New: %d slumped blocks, %d rubble blocks," % (CHK["new_objects"]["slumped_blocks"], CHK["new_objects"]["rubble_blocks"]),
         "%d patch parts (steel, timber, stripe)." % CHK["new_objects"]["patch_parts"],
         "Keep-outs: every locked part + 0.8 m; the",
         "four working arms (|axis| < 10.5 m) are only",
         "grooved, never cut deep; hoppers kept clear."]
ROWDEF = [("MILESTONE (cd7c982), the file's own materials", lambda v: Image.open(MS(v)).convert("RGB"), CHECK),
          ("RUIN v01, stone colour (Eevee)", lambda v: Image.open(RU("stone", v)).convert("RGB"), None),
          ("RUIN v01, lock map (orange locked, blue free)", lambda v: Image.open(RU("map", v)).convert("RGB"), None),
          ("SILHOUETTE CHANGE: black = both, RED = removed, BLUE = added", diff, "SIL")]
y = HEAD
for title, fn, side in ROWDEF:
    d.text((PAD, y), title, font=F(32, True), fill=AMB)
    for i, (v, lab) in enumerate(VIEWS):
        tile(fn(v), PAD + i * (TW + PAD), y + 50, lab)
    nx, yy = PAD + 3 * (TW + PAD) + 10, y + 60
    lines = side
    if side == "SIL":
        lines = ["Outline change in pixels (of the", "milestone's own outline):"]
        for v, lab in VIEWS:
            r, b, n = px(v); lines.append("%s: -%.1f%%  +%.1f%%" % (lab, 100.0 * r / max(n, 1), 100.0 * b / max(n, 1)))
        lines += ["", "The ruin shows from the ground and from", "the near corner (the rubble slope adds", "outline at the foot, the broken corners", "remove it at the top of each tier).", "From the Pulpit it barely changes: the", "locked parts fill that view. From 110 m", "the engine keeps its milestone outline."]
    elif side is None:
        lines = []
    for ln in lines or []:
        col = GRN if ln.endswith("PASS") else (RED if ln.endswith("FAIL") else TXT)
        d.text((nx, yy), ln, font=F(25, ln.startswith("FUNCTION")), fill=col); yy += 36
    y += 50 + TH + PAD
d.text((PAD, y), "CLOSE AND TOP: the collapsed near corner and the plan", font=F(32, True), fill=AMB)
for i, (im, lab) in enumerate([(RU("stone", "near"), "Ruin, near corner (stone)"), (RU("map", "near"), "Ruin, near corner (lock map)"),
                               (MS_TOP, "Milestone, top plan"), (RU("map", "top"), "Ruin, top plan (lock map)")]):
    tile(Image.open(im).convert("RGB"), PAD + i * (TW + PAD), y + 50, lab)
y += 50 + TH + PAD
READ = ("READ: the blue stone now reads old, broken and patched: worn tiers, broken corners, a collapsed near corner with a rubble slope and the Master's steel frame,\n"
        "cribbing and stair. Nothing locked moved and every stair, deck and work spot is still clear. Still flat-shaded grey box: no carvings, no textures, no snow yet.\n"
        "To return to the milestone, open ART_Engine_milestone_2026-12-04_pre-ruin.blend. Next if liked: a v02 with more wear on the far faces, then the carving size (K).")
d.multiline_text((PAD, y + 10), READ, font=F(27), fill=DIM, spacing=10)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
