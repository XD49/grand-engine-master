"""Animation reference v03/v04 sheets for the director's idle pose (shown in chat, not the board).
Run (ComfyUI venv python, Pillow; ffmpeg at C:/ffmpeg/bin): python compose_idle_v04.py <pose|clips>
  pose  -> idle_v04/pose_vs_concept_idle_v03.png  concept (left front figure) | rig front | 3/4 | side
  clips -> idle_v04/wan14b_<move>_idle_v04.gif (480 px, 16 fps, labelled) + .mp4, idle_v04/wan14b_idle_contact_v04.png (8 frames per clip)
Refuses to overwrite.
"""
import os, sys, glob, json, shutil, subprocess, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "idle_v04"); os.makedirs(OUT, exist_ok=True)
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
CONCEPT = os.path.join(HERE, "..", "..", "..", "codex", "codex_knocker_design3_artpass_v01.png")
try: F = ImageFont.load_default(size=22); FS = ImageFont.load_default(size=15)
except TypeError: F = FS = ImageFont.load_default()
def new(p):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
    return p
def bar(im, text, font=FS, h=24):
    d = ImageDraw.Draw(im); d.rectangle((0, 0, im.width, h), fill=(20, 20, 24)); d.text((6, 3), text, fill=(235, 225, 200), font=font); return im
if sys.argv[1] == "pose":
    p = new(os.path.join(OUT, "pose_vs_concept_idle_v03.png")); S = 560
    c = Image.open(CONCEPT).convert("RGB"); c = c.crop((130, 120, 790, 840)).resize((S, int(S * 720 / 660)))
    tiles = [(c, "concept: design3 artpass v01, LEFT front figure (director's idle)")]
    for k, lab in (("front", "rig: front"), ("threeq", "rig: 3/4 (video start + end frame)"), ("side", "rig: side, hammer side (walk start)")):
        im = Image.open(os.path.join(HERE, "idle_pose_%s_v03.png" % k)).convert("RGB").crop((120, 120, 840, 900)).resize((S, int(S * 780 / 720))); tiles.append((im, lab))
    H = max(t.height for t, _ in tiles); SH = Image.new("RGB", (S * 4, H + 60), (30, 30, 34))
    bar(SH, "Knocker A idle pose v03: hammer block resting on the floor, body leaning to its own left to carry the heavy right arm, claw loose, wide stance, nothing raised", FS, 30)
    for i, (t, lab) in enumerate(tiles): SH.paste(t, (i * S, 60)); ImageDraw.Draw(SH).text((i * S + 6, 36), lab, fill=(242, 178, 38), font=FS)
    SH.save(p); print("WROTE", p, SH.size)
else:
    rows = []; ONE = sys.argv[2] if sys.argv[1] == "one" else None
    for mv in (("x",) if ONE else ("smash", "punch", "walk")):
        d = [os.path.join(HERE, "refs4", ONE)] if ONE else sorted(glob.glob(os.path.join(HERE, "refs4", "wan14b_%s_*" % mv)))
        if not d: continue
        d = d[0]; j = json.load(open(os.path.join(d, "job.json"))); fr = sorted(glob.glob(os.path.join(d, "*.png"))); mv = j["move"]
        lab = "Wan 2.2 14B  %s  (%s, %s)" % (mv, j["view"], "idle -> idle" if j["end_frame"] else "idle start, locked side camera")
        base = ONE if ONE else "wan14b_%s_idle_v04" % mv
        g, m = new(os.path.join(OUT, base + ".gif")), new(os.path.join(OUT, base + ".mp4")); tmp = tempfile.mkdtemp(prefix="kna4_")
        for i, f in enumerate(fr): bar(Image.open(f).convert("RGB"), lab + "  %.1fs" % (i / j["fps"])).save(os.path.join(tmp, "f%03d.png" % i))
        pat = os.path.join(tmp, "f%03d.png")
        subprocess.run([FF, "-loglevel", "error", "-framerate", str(j["fps"]), "-i", pat, "-filter_complex",
                        "split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer:bayer_scale=3", "-loop", "0", g], check=True)
        subprocess.run([FF, "-loglevel", "error", "-framerate", str(j["fps"]), "-i", pat, "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "18", m], check=True)
        shutil.rmtree(tmp); rows.append((lab, fr, j)); print("WROTE", g)
    T, K = 180, 8; p = new(os.path.join(OUT, (ONE + "_contact.png") if ONE else "wan14b_idle_contact_v04.png"))
    SH = Image.new("RGB", (T * K, (T + 22) * len(rows)), (30, 30, 34)); d = ImageDraw.Draw(SH)
    for r, (lab, fr, j) in enumerate(rows):
        y = r * (T + 22); d.text((6, y + 3), lab + "   %.1f min, %d frames @ %d fps" % (j["minutes"], j["frames"], j["fps"]), fill=(242, 178, 38), font=FS)
        for k in range(K):
            n = round(k * (len(fr) - 1) / (K - 1)); SH.paste(Image.open(fr[n]).convert("RGB").resize((T, T)), (k * T, y + 22))
            d.text((k * T + 4, y + 26), "%.1fs" % (n / j["fps"]), fill=(20, 20, 20), font=FS)
    SH.save(p); print("WROTE", p, SH.size)
# single extra clip: python compose_idle_v04.py one <refs4 dir name> -> idle_v04/<dir>.gif + .mp4 + <dir>_contact.png (one row)
