# MOB-LOOK-4 / stoker_look_v04: G = traced from the director's front + side sketch (gpart.py), in the v02/v03 scenes. Eevee.
# Built on stoker_look_v03/stoker3.py (same world, camera, light, fog pass).
# usage: blender -b --python stoker3.py -- <shot> <option> <outdir>
#   shot: edge | night | frozen | fog25 | fog38 | turn | core | ortho_front | ortho_side   option: G | GD (surface detail) | all
# F / FE = the director's sketch (hand-modelled in fpart.py, 0.80 m, the back-heater core in the chest)
import bpy, math, sys, os, random
from mathutils import Vector, Euler, Matrix

A = sys.argv[sys.argv.index("--") + 1:]
SHOT, LOOK, OUT = A[0], A[1], A[2]
ROOT = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker"
FILE = {"A": f"{ROOT}/tripo_v02/diesel/stoker_diesel_a.fbx"}
for k in ("B", "C", "D", "E", "E2"): FILE[k] = f"{ROOT}/tripo_v03/{k}/stoker_{k}_a.fbx"
rnd = random.Random(11)
H = 0.9                                   # Stoker height in metres
# leg cut height as a fraction of model height, and the lateral axis sign test (model front faces -Y after the fix)
# per option: leg cut height and ember height (fractions of H), standing pitch, night circle radius, stance squeeze
HIP = {"F": 0.25, "FE": 0.25, "A": 0.36, "B": 0.40, "C": 0.34, "D": 0.30, "E": 0.28, "E2": 0.28}
EMB = {"F": 0.52, "FE": 0.52, "A": 0.58, "B": 0.42, "C": 0.60, "D": 0.55, "E": 0.55, "E2": 0.40}
PITCH = {"G": 3, "GD": 3, "F": 3, "FE": 9, "A": 4, "B": 8, "C": 14, "D": 6, "E": 10, "E2": 6}
RAD = {"G": 0.74, "GD": 0.74, "F": 0.72, "FE": 0.74, "A": 0.80, "B": 0.62, "C": 0.70, "D": 0.62, "E": 0.66, "E2": 0.66}
SQUEEZE = {"A": 0.70}
FIX = {"C": 90}          # extra mesh yaw where Tripo did not face the model +X
LOOKS = ("G", "GD")

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.eevee.taa_render_samples = int(os.environ.get("SAMPLES", "32"))
try: sc.eevee.use_raytracing = True
except Exception: pass
FIRE = (1.0, 0.24, 0.03)

# ------------------------------------------------------------------ helpers
def setp(o, p):
    bpy.context.view_layer.update(); o.parent = p; o.matrix_parent_inverse = p.matrix_world.inverted()

def simple_mat(name, c, rough=0.9, emit=None, es=0.0):
    m = bpy.data.materials.get(name)
    if m: return m
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = rough
    if emit: b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = es
    return m

def stoker_material(m, snow=0.25, frozen=False):
    """Fire glow from the texture's own hot pixels; snow on up-facing surfaces; frozen = dark firebox + frost."""
    nt = m.node_tree; N = nt.nodes; L = nt.links
    bs = [n for n in N if n.bl_idname == "ShaderNodeBsdfPrincipled"][0]
    lk = bs.inputs["Base Color"].links[0]; col = lk.from_socket
    hsv = N.new("ShaderNodeSeparateColor"); hsv.mode = "HSV"; L.new(col, hsv.inputs[0])
    def mr(sock, a, b):
        n = N.new("ShaderNodeMapRange"); n.inputs[1].default_value = a; n.inputs[2].default_value = b; n.clamp = True
        L.new(sock, n.inputs[0]); return n.outputs[0]
    def mul(x, y):
        n = N.new("ShaderNodeMath"); n.operation = "MULTIPLY"; n.use_clamp = True; L.new(x, n.inputs[0])
        if isinstance(y, float): n.inputs[1].default_value = y
        else: L.new(y, n.inputs[1])
        return n.outputs[0]
    hue_ok = N.new("ShaderNodeMath"); hue_ok.operation = "LESS_THAN"; hue_ok.inputs[1].default_value = 0.14; L.new(hsv.outputs[0], hue_ok.inputs[0])
    hot = mul(mul(mr(hsv.outputs[1], 0.50, 0.75), mr(hsv.outputs[2], 0.45, 0.75)), hue_ok.outputs[0])
    # snow / frost mask: world up-facing normal, broken by noise
    geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sep.inputs[0])
    nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 22; nz.inputs["Detail"].default_value = 4
    up = N.new("ShaderNodeMath"); up.operation = "ADD"; L.new(sep.outputs[2], up.inputs[0])
    nzs = mul(nz.outputs["Fac"], 0.5); L.new(nzs, up.inputs[1])
    snowm = mr(up.outputs[0], 1.05 - snow, 1.25 - snow)
    tint = N.new("ShaderNodeMix"); tint.data_type = "RGBA"; L.new(col, tint.inputs[6])
    frost = 0.22 if frozen else 0.0
    tint.inputs[7].default_value = (0.80, 0.83, 0.88, 1); tint.inputs[0].default_value = frost
    dark = N.new("ShaderNodeMix"); dark.data_type = "RGBA"; L.new(tint.outputs[2], dark.inputs[6])
    dark.inputs[7].default_value = (0.10, 0.10, 0.11, 1)
    L.new(hot if frozen else mul(hot, 0.0), dark.inputs[0])
    sn = N.new("ShaderNodeMix"); sn.data_type = "RGBA"; L.new(snowm, sn.inputs[0]); L.new(dark.outputs[2], sn.inputs[6])
    sn.inputs[7].default_value = (0.86, 0.88, 0.92, 1)
    L.new(sn.outputs[2], bs.inputs["Base Color"])
    rmix = N.new("ShaderNodeMix"); rmix.data_type = "FLOAT"; L.new(snowm, rmix.inputs[0]); rmix.inputs[3].default_value = 0.85
    if bs.inputs["Roughness"].links: L.new(bs.inputs["Roughness"].links[0].from_socket, rmix.inputs[2])
    else: rmix.inputs[2].default_value = 0.7
    L.new(rmix.outputs[0], bs.inputs["Roughness"])
    if not frozen:
        ec = N.new("ShaderNodeMix"); ec.data_type = "RGBA"; ec.inputs[0].default_value = 0.6; L.new(col, ec.inputs[6]); ec.inputs[7].default_value = (*FIRE, 1)
        L.new(ec.outputs[2], bs.inputs["Emission Color"]); L.new(mul(hot, 1.0), bs.inputs["Emission Strength"])
        st = N.new("ShaderNodeMath"); st.operation = "MULTIPLY"; L.new(hot, st.inputs[0]); st.inputs[1].default_value = 6.0
        L.new(st.outputs[0], bs.inputs["Emission Strength"])

class Stoker:
    """One imported Tripo model, cut into body + two legs (rigid, no skinning), on a root empty."""
    def __init__(s, look, loc=(0, 0, 0), yaw=0.0, snow=0.25, frozen=False):
        s.look = look
        before = set(bpy.data.objects)
        bpy.ops.import_scene.fbx(filepath=FILE[look])
        new = [o for o in bpy.data.objects if o not in before]
        me = [o for o in new if o.type == "MESH"][0]
        for o in new:
            if o is not me: bpy.data.objects.remove(o)
        me.parent = None
        bpy.context.view_layer.objects.active = me; me.select_set(True)
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        if look == "A":   # option A: drop the head-box antenna (thin column at the back corner, Tripo axes)
            import bmesh as _bm
            b = _bm.new(); b.from_mesh(me.data)
            dead = [f for f in b.faces if (lambda c: 0.12 < c.x < 0.23 and 0.05 < c.y < 0.15 and c.z > 0.83)(f.calc_center_median())]
            _bm.ops.delete(b, geom=dead, context="FACES"); b.to_mesh(me.data); b.free()
        me.data.transform(Matrix.Rotation(math.radians(-90 + FIX.get(look, 0)), 4, "Z"))      # Tripo front +X -> game front -Y
        zmax = max(v.co.z for v in me.data.vertices); me.data.transform(Matrix.Scale(H / zmax, 4))
        m = me.data.materials[0].copy(); me.data.materials[0] = m; stoker_material(m, snow, frozen)
        if look == "A":   # option A: a real exhaust stack (kitbash) in place of the thin antenna-like one
            iron = simple_mat("stackiron", (0.20, 0.20, 0.20), 0.75)
            bpy.ops.mesh.primitive_cylinder_add(vertices=10, radius=0.028, depth=0.34, location=(-0.13, 0.04, 0.88))
            st_ = bpy.context.object
            bpy.ops.mesh.primitive_cylinder_add(vertices=10, radius=0.042, depth=0.035, location=(-0.13, 0.04, 1.05))
            cap = bpy.context.object
            for o in (st_, cap): o.data.materials.append(iron)
            bpy.ops.object.select_all(action="DESELECT")
            for o in (me, st_, cap): o.select_set(True)
            bpy.context.view_layer.objects.active = me; bpy.ops.object.join()
        s.mat = m
        s.root = bpy.data.objects.new(f"root_{look}", None); sc.collection.objects.link(s.root)
        s.root.location = loc; s.root.rotation_euler.z = math.radians(yaw)
        # cut legs: faces whose centre is below the hip line go to a leg by side
        hip = HIP[look] * H; s.hip = hip
        import bmesh
        parts = {}
        for side in ("L", "R"):
            o = me.copy(); o.data = me.data.copy(); sc.collection.objects.link(o)
            bm = bmesh.new(); bm.from_mesh(o.data)
            keep = lambda f: f.calc_center_median().z < hip and ((f.calc_center_median().x > 0) == (side == "L"))
            bmesh.ops.delete(bm, geom=[f for f in bm.faces if not keep(f)], context="FACES"); bm.to_mesh(o.data); bm.free()
            parts[side] = o
        bm = bmesh.new(); bm.from_mesh(me.data)
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_center_median().z < hip], context="FACES"); bm.to_mesh(me.data); bm.free()
        s.body_piv = bpy.data.objects.new(f"body_{look}", None); sc.collection.objects.link(s.body_piv)
        s.body_piv.location = (0, 0, hip); s.body_piv.parent = s.root
        me.parent = s.body_piv; me.location = (0, 0, -hip)
        s.legs = {}
        xs = {sd: sum(v.co.x for v in parts[sd].data.vertices) / max(1, len(parts[sd].data.vertices)) for sd in parts}
        for sd, o in parts.items():
            pv = bpy.data.objects.new(f"hip_{look}_{sd}", None); sc.collection.objects.link(pv)
            sq = SQUEEZE.get(look, 1.0); pv.location = (xs[sd] * sq, 0, hip); pv.parent = s.root
            o.parent = pv; o.location = (-xs[sd], 0, -hip); s.legs[sd] = pv
        s.body = me
        if not frozen:
            Lt = bpy.data.lights.new(f"ember_{look}", "POINT"); Lt.energy = 2.5; Lt.color = FIRE; Lt.shadow_soft_size = 0.03
            lo = bpy.data.objects.new(f"emberL_{look}", Lt); sc.collection.objects.link(lo); lo.parent = s.body_piv
            lo.location = (0, -0.32, EMB[look] * H - hip)
        bpy.context.view_layer.update()

    def pose(s, legL=0.0, legR=0.0, pitch=0.0, roll=0.0, drop=0.0, yaw=0.0, lift=0.0):
        s.legs["L"].rotation_euler = Euler((math.radians(legL), 0, 0)); s.legs["R"].rotation_euler = Euler((math.radians(legR), 0, 0))
        s.body_piv.rotation_euler = Euler((math.radians(pitch), math.radians(roll), math.radians(yaw)))
        s.body_piv.location.z = s.hip - drop + lift
        for sd in s.legs.values(): sd.location.z = s.hip - drop
        bpy.context.view_layer.update()

    def sit(s):
        k = s.hip
        s.pose(legL=-80, legR=-80, pitch=-6, drop=k * 0.92)

    def smoke_tip(s):
        bpy.context.view_layer.update()
        vs = [s.body.matrix_world @ v.co for v in s.body.data.vertices]
        top = max(vs, key=lambda p: p.z); return top

# ------------------------------------------------------------------ world props
def smoke(p, k=1.0, n=10, dens=2.0):
    sm = bpy.data.materials.get("smoke")
    if not sm:
        sm = bpy.data.materials.new("smoke"); sm.use_nodes = True; nt = sm.node_tree
        for x in list(nt.nodes):
            if x.type == "BSDF_PRINCIPLED": nt.nodes.remove(x)
        pv = nt.nodes.new("ShaderNodeVolumePrincipled"); pv.inputs["Color"].default_value = (0.78, 0.79, 0.81, 1); pv.inputs["Density"].default_value = dens
        nt.links.new(pv.outputs[0], nt.nodes["Material Output"].inputs["Volume"])
    for i in range(n):
        t = i / (n - 1)
        q = p + Vector((0.12 * t * t * 3 * k, 0.05 * t * k, (0.03 + 0.6 * t) * k))
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=(0.015 + 0.04 * t) * k, location=q)
        o = bpy.context.object; o.name = "smoke"; o.data.materials.append(sm); o.scale = (1, 1, 1.3)

def campfire(p, size=1.0, light=60):
    stone = simple_mat("stone", (0.40, 0.40, 0.41)); char = simple_mat("char", (0.12, 0.11, 0.11), 1.0)
    fl = simple_mat("flame", (1, 0.25, 0.04), 0.5, (1.0, 0.16, 0.02), 1.2); emb = simple_mat("embers", (0.5, 0.2, 0.05), 0.8, FIRE, 2.0)
    p = Vector(p)
    for i in range(8):
        a = i / 8 * math.tau + rnd.random() * 0.3
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.055 * size, location=p + Vector((math.cos(a), math.sin(a), 0.1)) * 0.2 * size)
        o = bpy.context.object; o.scale = (1.3, 1.0, 0.7); o.data.materials.append(stone)
    for i in range(4):
        a = i / 4 * math.tau + 0.4
        bpy.ops.mesh.primitive_cylinder_add(vertices=7, radius=0.02 * size, depth=0.3 * size, location=p + Vector((math.cos(a) * 0.05, math.sin(a) * 0.05, 0.05)) * 1,
                                            rotation=(math.radians(62), 0, a + math.pi / 2))
        bpy.context.object.data.materials.append(char)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.07 * size, location=p + Vector((0, 0, 0.01))); o = bpy.context.object; o.scale = (1, 1, 0.3); o.data.materials.append(emb)
    for dx, dy, h, r in ((0, 0, 0.20, 0.05), (0.035, 0.02, 0.13, 0.035), (-0.035, -0.01, 0.15, 0.035)):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3, radius=r * size, location=p + Vector((dx, dy, (0.04 + h * 0.45) * size)))
        o = bpy.context.object; o.scale = (1, 1, h / r * 0.5); o.data.materials.append(fl)
        bm = o.modifiers.new("t", "SIMPLE_DEFORM"); bm.deform_method = "TAPER"; bm.factor = -0.9; bm.deform_axis = "Z"
    Lt = bpy.data.lights.new("fire", "POINT"); Lt.energy = light * size; Lt.color = FIRE; Lt.shadow_soft_size = 0.08
    lo = bpy.data.objects.new("fireL", Lt); sc.collection.objects.link(lo); lo.location = p + Vector((0, 0, 0.22 * size))
    smoke(p + Vector((0, 0, 0.3 * size)), 1.2 * size, 12, 1.4)

def dead_tree(p, h):
    bark = simple_mat("bark", (0.22, 0.21, 0.21), 1.0); p = Vector(p)
    bpy.ops.mesh.primitive_cone_add(vertices=8, radius1=0.09 * h / 8, radius2=0.01, depth=h, location=p + Vector((0, 0, h / 2)))
    bpy.context.object.data.materials.append(bark)
    for i in range(5):
        z = h * (0.35 + 0.12 * i); a = rnd.random() * math.tau; Lb = h * (0.18 - 0.025 * i)
        bpy.ops.mesh.primitive_cone_add(vertices=5, radius1=0.016, radius2=0.002, depth=Lb,
                                        location=p + Vector((math.cos(a) * Lb / 2, math.sin(a) * Lb / 2, z)), rotation=(math.radians(70), 0, a + math.pi / 2))
        bpy.context.object.data.materials.append(bark)

def ground(size=160, disp=0.10):
    bpy.ops.mesh.primitive_plane_add(size=size); g = bpy.context.object; g.name = "ground"
    sub = g.modifiers.new("s", "SUBSURF"); sub.subdivision_type = "SIMPLE"; sub.levels = sub.render_levels = 7
    tx = bpy.data.textures.new("n", "CLOUDS"); tx.noise_scale = 2.5
    d = g.modifiers.new("d", "DISPLACE"); d.texture = tx; d.strength = disp
    m = bpy.data.materials.new("snowground"); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]
    nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 3
    mx = nt.nodes.new("ShaderNodeMix"); mx.data_type = "RGBA"; mx.inputs[6].default_value = (0.80, 0.82, 0.86, 1); mx.inputs[7].default_value = (0.70, 0.73, 0.78, 1)
    nt.links.new(nz.outputs["Fac"], mx.inputs[0]); nt.links.new(mx.outputs[2], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = 0.85
    g.data.materials.append(m); bpy.ops.object.shade_smooth(); return g

def sky(col, strength, sun_e, sun_col, sun_rot):
    w = bpy.data.worlds.new("sky"); sc.world = w; w.use_nodes = True
    bg = w.node_tree.nodes["Background"]; bg.inputs["Color"].default_value = (*col, 1); bg.inputs["Strength"].default_value = strength
    s = bpy.data.lights.new("sun", "SUN"); s.energy = sun_e; s.color = sun_col; s.angle = math.radians(5)
    so = bpy.data.objects.new("sun", s); sc.collection.objects.link(so); so.rotation_euler = sun_rot
    return bg

def camera(loc, tgt, lens=40, res=(1280, 800)):
    c = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(c); sc.camera = c
    c.location = loc; c.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    c.data.lens = lens; c.data.clip_end = 400; sc.render.resolution_x, sc.render.resolution_y = res

def footprints(start, end, step=0.28, w=0.07, dark=(0.52, 0.56, 0.66)):
    m = simple_mat("print", dark, 0.95)
    s, e = Vector(start), Vector(end); d = (e - s); n = int(d.length / step); dirn = d.normalized(); side = Vector((-dirn.y, dirn.x, 0))
    ang = math.atan2(dirn.y, dirn.x)
    for i in range(n):
        p = s + dirn * (i * step) + side * (w if i % 2 else -w)
        bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=0.05, depth=0.002, location=(p.x, p.y, 0.013), rotation=(0, 0, ang))
        o = bpy.context.object; o.scale = (1.5, 0.9, 1); o.data.materials.append(m)

def drift(p, yaw, size=1.0):
    m = bpy.data.materials.get("snowground")
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32, ring_count=16, radius=0.5 * size, location=Vector(p) + Vector((0, 0, -0.18 * size)))
    o = bpy.context.object; o.scale = (1.5, 0.75, 0.62); o.rotation_euler.z = math.radians(yaw)
    tx = bpy.data.textures.new("dn", "CLOUDS"); tx.noise_scale = 0.3
    dm = o.modifiers.new("d", "DISPLACE"); dm.texture = tx; dm.strength = 0.06
    o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o

# ------------------------------------------------------------------ fog by depth pass (same method as v01)
FOGD = 0.0; BGS = 1.0
def render(fn):
    sc.render.filepath = os.path.join(OUT, fn); bpy.ops.render.render(write_still=True)
    if FOGD <= 0: return
    dm = bpy.data.materials.new("depthT"); dm.use_nodes = True; nt = dm.node_tree; b = nt.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Specular IOR Level"].default_value = 0; b.inputs["Emission Color"].default_value = (1, 1, 1, 1)
    cd = nt.nodes.new("ShaderNodeCameraData"); m1 = nt.nodes.new("ShaderNodeMath"); m1.operation = "MULTIPLY"; m1.inputs[1].default_value = -FOGD
    ex = nt.nodes.new("ShaderNodeMath"); ex.operation = "EXPONENT"
    nt.links.new(cd.outputs["View Z Depth"], m1.inputs[0]); nt.links.new(m1.outputs[0], ex.inputs[0]); nt.links.new(ex.outputs[0], b.inputs["Emission Strength"])
    sv = bpy.data.materials.new("smokeT"); sv.use_nodes = True; snt = sv.node_tree
    for n in list(snt.nodes):
        if n.type == "BSDF_PRINCIPLED": snt.nodes.remove(n)
    pv = snt.nodes.new("ShaderNodeVolumePrincipled"); pv.inputs["Density"].default_value = 3.0; pv.inputs["Color"].default_value = (0, 0, 0, 1)
    pv.inputs["Emission Color"].default_value = (1, 1, 1, 1); pv.inputs["Emission Strength"].default_value = 3.0
    snt.links.new(pv.outputs[0], snt.nodes["Material Output"].inputs["Volume"])
    saved = {}
    for o in sc.objects:
        if o.type in ("MESH", "CURVE", "FONT"):
            saved[o.name] = [sl.material for sl in o.material_slots]
            for sl in o.material_slots: sl.link = "OBJECT"; sl.material = sv if o.name.startswith("smoke") else dm
    lights = [o for o in sc.objects if o.type == "LIGHT"]
    for o in lights: o.hide_render = True
    bg = sc.world.node_tree.nodes["Background"]; bgs = bg.inputs["Strength"].default_value; bg.inputs["Strength"].default_value = 0
    smp = sc.eevee.taa_render_samples; sc.eevee.taa_render_samples = 8
    sc.render.filepath = os.path.join(OUT, fn.replace(".png", "_T.png")); bpy.ops.render.render(write_still=True)
    for n, ms in saved.items():
        o = sc.objects[n]
        for sl, m in zip(o.material_slots, ms): sl.material = m; sl.link = "DATA"
    for o in lights: o.hide_render = False
    bg.inputs["Strength"].default_value = bgs; sc.eevee.taa_render_samples = smp

exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v03/fpart.py", encoding="utf-8").read())
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "gpart.py"), encoding="utf-8").read())
def looks(): return LOOKS if LOOK == "all" else (LOOK,)

# ------------------------------------------------------------------ scenes (same camera + light for every look)
DUSK = dict(col=(0.36, 0.40, 0.50), strength=0.55, sun_e=1.0, sun_col=(0.80, 0.84, 0.95), sun_rot=(math.radians(78), 0, math.radians(-35)))
if SHOT == "edge":       # alone at the fog edge at dusk, watching the player's fire (player's fire in the foreground)
    sky((0.30, 0.34, 0.44), 0.32, 0.45, (0.75, 0.80, 0.95), (math.radians(84), 0, math.radians(-35))); ground(); FOGD = 0.07
    for x, y, h in ((-3, 12, 8), (2.5, 15, 9), (5, 9, 7), (-6, 18, 9), (0.8, 24, 10), (-9, 10, 7), (8, 20, 9)): dead_tree((x, y, 0), h)
    campfire((-0.55, 1.5, 0), 0.95, 70)
    st = make(LOOK, (0.45, 7.5, 0), yaw=-10, snow=0.3)       # faces the player's fire
    st.pose(pitch=PITCH[LOOK])
    smoke(st.smoke_tip(), 1.0)
    camera((0.10, -1.2, 0.80), (0.10, 7.5, 0.25), lens=40)
    render(f"{LOOK}_edge.png")
elif SHOT == "night":    # three of them round their own tiny fire at night
    sky((0.05, 0.07, 0.13), 0.22, 0.12, (0.6, 0.7, 1.0), (math.radians(55), 0, math.radians(40))); ground(); FOGD = 0.05
    for x, y, h in ((-3, 6, 8), (3, 8, 9), (6, 4, 7), (-6, 10, 9)): dead_tree((x, y, 0), h)
    campfire((0, 0, 0), 0.75, 35)
    for i, a in enumerate((0, 120, 240)):
        r = RAD[LOOK]; p = (math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r, 0)
        st = make(LOOK, p, yaw=a - 90, snow=0.35)    # face the fire (v02 had a + 90 = facing out, fixed)
        st.sit(); bpy.context.view_layer.update(); smoke(st.smoke_tip(), 0.8, 8)
    camera((1.15, -2.35, 1.15), (0, 0.05, 0.3), lens=38)
    render(f"{LOOK}_night.png")
elif SHOT == "frozen":   # frozen dead on a trail, firebox dark, drift against it
    sky((0.38, 0.41, 0.48), 0.55, 0.55, (0.85, 0.87, 0.95), (math.radians(70), 0, math.radians(-60))); ground(disp=0.03); FOGD = 0.04
    for x, y, h in ((-4, 10, 8), (3, 13, 9), (7, 8, 7), (-8, 16, 9)): dead_tree((x, y, 0), h)
    footprints((-0.6, 9, 0), (-0.05, 0.6, 0))
    st = make(LOOK, (0, 0, 0), yaw=34, snow=0.42, frozen=True)
    if LOOK.startswith(("F", "G")): st.pose(legL=-80, legR=-80, pitch=40, roll=-12, drop=st.hip * 0.9)
    elif LOOK == "A": st.pose(legL=-70, legR=-70, pitch=48, roll=-10, drop=st.hip * 0.95)
    else: st.pose(legL=-75, legR=-75, pitch=38, roll=-12, drop=st.hip * 0.9)
    drift((-0.38, 0.12, 0), 75, 1.0)          # wind-side drift banked against it
    camera((1.25, -1.65, 0.75), (0, 0.2, 0.28), lens=40)
    render(f"{LOOK}_frozen.png")
elif SHOT.startswith("walk"):  # 4-frame walk strip, side-on, same light, no fog
    f = int(SHOT[4:])
    sky(**DUSK); ground(disp=0.03)
    ph = (f + 0.5) / 4 * math.tau; sw = math.sin(ph)
    st = make(LOOK, (0, 0, 0), yaw=-90, snow=0.2)
    if LOOK == "friendly":   # waddle: legs short, body rolls side to side and bobs
        st.pose(legL=-26 * sw, legR=26 * sw, roll=9 * math.cos(ph), pitch=3, lift=0.015 * abs(math.cos(ph)))
    elif LOOK == "diesel":   # clank: stiff, long stride, body jolts down on each foot strike, no roll
        st.pose(legL=-30 * sw, legR=30 * sw, pitch=-2 + 3 * abs(sw), drop=0.035 * abs(math.cos(ph)))
    else:                    # stoop: bent forward, short careful steps, head down, slight sway
        st.pose(legL=-14 * sw, legR=14 * sw, pitch=20 + 3 * abs(sw), roll=3 * math.cos(ph), drop=0.02)
    smoke(st.smoke_tip(), 0.8, 8)
    camera((0, -3.4, 0.62), (0, 0, 0.45), lens=50, res=(560, 700))
    render(f"{LOOK}_walk{f}.png")
elif SHOT.startswith("fog"):
    D = int(SHOT[3:]); sky(**DUSK); ground(); FOGD = 0.028
    for i, lk in enumerate(LOOKS):
        st = make(lk, (-0.8 + 1.6 * i, D, 0), yaw=-15 + 8 * i, snow=0.3); smoke(st.smoke_tip(), 1.0)
    camera((0, -2.0, 2.1), (0, D, 0.6), lens=24, res=(1280, 720))
    render(f"fog_{D}m.png")
elif SHOT == "turn":     # clean turnaround of the prepared model (front, 3/4, side, back)
    sky(**DUSK); ground(disp=0.02)
    for i, a in enumerate((0, -40, -90, 180)):
        st = make(LOOK, (-1.65 + 1.1 * i, 0, 0), yaw=a, snow=0.25)
    camera((0, -6.5, 0.7), (0, 0, 0.45), lens=50, res=(1280, 520))
    render(f"{LOOK}_turn.png")
elif SHOT == "core":     # the core taken out (spoked, as he drew it), next to the player's pack for scale; body with the empty socket
    sky(**DUSK); ground(disp=0.02)
    st = make(LOOK, (-1.05, 0, 0), yaw=-20, snow=0.25, core_in=False)
    c = core_spoked(None, (0, -0.02, 0.135), 1.0, 0.8); c.rotation_euler.z = math.radians(-15)
    bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/Mannequin/Mannequin_v01.fbx")
    objs = list(bpy.context.selected_objects); sil = simple_mat("player", (0.30, 0.31, 0.33), 0.8)
    for o in objs:
        if o.type == "MESH": o.data.materials.clear(); o.data.materials.append(sil)
    rt = [o for o in objs if o.parent is None][0]; bpy.context.view_layer.update()
    h = max((o2.matrix_world @ Vector(cc)).z for o2 in objs if o2.type == "MESH" for cc in o2.bound_box); f = 1.8 / h
    rt.scale = tuple(v * f for v in rt.scale); rt.location = (1.25, 0.25, 0); bpy.context.view_layer.update()
    ys = [(o2.matrix_world @ Vector(cc)) for o2 in objs if o2.type == "MESH" for cc in o2.bound_box]; yback = max(v.y for v in ys)
    pk = bpy.data.objects.new("pack", None); sc.collection.objects.link(pk); pk.location = (1.25, 0.25, 0)
    steel = simple_mat("packsteel", (0.16, 0.17, 0.18), 0.45)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(1.25, yback + 0.10, 1.25)); pb = bpy.context.object; pb.scale = (0.34, 0.20, 0.50); pb.data.materials.append(simple_mat("packcloth", (0.26, 0.25, 0.22), 0.95)); setp(pb, pk)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(1.25, yback + 0.215, 1.31)); pp = bpy.context.object; pp.scale = (0.32, 0.03, 0.31); pp.data.materials.append(steel); setp(pp, pk)
    pc = core_spoked(pk, (1.25, yback + 0.253, 1.31), 1.0, 0.8, facing=1.0)
    rt.parent = pk; rt.matrix_parent_inverse = pk.matrix_world.inverted()
    pk.rotation_euler.z = math.radians(180 + 25)
    camera((0.15, -3.9, 1.05), (0.15, 0, 0.62), lens=40, res=(1280, 800))
    render(f"{LOOK}_core.png")
elif SHOT.startswith("ortho"):   # silhouette masks at exactly 1200 px/m for the overlay on his sketch
    sc.render.film_transparent = True; sky((1, 1, 1), 1.0, 0.0, (1, 1, 1), (0, 0, 0))
    OY = float(os.environ.get("G_YAW", "0")) if SHOT == "ortho_front" else 0.0   # right drawing is a slight 3/4 view: turn the model
    st = make(LOOK, (0, 0, 0), yaw=OY, snow=0.0)
    TAG = f"_y{abs(round(OY))}" if OY else ""
    c = bpy.data.objects.new("ocam", bpy.data.cameras.new("ocam")); sc.collection.objects.link(c); sc.camera = c
    c.data.type = "ORTHO"; c.data.ortho_scale = 1.0; sc.render.resolution_x, sc.render.resolution_y = 1200, 1000
    if SHOT == "ortho_front": c.location = (0, -5, 0.415); c.rotation_euler = (math.radians(90), 0, 0)
    else: c.location = (5, 0, 0.415); c.rotation_euler = (math.radians(90), 0, math.radians(90))
    sc.eevee.taa_render_samples = 4
    for keep in ("all", "torso", "arm", "core", "head"):
        for o in sc.objects:
            if o.type == "MESH":
                p_ = o.get("part", "core" if o.parent and o.parent.name.startswith("heat_core") else "")
                o.hide_render = not (keep == "all" or p_ == keep)
        render(f"{LOOK}_{SHOT}{TAG}_{keep}.png")
print("SHOT DONE", SHOT, LOOK)
