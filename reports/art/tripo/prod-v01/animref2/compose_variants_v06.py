"""Knocker AI reference v06: one comparison per move of the 4 Wan 2.2 14B variants (refs6/, from comfy_video_variants_v06.py).
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin) in animref2:
  python compose_variants_v06.py <smash|punch|walk>
    -> variants_v06/knocker_<move>_variants_v06_sheet.png  (4 rows = v1-v4, frame strips at the SAME clip times, seed + GPU minutes per row)
    -> variants_v06/knocker_<move>_variants_v06_2x2.mp4     (the 4 clips playing together, labelled)
Refuses to overwrite.
"""
import os, sys, glob, json, shutil, subprocess
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "variants_v06"); os.makedirs(OUT, exist_ok=True)
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
try: F = ImageFont.load_default(size=20); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
YEL, WHT, BG, BAR = (242, 178, 38), (235, 225, 200), (30, 30, 34), (20, 20, 24)
def new(p):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
    return p
mv = sys.argv[1]; assert mv in ("smash", "punch", "walk")
V = []
for n in (1, 2, 3, 4):
    d = glob.glob(os.path.join(HERE, "refs6", "wan14b_%s_*_v%d_s*" % (mv, n)))
    if not d: sys.exit("missing variant v%d" % n)
    j = json.load(open(os.path.join(d[0], "job.json"))); fr = sorted(glob.glob(os.path.join(d[0], "*.png")))
    V.append((n, d[0], j, fr, glob.glob(os.path.join(d[0], "*.mp4"))[0]))
fps = V[0][2]["fps"]; NF = len(V[0][3]); TIMES = [round(k * 0.5, 1) for k in range(11)]   # 0.0 ... 5.0 s
T = 200; LW = 150; W = LW + T * len(TIMES)
NOTE = {"smash": "3/4 view, starts and ends on the approved idle v05. GM: look for the forward lift, the straight-overhead top, a straight-down chop in front with no body twist, a flat impact.",
        "punch": "3/4 view, starts and ends on the approved idle v05. GM: look for the claw chambered back by the hip, a fast jab, a short hold at full reach; hammer stays on the floor.",
        "walk": "Side view, starts and ends on the approved idle v05, walks in place. GM look call: a 3-beat crutch walk (foot, foot, hammer plants like a third foot)."}[mv]
tot = sum(v[2]["minutes"] for v in V)
H = 64 + 24 + len(V) * T
S = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(S)
d.text((10, 6), "Knocker A, AI animation reference v06: %s, 4 Wan 2.2 14B variants (own GPU, no credits; %.1f GPU min total)" % (mv.upper(), tot), fill=YEL, font=F)
d.text((10, 36), NOTE + "  Timing comes from Systems, not from these clips.", fill=WHT, font=FS)
y = 64; d.rectangle((0, y, W, y + 24), fill=BAR)
for i, t in enumerate(TIMES): d.text((LW + i * T + 6, y + 4), "%.1f s (f%02d)" % (t, min(NF - 1, round(t * fps))), fill=YEL, font=FS)
y += 24
for n, path, j, fr, _ in V:
    d.rectangle((0, y, LW, y + T), fill=BAR)
    d.text((8, y + 8), "v%d" % n, fill=YEL, font=F)
    d.text((8, y + 40), "seed %d" % j["seed"], fill=WHT, font=FS); d.text((8, y + 60), "%.2f GPU min" % j["minutes"], fill=WHT, font=FS)
    d.text((8, y + 80), "peak %d MiB" % j["peak_vram_mib"], fill=WHT, font=FS); d.text((8, y + 100), "%d fr @ %d fps" % (len(fr), j["fps"]), fill=WHT, font=FS)
    for i, t in enumerate(TIMES):
        S.paste(Image.open(fr[min(len(fr) - 1, round(t * fps))]).convert("RGB").resize((T, T), Image.LANCZOS), (LW + i * T, y))
    y += T
p = new(os.path.join(OUT, "knocker_%s_variants_v06_sheet.png" % mv)); S.save(p); print("WROTE", p, S.size)
m = new(os.path.join(OUT, "knocker_%s_variants_v06_2x2.mp4" % mv))
font = "C\\:/Windows/Fonts/arial.ttf"
inp = []; flt = []
for k, (n, path, j, fr, mp4) in enumerate(V):
    inp += ["-i", mp4]
    flt.append("[%d:v]scale=480:480,drawtext=fontfile='%s':text='v%d  seed %d':x=8:y=8:fontsize=24:fontcolor=0xF2B226:box=1:boxcolor=0x141418@0.8[v%d]" % (k, font, n, j["seed"], k))
flt.append("[v0][v1][v2][v3]xstack=inputs=4:layout=0_0|w0_0|0_h0|w0_h0[o]")
subprocess.run([FF, "-loglevel", "error"] + inp + ["-filter_complex", ";".join(flt), "-map", "[o]", "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "18", m], check=True)
print("WROTE", m)
