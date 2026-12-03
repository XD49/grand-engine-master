"""Belt levels v02 (GM round 1 fixes): the loops relabelled (Gantry / Hoist) from the v01 frames, and the round-2 sheet.
The stills and frames are v01 (unchanged); the build view pair is v02 (WallFade dither).
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in this folder after belt_levels_v01.py.
Writes (refuses to overwrite): belt_levels_{third,feed}_v01.gif/.mp4, belt_levels_v01_sheet.png
"""
import os, sys, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
J = lambda *p: os.path.join(HERE, *p); V1 = lambda *p: os.path.join(HERE, "..", "belt-levels-v01", *p)
OUTS = [J("belt_levels_%s_v02.%s" % (k, e)) for k in ("third", "feed") for e in ("gif", "mp4")] + [J("belt_levels_v02_sheet.png")]
for p in OUTS:
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=16); FB = ImageFont.load_default(size=28)
except TypeError: F = FS = FB = ImageFont.load_default()
M = json.load(open(V1("meta_v01.json"))); M2 = json.load(open(J("meta_v02.json")))
YEL, WHT, DARK, RED, GRN = (242, 178, 38), (232, 226, 210), (18, 18, 20), (240, 90, 70), (120, 210, 120)
BOT = "PROPOSED (Systems, Belt levels v01)  |  Gantry %.1f m clear, span %d tiles (max 5)  |  grey-box Master 1.8 m = PLACEHOLDER" % (M["deck_underside_m"], M["span_tiles"])
def bars(im, top, bot):
    d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 0, im.width, 30), fill=(18, 18, 20, 215)); d.text((10, 5), top, fill=YEL, font=F)
    d.rectangle((0, im.height - 24, im.width, im.height), fill=(18, 18, 20, 200)); d.text((10, im.height - 21), bot, fill=(225, 225, 225), font=FS); return im
def encode(tmp, out, w=720, fps=15):
    pat = os.path.join(tmp, "f%03d.png")
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-filter_complex",
                    "scale=%d:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3" % w, "-loop", "0", out + ".gif"], check=True)
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(fps), "-i", pat, "-vf", "pad=ceil(iw/2)*2:ceil(ih/2)*2",
                    "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "20", out + ".mp4"], check=True)
for k, title in (("third", "GANTRY + HOISTS (PROPOSED names)  Hoist -> Gantry at 2.2 m -> Hoist; the Master walks under, tiles below stay buildable"),
                 ("feed", "GANTRY + HOISTS  a Turntable feeds the up Hoist's ground-side hopper (it never reaches the Gantry)")):
    fd = V1("frames_%s_v01" % k); fr = sorted(f for f in os.listdir(fd) if f.endswith(".png")); tmp = tempfile.mkdtemp(prefix="bl01_")
    for f in fr: bars(Image.open(os.path.join(fd, f)).convert("RGB"), title, BOT).save(os.path.join(tmp, f))
    encode(tmp, J("belt_levels_%s_v02" % k)); shutil.rmtree(tmp); print("WROTE", k, len(fr))

# ---------------- sheet ----------------
W = 2400; PAD = 16; BAR = 30
def tile(S, d, im, x, y, w, h, lab, col=WHT):
    im = im.convert("RGB"); r = min(w / im.width, h / im.height); im = im.resize((int(im.width * r), int(im.height * r)), Image.LANCZOS)
    d.rectangle((x, y, x + w, y + BAR), fill=DARK); d.text((x + 8, y + 5), lab, fill=col, font=F); S.paste(im, (x + (w - im.width) // 2, y + BAR))
O = lambda f: Image.open(J(f) if f.endswith("_v02.png") else V1(f))
HW = (W - 3 * PAD) // 2; HH = HW * 9 // 16
OW = (W - 5 * PAD) // 4; OH = OW * 9 // 16
BW = (W - 3 * PAD) // 2; BH = BW * 600 // 960
H = 150 + (BAR + HH + PAD) + 60 + (BAR + OH + 150) + 60 + (BAR + BH + PAD) + 290
S = Image.new("RGB", (W, H), (24, 22, 22)); d = ImageDraw.Draw(S)
d.text((PAD, 10), "BELT LEVELS v02, GM round 1 fixes  (director: \"Do we have options for belt to be place in different height?\")", fill=YEL, font=FB)
d.multiline_text((PAD, 52), "Systems' proposal (Belt levels v01, 40cf8048): 2 levels, the ground and one raised GANTRY at 2.2 m clear, reached by a 1-tile bucket HOIST at each end (no ramps).\n"
                 "Only the two Hoist tiles take grid space; the tiles under the span stay buildable. The Gantry may pass over belts, Turntables, walls and empty tiles, not machines.\n"
                 "The Turntable works on the ground only: it feeds or takes from a Hoist's ground side. Names Gantry / Hoist: GM PROPOSED, Systems OK (code knobs belt_bridge_* unchanged). Blockout, Eevee; Master 1.8 m = PLACEHOLDER.", font=FS, fill=WHT, spacing=6)
y = 150
tile(S, d, O("third_v01.png"), PAD, y, HW, HH, "THE PROPOSAL: Hoist -> 4-tile Gantry -> Hoist; under it a crossing belt, the Master walking, a wall, a Turntable")
tile(S, d, O("feed_v01.png"), PAD * 2 + HW, y, HW, HH, "a Turntable feeding the up Hoist: the calm drop into the ground-side hopper (0.85 m); buckets carry the ore up")
y += BAR + HH + PAD + 10
d.text((PAD, y), "HEIGHT OPTIONS, with how the ramps and the Turntable reach work at each", font=F, fill=YEL); y += 40
OPTS = [("opt_a_v01.png", "A  GROUND 0.12 m (today)", GRN,
         "Flat, walkable: the player walks over it.\nNo ramps. Turntable: grabs and drops at 0.12 m.\nCrossing another belt: not possible (no Gantry)."),
        ("opt_b_v01.png", "B  RAISED 0.62 m on ramps (belt pieces v02)", WHT,
         "Ramp 2 tiles each end (%.1f deg). Turntable: reaches 0.62 m\n(checked in belt pieces v02). Too low to walk under,\ntoo high to step over (step 0.35 m): a wall, not a crossing." % M["ramp_b_deg"]),
        ("opt_c_v01.png", "C  GANTRY 2.2 m on ramps  (NOT proposed)", RED,
         "Ramps of 3 tiles each end are %.1f deg: ore slides back on\nslats, and 6 ramp tiles are lost. 1 tile would be 65 deg.\nTurntable: only at the ground ends." % M["ramp_c_deg"]),
        ("opt_d_v01.png", "D  GANTRY 2.2 m on HOISTS  (Systems' pick)", YEL,
         "1-tile bucket Hoist each end, span 1-5 tiles. Walk under\n(%.1f m headroom over the Master). Turntable: feeds or\ntakes from a Hoist's ground side; never the Gantry." % M["master_headroom_m"])]
for i, (fn, lab, col, txt) in enumerate(OPTS):
    x = PAD + i * (OW + PAD); tile(S, d, O(fn), x, y, OW, OH, lab, col)
    d.multiline_text((x + 6, y + BAR + OH + 10), txt, font=FS, fill=WHT, spacing=6)
y += BAR + OH + 150 + 10
d.text((PAD, y), "BUILD VIEW (35 deg): the Gantry and both Hoists are on the WALL LAYER with WallFade-ready materials: solid (left), WallFade dither when the player is behind (right)", font=F, fill=YEL); y += 40
tile(S, d, O("build_solid_v02.png"), PAD, y, BW, BH, "solid: the Gantry hides about 3 tiles behind it (the Master stands behind the span)")
tile(S, d, O("build_fade_v02.png"), PAD * 2 + BW, y, BW, BH, "Wall layer + WallFade dither: the steel is screen-door dithered, the ore stays solid")
y += BAR + BH + PAD + 10
rows = [("Gantry underside (clear)", "%.2f m  %s" % (M["deck_underside_m"], "PASS (>= 2.2, nothing lower over the span)" if M["deck_clear_PASS"] else "FAIL")),
        ("Gantry slat top / truss top / Hoist top", "%.2f / %.2f / %.2f m" % (M["slat_top_m"], M["truss_top_m"], M["lift_top_m"])),
        ("headroom: Master 1.8 m / Turntable peak %.2f m" % M["turntable_under_deck_peak_m"], "%.2f m / %.2f m" % (M["master_headroom_m"], M["turntable_headroom_m"])),
        ("Hoist tiles (footprint x / y, up | down)", "%s | %s  (inside one tile each)" % (M["lift_up_footprint"], M["lift_down_footprint"])),
        ("Hoist chain / time up", "%.2f m/s, %.1f s (look only; the sim's transit is Systems' call)" % (M["lift_chain_mps"], M["lift_transit_s"])),
        ("needs (art)", "the Hoist tile, a tiling Gantry module (one per tile, joint plates); Gantry + Hoists on the Wall layer, WallFade-ready (%d objects)" % M2["wall_layer_count"]),
        ("colliders (Systems)", "Hoist tiles solid; no Gantry collider below 2.2 m; the Wall layer stops the 3rd-person camera snapping in.  Knobs: belt_bridge_span_max 5, belt_bridge_deck_m 2.2, belt_bridge_over, belt_bridge_unlock T4")]
for j, (a, b) in enumerate(rows):
    d.text((PAD, y + j * 34), a, font=F, fill=YEL); d.text((PAD + 560, y + j * 34), b, font=F, fill=WHT)
d.text((PAD, H - 30), "Loops: belt_levels_third_v02, belt_levels_feed_v02 (.gif/.mp4), 7.5 s (v01 frames, relabelled).  Option C: 37.5 deg everywhere.  Simplified: the Gantry stream follows the Turntable's rate; the wall height (1.5 m) is assumed.", font=FS, fill=(200, 200, 200))
S.save(J("belt_levels_v02_sheet.png")); print("WROTE sheet", S.size)
