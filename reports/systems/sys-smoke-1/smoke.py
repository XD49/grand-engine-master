# SYS-SMOKE-1: the smoke layer worked out by hand. All constants are stand-ins of the Systems Designer.
# Smoke in: MAKE m3 a second for each kW of flame. It lies under the roof and thickens downward.
# Out through a roof hole: OUT * area * sqrt(layer). Out under a door or mouth top: OUT * width * (depth under that top)^1.5
MAKE, OUT, FACE, KNEE = 0.08, 1.2, 1.6, 1.0
def run(name, area, high, kw, hole=0., doorw=0., doorh=0., wind=1.):
    d, t, dt, face = 0., 0., .05, None
    while t < 1800:
        z = high - d
        out = OUT*hole*d**.5 + (OUT*wind*doorw*max(0., doorh - z)**1.5 if doorw else 0.)
        d = min(high, max(0., d + (MAKE*kw - out)*dt/area)); t += dt
        if face is None and high - d < FACE: face = t
    z = high - d
    print(f"{name:58s} {kw:4.0f} kW  smoke hangs down to {z:4.2f} m  at his face after {'never' if face is None else str(round(face))+' s'}")
for kw in (4, 10, 20):
    run("closed room 4x4x3, no way out", 16, 3, kw)
    run("room 4x4x3, open doorway 1 wide 2 high", 16, 3, kw, doorw=1, doorh=2)
    run("room 4x4x3, one roof hole, door shut", 16, 3, kw, hole=1)
    run("room 4x4x3, two roof holes, door shut", 16, 3, kw, hole=2)
    run("hut 3x3x2, open doorway 1 wide to the roof", 9, 2, kw, doorw=1, doorh=2)
    run("hut 3x3x2, one roof hole, door shut", 9, 2, kw, hole=1)
    run("room 4x4x3, open doorway, storm blowing into it (half)", 16, 3, kw, doorw=1, doorh=2, wind=.5)
    run("lean-to 3x2x2, one long side open", 6, 2, kw, doorw=3, doorh=2)
    run("wreck nose 10x4x3.7, mouth 4 wide to the roof", 40, 3.7, kw, doorw=4, doorh=3.7)
    run("the same, storm blowing into the mouth (half)", 40, 3.7, kw, doorw=4, doorh=3.7, wind=.5)
    print()
