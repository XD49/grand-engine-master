"""Turntable v07 CHAIN TONG + VISIBLE DRIVE: labelled loops (GIF + mp4), v05 | v06 | v07 side-by-side loops (corner + close), and one sheet
with a top-down plan view on every strip frame (pins as dots, link lengths, the fixed crown's toothed tracks).
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after turntable_v07.py has rendered:  (default)  and  pair
Writes (refuses to overwrite; add `sheet` to rebuild the sheet only):
  turntable_{close,corner}_v07.gif/.mp4         single unit, 3 tongs
  turntable_pair_{build,close}_v07.mp4          the corner pair, meshing A, with the clash check
  turntable_{corner,close}_v05_v06_v07.mp4      v05 | v06 | v07, same camera
  turntable_v07_sheet.png
"""
import os, sys, json, math, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
J = lambda *p: os.path.join(HERE, *p); V5 = lambda *p: os.path.join(HERE, "..", "turntable-v05", *p); V6 = lambda *p: os.path.join(HERE, "..", "turntable-v06", *p)
SHEET_ONLY = "sheet" in sys.argv[1:]
OUTS = [J("turntable_v07_sheet.png")] + ([] if SHEET_ONLY else [J("turntable_%s_v07.%s" % (k, e)) for k in ("close", "corner") for e in ("gif", "mp4")] +
        [J("turntable_pair_%s_v07.mp4" % k) for k in ("build", "close")] + [J("turntable_%s_v05_v06_v07.mp4" % k) for k in ("corner", "close")])
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15); FB = ImageFont.load_default(size=26); FT = ImageFont.load_default(size=12)
except TypeError: F = FS = FB = FT = ImageFont.load_default()
M1 = json.load(open(J("meta_v07.json"))); M2 = json.load(open(J("meta_v07_pair_mesh.json"))); M6 = json.load(open(V6("meta_v06_pair_mesh.json")))
FPS = M1["gfps"]; PH = M1["drop_phases_deg"]; OMEGA = 144.0; PL = M1["plan"]
YEL, WHT, DARK, BLU, GRN = (242, 178, 38), (232, 226, 210), (18, 18, 20), (120, 200, 255), (140, 220, 140)
PEAK = max(M1["max_z"].get(k, 0) for k in ("TTIn", "TTOut"))
CAP = "chain tong on a winch drum + guide prongs; arm driven by pinions rolling on a fixed toothed crown; hold %d..+%d, jaws open +%d" % (PH["wait"], PH["hold_end"], PH["open"])
def verdict(m):
    c = m["clash_frames"]
    return "closest pass: tongs %.2f m apart, links %.2f m  |  %s" % (m["min_tong_gap"], m["min_finger_gap"], "NO clash in the loop" if c == 0 else "CLASH in %d frames (red rings)" % c)
def bars(im, top, bot, col=YEL):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), top, fill=col, font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), bot, fill=(225, 225, 225), font=FS); return im
def encode(tmp, out, w=720, gif=True):
    pat = os.path.join(tmp, "f%03d.png")
    if gif: subprocess.run([FF, "-loglevel", "error", "-framerate", str(FPS), "-i", pat, "-filter_complex",
                            "scale=%d:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3" % w, "-loop", "0", out + ".gif"], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(FPS), "-i", pat, "-vf", "pad=ceil(iw/2)*2:ceil(ih/2)*2",
                    "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", out + ".mp4"], check=True)
def frames(fd): return sorted(f for f in os.listdir(fd) if f.endswith(".png"))
LOOPS = [("close", "frames_close_v07", "close-up: in-Turntable drops into the machine hopper", CAP, True),
         ("corner", "frames_corner_v07", "90 deg corner: out-Turntable drops the bar onto the out-belt", CAP, True),
         ("pair_build", "frames_build_v07_pair_mesh", "corner pair, build view", verdict(M2), False),
         ("pair_close", "frames_close_v07_pair_mesh", "corner pair, close-up", verdict(M2), False)]
for k, fd, title, bot, gif in ([] if SHEET_ONLY else LOOPS):
    fd = J(fd); fr = frames(fd); tmp = tempfile.mkdtemp(prefix="tt07_")
    for f in fr: bars(Image.open(os.path.join(fd, f)).convert("RGB"), "TURNTABLE (PROPOSED name)  v07 chain tong + drive   " + title, bot).save(os.path.join(tmp, f))
    encode(tmp, J("turntable_%s_v07" % k), 960 if k == "pair_build" else 720, gif); shutil.rmtree(tmp); print("WROTE", k, len(fr))
if not SHEET_ONLY:
    for k in ("corner", "close"):
        f7 = frames(J("frames_%s_v07" % k)); tmp = tempfile.mkdtemp(prefix="tt050607_")
        for i, f in enumerate(f7):
            a = bars(Image.open(V5("frames_%s_v05" % k, f)).convert("RGB"), "v05: one finger that stretches", "director: not mechanical", BLU)
            b = bars(Image.open(V6("frames_%s_v06" % k, f)).convert("RGB"), "v06: rigid two-link arm + sliding ram", "GM: ram reads as stretching; no drive", BLU)
            c = bars(Image.open(J("frames_%s_v07" % k, f)).convert("RGB"), "v07: chain tong + toothed drive", "every joint has a visible reason to move")
            S = Image.new("RGB", (a.width * 3 + 16, a.height), YEL); S.paste(a, (0, 0)); S.paste(b, (a.width + 8, 0)); S.paste(c, (2 * a.width + 16, 0))
            S.save(os.path.join(tmp, "f%03d.png" % i))
        encode(tmp, J("turntable_%s_v05_v06_v07" % k), 1920, gif=False); shutil.rmtree(tmp); print("WROTE v05|v06|v07", k, len(f7))

# ---------------- plan view (top-down) ----------------
def plan_view(fr, size=230):
    """the out-Turntable from above at one strip frame: fixed crown tracks (toothed = yellow), rim, pins as dots, links labelled"""
    im = Image.new("RGBA", (size, size), (14, 14, 16, 230)); d = ImageDraw.Draw(im); c = PL["c"]; R = 1.35; s = size / (2 * R)
    P_ = lambda x, y: ((x - c[0] + R) * s, (c[1] + R - y) * s)
    def circ(r, col, w=1):
        d.ellipse((size / 2 - r * s, size / 2 - r * s, size / 2 + r * s, size / 2 + r * s), outline=col, width=w)
    circ(PL["track_r"], (90, 90, 90), 2); circ(PL["rim"], (150, 150, 150), 1)
    for a0, a1 in PL["arcs"]["A"]:                       # PIL angles run clockwise from +x on screen = -world angle
        r = PL["track_r"] * s; d.arc((size / 2 - r, size / 2 - r, size / 2 + r, size / 2 + r), -a1, -a0, fill=YEL, width=4)
    for key, lab in (("sg", "grab"), ("sd", "drop")):
        x, y = P_(*PL[key]); d.line((x - 6, y - 6, x + 6, y + 6), fill=GRN, width=2); d.line((x - 6, y + 6, x + 6, y - 6), fill=GRN, width=2)
        d.text((x + 6, y - 14), lab, fill=GRN, font=FT)
    reach = [math.hypot(t["W"][0] - c[0], t["W"][1] - c[1]) for t in fr["tongs"]]; act = reach.index(max(reach))
    for i, t in enumerate(fr["tongs"]):
        H, E, W_ = P_(*t["H"]), P_(*t["E"]), P_(*t["W"]); col = WHT if i == act else (150, 150, 150)
        d.line(H + E, fill=col, width=3); d.line(E + W_, fill=col, width=2)
        for q, rr in ((H, 5), (E, 4), (W_, 4)): d.ellipse((q[0] - rr, q[1] - rr, q[0] + rr, q[1] + rr), fill=YEL if q is H else col)
        if i == act:
            for a_, b_ in ((H, E), (E, W_)): d.text(((a_[0] + b_[0]) / 2 + 3, (a_[1] + b_[1]) / 2 - 6), "0.42", fill=BLU, font=FT)
    d.text((4, 2), "top view  (yellow arc = crown teeth)", fill=(200, 200, 200), font=FT)
    d.text((4, size - 15), "dots: shoulder pin (pinions), elbow, wrist", fill=(200, 200, 200), font=FT); return im

# ---------------- sheet ----------------
STEPS = {-40: "r -40  arriving: pinions roll onto the teeth, arm opens", -28: "r -28  over the belt, holding still", 0: "r 0  holding: the teeth turn the elbow as the ring turns",
         13: "r +13  still holding: 45 deg = 0.31 s", 24: "r +24  drum pays out 0.1 m of chain, jaws open", 52: "r +52  bar on the belt, the arm folding"}
fc = J("frames_corner_v07"); TW, TH, BAR = 628, 353, 30; GAP = 8
W = 1920; HEAD = 120
S = Image.new("RGB", (W, HEAD + (BAR + TH + GAP) * 2 + 20 + (BAR + 540) * 2 + 40 + 330), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((12, 10), "TURNTABLE v07  CHAIN TONG + VISIBLE DRIVE  (GM round 1 on v06; meshing A, 2.5 s per turn, drop timing kept)", fill=YEL, font=FB)
d.text((12, 48), "GM on v06: replace the telescoping ram with a chain from a winch drum, guide prongs so the tong cannot swing; \"every joint needs a visible reason to move\"; plan views.", fill=WHT, font=F)
d.text((12, 80), "v07: the tong hangs on a chain from a ribbed winch drum under the wrist; a FIXED bolted crown over the hub carries toothed tracks where the arm moves; pinions on each hinge pin roll on them. Loops at %d fps." % FPS, fill=WHT, font=FS)
for i, fr in enumerate(PL["frames"]):
    t = fr["t"]; fi = int(round(t * FPS)) % len(frames(fc)); im = Image.open(os.path.join(fc, "f%03d.png" % fi)).convert("RGB")
    im = im.crop((int(im.width * 0.30), int(im.height * 0.12), int(im.width * 0.82), int(im.height * 0.64))).resize((TW, TH), Image.LANCZOS)
    pv = plan_view(fr); im.paste(pv, (TW - pv.width - 4, TH - pv.height - 4), pv)
    x = 12 + (i % 3) * (TW + GAP); y = HEAD + (i // 3) * (BAR + TH + GAP); d.rectangle((x, y, x + TW, y + BAR), fill=DARK)
    d.text((x + 6, y + 4), STEPS.get(fr["r"], "r %d" % fr["r"]), fill=YEL if i in (1, 2, 3) else WHT, font=F); S.paste(im, (x, y + BAR))
y = HEAD + (BAR + TH + GAP) * 2 + 20
PANELS = [[(V6("corner_v06.png"), "v06: the corner mid-hold (sliding ram, no visible drive)", BLU), (J("corner_v07.png"), "v07: the corner mid-hold (chain tong, toothed crown drive)", YEL)],
          [(J("detail_v07.png"), "v07 detail at the grab: crown teeth, hinge pinions, drive chain, drum, prongs", WHT), (J("close_v07_pair_mesh.png"), "v07 corner pair, meshing A, at its " + verdict(M2), WHT)]]
for row in PANELS:
    for i, (fn, lab, col) in enumerate(row):
        im = Image.open(fn).convert("RGB").resize((948, 533), Image.LANCZOS); x = 12 + i * 956
        d.rectangle((x, y, x + 948, y + BAR), fill=DARK); d.text((x + 6, y + 4), lab, fill=col, font=FS); S.paste(im, (x, y + BAR))
    y += BAR + 540 + 20
dt = lambda a, b: "%.2f s" % ((b - a) / OMEGA)
rows = [("part / phase", "", "", "v07"),
        ("tong", "chain + winch drum", "", "the ram is gone: a ribbed drum under the wrist turns as the chain pays out; the tong rides tight under it at 0.93 m between 2 guide prongs"),
        ("drive", "fixed toothed crown", "", "bolted on a fixed mast over the hub; teeth only where the arm moves (a plain band elsewhere locks it folded)"),
        ("", "2 pinions per hinge", "", "upper pinion on link 1 = shoulder; lower pinion turns a roller chain along link 1 to a sprocket on the forearm = elbow"),
        ("arm", "2 links, 0.42 + 0.42 m", "", "as v06: forged links on pins, fixed length (0 errors), the wrist runs straight to the station"),
        ("rotor", "hub 1.40 (v06 1.28)", "", "raised 12 cm so the drum fits under the wrist with the tong still riding at 0.93; peak %.2f m (crown bolts) <= 1.6" % PEAK),
        ("hold / drop", "%d -> +%d, +%d" % (PH["wait"], PH["hold_end"], PH["open"]), dt(PH["wait"], PH["hold_end"]), "as v06: the wrist sits still over the target; the drum pays out 0.1 m, jaws open at +%d" % PH["open"]),
        ("checks", "", "", "rim 0.45 (<= 0.5); tong head %.2f (<= 0.25); 2.5 s per turn; pair: %s" % (M1["tong_head_w"], verdict(M2)))]
cx = (12, 170, 420, 520)
for j, row in enumerate(rows):
    for c, txt in zip(cx, row): d.text((c, y + j * 30), txt, fill=YEL if j == 0 else WHT, font=F if j else FS)
d.text((12, y + 8 * 30 + 6), "For Systems: the jaws open at +%d deg past the drop station (%.2f s after it), as v05/v06; the hub height is visual only; the drop timing and the sim are unchanged." % (PH["open"], M1["open_after_station_s"]), fill=YEL, font=FS)
d.text((12, y + 8 * 30 + 30), "Loops: turntable_{close,corner}_v07 (.gif/.mp4); turntable_{corner,close}_v05_v06_v07.mp4 (side by side); turntable_pair_{build,close}_v07.mp4.  v06 pair: tongs %.2f, links %.2f"
       % (M6["min_tong_gap"], M6["min_finger_gap"]), fill=(225, 225, 225), font=FS)
S.save(J("turntable_v07_sheet.png")); print("WROTE sheet", S.size)
