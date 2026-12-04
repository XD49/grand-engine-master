"""Turntable v04 CALM DROP: labelled loops (GIF + mp4), a v03 | v04 close-up loop, and one sheet.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after turntable_v04.py has rendered:  (default)  and  pair
Writes (refuses to overwrite):
  turntable_{close,corner}_v04.gif/.mp4          single unit: close-up (in-Turntable drops into the hopper) and the 90 deg corner drop onto the out-belt
  turntable_pair_{build,close}_v04.gif/.mp4      the corner pair, meshing A, with the clash check
  turntable_close_v03_v04.gif/.mp4               the same close-up, v03 | v04 side by side (v03 frames doubled to 30 fps)
  turntable_v04_sheet.png
"""
import os, sys, json, shutil, subprocess, tempfile, math
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
J = lambda *p: os.path.join(HERE, *p); V3 = lambda *p: os.path.join(HERE, "..", "turntable-v03", *p)
OUTS = [J("turntable_%s_v04.%s" % (k, e)) for k in ("close", "corner", "pair_build", "pair_close", "close_v03") for e in ("gif", "mp4")] + [J("turntable_v04_sheet.png")]
SHEET_ONLY = "sheet" in sys.argv[1:]
if SHEET_ONLY: OUTS = [J("turntable_v04_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15); FB = ImageFont.load_default(size=26)
except TypeError: F = FS = FB = ImageFont.load_default()
M1 = json.load(open(J("meta_v04.json"))); M2 = json.load(open(J("meta_v04_pair_mesh.json")))
FPS = M1["gfps"]; PH = M1["drop_phases_deg"]
YEL, WHT, DARK, BLU = (242, 178, 38), (232, 226, 210), (18, 18, 20), (120, 200, 255)
CALM = ("CALM DROP: arrive r %d..%d, hold still over the target %d..0 (%.2f s), rod dips %.1f m + jaws open at +%d, ore falls, rod up by +%d  |  window %d deg (%.2f s, cap 60)"
        % (PH["arrive"], PH["wait"], PH["wait"], M1["wait_s"], M1["drop_dip_m"], PH["open"], PH["lift_until"], PH["window"], M1["window_s"]))
BOT = "grey-box Master = PLACEHOLDER  |  2.5 s per turn (unchanged), never stops, 3 tongs  |  meshing A  |  rim 0.45, tong head 0.24, hub 1.22"
def verdict(m):
    c = m["clash_frames"]
    return "closest pass: tongs %.2f m apart, fingers %.2f m  |  %s" % (m["min_tong_gap"], m["min_finger_gap"],
           "NO clash in the loop" if c == 0 else "CLASH in %d frames (red rings)" % c)
def bars(im, top, bot, col=YEL):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), top, fill=col, font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), bot, fill=(225, 225, 225), font=FS); return im
def encode(tmp, out, w=720, fps=FPS):
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-filter_complex",
                    "scale=%d:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3" % w, "-loop", "0", out + ".gif"], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-vf", "pad=ceil(iw/2)*2:ceil(ih/2)*2",
                    "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", out + ".mp4"], check=True)
def frames(fd): return sorted(f for f in os.listdir(fd) if f.endswith(".png"))
LOOPS = [("close", "frames_close_v04", "close-up: in-Turntable drops into the machine hopper", CALM),
         ("corner", "frames_corner_v04", "90 deg corner: out-Turntable drops the bar onto the out-belt", CALM),
         ("pair_build", "frames_build_v04_pair_mesh", "corner pair, build view", verdict(M2)),
         ("pair_close", "frames_close_v04_pair_mesh", "corner pair, close-up", verdict(M2))]
for k, fd, title, bot in ([] if SHEET_ONLY else LOOPS):
    fd = J(fd); fr = frames(fd); tmp = tempfile.mkdtemp(prefix="tt04_")
    for f in fr: bars(Image.open(os.path.join(fd, f)).convert("RGB"), "TURNTABLE (PROPOSED name)  v04 calm drop   " + title, bot).save(os.path.join(tmp, f))
    encode(tmp, J("turntable_%s_v04" % k), 960 if k == "pair_build" else 720); shutil.rmtree(tmp); print("WROTE", k, len(fr))
# v03 | v04 close-up, same camera, same loop
f4 = frames(J("frames_close_v04")); f3 = frames(V3("frames_close_v03")); tmp = tempfile.mkdtemp(prefix="tt0304_")
for i, f in enumerate([] if SHEET_ONLY else f4):
    a = bars(Image.open(V3("frames_close_v03", f3[min(len(f3) - 1, i * len(f3) // len(f4))])).convert("RGB"), "v03: lowers early, lets go 2 deg short of the station", "the tong sweeps down onto the target and opens on arrival", BLU)
    b = bars(Image.open(J("frames_close_v04", f)).convert("RGB"), "v04 calm drop: arrive, hold still, dip 0.1 m, let go", "hovers %.1f m over the target, holds %.2f s, then drops" % (M1["hover_above_target_m"], M1["wait_s"]))
    S = Image.new("RGB", (a.width * 2 + 8, a.height), YEL); S.paste(a, (0, 0)); S.paste(b, (a.width + 8, 0)); S.save(os.path.join(tmp, "f%03d.png" % i))
if not SHEET_ONLY: encode(tmp, J("turntable_close_v03_v04"), 1280); print("WROTE v03|v04", len(f4))
shutil.rmtree(tmp)

# ---------------- sheet ----------------
# the out-Turntable (tile 3,3: even, clockwise, back 180 -> drop 90, 90 deg carry) crosses its drop station at t0 + k * P
OMEGA, P = 144.0, 2.5 / 3; sgn, back, turn = -1, 180.0, 90.0
ph = ((sgn * (back - 2 * sgn)) / OMEGA) % P; T0 = ph + (turn + 2) / OMEGA
STEPS = [(-30, "r -30  arriving: finger out, tong glides in"), (-20, "r -20  over the belt, coming to rest"), (-8, "r -8  holding still (the ring keeps turning)"),
         (4, "r +4  rod dipped 0.1 m, jaws opening"), (30, "r +30  bar falling the last 0.2 m, rod back up"), (44, "r +44  bar on the belt, finger folding")]
fc = J("frames_corner_v04"); TW, TH, BAR = 628, 353, 30; GAP = 8
W = 1920; HEAD = 120
S = Image.new("RGB", (W, HEAD + (BAR + TH + GAP) * 2 + 20 + (BAR + 540) + 20 + 230), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((12, 10), "TURNTABLE v04  CALM DROP  (meshing A, 2.5 s per turn kept)", fill=YEL, font=FB)
d.text((12, 48), "Director: \"doesn't need to rush .. wait for the ore to rotate over the destination first and extend the arm out a bit so it feels like a drop more.\"", fill=WHT, font=F)
d.text((12, 80), "Systems' Turntable rules v03 (40cf8048). Drop station only; the grab is as v03. The sim is unchanged: the item lands as its tong passes the station. Loops at %d fps." % FPS, fill=WHT, font=FS)
y = HEAD
for i, (r, lab) in enumerate(STEPS):
    t = T0 + r / OMEGA; fi = int(round(t * FPS)) % len(frames(fc)); im = Image.open(os.path.join(fc, "f%03d.png" % fi)).convert("RGB")
    im = im.crop((int(im.width * 0.38), int(im.height * 0.25), int(im.width * 0.82), int(im.height * 0.69))).resize((TW, TH), Image.LANCZOS)
    x = 12 + (i % 3) * (TW + GAP); y = HEAD + (i // 3) * (BAR + TH + GAP); d.rectangle((x, y, x + TW, y + BAR), fill=DARK); d.text((x + 6, y + 4), lab, fill=YEL if i in (2, 3) else WHT, font=F); S.paste(im, (x, y + BAR))
y = HEAD + (BAR + TH + GAP) * 2 + 20
for i, (fn, lab) in enumerate((("close_v04.png", "close-up hero (the grab, as v03; thin line at 1.6 m)"), ("close_v04_pair_mesh.png", "corner pair, meshing A, at its closest pass: " + verdict(M2)))):
    im = Image.open(J(fn)).convert("RGB").resize((948, 533), Image.LANCZOS); x = 12 + i * 956
    d.rectangle((x, y, x + 948, y + BAR), fill=DARK); d.text((x + 6, y + 4), lab, fill=WHT, font=FS); S.paste(im, (x, y + BAR))
y += BAR + 540 + 20
rows = [("phase", "ring angle past the drop station", "time", "what moves"),
        ("arrive", "%d -> %d" % (PH["arrive"], PH["wait"]), "%.2f s" % ((PH["wait"] - PH["arrive"]) / OMEGA), "finger fully out, tong glides onto the drop point and comes down to hover (target + %.1f m)" % M1["hover_above_target_m"]),
        ("wait", "%d -> 0" % PH["wait"], "%.2f s" % M1["wait_s"], "tong holds still over the target; the finger swings under it (knob turntable_drop_wait_deg = %d; Systems 10, max ~35)" % -PH["wait"]),
        ("extend + drop", "0 -> +%d" % PH["low_until"], "%.2f s" % (PH["low_until"] / OMEGA), "rod lowers %.1f m, jaws open at +%d, the ore falls the last ~0.2 m (turntable_drop_dip_m)" % (M1["drop_dip_m"], PH["open"])),
        ("lift + fold", "+%d -> +%d" % (PH["low_until"], PH["lift_until"]), "%.2f s" % ((PH["lift_until"] - PH["low_until"]) / OMEGA), "rod back up, then the finger folds along the rim"),
        ("window", "%d deg" % PH["window"], "%.2f s" % M1["window_s"], "<= 55 (turntable_drop_window_deg), hard cap 60: with 6 tongs the next one is 60 deg behind")]
cx = (12, 170, 470, 570)
for j, row in enumerate(rows):
    for c, txt in zip(cx, row): d.text((c, y + j * 30), txt, fill=YEL if j == 0 else WHT, font=F if j else FS)
d.text((12, y + 6 * 30 + 6), "Loops: turntable_close_v04, turntable_corner_v04, turntable_pair_{build,close}_v04, turntable_close_v03_v04 (side by side)  (.gif/.mp4).  Clash check every frame (pair): " + verdict(M2), fill=(225, 225, 225), font=FS)
S.save(J("turntable_v04_sheet.png")); print("WROTE sheet", S.size)
