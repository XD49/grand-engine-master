"""Turntable v06 RIGID ARM: labelled loops (GIF + mp4), v05 | v06 side-by-side loops (corner + close), and one sheet.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after turntable_v06.py has rendered:  (default)  and  pair
Writes (refuses to overwrite; add `sheet` to rebuild the sheet only):
  turntable_{close,corner}_v06.gif/.mp4         single unit, 3 tongs, 45 deg hold (timing as v05)
  turntable_pair_{build,close}_v06.mp4          the corner pair, meshing A, with the clash check
  turntable_{corner,close}_v05_v06.gif/.mp4     v05 (stretching finger) | v06 (rigid two-link arm), same camera
  turntable_v06_sheet.png
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
J = lambda *p: os.path.join(HERE, *p); V5 = lambda *p: os.path.join(HERE, "..", "turntable-v05", *p)
SHEET_ONLY = "sheet" in sys.argv[1:]
OUTS = [J("turntable_v06_sheet.png")] + ([] if SHEET_ONLY else [J("turntable_%s_v06.%s" % (k, e)) for k in ("close", "corner") for e in ("gif", "mp4")] +
        [J("turntable_pair_%s_v06.mp4" % k) for k in ("build", "close")] + [J("turntable_%s_v05_v06.%s" % (k, e)) for k in ("corner", "close") for e in ("gif", "mp4")])
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15); FB = ImageFont.load_default(size=26)
except TypeError: F = FS = FB = ImageFont.load_default()
M1 = json.load(open(J("meta_v06.json"))); M2 = json.load(open(J("meta_v06_pair_mesh.json"))); M5 = json.load(open(V5("meta_v05_pair_mesh.json")))
FPS = M1["gfps"]; PH = M1["drop_phases_deg"]; OMEGA = 144.0
YEL, WHT, DARK, BLU = (242, 178, 38), (232, 226, 210), (18, 18, 20), (120, 200, 255)
PEAK = max(M1["max_z"].get(k, 0) for k in ("TTIn", "TTOut"))
RIGID = "RIGID ARM: two forged links 0.42 + 0.42 m on pins (shoulder, elbow, wrist), never change length; 4-stage sliding ram; hold %d..+%d, jaws open +%d" % (PH["wait"], PH["hold_end"], PH["open"])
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
LOOPS = [("close", "frames_close_v06", "close-up: in-Turntable drops into the machine hopper", RIGID, True),
         ("corner", "frames_corner_v06", "90 deg corner: out-Turntable drops the bar onto the out-belt", RIGID, True),
         ("pair_build", "frames_build_v06_pair_mesh", "corner pair, build view", verdict(M2), False),
         ("pair_close", "frames_close_v06_pair_mesh", "corner pair, close-up", verdict(M2), False)]
for k, fd, title, bot, gif in ([] if SHEET_ONLY else LOOPS):
    fd = J(fd); fr = frames(fd); tmp = tempfile.mkdtemp(prefix="tt06_")
    for f in fr: bars(Image.open(os.path.join(fd, f)).convert("RGB"), "TURNTABLE (PROPOSED name)  v06 rigid arm   " + title, bot).save(os.path.join(tmp, f))
    encode(tmp, J("turntable_%s_v06" % k), 960 if k == "pair_build" else 720, gif); shutil.rmtree(tmp); print("WROTE", k, len(fr))
if not SHEET_ONLY:
    for k in ("corner", "close"):
        f6 = frames(J("frames_%s_v06" % k)); tmp = tempfile.mkdtemp(prefix="tt0506_")
        for i, f in enumerate(f6):
            a = bars(Image.open(V5("frames_%s_v05" % k, f)).convert("RGB"), "v05: one finger that stretches in and out", "director: not mechanical", BLU)
            b = bars(Image.open(J("frames_%s_v06" % k, f)).convert("RGB"), "v06: rigid two-link arm + sliding ram", "nothing changes length; the elbow bends")
            S = Image.new("RGB", (a.width * 2 + 8, a.height), YEL); S.paste(a, (0, 0)); S.paste(b, (a.width + 8, 0)); S.save(os.path.join(tmp, "f%03d.png" % i))
        encode(tmp, J("turntable_%s_v05_v06" % k), 1280); shutil.rmtree(tmp); print("WROTE v05|v06", k, len(f6))

# ---------------- sheet ----------------
# the out-Turntable (tile 3,3: even, clockwise, back 180 -> drop 90) crosses its drop station at T0 + k * P
P = 2.5 / 3; sgn, back, turn = -1, 180.0, 90.0
ph = ((sgn * (back - 2 * sgn)) / OMEGA) % P; T0 = ph + (turn + 2) / OMEGA
STEPS = [(-40, "r -40  arriving: the elbow opens, the tong glides in"), (-28, "r -28  over the belt, holding still"), (0, "r 0  still holding: the elbow bends as the ring turns"),
         (13, "r +13  still holding: 45 deg = 0.31 s"), (24, "r +24  ram down 0.1 m, jaws open, bar falling"), (52, "r +52  bar on the belt, the arm folding")]
fc = J("frames_corner_v06"); TW, TH, BAR = 628, 353, 30; GAP = 8
W = 1920; HEAD = 120
S = Image.new("RGB", (W, HEAD + (BAR + TH + GAP) * 2 + 20 + (BAR + 540) * 2 + 40 + 300), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((12, 10), "TURNTABLE v06  RIGID ARM  (meshing A, 2.5 s per turn kept, drop timing as v05)", fill=YEL, font=FB)
d.text((12, 48), "Director on v05: \"make the arm stay the same length .. it looks not mechanical when the arm is stretching in and out .. make it realistically mechanical.\"", fill=WHT, font=F)
d.text((12, 80), "v06: the finger is two forged links on pins (shoulder hinge at the rim socket, elbow, wrist); the reach comes from the joint angles only. The rod is a 4-stage sliding ram. Loops at %d fps." % FPS, fill=WHT, font=FS)
for i, (r, lab) in enumerate(STEPS):
    t = T0 + r / OMEGA; fi = int(round(t * FPS)) % len(frames(fc)); im = Image.open(os.path.join(fc, "f%03d.png" % fi)).convert("RGB")
    im = im.crop((int(im.width * 0.38), int(im.height * 0.25), int(im.width * 0.82), int(im.height * 0.69))).resize((TW, TH), Image.LANCZOS)
    x = 12 + (i % 3) * (TW + GAP); y = HEAD + (i // 3) * (BAR + TH + GAP); d.rectangle((x, y, x + TW, y + BAR), fill=DARK)
    d.text((x + 6, y + 4), lab, fill=YEL if i in (1, 2, 3) else WHT, font=F); S.paste(im, (x, y + BAR))
y = HEAD + (BAR + TH + GAP) * 2 + 20
PANELS = [[(V5("corner_v05.png"), "v05: the corner mid-hold (the finger stretched to the station)", BLU), (J("corner_v06.png"), "v06: the corner mid-hold (the same hold, the elbow bent)", YEL)],
          [(J("close_v06.png"), "v06: the grab, arm out over the belt, the ram run out to the ore", WHT), (J("close_v06_pair_mesh.png"), "v06 corner pair, meshing A, at its " + verdict(M2), WHT)]]
for row in PANELS:
    for i, (fn, lab, col) in enumerate(row):
        im = Image.open(fn).convert("RGB").resize((948, 533), Image.LANCZOS); x = 12 + i * 956
        d.rectangle((x, y, x + 948, y + BAR), fill=DARK); d.text((x + 6, y + 4), lab, fill=col, font=FS); S.paste(im, (x, y + BAR))
    y += BAR + 540 + 20
dt = lambda a, b: "%.2f s" % ((b - a) / OMEGA)
rows = [("part / phase", "", "", "v06"),
        ("arm", "2 links, 0.42 + 0.42 m", "", "forged bars on pins; fold inside the rim; the wrist runs straight out to the station; the elbow bends one way only"),
        ("ram", "4 stages x 0.34 m", "", "fixed-length tubes sliding inside each other through the wrist collar (v05: one rod that stretched); stands above the wrist when riding"),
        ("rotor", "hub 1.28 (v05 1.22)", "", "raised 6 cm so the forearm passes under link 1; the tong rides at 0.93 as v05, the item still clears the 0.92 m hopper rim"),
        ("hold", "%d -> +%d" % (PH["wait"], PH["hold_end"]), dt(PH["wait"], PH["hold_end"]), "the wrist sits still over the target (0.000 m drift, checked) while the ring turns: the joints do the work"),
        ("drop", "+%d -> +%d" % (PH["hold_end"], PH["lift_until"]), dt(PH["hold_end"], PH["lift_until"]), "the ram runs down 0.1 m, the jaws open at +%d, the ore falls the last 0.2 m; the ram runs back up, the arm folds" % PH["open"]),
        ("checks", "", "", "link lengths constant in every frame (0 errors); peak %.2f m (<= 1.6); rim 0.45 (<= 0.5); tong head %.2f (<= 0.25); 2.5 s per turn" % (PEAK, M1["tong_head_w"]))]
cx = (12, 170, 420, 520)
for j, row in enumerate(rows):
    for c, txt in zip(cx, row): d.text((c, y + j * 30), txt, fill=YEL if j == 0 else WHT, font=F if j else FS)
d.text((12, y + 7 * 30 + 6), "For Systems: the jaws open at +%d deg past the drop station (%.2f s after it), as v05; the drop timing and the sim are unchanged." % (PH["open"], M1["open_after_station_s"]), fill=YEL, font=FS)
d.text((12, y + 7 * 30 + 30), "Loops: turntable_close_v06, turntable_corner_v06, turntable_{corner,close}_v05_v06 (side by side) (.gif/.mp4); turntable_pair_{build,close}_v06.mp4.  Pair: " + verdict(M2)
       + "  (v05: tongs %.2f, finger %.2f)" % (M5["min_tong_gap"], M5["min_finger_gap"]), fill=(225, 225, 225), font=FS)
S.save(J("turntable_v06_sheet.png")); print("WROTE sheet", S.size)
