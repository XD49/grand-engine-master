# blender -b --factory-startup -P render_trail.py -- <out>      the six torn pieces at 9 m and at 50 m. Blender, not the game
import sys, os; HT_ = os.path.dirname(os.path.abspath(__file__)); p = HT_+"/render_plane.py"; __file__ = p; src = open(p, encoding="utf8").read(); exec(compile(src[:src.index('if __name__ == "__main__":')], p, "exec"), globals()); import trail
R(1920, 1080)
for k, (n, f) in trail.ALL6.items() if 'scatter' not in AP else ():
    s, T = f(); q = [T @ V(v) for v in s.v]; print("TRAIL", k, "over the snow %.1f m, wide %.1f, tris %d" % (max(v.z for v in q), max(v.x for v in q)-min(v.x for v in q), sum(len(F)-2 for F in s.F)))
    for d, a in ((9, "clear"), (50, "clear"), (50, "game")):
        clear(); floor_(); put(s, T); d == 9 and [setattr(body(-3.6, -.6, 1.2).location, "z", 0)]; air(a); fogsync(); sun.data.energy = 2.3; sc.view_settings.exposure = -.75; persp((0, -d, 1.7+(.5 if d == 9 else 0)), (0, 0, 1.5), 70); shoot(f"{OUT}/{k}_{d}_{a}.png")
for k, (n, f) in trail.SCATTER.items() if "scatter" in AP else ():
    s, T = f(); q = [T @ V(v) for v in s.v]; print("TRAIL", k, "over the snow %.1f m, wide %.1f, lowest %.1f, tris %d" % (max(v.z for v in q), max(v.x for v in q)-min(v.x for v in q), min(v.z for v in q), sum(len(F)-2 for F in s.F)))
    for d, a, y in ((9, "clear", 0), (40, "clear", 0), (80, "game", 0), (60, "clear", 90), (60, "clear", 0)):
        clear(); floor_(); put(s, trail.RZ(y) @ T); d == 9 and [setattr(body(-4.6, -.6, 1.2).location, "z", 0)]; air(a); fogsync(); sun.data.energy = 2.3; sc.view_settings.exposure = -.75; persp((0, -d, 1.7+(.5 if d == 9 else 0)), (0, 0, 1.5), 70); shoot(f"{OUT}/{k}_{d}_{y}.png")
