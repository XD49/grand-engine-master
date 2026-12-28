# ART-CLIFF-3: top-row pieces for walls A, B, C and both ends, each with its own top line, and the lowest ledge opened. The same rock and the same shared ends as v02.
# blender -b --factory-startup -P top.py -- [all | shape <blend>]
import sys, os; H4 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H4+"/../v02", H4+"/../v04_ledge"]
import cliff2 as C, ledge as LG; from cliff2 import *; C.H0 = H4
LG.TOPS.update(A=[(-4, 0), (-3.4, -.45), (-1.6, -.75), (-1.4, .1), (.2, .45), (.4, .95), (1.7, .7), (1.9, .05), (3.2, -.2), (4, 0)],
               B=[(-4, 0), (-3.2, .5), (-2.0, .3), (-1.8, -.35), (.1, -.8), (1.9, -.55), (2.1, .15), (3.3, .5), (4, 0)],
               C=[(-4, 0), (-2.9, -.2), (-2.7, .55), (-1.2, .85), (-.2, .35), (0, -.3), (1.5, -.1), (2.6, .6), (3.5, .2), (4, 0)],
               L=[(-4, 0), (-2.9, -.3), (-1.5, -.45), (-1.3, .2), (.4, .5), (.6, -.15), (2.4, -.45), (3.3, .1), (4, 0)],
               R=[(-4, 0), (-3.1, .25), (-1.9, -.2), (-1.7, -.6), (.2, -.2), (.4, .35), (1.6, .1), (2.8, -.45), (4, 0)])
P = "Cliff_Steep_"; K0 = {k.split("Steep_")[1]: v for k, v in C.KIT.items()}
KIT = {P+"Top_"+n: dict(K0[n], top=t, crisp=1, seed=K0[n]["seed"]+100) for n, t in (("A", "A"), ("B", "B"), ("C", "C"), ("End_L", "L"), ("End_R", "R"))}
KIT[P+"Ledge_4b"] = dict(LG.KIT[P+"Ledge_6"], seed=45, floor=4.35, taper=3.9, lip=2.15, bite=.75, left=2.9, right=2.7, thin=(.4, 1.4), tilt=.13)
if __name__ == "__main__":
    C.PRE, C.BLEND, C.TRIS, C.DRAPE = "CliffTop", "CliffTop_v06.blend", 640, .22; C.KIT, C.SHEETS = KIT, [("Tops", ["Top_A", "Top_B", "Top_C", "Top_End_L", "Top_End_R", "Ledge_4b"])]
    C.main()
