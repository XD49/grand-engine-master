# MOB-LOOK-1 / stoker_look_v01: three look directions for the Stoker (plus the Lead's mix), built as rigid parts
# and rendered in Eevee at dusk in fog. Concept pictures only.
# usage: blender -b --python stoker.py -- <shot> <style> <outdir>
#   shot: main | front | side | carry | sit | frozen | kin | lineup | fog25 | fog38
#   style: friendly | diesel | tragic | mix | all
import bpy, math, sys, os, random
from mathutils import Vector, Matrix, Euler

ARGS = sys.argv[sys.argv.index("--") + 1:]
SHOT, STYLE, OUT = ARGS[0], ARGS[1], ARGS[2]
MANQ = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/Mannequin/Mannequin_v01.fbx"
rnd = random.Random(7)

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE"
sc.view_settings.view_transform = "Standard"
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.eevee.taa_render_samples = int(os.environ.get("SAMPLES", "64"))
sc.eevee.volumetric_end = 160
sc.eevee.volumetric_tile_size = "4"
for a, v in (("use_shadows", True), ("use_volumetric_shadows", False)):
    try: setattr(sc.eevee, a, v)
    except Exception: pass

# ---------------------------------------------------------------- materials
MATS = {}
def mat(name, c1, c2=None, rough=0.7, metal=0.0, scale=18.0, emit=None, estr=0.0, alpha=None):
    if name in MATS: return MATS[name]
    m = bpy.data.materials.new(name); m.use_nodes = True
    nt = m.node_tree; bs = nt.nodes["Principled BSDF"]
    bs.inputs["Roughness"].default_value = rough; bs.inputs["Metallic"].default_value = metal
    if c2 is None:
        bs.inputs["Base Color"].default_value = (*c1, 1)
    else:
        nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = scale; nz.inputs["Detail"].default_value = 6
        mx = nt.nodes.new("ShaderNodeMix"); mx.data_type = "RGBA"
        mx.inputs[6].default_value = (*c1, 1); mx.inputs[7].default_value = (*c2, 1)
        nt.links.new(nz.outputs["Fac"], mx.inputs[0]); nt.links.new(mx.outputs[2], bs.inputs["Base Color"])
        bp = nt.nodes.new("ShaderNodeBump"); bp.inputs["Strength"].default_value = 0.25
        nt.links.new(nz.outputs["Fac"], bp.inputs["Height"]); nt.links.new(bp.outputs["Normal"], bs.inputs["Normal"])
        m["c1"] = c1; m["c2"] = c2
    if emit:
        bs.inputs["Emission Color"].default_value = (*emit, 1); bs.inputs["Emission Strength"].default_value = estr
    MATS[name] = m; return m

def frostify():
    """Frozen dead: every non-fire material pulled toward hoar frost; the fire goes dark."""
    for m in bpy.data.materials:
        if m.name.startswith(("snow", "fire", "sky", "smoke", "ground")): continue
        bs = m.node_tree.nodes.get("Principled BSDF")
        if not bs: continue
        def fr(c): return tuple(c[i] * 0.45 + (0.86, 0.89, 0.93)[i] * 0.55 for i in range(3))
        mx = [n for n in m.node_tree.nodes if n.bl_idname == "ShaderNodeMix"]
        if mx:
            mx[0].inputs[6].default_value = (*fr(mx[0].inputs[6].default_value[:3]), 1)
            mx[0].inputs[7].default_value = (*fr(mx[0].inputs[7].default_value[:3]), 1)
        elif not bs.inputs["Base Color"].is_linked:
            bs.inputs["Base Color"].default_value = (*fr(bs.inputs["Base Color"].default_value[:3]), 1)
        bs.inputs["Roughness"].default_value = 0.85
    f = MATS.get("fire")
    if f:
        bs = f.node_tree.nodes["Principled BSDF"]; bs.inputs["Emission Strength"].default_value = 0.0
        bs.inputs["Base Color"].default_value = (0.13, 0.12, 0.12, 1)

FIRE = (1.0, 0.24, 0.03)
def fire_mat(): return mat("fire", (0.9, 0.35, 0.08), emit=FIRE, estr=1.8, rough=0.4)

# ---------------------------------------------------------------- primitives
def _fin(o, name, m, parent):
    o.name = name
    if m: o.data.materials.append(m)
    if parent: setp(o, parent)
    return o
def setp(o, parent):
    bpy.context.view_layer.update()
    o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted()
def cyl(name, r, d, loc, rot=(0, 0, 0), m=None, parent=None, v=12, r2=None):
    if r2 is None: bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=rot)
    else: bpy.ops.mesh.primitive_cone_add(vertices=v, radius1=r, radius2=r2, depth=d, location=loc, rotation=rot)
    return _fin(bpy.context.object, name, m, parent)
def box(name, s, loc, rot=(0, 0, 0), m=None, parent=None, bev=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot); o = bpy.context.object; o.scale = s
    if bev:
        bpy.ops.object.transform_apply(scale=True)
        b = o.modifiers.new("b", "BEVEL"); b.width = bev; b.segments = 2
    return _fin(o, name, m, parent)
def sph(name, r, loc, s=(1, 1, 1), rot=(0, 0, 0), m=None, parent=None, seg=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=seg // 2, radius=r, location=loc, rotation=rot)
    o = bpy.context.object; o.scale = s; bpy.ops.object.shade_smooth(); return _fin(o, name, m, parent)
def tor(name, R, r, loc, rot=(0, 0, 0), m=None, parent=None, arc=None):
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=r, location=loc, rotation=rot, major_segments=28, minor_segments=8)
    o = bpy.context.object
    if arc:  # cut a gap: delete verts in an angle range (broken ring)
        import bmesh
        bm = bmesh.new(); bm.from_mesh(o.data)
        kill = [v for v in bm.verts if arc[0] < math.degrees(math.atan2(v.co.y, v.co.x)) % 360 < arc[1]]
        bmesh.ops.delete(bm, geom=kill, context="VERTS"); bm.to_mesh(o.data); bm.free()
    return _fin(o, name, m, parent)
def txt(name, body, loc, rot, size, m, parent):
    bpy.ops.object.text_add(location=loc, rotation=rot); o = bpy.context.object
    o.data.body = body; o.data.size = size; o.data.align_x = "CENTER"; o.data.extrude = 0.001
    return _fin(o, name, m, parent)
def tube(name, pts, r, m, parent):
    cu = bpy.data.curves.new(name, "CURVE"); cu.dimensions = "3D"; cu.bevel_depth = r; cu.bevel_resolution = 2
    sp = cu.splines.new("BEZIER"); sp.bezier_points.add(len(pts) - 1)
    for p, c in zip(sp.bezier_points, pts):
        p.co = c; p.handle_left_type = p.handle_right_type = "AUTO"
    o = bpy.data.objects.new(name, cu); sc.collection.objects.link(o); o.data.materials.append(m)
    setp(o, parent); return o

def open_front(o, ny=-0.35):
    """Delete the faces that face forward (-Y) so the heart shows through a wrap."""
    import bmesh
    bm = bmesh.new(); bm.from_mesh(o.data)
    kill = [f for f in bm.faces if f.normal.y < ny and abs(f.normal.z) < 0.9]
    bmesh.ops.delete(bm, geom=kill, context="FACES"); bm.to_mesh(o.data); bm.free()
    o.modifiers.new("solid", "SOLIDIFY").thickness = 0.008
    return o

# ---------------------------------------------------------------- skeleton
class Rig:
    def __init__(s, tag, origin):
        s.tag = tag; s.j = {}; s.o = Vector(origin)
        s.root = s.J("root", None, (0, 0, 0))
    def J(s, n, parent, loc):
        e = bpy.data.objects.new(f"{s.tag}_{n}", None); sc.collection.objects.link(e)
        e.empty_display_size = 0.03; e.location = s.o + Vector(loc)
        if parent is not None: setp(e, s.j[parent])
        s.j[n] = e; return e
    def p(s, n): return s.j[n]
    def W(s, v): return tuple(s.o + Vector(v))  # local-to-world for building parts at rest

# Poses: rotations in degrees about the joint's X (+ = lean/swing forward for the body, backward for legs) and Y/Z.
def pose(r, name, hip_z):
    P = {}
    if name == "walk":
        P = {"hp_L": (-22, 0, 0), "kn_L": (18, 0, 0), "hp_R": (16, 0, 0), "kn_R": (30, 0, 0),
             "sh_L": (20, 0, 0), "sh_R": (-18, 0, 0), "spine": (6, 0, 0), "head": (-4, 0, 0)}
    if name == "carry":
        P = {"spine": (14, 0, 0), "head": (-10, 0, 0), "sh_L": (-38, 0, 12), "el_L": (-70, 0, 0), "sh_R": (-38, 0, -12), "el_R": (-70, 0, 0),
             "hp_L": (-14, 0, 0), "kn_L": (16, 0, 0), "hp_R": (10, 0, 0), "kn_R": (22, 0, 0)}
    if name == "sit":
        P = {"hp_L": (-86, 0, 8), "kn_L": (70, 0, 0), "ft_L": (10, 0, 0), "hp_R": (-86, 0, -8), "kn_R": (70, 0, 0), "ft_R": (10, 0, 0),
             "spine": (18, 0, 0), "head": (6, 0, 0), "sh_L": (-55, 0, 10), "el_L": (-30, 0, 0), "sh_R": (-55, 0, -10), "el_R": (-30, 0, 0)}
    if name == "frozen":
        P = {"hp_L": (-60, 0, 10), "kn_L": (150, 0, 0), "hp_R": (-55, 0, -12), "kn_R": (150, 0, 0),
             "spine": (38, 0, 6), "head": (28, 0, -10), "sh_L": (8, 0, 4), "el_L": (-10, 0, 0), "sh_R": (2, 0, -6), "el_R": (-6, 0, 0)}
    if name == "stand":
        P = {"sh_L": (4, 0, 4), "sh_R": (4, 0, -4), "head": (-3, 0, 0)}
    if r.tag_style in ("tragic", "mix"):
        x, y, z = P.get("spine", (0, 0, 0)); P["spine"] = (x + 14, y, z)
        x, y, z = P.get("head", (0, 0, 0)); P["head"] = (x + 6, y, z)
    for k, (x, y, z) in P.items():
        if k in r.j: r.j[k].rotation_euler = Euler((math.radians(x), math.radians(y), math.radians(z)))
    if name == "sit": r.j["pelvis"].location.z -= hip_z * 0.80
    if name == "frozen": r.j["pelvis"].location.z -= hip_z * 0.70
    bpy.context.view_layer.update()

# ---------------------------------------------------------------- the styles
# Each builder makes joints + rigid parts at rest (standing), facing -Y. Returns (rig, hip_z, info).
def legs(r, hip_z, hip_w, knee_z, thigh, shin, foot, foot_s, m_leg, m_foot, piston=None):
    for sd, sx in (("L", 1), ("R", -1)):
        r.J(f"hp_{sd}", "pelvis", (sx * hip_w, 0, hip_z)); r.J(f"kn_{sd}", f"hp_{sd}", (sx * hip_w, 0, knee_z)); r.J(f"ft_{sd}", f"kn_{sd}", (sx * hip_w, 0, 0.05))
        cyl(f"thigh_{sd}", thigh, hip_z - knee_z, r.W((sx * hip_w, 0, (hip_z + knee_z) / 2)), m=m_leg, parent=r.p(f"hp_{sd}"))
        cyl(f"shin_{sd}", shin, knee_z - foot_s[2], r.W((sx * hip_w, 0, (knee_z + foot_s[2]) / 2)), m=m_leg, parent=r.p(f"kn_{sd}"), r2=shin * 0.8)
        if piston: cyl(f"pist_{sd}", shin * 0.55, knee_z * 0.7, r.W((sx * hip_w, -shin * 1.4, knee_z * 0.5)), m=piston, parent=r.p(f"kn_{sd}"))
        box(f"foot_{sd}", foot_s, r.W((sx * hip_w, -foot_s[1] * 0.25, foot_s[2] / 2)), m=m_foot, parent=r.p(f"ft_{sd}"), bev=0.01)
        sph(f"knee_{sd}", thigh * 1.2, r.W((sx * hip_w, 0, knee_z)), m=m_foot, parent=r.p(f"kn_{sd}"), seg=10)

def arms(r, sh_z, sh_w, upper, lower, r_arm, m_arm, hand, m_hand, hand_s=(1, 1, 1)):
    for sd, sx in (("L", 1), ("R", -1)):
        el = sh_z - upper; ha = el - lower
        r.J(f"sh_{sd}", "spine", (sx * sh_w, 0, sh_z)); r.J(f"el_{sd}", f"sh_{sd}", (sx * sh_w, 0, el)); r.J(f"ha_{sd}", f"el_{sd}", (sx * sh_w, 0, ha))
        cyl(f"uarm_{sd}", r_arm, upper, r.W((sx * sh_w, 0, sh_z - upper / 2)), m=m_arm, parent=r.p(f"sh_{sd}"))
        cyl(f"larm_{sd}", r_arm * 0.9, lower, r.W((sx * sh_w, 0, el - lower / 2)), m=m_arm, parent=r.p(f"el_{sd}"))
        sph(f"hand_{sd}", hand, r.W((sx * sh_w, 0, ha - hand * 0.6)), s=hand_s, m=m_hand, parent=r.p(f"ha_{sd}"))

def build_friendly(tag, origin, k=1.0, kin=False):
    r = Rig(tag, origin); S = k
    enamel = mat("f_enamel", (0.60, 0.58, 0.54), (0.50, 0.49, 0.47), rough=0.45, scale=9)
    iron = mat("f_iron", (0.30, 0.30, 0.31), (0.24, 0.24, 0.25), rough=0.8, metal=0.3)
    glass = mat("f_glass", (0.78, 0.80, 0.80), rough=0.15, emit=(0.85, 0.84, 0.78), estr=0.25)
    knit = mat("f_knit", (0.46, 0.44, 0.42), (0.38, 0.37, 0.36), rough=1.0, scale=60)
    hip = 0.22 * S
    r.J("pelvis", "root", (0, 0, hip)); r.J("spine", "pelvis", (0, 0, hip + 0.02 * S))
    # pot-belly stove body
    body = sph("belly", 0.25 * S, r.W((0, 0, 0.44 * S)), s=(1, 0.92, 1.05), m=enamel, parent=r.p("spine"), seg=24)
    tor("band", 0.245 * S, 0.012 * S, r.W((0, 0, 0.44 * S)), m=iron, parent=r.p("spine"))
    cyl("door", 0.085 * S, 0.03 * S, r.W((0, -0.225 * S, 0.42 * S)), rot=(math.pi / 2, 0, 0), m=iron, parent=r.p("spine"), v=20)
    cyl("glow", 0.065 * S, 0.012 * S, r.W((0, -0.243 * S, 0.42 * S)), rot=(math.pi / 2, 0, 0), m=fire_mat(), parent=r.p("spine"), v=20)
    for i in range(4):  # door grille
        box(f"grille{i}", (0.11 * S, 0.008 * S, 0.008 * S), r.W((0, -0.25 * S, (0.39 + 0.02 * i) * S)), m=iron, parent=r.p("spine"))
    box("ashlip", (0.16 * S, 0.05 * S, 0.02 * S), r.W((0, -0.21 * S, 0.33 * S)), m=iron, parent=r.p("spine"))
    # head: small dome with two lamp eyes, the stack is its little hat
    r.J("head", "spine", (0, 0, 0.66 * S))
    sph("head", 0.15 * S, r.W((0, 0, 0.73 * S)), s=(1.1, 1, 0.85), m=enamel, parent=r.p("head"), seg=20)
    for sx in (1, -1):
        cyl(f"eyerim{sx}", 0.052 * S, 0.03 * S, r.W((sx * 0.06 * S, -0.12 * S, 0.74 * S)), rot=(math.pi / 2, 0, 0), m=iron, parent=r.p("head"), v=16)
        sph(f"eye{sx}", 0.042 * S, r.W((sx * 0.06 * S, -0.132 * S, 0.74 * S)), s=(1, 0.5, 1), m=glass, parent=r.p("head"))
    cyl("stack", 0.03 * S, 0.16 * S, r.W((0.03 * S, 0.03 * S, 0.92 * S)), m=iron, parent=r.p("head"))
    cyl("stackcap", 0.05 * S, 0.02 * S, r.W((0.03 * S, 0.03 * S, 1.0 * S)), m=iron, parent=r.p("head"), r2=0.02 * S)
    r.J("stack_tip", "head", (0.03 * S, 0.03 * S, 1.02 * S))
    tor("scarf", 0.12 * S, 0.035 * S, r.W((0, 0, 0.64 * S)), m=knit, parent=r.p("spine"))
    box("scarftail", (0.05 * S, 0.02 * S, 0.14 * S), r.W((0.07 * S, -0.12 * S, 0.56 * S)), rot=(0.2, 0, 0.2), m=knit, parent=r.p("spine"))
    arms(r, 0.55 * S, 0.24 * S, 0.12 * S, 0.11 * S, 0.028 * S, iron, 0.055 * S, knit, hand_s=(1, 0.8, 1.15))
    legs(r, hip, 0.1 * S, 0.11 * S, 0.035 * S, 0.035 * S, None, (0.11 * S, 0.17 * S, 0.05 * S), iron, enamel)
    if kin:  # the house stove: an old kitchen range, oven doors, tall stack, heavy hands
        sph("hood", 0.2 * S, r.W((0, 0.02 * S, 0.56 * S)), s=(1.4, 1.1, 0.6), m=enamel, parent=r.p("spine"))
        for sx in (1, -1):
            cyl(f"oven{sx}", 0.05 * S, 0.02 * S, r.W((sx * 0.13 * S, -0.2 * S, 0.5 * S)), rot=(math.pi / 2, 0, 0), m=iron, parent=r.p("spine"))
            sph(f"fist{sx}", 0.09 * S, r.W((sx * 0.24 * S, 0, 0.26 * S)), m=iron, parent=r.p(f"ha_{'L' if sx > 0 else 'R'}"))
        cyl("stack2", 0.035 * S, 0.3 * S, r.W((-0.12 * S, 0.12 * S, 0.8 * S)), m=iron, parent=r.p("spine"))
    return r, hip, {"chest": (0, -0.3 * S, 0.42 * S)}

def build_diesel(tag, origin, k=1.0, kin=False):
    r = Rig(tag, origin); S = k
    plate = mat("d_plate", (0.40, 0.41, 0.39), (0.30, 0.31, 0.30), rough=0.65, metal=0.5, scale=14)
    paint = mat("d_paint", (0.42, 0.43, 0.39), (0.34, 0.35, 0.33), rough=0.75, metal=0.1, scale=10)
    dark = mat("d_dark", (0.24, 0.24, 0.25), rough=0.6, metal=0.6)
    sten = mat("d_sten", (0.72, 0.71, 0.66), rough=0.8)
    hose = mat("d_hose", (0.22, 0.22, 0.22), rough=0.9)
    visor = mat("d_visor", (0.20, 0.20, 0.21), rough=0.2, metal=0.2)
    hip = 0.30 * S
    r.J("pelvis", "root", (0, 0, hip)); r.J("spine", "pelvis", (0, 0, hip + 0.02 * S))
    box("hipplate", (0.24 * S, 0.16 * S, 0.06 * S), r.W((0, 0, hip)), m=dark, parent=r.p("pelvis"), bev=0.008)
    box("stove", (0.34 * S, 0.26 * S, 0.30 * S), r.W((0, 0, 0.50 * S)), m=paint, parent=r.p("spine"), bev=0.012 * S)
    box("door", (0.14 * S, 0.02 * S, 0.11 * S), r.W((0, -0.135 * S, 0.47 * S)), m=dark, parent=r.p("spine"), bev=0.004)
    for i in range(4):  # louvre slots glowing
        box(f"slot{i}", (0.10 * S, 0.012 * S, 0.011 * S), r.W((0, -0.147 * S, (0.43 + 0.026 * i) * S)), m=fire_mat(), parent=r.p("spine"))
    for ix in range(4):  # rivets
        for iz in (0.37, 0.63):
            sph(f"riv{ix}_{iz}", 0.008 * S, r.W(((-0.15 + 0.1 * ix) * S, -0.131 * S, iz * S)), m=dark, parent=r.p("spine"), seg=8)
    txt("stencil", "FK-07", r.W((0.1 * S, -0.131 * S, 0.58 * S)), (math.pi / 2, 0, 0), 0.035 * S, sten, r.p("spine"))
    tor("valve", 0.03 * S, 0.006 * S, r.W((0.19 * S, -0.06 * S, 0.56 * S)), rot=(0, math.pi / 2, 0), m=dark, parent=r.p("spine"))
    # fuel tin on the back, hose to the stove
    box("tin", (0.20 * S, 0.09 * S, 0.24 * S), r.W((0, 0.18 * S, 0.52 * S)), m=plate, parent=r.p("spine"), bev=0.01 * S)
    box("tincap", (0.04 * S, 0.03 * S, 0.03 * S), r.W((0.06 * S, 0.18 * S, 0.655 * S)), m=dark, parent=r.p("spine"))
    tube("hose", [r.W((-0.08 * S, 0.22 * S, 0.42 * S)), r.W((-0.2 * S, 0.12 * S, 0.36 * S)), r.W((-0.18 * S, -0.04 * S, 0.40 * S))], 0.012 * S, hose, r.p("spine"))
    # stack off the back shoulder
    cyl("stack", 0.028 * S, 0.42 * S, r.W((-0.12 * S, 0.1 * S, 0.82 * S)), m=dark, parent=r.p("spine"))
    cyl("stackcap", 0.045 * S, 0.03 * S, r.W((-0.12 * S, 0.1 * S, 1.04 * S)), m=dark, parent=r.p("spine"))
    r.J("stack_tip", "spine", (-0.12 * S, 0.1 * S, 1.06 * S))
    # head: a small periscope box with one dark visor slit
    r.J("head", "spine", (0, 0, 0.66 * S))
    cyl("neck", 0.045 * S, 0.08 * S, r.W((0, 0, 0.69 * S)), m=dark, parent=r.p("head"))
    box("head", (0.14 * S, 0.12 * S, 0.11 * S), r.W((0, -0.01 * S, 0.76 * S)), m=plate, parent=r.p("head"), bev=0.008 * S)
    box("visor", (0.10 * S, 0.02 * S, 0.022 * S), r.W((0, -0.072 * S, 0.77 * S)), m=visor, parent=r.p("head"))
    box("brow", (0.15 * S, 0.04 * S, 0.012 * S), r.W((0, -0.075 * S, 0.795 * S)), m=dark, parent=r.p("head"))
    arms(r, 0.62 * S, 0.21 * S, 0.14 * S, 0.14 * S, 0.022 * S, dark, 0.035 * S, plate, hand_s=(0.8, 1.6, 1.3))
    legs(r, hip, 0.09 * S, 0.15 * S, 0.026 * S, 0.026 * S, None, (0.10 * S, 0.24 * S, 0.025 * S), dark, plate, piston=plate)
    if kin:  # the camp boiler: a riveted boiler drum, two stacks, hammer arms
        cyl("drum", 0.24 * S, 0.40 * S, r.W((0, 0.02 * S, 0.52 * S)), m=plate, parent=r.p("spine"), v=18)
        for sx in (1, -1):
            box(f"hammer{sx}", (0.10 * S, 0.10 * S, 0.16 * S), r.W((sx * 0.21 * S, 0, 0.27 * S)), m=dark, parent=r.p(f"ha_{'L' if sx > 0 else 'R'}"), bev=0.01 * S)
        cyl("stack2", 0.035 * S, 0.5 * S, r.W((0.12 * S, 0.1 * S, 0.9 * S)), m=dark, parent=r.p("spine"))
    return r, hip, {"chest": (0, -0.3 * S, 0.47 * S)}

def build_tragic(tag, origin, k=1.0, kin=False):
    r = Rig(tag, origin); S = k
    rust = mat("t_rust", (0.36, 0.33, 0.31), (0.27, 0.25, 0.24), rough=0.85, metal=0.4, scale=30)
    cloth = mat("t_cloth", (0.54, 0.52, 0.49), (0.42, 0.41, 0.39), rough=1.0, scale=8)
    porc = mat("t_mask", (0.76, 0.75, 0.72), (0.66, 0.65, 0.63), rough=0.35, scale=20)
    dark = mat("t_dark", (0.17, 0.16, 0.16), rough=0.9)
    hip = 0.40 * S
    r.J("pelvis", "root", (0, 0, hip)); r.J("spine", "pelvis", (0, 0, hip + 0.02 * S))
    # a thin rod frame: spine rod, a small rib cage of bent rods round the ember
    cyl("spinerod", 0.012 * S, 0.34 * S, r.W((0, 0.04 * S, 0.58 * S)), m=rust, parent=r.p("spine"), v=8)
    sph("ember", 0.042 * S, r.W((0, -0.01 * S, 0.60 * S)), m=fire_mat(), parent=r.p("spine"), seg=12)
    for i in range(5):
        z = (0.52 + 0.04 * i) * S
        tor(f"rib{i}", 0.07 * S, 0.005 * S, r.W((0, 0.0, z)), rot=(0, 0, 0), m=rust, parent=r.p("spine"), arc=(250, 290))
    for i in range(3):  # the grille bars in front of the heart
        cyl(f"bar{i}", 0.005 * S, 0.17 * S, r.W(((-0.03 + 0.03 * i) * S, -0.075 * S, 0.60 * S)), m=rust, parent=r.p("spine"), v=6)
    # wrap: a hood and a short torn mantle of cloth over the frame (cone with a hole for the heart)
    open_front(cyl("mantle", 0.15 * S, 0.34 * S, r.W((0, 0.03 * S, 0.62 * S)), m=cloth, parent=r.p("spine"), r2=0.06 * S, v=16), -0.2)
    for i in range(7):  # torn strips hanging from the mantle hem
        a = i / 7 * math.tau
        box(f"strip{i}", (0.035 * S, 0.006 * S, (0.08 + 0.06 * rnd.random()) * S), r.W((math.cos(a) * 0.15 * S, math.sin(a) * 0.15 * S + 0.03 * S, 0.45 * S)),
            rot=(0, 0, a + math.pi / 2), m=cloth, parent=r.p("spine"))
    # head: a hood with a cracked porcelain mask; a broken iron ring behind it
    r.J("head", "spine", (0, 0, 0.78 * S))
    sph("hood", 0.10 * S, r.W((0, 0.01 * S, 0.86 * S)), s=(0.95, 1.05, 1.2), m=cloth, parent=r.p("head"))
    sph("mask", 0.072 * S, r.W((0, -0.06 * S, 0.85 * S)), s=(0.85, 0.45, 1.1), m=porc, parent=r.p("head"))
    for sx in (1, -1):
        sph(f"eyehole{sx}", 0.013 * S, r.W((sx * 0.026 * S, -0.09 * S, 0.865 * S)), s=(1.2, 0.5, 0.7), m=dark, parent=r.p("head"), seg=8)
    tube("crack", [r.W((0.02 * S, -0.093 * S, 0.92 * S)), r.W((0.008 * S, -0.095 * S, 0.88 * S)), r.W((0.018 * S, -0.093 * S, 0.84 * S)), r.W((0.0, -0.09 * S, 0.80 * S))], 0.0025 * S, dark, r.p("head"))
    tor("halo", 0.17 * S, 0.008 * S, r.W((0, 0.09 * S, 0.93 * S)), rot=(math.pi / 2, 0, 0), m=rust, parent=r.p("head"), arc=(20, 75))
    # a thin bent stack: a pipe out of the back of the mantle
    tube("stack", [r.W((0.05 * S, 0.1 * S, 0.66 * S)), r.W((0.07 * S, 0.14 * S, 0.80 * S)), r.W((0.06 * S, 0.13 * S, 0.98 * S))], 0.014 * S, rust, r.p("spine"))
    r.J("stack_tip", "spine", (0.06 * S, 0.13 * S, 0.99 * S))
    arms(r, 0.70 * S, 0.13 * S, 0.20 * S, 0.19 * S, 0.010 * S, rust, 0.026 * S, rust, hand_s=(0.7, 0.9, 1.6))
    for sd, sx in (("L", 1), ("R", -1)):  # cloth sleeves
        cyl(f"sleeve_{sd}", 0.03 * S, 0.16 * S, r.W((sx * 0.13 * S, 0, 0.62 * S)), m=cloth, parent=r.p(f"sh_{sd}"), r2=0.045 * S, v=10)
    legs(r, hip, 0.06 * S, 0.21 * S, 0.012 * S, 0.012 * S, None, (0.05 * S, 0.11 * S, 0.02 * S), rust, rust)
    for sd, sx in (("L", 1), ("R", -1)):  # leg wraps
        cyl(f"wrap_{sd}", 0.022 * S, 0.10 * S, r.W((sx * 0.06 * S, 0, 0.14 * S)), m=cloth, parent=r.p(f"kn_{sd}"), v=8)
    if kin:  # the elder who handed out the embers: tall, robed, a full ring, a brazier heart, long arms
        cyl("robe", 0.24 * S, 0.62 * S, r.W((0, 0.02 * S, 0.42 * S)), m=cloth, parent=r.p("spine"), r2=0.12 * S, v=16)
        tor("halo2", 0.2 * S, 0.008 * S, r.W((0, 0.09 * S, 0.92 * S)), rot=(math.pi / 2, 0, 0), m=rust, parent=r.p("head"))
        sph("brazier", 0.06 * S, r.W((0, -0.2 * S, 0.60 * S)), s=(1, 0.5, 1), m=fire_mat(), parent=r.p("spine"))
    return r, hip, {"chest": (0, -0.3 * S, 0.60 * S)}

def build_mix(tag, origin, k=1.0, kin=False):
    """Lead's pick: the tragic keeper (3) inside diesel-punk iron (2)."""
    r = Rig(tag, origin); S = k
    plate = mat("m_plate", (0.39, 0.38, 0.36), (0.29, 0.28, 0.27), rough=0.7, metal=0.5, scale=16)
    rust = mat("t_rust", (0.36, 0.33, 0.31), (0.27, 0.25, 0.24), rough=0.85, metal=0.4, scale=30)
    cloth = mat("t_cloth", (0.54, 0.52, 0.49), (0.42, 0.41, 0.39), rough=1.0, scale=8)
    dark = mat("d_dark", (0.24, 0.24, 0.25), rough=0.6, metal=0.6)
    sten = mat("d_sten", (0.72, 0.71, 0.66), rough=0.8)
    hip = 0.36 * S
    r.J("pelvis", "root", (0, 0, hip)); r.J("spine", "pelvis", (0, 0, hip + 0.02 * S))
    box("hipplate", (0.18 * S, 0.12 * S, 0.05 * S), r.W((0, 0, hip)), m=dark, parent=r.p("pelvis"), bev=0.006)
    cyl("waist", 0.035 * S, 0.14 * S, r.W((0, 0, hip + 0.07 * S)), m=dark, parent=r.p("spine"), v=10)
    # a small riveted stove chest, narrow like a child's; the ember behind a grille where the heart is
    box("chest", (0.20 * S, 0.17 * S, 0.24 * S), r.W((0, 0, 0.58 * S)), m=plate, parent=r.p("spine"), bev=0.01 * S)
    box("grillebox", (0.08 * S, 0.02 * S, 0.08 * S), r.W((0.02 * S, -0.086 * S, 0.60 * S)), m=dark, parent=r.p("spine"))
    sph("ember", 0.028 * S, r.W((0.02 * S, -0.09 * S, 0.60 * S)), s=(1, 0.4, 1), m=fire_mat(), parent=r.p("spine"), seg=10)
    for i in range(3):
        cyl(f"bar{i}", 0.0035 * S, 0.08 * S, r.W(((-0.005 + 0.025 * i) * S, -0.1 * S, 0.60 * S)), m=dark, parent=r.p("spine"), v=6)
    for ix in range(3):
        for iz in (0.48, 0.68):
            sph(f"riv{ix}_{iz}", 0.006 * S, r.W(((-0.06 + 0.06 * ix) * S, -0.086 * S, iz * S)), m=dark, parent=r.p("spine"), seg=8)
    txt("stencil", "07", r.W((-0.06 * S, -0.086 * S, 0.53 * S)), (math.pi / 2, 0, 0), 0.03 * S, sten, r.p("spine"))
    # a cloth wrap over the shoulders and hood, torn
    open_front(cyl("shawl", 0.15 * S, 0.16 * S, r.W((0, 0.01 * S, 0.68 * S)), m=cloth, parent=r.p("spine"), r2=0.07 * S, v=16), -0.3)
    for i in range(6):
        a = (i / 6) * math.tau + 0.3
        if math.sin(a) < -0.6: continue   # keep the front open for the grille
        box(f"strip{i}", (0.03 * S, 0.005 * S, (0.07 + 0.05 * rnd.random()) * S), r.W((math.cos(a) * 0.13 * S, math.sin(a) * 0.12 * S, 0.61 * S)), rot=(0, 0, a + math.pi / 2), m=cloth, parent=r.p("spine"))
    r.J("head", "spine", (0, 0, 0.76 * S))
    sph("hood", 0.09 * S, r.W((0, 0.01 * S, 0.84 * S)), s=(0.95, 1.05, 1.15), m=cloth, parent=r.p("head"))
    # cracked iron mask with a stencilled number
    box("mask", (0.10 * S, 0.03 * S, 0.11 * S), r.W((0, -0.065 * S, 0.83 * S)), m=plate, parent=r.p("head"), bev=0.012 * S)
    box("slit", (0.07 * S, 0.01 * S, 0.012 * S), r.W((0, -0.082 * S, 0.845 * S)), m=dark, parent=r.p("head"))
    tube("crack", [r.W((0.03 * S, -0.082 * S, 0.885 * S)), r.W((0.018 * S, -0.084 * S, 0.85 * S)), r.W((0.026 * S, -0.083 * S, 0.81 * S))], 0.002 * S, dark, r.p("head"))
    tor("halo", 0.12 * S, 0.008 * S, r.W((0, 0.07 * S, 0.88 * S)), rot=(math.pi / 2, 0, 0), m=dark, parent=r.p("head"), arc=(30, 80))
    cyl("stack", 0.02 * S, 0.34 * S, r.W((-0.07 * S, 0.08 * S, 0.84 * S)), m=dark, parent=r.p("spine"))
    cyl("stackcap", 0.032 * S, 0.02 * S, r.W((-0.07 * S, 0.08 * S, 1.01 * S)), m=dark, parent=r.p("spine"))
    r.J("stack_tip", "spine", (-0.07 * S, 0.08 * S, 1.03 * S))
    arms(r, 0.66 * S, 0.14 * S, 0.17 * S, 0.16 * S, 0.014 * S, dark, 0.026 * S, plate, hand_s=(0.8, 1.0, 1.5))
    legs(r, hip, 0.065 * S, 0.19 * S, 0.016 * S, 0.016 * S, None, (0.07 * S, 0.17 * S, 0.02 * S), dark, plate, piston=plate)
    if kin:
        cyl("drum", 0.18 * S, 0.34 * S, r.W((0, 0.02 * S, 0.58 * S)), m=plate, parent=r.p("spine"), v=16)
        cyl("robe", 0.22 * S, 0.4 * S, r.W((0, 0.03 * S, 0.40 * S)), m=cloth, parent=r.p("spine"), r2=0.15 * S, v=14)
        tor("halo2", 0.2 * S, 0.01 * S, r.W((0, 0.09 * S, 0.9 * S)), rot=(math.pi / 2, 0, 0), m=dark, parent=r.p("head"))
    return r, hip, {"chest": (0, -0.3 * S, 0.60 * S)}

BUILD = {"friendly": build_friendly, "diesel": build_diesel, "tragic": build_tragic, "mix": build_mix}

def stoker(style, tag, origin, posename="stand", k=1.0, kin=False, yaw=0.0, smoke=True, light=True):
    r, hip, info = BUILD[style](tag, origin, k, kin); r.tag_style = style
    r.root.rotation_euler.z = math.radians(yaw)
    pose(r, posename, hip)
    if light:
        L = bpy.data.lights.new(f"{tag}_ember", "POINT"); L.energy = 1.5 * k * k; L.color = FIRE; L.shadow_soft_size = 0.02
        lo = bpy.data.objects.new(f"{tag}_emberL", L); sc.collection.objects.link(lo)
        lo.location = Vector(origin) + Vector(info["chest"]); setp(lo, r.j["spine"])
    if smoke:
        bpy.context.view_layer.update(); add_smoke(r.j["stack_tip"].matrix_world.translation, k)
    if posename == "carry": add_sticks(r, k)
    return r

# ---------------------------------------------------------------- world props
def add_smoke(p, k=1.0):
    sm = bpy.data.materials.new("smoke"); sm.use_nodes = True; nt = sm.node_tree
    for n in list(nt.nodes):
        if n.type == "BSDF_PRINCIPLED": nt.nodes.remove(n)
    pv = nt.nodes.new("ShaderNodeVolumePrincipled"); pv.inputs["Color"].default_value = (0.78, 0.79, 0.81, 1); pv.inputs["Density"].default_value = 2.2
    nt.links.new(pv.outputs[0], nt.nodes["Material Output"].inputs["Volume"])
    for i in range(9):
        t = i / 8
        q = p + Vector((0.10 * t * t * 3 * k, 0.04 * t * k, (0.04 + 0.55 * t) * k))
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=(0.02 + 0.04 * t) * k, location=q)
        o = bpy.context.object; o.name = "smoke"; o.data.materials.append(sm)
        o.scale = (1, 1, 1.3)

def add_sticks(r, k=1.0):
    wood = mat("wood", (0.30, 0.27, 0.24), (0.22, 0.20, 0.19), rough=0.95, scale=40)
    bpy.context.view_layer.update()
    a = r.j["ha_L"].matrix_world.translation; b = r.j["ha_R"].matrix_world.translation
    c = (a + b) / 2 + Vector((0, -0.02 * k, 0.03 * k))
    ang = math.atan2((a - b).y, (a - b).x)
    for i in range(7):
        off = Vector(((rnd.random() - 0.5) * 0.06 * k, (rnd.random() - 0.5) * 0.06 * k, (rnd.random() - 0.5) * 0.05 * k))
        cyl("stick", (0.010 + 0.006 * rnd.random()) * k, (0.55 + 0.25 * rnd.random()) * k, c + off,
            rot=(0, math.pi / 2 + (rnd.random() - 0.5) * 0.2, ang + (rnd.random() - 0.5) * 0.25), m=wood, v=6)

def campfire(p, scale=1.0):
    stone = mat("stone", (0.42, 0.42, 0.43), (0.33, 0.33, 0.34), rough=0.9)
    wood = mat("wood", (0.30, 0.27, 0.24), (0.22, 0.20, 0.19), rough=0.95, scale=40)
    char = mat("char", (0.16, 0.15, 0.15), rough=1.0)
    fl = mat("fireflame", (1, 0.5, 0.1), emit=FIRE, estr=2.5)
    p = Vector(p)
    for i in range(9):
        a = i / 9 * math.tau
        sph("stone", 0.05 * scale, p + Vector((math.cos(a) * 0.22, math.sin(a) * 0.22, 0.02)) * 1, s=(1.2, 1, 0.7), m=stone, seg=8)
    for i in range(4):
        a = i / 4 * math.tau + 0.3
        cyl("log", 0.022 * scale, 0.32 * scale, p + Vector((math.cos(a) * 0.06, math.sin(a) * 0.06, 0.06)), rot=(math.radians(62), 0, a + math.pi / 2), m=char, v=8)
    for i, (dx, h) in enumerate(((0, 0.24), (0.05, 0.16), (-0.05, 0.18))):
        cyl("flame", 0.05 * scale, h * scale, p + Vector((dx, 0.01 * i, h / 2 + 0.05)), r2=0.004, m=fl, v=10)
    L = bpy.data.lights.new("campfire", "POINT"); L.energy = 70; L.color = FIRE; L.shadow_soft_size = 0.1
    lo = bpy.data.objects.new("campfireL", L); sc.collection.objects.link(lo); lo.location = p + Vector((0, 0, 0.25))
    add_smoke(p + Vector((0, 0, 0.35)), 1.0)

def dead_tree(p, h):
    bark = mat("bark", (0.26, 0.25, 0.25), (0.20, 0.20, 0.20), rough=1.0, scale=20)
    p = Vector(p)
    cyl("trunk", 0.08 * h / 8, h, p + Vector((0, 0, h / 2)), m=bark, v=8, r2=0.01)
    for i in range(5):
        z = h * (0.35 + 0.12 * i); a = rnd.random() * math.tau; L = h * (0.18 - 0.025 * i)
        cyl("branch", 0.015, L, p + Vector((math.cos(a) * L / 2, math.sin(a) * L / 2, z)), rot=(math.radians(70), 0, a + math.pi / 2), m=bark, v=5, r2=0.003)

def world(fog=0.022, dusk=True, ground=True, trees=True):
    global FOGD
    FOGD = float(os.environ.get("FOG", fog)); fog = 0
    w = bpy.data.worlds.new("sky"); sc.world = w; w.use_nodes = True; nt = w.node_tree
    bg = nt.nodes["Background"]; bg.inputs["Color"].default_value = (0.36, 0.40, 0.50, 1); bg.inputs["Strength"].default_value = BGS
    if fog > 0:  # lit fog: scatter + a pale emission so the distance turns to pale grey, not black
        pv = nt.nodes.new("ShaderNodeVolumePrincipled"); pv.inputs["Color"].default_value = (0.85, 0.87, 0.9, 1)
        pv.inputs["Density"].default_value = fog
        pv.inputs["Emission Color"].default_value = (0.62, 0.65, 0.71, 1); pv.inputs["Emission Strength"].default_value = fog * 1.6
        nt.links.new(pv.outputs[0], nt.nodes["World Output"].inputs["Volume"])
    sun = bpy.data.lights.new("sun", "SUN"); sun.energy = 1.1; sun.color = (0.80, 0.84, 0.95); sun.angle = math.radians(6)
    so = bpy.data.objects.new("sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(76), 0, math.radians(-35))
    if ground:
        bpy.ops.mesh.primitive_plane_add(size=140, location=(0, 0, 0)); g = bpy.context.object; g.name = "ground"
        sub = g.modifiers.new("s", "SUBSURF"); sub.subdivision_type = "SIMPLE"; sub.levels = 6; sub.render_levels = 6
        tx = bpy.data.textures.new("n", "CLOUDS"); tx.noise_scale = 3.0
        d = g.modifiers.new("d", "DISPLACE"); d.texture = tx; d.strength = 0.12
        g.data.materials.append(mat("snow", (0.78, 0.80, 0.84), (0.70, 0.72, 0.77), rough=0.9, scale=4))
        bpy.ops.object.shade_smooth()
    if trees:
        for (x, y, h) in ((-4, 9, 7), (3.5, 12, 8), (7, 7, 6), (-8, 15, 9), (0.5, 20, 8), (-12, 6, 6), (11, 18, 9), (-2, 30, 10), (9, 30, 9)):
            dead_tree((x, y, 0), h)

def human(p, yaw=0):
    bpy.ops.import_scene.fbx(filepath=MANQ)
    objs = [o for o in bpy.context.selected_objects]
    sil = mat("silhouette", (0.30, 0.31, 0.33), rough=0.8)
    root = [o for o in objs if o.parent is None]
    for o in objs:
        if o.type == "MESH": o.data.materials.clear(); o.data.materials.append(sil)
    for o in root:
        o.location = Vector(p); o.rotation_euler.z = math.radians(yaw)
        bpy.context.view_layer.update()
        # scale to 1.8 m
        h = max((o2.matrix_world @ Vector(c)).z for o2 in objs if o2.type == "MESH" for c in o2.bound_box)
        f = 1.8 / h; o.scale = (o.scale[0] * f, o.scale[1] * f, o.scale[2] * f)

def snow_mound(p, r=0.45):
    sph("mound", r, Vector(p) + Vector((0, 0, -r * 0.55)), s=(1.3, 1.1, 0.7), m=mat("snow", (0.78, 0.80, 0.84), (0.70, 0.72, 0.77), rough=0.9, scale=4), seg=20)

def camera(loc, tgt, lens=40, ortho=None, res=(1280, 800)):
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    if ortho: cam.data.type = "ORTHO"; cam.data.ortho_scale = ortho
    else: cam.data.lens = lens
    cam.data.clip_end = 400
    sc.render.resolution_x, sc.render.resolution_y = res

FOGD = 0.0
BGS = 0.5
def render(fn):
    sc.render.filepath = os.path.join(OUT, fn); bpy.ops.render.render(write_still=True)
    if FOGD <= 0: return
    # transmittance pass: emission = exp(-density * depth); sky = 0 (full fog); smoke hidden
    dm = bpy.data.materials.new("depthT"); dm.use_nodes = True; nt = dm.node_tree
    bs = nt.nodes["Principled BSDF"]; bs.inputs["Base Color"].default_value = (0, 0, 0, 1); bs.inputs["Roughness"].default_value = 1
    bs.inputs["Specular IOR Level"].default_value = 0; bs.inputs["Emission Color"].default_value = (1, 1, 1, 1)
    cd = nt.nodes.new("ShaderNodeCameraData"); m1 = nt.nodes.new("ShaderNodeMath"); m1.operation = "MULTIPLY"; m1.inputs[1].default_value = -FOGD
    ex = nt.nodes.new("ShaderNodeMath"); ex.operation = "EXPONENT"
    nt.links.new(cd.outputs["View Z Depth"], m1.inputs[0]); nt.links.new(m1.outputs[0], ex.inputs[0]); nt.links.new(ex.outputs[0], bs.inputs["Emission Strength"])
    sv = bpy.data.materials.new("smokeT"); sv.use_nodes = True; snt = sv.node_tree
    for n in list(snt.nodes):
        if n.type == "BSDF_PRINCIPLED": snt.nodes.remove(n)
    pv = snt.nodes.new("ShaderNodeVolumePrincipled"); pv.inputs["Density"].default_value = 6.0; pv.inputs["Color"].default_value = (0, 0, 0, 1)
    pv.inputs["Emission Color"].default_value = (1, 1, 1, 1); pv.inputs["Emission Strength"].default_value = 6.0
    snt.links.new(pv.outputs[0], snt.nodes["Material Output"].inputs["Volume"])
    smk = {}
    for o in sc.objects:
        if o.name.startswith("smoke"): smk[o.name] = o.data.materials[0]; o.data.materials[0] = sv
    saved = {}
    for o in sc.objects:
        if o.type in ("MESH", "CURVE", "FONT") and not o.name.startswith("smoke"):
            saved[o.name] = [sl.material for sl in o.material_slots]
            if not o.material_slots: o.data.materials.append(dm)
            for sl in o.material_slots: sl.link = "OBJECT"; sl.material = dm
    w = sc.world; bg = w.node_tree.nodes["Background"]; bg.inputs["Strength"].default_value = 0.0
    vt = sc.view_settings.view_transform; sc.view_settings.view_transform = "Standard"
    smp = sc.eevee.taa_render_samples; sc.eevee.taa_render_samples = 8
    sc.render.filepath = os.path.join(OUT, fn.replace(".png", "_T.png")); bpy.ops.render.render(write_still=True)
    open(os.path.join(OUT, fn.replace(".png", "_T.txt")), "w").write(str(FOGD))
    for n, ms in saved.items():
        o = sc.objects[n]
        for sl, m in zip(o.material_slots, ms): sl.material = m; sl.link = "DATA"
    bg.inputs["Strength"].default_value = BGS; sc.eevee.taa_render_samples = smp
    for n, m in smk.items(): sc.objects[n].data.materials[0] = m

# ---------------------------------------------------------------- shots
st = STYLE
if SHOT == "main":
    world(fog=0.028)
    stoker(st, "a", (0, 0, 0), "walk", yaw=-25)
    stoker(st, "b", (-2.2, 7.5, 0), "carry", yaw=30)
    camera((1.05, -2.0, 0.8), (0.02, 0, 0.52), lens=40, res=(1280, 800))
    render(f"{st}_main.png")
elif SHOT in ("front", "side"):
    world(fog=0.0, trees=False)
    stoker(st, "a", (0, 0, 0), "stand", yaw=0 if SHOT == "front" else -90)
    human((0.85, 0.25, 0), yaw=0 if SHOT == "front" else -90)
    camera((0.42, -12, 0.95), (0.42, 0, 0.95), ortho=2.25, res=(560, 720))
    render(f"{st}_{SHOT}.png")
elif SHOT == "carry":
    world(fog=0.03)
    stoker(st, "a", (0, 0, 0), "carry", yaw=-30)
    camera((1.0, -1.9, 0.9), (0, 0, 0.45), lens=38, res=(560, 720))
    render(f"{st}_carry.png")
elif SHOT == "sit":
    world(fog=0.03)
    stoker(st, "a", (0, 0.45, 0), "sit", yaw=0, smoke=True)
    stoker(st, "b", (0.55, 0.0, 0), "sit", yaw=90, smoke=True)
    campfire((0, -0.15, 0))
    camera((-1.2, -1.6, 0.95), (0.1, 0.1, 0.3), lens=36, res=(560, 720))
    render(f"{st}_sit.png")
elif SHOT == "frozen":
    world(fog=0.03)
    stoker(st, "a", (0, 0, 0), "frozen", yaw=20, smoke=False, light=False)
    frostify()
    snow_mound((0, 0, 0), 0.38)
    camera((1.0, -1.5, 0.7), (0, 0, 0.25), lens=40, res=(560, 720))
    render(f"{st}_frozen.png")
elif SHOT == "kin":
    world(fog=0.02)
    stoker(st, "big", (0, 0, 0), "walk", k=3.0, kin=True, yaw=-15)
    stoker(st, "a", (1.35, -0.4, 0), "stand", yaw=-20)
    human((2.15, 0.2, 0), yaw=-20)
    camera((2.4, -6.2, 1.7), (0.9, 0, 1.35), lens=35, res=(960, 720))
    render(f"{st}_kin.png")
elif SHOT == "lineup":
    world(fog=0.0, trees=False)
    for i, s in enumerate(("friendly", "diesel", "tragic", "mix")):
        stoker(s, s[:2], (-2.4 + 1.25 * i, 0, 0), "stand", yaw=-20)
    human((2.75, 0.3, 0), yaw=-20)
    camera((0.15, -9, 1.0), (0.15, 0, 0.75), lens=50, res=(1600, 700))
    render("lineup.png")
elif SHOT.startswith("fog"):
    D = int(SHOT[3:])
    world(fog=0.028)
    for i, s in enumerate(("friendly", "diesel", "tragic", "mix")):
        stoker(s, s[:2], (-4.5 + 3.0 * i, D, 0), "walk", yaw=-30 + 20 * i)
    camera((0, -2.0, 2.1), (0, D, 0.6), lens=24, res=(1280, 720))   # third-person height, ~74 deg vertical-ish wide view
    render(f"fog_{D}m.png")
print("SHOT DONE", SHOT, STYLE)
