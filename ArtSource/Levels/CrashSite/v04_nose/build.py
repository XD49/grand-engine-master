# ART-NOSE-1: the v03 crash site with ONE change: the snow wedge in the nose's open end stops 1.40 m short of the right wall (snow from 2 cm up, on the model) (seen from outside, looking in, the wall by the wood pile).
#   blender -b --factory-startup -P build.py       runs ../v03_drifts/drifts.py with the change; writes CrashSite_v04.fbx, CrashDrifts_col.fbx, CrashSite_v04.blend here
import os, sys; H = os.path.dirname(os.path.abspath(__file__)); D3 = os.path.join(H, "..", "v03_drifts"); sys.path.insert(0, D3); sys.dont_write_bytecode = True
s = open(os.path.join(D3, "drifts.py"), encoding="utf8").read()
def r(a, b): global s; assert s.count(a) == 1, a; s = s.replace(a, b)
r("side, H=1.55, sill=.42):", "side, H=1.55, sill=.42, low=(-3.3, -1.9)):"); r("float(sm(-3.3, -1.9, t))", "float(sm(*low, t))")
r('mouth("BERM_Wedge_Nose_Open", "HULL_Nose", 0, -1, 1)', 'mouth("BERM_Wedge_Nose_Open", "HULL_Nose", 0, -1, 1, low=(-.8, .5))')      # t = across the opening; the right wall stands at -2.2
r('"CrashSite_v03.fbx"', '"CrashSite_v04.fbx"'); r('H+"/CrashSite_v03.blend"', 'H+"/CrashSite_v04.blend"')
exec(compile(s, "drifts.py", "exec"), {"__file__": os.path.abspath(__file__), "__name__": "v04"})
