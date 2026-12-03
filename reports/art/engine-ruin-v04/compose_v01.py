"""Engine ruin v04 on v03b Open Bore: the board sheet (spec section 7) + the Heart view mock-up frames.
Run (ComfyUI venv python, Pillow) in this folder after tools/blender/make_art_engine_ruin_v04_openbore.py.
  args: [renders dir] (default ArtSource/Environment/EngineGreyBox/renders)  [out name] (default ruin_v04_openbore_v01_sheet.png)
Writes (refuses to overwrite): ruin_v04_openbore_v01_sheet.png, heart4_outline_v01.png
"""
import os, sys, json
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
RD = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(HERE, sys.argv[2] if len(sys.argv) > 2 else "ruin_v04_openbore_v01_sheet.png")
OUT4 = os.path.join(HERE, "heart4_outline_v01.png" if len(sys.argv) <= 2 else "heart4_outline_test.png")
for p in (OUT, OUT4):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
RV = lambda n: os.path.join(RD, "ART_EngineRuinV04_OpenBore_%s_v01.png" % n)
WH = lambda n: os.path.join(RD, "ART_EngineV03b_%s_v03.png" % n)
J = json.load(open(os.path.join(RD, "ART_EngineRuinV04_OpenBore_check_v01.json"), encoding="utf-8"))
F = J["function_check"]; LAB = J.get("labels_px", {}); RP = J["ruin_v04_openbore_v01"]
try: FT = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=16); FB = ImageFont.load_default(size=30); FL = ImageFont.load_default(size=17)
except TypeError: FT = FS = FB = FL = ImageFont.load_default()
YEL, WHT, DARK, RED, GRN, BLU = (242, 178, 38), (232, 226, 210), (18, 18, 20), (240, 90, 70), (120, 210, 120), (150, 200, 255)
W = 2400; PAD = 16; BAR = 30

def load(p):
    if not os.path.exists(p): im = Image.new("RGB", (1536, 1024), (60, 20, 20)); ImageDraw.Draw(im).text((40, 40), "MISSING " + os.path.basename(p), fill=RED, font=FB); return im
    return Image.open(p).convert("RGB")
def labels(im, view, scale):
    d = ImageDraw.Draw(im, "RGBA")
    for k, (x, y) in LAB.get(view, {}).items():
        x, y = x * scale, y * scale
        if not (0 <= x < im.width and 0 <= y < im.height): continue
        d.ellipse((x - 5, y - 5, x + 5, y + 5), fill=YEL, outline=DARK)
        tw = d.textlength(k, font=FL); tx = min(max(4, x + 10), im.width - tw - 6); ty = max(2, y - 26)
        d.rectangle((tx - 4, ty - 2, tx + tw + 4, ty + 20), fill=(18, 18, 20, 200)); d.text((tx, ty), k, fill=YEL, font=FL)
    return im
def tile(S, im, x, y, w, h, lab, col=WHT, view=None):
    if view: im = labels(im.copy(), view, im.width / 1536.0)
    r = min(w / im.width, h / im.height); im = im.resize((int(im.width * r), int(im.height * r)), Image.LANCZOS)
    d = ImageDraw.Draw(S); d.rectangle((x, y, x + w, y + BAR), fill=DARK); d.text((x + 8, y + 5), lab, fill=col, font=FT)
    S.paste(im, (x + (w - im.width) // 2, y + BAR))

# ---- every Heart frame: the silhouette outline of the Master from the Master-only mask (shows them where cast, which is never cut, hides them) ----
HO = {}
for hk in ("heart1", "heart2", "heart3", "heart4"):
    hi = load(RV(hk)); mk = os.path.join(RD, "ART_EngineRuinV04_OpenBore_%s_mask_v01.png" % hk)
    if os.path.exists(mk):
        a = Image.open(mk).convert("RGBA").split()[3].point(lambda v: 255 if v > 40 else 0)
        k = max(3, int(round(hi.width / 1536 * 5)) | 1)
        ring = ImageChops.subtract(a.filter(ImageFilter.MaxFilter(k)), a)
        hi = hi.copy(); hi.paste(Image.new("RGB", hi.size, (255, 236, 160)), (0, 0), ring)
    HO[hk] = hi
h4 = HO["heart4"]; h4.save(OUT4)

C2 = (W - 3 * PAD) // 2; H2 = C2 * 2 // 3
C4 = (W - 5 * PAD) // 4; H4 = C4 * 2 // 3
C3 = (W - 4 * PAD) // 3; H3 = C3 * 2 // 3
rows_h = [150, (BAR + H4 + PAD) * 2 + 50, (BAR + H2 + PAD) * 2 + 50, BAR + H3 + PAD + 50, (BAR + H4 + PAD) + 50 + 330, 460]
S = Image.new("RGB", (W, sum(rows_h) + 40), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((PAD, 10), "ENGINE RUIN v04 on v03b OPEN BORE  (blockout, S0 cold look, Eevee)  +  HEART VIEW mock-up (PROPOSED name)", fill=YEL, font=FB)
d.multiline_text((PAD, 54), "GM spec: Engine ruin v04 (S frozen; N / E / W choked; the Governor fallen) and the Heart view look v01 + amendment 1. Built on ART_EngineV03b_OpenBore_v03.blend "
                 "(read only).\nEach face's ruin is its own set (Ruin_S / E / N / W) listing the woken parts it hides, so a wake swaps one face at a time. "
                 "Every stone material is tagged section=stone (Section-compatible).\nNo glow anywhere. The grey-box Master is a PLACEHOLDER. Function check: %s."
                 % ("ALL PASS" if F.get("ALL_PASS") else "SEE THE TABLE (not all pass)"), font=FS, fill=WHT, spacing=6)
y = 150
d.text((PAD, y), "1  PAIRS: v03b whole (left) | ruin v04 (right), same cameras", font=FT, fill=YEL); y += 34
PAIRS = [("far_s", "110 m from S"), ("far_e", "110 m from E"), ("plaza", "plaza corner"), ("iso", "iso 35 / 45 (build view)")]
for i, (k, lab) in enumerate(PAIRS):
    r, c = divmod(i, 2); x0 = PAD + c * 2 * (C4 + PAD); yy = y + r * (BAR + H4 + PAD)
    tile(S, load(WH(k)), x0, yy, C4, H4, "v03b whole: " + lab, BLU)
    tile(S, load(RV(k)), x0 + C4 + PAD, yy, C4, H4, "RUIN v04: " + lab, YEL)
y += (BAR + H4 + PAD) * 2 + 16
d.text((PAD, y), "2-5  CLOSE-UPS, THE NORTH FOOT, THE SUMMIT", font=FT, fill=YEL); y += 34
tile(S, load(RV("close_s")), PAD, y, C2, H2, "2  S close-up: the frozen engine in its open cut, the cracked S tower (title-screen image)", view="close_s")
tile(S, load(RV("close_e")), 2 * PAD + C2, y, C2, H2, "3  E close-up: the Choke, head 2 half-buried, a bent rocker, the stub, rungs, crane tip", view="close_e")
y += BAR + H2 + PAD
tile(S, load(RV("north_foot")), PAD, y, C2, H2, "4  the N foot: 4 Governor pieces + craters; yellow lane, red bot feed / 1.5 m keep-out, blue trays, green stair feet", view="north_foot")
tile(S, load(RV("summit")), 2 * PAD + C2, y, C2, H2, "5  summit plan: the bare seat (the Turn carved, 1-3-4-2 dots), burn rays, 3 stubs, S tower whole", view="summit")
y += BAR + H2 + PAD + 16
d.text((PAD, y), "6-7  THE STAIRS (the gate) AND ONE WAKE FRAME", font=FT, fill=YEL); y += 34
tile(S, load(RV("stairs_tp")), PAD, y, C3, H3, "6  stairs, 3rd person: worn steps, broken treads, rubble slope")
tile(S, load(RV("stairs_iso")), 2 * PAD + C3, y, C3, H3, "6  stairs, iso: still stone, colliders unchanged")
tile(S, load(RV("wake_e")), 3 * PAD + 2 * C3, y, C3, H3, "7  wake E, halfway: the crane lifts a block, head 3 shows", view="wake_e")
y += BAR + H3 + PAD + 16
d.text((PAD, y), "HEART VIEW mock-up (PROPOSED): stone is cut by a clean box along the camera -> Master line; dark rough fill; thin dark-bronze section line; cast stays; no tint, light or pulse; where cast hides the Master, a silhouette outline shows them", font=FT, fill=YEL); y += 34
HVJ = RP.get("heart_view", {})
for i, (k, lab) in enumerate((("heart1", "1  S: camera from N, Master at the S foot"), ("heart2", "2  choked: camera from S, Master at the N foot"),
                              ("heart3", "3  edge close-up: the box slices stairs A"), ("heart4", "4  hidden by the S flywheel: silhouette outline"))):
    im = HO[k]; tile(S, im, PAD + i * (C4 + PAD), y, C4, H4, lab)
    info = HVJ.get(k, {}); ms = info.get("master_seen", {})
    d.multiline_text((PAD + i * (C4 + PAD) + 4, y + BAR + H4 + 8), "cut: %s closed stone parts, %s decals hidden\nsection line: %s segments\nMaster seen through the cut: %s / %s rays (the rest: cast in front, outline)"
                     % (info.get("n_cut", "-"), info.get("hidden_open_stone_decals", "-"), info.get("section_line_segments", "-"), ms.get("seen", "-"), ms.get("rays", "-")),
                     font=FS, fill=WHT, spacing=4)
y += BAR + H4 + PAD + 80
TL = RP.get("heart_view_tag_list", {})
d.text((PAD, y), "5  STONE / CAST TAG LIST", font=FT, fill=YEL); y += 30
for k in ("cut (stone)", "stays (cast)", "never cut", "decals", "fill"):
    txt = TL.get(k, ""); d.text((PAD, y), k, font=FS, fill=YEL)
    words = txt.split(" "); line = ""; yy = y
    for w_ in words:
        if d.textlength(line + " " + w_, font=FS) > W - 260: d.text((PAD + 200, yy), line, font=FS, fill=WHT); yy += 22; line = w_
        else: line = (line + " " + w_).strip()
    d.text((PAD + 200, yy), line, font=FS, fill=WHT); y = yy + 30
y += 10
d.text((PAD, y), "8  FUNCTION CHECK (spec section 6 + Systems 8a)", font=FT, fill=YEL); y += 34
ROWS = [("1_play_floor_unchanged", "1  play floor unchanged (visual only)"), ("2_choke_behind_o11_above_landing", "2  Choke behind o -11, above 4.4 m"),
        ("3_rev_xray_sees_through", "3  REV x-ray sees through (section-tagged stone)"), ("4_no_glow", "4  no glow"),
        ("5_governor_pieces_clear", "5  Governor pieces clear (>= 1.5 m)"), ("6_stairs_read_stone", "6  stairs read as stone"),
        ("7_one_set_per_face", "7  one ruin set per face"), ("8a_systems", "8a Systems answers")]
for j, (k, lab) in enumerate(ROWS):
    v = F.get(k, {}); ok = v.get("PASS"); col = GRN if ok else (RED if ok is False else WHT)
    extra = ""
    if k == "5_governor_pieces_clear": extra = "closest: " + ", ".join("%s %.1f m" % (p.split("_")[0], q["min_m"]) for p, q in v.get("pieces", {}).items())
    if k == "6_stairs_read_stone": extra = "rays on stone %s / %s" % (v.get("hits", {}).get("stone", "-"), v.get("samples", "-"))
    if k == "2_choke_behind_o11_above_landing": extra = "outside: %s" % (v.get("outside") or "none")
    d.text((PAD, y + j * 30), lab, font=FT, fill=WHT); d.text((PAD + 640, y + j * 30), "PASS" if ok else ("FAIL" if ok is False else "-"), font=FT, fill=col)
    d.text((PAD + 760, y + j * 30), (extra or v.get("note", ""))[:150], font=FS, fill=(205, 205, 205))
S.save(OUT); print("WROTE", OUT, S.size)
