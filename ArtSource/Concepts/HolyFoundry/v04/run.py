"""The story shift of 27 Dec, with Codex. python run.py <out_root> <name[:tries]> ...   Same route and look as v03; the people are workers, not soldiers."""
import sys, os, subprocess; from concurrent.futures import ThreadPoolExecutor as TP
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE+"/../v03"); sys.dont_write_bytecode = True
import run as r
old = r.prompt
def prompt(look, text):
    p = old(look, text); a = p.index("Nobody is alive in the picture."); b = p.index("No letters, numbers")
    return p[:a]+"Nobody is alive in the picture. The dead are ordinary workers, never soldiers: no helmets, no uniforms, no weapons, no war. They were not harmed: no blood, no wounds, nothing opened, nobody tied down; they are dry, frozen and very old, and shown with respect. No machine has a glowing chest, a glowing heart, a battery, a jar or an orb anywhere, and nothing glows inside a body or between two bodies. No glass tanks, no pods, no screens. No cross, altar, statue, throne or leader. Nothing copies a known film or game. "+p[b:]
r.DES["cradles"] = ("the two cradles: a narrow one for the person, a bigger one with the hollow of a steel body", [HERE+"/design_cradles.png"])
r.prompt = prompt; r.F.clear()
for l in open(HERE+"/frames.txt", encoding="utf-8"):
    if l.count("|") >= 2: n, k, t = [x.strip() for x in l.split("|", 2)]; r.F[n] = (k, t)
if __name__ == "__main__":
    r.EXE = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-AppxPackage -Name OpenAI.Codex).InstallLocation"], capture_output=True, text=True).stdout.strip()+r"\app\resources\codex.exe"
    jobs = [(a.split(":")[0], k) for a in sys.argv[2:] for k in range(1, int((a.split(":")+["2"])[1])+1)]
    with TP(6) as ex:
        for m in ex.map(r.one, jobs): print(m, flush=True)
