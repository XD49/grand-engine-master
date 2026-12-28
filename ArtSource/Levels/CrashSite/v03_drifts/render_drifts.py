# blender -b --factory-startup -P render_drifts.py -- <out folder> [quick]     the drifts beside the hulls on white snow ground: the game's 70 degree view, day fog and firelight. Hulls stand 25 cm deep, as in the game. Eevee.
import sys, os, math; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"); from rig import *
A = sys.argv[sys.argv.index("--")+1:]; OUT = A[0]; os.makedirs(OUT, exist_ok=True); sc.eevee.taa_render_samples = 16 if len(A) > 1 else 64
def site(f):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=H+f); new = [o for o in bpy.data.objects if o not in before]
    for o in new:
        if o.type != "MESH": continue
        n = o.name.split(".")[0]; o.data.materials.clear(); o.data.materials.append(MATS["snow"] if n.startswith("BERM") else flat("scorch", (.012, .012, .014)) if n.startswith("SCORCH") else flat("steel", (.075, .08, .09)))
        if n.startswith(("HULL", "MRK_Mid", "MRK_Tail", "WING_Stub", "ENG_Stub", "DEB_Mid", "DEB_Tail")): o.location.z -= .25
    return new
R = lambda x, y: (setattr(sc.render, "resolution_x", x), setattr(sc.render, "resolution_y", y)); R(1600, 900); W = lambda n, x, y, z=0: D[n].matrix_world @ V((x, y, z))
for f, tag in (("/CrashSite_v03.fbx", "new"),)+(() if len(A) > 1 else (("/../v02b_faces/CrashSite_v02.fbx", "old"),)):
    new = site(f); D = {o.name.split(".")[0]: o for o in new}; bpy.context.view_layer.update(); light("day")
    man = body(37, 31.5, 2); man.location.z = 0; look((38.5, 22.5, 2.1), (28.5, 34, 1.4)); shoot(f"{OUT}/nose_{tag}.png")
    if tag == "old": break
    look((29.5, 43.5, 2.1), (22.8, 37.5, 1.0)); shoot(OUT+"/nosetip.png")
    look((7, -53, 2.2), (15, -38, 1.0)); shoot(OUT+"/tail.png"); look((13, -23.5, 1.9), (16.4, -35, 1.4)); shoot(OUT+"/tailmouth.png")
    man.location = (22.2, 5.5, 0); look((22.5, -3, 1.9), (26.8, 9, .5)); shoot(OUT+"/crest.png"); man.location = (3.6, -2.4, 0); look((1.2, -6.5, 1.9), (10, 1.5, 1.4)); shoot(OUT+"/hold.png"); look(W("HULL_Mid", 22.5, 2.5, 2.1), W("HULL_Mid", 13, 0, 1.4)); shoot(OUT+"/holdfront.png")
    look((8, -14, 1.9), (13, -3, .8)); shoot(OUT+"/trail.png")
    fire.location = (7.2, -2.4, .7); light("night", 420); look((1.2, -6.5, 1.9), (10, 1.5, 1.4)); shoot(OUT+"/hold_night.png"); fire.location = (24.24, 27.0, .7); man.location = (25.6, 26.4, 0); look((28.5, 19.5, 2), (23, 32, 1.4)); shoot(OUT+"/nose_night.png"); clear()
    for o in new: bpy.data.objects.remove(o)
