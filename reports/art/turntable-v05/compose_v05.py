"""Turntable v05 CALM DROP, per-tier wait: labelled loops (GIF + mp4), a v04 | v05 corner loop, and one sheet.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after turntable_v05.py has rendered:  (default)  and  pair
Writes (refuses to overwrite; add `sheet` to rebuild the sheet only):
  turntable_{close,corner}_v05.gif/.mp4     single unit, 3 tongs, 45 deg hold
  turntable_pair_{build,close}_v05.mp4      the corner pair, meshing A, with the clash check
  turntable_corner_v04_v05.gif/.mp4         the corner drop, v04 (20 deg hold) | v05 (45 deg hold), same camera
  turntable_v05_sheet.png
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
J = lambda *p: os.path.join(HERE, *p); V4 = lambda *p: os.path.join(HERE, "..", "turntable-v04", *p)
SHEET_ONLY = "sheet" in sys.argv[1:]
OUTS = [J("turntable_v05_sheet.png")] + ([] if SHEET_ONLY else [J("turntable_%s_v05.%s" % (k, e)) for k in ("close", "corner") for e in ("gif", "mp4")] +
        [J("turntable_pair_%s_v05.mp4" % k) for k in ("build", "close")] + [J("turntable_corner_v04_v05.%s" % e) for e in ("gif", "mp4")])
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15); FB = ImageFont.load_default(size=26)
except TypeError: F = FS = FB = ImageFont.load_default()
M1 = json.load(open(J("meta_v05.json"))); M2 = json.load(open(J("meta_v05_pair_mesh.json"))); M4 = json.load(open(V4("meta_v04.json")))
FPS = M1["gfps"]; PH = M1["drop_phases_deg"]; OMEGA = 144.0
YEL, WHT, DARK, BLU = (242, 178, 38), (232, 226, 210), (18, 18, 20), (120, 200, 255)
CALM = ("CALM DROP: arrive %d..%d, HOLD STILL %d..+%d (%.2f s), dip 0.1 m, jaws open +%d, ore falls 0.2 m, rod up by +%d  |  window %d deg (%.2f s)"
        % (PH["arrive"], PH["wait"], PH["wait"], PH["hold_end"], M1["wait_s"], PH["open"], PH["lift_until"], PH["window"], M1["window_s"]))
BOT = "grey-box Master = PLACEHOLDER  |  2.5 s per turn (unchanged), never stops, 3 tongs  |  meshing A  |  rim 0.45, tong head 0.24, hub 1.22"
def verdict(m):
    c = m["clash_frames"]
    return "closest pass: tongs %.2f m apart, fingers %.2f m  |  %s" % (m["min_tong_gap"], m["min_finger_gap"], "NO clash in the loop" if c == 0 else "CLASH in %d frames (red rings)" % c)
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
LOOPS = [("close", "frames_close_v05", "close-up: in-Turntable drops into the machine hopper", CALM, True),
         ("corner", "frames_corner_v05", "90 deg corner: out-Turntable drops the bar onto the out-belt", CALM, True),
         ("pair_build", "frames_build_v05_pair_mesh", "corner pair, build view", verdict(M2), False),
         ("pair_close", "frames_close_v05_pair_mesh", "corner pair, close-up", verdict(M2), False)]
for k, fd, title, bot, gif in ([] if SHEET_ONLY else LOOPS):
    fd = J(fd); fr = frames(fd); tmp = tempfile.mkdtemp(prefix="tt05_")
    for f in fr: bars(Image.open(os.path.join(fd, f)).convert("RGB"), "TURNTABLE (PROPOSED name)  v05 calm drop, 45 deg hold   " + title, bot).save(os.path.join(tmp, f))
    encode(tmp, J("turntable_%s_v05" % k), 960 if k == "pair_build" else 720, gif); shutil.rmtree(tmp); print("WROTE", k, len(fr))
if not SHEET_ONLY:
    f5 = frames(J("frames_corner_v05")); tmp = tempfile.mkdtemp(prefix="tt0405_")
    for i, f in enumerate(f5):
        a = bars(Image.open(V4("frames_corner_v04", f)).convert("RGB"), "v04: holds 20 deg (0.14 s)", "round 1: still reads rushed", BLU)
        b = bars(Image.open(J("frames_corner_v05", f)).convert("RGB"), "v05: holds 45 deg (0.31 s)", "hold -30..+15 (the finger's reach), dip, open +20, fall")
        S = Image.new("RGB", (a.width * 2 + 8, a.height), YEL); S.paste(a, (0, 0)); S.paste(b, (a.width + 8, 0)); S.save(os.path.join(tmp, "f%03d.png" % i))
    encode(tmp, J("turntable_corner_v04_v05"), 1280); shutil.rmtree(tmp); print("WROTE v04|v05", len(f5))

# ---------------- sheet ----------------
# the out-Turntable (tile 3,3: even, clockwise, back 180 -> drop 90) crosses its drop station at T0 + k * P
P = 2.5 / 3; sgn, back, turn = -1, 180.0, 90.0
ph = ((sgn * (back - 2 * sgn)) / OMEGA) % P; T0 = ph + (turn + 2) / OMEGA
STEPS = [(-40, "r -40  arriving: finger out, tong glides in"), (-28, "r -28  over the belt, holding still"), (0, "r 0  still holding (the ring keeps turning)"),
         (13, "r +13  still holding: 45 deg = 0.31 s"), (24, "r +24  dipped 0.1 m, jaws open, bar falling"), (52, "r +52  bar on the belt, finger folding")]
fc = J("frames_corner_v05"); TW, TH, BAR = 628, 353, 30; GAP = 8
W = 1920; HEAD = 120
S = Image.new("RGB", (W, HEAD + (BAR + TH + GAP) * 2 + 20 + (BAR + 540) + 20 + 290), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((12, 10), "TURNTABLE v05  CALM DROP, PER-TIER WAIT  (meshing A, 2.5 s per turn kept)", fill=YEL, font=FB)
d.text((12, 48), "Director: \"doesn't need to rush .. wait for the ore to rotate over the destination first and extend the arm out a bit so it feels like a drop more.\"", fill=WHT, font=F)
d.text((12, 80), "GM round 1 on v04: the 20 deg hold still reads rushed; hold per tier (1-2 tongs 60 centred, 3 tongs 45, 6 tongs 20). Systems: hold only within hinge +-30 of the station; window < 360/tongs. Loops at %d fps." % FPS, fill=WHT, font=FS)
for i, (r, lab) in enumerate(STEPS):
    t = T0 + r / OMEGA; fi = int(round(t * FPS)) % len(frames(fc)); im = Image.open(os.path.join(fc, "f%03d.png" % fi)).convert("RGB")
    im = im.crop((int(im.width * 0.38), int(im.height * 0.25), int(im.width * 0.82), int(im.height * 0.69))).resize((TW, TH), Image.LANCZOS)
    x = 12 + (i % 3) * (TW + GAP); y = HEAD + (i // 3) * (BAR + TH + GAP); d.rectangle((x, y, x + TW, y + BAR), fill=DARK)
    d.text((x + 6, y + 4), lab, fill=YEL if i in (1, 2, 3) else WHT, font=F); S.paste(im, (x, y + BAR))
y = HEAD + (BAR + TH + GAP) * 2 + 20
for i, (fn, lab) in enumerate((("corner_v05.png", "the corner Turntable mid-hold, bar still over the out-belt"), ("close_v05_pair_mesh.png", "corner pair, meshing A, at its " + verdict(M2)))):
    im = Image.open(J(fn)).convert("RGB").resize((948, 533), Image.LANCZOS); x = 12 + i * 956
    d.rectangle((x, y, x + 948, y + BAR), fill=DARK); d.text((x + 6, y + 4), lab, fill=WHT, font=FS); S.paste(im, (x, y + BAR))
y += BAR + 540 + 20
dt = lambda a, b: "%.2f s" % ((b - a) / OMEGA)
rows = [("phase (3 tongs)", "ring angle past the drop station", "time", "what moves"),
        ("arrive", "%d -> %d" % (PH["arrive"], PH["wait"]), dt(PH["arrive"], PH["wait"]), "finger fully out, the tong glides onto the drop point and comes down to hover (target + %.1f m)" % M1["hover_above_target_m"]),
        ("hold", "%d -> +%d" % (PH["wait"], PH["hold_end"]), dt(PH["wait"], PH["hold_end"]), "the tong holds still over the target while the ring turns (turntable_drop_wait_deg = %d for 3 tongs)" % PH["hold"]),
        ("dip + drop", "+%d -> +%d" % (PH["hold_end"], PH["low_until"]), dt(PH["hold_end"], PH["low_until"]), "the rod lowers 0.1 m, the jaws open at +%d, and the ore FALLS the last 0.2 m (lands about +49)" % PH["open"]),
        ("lift + fold", "+%d -> +%d" % (PH["low_until"], PH["lift_until"]), dt(PH["low_until"], PH["lift_until"]), "rod back up, then the finger folds along the rim"),
        ("window", "%d deg" % PH["window"], "%.2f s" % M1["window_s"], "< 100 (GM) and < 120 = 360/3 tongs (Systems)"),
        ("per tier", "1-2 tongs | 3 | 6", "", "hold 60 centred on the station (-30..+30) | 45 (-30..+15, shown) | 20 (v04 timing, the 60 deg cap)")]
cx = (12, 200, 500, 600)
for j, row in enumerate(rows):
    for c, txt in zip(cx, row): d.text((c, y + j * 30), txt, fill=YEL if j == 0 else WHT, font=F if j else FS)
d.text((12, y + 7 * 30 + 6), "Jaws open %.2f s after the station (the sim's land moment): Systems may move the land moment to the jaw-open angle (visual note only)." % M1["open_after_station_s"], fill=YEL, font=FS)
d.text((12, y + 7 * 30 + 30), "Loops: turntable_close_v05, turntable_corner_v05, turntable_corner_v04_v05 (side by side) (.gif/.mp4); turntable_pair_{build,close}_v05.mp4.  Clash every frame (pair): " + verdict(M2), fill=(225, 225, 225), font=FS)
S.save(J("turntable_v05_sheet.png")); print("WROTE sheet", S.size)
