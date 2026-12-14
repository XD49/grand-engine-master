# PACK-3 option C on the robot: the v12b Stoker with its core drum as now, and squashed front-to-back to ~11 cm (mock-up, rig file untouched). v11c day look.
import bpy, math, sys, os
from mathutils import Vector
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v10/check12.py").read().split("D = OB[\"core_drum\"]")[0])
OUT = sys.argv[sys.argv.index("--") + 1]
D = OB["core_drum"]; TO = OB["torso"]; sc.frame_set(1)
D.animation_data.action = None
from mathutils import Quaternion
D.rotation_mode = "QUATERNION"; D.rotation_quaternion = Quaternion(D["rest_q"]); upd()
ALL = [o for o in OB if o.type == "MESH" and not o.name.startswith("Plane")]
for k, s in (("now", 1.0), ("shallow", 0.48)):
    D.scale = (1, s, 1); upd()
    dp = wv([D]); tp = [p for p in wv([TO]) if abs(p.z - 0.71) < 0.15 and abs(p.x) < 0.15]
    print("OUT", k, "drum depth cm", round((max(p.y for p in dp) - min(p.y for p in dp)) * 100, 1), "in front of the chest cm", round((min(p.y for p in tp) - min(p.y for p in dp)) * 100, 1))
    shot(f"robot_{k}_front", (-0.75, -1.45, 1.05), (0.0, -0.1, 0.72), wv([TO, D]))
    shot(f"robot_{k}_side", (1.8, -0.1, 0.75), (0.0, -0.1, 0.7), wv([TO, D]))
