"""Animation reference workflow v01, steps 3 and 5 (Pillow + ffmpeg, no GPU).
Reads refs/<clip>/<clip>_000NN_.png (Wan, 24 fps), frames_v03/<action>/f###.png (Blender v03, 30 fps), stats_anim_v03.json.
Writes (refuses to overwrite):
  art-knocker-animref-keyposes-v01.png  key poses picked from the reference clips, ref frame @24 fps -> @30 fps, unusable parts marked
  art-knocker-anim-v03-contact.png      our v03 key frames per action
  sbs/sbs_<action>_v03.mp4              reference (left, resampled to 30 fps) beside ours (right), 30 fps
  sbs/sbs_smash_v03.gif                 the same for smash as a GIF
"""
import os, sys, json, glob, subprocess, shutil, tempfile
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); REFS = os.path.join(HERE, "refs"); FR = os.path.join(HERE, "frames_v03")
OUT_KEY = os.path.join(HERE, "art-knocker-animref-keyposes-v01.png"); OUT_CON = os.path.join(HERE, "art-knocker-anim-v03-contact.png")
SBS = os.path.join(HERE, "sbs")
if any(os.path.exists(p) for p in (OUT_KEY, OUT_CON, SBS)): sys.exit("exists: bump the version")
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
st = json.load(open(os.path.join(HERE, "stats_anim_v03.json")))
F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 30); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 18); small = ImageFont.truetype(F + "arial.ttf", 15)
BG, ORA, TXT, DIM, RED, GRN, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (255, 90, 70), (120, 210, 120), (80, 80, 80)

def ref(clip, f):
    fs = sorted(glob.glob(os.path.join(REFS, clip, clip + "_*.png")))
    return Image.open(fs[max(0, min(f, len(fs) - 1))]).convert("RGB")
def ours(an, f):
    return Image.open(os.path.join(FR, an, "f%03d.png" % f)).convert("RGB")

# ---------------- step 3: key-pose sheet from the reference ----------------
# (clip, ref frame @24, label, kind)  kind: k = key pose used, x = unusable
ROWS = [
    ("smash: smash2_threeqc_s109 (lift and slam timing)", [
        ("smash2_threeqc_s109", 0, "start", "k"), ("smash2_threeqc_s109", 4, "anticipation: dips fwd", "k"),
        ("smash2_threeqc_s109", 12, "top (held f8-16)", "k"), ("smash2_threeqc_s109", 20, "coming down", "k"),
        ("smash2_threeqc_s109", 24, "CONTACT", "k"), ("smash2_threeqc_s109", 36, "claw turns into a shield", "x")]),
    ("smash: other seeds (s103 shows the overhead-to-ground speed; s102 the side lift)", [
        ("smash_threeqc_s103", 56, "overhead", "k"), ("smash_threeqc_s103", 60, "body melts", "x"),
        ("smash_threeqc_s103", 64, "down: 4-8 f after top", "k"), ("smash_threeqc_s102", 24, "side lift", "k"),
        ("smash_threeqc_s102", 44, "overhead, turned away", "x"), ("smash2_threeqc_s110", 12, "white flash, melt", "x")]),
    ("death: death_threeqc_s108 (f0-12 is Wan lead-in, dropped)", [
        ("death_threeqc_s108", 8, "lead-in (still)", "x"), ("death_threeqc_s108", 16, "stagger: hammer swings out", "k"),
        ("death_threeqc_s108", 28, "slump, hammer hangs fwd", "k"), ("death_threeqc_s108", 40, "topple starts", "k"),
        ("death_threeqc_s108", 48, "lands (mild melt)", "k"), ("death_threeqc_s108", 64, "lies still", "k")]),
    ("hit / walk / idle: nothing usable (3 hit, 3 walk, 2 idle clips)", [
        ("hit3_threeqc_s114", 12, "hit3: small dip only", "x"), ("hit3_threeqc_s114", 24, "hit3: turns around", "x"),
        ("hit_threeqc_s107", 20, "hit: object enters, morph", "x"), ("walk2_threeqc_s111", 16, "walk2: melts to a beast", "x"),
        ("walk3_threeqc_s115", 36, "walk3: static then morph", "x"), ("idle2_threeqc_s113", 24, "idle2: static", "x")]),
]
T, GAP, PAD = 300, 10, 36
W = PAD * 2 + 6 * T + 5 * GAP
im = Image.new("RGB", (W, 120 + len(ROWS) * (T + 70) + 60), BG); d = ImageDraw.Draw(im)
d.text((PAD, 24), "Knocker A: key poses read from the Wan 2.2 reference clips (local ComfyUI, 480 px, 24 fps)", font=title, fill=ORA)
d.text((PAD, 66), "Frame numbers: ref @24 fps -> @30 fps (x1.25; death minus the 12-frame lead-in). Green = used for v03; red = unusable.", font=sub, fill=DIM)
y = 110
for name, cells in ROWS:
    d.text((PAD, y), name, font=lab, fill=ORA); y += 28
    for i, (clip, f, cap, kind) in enumerate(cells):
        x = PAD + i * (T + GAP); im.paste(ref(clip, f).resize((T, T), Image.LANCZOS), (x, y))
        col = GRN if kind == "k" else RED
        d.rectangle((x - 2, y - 2, x + T + 1, y + T + 1), outline=col, width=3)
        f30 = round((f - 12) * 1.25) if clip.startswith("death") else round(f * 1.25)
        d.rectangle((x, y + T - 46, x + T, y + T), fill=(0, 0, 0))
        d.text((x + 6, y + T - 44), "f%d @24 = f%d @30" % (f, f30) if f30 >= 0 else "f%d @24 (lead-in)" % f, font=lab, fill=col)
        d.text((x + 6, y + T - 22), cap, font=small, fill=TXT)
    y += T + 42
im = im.crop((0, 0, W, y)); im.save(OUT_KEY); print("WROTE", OUT_KEY, im.size)

# ---------------- step 5a: contact sheet of v03 ----------------
A = st["actions"]; HIT = st["hit_frame"]["frame"]
KEYS = {"smash": [0, 5, 18, 22, 26, HIT, 36, 52], "death": [0, 5, 12, 34, 40, 45, 49, 75],
        "walk": [0, 10, 20, 30], "idle": [0, 30], "hit_react": [0, 4, 12]}
CAP = {("smash", 5): "dip", ("smash", 18): "top", ("smash", 26): "over the top", ("smash", HIT): "HIT", ("smash", 36): "hold end",
       ("death", 5): "stagger", ("death", 12): "slump", ("death", 34): "topple", ("death", 45): "lands", ("death", 49): "bounce",
       ("walk", 0): "R contact", ("walk", 20): "L contact", ("hit_react", 4): "peak"}
P = 240; W2 = PAD * 2 + 8 * P + 7 * GAP
im = Image.new("RGB", (W2, 2000), BG); d = ImageDraw.Draw(im)
d.text((PAD, 24), "Knocker A anim v03: actions re-keyed to the reference (same 12-bone rig v02, 30 fps, cropped 3/4 still camera)", font=title, fill=ORA)
d.text((PAD, 66), "Smash hit moved 26 -> %d and now comes over the top (v02 swung back and under). Death topples in 11 frames (v02: 22). "
       "Walk, idle, hit_react unchanged." % HIT, font=sub, fill=DIM)
y = 110
for an, frames in KEYS.items():
    a = A[an]
    d.text((PAD, y), "%s   0-%d (%.2f s)%s   %s" % (an, a["frames"][1], a["seconds"], ", loop" if a["loop"] else "", a["notes"]), font=lab, fill=ORA); y += 28
    for i, f in enumerate(frames):
        x = PAD + i * (P + GAP); im.paste(ours(an, f).resize((P, P), Image.LANCZOS), (x, y)); d.rectangle((x - 1, y - 1, x + P, y + P), outline=FRAME)
        c = CAP.get((an, f), ""); d.text((x + 6, y + P - 24), "f%d %s" % (f, c), font=lab, fill=RED if c == "HIT" else TXT)
    y += P + 40
im = im.crop((0, 0, W2, y)); im.save(OUT_CON); print("WROTE", OUT_CON, im.size)

# ---------------- step 5b: side-by-sides ----------------
# our frame f (30 fps) -> ref frame round(f * 0.8 + offset); "bad" = first ref frame that is unusable
SB = {"smash": ("smash2_threeqc_s109", 0, 28), "death": ("death_threeqc_s108", 12, 999), "walk": ("walk3_threeqc_s115", 0, 26),
      "idle": ("idle2_threeqc_s113", 0, 999), "hit_react": ("hit3_threeqc_s114", 0, 14)}
os.makedirs(SBS)
S = 360
for an, (clip, off, bad) in SB.items():
    tmp = tempfile.mkdtemp(); n = A[an]["frames"][1] + 1; gif = []
    for f in range(n):
        rf = round(f * 0.8 + off); fr = Image.new("RGB", (2 * S, S + 30), BG); dd = ImageDraw.Draw(fr)
        fr.paste(ref(clip, rf).resize((S, S), Image.LANCZOS), (0, 30)); fr.paste(ours(an, f).resize((S, S), Image.LANCZOS), (S, 30))
        dd.text((6, 6), "ref %s f%d @24" % (clip, rf) + ("  UNUSABLE" if rf >= bad else ""), font=small, fill=RED if rf >= bad else TXT)
        hit = an == "smash" and HIT <= f <= HIT + 2
        dd.text((S + 6, 6), "v03 %s f%d @30" % (an, f) + ("  HIT" if hit else ""), font=small, fill=RED if hit else ORA)
        fr.save(os.path.join(tmp, "%04d.png" % f))
        if an == "smash": gif.append(fr.convert("P", palette=Image.ADAPTIVE, colors=128))
    out = os.path.join(SBS, "sbs_%s_v03.mp4" % an)
    subprocess.run([FF, "-loglevel", "error", "-framerate", "30", "-i", os.path.join(tmp, "%04d.png"), "-c:v", "libx264", "-pix_fmt", "yuv420p",
                    "-crf", "23", out], check=True)
    shutil.rmtree(tmp); print("WROTE", out)
    if gif:
        g = os.path.join(SBS, "sbs_smash_v03.gif"); gif[0].save(g, save_all=True, append_images=gif[1:], duration=33, loop=0); print("WROTE", g)
