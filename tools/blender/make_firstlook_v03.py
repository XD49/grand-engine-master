# First look v03 grey boxes: the GM's lore notes on v02 (#22). Art Director, 2026-12-01.
# Same scenes as make_firstlook_v02.py / make_regionstrip.py, plus:
#   wilds        : a salt pan (white crust; the paint adds the faint green stain)
#   home_stalled : frost patches creeping in from the edge of the warm ring (radius ~34-60 m)
#   strip4_deep  : a frozen coolant lake (dull green-white ice) with an open, steaming centre
#   strip5_edge  : soot-snow drifts over the ground and banked against the walls and the gear
# Extras are added just before the render via a save hook, so the v02 scripts stay untouched.
# Run: blender -b --factory-startup --python tools/blender/make_firstlook_v03.py -- <wilds|night|deep|edge|all>
# Output: ArtSource/Concept/FirstLook/FL_<scene>_{grey,depth}_v03.png + .blend (never overwritten)
import math, os, sys, random
sys.path.insert(0, os.path.dirname(__file__))
import make_firstlook_v02 as F2
import make_regionstrip as RS
FL, V, R = F2.FL, F2.V, F2.R
F2.VER = "v03"

def flat(name, x, y, r, mat, z=0.02, n=20, h=0.03):
    V.obj(name, [R.p_cyl((x, y, z), (x, y, z + h), r, n)], mat)

def salt_pan():
    random.seed(7)
    flat("SaltPan", -16.0, 16.0, 7.5, "frost", h=0.04)
    for _ in range(10):                                         # ragged edge
        a = random.uniform(0, 2 * math.pi); d = random.uniform(6.0, 8.5)
        flat("SaltEdge", -16.0 + d * math.cos(a), 16.0 + d * math.sin(a), random.uniform(1.0, 2.2), "frost", h=0.04, n=8)

def frost_ring():
    random.seed(8)
    for _ in range(260):                                       # denser outside, thinning toward the engine
        r = 34.0 + 30.0 * random.random() ** 0.6; a = random.uniform(0, 2 * math.pi)
        flat("Frost", r * math.cos(a), r * math.sin(a), random.uniform(0.8, 2.6) * (r - 28) / 20, "frost", n=7)

def ice_lake():
    flat("IceLake", 14.0, 16.0, 8.0, "frost", h=0.06, n=24)
    flat("IceRim", 14.0, 16.0, 8.6, "rock", z=0.0, h=0.03, n=24)
    flat("OpenWater", 14.0, 16.0, 1.8, "pool", h=0.08, n=12)     # warm centre: open water, steam (painted)

def snow_drifts():
    random.seed(9)
    for _ in range(70):
        x, y = random.uniform(-45, 45), random.uniform(0, 70); s = random.uniform(1.5, 4.5)
        V.obj("Drift", [R.p_cyl((x, y, 0), (x, y, s * 0.25), s, 8, r2=s * 0.5)], "frost")
    for k in range(6):                                         # banked against the script walls
        x = -36 + k * 12; y = 18 + k * 3
        V.obj("WallDrift", [R.p_box((x - 1, y - 2.5, 0), (x + 9, y, 1.0))], "frost")
    V.obj("GearDrift", [R.p_cyl((6, 33, 0), (6, 33, 3.0), 11, 16, r2=7)], "frost")

EXTRA = {"wilds": salt_pan, "home_stalled": frost_ring, "strip4_deep": ice_lake, "strip5_edge": snow_drifts}
_save = F2.save
def save(sc, name, far):
    if name in EXTRA: EXTRA[name](); FL.eevee_mats()
    _save(sc, name, far)
F2.save = save

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "all"
    if arg in ("wilds", "all"): F2.wilds()
    if arg in ("night", "all"): F2.home("home_stalled", hot=False)
    if arg in ("deep", "all"): RS.deep()
    if arg in ("edge", "all"): RS.edge()
