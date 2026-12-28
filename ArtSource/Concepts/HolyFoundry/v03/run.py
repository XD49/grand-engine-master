"""The world told in pictures, with Codex. python run.py <out_root> <name[:tries]> ...  frames.txt: name | look[+design...] | text. The exact prompt is saved beside each picture."""
import sys, os, subprocess, time; from concurrent.futures import ThreadPoolExecutor as TP
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE+"/../../../.."); OUT = os.path.abspath(sys.argv[1])
FR, WA = ROOT+"/reports/explore/world/frontier_v01/", ROOT+"/ArtSource/Concepts/Watcher/v03/"
REF = {"night": [FR+"06_frontier.jpg", FR+"02_outpost.jpg"], "day": [WA+"1_front_day.png", FR+"04_blizzard.jpg"], "dusk": [FR+"05_lost_outpost.jpg", FR+"01_hand_trip.jpg"]}
LOOK = {"night": "Night, dark slate blue-grey, not bright blue. The snow holds a little sky light, so the shape of the subject is still easy to read. One warm light, dull orange, is the brightest thing and lights what is near it.",
 "day": "Low pale daylight under heavy cloud; far off, in one place, the cloud is thin and a weak pale-gold light comes through and touches the snow and one edge of the subject. Everything else is cold grey. Pale fog, light snowfall. The subject itself is near enough to be clear and dark against the pale fog; what is behind it fades out.",
 "dusk": "The end of the day. Heavy slate cloud, and under it, low at the horizon, one narrow band of dull pale-gold light that catches the edges of the subject. The snow is cold grey. The subject is dark but easy to read."}
MOOD = "The mood is that of a fallen age: ancient, ruined, long past its greatness, half buried and still standing. Sad and full of awe at once. Everything has been old for a very long time: pitted steel, worn edges, old repairs over older ones, cracked and settled concrete."
D = lambda *n: [HERE+f"/design_{x}.png" for x in n]
DES = {"mother": ("the mother fortress (uneven sloped concrete ribs, dam wall, one gate, gun terraces in the rock)", D("dam_1", "dam_2", "terraces")),
 "daughter": ("a daughter foundry (plated wall with thick sloped posts, one gate, plain round stack, long hall)", D("daughter_hall", "daughter_wall")),
 "crawler": ("the human army's six-legged war machine", D("crawler")), "enemy": ("the faith's own machine: a human-shaped figure a little taller than a man, dark frosted cast steel, bare smooth metal head with no face, one thin toothed steel ring standing upright behind the head, long torn dark cloak", D("enemy_frontier")), "enemy2": ("the faith's own machine: a human-shaped figure a little taller than a man, dark frosted cast steel, bare smooth metal head with no face, one thin toothed steel ring standing upright behind the head; the ones that are finished wear a long torn dark cloak", D("enemy")),
 "enemybare": ("the Bare one, a raw heavy casting; a few finished ones wear cloak and ring", [os.path.abspath(HERE+"/../../EnemyFamily/v01/design_bare.png"), os.path.abspath(HERE+"/../../EnemyFamily/v01/design_bearer.png")]),
 "view": ("the very same place; keep the same building, the same camera and the same framing exactly", D("a09"))}
def prompt(look, text):
    look, *d = look.split("+"); what = " and ".join(DES[x][0] for x in d)
    extra = f"\nThe LAST {sum(len(DES[x][1]) for x in d)} attached picture(s) show the design of: {what}. Build it like that. Do not take their crowding or their light.\n" if d else ""
    ring = "Only the faith's own machines carry a ring, one each, thin and upright behind the head; no building, wall, mast or chimney has any ring, hoop or halo. These figures are machines, never people: the head is plain metal without eyes, nose or mouth, the hands are steel. They must not look like living monks." if any(x.startswith("enemy") for x in d) else "No rings, hoops or halos anywhere, even though an attached picture has one."
    return f"""Use your image generation tool to generate ONE image, landscape 16:9, and save it as out.png in the current folder. Do not write code to draw it; generate it with the image model. Reply with the saved file path only.

A photograph of a real place, taken on location with an ordinary 35 mm lens from a real camera position. The first two attached pictures give only the mood and the dull colours; do not copy their people, buildings or painted style.

{text}
{extra}
{LOOK[look]}
{MOOD} Where the subject is huge it may feel huge: it may fill the frame or stand in a wide view, and give a feeling of awe. But it is still one subject, seen from one real camera position, off centre, in real weather, with one light; large parts stay plain, dark or lost in fog.
The picture shows one thing, and that thing is easy to understand: its whole shape, how it is built and how big it is. It sits off centre. Around it is quiet: plain snow, fog or dark, nothing added to fill the space. Real worn materials: cast concrete with stains and board marks, thick dark steel with frost and rust at the joints, wind-packed snow, clear ice. Ordinary, still, lonely, a little frightening. Not symmetrical, not a crowded epic poster, not a painting, not a render: no glow around things, no sparks, no lens flare, no sharpened detail everywhere.
The faith's works look like a dam or a bunker, never like a castle or a church. {ring} Nobody is alive in the picture. Any dead soldier wears the same dress of an army that never existed: a long heavy grey quilted coat closed at the side, and a plain boxy helmet bent from flat steel plate with a flat top; rifles are short, square and stamped from sheet steel, without wood; trucks are slab-sided boxes with flat fronts. Nothing of it copies a real army of any past war. No letters, numbers, signs or flags anywhere.
"""
F = {}
for l in open(HERE+"/frames.txt", encoding="utf-8"):
    if l.count("|") >= 2: n, k, t = [x.strip() for x in l.split("|", 2)]; F[n] = (k, t)
def one(job):
    n, k = job; d = os.path.join(OUT, f"{n}_{k}"); os.makedirs(d, exist_ok=True); png = d+"/out.png"
    if os.path.exists(png): return f"HAVE {n}_{k}"
    look, text = F[n]; p = prompt(look, text); open(d+"/prompt.txt", "w", encoding="utf-8").write(p); t = time.time()
    refs = REF[look.split("+")[0]] + [r for x in look.split("+")[1:] for r in DES[x][1]]
    miss = [r for r in refs if not os.path.exists(r)]
    if miss: return f"FAIL {n}_{k} missing {miss}"
    try: r = subprocess.run([EXE, "exec", "--skip-git-repo-check", "-s", "workspace-write", "-C", d]+["--image="+x for x in refs]+["-"], input=p, capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=420)
    except subprocess.TimeoutExpired: return f"TIMEOUT {n}_{k}"
    ok = os.path.exists(png); log = r.stdout+"\n----\n"+r.stderr; open(d+"/log.txt", "w", encoding="utf-8").write(log)
    return f"{'OK' if ok else 'FAIL'} {n}_{k} {time.time()-t:.0f}s" + ("" if ok else " | "+("USAGE LIMIT" if "usage limit" in log else log[-300:]))
if __name__ == "__main__":
    loc = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-AppxPackage -Name OpenAI.Codex).InstallLocation"], capture_output=True, text=True).stdout.strip(); EXE = loc+r"\app\resources\codex.exe"
    jobs = [(a.split(":")[0], k) for a in sys.argv[2:] for k in range(1, int((a.split(":")+["2"])[1])+1)]
    with TP(8) as ex:
        for m in ex.map(one, jobs): print(m, flush=True)
