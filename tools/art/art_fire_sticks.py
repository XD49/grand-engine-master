# ART-3b (10 Dec, director strips the game to fire, weather and sticks): hand-built D0, no Tripo.
#   fire       FireA: FIRE_Full (stacked stick teepee), FIRE_Half (collapsed, charred), FIRE_Embers (ash ring + stubs),
#              FIRE_Coals (ember bed, own emit map), nodes FIRE_Flame / FIRE_Feed. Bark atlas = CampfireA's (dead tree C texels).
#   bundle     SticksBundleA: bundle of sticks as carried / dropped, two cord bands, node STICKS_Carry.
#   far        HullWreckA, PylonA, WallStubA: far silhouettes for 80-150 m in fog; one flat grey 32 px texture each.
# Usage: blender -b --python tools/art/art_fire_sticks.py -- what=fire|bundle|far out=<dir> [render=1]
import bpy, bmesh, os, sys, math, json, random, shutil
import numpy as np
from mathutils import Vector, Matrix

KV = dict(x.split("=", 1) for x in sys.argv[sys.argv.index("--") + 1:] if "=" in x)
WHAT = KV["what"]; OUT = os.path.abspath(KV["out"]); os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; random.seed(21)
CAMP = os.path.abspath("ArtSource/Buildings/Campfire/d0_256_A")

def mat_tex(name, path, emit=None, rough=0.95):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(path); t.interpolation = 'Linear'
    m.node_tree.links.new(t.outputs[0], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = rough; b.inputs["Specular IOR Level"].default_value = 0.15
    if emit:
        te = m.node_tree.nodes.new("ShaderNodeTexImage"); te.image = bpy.data.images.load(emit); m.node_tree.links.new(te.outputs[0], b.inputs["Emission Color"])
        b.inputs["Emission Strength"].default_value = 3.0
    return m
def obj(name, bm, mat, parent):
    me = bpy.data.meshes.new(name); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.parent = parent; me.materials.append(mat)
    for p in me.polygons: p.use_smooth = False
    return o
def empty(name, loc, parent):
    e = bpy.data.objects.new(name, None); e.empty_display_size = 0.1; e.location = loc; sc.collection.objects.link(e); e.parent = parent; return e

# a stick from a (charred end, u=u0) to b (u=u1): 5 sides, rough cut ends, bark UVs from the CampfireA atlas
def stick(bm, uvl, a, b, r, u0, u1, sides=5, vo=None, caps=(0.25, 0.75)):
    a, b = Vector(a), Vector(b); d = (b - a); L = d.length; z = d.normalized()
    x = z.cross(Vector((0, 0, 1))) if abs(z.z) < 0.95 else z.cross(Vector((1, 0, 0))); x.normalize(); y = z.cross(x)
    spin = random.uniform(0, math.pi); vo = random.random() if vo is None else vo; rings = []
    for e, p in ((0, a), (1, b)):
        ring = []
        for i in range(sides):
            ang = 2 * math.pi * i / sides + spin; rr = r * random.uniform(0.85, 1.1)
            ring.append(bm.verts.new(p + z * random.uniform(-0.6, 0.6) * r + x * rr * math.cos(ang) + y * rr * math.sin(ang)))
        rings.append(ring)
    for i in range(sides):
        j = (i + 1) % sides; f = bm.faces.new((rings[0][i], rings[1][i], rings[1][j], rings[0][j]))
        for l, (uu, vv) in zip(f.loops, ((u0, vo + i / sides * 0.5), (u1, vo + i / sides * 0.5), (u1, vo + (i + 1) / sides * 0.5), (u0, vo + (i + 1) / sides * 0.5))): l[uvl].uv = (uu, vv)
    for e, ring in enumerate(rings):
        c = bm.verts.new(sum((v.co for v in ring), Vector()) / sides + (z * (-1 if e == 0 else 1)) * r * 0.2); cv = caps[e]
        for i in range(sides):
            j = (i + 1) % sides; f = bm.faces.new((c, ring[j], ring[i]) if e == 0 else (c, ring[i], ring[j]))
            for l in f.loops:
                if l.vert is c: l[uvl].uv = (0.875, cv)
                else: k = ring.index(l.vert); l[uvl].uv = (0.875 + 0.1 * math.cos(2 * math.pi * k / sides), cv + 0.2 * math.sin(2 * math.pi * k / sides))

def ground_ring(bm, uvl, R0, R1, h, segs=14, jit=0.15):
    """flat ash ring / mound: inner radius R0 (0 = mound), outer R1, raised h at the middle radius"""
    outer = [bm.verts.new((R1 * math.cos(2 * math.pi * i / segs) * random.uniform(1 - jit, 1 + jit), R1 * math.sin(2 * math.pi * i / segs) * random.uniform(1 - jit, 1 + jit), 0)) for i in range(segs)]
    Rm = (R0 + R1) / 2
    mid = [bm.verts.new((Rm * math.cos(2 * math.pi * i / segs) * random.uniform(0.9, 1.1), Rm * math.sin(2 * math.pi * i / segs) * random.uniform(0.9, 1.1), h * random.uniform(0.7, 1.2))) for i in range(segs)]
    inner = [bm.verts.new((R0 * math.cos(2 * math.pi * i / segs), R0 * math.sin(2 * math.pi * i / segs), h * 0.3)) for i in range(segs)] if R0 > 0 else None
    fs = [bm.faces.new((outer[i], outer[(i + 1) % segs], mid[(i + 1) % segs], mid[i])) for i in range(segs)]
    if inner: fs += [bm.faces.new((mid[i], mid[(i + 1) % segs], inner[(i + 1) % segs], inner[i])) for i in range(segs)]
    else:
        top = bm.verts.new((0, 0, h * 1.3)); fs += [bm.faces.new((mid[i], mid[(i + 1) % segs], top)) for i in range(segs)]
    for f in fs:
        for l in f.loops: l[uvl].uv = (0.5 + l.vert.co.x / (2.2 * R1), 0.5 + l.vert.co.y / (2.2 * R1))

info = {}
if WHAT == "fire":
    NAME = "FireA"; root = bpy.data.objects.new(NAME, None); sc.collection.objects.link(root)
    shutil.copy(os.path.join(CAMP, "CampfireA_d0_atlas_256.png"), os.path.join(OUT, "FireA_bark_atlas_256.png"))
    for nm_ in ("CAMP_Ember_albedo_64", "CAMP_Ember_emit_64"): shutil.copy(os.path.join(CAMP, nm_ + ".png"), os.path.join(OUT, nm_.replace("CAMP_Ember", "FIRE_Coals") + ".png"))
    bark = mat_tex("FireA_Bark", os.path.join(OUT, "FireA_bark_atlas_256.png"))
    coal = mat_tex("FIRE_Coals_Mat", os.path.join(OUT, "FIRE_Coals_albedo_64.png"), emit=os.path.join(OUT, "FIRE_Coals_emit_64.png"))
    ash = mat_tex("FIRE_Ash_Mat", os.path.join(OUT, "FIRE_Coals_albedo_64.png"))
    # full: 9-stick teepee meeting at 0.5 m + 3 sticks laid across the foot; char toward the top (u0 = charred end at the top)
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); n = 9
    for k in range(n):
        ang = 2 * math.pi * k / n + random.uniform(-0.15, 0.15); R = random.uniform(0.26, 0.32)
        top = (random.uniform(-0.04, 0.04), random.uniform(-0.04, 0.04), random.uniform(0.46, 0.56))
        foot = (R * math.cos(ang), R * math.sin(ang), 0.02)
        over = Vector(top) + (Vector(top) - Vector(foot)).normalized() * random.uniform(0.02, 0.09)   # tips poke past the meeting point
        stick(bm, uvl, over, foot, random.uniform(0.016, 0.026), 0.12, 0.75)
    for k in range(3):
        ang = math.pi * k / 3 + 0.3; L = random.uniform(0.28, 0.36)
        stick(bm, uvl, (L * math.cos(ang), L * math.sin(ang), 0.03), (-L * math.cos(ang), -L * math.sin(ang), 0.05 + 0.02 * k), 0.022, 0.05, 0.6)
    full = obj("FIRE_Full", bm, bark, root)
    # half: collapsed: 6 shorter sticks, inner ends down in the coals, outer ends up on the ash; heavily charred
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap")
    for k in range(6):
        ang = 2 * math.pi * k / 6 + random.uniform(-0.3, 0.3); L = random.uniform(0.22, 0.34); ri = random.uniform(0.03, 0.08)
        stick(bm, uvl, (ri * math.cos(ang + 0.4), ri * math.sin(ang + 0.4), random.uniform(0.06, 0.16)), ((ri + L) * math.cos(ang), (ri + L) * math.sin(ang), 0.02), random.uniform(0.016, 0.024), 0.0, 0.38)
    half = obj("FIRE_Half", bm, bark, root)
    # embers: ash ring + 3 burnt stubs (the coals bed shows inside it)
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); ground_ring(bm, uvl, 0.22, 0.42, 0.035, segs=16)
    ash_o = obj("FIRE_Embers_Ash", bm, ash, root)
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap")
    for k in range(3):
        ang = 2 * math.pi * k / 3 + 0.5; stick(bm, uvl, (0.04 * math.cos(ang), 0.04 * math.sin(ang), 0.05), (0.2 * math.cos(ang), 0.2 * math.sin(ang), 0.015), 0.018, 0.0, 0.18)
    stubs = obj("FIRE_Embers_Stubs", bm, bark, root)
    emb = bpy.data.objects.new("FIRE_Embers", None); sc.collection.objects.link(emb); emb.parent = root; ash_o.parent = emb; stubs.parent = emb
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); ground_ring(bm, uvl, 0, 0.26, 0.04, segs=10)
    coals = obj("FIRE_Coals", bm, coal, root)
    empty("FIRE_Flame", (0, 0, 0.25), root); empty("FIRE_Feed", (0, -0.65, 0), root)
    parts = [full, half, ash_o, stubs, coals]
    info["states"] = {"full": "FIRE_Full on, FIRE_Coals emit ~3, flame big at FIRE_Flame", "half": "FIRE_Half on, coals emit ~2, small flame",
                      "embers": "FIRE_Embers on (ash ring + stubs), coals emit ~1, no flame", "out": "FIRE_Embers on, coals emit 0"}
    info["textures"] = ["FireA_bark_atlas_256.png (copy of CampfireA's, dead tree C texels)", "FIRE_Coals_albedo_64.png", "FIRE_Coals_emit_64.png"]
    pivot = "fire centre on the ground, z=0"
elif WHAT == "bundle":
    NAME = "SticksBundleA"; root = bpy.data.objects.new(NAME, None); sc.collection.objects.link(root)
    shutil.copy(os.path.join(CAMP, "CampfireA_d0_atlas_256.png"), os.path.join(OUT, "SticksBundleA_bark_atlas_256.png"))
    bark = mat_tex("Sticks_Bark", os.path.join(OUT, "SticksBundleA_bark_atlas_256.png"))
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap")
    pos = [(0, 0), (0.045, 0), (-0.045, 0), (0.022, 0.038), (-0.022, 0.038), (0.022, -0.038), (-0.022, -0.038), (0, 0.075), (0.06, 0.05)]
    for (py, pz) in pos:
        L = random.uniform(0.85, 1.05); off = random.uniform(-0.08, 0.08); r = random.uniform(0.014, 0.022); ang = random.uniform(-0.04, 0.04)
        stick(bm, uvl, (-L / 2 + off, py + ang * L / 2, pz + 0.085 + random.uniform(-0.005, 0.005)), (L / 2 + off, py - ang * L / 2, pz + 0.085), r, 0.4, 0.75, caps=(0.75, 0.75))
    for x in (-0.22, 0.25):  # two cord bands: 8-sided rings round the bundle, dark charred bark texels = dark grey cord
        ring0 = []; ring1 = []; R = 0.085
        for i in range(8):
            a = 2 * math.pi * i / 8; c = Vector((0, 0.012 * math.cos(a) * 0 + R * math.cos(a) * 0.95, 0.105 + R * math.sin(a)))
            ring0.append(bm.verts.new((x - 0.012, c.y, c.z))); ring1.append(bm.verts.new((x + 0.012, c.y, c.z)))
        for i in range(8):
            j = (i + 1) % 8; f = bm.faces.new((ring0[i], ring1[i], ring1[j], ring0[j]))
            for l in f.loops: l[uvl].uv = (0.02 + 0.02 * (l.vert in ring1), 0.1 + 0.3 * i / 8)
    z0 = min(v.co.z for v in bm.verts)
    for v in bm.verts: v.co.z -= z0
    body = obj("SticksBundleA_Body", bm, bark, root)
    empty("STICKS_Carry", (0, 0, 0.09), root)    # bundle centre: the hand / shoulder point when carried
    parts = [body]; pivot = "bundle lying on the ground: foot centre, z=0, sticks along X"
    info["states"] = {"dropped": "as built, lying", "carried": "parent STICKS_Carry to the hand/shoulder, Coder turns it"}
else:
    NAME = "FarSilhouettes"; root = bpy.data.objects.new(NAME, None); sc.collection.objects.link(root)
    G = 32; rng = np.random.default_rng(5); q = np.ones((G, G, 4), np.float32); q[..., :3] = (0.30 + 0.04 * rng.random((G, G, 1))).astype(np.float32)
    im = bpy.data.images.new("Far_grey_32", G, G); im.pixels.foreach_set(q.ravel()); im.filepath_raw = os.path.join(OUT, "Far_grey_32.png"); im.file_format = 'PNG'; im.save()
    grey = mat_tex("Far_Grey", os.path.join(OUT, "Far_grey_32.png"))
    def bx(bm, uvl, size, loc, rot=(0, 0, 0), taper=1.0):
        r = bmesh.ops.create_cube(bm, size=1.0); M = Matrix.Translation(loc) @ (Matrix.Rotation(rot[2], 4, 'Z') @ Matrix.Rotation(rot[1], 4, 'Y') @ Matrix.Rotation(rot[0], 4, 'X'))
        for v in r["verts"]:
            t = v.co.z + 0.5; co = Vector((v.co.x * size[0] * (1 - t + t * taper), v.co.y * size[1] * (1 - t + t * taper), v.co.z * size[2])); v.co = M @ co
        for f in {f for v in r["verts"] for f in v.link_faces}:
            for l in f.loops: l[uvl].uv = (random.random(), random.random())
    roots = []
    # 1. wrecked vehicle hull: 7 m tracked hull, nose dug in, tipped 10 degrees, cab and a broken turret ring, ribs
    h = bpy.data.objects.new("HullWreckA", None); sc.collection.objects.link(h); h.parent = root; h.location = (-14, 0, 0); roots.append(h)
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); tilt = math.radians(10); roll = math.radians(-7)
    bx(bm, uvl, (2.8, 7.0, 1.4), Vector((0, 0, 0.55)), rot=(tilt, roll, 0))                   # hull
    bx(bm, uvl, (2.4, 1.6, 1.2), Vector((0, -3.6, 0.05)), rot=(tilt + 0.5, roll, 0), taper=0.6)  # nose wedge, buried
    bx(bm, uvl, (1.9, 2.2, 1.1), Vector((0.1, 1.6, 1.6)), rot=(tilt, roll, 0.05), taper=0.75)  # cab
    bx(bm, uvl, (1.6, 1.6, 0.45), Vector((-0.2, -0.6, 1.45)), rot=(tilt + 0.25, roll - 0.3, 0.4))  # turret ring, knocked askew
    bx(bm, uvl, (0.25, 3.2, 0.25), Vector((-0.5, -2.2, 1.95)), rot=(tilt - 0.35, 0, 0.3))      # snapped barrel / boom
    for i, y in enumerate((2.6, 3.2)): bx(bm, uvl, (0.15, 0.15, 1.4 - 0.4 * i), Vector((-1.2 + 0.4 * i, y, 1.9)), rot=(0.2, 0.3 - 0.4 * i, 0))  # bent ribs
    bx(bm, uvl, (0.5, 6.4, 0.9), Vector((1.55, 0.2, 0.25)), rot=(tilt, roll, 0)); bx(bm, uvl, (0.5, 6.4, 0.9), Vector((-1.55, 0.2, 0.35)), rot=(tilt, roll, 0))  # tracks
    hb = obj("HullWreckA_Body", bm, grey, h)
    # 2. leaning lattice mast / pylon, 14 m, 18 degrees lean, broken cross arm
    p = bpy.data.objects.new("PylonA", None); sc.collection.objects.link(p); p.parent = root; p.location = (0, 0, 0); roots.append(p)
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap"); H = 14.0; lean = Matrix.Rotation(math.radians(18), 4, 'X') @ Matrix.Rotation(math.radians(6), 4, 'Y')
    def P(x, y, z): return lean @ Vector((x, y, z))
    def beam(a, b, w):
        a, b = Vector(a), Vector(b); d = b - a; c = (a + b) / 2; z = d.normalized(); rot = z.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        r = bmesh.ops.create_cube(bm, size=1.0)
        for v in r["verts"]: v.co = Matrix.Translation(c) @ rot @ Vector((v.co.x * w, v.co.y * w, v.co.z * d.length))
        for f in {f for v in r["verts"] for f in v.link_faces}:
            for l in f.loops: l[uvl].uv = (random.random(), random.random())
    def leg(z, s): return [P(sx * s, sy * s, z) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    levels = [(0, 1.6), (4, 1.15), (8, 0.75), (11.5, 0.45), (H, 0.3)]
    for (z0_, s0), (z1_, s1) in zip(levels, levels[1:]):
        A_, B_ = leg(z0_, s0), leg(z1_, s1)
        for i in range(4):
            beam(A_[i], B_[i], 0.32)
            if z0_ < 11: beam(A_[i], B_[(i + 1) % 4], 0.16)       # one diagonal per face per level (reads as lattice at 80 m)
        for i in range(4): beam(B_[i], B_[(i + 1) % 4], 0.18)
    beam(P(-3.2, 0, 12.2), P(2.0, 0, 12.2), 0.3)                  # cross arm, one side snapped short
    beam(P(2.0, 0, 12.2), P(2.6, 0, 10.9), 0.25)                  # the snapped end hangs down
    beam(P(-3.2, 0, 12.2), P(-3.2, 0, 11.0), 0.12)                # a dangling insulator / cable stub
    pb = obj("PylonA_Body", bm, grey, p)
    # 3. broken wall stub: 5 m wide, 0.6 thick, jagged top 1.4-3.8 m, one window hole, two rebar spikes
    w = bpy.data.objects.new("WallStubA", None); sc.collection.objects.link(w); w.parent = root; w.location = (14, 0, 0); roots.append(w)
    bm = bmesh.new(); uvl = bm.loops.layers.uv.new("UVMap")
    prof = [(-2.5, 0), (2.5, 0), (2.5, 1.4), (2.1, 1.9), (1.7, 1.6), (1.2, 2.6), (0.6, 2.3), (0.2, 3.3), (-0.4, 3.8), (-1.0, 3.2), (-1.6, 3.5), (-2.1, 2.7), (-2.5, 2.9)]
    hole = [(-1.4, 1.2), (-0.5, 1.2), (-0.5, 2.3), (-1.4, 2.3)]
    T = 0.6
    def face_poly(pts, y):  return [bm.verts.new((x, y, z)) for x, z in pts]
    f0 = face_poly(prof, -T / 2); f1 = face_poly(prof, T / 2); h0 = face_poly(hole, -T / 2); h1 = face_poly(hole, T / 2)
    # front / back faces with the hole: bridge outline to hole via triangle fan is messy, so build the wall as 3 slabs around the hole
    for vs in (f0, f1, h0, h1):
        for v in vs: bm.verts.remove(v)
    def slab(pts, y0=-T / 2, y1=T / 2):
        a_ = [bm.verts.new((x, y0, z)) for x, z in pts]; b_ = [bm.verts.new((x, y1, z)) for x, z in pts]; n_ = len(pts)
        fs = [bm.faces.new(a_), bm.faces.new(b_[::-1])] + [bm.faces.new((a_[i], b_[i], b_[(i + 1) % n_], a_[(i + 1) % n_])) for i in range(n_)]
        for f in fs:
            for l in f.loops: l[uvl].uv = (random.random(), random.random())
    slab([(-2.5, 0), (-1.4, 0), (-1.4, 3.3), (-1.6, 3.5), (-2.1, 2.7), (-2.5, 2.9)])                 # left of the hole
    slab([(-1.4, 0), (-0.5, 0), (-0.5, 1.2), (-1.4, 1.2)])                                             # sill
    slab([(-1.4, 2.3), (-0.5, 2.3), (-0.5, 3.65), (-1.0, 3.2), (-1.4, 3.3)])                           # lintel chunk
    slab([(-0.5, 0), (2.5, 0), (2.5, 1.4), (2.1, 1.9), (1.7, 1.6), (1.2, 2.6), (0.6, 2.3), (0.2, 3.3), (-0.4, 3.8), (-0.5, 3.65)])  # right
    for x0, z0_, dx, dz in ((1.2, 2.6, 0.15, 0.9), (-2.1, 2.7, -0.3, 0.7)):  # rebar
        bx(bm, uvl, (0.06, 0.06, math.hypot(dx, dz)), Vector((x0 + dx / 2, 0, z0_ + dz / 2)), rot=(0, math.atan2(dx, dz), 0))
    bx(bm, uvl, (1.6, 1.2, 0.5), Vector((1.6, 0.9, 0.2)), rot=(0.1, 0.2, 0.5))   # fallen block at the foot
    wb = obj("WallStubA_Body", bm, grey, w)
    parts = [hb, pb, wb]; pivot = "each piece: foot centre on the ground, z=0 (the hull's nose goes below z=0 on purpose)"

# ---------- export ----------
objs = [o for o in bpy.data.objects if o is root or o.parent is not None]
def all_under(r): return [r] + [o for o in bpy.data.objects if o.parent and (o.parent is r or o.parent in all_under_cache.get(r, []))]
for o in bpy.data.objects: o.select_set(True)
fbxs = []
targets = [root] if WHAT != "far" else roots
for r in targets:
    for o in bpy.data.objects: o.select_set(False)
    def sel(o):
        o.select_set(True)
        for c in o.children: sel(c)
    saved = r.location.copy(); r.location = (0, 0, 0); bpy.context.view_layer.update(); sel(r)
    f = os.path.join(OUT, f"{r.name}_d0.fbx"); fbxs.append(os.path.basename(f))
    bpy.ops.export_scene.fbx(filepath=f, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
    me_s = [c for c in r.children_recursive if c.type == 'MESH']; V = np.array([(c.matrix_world @ v.co)[:] for c in me_s for v in c.data.vertices]); tris = 0
    for c in me_s: c.data.calc_loop_triangles(); tris += len(c.data.loop_triangles)
    info[r.name] = dict(fbx=os.path.basename(f), objects=sorted(o.name for o in [r] + list(r.children_recursive)), tris=tris,
                        size_m=[round(float(x), 2) for x in np.ptp(V, 0)], bbox_min=[round(float(x), 2) for x in V.min(0)], bbox_max=[round(float(x), 2) for x in V.max(0)],
                        per_part_tris={c.name: len(c.data.loop_triangles) for c in me_s})
    r.location = saved
info.update(pivot=pivot, axes="Blender Z-up; export forward -Z up Y (Raider4 settings)", source="hand-built, tools/art/art_fire_sticks.py, no Tripo")
json.dump(info, open(os.path.join(OUT, f"{NAME}_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(info)[:900])
open(os.path.join(OUT, "VERSION.txt"), "w").write("d0 hand-built v1\n")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_d0.blend"))
if KV.get("render", "1") == "0": sys.exit(0)

# ---------- renders ----------
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'
wd = bpy.data.worlds.new("W"); sc.world = wd; wd.use_nodes = True; bg = wd.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
def sun(nm_, e, rot):
    L_ = bpy.data.objects.new(nm_, bpy.data.lights.new(nm_, 'SUN')); L_.data.energy = e; L_.rotation_euler = rot; sc.collection.objects.link(L_); return L_
sun("TT_Sun", 3.2, (math.radians(50), 0, math.radians(35))); sun("TT_Fill", 1.1, (math.radians(65), 0, math.radians(-140)))
bpy.ops.mesh.primitive_plane_add(size=1000); gp = bpy.context.active_object; gm = bpy.data.materials.new("Ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35; cam.data.clip_end = 2000
def shot(nm_, cz, d, ang=205, el=22, res=640, resy=None):
    r, e = math.radians(ang), math.radians(el); sc.render.resolution_x = res; sc.render.resolution_y = resy or res
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(OUT, "turntable", f"{NAME}_d0_{nm_}.png"); bpy.ops.render.render(write_still=True)
def show(objs_on):
    for o in parts + ([bpy.data.objects.get("FIRE_Embers")] if WHAT == "fire" else []):
        if o: o.hide_render = o not in objs_on
if WHAT == "fire":
    fl = bpy.data.objects.new("TT_Fire", bpy.data.lights.new("TT_Fire", 'POINT')); fl.data.color = (1.0, 0.45, 0.15); fl.location = (0, 0, 0.3); sc.collection.objects.link(fl)
    cb = coal.node_tree.nodes["Principled BSDF"]
    for st, on, e_, le in (("full", [full, coals], 3.0, 30), ("half", [half, coals], 2.0, 12), ("embers", [ash_o, stubs, coals], 1.0, 3), ("out", [ash_o, stubs, coals], 0.0, 0)):
        show(on); cb.inputs["Emission Strength"].default_value = e_; fl.data.energy = le
        shot(st + "_2m", Vector((0, 0, 0.18)), 2.0); shot(st + "_10m", Vector((0, 0, 0.18)), 10, el=18)
elif WHAT == "bundle":
    shot("2m", Vector((0, 0, 0.1)), 1.8); shot("2m_b", Vector((0, 0, 0.1)), 1.8, ang=110, el=35); shot("10m", Vector((0, 0, 0.1)), 10, el=18)
else:
    shot("near", Vector((0, 0, 4)), 48, ang=200, el=10, res=1280, resy=560)
    # fog: world volume scatter + absorption, grey-white (about 15% left at 100 m)
    vs = wd.node_tree.nodes.new("ShaderNodeVolumePrincipled"); vs.inputs["Color"].default_value = (0.8, 0.82, 0.85, 1); vs.inputs["Density"].default_value = float(KV.get("fog", 0.018))
    wd.node_tree.links.new(vs.outputs[0], wd.node_tree.nodes["World Output"].inputs["Volume"])
    try: sc.eevee.volumetric_end = 400; sc.eevee.volumetric_tile_size = '8'
    except Exception as ex: print("vol settings", ex)
    for d in (80, 150): shot(f"fog_{d}m", Vector((0, 0, 4)), d, ang=200, el=2, res=1280, resy=560)
print("RENDERS done")
