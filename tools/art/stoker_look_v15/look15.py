# MOB-LOOK-1 look renders of the wired v15e rig (wire15tex.py) in a snow scene. Eevee, same overcast day as look11c / heat14.
# Heat: v14c formula (tools/art/stoker_body_v14/heat14.py) except the ring emission: v15f glow map x RING_S * h^1.6 (MOB-LOOK-1b). cold = 0, hot = 1.
# Shots: front / side / back cold + hot, close-ups (core, back, hand, legs) cold + hot, the game view (third-person camera ~9 m, eye 1.8 m, 16:9)
# cold + hot, the same at 5 m (in reach), and 25 m in light fog.
# usage: blender -b <wired.blend> --python look15.py -- <outdir> [quick]
import bpy, math, sys, os
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index("--") + 1:]; OUT = A[0]; QUICK = len(A) > 1 and A[1] == "quick"
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
sc.frame_set(1)
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16 if QUICK else 64
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.quality = 92
MESH = [o for o in OB if o.type == "MESH" and not o.hide_render]
P = [o.matrix_world @ Vector(c) for o in MESH for c in o.bound_box]
LO = Vector([min(p[i] for p in P) for i in range(3)]); HI = Vector([max(p[i] for p in P) for i in range(3)]); C = (LO + HI) / 2; H = HI.z - LO.z
def cen(n): o = OB[n]; return sum((o.matrix_world @ Vector(c) for c in o.bound_box), Vector()) / 8
TC = cen("chest"); HC = cen("hand_L"); FC = (cen("foot_L") + cen("shin_L")) / 2
# ---- heat (v14c formula)
def lerp(a, b, t): return tuple(x + (y - x) * t for x, y in zip(a, b))
RING = bpy.data.materials["m14_grille_glow"].node_tree.nodes["Principled BSDF"]; EMB = bpy.data.materials["m14_embers"].node_tree.nodes["Principled BSDF"]
LI = [o for o in OB if o.type == "LIGHT" and o.name.startswith("emberL")]
ONLY = [x for x in os.environ.get("ONLY", "").split(",") if x]
for _n in [x for x in os.environ.get("HIDE", "").split(",") if x]: bpy.data.objects[_n].hide_render = True   # env HIDE=grille_door: see behind the door
if os.environ.get("DOOR"):                                                   # env DOOR=deg: swing the grille door about its hinge (local z) from the frame-1 pose
    _g = bpy.data.objects["grille_door"]; _m = _g.matrix_basis.copy(); _g.animation_data_clear()
    _g.matrix_basis = _m @ Matrix.Rotation(math.radians(float(os.environ["DOOR"])), 4, "Z")
RING_S = float(os.environ.get("RING_S", "2.0"))
def heat(h):
    RING.inputs["Base Color"].default_value = (*lerp((0.030, 0.027, 0.025), (0.11, 0.035, 0.012), h), 1); RING.inputs["Roughness"].default_value = 0.85 + (0.5 - 0.85) * h
    RING.inputs["Emission Strength"].default_value = RING_S * h ** 1.6          # v15f: emission colour = the glow map (deep red rim .. orange inner edge)
    EMB.inputs["Emission Strength"].default_value = 6.0 * h ** 1.3
    for l in LI: l.data.energy = 2.5 * h
# ---- snow scene
def emat(n, c, r=0.8):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; return m
snow = emat("snow", (0.62, 0.64, 0.68), 0.9); nt = snow.node_tree
nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 1.5; nz.inputs["Detail"].default_value = 6
bp = nt.nodes.new("ShaderNodeBump"); bp.inputs["Strength"].default_value = 0.25; nt.links.new(nz.outputs["Fac"], bp.inputs["Height"]); nt.links.new(bp.outputs[0], nt.nodes["Principled BSDF"].inputs["Normal"])
bpy.ops.mesh.primitive_plane_add(size=200, location=(0, 0, LO.z)); gp = bpy.context.object; gp.name = "snow"; gp.data.materials.append(snow)
rock = emat("rock", (0.075, 0.074, 0.072), 0.85); bark = emat("bark", (0.045, 0.040, 0.036), 0.9)
import random; random.seed(7)
for i in range(14):                                                     # drifts and half-buried rocks
    a = random.uniform(0, 2 * math.pi); d = random.uniform(3.0, 22.0)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=random.uniform(0.6, 2.2), location=(C.x + d * math.cos(a), C.y + d * math.sin(a) + 4, LO.z - 0.4))
    o = bpy.context.object; o.scale.z = 0.35; o.data.materials.append(snow); bpy.ops.object.shade_smooth()
for i in range(9):                                                      # dead trunks for scale
    a = random.uniform(0.3, math.pi - 0.3); d = random.uniform(5.0, 24.0); h = random.uniform(2.5, 5.0)
    bpy.ops.mesh.primitive_cylinder_add(vertices=7, radius=random.uniform(0.08, 0.16), depth=h, location=(C.x + d * math.cos(a), C.y + d * math.sin(a), LO.z + h / 2), rotation=(random.uniform(-0.08, 0.08), random.uniform(-0.08, 0.08), 0))
    bpy.context.object.data.materials.append(bark)
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]
BG.inputs[0].default_value = (0.56, 0.59, 0.64, 1); BG.inputs[1].default_value = 1.0
sd = bpy.data.lights.new("sun", "SUN"); su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(52), 0, math.radians(30)); sd.energy = 2.2; sd.color = (1.0, 0.98, 0.95)
LIGHT = os.environ.get("LIGHT", "day")                                    # SHEEN-1: day (studio-ish overcast + sun), overcast (white sky, no sun), night (dark, fire only)
PROOF = os.environ.get("PROOF", "")                                       # SHEEN-1 proof: a = colour only (rough 0.9, metal 0), b = flat mid-grey colour, roughness + metal as is
if LIGHT == "overcast": sd.energy = 0.0; BG.inputs[1].default_value = 1.35
if LIGHT == "night":
    sd.energy = 0.0; BG.inputs[0].default_value = (0.010, 0.012, 0.018, 1); BG.inputs[1].default_value = 1.0
    fd = bpy.data.lights.new("campfire", "POINT"); fo = bpy.data.objects.new("campfire", fd); sc.collection.objects.link(fo)
    fo.location = (C.x + 1.4, C.y - 1.6, LO.z + 0.35); fd.energy = 250.0; fd.color = (1.0, 0.55, 0.25); fd.shadow_soft_size = 0.3
if PROOF == "e":                                                          # e = the albedo map unlit (emission only): what is painted, no light at all
    am = bpy.data.materials["m15_atlas"]; an = am.node_tree; ab = an.nodes["Principled BSDF"]; ta = an.nodes["T_albedo"]
    an.links.new(ta.outputs[0], ab.inputs["Emission Color"]); ab.inputs["Emission Strength"].default_value = 1.0
    for l in list(ab.inputs["Base Color"].links): an.links.remove(l)
    ab.inputs["Base Color"].default_value = (0, 0, 0, 1); ab.inputs["Metallic"].default_value = 0.0
    for l in list(ab.inputs["Metallic"].links): an.links.remove(l)
    for l in list(ab.inputs["Roughness"].links): an.links.remove(l)
    ab.inputs["Roughness"].default_value = 1.0; ab.inputs["Specular IOR Level"].default_value = 0.0
if PROOF in ("n", "g"):                                                   # n = normal map off; g = pure clay (grey, rough 0.9, metal 0, no normal map)
    am = bpy.data.materials["m15_atlas"]; an = am.node_tree; ab = an.nodes["Principled BSDF"]
    for l in list(ab.inputs["Normal"].links): an.links.remove(l)
    if PROOF == "g":
        for k in ("Base Color", "Roughness", "Metallic"):
            for l in list(ab.inputs[k].links): an.links.remove(l)
        ab.inputs["Base Color"].default_value = (0.18, 0.18, 0.18, 1); ab.inputs["Roughness"].default_value = 0.9; ab.inputs["Metallic"].default_value = 0.0
if PROOF in ("a", "b"):
    am = bpy.data.materials["m15_atlas"]; an = am.node_tree; ab = an.nodes["Principled BSDF"]
    if PROOF == "a":
        for k in ("Roughness", "Metallic"):
            for l in list(ab.inputs[k].links): an.links.remove(l)
        ab.inputs["Roughness"].default_value = 0.9; ab.inputs["Metallic"].default_value = 0.0
    else:
        for l in list(ab.inputs["Base Color"].links): an.links.remove(l)
        ab.inputs["Base Color"].default_value = (0.18, 0.18, 0.18, 1)
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def aim(loc, tgt, lens): cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
def shot(name, rx=900, ry=1000):
    if ONLY and name not in ONLY: return                                    # env ONLY=close_core_hot,... renders just those
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.image_settings.file_format = "JPEG"
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", name)
for tag, h in (("cold", 0.0), ("hot", 1.0)):
    heat(h)
    aim((C.x + 0.9, C.y - 2.6, LO.z + 0.95), (C.x, C.y, LO.z + H * 0.5), 80); shot(f"front_{tag}")
    if QUICK: continue
    aim((C.x + 2.7, C.y - 0.2, LO.z + 0.95), (C.x, C.y, LO.z + H * 0.5), 80); shot(f"side_{tag}")
    aim((C.x - 1.0, C.y + 2.6, LO.z + 1.0), (C.x, C.y, LO.z + H * 0.5), 80); shot(f"back_{tag}")
    aim((TC.x + 0.45, TC.y - 0.75, TC.z + 0.12), TC, 55); shot(f"close_core_{tag}", 900, 900)
    aim((TC.x - 0.45, TC.y + 0.75, TC.z + 0.2), TC, 55); shot(f"close_back_{tag}", 900, 900)
    aim((HC.x + 0.25, HC.y - 0.42, HC.z + 0.1), HC, 55); shot(f"close_hand_{tag}", 900, 900)
    GW = bpy.data.objects["grille_door"].matrix_world; gc = GW @ Vector((-0.143, 0, 0)); gx = (GW.to_3x3() @ Vector((0, 1, 0))).normalized()   # straight down the door axis
    gup = (GW.to_3x3() @ Vector((0, 0, 1))); gup = (gup - gx * gup.dot(gx)).normalized(); cam.location = gc - gx * 1.1
    cam.rotation_euler = Matrix((gup.cross(-gx), gup, -gx)).transposed().to_euler(); cd.lens = 70; shot(f"core_straight_{tag}", 900, 900)   # v15g: judge spokes vs ring bars
    aim((FC.x + 0.5, FC.y - 0.7, FC.z + 0.15), FC + Vector((-0.1, 0, 0)), 55); shot(f"close_legs_{tag}", 900, 900)
    WC = cen("torso"); aim((WC.x + 0.35, WC.y - 1.05, WC.z + 0.12), WC, 55); shot(f"close_waist_{tag}", 900, 900)   # SHEEN-1: the waist drum
    aim((TC.x - 0.85, TC.y - 0.12, TC.z + 0.06), TC, 55); shot(f"graze_chest_{tag}", 900, 900)          # BAKE-1: side / glancing views where baked
    aim((TC.x + 0.85, TC.y - 0.12, TC.z + 0.06), TC, 55); shot(f"graze_chestR_{tag}", 900, 900)        # (not modelled) pipe, hinge, hubs, collar
    aim((FC.x + 0.75, FC.y - 0.08, FC.z + 0.2), FC + Vector((-0.1, 0, 0.12)), 55); shot(f"graze_legs_{tag}", 900, 900)   # and sole step show
    # game view: third-person camera behind the player ~9 m away at eye height, looking at the mob; 16:9, ~60 deg vertical FOV like Unity's default
    cd.sensor_fit = "VERTICAL"; cd.sensor_height = 24.0
    aim((C.x + 3.2, C.y - 8.4, LO.z + 1.8), (C.x, C.y, LO.z + H * 0.5), 24.0 / (2 * math.tan(math.radians(30)))); shot(f"game_{tag}", 1600, 900)
    aim((C.x + 1.6, C.y - 4.6, LO.z + 1.7), (C.x, C.y, LO.z + H * 0.55), 24.0 / (2 * math.tan(math.radians(30)))); shot(f"gamenear_{tag}", 1600, 900)   # 5 m: in swing range
    cd.sensor_fit = "AUTO"
if not QUICK:
    vol = w.node_tree.nodes.new("ShaderNodeVolumePrincipled"); vol.inputs["Density"].default_value = 0.035; vol.inputs["Color"].default_value = (0.8, 0.83, 0.88, 1)
    w.node_tree.links.new(vol.outputs[0], w.node_tree.nodes["World Output"].inputs["Volume"])
    for tag, h in (("cold", 0.0), ("hot", 1.0)):
        heat(h); aim((C.x + 17.0, C.y - 18.3, LO.z + 1.6), (C.x, C.y, LO.z + H * 0.5), 85); shot(f"fog25_{tag}", 1400, 900)
heat(0.0)
print("DONE")
