# SYS-SMOKE-1: the smoke layer worked out by hand. All constants are stand-ins of the Systems Designer.
# Smoke in: MAKE m3 a second for each kW of flame. It lies under the roof and thickens downward.
# Out through a roof hole: OUT * area * sqrt(layer). Out under a door or mouth top: OUT * width * (depth under that top)^1.5
# MAKE is TUNED so that one 1 x 1 m hole carries a two-log fire in a 3 m room (it was 0.08 in the first version, sent back by the Checker).
MAKE, OUT, FACE = 0.015, 1.2, 1.6
def run(name, area, high, kw, hole=0., doorw=0., doorh=0., wind=1., slitw=0., slith=0.):
    d, t, dt, face = 0., 0., .05, None
    while t < 1800:
        z = high - d
        out = OUT*hole*d**.5 + (OUT*wind*doorw*max(0., doorh - z)**1.5 if doorw else 0.)
        out += OUT*wind*slitw*(d**1.5 - max(0., d - slith)**1.5)  # a slit of height slith right under the roof
        d = min(high, max(0., d + (MAKE*kw - out)*dt/area)); t += dt
        if face is None and high - d < FACE: face = t
    z = high - d
    print(f"{name:58s} {kw:4.0f} kW  smoke hangs down to {z:4.2f} m  at his face after {'never' if face is None else str(round(face))+' s'}")
for kw in (12, 45, 60):
    run("closed room 4x4x3, no way out", 16, 3, kw)
    run("room 4x4x3, open doorway 1 wide 2 high", 16, 3, kw, doorw=1, doorh=2)
    run("the same, storm blowing into it (half)", 16, 3, kw, doorw=1, doorh=2, wind=.5)
    for n in (1, 2): run(f"room 4x4x3, {n} roof hole(s), door shut", 16, 3, kw, hole=n)
    run("hut 3x3x2, one roof hole, door shut", 9, 2, kw, hole=1)
    run("lean-to 3x2x2, one long side open", 6, 2, kw, doorw=3, doorh=2)
    print()
for kw in (8, 12, 45):
    for w in (1, .5):
        run(f"wreck nose, before the inner wall, wind {w}", 18, 3.8, kw, doorw=4, doorh=3.8, wind=w)
        run(f"wreck nose, room behind the inner wall, wind {w}", 20, 3.5, kw, doorw=1.4, doorh=2.1, wind=w)
    print()
print("the back room with an opening right under the roof (all level)")
for kw in (12, 45):
    for w in (1, .5):
        run(f"the model's own slit, 2.6 wide 0.12 high, wind {w}", 20, 3.5, kw, doorw=1.4, doorh=2.1, wind=w, slitw=2.6, slith=.12)
        run(f"a torn gap 1.4 wide, doorway to roof, wind {w}", 20, 3.5, kw, doorw=1.4, doorh=3.5, wind=w)
print()
print("spare: how many times MAKE may grow before smoke is at his face")
for n, a, h, k, o in (("3 m room, one hole, two logs", 16, 3, 45, dict(hole=1)), ("3 m room, one hole, four logs", 16, 3, 60, dict(hole=1)), ("2 m hut, one hole, two logs", 9, 2, 45, dict(hole=1)),
                      ("lean-to, two logs", 6, 2, 45, dict(doorw=3, doorh=2)), ("hull back room, thin wood, storm, no slit", 20, 3.5, 12, dict(doorw=1.4, doorh=2.1, wind=.5)),
                      ("hull back room, thin wood, storm, slit counts", 20, 3.5, 12, dict(doorw=1.4, doorh=2.1, wind=.5, slitw=2.6, slith=.12))):
    z = FACE; d = h - z; g = lambda x: max(0., x)**1.5; w = o.get("wind", 1.)
    out = OUT*o.get("hole", 0)*d**.5 + OUT*w*o.get("doorw", 0)*g(o.get("doorh", 0) - z) + OUT*w*o.get("slitw", 0)*(d**1.5 - g(d - o.get("slith", 0)))
    print(f"  {n:46s} {out/(0.015*k):.1f} times")
print()
print("how much smoke each kW may give before one hole fails (room 4x4x3), and the hull's back room at 12 kW in a storm")
for MAKE in (.01, .015, .02, .03, .04, .08):
    print("MAKE", MAKE); run("  one hole, two logs", 16, 3, 45, hole=1); run("  one hole, four logs", 16, 3, 60, hole=1); run("  hull back room, storm", 20, 3.5, 12, doorw=1.4, doorh=2.1, wind=.5)
