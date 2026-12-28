"""The new enemy family, with Codex. python run.py <out_root> [--wait] <name[:tries]> ...
Uses the runner of HolyFoundry/v03; frames.txt here, own rules for the family. --wait: try again every 15 minutes while Codex is at its limit."""
import sys, os, time, subprocess
HERE = os.path.dirname(os.path.abspath(__file__)); V3 = os.path.abspath(HERE+"/../../HolyFoundry/v03"); sys.path.insert(0, V3)
import run as R
WAIT = "--wait" in sys.argv; ARGS = [a for a in sys.argv[2:] if a != "--wait"]
D = lambda *n: [HERE+f"/design_{x}.png" for x in n]
R.REF["sheet"] = D("enemy_frontier")
R.LOOK["sheet"] = "Flat soft daylight, no shadows to hide the shape. Behind and below everything only plain pale snow and pale fog, empty."
R.DES.update({"make": ("the make of the whole family: dark frosted cast steel, blank metal head without a face, toothed ring behind the head, torn cloak. Take the material and the manner, not the exact body", D("make")),
 "bare": ("the Bare one", D("bare")), "ram": ("the Ram", D("ram")), "bearer": ("the Bearer", D("bearer"))})
def prompt(look, text):
    look, *d = look.split("+"); n = sum(len(R.DES[x][1]) for x in d); what = "; ".join(R.DES[x][0] for x in d)
    keep = "" if d == ["make"] else " Keep to those designs."
    extra = f"The LAST {n} attached picture(s) show: {what}.{keep}\n" if d else ""
    first = "The first attached picture gives" if look == "sheet" else "The first two attached pictures give"
    return f"""Use your image generation tool to generate ONE image, landscape 16:9, and save it as out.png in the current folder. Do not write code to draw it; generate it with the image model. Reply with the saved file path only.

A film still that looks like a photograph of a real thing in a real place. {first} only the mood, the material and the dull colours; do not copy the people, buildings or painted style.

{text}
{extra}
{R.LOOK[look]}
{R.MOOD} Where the subject is huge it may feel huge: it may fill the frame or stand in a wide view, and give a feeling of awe. But it is still one subject, seen from one real camera position, off centre, in real weather, with one light; large parts stay plain, dark or lost in fog.
These machines are a fallen holy order: worn, dignified, sorrowful, every posture like a slow rite they still keep although its purpose is gone. Tattered cloth, pitted steel, old mends. Solemn and strange, never monstrous, never science fiction. They are our own design: not knights, no plate armour, no helmets with visors, no swords, no crowns.
Everything of this family was poured in a foundry: thick dark cast steel, rough sand-cast skin, few seams, frost in the hollows, rust at the joints. Heavy and simple. No thin wires, no small gadgets, no shiny panels, no glowing eyes, no muscles or anatomy; it must not look like a robot from any known film or game. Heads are plain metal without eyes, nose or mouth. A thin toothed ring stands upright behind the head only where the text above says so; nothing else in the picture has a ring, hoop or halo.
Realistic, still, quiet, patient, a little frightening. Not symmetrical, not a crowded epic poster, not a painting, not a render: no sparks, no lens flare. No living people. Any dead soldier wears the same dress of an army that never existed: a long heavy grey quilted coat closed at the side, and a plain boxy helmet bent from flat steel plate with a flat top; rifles are short, square and stamped from sheet steel, without wood; trucks are slab-sided boxes with flat fronts. Nothing of it copies a real army of any past war. No letters, numbers or signs anywhere.
"""
R.prompt = prompt; R.F.clear()
for l in open(HERE+"/frames.txt", encoding="utf-8"):
    if l.count("|") >= 2: n, k, t = [x.strip() for x in l.split("|", 2)]; R.F[n] = (k, t)
if __name__ == "__main__":
    R.OUT = os.path.abspath(sys.argv[1])
    loc = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-AppxPackage -Name OpenAI.Codex).InstallLocation"], capture_output=True, text=True).stdout.strip(); R.EXE = loc+r"\app\resources\codex.exe"
    jobs = [(a.split(":")[0], k) for a in ARGS for k in range(1, int((a.split(":")+["2"])[1])+1)]
    while WAIT:
        m = R.one(jobs[0]); print(time.strftime("%H:%M"), m, flush=True)
        if "USAGE LIMIT" not in m: break
        time.sleep(900)
    with R.TP(8) as ex:
        for m in ex.map(R.one, jobs): print(m, flush=True)
