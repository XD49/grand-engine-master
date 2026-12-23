# ART-HUD-3: the taller, narrower gun block with the injector inside, two ways.   python pieces4.py <map folder> [names]
# Same metal code as v03 (approved 12-23).  Columns are the grid's own: 75 px steps from the right edge.  Top = 930, the state row's line.
import sys, os; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.append(HERE+"/../v03"); sys.path.append(HERE+"/../v02")
from pieces import *
def inj(p, x, y): well(p, x, y, 63, 63, 1.2, .40, 1., 4, .14)
def gun_step():                                                          # A, the sketch: 219 x 150 at 1701, 930.  Injector in the lower left step, gun over rounds beside it
    p = Piece(219, 150, 24, 23); p.up(p.cb(75, 0, 144+FAR, 150+FAR, 7), 9, 2.4); p.up(p.cb(0, 75, 90, 75+FAR, 7), 9, 2.4)
    [p.up(p.cb(x, y, w, 5.4, 1.5), z, 1.3) for x, y, w, z in ((76, .3, 86, 11.3), (164, .3, 55+FAR, 11), (1, 75.3, 73, 11), (81, 75.3, 138+FAR, 11.2))]; p.weld(163, .8, 163, 5.2, 1.2)
    inj(p, 6, 81); well(p, 81, 6, 132, 69, 1., .40, 1., 4, .5); p.calm(83, 8, 128, 58, .22); p.louvre(88, 53, 40, 3, 5.4, .7); p.window(81, 81, 132, 63, 3.2, 6, 3.6); p.calm(98, 85, 110, 55, .1, 8)
    p.weld(75.5, 92, 75.5, 128, 1.2); p.weld(78, 20, 78, 40, 1.)
    for x, y, k in ((78, 52, "hex"), (216, 14, "slot"), (216, 66, "hex"), (216, 118, "allen"), (3, 88, "slot"), (3, 138, "hex"), (36, 147, "rivet"), (147, 147.4, "rivet"), (120, 3, "rivet"), (190, 3, "gone")): p.bolt(x, y, 2.4, 1.7, False, k)
    p.grind(8); p.ice(.85, 1.6); return p
def gun_strip():                                                         # B: 144 x 150 at 1776, 930.  Injector strip on top, gun, rounds
    p = Piece(144, 150, 24, 29); plate(p, 144, 150, r=FAR, b=FAR); [p.up(p.cb(x, y, w, 5.4, 1.5), z, 1.3) for x, y, w, z in ((1, .3, 60, 11.3), (63, .3, 81+FAR, 11), (1, 33.3, 143+FAR, 10.8), (1, 81.3, 143+FAR, 11))]; p.weld(62, .8, 62, 5.2, 1.2)
    well(p, 6, 6, 72, 27, 1., .40, 1., 3, .16); p.window(81, 7.5, 57, 24, 3., 4, 2.6); p.calm(84, 9, 51, 20, .08, 3)
    well(p, 6, 39, 132, 42, 1., .40, 1., 4, .4); p.calm(8, 40, 128, 39, .22); p.window(6, 87, 132, 57, 3.2, 6, 3.2); p.calm(24, 90, 110, 51, .1, 8)
    for x, y, k in ((3, 20, "hex"), (3, 60, "slot"), (3, 116, "hex"), (141, 20, "slot"), (141, 60, "hex"), (141, 116, "allen"), (72, 147.4, "rivet"), (36, 3, "rivet"), (104, 3, "gone"), (100, 36, "rivet")): p.bolt(x, y, 2.3, 1.6, False, k)
    p.weld(20, 84, 44, 84, 1.); p.grind(6); p.ice(.85, 1.6); return p
def injector_corner():                                                   # no gun in hand, both ways: 75 x 75 at 1845, 1005
    p = Piece(75, 75, 24, 51); plate(p, 75, 75, r=FAR, b=FAR); strap(p, ((1, 40, .3), (43, 32+FAR, 0))); inj(p, 6, 6)
    for x, y, k in ((3, 14, "hex"), (3, 62, "slot"), (72, 38, "hex"), (38, 72, "rivet")): p.bolt(x, y, 2.3, 1.6, False, k)
    p.grind(3); p.ice(.85, 1.6); return p
def clock_insert(): p = Piece(63, 25, 10, 77); p.up(p.rb(0, 0, 63, 25, 3), 6, 1.8); p.window(4, 4, 55, 17, 3., 3, 2.4); p.calm(6, 5, 51, 15, .08, 3); p.grind(1); return p       # the countdown inside the injector's place
if __name__ == "__main__":
    O, *N = sys.argv[1:]; os.makedirs(O, exist_ok=True)
    for f in (gun_step, gun_strip, injector_corner, clock_insert):
        if N and f.__name__ not in N: continue
        p = f().maps(); p.save(f"{O}/{f.__name__}.npz"); print(f.__name__, p.sh, round(float(p.H.max()), 1), bool(np.isnan(p.C).any() or np.isnan(p.H).any()), flush=True)
