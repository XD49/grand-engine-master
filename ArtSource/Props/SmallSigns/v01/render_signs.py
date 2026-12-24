# blender -b --factory-startup -P render_signs.py -- <out folder> [sign ...]      ART-SIGN-1 stills: close, and 40 / 80 / 120 m in the game's day fog, with a bare still for counting. Blender, not the game
import sys, os, math; HV = os.path.dirname(os.path.abspath(__file__)); AV = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HV, HV+"/../../SmallWreck/v01", HV+"/../../CrashPilot/v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AV[0]]
import render_pilot as RP; from render_pilot import *; import render_wreck as RW, signs
MT6 = RW.MT+[mat("BarkGrid_Frosted")]; CF = HV+"/../../CrashField"; WANT = {"CF_KitBag": "CF_KitBag", "CF_Crewman_Slumped": "CF_Crewman_Slumped", "CF_AmmoCase_Open": "CF_AmmoCase"}
with bpy.data.libraries.load(CF+"/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = list(WANT)
for o in b.objects: o.data.materials.clear(); o.data.materials.append(fogged(*[f"{CF}/v04_dirt/tex/{WANT[o.name]}_{k}.png" for k in ("A", "N", "MS")])); SRC[o.name] = o
def lay_(k, turn=0.):
    clear(); RW.ground_(); n0 = len(OBJ)
    if k:
        T, props, f = signs.make_g(k, MT6, sc.collection.objects.link); OBJ.extend(T)
        for n, p, t in props:
            if n == "FIRE":
                m0 = len(OBJ); RW.camp(*p)
                for o in OBJ[m0:]:
                    if o.type == "MESH" and "Ember" in o.name: o.hide_render = True
                    elif o.type == "MESH": q = o.data.materials[0].node_tree; b = q.nodes["Principled BSDF"]; l = b.inputs["Base Color"].links[0]; h = q.nodes.new("ShaderNodeHueSaturation"); h.inputs["Value"].default_value = .35; h.inputs["Saturation"].default_value = .4; q.links.new(l.from_socket, h.inputs["Color"]); q.links.new(h.outputs[0], b.inputs["Base Color"])
            else: o = SRC[n].copy(); o.parent = None; o.matrix_world = Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z"); sc.collection.objects.link(o); OBJ.append(o)
    Q = Matrix.Rotation(math.radians(turn), 4, "Z")
    for o in OBJ[n0:]: o.matrix_world = Q @ o.matrix_world
    bpy.context.view_layer.update()
def air2(k): RW.air_(k); sync(); [setattr(q, "default_value", 48.) for q in FOOT]
if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True); R(1920, 1080); K = AV[1:] or list(signs.SIGN)
    C = dict(wing=((-3.2, -5.0, 1.9), (.2, 0, 1.55)), chute=((-3.6, -6.8, 2.0), (.3, -.3, 2.3)), camp=((-2.6, -5.2, 2.0), (.0, -.1, .85)))
    for k in K:
        lay_(k); body(*dict(wing=(-1.9, -.4), chute=(-1.7, -.9), camp=(2.2, -1.0))[k], .4); air2("clear"); c, t = C[k]; aim(c, t, 60); shoot(f"{OUT}/{k}_close.png"); p = V(dict(wing=(.6, -1.0, .35), chute=(.95, -1.35, .45), camp=(-.1, -.5, .45))[k]); aim(p+V((.9, -2.6, 1.1)), p, 55); shoot(f"{OUT}/{k}_find.png")
    for d in (40, 80, 120):
        for k in [None]+K:
            for turn in (0, 90) if k else (0,): lay_(k, turn); air2("game"); aim((0, -d, 1.75), (0, 0, 2.6), 70); shoot(f"{OUT}/{k}_{d}_{turn}.png")
    import numpy as np
    for d in (40, 80, 120):
        a = px(f"{OUT}/None_{d}_0.png")
        for k in K:
            for t in (0, 90): q = a-px(f"{OUT}/{k}_{d}_{t}.png"); m = np.abs(q) >= 3; y, x = np.nonzero(m); print("COUNT", k, d, "m turned", t, "|", "nothing" if not len(y) else f"tall {np.ptp(y)+1} wide {np.ptp(x)+1} pixels {m.sum()} darker {q[m].mean():.0f}")
