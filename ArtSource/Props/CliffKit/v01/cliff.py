# ART-CLIFF-1: a cliff kit, 8 m high. 3 walls (8 m long), an outer and an inner corner (arms of 4 m). Same stone and snow as the cover rocks (v02_snow/rocks.py).
#   blender -b --factory-startup -P cliff.py -- [shape|all]
# Metres, Z up. The front looks to -Y (Unity -Z), the hill is behind. Pivot: the ground, middle of a wall; at a corner, where the two lines meet. 0.5 m of root under the ground.
# Every piece ends in half of the same narrow stone column (SEAM), so any end fits any other end; the paint near an end is worked out from the column's own place, so it runs on too.
import sys, os; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../CoverRocks/v02_snow"]
from rocks import *; H = os.path.dirname(os.path.abspath(__file__)); MODE = sys.argv[sys.argv.index("--")+1] if "--" in sys.argv else "all"; COL = bpy.context.scene.collection; BACK = 2.8
R90 = lambda s: Matrix.Rotation(s*math.pi/2, 4, "Z")
def ob(me): o = bpy.data.objects.new("s", me); COL.objects.link(o); return o
def box(x0, x1, y0, y1, z0, z1): b = bmesh.new(); bmesh.ops.create_cube(b, size=1, matrix=Matrix.Translation(((x0+x1)/2, (y0+y1)/2, (z0+z1)/2)) @ Matrix.Diagonal((x1-x0, y1-y0, z1-z0, 1))); me = bpy.data.meshes.new("b"); b.to_mesh(me); b.free(); return ob(me)
def boo(a, os_, op="UNION"):
    for o in os_:
        m = a.modifiers.new("b", "BOOLEAN"); m.object = o; m.operation = op; m.solver = "EXACT"; bpy.context.view_layer.objects.active = a; bpy.ops.object.modifier_apply(modifier="b"); bpy.data.objects.remove(o)
    return a
def tidy(o, keep=(), k=1.):
    """small faces and near-double corners away, but nothing that lies on an end plane"""
    b = bmesh.new(); b.from_mesh(o.data); on = lambda v: any(abs(v.co.dot(n)-d) < 2e-3 for n, d in keep)
    bmesh.ops.remove_doubles(b, verts=[v for v in b.verts if not on(v)], dist=.09*k); vs = [v for v in b.verts if not on(v)]; bmesh.ops.dissolve_limit(b, angle_limit=math.radians(8*k), verts=vs, edges=[e for e in b.edges if not (on(e.verts[0]) or on(e.verts[1]))])
    bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.dissolve_degenerate(b, dist=.03*k, edges=[e for e in b.edges if not (on(e.verts[0]) or on(e.verts[1]))]); bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(o.data); b.free(); return o
def block(xc, w, top, front, bot, seed, tilt=(0, 0, 0), cuts=4, lim=None, back=BACK):
    """one block: middle along the wall, width, top, front face, bottom"""
    o = slab((xc, (front+back)/2, (top+bot)/2), (w, back-front, top-bot), tilt, seed, cuts, .08)
    if lim:                                                              # stays inside the end columns
        b = bmesh.new(); b.from_mesh(o.data)
        for x, s in lim:
            g = bmesh.ops.bisect_plane(b, geom=b.verts[:]+b.edges[:]+b.faces[:], plane_co=(x, 0, 0), plane_no=(s, 0, 0), clear_outer=True); ed = [e for e in g["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
            if ed: bmesh.ops.contextual_create(b, geom=ed)
        bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(o.data); b.free()
    return o
SEAM = [(0, 1.9, 2.55, -1.45, -1.2, 101, (2, 2, 3)), (.1, 1.8, 5.2, -.35, 1.2, 104, (-2, -3, -4)), (-.1, 1.8, 7.8, .6, 3.8, 107, (2, 2, 4))]
# per piece: turn of the second half (+1 outer, -1 inner, None wall), then blocks (half, middle, width, top, front, bottom, seed, tilt)
KIT = {
 "Cliff_Wall_A": (None, [(0, -1.9, 2.7, 2.5, -2.0, -1.2, 1, (3, -2, 5)), (0, .6, 3.0, 3.0, -1.8, -1.2, 2, (-2, 2, -4)), (0, 2.7, 2.0, 2.3, -2.15, -1.2, 3, (3, 3, 8)), (0, -1.5, 3.4, 5.2, -0.8, 1.4, 4, (2, 2, -3)), (0, 1.7, 3.4, 5.8, -0.6, 1.4, 5, (-2, -3, 4)), (0, -1.9, 2.8, 8.0, 0.25, 4.3, 6, (3, -2, 4)), (0, .8, 3.0, 8.3, 0.45, 4.3, 7, (-2, 3, -5)), (0, 2.8, 1.8, 7.6, 0.15, 4.3, 8, (2, 0, 7))]),
 "Cliff_Wall_B": (None, [(0, -2.2, 2.4, 2.2, -2.1, -1.2, 11, (2, 3, 6)), (0, .2, 2.9, 1.9, -2.7, -1.2, 12, (-3, -2, -3)), (0, 2.6, 2.1, 2.6, -2.2, -1.2, 13, (2, 2, -7)), (0, -1.9, 2.7, 4.4, -1.1, .9, 14, (-2, -2, -4)), (0, .4, 2.6, 4.1, -1.55, .9, 15, (3, 2, 3)), (0, 2.6, 2.0, 4.8, -1.0, .9, 16, (2, -3, 6)), (0, -1.6, 3.1, 6.2, -0.15, 3.2, 17, (2, 2, 3)), (0, 1.0, 2.6, 6.5, -0.45, 3.2, 18, (-2, -2, -5)), (0, 2.8, 1.8, 6.2, 0.0, 3.2, 19, (2, 2, 4)), (0, -1.7, 3.0, 8.1, 0.9, 5.2, 20, (2, -2, -3)), (0, 1.3, 3.5, 8.3, 0.75, 5.2, 21, (-2, 2, 3))]),
 "Cliff_Wall_C": (None, [(0, -2.3, 2.6, 2.9, -2.25, -1.2, 31, (3, 2, 5)), (0, -2.2, 2.4, 5.6, -1.0, 1.4, 32, (-2, -3, -4)), (0, -2.3, 2.4, 8.2, 0.1, 4.2, 33, (2, 2, 6)), (0, 2.0, 3.0, 2.3, -2.0, -1.2, 34, (2, -2, -5)), (0, 1.9, 2.8, 5.0, -0.95, 1.2, 35, (-2, 3, 3)), (0, 2.1, 2.7, 8.0, 0.2, 3.8, 36, (2, -2, -4)), (0, -.2, 1.9, 2.6, -1.2, -1.2, 37, (2, 4, 3)), (0, -.2, 1.9, 5.3, -0.1, 1.4, 38, (-2, -4, -3)), (0, -.2, 1.9, 7.6, 0.85, 4, 39, (2, 3, 2)), (0, -.3, 1.5, .85, -2.6, -1.2, 40, (6, 8, 25))]),
 "Cliff_Corner_Out": (1, [(0, -.2, 3.5, 2.6, -1.95, -1.2, 51, (2, 2, 4)), (0, -.55, 2.8, 5.4, -0.85, 1.4, 52, (-2, -2, -5)), (0, -1.0, 2.4, 8.2, 0.15, 4.2, 53, (2, 2, 6)), (0, -2.6, 1.9, 3.0, -1.7, -1.2, 54, (-2, 3, -4)), (0, -2.6, 1.9, 5.0, -0.6, 1.4, 55, (2, 2, 4)), (0, -2.7, 2.0, 7.8, 0.4, 4.2, 56, (2, -2, -3)), (1, 2.4, 2.1, 2.4, -1.8, -1.2, 57, (2, -2, 5)), (1, 2.3, 2.4, 5.7, -0.7, 1.3, 58, (-2, 2, -4)), (1, 2.2, 2.6, 8.0, 0.3, 4.2, 59, (2, 2, 3))]),
 "Cliff_Corner_In": (-1, [(0, -2.1, 2.5, 2.6, -1.9, -1.2, 71, (2, 2, 5)), (0, -1.7, 3.0, 5.3, -0.8, 1.4, 72, (-2, -2, -4)), (0, -1.4, 3.4, 8.1, 0.2, 4.2, 73, (2, 2, 3)), (1, 2.2, 2.4, 2.9, -1.9, -1.2, 74, (-2, 2, -5)), (1, 1.8, 3.0, 5.7, -0.75, 1.6, 75, (2, -2, 4)), (1, 1.5, 3.4, 7.9, 0.25, 4.4, 76, (2, 2, -3)), (0, -1.5, 1.7, 1.3, -2.8, -1.2, 77, (6, -7, 40))])}
def build(name, turn, parts, seam):
    F = [Matrix.Identity(4), R90(turn) if turn else Matrix.Identity(4)]; os_ = []; far = [(-1, -4), (1, 4)]
    for h, *p in parts: o = block(*p, lim=[(-3.7, -1)] if turn and h == 0 else [(3.7, 1)] if turn else [(-3.7, -1), (3.7, 1)], back=.6 if name.endswith("In") and p[5] == 77 else BACK); o.data.transform(F[h]); os_.append(o)
    a = os_[0]; boo(a, os_[1:]); E = []
    for (s, x), f in zip(far, F): M = f @ Matrix.Translation((x, 0, 0)); c = ob(seam.data.copy()); c.data.transform(M); E.append(c)
    c = [box(-5.5, 5.5, 1.2, BACK-.1, -1, 7.3)] if not turn else [box(-5.5, -.9 if turn > 0 else BACK-.1, 1.2, BACK-.1, -1, 7.3), box(1.0 if turn > 0 else -BACK+.1, 5.5, 1.2, BACK-.1, -1, 7.3)]
    if turn: c[1].data.transform(F[1])
    boo(a, c+E); keep = [((F[0] @ V((-1, 0, 0))), 4), ((F[1] @ V((1, 0, 0))), 4)]
    whole = a.data.copy(); w = bmesh.new(); w.from_mesh(whole); bmesh.ops.triangulate(w, faces=w.faces); w.to_mesh(whole); w.free()          # with both whole columns: light and edges near an end are taken from this
    q = box(-4, 4, -9, 9, ROOT, 20) if not turn else box(-4, 12, -12 if turn > 0 else -4, 4 if turn > 0 else 12, ROOT, 20); boo(a, [q], "INTERSECT"); B = 2.6              # a flat back
    boo(a, [box(-9, 9, B, 30, -5, 30) if not turn else box(-30, -B, B, 30, -5, 30) if turn > 0 else box(B, 30, -9, 30, -5, 30)]+([box(-9, B, B, 30, -5, 30)] if turn and turn < 0 else []), "DIFFERENCE"); raw = a.data.copy()
    for k in [1.1-.05*i for i in range(21)]+[.02]:                            # tidy as hard as keeps it closed
        a.data = raw.copy(); tidy(a, keep, k); b = bmesh.new(); b.from_mesh(a.data); bad = sum(not e.is_manifold for e in b.edges); b.free()
        if not bad: break
    print("TIDY", k); a.name = a.data.name = name
    me = a.data; me.calc_loop_triangles(); b = bmesh.new(); b.from_mesh(me); print("CLIFF", name, "tris", len(me.loop_triangles), "open", sum(not e.is_manifold for e in b.edges), "area %.0f" % sum(f.calc_area() for f in b.faces), "size", [round(max(v.co[i] for v in b.verts)-min(v.co[i] for v in b.verts), 2) for i in range(3)], "high %.2f" % max(v.co.z for v in b.verts)); b.free(); return a, whole, F
def hidden(F, turn):
    def h(o, f):
        c, n = f.center, f.normal
        if max(o.data.vertices[i].co.z for i in f.vertices) < ROOT+.01: return True
        for k, x in ((0, -4), (1, 4)):
            p, m = F[k].inverted() @ c, F[k].inverted().to_3x3() @ n
            if abs(p.x-x) < 2e-3 and abs(m.x) > .99: return True             # the end, always against the next piece
            if m.y > .5 and p.y > 1.2 and (not turn or k == (0 if (c.x < 0 if turn < 0 else -c.x > c.y) else 1) or turn): return True          # the back, in the hill
        return False
    return h
def paint(o, whole, F, turn, T, ph, no):
    X, Y, P, N, AO, dv, dc = light_and_edges(o, T, whole); sets = []; g = lambda M, A, tr: A@np.array(M.to_3x3())+(np.array(M.translation) if tr else 0)
    q = [np.array(F[k].inverted().to_3x3()) for k in (0, 1)]; L = [P@q[k].T for k in (0, 1)]; n = [N@q[k].T for k in (0, 1)]; d = [L[0][:, 0]+4, 4-L[1][:, 0]]      # how far from each end
    sets.append((L[0]+np.array([4, 0, 0]), n[0])); sets.append((L[1]-np.array([4, 0, 0]), n[1])); near = [1-sm(.35, 1.7, x) for x in d]
    if turn: w = [sm(-.7, .7, d[1]-d[0]), None]; w[1] = 1-w[0]
    else: sets.append((L[0]+np.array([11.3*no+30, 0, 0]), n[0])); w = near+[1-near[0]-near[1]]
    out = None
    for (p, m), k in zip(sets, w): r = stone(p, m, AO, dv, dc, ph, 0)[1:]; r = [v*(k[:, None] if v.ndim == 2 else k) for v in r]; out = r if out is None else [a+b for a, b in zip(out, r)]
    out[1] = out[1]-(.12+.55*np.abs(out[2]-.5)+.5*np.clip(out[4]-.45, 0, 1))*(1-sm(.62, .86, N[:, 2]))*sm(.3, 1.3, P[:, 2]+(out[2]-.5)*2)     # walls hold less snow than ledges: broken patches, no full white faces
    col, done = np.zeros((T, T, 3)), np.zeros((T, T), bool); col[Y, X] = snowed(*out, AO); done[Y, X] = True; save(col, done, f"{H}/{o.name}_{T}.png", T); print("USED", o.name, "%.0f%%" % (done.mean()*100))
if __name__ == "__main__":
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.context.preferences.filepaths.save_version = 0; s = [block(*p) for p in SEAM]; seam = boo(s[0], s[1:]); ph = photo(); done = []
    for no, (n, (turn, parts)) in enumerate(KIT.items()):
        o, whole, F = build(n, turn, parts, seam); done.append(o)
        if MODE == "all":
            print("FITS", pack([o], 1024, hidden(F, turn))); paint(o, whole, F, turn, 1024, ph, no); m = bpy.data.materials.new(n); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Roughness"].default_value = .95; b.inputs["Specular IOR Level"].default_value = .2; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(f"{H}/{n}_1024.png"); t.links.new(i.outputs[0], b.inputs["Base Color"]); o.data.materials.clear(); o.data.materials.append(m)
            o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=f"{H}/{n}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False); o.select_set(False)
    bpy.data.objects.remove(seam); [bpy.data.meshes.remove(m) for m in list(bpy.data.meshes) if m.users == 0]; bpy.ops.wm.save_as_mainfile(filepath=H+"/CliffKit_v01.blend")
