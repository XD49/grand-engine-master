# MOB-LOOK-6 / stoker_look_v08 shared library (low poly: capped segment counts, 1-segment bevels; rivets in the shader; dome core8)
# was: MOB-LOOK-5 / stoker_look_v06 shared library: helpers, the wear material (mat6), and the heat core with grille variants (core6).
# exec'd by detail6.py (inside the director's file) and by shots6.py (inside the scene file). Needs bpy, math, Vector.
import bpy, math
from mathutils import Vector, Euler, Matrix

def setp(o, p):
    bpy.context.view_layer.update(); o.parent = p; o.matrix_parent_inverse = p.matrix_world.inverted()

def _o(): return bpy.context.object
def _put(o, m, par, smooth=False, tag="detail"):
    o.data.materials.clear(); o.data.materials.append(m)
    for p in o.data.polygons: p.use_smooth = smooth
    if par is not None: setp(o, par)
    o["d6"] = tag; return o
def fcube(m, par, size, loc, rot=(0, 0, 0), bev=0.0, smooth=False, tag="detail"):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot); o = _o(); o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bev > 0: b = o.modifiers.new("b", "BEVEL"); b.width = bev; b.segments = 1; b.limit_method = "ANGLE"
    return _put(o, m, par, smooth, tag)
def fcyl(m, par, r, d, loc, rot=(0, 0, 0), v=16, smooth=True, r2=None, tag="detail"):
    v = max(6, min(v, int(round(r * 420))))          # low poly: sides follow the radius
    if r2 is None: bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=rot)
    else: bpy.ops.mesh.primitive_cone_add(vertices=v, radius1=r, radius2=r2, depth=d, location=loc, rotation=rot)
    return _put(_o(), m, par, smooth, tag)
def fring(m, par, R, t, loc, rot=(math.pi / 2, 0, 0), seg=48, mseg=8, tag="detail"):
    seg = max(8, min(seg, int(round(R * 300)))); mseg = min(mseg, 4)
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=t, major_segments=seg, minor_segments=mseg, location=loc, rotation=rot)
    return _put(_o(), m, par, True, tag)
def fsph(m, par, r, loc, seg=8, ring=4, sz=1.0, tag="detail"):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=ring, radius=r, location=loc); o = _o(); o.scale = (1, 1, sz)
    return _put(o, m, par, True, tag)

def emat(name, c, rough=0.5, emit=None, es=0.0, metal=0.0):
    m = bpy.data.materials.get(name)
    if m: return m
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal
    if emit: b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = es
    return m

# ------------------------------------------------------------------ wear material
def mat6(name, base, metal=0.55, rough=0.55, snow=0.3, frozen=False, soot=False, seams=None, dent=1.0, scratch=1.0, rivets=False):
    """Washed-out forged steel. All surface detail lives in the shader (normal-map-able): dents (voronoi), scratches,
    weld seams with a bead (object coords), soot above the core (torso only), snow on up faces (world normal), frost when dead.
    seams: dict(h=[local z...], v=[local x...] (front + back), vb=[local x...] (back only)) in the object's local metres."""
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; N = nt.nodes; L = nt.links
    b = N["Principled BSDF"]
    tc = N.new("ShaderNodeTexCoord"); geo = N.new("ShaderNodeNewGeometry")
    xyz = N.new("ShaderNodeSeparateXYZ"); L.new(tc.outputs["Object"], xyz.inputs[0])
    def math_(op, a, c=None, clamp=False, e=None):
        n = N.new("ShaderNodeMath"); n.operation = op; n.use_clamp = clamp
        for i, v in enumerate((a, c, e)):
            if v is None: continue
            if isinstance(v, (int, float)): n.inputs[i].default_value = v
            else: L.new(v, n.inputs[i])
        return n.outputs[0]
    def mr(s, a, c, lo=0.0, hi=1.0):
        n = N.new("ShaderNodeMapRange"); n.clamp = True; L.new(s, n.inputs[0])
        n.inputs[1].default_value = a; n.inputs[2].default_value = c; n.inputs[3].default_value = lo; n.inputs[4].default_value = hi
        return n.outputs[0]
    def noise(scale, detail=3, vec=None, stretch=None):
        n = N.new("ShaderNodeTexNoise"); n.inputs["Scale"].default_value = scale; n.inputs["Detail"].default_value = detail
        if stretch:
            mp = N.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = stretch; L.new(tc.outputs["Object"], mp.inputs[0]); L.new(mp.outputs[0], n.inputs[0])
        else: L.new(vec or tc.outputs["Object"], n.inputs[0])
        return n.outputs["Fac"]
    def mixc(f, a, c, blend="MIX"):
        n = N.new("ShaderNodeMix"); n.data_type = "RGBA"; n.blend_type = blend
        if isinstance(f, float): n.inputs[0].default_value = f
        else: L.new(f, n.inputs[0])
        for i, v in ((6, a), (7, c)):
            if isinstance(v, tuple): n.inputs[i].default_value = (*v, 1)
            else: L.new(v, n.inputs[i])
        return n.outputs[2]
    def mixf(f, a, c):
        n = N.new("ShaderNodeMix"); n.data_type = "FLOAT"; L.new(f, n.inputs[0])
        for i, v in ((2, a), (3, c)):
            if isinstance(v, float): n.inputs[i].default_value = v
            else: L.new(v, n.inputs[i])
        return n.outputs[0]
    # colour: base with large soft variation, scratches lighter, soot dark, frost, snow
    var = noise(5, 4)
    col = mixc(mr(var, 0.3, 0.7), tuple(c * 0.86 for c in base), tuple(min(1, c * 1.12) for c in base))
    scr = math_("MULTIPLY", mr(noise(70, 2, stretch=(1, 1, 9)), 0.66, 0.70), mr(noise(3, 2), 0.45, 0.6), True)   # thin vertical scratches, patchy
    scr = math_("MULTIPLY", scr, scratch, True)
    col = mixc(scr, col, tuple(min(1, c * 1.55 + 0.04) for c in base))
    height = math_("MULTIPLY", scr, -0.25)
    # dents: soft voronoi cells
    vo = N.new("ShaderNodeTexVoronoi"); vo.inputs["Scale"].default_value = 14; L.new(tc.outputs["Object"], vo.inputs[0])
    dn = math_("MULTIPLY", mr(vo.outputs["Distance"], 0.0, 0.45), mr(noise(4, 2), 0.5, 0.62), True)
    height = math_("SUBTRACT", height, math_("MULTIPLY", dn, 0.6 * dent))
    # seams: groove + weld bead with beads by noise
    if seams:
        bead_n = mr(noise(420, 1), 0.35, 0.65, 0.4, 1.0)
        for axis, lst in (("h", seams.get("h", [])), ("v", seams.get("v", [])), ("vb", seams.get("vb", []))):
            for c in lst:
                coord = xyz.outputs[2] if axis == "h" else xyz.outputs[0]
                d = math_("ABSOLUTE", math_("SUBTRACT", coord, c))
                g = mr(d, 0.0, 0.0022, 1.0, 0.0)
                bd = math_("MULTIPLY", mr(math_("ABSOLUTE", math_("SUBTRACT", d, 0.0045)), 0.0, 0.0028, 1.0, 0.0), bead_n)
                if axis == "vb": g = math_("MULTIPLY", g, mr(xyz.outputs[1], 0.0, 0.02), True); bd = math_("MULTIPLY", bd, mr(xyz.outputs[1], 0.0, 0.02), True)
                height = math_("ADD", height, math_("SUBTRACT", math_("MULTIPLY", bd, 0.9), math_("MULTIPLY", g, 1.4)))
                col = mixc(math_("MULTIPLY", g, 0.7), col, (0.10, 0.10, 0.10))
                col = mixc(math_("MULTIPLY", bd, 0.35), col, (0.36, 0.33, 0.30))
                if rivets:                                   # rivet heads 7.5 mm off the seam (normal map, no triangles)
                    if axis == "h":
                        ang = math_("ARCTAN2", xyz.outputs[1], xyz.outputs[0]); f = math_("SUBTRACT", math_("FRACT", math_("ADD", math_("MULTIPLY", ang, 30 / (2 * math.pi)), 0.5)), 0.5)
                        da = math_("MULTIPLY", f, 2 * math.pi / 30 * 0.15)
                    else:
                        da = math_("MULTIPLY", math_("SUBTRACT", math_("FRACT", math_("MULTIPLY", xyz.outputs[2], 1 / 0.0215)), 0.5), 0.0215)
                    dd = math_("SUBTRACT", d, 0.0075)
                    rv = mr(math_("SQRT", math_("ADD", math_("MULTIPLY", da, da), math_("MULTIPLY", dd, dd))), 0.0016, 0.0034, 1.0, 0.0)
                    if axis == "vb": rv = math_("MULTIPLY", rv, mr(xyz.outputs[1], 0.0, 0.02), True)
                    height = math_("ADD", height, math_("MULTIPLY", rv, 1.6))
                    col = mixc(math_("MULTIPLY", rv, 0.3), col, (0.40, 0.38, 0.35))
    if soot:   # torso local: core top edge at z ~ +0.14; soot fans up the chest above the core, front only
        sx, sy, sz = soot
        fan = math_("MULTIPLY", mr(math_("ABSOLUTE", xyz.outputs[0]), 0.0, sx, 1.0, 0.0), mr(xyz.outputs[2], sz - 0.01, sz + 0.02), True)
        fan = math_("MULTIPLY", fan, mr(xyz.outputs[2], sz + 0.02, sz + 0.09, 1.0, 0.25), True)
        fan = math_("MULTIPLY", fan, mr(xyz.outputs[1], sy + 0.03, sy, 0.0, 1.0), True)
        fan = math_("MULTIPLY", fan, mr(noise(9, 4), 0.35, 0.65, 0.5, 1.0), True)
        col = mixc(math_("MULTIPLY", fan, 0.85, True), col, (0.055, 0.05, 0.048))
    if frozen: col = mixc(mr(noise(11, 5), 0.4, 0.7, 0.15, 0.55), col, (0.72, 0.76, 0.82))
    # snow on up faces (world normal), with drift noise
    nz = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], nz.inputs[0])
    sn = math_("MULTIPLY", mr(math_("MULTIPLY_ADD", noise(30, 3), 0.35, False, nz.outputs[2]), 1.05 - snow, 1.18 - snow), 1.0 if snow > 0 else 0.0, True)
    col = mixc(sn, col, (0.86, 0.88, 0.92))
    L.new(col, b.inputs["Base Color"])
    rgh = mixf(scr, rough, 0.32); rgh = mixf(sn, rgh, 0.85); L.new(rgh, b.inputs["Roughness"])
    L.new(mixf(sn, metal, 0.0), b.inputs["Metallic"])
    bp = N.new("ShaderNodeBump"); bp.inputs["Strength"].default_value = 0.55; bp.inputs["Distance"].default_value = 0.0015
    L.new(height, bp.inputs["Height"]); L.new(bp.outputs[0], b.inputs["Normal"])
    return m

# ------------------------------------------------------------------ heat core (design radius 0.14 m = the 28 cm pack core; scale k to fit)
AMB = (1.0, 0.36, 0.06)
VARIANTS = ("A", "B", "C", "D", "E")
VNAME = {"A": "A segmented ring + louvres (v03)", "B": "B fan blades behind a guard", "C": "C spokes (v04)",
         "D": "D concentric rings", "E": "E honeycomb"}
def core6(par, loc, variant="A", W=1.0, k=1.0, rot=(0, 0, 0), name="heat_core6"):
    """Removable heat core, faces -Y. Inside: a glowing fan rotor (the fan heating mechanic). Front: one of five grilles.
    Built at design size (R 0.14) round the origin, then the empty is scaled by k and placed."""
    steel = emat("c6steel", (0.30, 0.31, 0.32), 0.42, metal=0.85)
    dark = emat("c6dark", (0.05, 0.05, 0.055), 0.5)
    glw = (lambda n, s: emat(f"c6{n}{W}", (0.06, 0.025, 0.01), 0.4, AMB, s * W) if W > 0 else emat(f"c6{n}off", (0.07, 0.065, 0.065), 0.55))
    seg, rot_m, hot = glw("seg", 1.6), glw("rot", 0.6), glw("hot", 2.2)
    blade = emat("c6blade", (0.12, 0.12, 0.13), 0.45, metal=0.7)
    core = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(core); core.empty_display_size = 0.05
    core["d6"] = "core"; core["variant"] = variant
    T = lambda o: o.__setitem__("d6", "core")
    RX = (math.pi / 2, 0, 0); Y = lambda d: Vector((0, -d, 0)); s = 28 / 22
    for o in (fcyl(steel, core, 0.14, 0.05, (0, 0, 0), RX, 48), fring(steel, core, 0.14, 0.010, Y(0.031)),
              fcyl(dark, core, 0.1247, 0.01, Y(0.027), RX, 48)): T(o)
    # fan heating mechanism inside: glowing heater disc, 6 fan blades, hub
    T(fcyl(rot_m, core, 0.105, 0.006, Y(0.030), RX, 40))
    for i in range(6): T(fcube(blade, core, (0.026, 0.004, 0.095), Y(0.034) + Vector((0.048 * math.sin(math.radians(60 * i)), 0, 0.048 * math.cos(math.radians(60 * i)))), (0, math.radians(60 * i + 18), 0)))
    T(fcyl(steel, core, 0.018, 0.012, Y(0.038), RX, 16))
    F = 0.046                                                             # grille plane
    if variant == "A":     # v03: 12 glowing segments round a slatted centre
        for i in range(12):
            a = math.radians(15 + 30 * i)
            T(fcube(seg, core, (0.036 * s, 0.016, 0.026 * s), Y(0.032) + Vector((-0.083 * s * math.sin(a), 0, 0.083 * s * math.cos(a))), (0, -a, 0)))
            b_ = a + math.radians(15)
            T(fcube(steel, core, (0.006, 0.02, 0.034 * s), Y(0.034) + Vector((-0.083 * s * math.sin(b_), 0, 0.083 * s * math.cos(b_))), (0, -b_, 0)))
        T(fring(steel, core, 0.063 * s, 0.004 * s, Y(0.040)))
        for i in range(5):
            w = 2 * 0.056 * s * math.sqrt(max(0.0, 1 - ((i - 2) / 2.6) ** 2))
            T(fcube(steel, core, (w, 0.008, 0.007), Y(F) + Vector((0, 0, (i - 2) * 0.021 * s)), (math.radians(-25), 0, 0)))   # louvres tilted
    elif variant == "B":   # finger guard: 20 radial wires + 3 rings in front of the fan
        T(fring(hot, core, 0.118, 0.006, Y(0.030), seg=48))
        for r_ in (0.035, 0.07, 0.105): T(fring(steel, core, r_, 0.0028, Y(F), seg=40, mseg=6))
        for i in range(20):
            a = math.radians(18 * i)
            T(fcube(steel, core, (0.004, 0.004, 0.10), Y(F) + Vector((0.068 * math.sin(a), 0, 0.068 * math.cos(a))), (0, a, 0)))
        T(fcyl(steel, core, 0.022, 0.008, Y(F + 0.002), RX, 16))
    elif variant == "C":   # v04 spokes: 8 spokes, hub, inner ring
        T(fring(hot, core, 0.118, 0.006, Y(0.030), seg=48))
        for i in range(8):
            a = math.radians(22.5 + 45 * i)
            T(fcube(steel, core, (0.010, 0.010, 0.105), Y(F) + Vector((0.062 * math.sin(a), 0, 0.062 * math.cos(a))), (0, a, 0)))
        T(fring(steel, core, 0.07, 0.005, Y(F), seg=40)); T(fcyl(steel, core, 0.03, 0.012, Y(F + 0.002), RX, 20))
    elif variant == "D":   # concentric rings + two cross bars
        T(fring(hot, core, 0.118, 0.006, Y(0.030), seg=48))
        for r_ in (0.028, 0.052, 0.076, 0.100): T(fring(steel, core, r_, 0.0045, Y(F), seg=44, mseg=6))
        for a in (0, 90): T(fcube(steel, core, (0.006, 0.006, 0.22), Y(F - 0.002), (0, math.radians(a), 0)))
        T(fcyl(steel, core, 0.014, 0.01, Y(F + 0.002), RX, 16))
    elif variant == "E":   # honeycomb: hex cells clipped to the face
        hr = 0.019; dx = hr * math.sqrt(3)
        for q in range(-7, 8):
            for r in range(-7, 8):
                x = dx * (q + r / 2.0); z = hr * 1.5 * r
                if math.hypot(x, z) > 0.112: continue
                T(fring(steel, core, hr * 0.97, 0.0022, Y(F) + Vector((x, 0, z)), (math.pi / 2, math.radians(30), 0), seg=6, mseg=4))
        T(fring(steel, core, 0.118, 0.005, Y(F), seg=48))
    for sx in (-1, 1): T(fcube(steel, core, (0.025, 0.03, 0.05), Vector((sx * 0.10 * s, 0, -0.10 * s))))     # latch feet
    core.scale = (k, k, k); core.rotation_euler = rot; core.location = loc
    if par is not None: setp(core, par)
    return core


# ------------------------------------------------------------------ v08 heat core: ONE drum = grille dome + fan + ember basket, hung on side hinge pins
# design radius 0.14 (built at design size round the origin, faces -Y; scale k). Shared part: mob chest and pack bay use the same drum.
def tube(m, par, pts, r, sides=4, tag="detail", name="tube"):
    """low-poly bar along a polyline (square or n-gon profile)."""
    import bmesh
    bm = bmesh.new(); rings = []
    for i, p in enumerate(pts):
        p = Vector(p); t = (Vector(pts[min(i + 1, len(pts) - 1)]) - Vector(pts[max(i - 1, 0)])).normalized()
        u = t.orthogonal().normalized(); w = t.cross(u)
        rings.append([bm.verts.new(p + (u * math.cos(2 * math.pi * (j + 0.5) / sides) + w * math.sin(2 * math.pi * (j + 0.5) / sides)) * r) for j in range(sides)])
    for a, b in zip(rings, rings[1:]):
        for j in range(sides): bm.faces.new((a[j], a[(j + 1) % sides], b[(j + 1) % sides], b[j]))
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    return _put(o, m, par, True, tag)
CORE8 = ("L", "M")
C8NAME = {"L": "L lead: A's glowing segment ring + C's spoke dome, fan visible", "M": "M alternative: beehive dome of rings, A's segment ring"}
def core8(par, loc, variant="L", W=1.0, k=1.0, rot=(0, 0, 0), name="heat_core8", basket=True):
    steel = emat("c6steel", (0.30, 0.31, 0.32), 0.42, metal=0.85)
    dark = emat("c6dark", (0.05, 0.05, 0.055), 0.5)
    glw = (lambda n, s: emat(f"c6{n}{W}", (0.06, 0.025, 0.01), 0.4, AMB, s * W) if W > 0 else emat(f"c6{n}off", (0.07, 0.065, 0.065), 0.55))
    seg, hot, emb = glw("seg", 1.6), glw("hot", 1.2), glw("emb", 2.4)
    blade = emat("c6blade", (0.12, 0.12, 0.13), 0.45, metal=0.7)
    core = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(core); core.empty_display_size = 0.05
    core["d6"] = "core"; core["variant"] = variant
    def T(o): o["d6"] = "core"; return o
    RX = (math.pi / 2, 0, 0); Y = lambda d: Vector((0, -d, 0))
    T(fcyl(steel, core, 0.14, 0.07, (0, 0, 0), RX, 20))                                   # drum
    T(fring(steel, core, 0.14, 0.011, Y(0.036), seg=20, mseg=3))                          # front rim
    T(fcyl(hot, core, 0.095, 0.004, Y(0.030), RX, 16))                                   # heater disc (glows through the fan)
    for i in range(6):                                                                    # fan blades
        a = math.radians(60 * i)
        T(fcube(blade, core, (0.03, 0.004, 0.08), Y(0.040) + Vector((0.045 * math.sin(a), 0, 0.045 * math.cos(a))), (0, a + math.radians(20), 0)))
    T(fcyl(steel, core, 0.02, 0.016, Y(0.044), RX, 8))                                   # fan hub
    for i in range(12):                                                                   # A: glowing segment ring at the rim
        a = math.radians(15 + 30 * i)
        T(fcube(seg, core, (0.05, 0.012, 0.03), Y(0.040) + Vector((-0.117 * math.sin(a), 0, 0.117 * math.cos(a))), (0, -a, 0)))
        b_ = a + math.radians(15)
        T(fcube(steel, core, (0.007, 0.016, 0.042), Y(0.042) + Vector((-0.117 * math.sin(b_), 0, 0.117 * math.cos(b_))), (0, -b_, 0)))
    T(fring(steel, core, 0.097, 0.006, Y(0.044), seg=16, mseg=3))                         # dome foot ring
    DH, DR = 0.075, 0.097                                                                 # dome height and base radius (his dome shape)
    dome = lambda r_, z_: (r_, -(0.046 + DH * math.sqrt(max(0.0, 1 - (r_ / DR) ** 2))))
    if variant == "L":     # C's 8 spokes bent over the dome, a mid ring, a top boss
        for i in range(8):
            a = math.radians(22.5 + 45 * i); pts = []
            for j in range(5):
                rr = DR * (1 - j / 4.0) ** 0.9; _, yy = dome(rr, 0)
                pts.append((rr * math.sin(a), yy, rr * math.cos(a)))
            T(tube(steel, core, pts, 0.0055, 4, "core", "spoke"))
        rr = DR * 0.62; T(fring(steel, core, rr, 0.0045, Y(-dome(rr, 0)[1]), seg=12, mseg=3))
        T(fcyl(steel, core, 0.022, 0.012, Y(0.046 + DH), RX, 8))
    else:                  # M: beehive of 4 rings on the dome + 4 spokes
        for f in (0.92, 0.72, 0.50, 0.27):
            rr = DR * f; T(fring(steel, core, rr, 0.006, Y(-dome(rr, 0)[1]), seg=14, mseg=3))
        for i in range(4):
            a = math.radians(45 + 90 * i); pts = []
            for j in range(6):
                rr = DR * (1 - j / 5.0) ** 0.9; _, yy = dome(rr, 0); pts.append((rr * math.sin(a), yy, rr * math.cos(a)))
            T(tube(steel, core, pts, 0.005, 4, "core", "spoke"))
        T(fcyl(steel, core, 0.018, 0.01, Y(0.046 + DH), RX, 8))
    # side hinge (core +X side): two knuckles + leaves; the pins belong to the body or the pack
    for z in (-0.075, 0.075):
        T(fcyl(steel, core, 0.014, 0.034, (0.158, 0.0, z), (0, 0, 0), 8))
        T(fcube(steel, core, (0.03, 0.012, 0.03), (0.143, 0.0, z), (0, 0, 0)))
    # latch on the -X side: a cam lever over the rim
    T(fcube(steel, core, (0.02, 0.03, 0.04), (-0.15, -0.004, 0.0), (0, 0, 0)))
    T(fcube(dark, core, (0.012, 0.012, 0.06), (-0.165, -0.022, 0.0), (0, 0, math.radians(-10))))
    # carry bail on the top of the drum (comes out with the core)
    for sx in (-1, 1): T(fcyl(steel, core, 0.006, 0.03, (sx * 0.04, 0.0, 0.152), (0, 0, 0), 6))
    T(fcyl(steel, core, 0.008, 0.095, (0, 0.0, 0.168), (0, math.pi / 2, 0), 6))
    if basket:         # ember basket on the back: sits in the firebox when shut, swings out with the door
        T(fring(steel, core, 0.10, 0.007, (0, 0.05, 0), seg=12, mseg=3))
        for i in range(6):
            a = math.radians(30 + 60 * i)
            T(fcube(steel, core, (0.009, 0.07, 0.009), (0.10 * math.sin(a), 0.082, 0.10 * math.cos(a)), (0, a, 0)))
        T(fcyl(dark, core, 0.098, 0.006, (0, 0.118, 0), RX, 16))                         # basket back plate
        T(fsph(emb, core, 0.07, (0, 0.085, -0.02), 8, 4, 0.45))                       # embers in the basket
    core.scale = (k, k, k); core.rotation_euler = rot; core.location = loc
    if par is not None: setp(core, par)
    return core
