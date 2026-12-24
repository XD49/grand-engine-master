# ART-PILOT-1: hang the suit and the boots on the player's skeleton, test them in five clips, export one skinned FBX.
#   blender -b --factory-startup -P fit_suit.py -- <picture folder>
# The suit hides the zones Torso, Hips, UpperArm, ForeArm, UpperLeg, LowerLeg; the boots hide Foot. Head and hands stay the body's own.
import bpy, sys, os, math
from mathutils import Vector as V
HP = os.path.dirname(os.path.abspath(__file__)); CH = HP+"/../../../Characters/BaseMesh"; OUT = sys.argv[sys.argv.index("--")+1]; os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.open_mainfile(filepath=CH+"/v03_zones/Mannequin_v03_zoned.blend"); sc = bpy.context.scene; arm = next(o for o in sc.objects if o.type == "ARMATURE"); Z = {o.name: o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")}
with bpy.data.libraries.load(HP+"/CrashPilot_v01.blend") as (a, b): b.objects = ["PL_FlightSuit", "PL_FlightBoots"]
G = list(b.objects); dg = bpy.context.evaluated_depsgraph_get(); bone = {b.name for b in arm.data.bones}
B = []                                                               # body surface: corner places and weights, in world space, T pose
for n, o in Z.items():
    nm = [g.name for g in o.vertex_groups]; W = [{nm[g.group]: g.weight for g in v.groups if nm[g.group] in bone} for v in o.data.vertices]; o.data.calc_loop_triangles(); P = [o.matrix_world @ v.co for v in o.data.vertices]
    for t in o.data.loop_triangles: B.append((n, [P[i] for i in t.vertices], [W[i] for i in t.vertices]))
from mathutils.bvhtree import BVHTree; from mathutils.interpolate import poly_3d_calc
def tree(ok): T = [t for t in B if ok(t[0])]; return T, BVHTree.FromPolygons([p for t in T for p in t[1]], [(3*i, 3*i+1, 3*i+2) for i in range(len(T))])
side = {s: tree(lambda n, s=s: n.endswith(s) or n in ("Body_Torso", "Body_Hips")) for s in "LR"}; core = tree(lambda n: n in ("Body_Torso", "Body_Hips", "Body_Head")); arms = {s: tree(lambda n, s=s: n.endswith(s) and ("Arm" in n or "Hand" in n)) for s in "LR"}; legs = {s: tree(lambda n, s=s: n.endswith(s) and ("Leg" in n or "Foot" in n)) for s in "LR"}
sgn = 1 if sum(p.x for t in B if t[0].endswith("_L") for p in t[1]) > 0 else -1
def islands(me):
    p = list(range(len(me.vertices)))
    def f(i):
        while p[i] != i: p[i] = p[p[i]]; i = p[i]
        return i
    for e in me.edges: p[f(e.vertices[0])] = f(e.vertices[1])
    return [f(i) for i in p]
for o in G:
    sc.collection.objects.link(o); o.location = (0, 0, 0); bpy.context.view_layer.update(); me = o.data
    for v in me.vertices:
        c = v.co; s = "L" if c.x*sgn > 0 else "R"; T, bv = arms[s] if abs(c.x) > .27 and c.z > 1.25 else legs[s] if c.z < .84 else core if c.z > 1.47 and abs(c.x) < .16 else side[s]
        q, _, i, _ = bv.find_nearest(c); w = {}
        for k, x in zip(poly_3d_calc(T[i][1], q), T[i][2]):
            for b_, y in x.items(): w[b_] = w.get(b_, 0)+k*y
        w = dict(sorted(w.items(), key=lambda a: -a[1])[:4]); t = sum(w.values())
        for b_, y in w.items(): (o.vertex_groups.get(b_) or o.vertex_groups.new(name=b_)).add([v.index], y/t, "REPLACE")
    m = o.modifiers.new("Armature", "ARMATURE"); m.object = arm; mw = o.matrix_world.copy(); o.parent = arm; o.matrix_world = mw
bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in (arm, *G)]; bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=HP+"/fbx/PL_FlightSuit_Skinned.fbx", use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False, add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
print("FIT", {o.name: (len(o.data.vertices), max(len(v.groups) for v in o.data.vertices), len(o.vertex_groups)) for o in G})
HIDE = ("Torso", "Hips", "UpperArm", "ForeArm", "UpperLeg", "LowerLeg", "Foot")
grey = bpy.data.materials.new("body"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.19, .19, .19, 1); grey.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .95
for o in Z.values(): o.data.materials.clear(); o.data.materials.append(grey); o.data.polygons.foreach_set("material_index", [0]*len(o.data.polygons))
for m in (m for o in G for m in o.data.materials): m.use_backface_culling = True
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=HP+"/FlightSuit_on_player_v01.blend", compress=True, relative_remap=True)
def play(c):
    old = set(bpy.data.objects); f = c.split("|"); bpy.ops.import_scene.fbx(filepath=f"{CH}/v03/mixamo/{f[0]}/{f[1]}.fbx"); new = [o for o in bpy.data.objects if o not in old]; a = next(o for o in new if o.type == "ARMATURE").animation_data.action; [bpy.data.objects.remove(o) for o in new]
    arm.animation_data_create(); arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]; return a.frame_range
if __name__ == "__main__":
    sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
    l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.0; sc.render.resolution_x, sc.render.resolution_y = 520, 620
    PK, LO = "Rifle_Pack_49", "Male_Locomotion_10"
    for tag, c, fr in (("tpose", None, 0), ("idle", PK+"|idle", .3), ("aim", PK+"|idle aiming", .5), ("run", PK+"|run forward", .1), ("run2", PK+"|run forward", .6), ("crouch", PK+"|walk crouching forward", .3), ("sprint", PK+"|sprint forward", .3)):
        if c: r = play(c); sc.frame_set(int(r[0]+(r[1]-r[0])*fr))
        for suit in (0, 1):
            if not suit and tag not in ("tpose", "idle"): continue
            for n, o in Z.items(): o.hide_render = bool(suit) and any(h in n for h in HIDE)
            for o in G: o.hide_render = not suit
            h = arm.matrix_world @ arm.pose.bones["mixamorig:Hips"].head
            for az in (25, 90, 180, 300):
                a = math.radians(az); d = V((math.sin(a), -math.cos(a), .18)).normalized(); t = V((h.x, h.y, .90)); cam.location = t+d*8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{OUT}/{tag}_{suit}_{az}.png"; bpy.ops.render.render(write_still=True)
