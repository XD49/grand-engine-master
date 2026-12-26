# python -B count.py: triangles of each block type, one alone and each one more in a row (mean of 12), standing on the ground
from blocks import *
T = [("Block", 0), ("Cast", 0), ("Slope", (z_, Y)), ("CastSlope", (z_, Y)), ("Half", 0), ("Slot", y_), ("Channel", 0), ("Grate", 0), ("Basin", "hot"), ("Pipe", 0), ("Stair", Y), ("Rubble", 0), ("Sheet", 0), ("Cloth", 0), ("Slit", 0), ("Bags", 0), ("Panel", 0)]
for t, a in T: n = lambda k: tris(Mesh({(x, 0, 0): (t, a) for x in range(k)}).run()); print(f"| {t} | {n(1)} | {(n(13)-n(1))/12:.0f} |")
