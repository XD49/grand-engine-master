# ART-CLIFF-1f: the two hand ways of v09 with a notch twice as deep and wide in the top row, the far sign tested in v12_sign. blender -b --factory-startup -P way13.py -- [all | shape <blend>]
# Only A3 and B3 change shape. Rows 1 and 2 are the same rock, but all six share the new pictures. The cones stay as they were (v09_rest).
import sys, os; H13 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H13+"/../v09_rest"]
import way9 as W9; from way9 import *; C.H0 = H13
LG.TOPS["NA2"] = [(-4, 0), (-3.5, .35), (-3.1, .15), (-2.8, -2.4), (-2.5, -3.9), (2.1, -4.1), (2.5, -2.3), (3.0, -1.0), (3.2, .3), (3.6, .2), (4, 0)]
LG.TOPS["NB2"] = [(-4, 0), (-3.6, -.1), (-3.0, .25), (-2.7, -1.8), (-2.3, -3.8), (2.3, -4.0), (2.9, -2.4), (3.2, .3), (3.6, .4), (4, 0)]
KIT = dict(W9.KIT)
KIT[P+"A3"] = dict(W9.KIT[P+"A3"], top="NA2", steps=[])                        # one ledge at 1.65 m, then the notch floor at about 4 m
KIT[P+"B3"] = dict(W9.KIT[P+"B3"], top="NB2", steps=[(.6, 1.9, 2.45, .7, .8, .20, .04)])
if __name__ == "__main__":
    C.paint = W7.paint; C.PRE, C.BLEND, C.TRIS, C.DRAPE, C.STRIP, C.BAND, C.LOOK = "CliffNotch", "CliffNotch_v13.blend", 760, .5, W7.strip, .9, 1.6; C.KIT = KIT; C.SHEETS = [("A", ["Hand_A1", "Hand_A2", "Hand_A3"]), ("B", ["Hand_B1", "Hand_B2", "Hand_B3"])]
    if C.MODE != "all": C.EXTRA = ("Cones", {P+"Cone_A": lambda n: cone(n, "A"), P+"Cone_B": lambda n: cone(n, "B")}, paint_cone)
    C.main()
