# Reads the FBX files as Unity does (Unity turns x round) and prints every part's place, turn and size.
#   blender -b --factory-startup -P check_fbx.py
import sys, os, glob
import addon_utils; addon_utils.enable("io_scene_fbx")
from io_scene_fbx import parse_fbx
for f in sorted(glob.glob(os.path.join(os.path.dirname(os.path.abspath(__file__)), "*.fbx"))):
    e, _ = parse_fbx.parse(f); top = {c.id: c for c in e.elems}; geo = {}; mod = {}; con = []
    unit = [p.props[4] for g in top[b"GlobalSettings"].elems for p in g.elems if p.props[0] == b"UnitScaleFactor"][0]
    for o in top[b"Objects"].elems:
        if o.id == b"Geometry": geo[o.props[0]] = [c.props[0] for c in o.elems if c.id == b"Vertices"][0]
        if o.id == b"Model":
            q = {p.props[0]: list(p.props[4:7]) for c in o.elems if c.id == b"Properties70" for p in c.elems}
            mod[o.props[0]] = (o.props[1].split(b"\0")[0].decode(), q)
    for c in top[b"Connections"].elems: con.append(c.props[1:3])
    par = dict(con); print("FBX", os.path.basename(f), "unit", unit)
    for i, (n, q) in mod.items():
        k = unit/100; t = q.get(b"Lcl Translation", [0, 0, 0]); r = q.get(b"Lcl Rotation", [0, 0, 0]); s = q.get(b"Lcl Scaling", [1, 1, 1]); g = [geo[a] for a, b in con if a in geo and b == i]
        line = f"  {n:18s} parent {mod.get(par.get(i), ('-',))[0]:8s} at ({-t[0]*k:.3f} {t[1]*k:.3f} {t[2]*k:.3f}) turn {[round(v,2) for v in r]} scale {[round(v,3) for v in s]}"
        if g: P = g[0]; line += " mesh " + " ".join(f"{a}[{min(sg*v for v in P[j::3])*s[j]*k:.3f} {max(sg*v for v in P[j::3])*s[j]*k:.3f}]" for j, a, sg in ((0, "x", -1), (1, "y", 1), (2, "z", 1)))
        print(line)
