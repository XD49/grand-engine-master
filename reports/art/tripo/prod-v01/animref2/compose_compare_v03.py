"""Model comparison sheets for the director (videos only, no animation is made from them).
Run (ComfyUI venv python, Pillow): python compose_compare_v03.py
Reads animref2/refs3/<model>_<move>_threeq_s<seed>/ (frames + job.json). Writes (refuses to overwrite) animref2/compare_v03/:
  compare_<move>_v03.gif   the three models side by side (Wan 2.2 5B | Wan 2.2 14B | LTX-2.3), time-aligned, 12 fps, 5 s, 360 px each
  compare_contact_v03.png  a row per clip, 8 frames evenly across the 5 s
  compare_log_v03.md       model, quant, minutes per clip, peak VRAM, total GPU minutes
After it ran, each compare_<move>_v03.gif (11-12 MB) was re-encoded by ffmpeg to compare_<move>_v03s.gif (720 px, 96-colour palette) + compare_<move>_v03.mp4 and the big GIF removed.
"""
import os, sys, glob, json
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "compare_v03")
if os.path.exists(OUT): sys.exit("exists: never overwrite " + OUT)
MODELS = (("wan5b", "Wan 2.2 TI2V 5B"), ("wan14b", "Wan 2.2 I2V 14B"), ("ltx23", "LTX-2.3 22B")); MOVES = ("smash", "punch", "walk")
S, GF, SECS = 360, 12, 5.0
def get(model, move):
    d = sorted(glob.glob(os.path.join(HERE, "refs3", "%s_%s_threeq_s*" % (model, move))))
    if not d: return None
    j = json.load(open(os.path.join(d[0], "job.json"))); f = sorted(glob.glob(os.path.join(d[0], "*.png")))
    return dict(tag=os.path.basename(d[0]), job=j, frames=f)
def at(c, t):   # frame shown at time t (s) at the clip's own fps
    return c["frames"][min(len(c["frames"]) - 1, int(round(t * c["job"]["fps"])))]
def label(im, text):
    dr = ImageDraw.Draw(im); dr.rectangle((0, 0, im.width, 16), fill=(20, 20, 24)); dr.text((4, 2), text, fill=(235, 225, 200)); return im
os.makedirs(OUT); rows, log = [], []
for mv in MOVES:
    cl = [(lab, get(m, mv)) for m, lab in MODELS]; cl = [(l, c) for l, c in cl if c]
    frames = []
    for i in range(int(SECS * GF)):
        t = i / GF; im = Image.new("RGB", (S * len(cl), S))
        for k, (lab, c) in enumerate(cl):
            end = " +end frame" if c["job"].get("end_frame") else ""
            im.paste(label(Image.open(at(c, t)).convert("RGB").resize((S, S)), "%s  %s%s  %.1fs" % (lab, mv, end, t)), (k * S, 0))
        frames.append(im)
    p = os.path.join(OUT, "compare_%s_v03.gif" % mv); frames[0].save(p, save_all=True, append_images=frames[1:], duration=int(1000 / GF), loop=0); print("WROTE", p)
    for lab, c in cl:
        rows.append((lab, mv, c)); j = c["job"]
        log.append("| %s | %s | %s | %d @ %d fps | %s | %.2f | %d |" % (mv, lab, j.get("quant"), j["frames"], j["fps"], "yes" if j.get("end_frame") else "no", j["minutes"], j["peak_vram_mib"]))
T, K = 150, 8
sheet = Image.new("RGB", (T * K, T * len(rows)), (30, 30, 34))
for r, (lab, mv, c) in enumerate(rows):
    for k in range(K):
        t = k * (SECS - 1.0 / c["job"]["fps"]) / (K - 1); im = Image.open(at(c, t)).convert("RGB").resize((T, T))
        label(im, ("%s %s" % (lab.replace("Wan 2.2 ", "Wan "), mv)) if k == 0 else "%.1fs" % t); sheet.paste(im, (k * T, r * T))
p = os.path.join(OUT, "compare_contact_v03.png"); sheet.save(p); print("WROTE", p)
tot = sum(c["job"]["minutes"] for _, _, c in rows)
open(os.path.join(OUT, "compare_log_v03.md"), "w", encoding="utf-8").write(
    "# Knocker A image-to-video model comparison v03 (3/4 start still, 480 x 480, 5 s)\n\n"
    "RTX 3070 8 GB, 64 GB RAM, ComfyUI 0.21.1 core nodes only. Minutes are wall time per clip (includes model loading).\n\n"
    "| move | model | quant | frames | end frame | minutes | peak VRAM MiB |\n|---|---|---|---|---|---|---|\n" + "\n".join(log) +
    "\n\nTotal GPU minutes for these clips: %.1f\n" % tot)
print("TOTAL", round(tot, 1), "min")
