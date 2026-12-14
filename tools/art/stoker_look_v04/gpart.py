import os
# MOB-LOOK-4, option G: traced from the director's front + side sketch (stoker_director_sketch_front_side_2026-12-15.jpg).
# Scale: ground line to the top tick of his 80 cm bar = 0.80 m (1200 px/m on the photo). Front wins for widths and
# heights, side for depths (side drawn at 1235 px/m, normalised so its head top and hip band match the front).
# Every number below is read off the photo grid; see the PROFILE table. exec'd after fpart.py inside stoker4.py.
# Front view centre line x = 1258 px, ground y = 1245 px.  Side view leg line x = 597 px, ground y = 1225 px.

# torso loft: (height m, half-width from the FRONT, front depth from the SIDE (neg = forward), back depth from the SIDE)
PROFILE = [
    (0.245, 0.112, -0.045, 0.045),
    (0.263, 0.115, -0.058, 0.059),
    (0.288, 0.117, -0.070, 0.070),
    (0.344, 0.133, -0.100, 0.100),
    (0.371, 0.140, -0.110, 0.105),
    (0.425, 0.153, -0.135, 0.124),
    (0.490, 0.158, -0.142, 0.126),
    (0.539, 0.160, -0.140, 0.122),
    (0.587, 0.160, -0.128, 0.112),
    (0.628, 0.162, -0.103, 0.096),
    (0.668, 0.165, -0.079, 0.083),
    (0.700, 0.167, -0.055, 0.055),
    (0.717, 0.150, -0.042, 0.043),
]
WS = float(os.environ.get("G_WS", "1.0"))   # true-width scale: his right drawing is a ~3/4 view, so its widths are foreshortened + include depth
PROFILE = [(h, a * WS, f, b) for h, a, f, b in PROFILE]
CORE_C = (0.0, 0.507)          # core centred on the chest (director 12-15: the right drawing is angled, not a true front)
CORE_R = 0.125                 # outer rim radius: 25 cm across, about 3/4 of the 33 cm shoulder width
HIPZ = 0.235

def loft(name, prof, n=40, ex=4.0):
    import bmesh as _bm
    me = bpy.data.meshes.new(name); b = _bm.new(); rings = []
    for h, a, f, bk in prof:
        ring = []
        for i in range(n):
            t = i / n * math.tau; c, s_ = math.cos(t), math.sin(t)
            x = a * math.copysign(abs(c) ** (2 / ex), c)
            yy = (bk if s_ > 0 else -f) * math.copysign(abs(s_) ** (2 / 2.6), s_)
            ring.append(b.verts.new((x, yy, h)))
        rings.append(ring)
    for r0, r1 in zip(rings, rings[1:]):
        for i in range(n): b.faces.new((r0[i], r0[(i + 1) % n], r1[(i + 1) % n], r1[i]))
    b.faces.new(list(reversed(rings[0]))); b.faces.new(rings[-1])
    _bm.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(me); b.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    for p in me.polygons: p.use_smooth = True
    return o

def seg_box(m, par, p0, p1, w, d, part):
    """a rigid limb piece from p0 to p1 (w = width seen from the front, d = depth seen from the side)."""
    p0, p1 = Vector(p0), Vector(p1); v = p1 - p0
    bpy.ops.mesh.primitive_cube_add(size=1, location=(p0 + p1) / 2); o = _o(); o.scale = (w, d, v.length + 0.01)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.rotation_euler = Vector((0, 0, 1)).rotation_difference(v.normalized()).to_euler()
    bv = o.modifiers.new("b", "BEVEL"); bv.width = min(w, d) * 0.3; bv.segments = 3
    o["part"] = part; return _put(o, m, par, True)

def core_spoked(par, C, W=1.0, glow=1.0, facing=-1.0):
    """the removable heat core as he drew it: a rim, 8 spokes on a hub, glowing behind the spokes."""
    steel = simple_mat("gsteel", (0.20, 0.205, 0.21), 0.45); steel.node_tree.nodes["Principled BSDF"].inputs["Metallic"].default_value = 0.85
    dark = simple_mat("gcoredark", (0.03, 0.03, 0.035), 0.35)
    AMB = (1.0, 0.36, 0.06)
    gl = simple_mat(f"gglow{W}{glow}", (0.05, 0.02, 0.01), 0.4, AMB, 1.6 * glow) if W > 0 else simple_mat("gglowoff", (0.04, 0.035, 0.03), 0.6)
    core = bpy.data.objects.new("heat_core", None); sc.collection.objects.link(core); core.location = C
    if par is not None: setp(core, par)
    C = Vector(C); Y = lambda dd: Vector((0, facing * dd, 0)); RX = (math.pi / 2, 0, 0); R = CORE_R
    k = []
    k.append(fcyl(steel, core, R, 0.045, C, RX, 48))                          # housing, 4.5 cm deep
    k.append(fring(steel, core, R - 0.006, 0.010, C + Y(0.024)))            # front rim (the pencil ring)
    k.append(fcyl(dark, core, R - 0.016, 0.006, C + Y(0.020), RX, 48))      # dark face
    k.append(fcyl(gl, core, R - 0.024, 0.004, C + Y(0.023), RX, 48))        # the glow behind the spokes
    for i in range(8):                                                       # 8 spokes, hub to rim
        a = math.radians(22.5 + 45 * i); rr = (R - 0.02) / 2 + 0.01
        k.append(fcube(steel, core, (0.013, 0.010, R - 0.03), C + Y(0.029) + Vector((math.sin(a) * rr, 0, math.cos(a) * rr)), (0, a, 0)))
    k.append(fcyl(steel, core, 0.024, 0.016, C + Y(0.032), RX, 20))          # hub
    k.append(fring(steel, core, 0.045, 0.004, C + Y(0.030)))                  # inner ring (drawn round the hub)
    for sx in (-1, 1): k.append(fcube(steel, core, (0.024, 0.03, 0.045), C + Vector((sx * 0.09, 0, -0.095))))   # mount feet
    for o in k: o["part"] = "core"
    return core

class StokerG(Stoker):
    def __init__(s, look, loc=(0, 0, 0), yaw=0.0, snow=0.25, frozen=False, core_in=True, grey=True):
        s.look = look; hip = HIPZ; s.hip = hip
        det = look.endswith("D")
        base = (0.30, 0.30, 0.31) if grey else (0.21, 0.22, 0.19)
        paint = fmat(f"gpaint{snow}{frozen}{det}", base, snow, frozen, metal=0.6, rough=0.55, chip=0.12 if det else -1.0)
        iron = fmat(f"giron{snow}{frozen}", (0.17, 0.17, 0.18), snow, frozen, metal=0.8, rough=0.5, chip=-1.0)
        dark = simple_mat("gvisor", (0.015, 0.015, 0.02), 0.2)
        s.root = bpy.data.objects.new(f"root_{look}", None); sc.collection.objects.link(s.root)
        s.body_piv = bpy.data.objects.new(f"body_{look}", None); sc.collection.objects.link(s.body_piv)
        s.body_piv.location = (0, 0, hip); s.body_piv.parent = s.root
        bpy.context.view_layer.update(); B = s.body_piv
        # torso traced (loft of the front widths x side depths)
        t = loft(f"torso_{look}", PROFILE); t.data.materials.append(paint); t["part"] = "torso"; setp(t, B); s.body = t
        if det:   # surface pass: hammered dents, plate seams, rivets
            tx = bpy.data.textures.get("dents") or bpy.data.textures.new("dents", "VORONOI"); tx.noise_scale = 0.06
            sub = t.modifiers.new("s", "SUBSURF"); sub.levels = sub.render_levels = 2
            dm = t.modifiers.new("d", "DISPLACE"); dm.texture = tx; dm.strength = -0.004; dm.mid_level = 1.0
        # hip band across the waist
        bpy.ops.mesh.primitive_cylinder_add(vertices=40, radius=1, depth=0.022, location=(0, 0, 0.233)); bd = _o()
        bd.scale = (0.125, 0.052, 1); bpy.ops.object.transform_apply(scale=True); bd["part"] = "torso"; _put(bd, iron, B, True)
        # head: a short block with one horizontal slit, a little toward the figure's left
        hx = 0.0
        fcube(iron, B, (0.05, 0.05, 0.02), (hx, 0.0, 0.722))["part"] = "head"                         # neck collar
        hd = fcube(paint, B, (0.121, 0.090, 0.092), (hx, 0.0, 0.766), bev=0.010); hd["part"] = "head"
        fcube(dark, B, (0.075, 0.02, 0.012), (hx - 0.004, -0.040, 0.768))["part"] = "head"            # the slit
        # arms: from the shoulder corners, hanging slightly out, elbow bent back a little (side view)
        s.arms = []
        for sx, w in ((-1, 0.070), (1, 0.070)):
            sh = (sx * (0.172 * WS), 0.045, 0.668); el = (sx * (0.182 * WS), 0.078, 0.505); wr = (sx * (0.196 * WS), 0.022, 0.400)
            o1 = fcyl(iron, B, 0.034, w + 0.01, sh, (0, math.pi / 2, 0), 16); o1["part"] = "arm"
            seg_box(paint, B, sh, el, w, 0.060, "arm")
            o2 = fcyl(iron, B, 0.030, w + 0.008, el, (0, math.pi / 2, 0), 12); o2["part"] = "arm"
            seg_box(paint, B, el, wr, w * 0.92, 0.055, "arm")
            hb = fcube(iron, B, (w * 0.95, 0.055, 0.040), (sx * 0.196 * WS + sx * 0.003, 0.016, 0.378), bev=0.008); hb["part"] = "arm"
            for fx in (-1, 1):
                fg = fcube(iron, B, (0.013, 0.03, 0.040), (sx * 0.196 * WS + sx * 0.003 + fx * 0.018, 0.010, 0.342)); fg["part"] = "arm"
        # core in its socket, or the empty socket
        cz = CORE_C[1]; fz = -0.132
        if core_in: s.core = core_spoked(B, (CORE_C[0], fz + 0.005, cz), 0.0 if frozen else 1.0)
        else:
            s.core = None
            sk = fcyl(dark, B, CORE_R - 0.008, 0.03, (CORE_C[0], fz + 0.02, cz), (math.pi / 2, 0, 0), 48); sk["part"] = "torso"
            for i in range(4): fcube(iron, B, (0.012, 0.01, 0.03), (CORE_C[0] - 0.045 + 0.03 * i, fz + 0.004, cz))["part"] = "torso"
            for sx in (-1, 1): fcube(iron, B, (0.026, 0.03, 0.045), (CORE_C[0] + sx * 0.09, fz + 0.005, cz - 0.095))["part"] = "torso"
        sr = fring(iron, B, CORE_R + 0.008, 0.009, (CORE_C[0], fz + 0.004, cz)); sr["part"] = "torso"     # socket lip
        # the exhaust: short pipe out of the back of the shoulders (hidden from the front, gives the thin smoke)
        s.stack = fcube(dark, B, (0.05, 0.006, 0.02), (hx, 0.046, 0.79)); s.stack["part"] = "head"   # vent slot at the back of the head
        if det:
            rv = simple_mat("rivet", (0.16, 0.16, 0.17), 0.45)
            bpy.context.view_layer.update(); dgv = bpy.context.evaluated_depsgraph_get()
            def stud(x, z, side=-1, r=0.0065):        # rivet head snapped onto the torso surface by a ray
                ok, loc, nrm, _ = t.ray_cast(Vector((x, side * 0.5, z)), Vector((0, -side, 0)), depsgraph=dgv)
                loc = t.matrix_world @ loc; nrm = (t.matrix_world.to_3x3() @ nrm).normalized()
                if not ok: return
                bpy.ops.mesh.primitive_uv_sphere_add(segments=8, ring_count=4, radius=r, location=loc)
                o = _o(); o.scale = (1, 1, 1); o.rotation_euler = Vector((0, 0, 1)).rotation_difference(nrm).to_euler(); o["part"] = "torso"; _put(o, rv, B)
            for side in (-1, 1):
                for h, a, f, bk in PROFILE[1:-1]:      # rivet rows down both edges, front and back
                    for sx in (-1, 1): stud(sx * (a - 0.028), h, side)
            for i in range(9): stud(-0.12 + 0.03 * i, 0.672, -1)      # plate seam row over the core
            for i in range(7): stud(-0.09 + 0.03 * i, 0.30, -1)       # seam row under the core
            for i in range(9): stud(-0.12 + 0.03 * i, 0.50, 1)        # back seam row
            for z in (0.40, 0.62):                             # horizontal plate seams on the back and sides
                bpy.ops.mesh.primitive_torus_add(major_radius=1, minor_radius=0.025, major_segments=48, minor_segments=4, location=(0, 0, z))
                sm = _o(); a, bk = [(p[1], p[3]) for p in PROFILE if abs(p[0] - z) < 0.05][0]
                sm.scale = (a + 0.002, bk + 0.002, 0.16); sm["part"] = "torso"; _put(sm, iron, B, True)
            for sx in (-1, 1):                                 # a patch plate and a bolt on the shoulders
                fcube(iron, B, (0.07, 0.006, 0.05), (sx * 0.10, 0.098, 0.61))["part"] = "torso"
        # thin legs with a knee, small flat feet
        s.legs = {}
        for sd, lx in (("L", 0.093 * WS), ("R", -0.093 * WS)):
            pv = bpy.data.objects.new(f"hip_{look}_{sd}", None); sc.collection.objects.link(pv)
            pv.location = (lx, 0, hip); pv.parent = s.root; bpy.context.view_layer.update()
            seg_box(iron, pv, (lx, 0.0, hip), (lx, 0.004, 0.14), 0.054, 0.062, "leg")
            k_ = fcyl(iron, pv, 0.03, 0.062, (lx, 0.0, 0.14), (0, math.pi / 2, 0), 12); k_["part"] = "leg"
            seg_box(iron, pv, (lx, 0.004, 0.14), (lx, 0.0, 0.03), 0.048, 0.055, "leg")
            ft = fcube(iron, pv, (0.07, 0.13, 0.022), (lx, -0.035, 0.011), bev=0.006); ft["part"] = "leg"
            s.legs[sd] = pv
        if not frozen and core_in:
            Lt = bpy.data.lights.new(f"ember_{look}", "POINT"); Lt.energy = 2.5; Lt.color = FIRE; Lt.shadow_soft_size = 0.05
            lo = bpy.data.objects.new(f"emberL_{look}", Lt); sc.collection.objects.link(lo); lo.location = (CORE_C[0], -0.30, cz); setp(lo, B)
        s.root.location = loc; s.root.rotation_euler.z = math.radians(yaw)
        bpy.context.view_layer.update()

    def smoke_tip(s):
        bpy.context.view_layer.update()
        return s.stack.matrix_world @ Vector((0, 0.02, 0.03))

def make(look, *a, **k):
    if look.startswith("G"): return StokerG(look, *a, **k)
    if look.startswith("F"): return StokerF(look, *a, **k)
    return Stoker(look, *a, **k)
