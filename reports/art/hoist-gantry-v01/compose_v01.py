"""Hoist + Gantry v01: one review sheet, a side elevation with dimension lines, spin GIFs, the 3-tile scene loop and the Hoist bucket-cycle loop.
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after hoist_gantry_v01.py has rendered.
Writes (refuses to overwrite): hoist_gantry_v01_sheet.png, side_dims_v01.png, spin_{span,endcap,hoist}_v01.gif,
scene_loop_v01.gif/.mp4, hoist_cycle_v01.gif/.mp4
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
def P(n): return os.path.join(HERE, n)
OUTS = [P(n) for n in ("side_dims_v01.png", "spin_span_v01.gif", "spin_endcap_v01.gif", "spin_hoist_v01.gif", "scene_loop_v01.gif", "scene_loop_v01.mp4",
                       "hoist_cycle_v01.gif", "hoist_cycle_v01.mp4", "hoist_gantry_v01_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15); FT = ImageFont.load_default(size=13)
except TypeError: F = FS = FT = ImageFont.load_default()
M = json.load(open(P("meta_v01.json"))); T = M["tris"]
YEL, WHT, GRY, BG, BARC = (242, 178, 38), (235, 225, 200), (200, 200, 200), (24, 22, 22), (18, 18, 20)
FTT, FSC, FHO = P("frames_tt_v01"), P("frames_scene_v01"), P("frames_hoist_v01")

# ---------- side elevation with dimension lines ----------
sc = M["side_cam"]; ppm = sc["w"] / sc["ortho"]
def px(x, z): return (sc["w"] / 2 + (x - sc["cx"]) * ppm, sc["h"] / 2 - (z - sc["cz"]) * ppm)
S = Image.open(P("scene_side_v01.png")).convert("RGB"); d = ImageDraw.Draw(S, "RGBA")
def hline(z, x0, x1, lab, col, right=False):
    a, b = px(x0, z), px(x1, z)
    for xx in range(int(a[0]), int(b[0]), 12): d.line((xx, a[1], min(xx + 7, b[0]), a[1]), fill=col, width=2)
    tw = d.textlength(lab, font=FT); tx = b[0] + 6 if right else a[0] - tw - 6
    d.rectangle((tx - 3, a[1] - 9, tx + tw + 3, a[1] + 9), fill=(18, 18, 20, 200)); d.text((tx, a[1] - 8), lab, fill=col, font=FT)
def vdim(x, z0, z1, lab, col):
    a, b = px(x, z0), px(x, z1); d.line((a[0], a[1], b[0], b[1]), fill=col, width=2)
    for p_ in (a, b): d.line((p_[0] - 7, p_[1], p_[0] + 7, p_[1]), fill=col, width=2)
    tw = d.textlength(lab, font=FT); my = (a[1] + b[1]) / 2
    d.rectangle((a[0] + 6, my - 9, a[0] + tw + 14, my + 9), fill=(18, 18, 20, 210)); d.text((a[0] + 10, my - 8), lab, fill=col, font=FT)
G = M["deck_underside_m"]
hline(M["hoist_top_m"], -0.9, 4.6, "Hoist top %.2f" % M["hoist_top_m"], WHT, right=True)
hline(M["truss_top_m"], 0.5, 4.6, "truss top %.2f" % M["truss_top_m"], WHT, right=True)
hline(M["slat_top_m"], 0.5, 4.6, "belt slat top %.2f" % M["slat_top_m"], WHT, right=True)
hline(G, -0.9, 3.5, "deck underside %.2f (clear)" % G, YEL)
vdim(1.38, 0, M["master_m"], "Master %.1f m" % M["master_m"], WHT)
vdim(1.38, M["master_m"], G, "headroom %.2f m" % M["master_headroom_m"], YEL)
vdim(2.42, 0, M["wall_m"], "Wall %.1f m" % M["wall_m"], WHT)
vdim(4.62, 0.95, 1.34, "", (120, 200, 255)); hline(0.95, -0.9, 0.4, "hopper top 0.95", (120, 200, 255))
d.rectangle((0, 0, S.width, 30), fill=(18, 18, 20, 220))
d.text((10, 5), "SIDE ELEVATION, 3-tile span (ortho, 1 tile = 1 m). Up Hoist left, down Hoist right, belt on the deck, Wall under the middle tile", fill=YEL, font=FS)
S.save(OUTS[0]); print("WROTE", OUTS[0])

# ---------- GIFs / mp4s ----------
def gif(frames, out, w, fps=15, lab=None):
    tmp = tempfile.mkdtemp(prefix="hg01_")
    for i, f in enumerate(frames):
        im = Image.open(f).convert("RGB")
        if lab:
            dd = ImageDraw.Draw(im, "RGBA"); dd.rectangle((0, 0, im.width, 24), fill=(18, 18, 20, 210)); dd.text((8, 4), lab, fill=YEL, font=FT)
        im.save(os.path.join(tmp, "f%03d.png" % i))
    pat = os.path.join(tmp, "f%03d.png")
    if out.endswith(".gif"):
        subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-filter_complex",
                        "scale=%d:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3" % w, "-loop", "0", out], check=True)
    else:
        subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-vf", "scale=%d:-2" % w, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", out], check=True)
    shutil.rmtree(tmp); print("WROTE", out, len(frames), "frames")
def spin(k): return [os.path.join(FTT, f) for f in sorted(os.listdir(FTT)) if f.startswith("spin_%s_" % k)]
gif(spin("span"), OUTS[1], 300, 12, "Gantry span piece (1 tile) %d tris" % T["span"])
gif(spin("endcap"), OUTS[2], 300, 12, "Gantry end cap %d tris" % T["endcap"])
gif(spin("hoist_up"), OUTS[3], 300, 12, "Hoist (up) %d tris full" % M["tris_hoist_up_full"])
sf = [os.path.join(FSC, f) for f in sorted(os.listdir(FSC)) if f.endswith(".png")]
hf = [os.path.join(FHO, f) for f in sorted(os.listdir(FHO)) if f.endswith(".png")]
LS = "3-tile Gantry: ore up the Hoist, along the deck belt, down the far Hoist (8 s loop)"
LH = "Hoist bucket cycle, front panels cut away (8 s = 1 chain turn, 16 buckets, %.2f m/s)" % M["chain"]["speed_mps"]
gif(sf, OUTS[4], 720, 15, LS); gif(sf, OUTS[5], 960, 15, LS); gif(hf, OUTS[6], 480, 15, LH); gif(hf, OUTS[7], 720, 15, LH)

# ---------- sheet ----------
W = 1920; TW = W // 8; HEAD = 128; BAR = 24
def tt_row(k): return [Image.open(os.path.join(FTT, "tt_%s_a%d.png" % (k, a))).convert("RGB").resize((TW, TW), Image.LANCZOS) for a in range(8)]
rows = [("span", "GANTRY SPAN piece, 1 tile, tiles 1-5 in a row: Warren truss, bolted joint plates, deck plate. %d tris" % T["span"]),
        ("endcap", "GANTRY END CAP: end posts + knee onto the Hoist (knee below 2.2 only inside the Hoist tile). %d tris" % T["endcap"]),
        ("hoist_up", "HOIST (up): lattice tower, closed head box, bucket chain shows through, hopper at the tile centre. %d tris full" % M["tris_hoist_up_full"]),
        ("hoist_down", "HOIST (down): same tower, buckets reversed, chute on the ground side. %d tris full" % M["tris_hoist_down_full"])]
WS, HS = 960, 540; WT, HT = 640, 480
H = HEAD + len(rows) * (BAR + TW) + (BAR + HS) * 2 + BAR + HT // 2 + BAR + 230
S = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(S)
ch = M["chain"]
lines = ["Hoist + Gantry production models v01: hand-built in Blender (no AI 3D), forged grey bolted steel, belt pieces v02 palette, 128 px point-filtered textures, no glow.",
         "Systems option D numbers: deck underside %.2f m (PASS), Master %.1f m walks under with %.2f m headroom; spans 1-5 tiles; Wall %.1f m fits under the deck." % (G, M["master_m"], M["master_headroom_m"], M["wall_m"]),
         "Chain: %d buckets, pitch %.3f m, %.3f m/s, %s buckets/s, bucket peak %.2f m (under the 2.84 roof). Hopper mouth at the tile centre, top 0.95 m; tong window 0.92-1.34 m kept open." % (
             ch["buckets"], ch["pitch_m"], ch["speed_mps"], ch["buckets_per_s"], M["bucket_peak_m"]),
         "Gantry + Hoist sit on the Wall layer (WallFade dither, camera cast ignores it). Ore stays solid. Hazard stripes are an OPTION only (bottom row). Grey-box Master + Wall = PLACEHOLDER."]
for i, t in enumerate(lines): d.text((10, 8 + i * 28), t, fill=YEL if i == 1 else WHT, font=FS)
def bar(x, y, w, t): d.rectangle((x, y, x + w, y + BAR), fill=BARC); d.text((x + 8, y + 4), t, fill=YEL, font=FS)
y = HEAD
for k, lab in rows:
    bar(0, y, W, "TURNTABLE  " + lab); y += BAR
    for a, im in enumerate(tt_row(k)): S.paste(im, (a * TW, y))
    y += TW
bar(0, y, WS, "3-TILE SPAN with the belt on the deck and a Wall underneath (hero)"); bar(WS, y, WS, "SIDE ELEVATION with dimension lines"); y += BAR
S.paste(Image.open(P("scene_hero_v01.png")).convert("RGB").resize((WS, HS), Image.LANCZOS), (0, y))
S.paste(Image.open(OUTS[0]).convert("RGB").resize((WS, HS), Image.LANCZOS), (WS, y)); y += HS
bar(0, y, WS, "BUILD VIEW (iso)"); bar(WS, y, WS, "HOIST BUCKET CYCLE (cut-away, 4 of 120 frames; see hoist_cycle_v01.gif)"); y += BAR
S.paste(Image.open(P("scene_iso_v01.png")).convert("RGB").resize((WS, HS), Image.LANCZOS), (0, y))
cw = WS // 4
for j in range(4):
    im = Image.open(hf[round(j * len(hf) / 4) % len(hf)]).convert("RGB"); im = im.resize((cw, round(cw * im.height / im.width)), Image.LANCZOS)
    S.paste(im.crop((0, 0, cw, min(im.height, HS))), (WS + j * cw, y))
y += HS
bar(0, y, W, "HAZARD STRIPES: OPTION ONLY, pinch points only (off / on). Hopper lip and Hoist mouth"); y += BAR
for i, k in enumerate(("hopper_off", "hopper_on", "mouth_off", "mouth_on")):
    S.paste(Image.open(P("stripes_%s_v01.png" % k)).convert("RGB").resize((WT // 2 * 3 // 2, HT // 2), Image.LANCZOS), (i * (W // 4), y))
y += HT // 2
bar(0, y, W, "POLY COUNTS (triangles)"); y += BAR + 6
tab = [("Gantry span piece (1 tile)", T["span"]), ("Gantry end cap", T["endcap"]), ("Gantry, 3-tile span (3 spans + 2 caps)", M["tris_gantry_3tile"]),
       ("Hoist body (tower + head + boot)", T["hoist"]), ("Hoist sprocket wheel (x2)", T["wheel"]), ("Bucket (x16) / ore in bucket", "%d / %d" % (T["bucket"], T["bucket_ore"])),
       ("Hopper (up) / chute (down)", "%d / %d" % (T["hopper"], T["chute"])), ("Hoist up, full (body, wheels, 16 buckets, hopper)", M["tris_hoist_up_full"]),
       ("Hoist down, full (body, wheels, 16 buckets, chute)", M["tris_hoist_down_full"]), ("Stripe options: hopper / mouth / chute", "%d / %d / %d" % (T["st_hopper"], T["st_mouth"], T["st_chute"]))]
for i, (a, b) in enumerate(tab):
    cx, cy = (i // 5) * (W // 2) + 20, y + (i % 5) * 38
    d.text((cx, cy), a, fill=WHT, font=FS); d.text((cx + 640, cy), str(b), fill=YEL, font=FS)
S.save(OUTS[-1]); print("WROTE", OUTS[-1], S.size)
