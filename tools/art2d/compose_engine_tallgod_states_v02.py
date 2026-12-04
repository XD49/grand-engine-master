# Art, 2026-12-04: ENGINE v03 "TALL GOD" STATES v02 board (GM round 1 read fixes: S2 steam and water): S0 frozen ruin / S1 dry and hot / S2 coolant runs, on the shape GM APPROVED (v02, 8bd85f58).
# 3D is Blender only (Eevee), no AI on this sheet.
# Run after tools/blender/make_art_engine_tallgod_states_v02.py:
#   python tools/art2d/compose_engine_tallgod_states_v02.py
# env TG_RD=<dir> TG_OUT=<png> for a test compose.
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.environ.get("TG_RD") or os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.environ.get("TG_OUT") or os.path.join(ROOT, "reports", "board", "img", "Art - Engine v03 Tall God states v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, RED, GRN = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (235, 120, 95), (130, 210, 130)
REP = json.load(open(os.path.join(RD, "ART_EngineTallGod_states_check_v02.json"), encoding="utf-8"))
FC, RP = REP["function_check"], REP["tallgod_states_v02"]
ST = RP["states"]
PAD, TW, TH, HEAD, SIDE = 20, 840, 560, 300, 260
VIEWS = [("far_e", "110 m, from the east"), ("plaza", "plaza corner, eye height"), ("iso", "iso build view, 35 / 45 deg"), ("flank", "the east face north flank, from the plaza")]
STATES = [("S0", "S0  FROZEN RUIN", "rime on every up-facing stone (north worst); each channel ice-choked; ice curtains hang course to course, 22 m; basins iced"),
          ("S1", "S1  DRY AND HOT", "as approved (v02): dark green-grey stains with a grey salt rim down the 3 channels per flank; the fin roots glow low"),
          ("S2", "S2  COOLANT RUNS", "v02: water running over steps: a short see-through sheet per riser, a white spill lip at each tread edge, dark wet stone either side; thin steam wisps off the hot treads (no spheres)")]
W = PAD + SIDE + 4 * (TW + PAD)
CHK_H = 330
H = HEAD + 3 * (TH + PAD) + CHK_H + PAD + 110
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE v03 \"TALL GOD\" states v02: S0 frozen ruin / S1 dry and hot / S2 coolant runs, on the approved shape", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 96),
    "Shape: Tall God v02 (GM APPROVED round 2, office/art 8bd85f58), unchanged. The falls follow the same 3 channels per flank (u %s m), between the court and the corner:\n"
    "never on the centre line, court, hatches, stairs, Pulpit or trays. Each channel has a cast spout at its head (fed from the summit basins inside the body) and a flush\n"
    "drain grate at its foot on the 4.4 m tread. Below 4.4 m the terraces v02 states are the milestone's own (east face), switched with the state. S0 / S1 / S2 frost and\n"
    "fin-root glow as terraces v02 (FROST 1 / 0 / 0, glow 0 / 0.05 / 0.025). Same cameras in every state. Steam = VFX: the blockout shows thin wisp cards only; the milestone's terraces steam puffs are left out of the renders. 3D: Blender only, Eevee, no AI."
    % " / ".join("%.1f" % u for u in RP["basins_falls"]["channels_u"]),
    font=F(25), fill=TXT, spacing=8)
opn = lambda p: Image.open(p).convert("RGB") if os.path.exists(p) else None
def tile(im, x, y, label=None):
    d.rectangle((x, y, x + TW - 1, y + TH - 1), fill=(24, 24, 26))
    if im is None: d.text((x + 30, y + TH // 2 - 14), "(missing render)", font=F(26), fill=DIM)
    else:
        s = min(TW / im.width, TH / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
        sheet.paste(im, (x + (TW - im.width) // 2, y + (TH - im.height) // 2))
    if label:
        tw = d.textlength(label, font=F(22, True)); d.rectangle((x + 6, y + 6, x + 18 + tw, y + 38), fill=(20, 20, 22)); d.text((x + 12, y + 10), label, font=F(22, True), fill=TXT)
import textwrap
for r, (st, title, note) in enumerate(STATES):
    y = HEAD + r * (TH + PAD)
    d.text((PAD, y + 10), title.split("  ")[0], font=F(64, True), fill=AMB)
    d.text((PAD, y + 90), title.split("  ")[1], font=F(26, True), fill=TXT)
    d.multiline_text((PAD, y + 140), "\n".join(textwrap.wrap(note, 20)), font=F(21), fill=DIM, spacing=6)
    for c, (v, lab) in enumerate(VIEWS):
        tile(opn(os.path.join(RD, "ART_EngineTallGod_states_%s_%s_v02.png" % (st, v))), PAD + SIDE + c * (TW + PAD), y, "%s  |  %s" % (st, lab))
x0, y0 = PAD, HEAD + 3 * (TH + PAD)
d.rectangle((x0, y0, W - PAD - 1, y0 + CHK_H - 1), fill=(26, 26, 28))
ok = FC.get("ALL_PASS")
d.text((x0 + 18, y0 + 12), "FUNCTION CHECK (spec section 4, run on this file)  ->  %s" % ("ALL PASS" if ok else "FAIL"), font=F(28, True), fill=GRN if ok else RED)
sn = FC["S_states_never_across"]
rows = [("1-8 + colliders + A1", all(v.get("PASS", True) for k, v in FC.items() if isinstance(v, dict) and k != "S_states_never_across"), "as v02: the play floor 0 moved, stairs, rite (dot row on all four faces), x-ray, iso view, court open to the sky, names, heat rule, 110 m outline"),
        ("states never across", sn["PASS"], "every S0 / S2 part rides the channels: nearest to the centre line u %.2f m (court edge 4.5); nearest to a corner %.2f m" % (sn["nearest_to_centre_line_u"], sn["nearest_to_corner_m"])),
        ("state parts", True, "S0: %d ice parts; S2: %d riser sheets with spill lips and wet bands + %d steam wisps; %d spouts, %d drain grates (all states); 8 basins iced (S0) / full (S2)" % (ST["S0_parts"], ST["S2_parts"], ST.get("steam_cards", 0), ST["spouts"], ST["drains"])),
        ("heat rule (7)", FC["7_heat_rule"]["PASS"], "heat = build area = frost line, unchanged: the god is only taller; terraces state parts below 4.4 m are the milestone's own")]
yy = y0 + 62
for name, okr, note in rows:
    d.text((x0 + 18, yy), name, font=F(23, True), fill=TXT); d.text((x0 + 330, yy), "PASS" if okr else "FAIL", font=F(23, True), fill=GRN if okr else RED)
    d.text((x0 + 430, yy), note, font=F(21), fill=DIM); yy += 44
d.text((x0 + 18, yy + 14), "Texture pass (GM): the fall channels narrow a little toward the top, one more forced-perspective cue. Not drawn in this blockout.", font=F(22, True), fill=AMB)
d.text((PAD, H - 70), "Files: tools/blender/make_art_engine_tallgod_states_v02.py -> ART_EngineTallGod_states_v02.blend and renders/ART_EngineTallGod_states_*_v02.png; this sheet: tools/art2d/compose_engine_tallgod_states_v02.py",
       font=F(22), fill=DIM)
sheet.save(OUT); print("SAVED", OUT, sheet.size)
