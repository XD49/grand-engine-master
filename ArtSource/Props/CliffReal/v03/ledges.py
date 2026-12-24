# blender -b --factory-startup -P ledges.py      the v02 ledge check on the v03 band (same test, same limits)
import os; H3 = os.path.dirname(os.path.abspath(__file__)); s = open(H3+"/../v02/ledges.py", encoding="utf-8").read()
for a, b in (('H = os.path.dirname(os.path.abspath(__file__))', 'H = H3'), ('H+"/Lumps_v02.blend"', 'H+"/../v02/Lumps_v02.blend"'), ('and not n.endswith(("_Mid", "_Far"))', 'and not n.endswith("_Far")'), ('for e in ("", "_Snow"): v, f = D["Rock_"+o["lump"]+e]', 'for e in ("", "_Snow"): v, f = D["Rock_"+o["lump"]+e+o["mesh"]]')): assert s.count(a) == 1, a; s = s.replace(a, b)
exec(s)
