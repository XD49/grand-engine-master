# Art, 2026-12-04: ENGINE STAIRS A (stone) vs B (black cast iron) v01 sheet. Blender only (Eevee), no AI.
# Same cameras for both: stair close-up, ground corner, 110 m, Pulpit eye. Function check from the two Blender runs.
# Run after tools/blender/make_art_engine_stairs_ab_v01.py -- A and -- B:  python tools/art2d/compose_engine_stairs_ab_v01.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Engine stairs A stone vs B cast iron v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130)
OPTS = [("A_stone", "A  STONE: cut into the engine from the start (GM's pick)",
         ["S2 stone, one block per step, cut into the face;", "stepped stone cheek walls, stone piers", "under the Pulpit.",
          "Wear (GM's note): the bottom five steps", "worn into dips by feet, nosings rounded,", "some steps cracked and settled.",
          "Carving rule: small hand-cut tick notches", "along the upper risers (the tick-ring line).",
          "Master's steel, small repairs only: two", "broken foot steps carry a steel plate", "tread, the gap in the wall a steel rail."]),
        ("B_castiron", "B  BLACK CAST IRON: Ancient metal, cast in one piece",
         ["One-piece cast side plates keyed into", "the stone (a cast shoe at the foot), cast", "tread plates with thick nosings and a",
          "row of cast teeth under each (the tick-", "ring edge), cast balusters and columns.", "No bolts, rivets or welds.",
          "Gold rub where feet land on every", "tread, along the handrail tops, on the", "Pulpit floor and the rail at the lever.",
          "Master's steel, small repairs only: one", "steel plate on a cracked tread, one steel", "splint with a stripe on a cracked rail."])]
VIEWS = [("stair", "Stair close-up (people 1.8 m)"), ("ground", "Ground corner"), ("far", "110 m front"), ("pulpit", "Pulpit eye")]
PAD, TW, TH, NW, HEAD = 20, 840, 560, 700, 290
W = PAD + 4 * (TW + PAD) + NW + PAD
H = HEAD + 2 * (50 + TH + PAD) + 210
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE STAIRS v01: A stone vs B black cast iron, the same route to the lever", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 100),
    "Director: the stairs were always there (Ancient), stone or a dark Ancient metal unlike the Master's grey steel. Both options keep the stairs' place, route and job: every step keeps its height, run and width,\n"
    "the Pulpit deck keeps its height, and both flights on every face still climb to the Pulpit and the lever. Blender only (Eevee), no AI. Built on the ruin v01 (the rest of the engine is the same in both).\n"
    "Wear and story from GM's note 'how the Ancients worked the engine v01' (b3d8c15, PROPOSED). GM's fallen-flight ruin is NOT built here: the brief says the stairs stay usable.\n"
    "Colours: stone and bronze = the engine's plain look; black = cast iron; gold = rubbed wear; light grey + stripe = the Master's steel repairs; yellow = 1.8 m people.",
    font=F(25), fill=TXT, spacing=8)
def tile(im, x, y, label=None):
    s = min(TW / im.width, TH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26)); sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)
y = HEAD
for tag, title, notes in OPTS:
    d.text((PAD, y), title, font=F(34, True), fill=AMB)
    for i, (v, lab) in enumerate(VIEWS):
        tile(Image.open(os.path.join(RD, "ART_EngineStairs_%s_%s_v01.png" % (tag, v))).convert("RGB"), PAD + i * (TW + PAD), y + 50, lab)
    c = json.load(open(os.path.join(RD, "ART_EngineStairs_%s_function_check_v01.json" % tag), encoding="utf-8"))["stairs_%s_v01" % tag]
    ok = not (c["surface_missing_or_moved"] or c["walk_points_blocked"] or c["lever_spot_blocked"] or c["other_locked_parts_newly_buried"])
    lines = notes + ["", "FUNCTION CHECK: " + ("PASS" if ok else "FAIL"),
                     "%d flights, %d steps + %d decks: walking" % (c["flights"], c["treads_checked"], c["decks_checked"]),
                     "  surface at the old height: %s" % c["walking_surface_at_old_height"],
                     "%d head-room points: %d blocked" % (c["walk_points_checked"], len(c["walk_points_blocked"])),
                     "lever spot: %s" % ("clear" if not c["lever_spot_blocked"] else "BLOCKED"),
                     "%d other locked parts: %d buried" % (c["other_locked_parts_checked"], len(c["other_locked_parts_newly_buried"]))]
    nx, yy = PAD + 4 * (TW + PAD) + 10, y + 56
    for ln in lines:
        col = GRN if ln.endswith("PASS") else (RED if ln.endswith("FAIL") else TXT)
        d.text((nx, yy), ln, font=F(24, ln.startswith("FUNCTION")), fill=col); yy += 33
    y += 50 + TH + PAD
READ = ("READ: A reads at once as part of the engine's body: the same stone, stepped, heavy and cut in; from the ground the flights merge into the tiers. B reads as a separate black object,\n"
        "clearly unlike the Master's light grey steel, and its gold rub marks the route well; but it reads more like added machinery than 'always there'. From 110 m and the Pulpit eye the two\n"
        "barely differ (the Pulpit camera looks in at the engine, not at the stairs). Art leans A, with B's gold-rub idea kept as polished stone on the worn steps. Grey box only: no textures, snow or murals yet.")
d.multiline_text((PAD, y + 10), READ, font=F(26), fill=DIM, spacing=10)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
