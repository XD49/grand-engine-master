# ART-CLIFF-4b: the two hand ways of v07 with a third flat rest in way B (about 5 m) and calmer paint: bare broken rock on the upright faces, snow on the treads.
# blender -b --factory-startup -P way9.py -- [all | shape <blend>]      Way A is the same rock as v07, only its picture changes.
import sys, os; H9 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H9+"/../v07_read"]
import way7 as W7; from way7 import *; C.H0 = H9
REST = [float(v) for v in os.environ.get("REST", "5.2,.1,2.9,2.8,1.35,1.75").split(",")]
KIT = dict(W7.KIT); KIT[P+"B1"] = dict(W7.KIT[P+"B1"], rests=[tuple(REST)], steps=[(-.3, 2.6, 2.2, .8, .9, .34, .03)])
os.environ.setdefault("MORE", "-.30"); os.environ.setdefault("WIDE", ".5")
if __name__ == "__main__":
    C.paint = W7.paint; C.PRE, C.BLEND, C.TRIS, C.DRAPE, C.STRIP, C.BAND, C.LOOK = "CliffRest", "CliffRest_v09.blend", 760, .5, W7.strip, .9, 1.6; C.KIT = KIT; C.SHEETS = [("A", ["Hand_A1", "Hand_A2", "Hand_A3"]), ("B", ["Hand_B1", "Hand_B2", "Hand_B3"])]
    C.EXTRA = ("Cones", {P+"Cone_A": lambda n: cone(n, "A"), P+"Cone_B": lambda n: cone(n, "B")}, paint_cone); C.main()
