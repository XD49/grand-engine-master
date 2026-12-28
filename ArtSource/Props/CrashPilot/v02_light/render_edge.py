# what the player sees first with his head over the cliff's edge at the hand way: mast, cloth and the dead pilot in his seat.   blender -b --factory-startup -P render_edge.py -- <out folder>
import sys, os; HL = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HL+"/../v01"]
from render_pilot import *
R(1600, 900); li, p = scene("Seat", 1, 0)
for y in range(8, 25, 2): print("PATH", y, round(top(-8.2, y)-UP, 2))
for t, y in (("e1", 11.), ("e2", 14.), ("e3", 18.)):                                      # he comes out of the notch and walks inland up its dip
    c = V((-8.2, y, top(-8.2, y)+1.75)); print("EDGE", t, "to him", round((c-p).length, 1)); air("game"); sync(); aim(c, V((-2.2, 9.8, p.z+1.6)), 70); shoot(f"{OUT}/{t}.png")
