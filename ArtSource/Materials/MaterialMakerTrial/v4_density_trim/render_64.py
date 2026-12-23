# blender -b --factory-startup -P render_64.py -- <out folder> [density] [seam] [rope]     (64 px per metre beside 80; the stone seam piece on a long wall; the rope close up)
import sys, os; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); exec(open(HERE+"/render_trim.py").read().split("for k in A or")[0]); A = A or ["density", "seam", "rope"]
CR = {3: (640, 250, 1280, 890), 10: (640, 380, 1280, 700), 25: (800, 460, 1120, 620)}
for kind in ("Steel", "Wood", "Stone") if "density" in A else ():
    for tag in ("80", "64", "pick"):
        clear(); newwall(kind, "Dry", -2.2, 3, 2, False) if tag == "pick" else oldwall(kind, "_"+tag, -2.2, 3, 2); body(-.62, -.62, math.radians(12)); fire.location = (1.9, -1.35, .5)
        for d in (3, 10, 25):
            for lt in ("day", "night"): light(lt); look((0, -.1875-d, 1.6), (0, 0, 1.6 if d > 3 else 1.05)); shoot(f"{O}/{kind}_{tag}_{d}_{lt}.png", CR[d])
for n, s in (("none", ()), ("4m", (3, 7)), ("1m", range(11))) if "seam" in A else ():      # 12 m wall, seam at 3.5 and 7.5 m, or at every joint
    clear(); newwall("Stone", "Dry", -6, 12, 2, True, 0., s); body(-1.2, -.75, math.radians(12)); fire.location = (2.2, -1.7, .5)
    for lt in ("day", "night"):
        light(lt); look((0, -7.2, 1.7), (0, 0, 1.0), 50); shoot(f"{O}/seam_{n}_front_{lt}.png", (0, 230, 1920, 800)); look((-6.6, -2.6, 1.7), (-1., 0, 1.0), 60); shoot(f"{O}/seam_{n}_along_{lt}.png", (200, 160, 1720, 960))
if "rope" in A:
    clear(); newwall("Wood", "Dry", 0, 3, 2, True, 0., (), ((1, 0),)); body(1.3, -.8, math.radians(12)); fire.location = (.9, -1.5, .5)
    for lt in ("day", "night"): light(lt); look((-.75, -1.9, 1.6), (.35, 0, 1.25), 60); shoot(f"{O}/rope_close_{lt}.png", CL); look((.2, -3.2, 1.6), (.8, 0, 1.05)); shoot(f"{O}/rope_3m_{lt}.png", (460, 200, 1560, 1000))
