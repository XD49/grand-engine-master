# LD-LEAD-1: three ways to lead the player from the wake spot to the hull nose (CrashSite_v02), first night, no UI.
# Builds the CrashSite_v02 scene (from make_ld_crashsite_v02.py, writing into reports/level/ld-lead-1/_raw instead of
# ArtSource), adds each option's pieces in its own collection, renders a top-down plan and a night Eevee still per option.
# Run: blender -b --factory-startup --python tools/blender/make_ld_lead1.py
import bpy, os, sys, json, math
from mathutils import Vector, Matrix

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
RAW = os.path.join(ROOT, "reports", "level", "ld-lead-1", "_raw")
os.makedirs(RAW, exist_ok=True)
src = open(os.path.join(HERE, "make_ld_crashsite_v02.py"), encoding="utf-8").read()
src = src.replace('OD = os.path.join(ROOT, "ArtSource", "Levels", "CrashSite", "v02")', "OD = %r" % RAW)
assert "OD = %r" % RAW in src
sys.argv = [sys.argv[0], "--", "none"]
G = {"__file__": os.path.join(HERE, "make_ld_crashsite_v02.py"), "__name__": "v02"}
exec(compile(src, "make_ld_crashsite_v02.py", "exec"), G)
sc, NOSE_M, CTX, mk, box, coll, frame, cyl_v, cone_v, box_v = (G[k] for k in (
    "sc", "NOSE_M", "CTX", "mk", "box", "coll", "frame", "cyl_v", "cone_v", "box_v"))

DOOR = (NOSE_M @ Vector((4.3, 0, 0))).xy           # bulkhead door: the inside of the nose, 41 m from the spawn
MOUTH = (NOSE_M @ Vector((0.0, 0, 0))).xy          # torn end (faces south)
EYE = Vector((0, 0, 1.7))
WOOD = "#8a8072"
OPT = {}
INFO = dict(door=tuple(round(c, 2) for c in DOOR), mouth=tuple(round(c, 2) for c in MOUTH),
            door_dist=round(DOOR.length, 1), mouth_dist=round(MOUTH.length, 1), options={})

# the crash-only wood pile by the nose (all options): stacked thin wreck wood on the west side of the torn end
PILE = (NOSE_M @ Vector((-1.2, 3.2, 0))).xy
base = coll("Base_noexport")
for i in range(9):
    a = i * 0.7
    box("PILE_%d" % i, (-0.7, -0.06, 0.05 + 0.08 * (i // 3)), (0.7, 0.06, 0.12 + 0.08 * (i // 3)), base, WOOD,
        frame(PILE.x + 0.25 * math.cos(a * 3), PILE.y + 0.25 * math.sin(a * 2), 0, yaw=20 + 55 * i))


def ptlight(name, xyz, col, W, c, soft=0.3):
    ld = bpy.data.lights.new(name, "POINT"); ld.color = col; ld.energy = W; ld.shadow_soft_size = soft
    lo = bpy.data.objects.new(name, ld); c.objects.link(lo); lo.location = xyz
    return lo


# ---------------- A: a cold-white emergency lamp left burning inside the nose (seen through the torn end)
A = coll("OptA_noexport"); OPT["A"] = A
LAMP = NOSE_M @ Vector((3.2, 0.0, 2.55))
box("A_Lamp", (-0.12, -0.12, -0.18), (0.12, 0.12, 0.0), A, "#e8eef2", Matrix.Translation(LAMP), emit=40.0)
box("A_Cable", (-0.01, -0.01, 0.0), (0.01, 0.01, 0.9), A, "#333333", Matrix.Translation(LAMP))
ptlight("A_L", LAMP - Vector((0, 0, 0.3)), (0.82, 0.9, 1.0), 900, A)
INFO["options"]["A"] = dict(lamp=tuple(round(c, 2) for c in LAMP))

# ---------------- B: smouldering crate wood flung from the burst hold, a dotted line of embers to the pile
B = coll("OptB_noexport"); OPT["B"] = B
pathB = [Vector((2.5, 2.8)), Vector((5.0, 6.5)), Vector((7.2, 10.0)), Vector((9.6, 13.2)), Vector((12.0, 16.4)),
         Vector((14.3, 19.3)), Vector((16.4, 22.2)), Vector((18.3, 25.0)), Vector((PILE.x + 0.8, PILE.y - 1.2))]
for i, p in enumerate(pathB):
    yaw = 30 + 47 * i
    box("B_Wood_%02d" % i, (-0.55, -0.07, 0.0), (0.55, 0.07, 0.06), B, "#3a3330", frame(p.x, p.y, 0.0, yaw=yaw))
    box("B_Ember_%02d" % i, (-0.25, -0.05, 0.06), (0.15, 0.05, 0.09), B, "#ff7a1a", frame(p.x, p.y, 0.0, yaw=yaw), emit=6.0)
    ptlight("B_L%02d" % i, (p.x, p.y, 0.35), (1.0, 0.42, 0.12), 60, B)
INFO["options"]["B"] = dict(path=[(round(p.x, 1), round(p.y, 1)) for p in pathB],
                            gaps=[round((pathB[i + 1] - pathB[i]).length, 1) for i in range(len(pathB) - 1)])

# ---------------- C: ground funnel (two drift ridges) + wind from the south-west + a banging hatch on the nose (sound)
C = coll("OptC_noexport"); OPT["C"] = C
def ridge_seg(name, a, b, h, w):
    a, b = Vector(a), Vector(b); d = b - a; L = d.length; yaw = math.degrees(math.atan2(d.y, d.x))
    mk(name, *cyl_v(1.0, 1.0, 10), C, "#dfe3e6",
       frame((a.x + b.x) / 2, (a.y + b.y) / 2, -0.15, yaw=yaw) @ Matrix.Scale(L / 2, 4, (1, 0, 0))
       @ Matrix.Scale(w / 2, 4, (0, 1, 0)) @ Matrix.Scale(h, 4, (0, 0, 1)))
west = [(-4.0, 2.0), (-1.0, 9.0), (3.0, 16.0), (8.0, 22.0), (14.0, 27.0), (18.5, 30.5)]
east = [(2.5, 5.0), (7.0, 11.5), (11.5, 16.0), (15.5, 20.5), (19.0, 25.0)]
for nm, line, h in (("W", west, 1.4), ("E", east, 1.0)):
    for i in range(len(line) - 1):
        ridge_seg("C_Drift%s_%d" % (nm, i), line[i], line[i + 1], h, 3.0)
HATCH = NOSE_M @ Vector((2.0, 2.15, 1.4))
box("C_Hatch", (-0.5, 0.0, -0.6), (0.5, 0.08, 0.6), C, "#6a6c6e",
    Matrix.Translation(HATCH) @ NOSE_M.to_3x3().to_4x4() @ Matrix.Rotation(math.radians(-55), 4, "X"))
INFO["options"]["C"] = dict(west=west, east=east, hatch=tuple(round(c, 2) for c in HATCH))

# ---------------- sight line spawn -> nose (ray cast; context hidden), per option geometry visible
def los(target_xy, z):
    CTX.hide_viewport = True
    for c in OPT.values(): c.hide_viewport = True
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    t = Vector((target_xy.x, target_xy.y, z)); dv = t - EYE
    hit, loc, nrm, idx, ob, _ = sc.ray_cast(dg, EYE, dv.normalized(), distance=dv.length - 0.3)
    CTX.hide_viewport = False
    for c in OPT.values(): c.hide_viewport = False
    return dict(clear=not hit, hit=ob.name if hit else None, at=round((loc - EYE).length, 1) if hit else None)
INFO["los_mouth"] = los(MOUTH, 1.6); INFO["los_door"] = los(DOOR, 1.5); INFO["los_lamp"] = los(LAMP.xy, LAMP.z)
# trees close to the sight line (they are thin trunks: count them)
trees = [o for o in CTX.objects if o.name.startswith("CTX_Tree")]
d = DOOR.normalized(); near = []
for o in trees:
    p = o.location.xy; s = p.dot(d)
    if 0 < s < DOOR.length and abs(p.x * d.y - p.y * d.x) < 1.5: near.append((o.name, round(s, 1)))
INFO["trees_on_line"] = near
# the stand-in tree(s) on the line are removed for the pictures (the fixed spawn area must keep the line clear)
for nm, _ in near:
    bpy.data.objects.remove(bpy.data.objects[nm])
print("LOS", INFO["los_mouth"], INFO["los_door"], INFO["los_lamp"], near)


def show(only):
    for k, c in OPT.items():
        c.hide_render = (k != only)


# ---------------- plans (Workbench, cutaway at 2.3 m like the v02 plan)
def plans():
    sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_cavity = False
    sh.show_shadows = False; sh.show_backface_culling = False
    w = bpy.data.worlds.new("W"); w.color = (0.9, 0.9, 0.9); sc.world = w
    hidden = [o for o in CTX.objects if o.name.startswith(("L_", "CTX_Snow", "FX_FireBed"))]
    for o in hidden: o.hide_render = True
    cx, cy, ortho, W = 14.0, 15.0, 54.0, 1000
    for k in ("A", "B", "C"):
        show(k)
        c = G["cam"]("CamPlan_" + k, (cx, cy, 60.0), (cx, cy, 0.0), ortho=ortho)
        c.rotation_euler = (0, 0, 0); c.data.clip_start = 60.0 - 2.3; c.data.clip_end = 70.0
        sc.render.resolution_x = sc.render.resolution_y = W; sc.render.film_transparent = True
        sc.render.filepath = os.path.join(RAW, "plan_%s.png" % k); bpy.ops.render.render(write_still=True)
    INFO["plan"] = dict(cx=cx, cy=cy, ortho=ortho, W=W, H=W)
    for o in hidden: o.hide_render = False


def stills():
    G["render_stills"].__globals__["sc"]  # same scene
    # reuse the v02 night setup, but render our own shots
    ee = sc.eevee
    sc.render.engine = "BLENDER_EEVEE"
    for attr, val in (("use_raytracing", True), ("volumetric_end", 160.0), ("volumetric_tile_size", "4"),
                      ("volumetric_samples", 96), ("taa_render_samples", 64), ("use_shadows", True)):
        if hasattr(ee, attr): setattr(ee, attr, val)
    if hasattr(ee, "use_volumetric_shadows"): ee.use_volumetric_shadows = True
    sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Base Contrast"
    w = bpy.data.worlds.new("Night"); w.use_nodes = True; sc.world = w
    bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.004, 0.005, 0.007, 1)
    fv, ff = box_v((-200, -200, -1.0), (200, 200, 45.0)); fog = mk("CTX_FogBox", fv, ff, CTX, "#eceeef")
    fm = bpy.data.materials.new("M_Fog"); fm.use_nodes = True; nt = fm.node_tree
    nt.nodes.remove(nt.nodes["Principled BSDF"])
    vs = nt.nodes.new("ShaderNodeVolumePrincipled")
    vs.inputs["Color"].default_value = (0.9, 0.92, 0.95, 1); vs.inputs["Density"].default_value = G["FOG_D"]
    vs.inputs["Anisotropy"].default_value = 0.3
    nt.links.new(vs.outputs[0], nt.nodes["Material Output"].inputs["Volume"])
    fog.data.materials.clear(); fog.data.materials.append(fm)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900; sc.render.film_transparent = False
    look = Vector((MOUTH.x, MOUTH.y, 1.6))
    INFO["still"] = dict(eye=tuple(EYE), look=tuple(look), lens=22.0, W=1600, H=900)
    for k in ("base", "A", "B", "C"):
        show(k)
        c = G["cam"]("CamStill_" + k, tuple(EYE), tuple(look), lens=22.0); c.data.clip_end = 400
        sc.render.filepath = os.path.join(RAW, "still_%s.png" % k); bpy.ops.render.render(write_still=True)


plans()
stills()
json.dump(INFO, open(os.path.join(RAW, "lead1.json"), "w"), indent=1)
print("done lead1", json.dumps(INFO)[:400])
