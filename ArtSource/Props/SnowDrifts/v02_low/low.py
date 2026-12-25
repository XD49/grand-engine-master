# ART-DRIFT-2: one level low bank for the closed gaps outside, and fallen wreck lining for the closed cells inside the hull (no snow heap in there).
#   blender -b --factory-startup -P low.py       writes SnowLow_v02.fbx, WreckLining_v02.fbx, SnowDrifts_v02.blend, stats.json here
# LOW_ banks: x along the gap's run, y = 0 is the crest (the closed cells' middle), long side to -y, steep side to +y, z = 0 the ground. Snow on BOTH sides: a gap lies between two things and is seen from both.
# Crest split as in v01; uv 0 = (1, 1) full snow; uv 1 x keeps the shader's rock off (keep_snow.py of ART-BANK-1).
import bpy, bmesh, math, os, json, random; from mathutils import Vector as V, Matrix as M; H = os.path.dirname(os.path.abspath(__file__)); D = bpy.data; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
SINK, HI, ST = .15, .8, .12; sm = lambda t: (lambda t: t*t*(3-2*t))(min(1, max(0, t)))
SNOW = D.materials.new("GroundSnow"); SNOW.use_nodes = True; SNOW.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.74, .75, .77, 1); STEEL = D.materials.new("HullSteel"); STEEL.use_nodes = True; STEEL.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.12, .125, .13, 1)
def section(x, h, k, g, c, deep, lee):                                  # k 0..1 out of the ground, g toe reach, c crest shift
    s = SINK*(1-k); r = []
    for t in (0, .3, .62, .85, 1): r.append((x, -deep*g+(deep*g+c)*t, -SINK if t == 0 else h*(.8*t**1.1+.2*sm(t))-s))
    return r+[r[-1], (x, c+.45*lee*g, .38*h-s), (x, c+lee*g, -SINK)]     # 0-4 long side, 5-7 steep side
def bank(name, L, left, right, n, seed, deep=1.75, lee=.75):
    rnd = random.Random(seed); ph = rnd.uniform(0, 6); xs = [i/n for i in range(n+1)]; e = ST/L
    if left: xs = [0]+[e+(1-e)*x for x in xs]
    if right: xs = [x*(1-e) for x in xs]+[1]
    C = []
    for u in xs:
        w = min(1, (sm((u*L-ST)/.5) if left else 1), (sm(((1-u)*L-ST)/.5) if right else 1)); h = HI+.05*math.sin(ph+u*L*1.9)*w; c = .13*math.sin(ph*2+u*L*1.3)*w; d = deep+.3*math.sin(ph*3+u*L*.9)*w; a = 1.
        if not left: a = min(a, sm(u*L/(1.05 if right else .9)))
        if not right: a = min(a, (lambda v: 1-(1-v)**2.0*(1+.4*v))(min(1, (1-u)*L/1.5)))
        C.append(section((u-.5)*L, h*a, sm(a/.2), .2+.8*max(0, a)**.6, c, d, lee))
    m = 8; vs = [p for c in C for p in c]; F = []; N = len(C)-1
    for i in range(N):
        for j in (0, 1, 2, 3, 5, 6): a, b, c, d = i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1; F += [(a, b, c), (a, c, d)] if i < N/2 else [(a, b, d), (b, c, d)]
    F = [f for f in F if len({tuple(round(q, 5) for q in vs[i]) for i in f}) == 3 and not all(vs[i][2] <= -SINK+1e-6 for i in f)]
    used = sorted({i for f in F for i in f}); re = {i: q for q, i in enumerate(used)}; row = [i % m for i in used]; me = D.meshes.new(name); me.from_pydata([vs[i] for i in used], [], [tuple(re[i] for i in f) for f in F]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons))
    a, c = me.uv_layers.new(name="cover"), me.uv_layers.new(name="bend"); steep = {i for p in me.polygons if p.normal.z < math.cos(math.radians(25)) for i in p.vertices}
    for l in me.loops: a.data[l.index].uv = (1, 1); c.data[l.index].uv = ((0 if row[l.vertex_index] == 0 and l.vertex_index not in steep else -.3 if row[l.vertex_index] < 5 else .3), 0)
    me.materials.append(SNOW); o = D.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
P = [bank("LOW_Alone_A", 2.4, False, False, 8, 1, 1.35, .7), bank("LOW_Alone_B", 3.2, False, False, 9, 7), bank("LOW_Join_1", 1., True, True, 3, 2), bank("LOW_Join_2", 2., True, True, 5, 3), bank("LOW_Join_4", 4., True, True, 8, 9), bank("LOW_End_Left", 1.7, False, True, 6, 4), bank("LOW_End_Right", 1.7, True, False, 6, 5)]
# ---- fallen lining: x along the closed cells, y = 0 their middle, z = 0 the floor; faces both ways, bottoms 10 cm under the floor
class Part:
    def __init__(s): s.b = bmesh.new(); s.uv = s.b.loops.layers.uv.new("UVMap")
    def add(s, vs, F, t, off):                                          # uv in metres / 2 m: the hull's plate at 64 px a metre is 128 px per 2 m
        q = [s.b.verts.new(t@V(v)) for v in vs]
        for f in F:
            try: g = s.b.faces.new([q[i] for i in f])
            except ValueError: continue
            p = [V(vs[i]) for i in f]; n = (p[1]-p[0]).cross(p[2]-p[0]); k = max(range(3), key=lambda a: abs(n[a])); ax = [a for a in range(3) if a != k]
            for l, i in zip(g.loops, p): l[s.uv].uv = (i[ax[0]]/2+off, i[ax[1]]/2+off*.7)
    def sheet(s, w, h, t, bend, seed, th=.035):                         # a torn lining sheet, bowed, its top edge ragged, one corner folded
        r = random.Random(seed); nx, nz = 5, 4; g = [[None]*(nz+1) for _ in range(nx+1)]
        for i in range(nx+1):
            top = h*(1-.30*r.random()*(i % 2 == 1)-(.38 if i == nx else 0)-(.12 if i == 0 else 0))
            for j in range(nz+1): x = -w/2+w*i/nx; z = top*j/nz; f = (max(0, j-2.4)*.10 if i > nx-2 else 0); g[i][j] = (x+(.03*r.uniform(-1, 1) if 0 < j else 0), bend*math.sin(math.pi*z/h*.9)+.05*math.sin(i*1.3+seed)+f, z)
        vs = [g[i][j] for i in range(nx+1) for j in range(nz+1)]; m = len(vs); vs += [(x, y+th, z) for x, y, z in vs]; k = lambda i, j: i*(nz+1)+j; F = []
        for i in range(nx):
            for j in range(nz): a, b, c, d = k(i, j), k(i+1, j), k(i+1, j+1), k(i, j+1); F += [(a, b, c), (a, c, d), (a+m, c+m, b+m), (a+m, d+m, c+m)]
        rim = [k(i, 0) for i in range(nx+1)]+[k(nx, j) for j in range(1, nz+1)]+[k(i, nz) for i in range(nx-1, -1, -1)]+[k(0, j) for j in range(nz-1, 0, -1)]
        F += [(b, a, a+m, b+m) for a, b in zip(rim, rim[1:]+rim[:1])]; s.add(vs, F, t, r.random())
    def beam(s, pts, w, d, off=0, sides=4):                             # a rib or a cable along points
        pts = [V(p) for p in pts]; vs = []; n = len(pts)
        for i, p in enumerate(pts):
            a = (pts[min(i+1, n-1)]-pts[max(i-1, 0)]).normalized(); x = a.cross(V((0, 1, .01))).normalized(); y = a.cross(x)
            vs += [p+x*w*math.cos(q)+y*d*math.sin(q) for q in [math.pi*2*(k+.5)/sides for k in range(sides)]]
        F = [(i*sides+k, i*sides+(k+1) % sides, (i+1)*sides+(k+1) % sides, (i+1)*sides+k) for i in range(n-1) for k in range(sides)]+[tuple(range(sides))[::-1], tuple(range((n-1)*sides, n*sides))]; s.add([tuple(v) for v in vs], F, M(), off)
    def done(s, name):
        bmesh.ops.triangulate(s.b, faces=[f for f in s.b.faces if len(f.verts) > 3]); bmesh.ops.recalc_face_normals(s.b, faces=s.b.faces); me = D.meshes.new(name); s.b.to_mesh(me); me.materials.append(STEEL); o = D.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
T = lambda x, y, z, lean=0, roll=0, turn=0: M.Translation((x, y, z))@M.Rotation(math.radians(turn), 4, "Z")@M.Rotation(math.radians(lean), 4, "X")@M.Rotation(math.radians(roll), 4, "Y")
def cab(p, a, b, sag, off): p.beam([V(a).lerp(V(b), t)+V((.04*math.sin(9*t), .05*math.sin(7*t), -sag*4*t*(1-t))) for t in [i/6 for i in range(7)]], .022, .022, off, 5)
def small():
    p = Part(); p.sheet(.55, 1.3, T(.02, -.06, -.1, 9, 7), .09, 3); p.beam([(-.24, .1, -.1), (-.2, .07, .6), (-.05, -.02, 1.05), (.16, -.1, 1.32)], .05, .035, .2); p.beam([(.27, .12, -.1), (.2, .08, .45), (.22, -.06, .72)], .045, .03, .5)
    cab(p, (-.2, .05, 1.0), (.26, -.12, .1), .12, .3); cab(p, (.12, -.1, 1.25), (-.26, -.16, -.03), .1, .7); return p.done("WRECK_Lining_S")
def mid():
    p = Part(); p.sheet(.8, 1.25, T(-.16, -.08, -.1, 12, -8, 5), .12, 5); p.sheet(.6, .95, T(.3, .1, -.1, -10, 13, -12), .07, 8); p.beam([(-.5, .06, -.1), (-.42, .03, .7), (-.2, -.04, 1.2), (.1, -.08, 1.45)], .055, .04, .1); p.beam([(.5, .0, -.1), (.42, -.04, .6), (.18, -.14, .98)], .05, .035, .6); p.beam([(-.55, -.2, .02), (.05, -.27, .1), (.58, -.16, .3)], .05, .04, .8)
    cab(p, (-.2, -.05, 1.2), (.5, -.2, .2), .25, .3); cab(p, (.08, -.08, 1.4), (-.5, -.22, .0), .15, .5); cab(p, (.1, .1, 1.3), (.45, .2, .0), .1, .9); return p.done("WRECK_Lining_M")
def long_():
    p = Part(); p.sheet(.95, 1.35, T(-.48, -.05, -.1, 10, 6, -4), .13, 11); p.sheet(.85, 1.05, T(.3, .08, -.1, -12, -9, 9), .1, 14); p.sheet(.55, .8, T(.72, -.08, -.1, 16, 12, -14), .06, 17)
    p.beam([(-.92, .05, -.1), (-.85, .02, .8), (-.62, -.05, 1.3), (-.2, -.1, 1.5), (.2, -.1, 1.36)], .06, .045, .1); p.beam([(.95, .05, -.1), (.86, .0, .65), (.55, -.08, 1.05)], .05, .04, .6); p.beam([(-.8, -.26, .03), (0, -.3, .16), (.85, -.24, .06)], .055, .045, .8); p.beam([(-.1, .16, -.1), (.05, .1, .7), (.3, 0, 1.18)], .045, .035, .4)
    cab(p, (-.6, -.05, 1.3), (.3, -.2, .5), .3, .3); cab(p, (-.2, -.1, 1.48), (-.7, -.28, 0), .15, .5); cab(p, (.2, -.1, 1.34), (.85, -.25, .05), .25, .9); cab(p, (0, .1, 1.4), (.5, .24, 0), .15, .2); return p.done("WRECK_Lining_L")
W = [small(), mid(), long_()]
def export(objs, f):
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in objs]; bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=H+"/"+f, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False, path_mode="STRIP")
export(P, "SnowLow_v02.fbx"); export(W, "WreckLining_v02.fbx")
json.dump({o.name: dict(tris=len(o.data.polygons), long=round(o.dimensions.x, 2), deep=round(o.dimensions.y, 2), high=round(max(v.co.z for v in o.data.vertices), 2)) for o in P+W}, open(H+"/stats.json", "w"), indent=1)
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=H+"/SnowDrifts_v02.blend"); print(open(H+"/stats.json").read())
