"""The scout tower, with Codex. python run.py <out_root> <name[:tries]> ...   Route and look of HolyFoundry/v03, rules on people and glow of v04."""
import sys, os, subprocess; from concurrent.futures import ThreadPoolExecutor as TP
sys.dont_write_bytecode = True; HERE = os.path.dirname(os.path.abspath(__file__)); H = HERE+"/../../HolyFoundry"; sys.path.insert(0, H+"/v03")
import run as r, importlib.util as iu
s = iu.spec_from_file_location("v4", H+"/v04/run.py"); s.loader.exec_module(iu.module_from_spec(s)); base = r.prompt
def prompt(look, text):
    p = base(look, text); return p.replace("The dead are ordinary workers, never soldiers", "The tower must not look like a prison camp's guard tower, a lighthouse, a radio mast or any tower of a known film or game. Any searching light is plain cold WHITE, never orange. The dead are ordinary workers, never soldiers")
r.prompt = prompt; r.F.clear()
r.REF["nightw"] = r.REF["night"]; r.LOOK["nightw"] = "Night, dark slate blue-grey, not bright blue. The snow holds a little sky light, so the shape of the subject is still easy to read. One light only: the lookout's searching lamp, plain cold white, the brightest thing. No warm or orange light anywhere, even though the attached pictures have one."
r.REF["nightd"] = r.REF["night"]; r.LOOK["nightd"] = r.LOOK["nightw"].replace("the brightest thing.", "the brightest thing. Far below or behind there may be one small dull orange glow from the foundry's own work.").replace("No warm or orange light anywhere, even though the attached pictures have one.", "")
r.DES["tower"] = ("the scout tower", [HERE+"/design_tower.png"]); r.DES["top"] = ("the top of the scout tower with its lookout machine", [HERE+"/design_top.png"])
r.DES["compound"] = ("the walled daughter foundry on the plain", [HERE+"/../../WorldStatus/v01/N1_compound.png"])
for l in open(HERE+"/frames.txt", encoding="utf-8"):
    if l.count("|") >= 2: n, k, t = [x.strip() for x in l.split("|", 2)]; r.F[n] = (k, t)
if __name__ == "__main__":
    r.EXE = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-AppxPackage -Name OpenAI.Codex).InstallLocation"], capture_output=True, text=True).stdout.strip()+r"\app\resources\codex.exe"
    jobs = [(a.split(":")[0], k) for a in sys.argv[2:] for k in range(1, int((a.split(":")+["2"])[1])+1)]
    with TP(6) as ex:
        for m in ex.map(r.one, jobs): print(m, flush=True)
