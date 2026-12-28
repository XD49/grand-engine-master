# blender -b --factory-startup -P height11.py -- <out folder>      the step pieces at the swap, with the cliff's foot 0 to 40 m over the crash; same limit and same measure as v10_far/height10.py
import sys, os, math; A = sys.argv[sys.argv.index("--")+1:]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A[0]]; sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))]
import render11 as R11; from render11 import *
fp = R11.far_put; R11.far_put = lambda n, x=0, *a, **k: (fp if abs(x) < 20 else R8.put)(n, x, *a, **k)      # the outer columns stay near in both pictures: this short test wall has open ends, the real one does not
R(1920, 1080); DS, HS = [int(q) for q in os.environ.get("DS", "120,210").split(",")], (0, 20, 30, 40)
for lk in CR:
    for d, t in ((1, "Up"), (-1, "Down")):
        for far in (0, 1):
            scene(lk, d, far); air("game")
            for v, an in (("front", 90), ("side45", 45), ("side20", 20), ("side135", 135)):
                for D0 in DS:
                    a = math.radians(an); aim((-8-D0*math.cos(a), -D0*math.sin(a), 3), (0, 0, 12), 70)
                    for h in HS: lift(h); shoot(f"{OUT}/{lk}{t}_{v}_{D0}_{h}_{far}.png")
        for v in ("front", "side45", "side20", "side135"):
            for D0 in DS: print("STEP", lk, t, v, D0, "m |", " | ".join("foot %d: %.1f" % (h, change(*(f"{OUT}/{lk}{t}_{v}_{D0}_{h}_{f}.png" for f in (0, 1)))[2]) for h in HS), flush=True)
