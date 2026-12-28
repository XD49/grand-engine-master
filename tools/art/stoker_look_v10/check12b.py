# MOB-RIG-3 checks on the saved v12b rig, v11c day grade: (a) open, empty, cold basket (heat 0, embers + fuel hidden) and the same hot for comparison; (b) feed pose frame 61.
import bpy, math, sys, os
from mathutils import Vector, Quaternion
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v10/check12.py").read().split("D = OB[\"core_drum\"]")[0].replace('o.name == "core_drum"', "False"))
OUT = sys.argv[sys.argv.index("--") + 1]
D = OB["core_drum"]; TO = OB["torso"]; EM, FU = OB["core_embers"], OB["core_fuel"]; H = bpy.data.materials["c12_embers"].node_tree.nodes["heat"].outputs[0]
dact = D.animation_data.action; D.animation_data.action = None; D.rotation_mode = "QUATERNION"
def drum(deg): D.rotation_quaternion = Quaternion(D["rest_q"]) @ Quaternion(Vector((0, 0, 1)), math.radians(deg)); upd()
sc.frame_set(1); drum(100); n = (D.matrix_world.to_3x3() @ Vector((0, 1, 0))).normalized(); c = D.matrix_world @ Vector((-0.124, 0.04, 0))
eye = c + n * 0.85 + Vector((0, -0.75, 0.42)); pts = [p for p in wv([TO, D, EM, FU]) if p.z > 0.5]
H.default_value = 0.0; EM.hide_render = FU.hide_render = True; sc.frame_set(1); drum(100); shot("v12b_empty_cold", eye, c, pts)
H.default_value = 1.0; EM.hide_render = FU.hide_render = False; sc.frame_set(1); drum(100); shot("v12b_full_hot", eye, c, pts)
D.animation_data.action = dact; sc.frame_set(61); upd()
P = wv([o for o in OB if o.type == "MESH" and o.visible_get() and not o.name.startswith("Plane")])
shot("v12b_feed", (-1.3, -1.6, 1.25), (0.0, 0.0, 0.6), P)
shot("v12b_feed_side", (0.4, -2.0, 1.3), (0.0, 0.0, 0.6), P)
