# blender -b --factory-startup -P render_density.py -- <out folder> [quick]
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from rig import *
O, *A = sys.argv[sys.argv.index("--")+1:]; CR = {3: (640, 250, 1280, 890), 10: (640, 380, 1280, 700), 25: (800, 460, 1120, 620)}
for kind in ("Steel", "Wood", "Stone") if "quick" not in A else ("Steel",):
    for tag in ("_40", "_80", "_160", "_40pt", "_80pt", "_160pt"):
        pt = tag.endswith("pt"); clear(); oldwall(kind, tag[:-2] if pt else tag, -2.2, 3, 2, pt); body(-.62, -.62, math.radians(12)); fire.location = (1.9, -1.35, .5)
        for d in (3, 10, 25):
            for lt in ("day", "night"):
                if pt and (d != 3 or lt == "night"): continue
                light(lt); look((0, -.1875-d, 1.6), (0, 0, 1.6 if d > 3 else 1.05)); shoot(f"{O}/{kind}{tag}_{d}_{lt}.png", CR[d])
