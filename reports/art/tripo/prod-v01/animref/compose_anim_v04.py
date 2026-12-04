"""Knocker A anim v04 checks (Pillow, no GPU).
Run: python compose_anim_v04.py <punch ref clip, e.g. punch_threeqc_s116> <ref hit frame @24 fps> [ref unusable-from frame @24]
Reads refs/<clip>/, frames_v04/, frames_v03/smash/f030.png, stats_anim_v04.json.
Writes (refuses to overwrite): sbs/sbs_punch_v04.gif (ref | ours 3/4 | third person), sbs/walk_133x_v04.gif (walk as the game plays it, 3/4 | third person),
  art-knocker-anim-v04-hitfix.png (smash hit frame v03 vs v04)
"""
import os, sys, json, glob
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); SBS = os.path.join(HERE, "sbs")
OUTS = [os.path.join(SBS, "sbs_punch_v04.gif"), os.path.join(SBS, "walk_133x_v04.gif"), os.path.join(HERE, "art-knocker-anim-v04-hitfix.png")]
if any(os.path.exists(p) for p in OUTS): sys.exit("exists: bump the version")
clip, rhit = sys.argv[1], int(sys.argv[2]); bad = int(sys.argv[3]) if len(sys.argv) > 3 else 999
st = json.load(open(os.path.join(HERE, "stats_anim_v04.json"))); PH = st["hit_frames"]["punch"]["frame"]; NP = st["actions"]["punch"]["frames"][1]
f_s = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 15); f_b = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 18)
BG, ORA, TXT, RED = (34, 34, 34), (240, 164, 64), (230, 230, 230), (255, 90, 70)
refs = sorted(glob.glob(os.path.join(HERE, "refs", clip, clip + "_*.png")))
def img(p, s): return Image.open(p).convert("RGB").resize((s, s), Image.LANCZOS)
S = 300; fr = []
for f in range(NP + 1):
    rf = max(0, min(len(refs) - 1, round((f - PH) * 0.8 + rhit)))
    im = Image.new("RGB", (3 * S, S + 28), BG); d = ImageDraw.Draw(im)
    im.paste(img(refs[rf], S), (0, 28)); im.paste(img(os.path.join(HERE, "frames_v04", "punch", "f%03d.png" % f), S), (S, 28))
    im.paste(img(os.path.join(HERE, "frames_v04", "tp_punch", "f%03d.png" % f), S), (2 * S, 28)); d.text((2 * S + 6, 6), "third person (eye height)", font=f_s, fill=TXT)
    d.text((6, 6), "ref f%d @24" % rf + ("  UNUSABLE" if rf >= bad else ""), font=f_s, fill=RED if rf >= bad else TXT)
    hit = PH <= f <= PH + 2
    d.text((S + 6, 6), "v04 punch f%d @30" % f + ("  HIT" if hit else ""), font=f_s, fill=RED if hit else ORA)
    fr.append(im.convert("P", palette=Image.ADAPTIVE, colors=96))
fr[0].save(OUTS[0], save_all=True, append_images=fr[1:], duration=33, loop=0); print("WROTE", OUTS[0], len(fr))
wk = sorted(glob.glob(os.path.join(HERE, "frames_v04", "walk", "f*.png")))[:-1]   # last frame = first frame of the loop
def pair(p):
    im = Image.new("RGB", (600, 300), BG); im.paste(img(p, 300), (0, 0)); im.paste(img(p.replace(os.sep + "walk" + os.sep, os.sep + "tp_walk" + os.sep), 300), (300, 0)); return im
g = [pair(p).convert("P", palette=Image.ADAPTIVE, colors=96) for p in wk[::2]]
g[0].save(OUTS[1], save_all=True, append_images=g[1:], duration=50, loop=0); print("WROTE", OUTS[1], "(2 frames per 50 ms = 1.33x)")
sf = st["smash_fix"]; im = Image.new("RGB", (3 * 480 + 40, 480 + 70), BG); d = ImageDraw.Draw(im)
im.paste(img(os.path.join(HERE, "frames_v03", "smash", "f030.png"), 480), (10, 60)); im.paste(img(os.path.join(HERE, "frames_v04", "smash", "f030.png"), 480), (500, 60))
im.paste(img(os.path.join(HERE, "frames_v04", "tp_smash", "f030.png"), 480), (990, 60)); d.text((990, 34), "v04 third person, eye height behind the Master", font=f_s, fill=TXT)
d.text((10, 8), "Smash hit frame 30: v03 (left) sank %.2f m; v04 (right) stops %.2f m above the ground, head %.2f m in front" % (sf["v03_sink_m"], sf["hammer_gap_m"], sf["head_reach_m"]),
       font=f_b, fill=ORA)
d.text((10, 34), "crouch x%.2f, feet re-planted; lowest point over the clip %.2f m at frame %d" % (sf["crouch_scale"], sf["lowest_over_clip"]["m"], sf["lowest_over_clip"]["frame"]),
       font=f_s, fill=TXT)
im.save(OUTS[2]); print("WROTE", OUTS[2])
