"""Turntable v03: labelled loops (GIF + mp4), A/B side-by-side loops, and two sheets.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after turntable_v03.py has rendered all eight modes:
  (default) t1 t2 t6 | row, row same | pair, pair same
Writes (refuses to overwrite):
  turntable_{close,wide,build}_v03.gif/.mp4                         single unit on the loop
  turntable_{row,pair}_AB_{build,close}_v03.gif/.mp4                A meshing | B same way, same camera, same 7.5 s loop
  turntable_v03_sheet.png (main) and turntable_v03_AB_sheet.png (the comparison)
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
J = lambda *p: os.path.join(HERE, *p)
SINGLE = [("close", "frames_close_v03"), ("wide", "frames_wide_v03"), ("build", "frames_build_v03")]
AB = [(lay, cam) for lay in ("row", "pair") for cam in ("build", "close")]
OUTS = [J("turntable_%s_v03.%s" % (k, e)) for k, _ in SINGLE for e in ("gif", "mp4")] + \
       [J("turntable_%s_AB_%s_v03.%s" % (l, c, e)) for l, c in AB for e in ("gif", "mp4")] + [J("turntable_v03_sheet.png"), J("turntable_v03_AB_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
KEYS = ("", "_t1", "_t2", "_t6", "_row_mesh", "_row_same", "_pair_mesh", "_pair_same")
M = {k: json.load(open(J("meta_v03%s.json" % k))) for k in KEYS}
PK = max(v for m in M.values() for v in m["max_z"].values()); RIM = M[""]["rim_r"]; HW = M[""]["tong_head_w"]
YEL, WHT, DARK = (242, 178, 38), (232, 226, 210), (18, 18, 20)
SIZES = "rim r %.2f m (A meshing) / 0.35 m (B same way) (HARD limit <= 0.5, inside its tile)  |  tong head %.2f m wide (HARD limit <= 0.25)  |  hub 1.22 m  |  peak %.2f m (limit 1.6)" % (RIM, HW, PK)
BOT = "grey-box Master = PLACEHOLDER  |  2.5 s per turn (fixed), never stops, 3 tongs = 0.83 s per item  |  " + SIZES
VER = {"mesh": "A  MESHING: rim 0.45, neighbours turn opposite ways (odd tiles +30 deg)", "same": "B  SAME WAY: rim 0.35, every Turntable clockwise, separate discs"}
def verdict(m):
    c = m["clash_frames"]
    return "closest pass: tongs %.2f m apart, fingers %.2f m  |  %s" % (m["min_tong_gap"], m["min_finger_gap"],
           "NO clash in the loop (head %.2f, finger 0.05)" % HW if c == 0 else "CLASH in %d of 112 frames (red rings)" % c)
def gauge(im, m):
    u, v = m["gauge_label_uv"]; x, y = int(u * im.width), int(v * im.height); d = ImageDraw.Draw(im, "RGBA")
    d.rectangle((x - 62, y - 12, x - 6, y + 10), fill=(18, 18, 20, 200)); d.text((x - 58, y - 10), "1.6 m", fill=(240, 240, 240), font=FS); return im
def bars(im, top, bot, col=YEL):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), top, fill=col, font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), bot, fill=(225, 225, 225), font=FS); return im
def encode(tmp, out, w=720):
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-filter_complex",
                    "scale=%d:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3" % w, "-loop", "0", out + ".gif"], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", "15", "-i", pat, "-vf", "pad=ceil(iw/2)*2:ceil(ih/2)*2",
                    "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", out + ".mp4"], check=True)
TOPS = {"close": "close-up", "wide": "wide third person", "build": "build view"}
for k, fd in SINGLE:
    fd = J(fd); fr = sorted(f for f in os.listdir(fd) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="tt03_")
    for f in fr:
        im = bars(Image.open(os.path.join(fd, f)).convert("RGB"), "TURNTABLE (PROPOSED name)  1x1, 3 tongs   " + TOPS[k] + "   v03", BOT)
        (gauge(im, M[""]) if k == "close" else im).save(os.path.join(tmp, f))
    encode(tmp, J("turntable_%s_v03" % k)); shutil.rmtree(tmp); print("WROTE", k, len(fr))
for lay, cam in AB:
    fa, fb = J("frames_%s_v03_%s_mesh" % (cam, lay)), J("frames_%s_v03_%s_same" % (cam, lay)); fr = sorted(f for f in os.listdir(fa) if f.endswith(".png"))
    tmp = tempfile.mkdtemp(prefix="tt03ab_")
    for f in fr:
        ims = []
        for v, fd in (("mesh", fa), ("same", fb)):
            im = bars(Image.open(os.path.join(fd, f)).convert("RGB"), VER[v], verdict(M["_%s_%s" % (lay, v)]), YEL if v == "mesh" else (120, 200, 255)); ims.append(im)
        S = Image.new("RGB", (ims[0].width * 2 + 8, ims[0].height), (242, 178, 38)); S.paste(ims[0], (0, 0)); S.paste(ims[1], (ims[0].width + 8, 0)); S.save(os.path.join(tmp, f))
    encode(tmp, J("turntable_%s_AB_%s_v03" % (lay, cam)), 1280); shutil.rmtree(tmp); print("WROTE AB", lay, cam, len(fr))

# ---------------- sheets ----------------
CW, CH, BAR = 960, 540, 26
def fit(im, w, h):
    im = im.convert("RGB"); r = min(w / im.width, h / im.height); im = im.resize((int(im.width * r), int(im.height * r)), Image.LANCZOS)
    c = Image.new("RGB", (w, h), (24, 22, 22)); c.paste(im, ((w - im.width) // 2, (h - im.height) // 2)); return c
def panel(S, d, x, y, title, im, w=CW, h=CH, col=YEL):
    d.rectangle((x, y, x + w, y + BAR), fill=DARK); d.text((x + 8, y + 5), title, fill=col, font=FS); S.paste(fit(im, w, h), (x, y + BAR))
O = lambda f: Image.open(J(f))
# main sheet
HEAD = 170; TW, TH = 480, 270
S = Image.new("RGB", (CW * 2, HEAD + (BAR + CH) * 2 + (BAR + TH) * 2 + 36), (24, 22, 22)); d = ImageDraw.Draw(S)
lines = ["Turntable v03: replaces the inserter (director). Systems' Turntable rules (gear-sync confirmed in play) + GM's look notes. Loop: slat belt -> Turntable (180) -> 2x2 machine -> Turntable (90 corner) -> belt.",
         "FOOTPRINT: base 1x1 tile. Closed rim r %.2f m stays INSIDE its own tile (HARD limit r <= 0.5). Only the tongs on hinged fingers reach the neighbour tile: back (grab), front 180 or side 90 (drop), then fold back." % RIM,
         "SIZES: " + SIZES,
         "Squat forged post + bolted gear box. Closed rim on 6 open spokes. Sockets fixed: Crude 1 tong + bolted counterweight opposite / 2 = 0,3 / 3 = 0,2,4 (default) / 6 = all. Never 4. Empty sockets = bare bolted lugs.",
         "Fixed 2.5 s per turn (director's speed idea, Systems confirming); tiers add tongs. Tongs close at the grab, open at the drop. Stripe only on the tong jaws (pinch point). Faint tile grid.",
         "Meshing vs same-way comparison: see turntable_v03_AB_sheet.png.   Lore: the Master copied the Governor, the crown's level-turning ring."]
for i, t in enumerate(lines): d.text((10, 8 + i * 26), t, fill=YEL if i in (1, 2) else WHT, font=FS)
y = HEAD
panel(S, d, 0, y, "HERO close-up: in-finger out over the belt, tongs on the ore, the others folded and riding; thin line at 1.6 m (peak %.2f m)" % PK, gauge(O("close_v03.png").convert("RGB"), M[""]))
panel(S, d, CW, y, "build view (top-down 3/4): fingers out at the stations, 1x1 bases on the faint tile grid", O("iso_v03.png"))
y += BAR + CH
panel(S, d, 0, y, "90 deg corner drop: out-Turntable, finger out at the side station, bar let go on the out belt", O("corner_v03.png"))
panel(S, d, CW, y, "wide third person (Master = PLACEHOLDER)", O(os.path.join("frames_wide_v03", "f060.png")))
y += BAR + CH
TIERS = [("_t1", "Crude: 1 tong + counterweight, 2.5 s/item"), ("_t2", "2 tongs (0,3): 1.25 s/item"), ("", "3 tongs (0,2,4), default: 0.83 s/item"), ("_t6", "6 tongs (full ring): 0.42 s/item")]
for i, (s, t) in enumerate(TIERS): panel(S, d, i * TW, y, "tier: " + t, O("close_v03%s.png" % s), TW, TH)
y += BAR + TH
for i, (s, t) in enumerate(TIERS): panel(S, d, i * TW, y, "build view: " + t.split(":")[0], O("iso_v03%s.png" % s), TW, TH)
y += BAR + TH
d.text((10, y + 10), "Eevee, flat-shaded mock-up. Sheet words: Turntable, tongs, sockets.  " + BOT, fill=(225, 225, 225), font=FS)
S.save(J("turntable_v03_sheet.png")); print("WROTE main sheet", S.size)
# A/B sheet
HEAD = 150
S = Image.new("RGB", (CW * 2 + 8, HEAD + (BAR + CH) * 4 + 36), (24, 22, 22)); d = ImageDraw.Draw(S)
RA, RB = M["_row_mesh"]["rim_r"], M["_row_same"]["rim_r"]
NCL = sum(M["_%s_%s" % (l, v)]["clash_frames"] for l in ("row", "pair") for v in ("mesh", "same"))
lines = ["Turntable v03, A/B for the director: same layouts, same cameras, same 7.5 s loop (3 turns at 2.5 s), 3 tongs, tong head %.2f m (limit 0.25), hub 1.22 m, 1x1 base." % HW,
         "A MESHING (left): rim r %.2f m; neighbours turn opposite ways like gears, odd tiles' sockets +30 deg, tongs interleave (Systems rules, gear-sync confirmed)." % RA,
         "B SAME WAY (right): rim r %.2f m (Systems rules v02 s5: smaller ring so neighbours are separate discs, >= 0.25 m gap); every Turntable clockwise, sockets in step, no phase sync." % RB,
         "Honest clash check, every frame: red ring wherever two neighbours' tongs come closer than one head width (%.2f m), or fingers closer than one finger width (0.05 m).  Result: %s." % (HW, "no clash in any of the four loops" if NCL == 0 else "%d clash frames in total, shown" % NCL),
         "Both: hinged fingers reach 1 tile only at the stations. In B the right-hand corner Turntable carries 270 deg (3/4 turn, the long way) for its 90 deg drop; in A it carries 90 deg."]
for i, t in enumerate(lines): d.text((10, 8 + i * 26), t, fill=YEL if i in (2, 4) else WHT, font=FS)
y = HEAD
for lay, name in (("row", "ROW of 4 between a belt and a machine row"), ("pair", "CORNER: two neighbours, each a 90 deg corner drop")):
    for cam in ("close", "iso"):
        for j, v in enumerate(("mesh", "same")):
            m = M["_%s_%s" % (lay, v)]; im = O("%s_v03_%s_%s.png" % (cam, lay, v)).convert("RGB")
            if cam == "close": im = gauge(im, m)
            panel(S, d, j * (CW + 8), y, "%s r %.2f  |  %s  |  %s" % (VER[v][:13].strip(), m["rim_r"], name if cam == "close" else "build view", verdict(m)), im, col=YEL if v == "mesh" else (120, 200, 255))
        y += BAR + CH
d.text((10, y + 10), "Stills are at each version's closest pass in the loop.  Loops: turntable_row_AB_*_v03 / turntable_pair_AB_*_v03 (.gif/.mp4).  " + SIZES, fill=(225, 225, 225), font=FS)
S.save(J("turntable_v03_AB_sheet.png")); print("WROTE AB sheet", S.size)
