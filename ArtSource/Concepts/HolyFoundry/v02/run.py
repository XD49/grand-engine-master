"""Mood stills with Codex. python run.py <out_root> <name[:tries]> ...  frames.txt holds: name | look | text. The exact prompt sent is saved beside each picture."""
import sys, os, subprocess, time; from concurrent.futures import ThreadPoolExecutor as TP
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE+"/../../../.."); OUT = os.path.abspath(sys.argv[1])
loc = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-AppxPackage -Name OpenAI.Codex).InstallLocation"], capture_output=True, text=True).stdout.strip(); EXE = loc+r"\app\resources\codex.exe"
FR, WA = ROOT+"/reports/explore/world/frontier_v01/", ROOT+"/ArtSource/Concepts/Watcher/v03/"
REF = {"night": [FR+"06_frontier.jpg", WA+"2_night_stare.png"], "day": [WA+"1_front_day.png", FR+"04_blizzard.jpg"], "dusk": [FR+"05_lost_outpost.jpg", FR+"01_hand_trip.jpg"], "inside": [FR+"03_siren_board.jpg", FR+"01_hand_trip.jpg"]}
DES = {"mother": ("the mother fortress: uneven concrete ribs, dam wall, one gate, armoured terraces on the mountain", [HERE+"/design_%s.png"%n for n in ("dam_1", "dam_2", "terraces")]),
 "daughter": ("a daughter foundry: plated wall with thick posts, one gate, plain stack, hall", [HERE+"/design_daughter_%s.png"%n for n in ("hall", "wall")]),
 "walker": ("the human army's six-legged crawler", [HERE+"/walker_design.png"])}
ENEMY = ("k08_row", "s7_yard", "x03_out_made")  # only the faith's own machines carry a ring (director, 26 Dec)
LOOK = {"night": "Night. Very dark slate blue-grey, never bright blue. The haze is a little paler than the things standing in it, so things are flat dark shapes. Still readable: the snow holds a little sky light, and the one warm light is clearly the brightest thing and spills onto what is near it.",
 "day": "Overcast day in thick fog. Pale grey-white, almost no colour, very low contrast. Things a few metres away are already fading.",
 "dusk": "The last grey light of dusk. Dark slate snow, dull sky, shapes almost black.",
 "inside": "Inside, almost dark. One weak source of light, the corners lost."}
def prompt(look, text, enemy=False):
    RING = "Only the faith's own machines carry a thin plain ring; no building, wall, mast or chimney has a ring, hoop or halo. " if enemy else "No rings, hoops or halos anywhere in the picture, even though an attached picture has one. "
    look, _, d = look.partition("+"); WHAT = " and ".join(DES[x][0] for x in d.split("+")) if d else ""; extra = f"\nThe LAST attached picture(s) show only how things are built: {WHAT}. Take the shapes and materials. Do not take the framing, the crowding or the light.\n" if d else ""
    return f"""Use your image generation tool to generate ONE image, landscape 16:9, and save it as out.png in the current folder. Do not write code to draw it; generate it with the image model. Reply with the saved file path only.

The attached pictures are the look to match: their haze, darkness, dull colour and quiet. Do not copy their buildings, people or layout.

{text}
{extra}
{LOOK[look]}
A single frame from a slow, silent film, seen from a standing man's eye height. One subject only, off centre, partly hidden or cut by the edge of the frame. Well over half of the frame is empty fog, snow or dark. Only big simple shapes; no fine detail anywhere except a little where the one light touches. Soft, worn, slightly grainy. Not an illustration that explains things, not a vista, not symmetrical, no lens flare, no glowing outlines.
The place: a long dead war against a machine faith; its works are dark frosted steel and stained concrete, plain and heavy like a dam or a bunker, with seams, bolts, rust at the joints and frost where the light shows them. It is steel and concrete, never carved stone. No castle shapes, no spires. No living person and no fresh footprints. Any war machine made by men is plainly dead: fallen, broken, snowed over. {RING}No letters, numbers or signs.
"""
F = {}
for l in open(HERE+"/frames.txt", encoding="utf-8"):
    if l.count("|") >= 2: n, k, t = [x.strip() for x in l.split("|", 2)]; F[n] = (k, t)
def one(job):
    n, k = job; d = os.path.join(OUT, f"{n}_{k}"); os.makedirs(d, exist_ok=True); png = d+"/out.png"
    if os.path.exists(png): return f"HAVE {n}_{k}"
    look, text = F[n]; p = prompt(look, text, n in ENEMY); open(d+"/prompt.txt", "w", encoding="utf-8").write(p); t = time.time()
    try: r = subprocess.run([EXE, "exec", "--skip-git-repo-check", "-s", "workspace-write", "-C", d]+["--image="+x for x in REF[look.split('+')[0]]+[r for d in look.split('+')[1:] for r in DES[d][1]]]+["-"], input=p, capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=420)
    except subprocess.TimeoutExpired: return f"TIMEOUT {n}_{k}"
    ok = os.path.exists(png); open(d+"/log.txt", "w", encoding="utf-8").write(r.stdout+"\n----\n"+r.stderr)
    return f"{'OK' if ok else 'FAIL'} {n}_{k} {time.time()-t:.0f}s" + ("" if ok else " | "+(r.stdout+r.stderr)[-400:])
jobs = [(a.split(":")[0], k) for a in sys.argv[2:] for k in range(1, int((a.split(":")+["2"])[1])+1)]
with TP(8) as ex:
    for m in ex.map(one, jobs): print(m, flush=True)
