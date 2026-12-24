# blender -b --factory-startup -P height10.py -- <out folder>      where can the swap not be seen, with the cliff's foot 0, 20, 30 and 40 m over the crash?
# A 260 m wall, straight on and from the side. Every piece farther than D from the eye is a far piece, the rest near, as in the game; compared with near pieces everywhere
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../v13_notch"]; sys.argv = sys.argv[:sys.argv.index("--")+2]+["height"]; import foot13; from foot13 import *; import render10 as R10
R(1920, 1080); DS = [int(q) for q in os.environ.get("DS", "120,150,180,210").split(",")]; HS = (0, 20, 30, 40); EYE = [None, 0]
def eye(v, d):
    if v == "front": return (-14, -d, 3), (-6, 0, 12)
    a = math.radians(int(v[4:])); return (-20-d*math.cos(a), -d*math.sin(a), 3), (-10, 0, 12)
def mix(n, x=0, y=0, z=0, lay=False):
    e, d = EYE; go = e and math.hypot(x-e[0], y-e[1]) >= d-.5 and "Cliff_"+n+"_Far" in D; R10.near_put(n+"_Far" if go else n, x, y, z, lay)
R8.put = mix
def lay(e, d): clear(); EYE[:] = [e, d]; R8.scene("A"); air("game")
VS = ("front", "side20", "side45"); lay(None, 0)
def shots(tag, vs, ds):
    for v in vs:
        for d in ds:
            e, t = eye(v, d); aim(e, t, 70)
            for h in HS: lift(h); shoot(f"{OUT}/{v}_{d}_{h}_{tag}.png")
shots("near", VS, DS)
for v in VS:
    for d in DS: lay(eye(v, d)[0], d); shots("far", (v,), (d,))
for v in VS:
    for h in HS: print("HEIGHT", v, "foot", h, "|", " | ".join("%d m: %.1f" % (d, change(f"{OUT}/{v}_{d}_{h}_near.png", f"{OUT}/{v}_{d}_{h}_far.png")[2]) for d in DS))
