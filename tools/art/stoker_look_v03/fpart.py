# Option F = the director's sketch (stoker_director_sketch_2026-12-15.jpg), hand-modelled in Blender, rigid parts.
# 80 cm: rounded barrel/egg body with squared shoulders, a BIG round heat core on the chest (the approved 28 cm
# back-heater core, BACK-3 v04 numbers, one removable unit), small head with a slit visor, arms hanging, short legs.
# FE = the same body dressed by itself against the cold (blanket hood by cloth sim, applied = baked rigid folds).
# exec'd inside stoker3.py (uses its helpers: sc, FIRE, Stoker, simple_mat, bpy, math, Vector, Euler, Matrix).
HF = 0.80
STEEL_F = None

def fmat(name, base, snow=0.25, frozen=False, metal=0.55, rough=0.6, chip=0.35):
    """painted iron: base paint chipped to steel by noise, frost when dead, snow on up faces."""
    m = bpy.data.materials.new(name); m.use_nodes = True; N = m.node_tree.nodes; L = m.node_tree.links
    b = N["Principled BSDF"]; b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 18; nz.inputs["Detail"].default_value = 6
    cr = N.new("ShaderNodeMapRange"); cr.inputs[1].default_value = 0.62 - chip * 0.2; cr.inputs[2].default_value = 0.66 - chip * 0.2
    L.new(nz.outputs["Fac"], cr.inputs[0])
    paint = N.new("ShaderNodeMix"); paint.data_type = "RGBA"; L.new(cr.outputs[0], paint.inputs[0])
    paint.inputs[6].default_value = (*base, 1); paint.inputs[7].default_value = (0.17, 0.17, 0.18, 1)
    # soot/grime streaks: second noise darkens
    nz2 = N.new("ShaderNodeTexNoise"); nz2.inputs["Scale"].default_value = 4; nz2.inputs["Detail"].default_value = 3
    gr = N.new("ShaderNodeMix"); gr.data_type = "RGBA"; gr.blend_type = "MULTIPLY"; gr.inputs[0].default_value = 0.45
    L.new(paint.outputs[2], gr.inputs[6]); L.new(nz2.outputs["Color"], gr.inputs[7])
    fr = N.new("ShaderNodeMix"); fr.data_type = "RGBA"; fr.inputs[0].default_value = 0.3 if frozen else 0.0
    L.new(gr.outputs[2], fr.inputs[6]); fr.inputs[7].default_value = (0.78, 0.81, 0.86, 1)
    geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sep.inputs[0])
    nz3 = N.new("ShaderNodeTexNoise"); nz3.inputs["Scale"].default_value = 26
    ad = N.new("ShaderNodeMath"); ad.operation = "MULTIPLY_ADD"; L.new(nz3.outputs["Fac"], ad.inputs[0]); ad.inputs[1].default_value = 0.5
    L.new(sep.outputs[2], ad.inputs[2])
    sm = N.new("ShaderNodeMapRange"); sm.inputs[1].default_value = 1.05 - snow; sm.inputs[2].default_value = 1.2 - snow; L.new(ad.outputs[0], sm.inputs[0])
    sn = N.new("ShaderNodeMix"); sn.data_type = "RGBA"; L.new(sm.outputs[0], sn.inputs[0]); L.new(fr.outputs[2], sn.inputs[6])
    sn.inputs[7].default_value = (0.86, 0.88, 0.92, 1); L.new(sn.outputs[2], b.inputs["Base Color"])
    rr = N.new("ShaderNodeMix"); rr.data_type = "FLOAT"; L.new(sm.outputs[0], rr.inputs[0]); rr.inputs[2].default_value = rough; rr.inputs[3].default_value = 0.9
    L.new(rr.outputs[0], b.inputs["Roughness"])
    mm = N.new("ShaderNodeMix"); mm.data_type = "FLOAT"; L.new(sm.outputs[0], mm.inputs[0]); mm.inputs[2].default_value = metal; mm.inputs[3].default_value = 0.0
    L.new(mm.outputs[0], b.inputs["Metallic"])
    return m

def _o(): return bpy.context.object
def _put(o, m, par, smooth=False):
    o.data.materials.clear(); o.data.materials.append(m)
    if smooth:
        for p in o.data.polygons: p.use_smooth = True
    setp(o, par); return o

def fcube(m, par, size, loc, rot=(0, 0, 0), bev=0.0, smooth=False):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot); o = _o(); o.scale = size
    bpy.ops.object.transform_apply(scale=True)
    if bev > 0:
        bm_ = o.modifiers.new("b", "BEVEL"); bm_.width = bev; bm_.segments = 2
    return _put(o, m, par, smooth)

def fcyl(m, par, r, d, loc, rot=(0, 0, 0), v=16, smooth=True, r2=None):
    if r2 is None: bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=rot)
    else: bpy.ops.mesh.primitive_cone_add(vertices=v, radius1=r, radius2=r2, depth=d, location=loc, rotation=rot)
    return _put(_o(), m, par, smooth)

def fring(m, par, R, t, loc, rot=(math.pi / 2, 0, 0)):
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=t, major_segments=48, minor_segments=8, location=loc, rotation=rot)
    return _put(_o(), m, par, True)

def heat_core(par, C, W=1.0, glow=1.0):
    """The removable heat core = the approved 28 cm back-heater unit (BACK-3 v04 numbers), facing -Y."""
    s = 28 / 22; F = -1.0
    steel = simple_mat("coresteel", (0.16, 0.17, 0.18), 0.45); steel.node_tree.nodes["Principled BSDF"].inputs["Metallic"].default_value = 0.9
    dark = simple_mat("coredark", (0.03, 0.03, 0.035), 0.3)
    AMB = (1.0, 0.36, 0.06)
    segm = simple_mat(f"coreseg{W}", (0.05, 0.02, 0.01), 0.4, AMB, 1.1 * glow) if W > 0 else simple_mat("segoff", (0.03, 0.03, 0.03), 0.5, (0.7, 0.72, 0.75), 0.05)
    rot_m = simple_mat(f"corerot{W}", (0.05, 0.02, 0.01), 0.4, AMB, 0.35 * glow) if W > 0 else simple_mat("rotoff", (0.03, 0.02, 0.02), 0.5)
    blade = simple_mat("coreblade", (0.02, 0.02, 0.02), 0.4)
    core = bpy.data.objects.new("heat_core", None); sc.collection.objects.link(core); core.location = C
    if par is not None: setp(core, par)
    C = Vector(C); Y = lambda d: Vector((0, F * d, 0))
    RX = (math.pi / 2, 0, 0)
    fcyl(steel, core, 0.14, 0.05, C, RX, 48)                       # housing r 14 cm, 5 cm deep
    fring(steel, core, 0.14, 0.010, C + Y(0.025 + 0.006))          # rim
    fcyl(dark, core, 0.1247, 0.01, C + Y(0.027), RX, 48)            # dark face
    for i in range(12):
        a = math.radians(15 + 30 * i)
        p = C + Y(0.032) + Vector((-0.083 * s * math.sin(a), 0, 0.083 * s * math.cos(a)))
        fcube(segm, core, (0.036 * s, 0.016, 0.026 * s), p, (0, -a, 0))
        b_ = a + math.radians(15)
        fcube(steel, core, (0.006, 0.02, 0.034 * s), C + Y(0.034) + Vector((-0.083 * s * math.sin(b_), 0, 0.083 * s * math.cos(b_))), (0, -b_, 0))
    fring(steel, core, 0.063 * s, 0.004 * s, C + Y(0.034))           # divider
    fcyl(rot_m, core, 0.056 * s, 0.006, C + Y(0.035), RX, 32)        # rotor glow disc
    for i in range(5): fcube(blade, core, (0.02 * s, 0.004, 0.10 * s), C + Y(0.040), (0, math.radians(36 * i + 10), 0))
    fcyl(steel, core, 0.013 * s, 0.01, C + Y(0.043), RX, 16)         # hub
    for i in range(5):                                                # grille bars
        w = 2 * 0.056 * s * math.sqrt(max(0.0, 1 - ((i - 2) / 2.6) ** 2))
        fcube(steel, core, (w, 0.005, 0.005), C + Y(0.047) + Vector((0, 0, (i - 2) * 0.021 * s)))
    for sx in (-1, 1): fcube(steel, core, (0.025, 0.03, 0.05), C + Vector((sx * 0.10 * s, 0, -0.10 * s)))   # mount feet
    return core

def socket(par, C):
    """the empty chest socket left when the core is taken: dark recess, socket ring, two latch blocks, contacts."""
    dark = simple_mat("sockdark", (0.025, 0.025, 0.028), 0.6); steel = simple_mat("coresteel", (0.16, 0.17, 0.18), 0.45)
    C = Vector(C)
    fcyl(dark, par, 0.135, 0.03, C + Vector((0, 0.01, 0)), (math.pi / 2, 0, 0), 48)
    fring(steel, par, 0.148, 0.012, C + Vector((0, -0.012, 0)))
    for sx in (-1, 1): fcube(steel, par, (0.03, 0.03, 0.05), C + Vector((sx * 0.128, -0.01, -0.128)))
    for i in range(4): fcube(steel, par, (0.012, 0.01, 0.03), C + Vector((-0.045 + 0.03 * i, -0.004, 0.0)))

class StokerF(Stoker):
    def __init__(s, look, loc=(0, 0, 0), yaw=0.0, snow=0.25, frozen=False, core_in=True):
        s.look = look; hip = 0.20; s.hip = hip
        paint = fmat(f"fpaint{snow}{frozen}", (0.21, 0.22, 0.19), snow, frozen)
        iron = fmat(f"firon{snow}{frozen}", (0.15, 0.15, 0.16), snow, frozen, metal=0.8, rough=0.5, chip=0.1)
        dark = simple_mat("fvisor", (0.02, 0.02, 0.025), 0.15)
        s.root = bpy.data.objects.new(f"root_{look}", None); sc.collection.objects.link(s.root)
        s.root.location = loc; s.root.rotation_euler.z = math.radians(yaw)
        s.body_piv = bpy.data.objects.new(f"body_{look}", None); sc.collection.objects.link(s.body_piv)
        s.body_piv.location = (0, 0, hip); s.body_piv.parent = s.root
        bpy.context.view_layer.update()
        B = s.body_piv; z0 = hip
        # build in root space with the root at the origin, then the parenting keeps the offsets
        rl, rr = s.root.location.copy(), s.root.rotation_euler.copy(); s.root.location = (0, 0, 0); s.root.rotation_euler = (0, 0, 0)
        bpy.context.view_layer.update()
        # body: rounded barrel/egg, 0.19-0.62 m, 40 cm wide (the 28 cm core + rim must sit inside its outline)
        bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=14, radius=0.205, location=(0, 0, 0.425)); body = _o()
        body.scale = (1.0, 0.84, 1.13); bpy.ops.object.transform_apply(scale=True); _put(body, paint, B, True)
        s.body = body
        fcyl(iron, B, 0.16, 0.035, (0, 0, 0.215), v=24)                                # base band (the sketch's belt line)
        fcube(paint, B, (0.42, 0.27, 0.10), (0, 0.01, 0.600), bev=0.03, smooth=True)               # squared shoulders (yoke)
        fcube(iron, B, (0.425, 0.275, 0.012), (0, 0.01, 0.552))                           # yoke lip
        # small head with a slit visor on a short neck
        fcyl(iron, B, 0.045, 0.03, (0, 0.0, 0.660), v=12)
        fcube(paint, B, (0.15, 0.13, 0.125), (0, 0.0, 0.715), bev=0.014)
        fcube(dark, B, (0.115, 0.02, 0.018), (0, -0.063, 0.725))                         # visor slit
        fcube(iron, B, (0.13, 0.014, 0.010), (0, -0.069, 0.740))                        # brow over the slit
        fcyl(iron, B, 0.016, 0.03, (-0.082, 0.0, 0.73), (0, math.pi / 2, 0), v=10)      # side knob (in the sketch)
        # short exhaust at the back of the yoke (hidden from the front; gives the thin smoke)
        s.stack = fcyl(iron, B, 0.018, 0.16, (0.11, 0.10, 0.70), v=10)
        fcyl(iron, B, 0.026, 0.02, (0.11, 0.10, 0.785), v=10)
        # arms hang at the sides from the shoulder corners: rigid upper + fore + clamp hand
        for sx in (-1, 1):
            x = sx * 0.235
            fcyl(iron, B, 0.04, 0.05, (x, 0, 0.60), (0, math.pi / 2, 0), v=12)        # shoulder hub
            fcyl(paint, B, 0.038, 0.17, (x, 0, 0.51), v=10)
            fcyl(iron, B, 0.028, 0.03, (x, 0, 0.42), (0, math.pi / 2, 0), v=10)        # elbow
            fcyl(paint, B, 0.034, 0.15, (x, -0.01, 0.335), v=10)
            fcube(iron, B, (0.05, 0.05, 0.045), (x, -0.012, 0.245), bev=0.006)          # wrist block
            for fx in (-1, 1): fcube(iron, B, (0.012, 0.035, 0.06), (x + fx * 0.016, -0.02, 0.195))   # two-finger clamp
        if core_in: s.core = heat_core(B, (0, -0.172, 0.425), 0.0 if frozen else 1.0)
        else: socket(B, (0, -0.165, 0.425)); s.core = None
        fring(iron, B, 0.152, 0.010, (0, -0.160, 0.425))                                # socket lip on the body
        # short legs: thigh + shin as one rigid piece pivoting at the hip, wide snow feet
        s.legs = {}
        for sd, sx in (("L", 0.095), ("R", -0.095)):
            pv = bpy.data.objects.new(f"hip_{look}_{sd}", None); sc.collection.objects.link(pv)
            pv.location = (sx, 0, hip); pv.parent = s.root; bpy.context.view_layer.update()
            fcyl(iron, pv, 0.045, 0.05, (sx, 0, hip), (0, math.pi / 2, 0), v=12)
            fcyl(paint, pv, 0.042, 0.13, (sx, 0, hip - 0.07), v=12, r2=0.034)
            fcyl(iron, pv, 0.030, 0.06, (sx, -0.005, 0.06), v=10)
            fcube(iron, pv, (0.11, 0.16, 0.03), (sx, -0.02, 0.016), bev=0.008)
            s.legs[sd] = pv
        if look.endswith("E"): s.dress(snow)
        # ember light in front of the core
        if not frozen and core_in:
            Lt = bpy.data.lights.new(f"ember_{look}", "POINT"); Lt.energy = 3.0; Lt.color = FIRE; Lt.shadow_soft_size = 0.05
            lo = bpy.data.objects.new(f"emberL_{look}", Lt); sc.collection.objects.link(lo); lo.location = (0, -0.30, 0.425); setp(lo, B)
        s.root.location, s.root.rotation_euler = rl, rr
        bpy.context.view_layer.update()

    def dress(s, snow):
        """FE: blanket hood + cape by a short cloth sim over the body (then applied = baked rigid folds),
        rope at the neck, rag wraps on knees and elbows. The core stays uncovered: it is what keeps it alive."""
        B = s.body_piv
        wool = fmat(f"wool{snow}", (0.24, 0.23, 0.20), snow + 0.1, False, metal=0.0, rough=0.95, chip=0.0)
        canvas = fmat(f"canvas{snow}", (0.27, 0.25, 0.21), snow, False, metal=0.0, rough=0.95, chip=0.0)
        cols = [o for o in sc.objects if o.type == "MESH" and o.parent in (B,)]
        for o in cols:
            c = o.modifiers.new("col", "COLLISION"); o.collision.thickness_outer = 0.008; o.collision.cloth_friction = 40
        bpy.ops.mesh.primitive_grid_add(x_subdivisions=36, y_subdivisions=34, size=1, location=(0, 0.11, 0.88))
        cl = _o(); cl.scale = (0.66, 0.70, 1); bpy.ops.object.transform_apply(scale=True)
        # tear the hem: drop a few edge faces at random
        import bmesh as _bm, random as _r
        rr = _r.Random(5); b = _bm.new(); b.from_mesh(cl.data)
        edge = [f for f in b.faces if any(len(e.link_faces) == 1 for e in f.edges) and rr.random() < 0.28]
        _bm.ops.delete(b, geom=edge, context="FACES"); b.to_mesh(cl.data); b.free()
        cm = cl.modifiers.new("cloth", "CLOTH"); st = cm.settings
        st.quality = 6; st.mass = 0.25; st.tension_stiffness = 8; st.compression_stiffness = 8; st.bending_stiffness = 0.6
        cm.collision_settings.distance_min = 0.006; cm.collision_settings.use_self_collision = False
        cm.point_cache.frame_end = 60
        for f in range(1, 46): sc.frame_set(f)
        bpy.context.view_layer.objects.active = cl; cl.select_set(True)
        bpy.ops.object.modifier_apply(modifier="cloth")
        sc.frame_set(1)
        so = cl.modifiers.new("t", "SOLIDIFY"); so.thickness = 0.006
        for p in cl.data.polygons: p.use_smooth = True
        cl.data.materials.append(wool); setp(cl, B)
        for o in cols:
            for md in list(o.modifiers):
                if md.type == "COLLISION": o.modifiers.remove(md)
        # rope tie at the neck, holding the hood closed
        fring(canvas, B, 0.075, 0.010, (0, -0.005, 0.66), (0, 0, 0))
        # rag wraps on elbows and knees
        for sx in (-1, 1):
            fcyl(canvas, B, 0.046, 0.06, (sx * 0.235, 0, 0.42), v=10)
            fcyl(canvas, s.legs["L" if sx > 0 else "R"], 0.050, 0.05, (sx * 0.095, 0, 0.12), v=10)
        s.cloth = cl

    def smoke_tip(s):
        bpy.context.view_layer.update()
        return s.stack.matrix_world @ Vector((0, 0, 0.09))

def make(look, *a, **k):
    if look.startswith("F"): return StokerF(look, *a, **k)
    return Stoker(look, *a, **k)
