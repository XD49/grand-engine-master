# ART-CLIFF-4: the cliff kit ready for the game. blender -b --factory-startup -P game.py
# Reads the finished pieces (v02, v04, v06, v13; the cones from v09), writes one FBX for each into fbx/ with its solid shape as COL_<name>, plus new snow pieces: a cap for every top piece and a skirt for each end.
# Snow pieces carry no texture: uv 0 = (1, 1) and uv 1 x = bend, for the game's own snow shader (GE/Survival/GroundVertexLit), the same as the crash drifts of ART-BANK-1.
import sys, os; H8 = os.path.dirname(os.path.abspath(__file__)); K0 = H8+"/.."; sys.path[:0] = [K0+"/v02", K0+"/v03_hand", K0+"/v04_ledge", K0+"/v05_way", K0+"/v06_top", K0+"/v07_read", K0+"/v09_rest", K0+"/v13_notch"]
import bpy, bmesh, math, numpy as np; from mathutils import Vector as V
import cliff2 as C, face as F, ledge as LG, top as TP; S0 = dict(C.KIT); import way13 as W; sys.path.insert(0, K0+"/../../Levels/CrashSite/v03_drifts"); from keep_snow import mark; sm = F.sm; FBX = os.environ.get("OUTF", H8+"/fbx"); os.makedirs(FBX, exist_ok=True)
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.context.preferences.filepaths.save_version = 0
RET = ("Shelf_",)                                                         # replaced pieces stay in their old folders
SRC = [("v02/CliffSteep_v02.blend",), ("v04_ledge/CliffLedge_v04.blend",), ("v06_top/CliffTop_v06.blend",), ("v13_notch/CliffNotch_v13.blend",), ("v09_rest/CliffRest_v09.blend",)]; ROCK = []
for (f,) in SRC:
    with bpy.data.libraries.load(os.environ.get("WAY") if "v13" in f and "WAY" in os.environ else K0+"/"+f) as (s, d): d.objects = [n for n in s.objects if not any(q in n for q in RET) and ("v09" not in f or "Cone" in n)]          # of v09 only the cones are still used
    for o in d.objects: bpy.context.scene.collection.objects.link(o); ROCK.append(o)
def noise(x, y): return .5*np.sin(1.3*x+.8*y+1)+.3*np.sin(2.7*x-1.9*y+2)+.2*np.sin(4.3*x+3.1*y)
#        t = metres back from the rock's edge, u = height over the snow's own level there, b = bend
ROLL = [(.22, -.22, .25), (-.10, -.34, .25), (-.30, -.02, .25), (-.20, .26, -.35), (.25, .40, -.1), (1.1, .34, 0), (2.2, .22, 0), (3.3, .14, 0), (4.4, .08, 0), (5.6, -.45, 0)]
def cap(name, s, k, bend=None, hand=False, deep=1.):
    x, y, z = C.grid(s); ex, ey, ez = x[:, -1], y[:, -1], z[:, -1]; brk = LG.TOPS[s["top"]] if "top" in s else [tuple(q) for q in F.WAVE]; xs = [q[0] for q in brk]
    for _ in range(3): xs = sorted(xs+[(p+q)/2 for p, q in zip(xs, xs[1:]) if q-p > .75 or q-p > (.14 if hand else .3) and abs(np.interp(q, ex, ez)-np.interp(p, ex, ez)) > .7])
    xs = np.array(xs); fy, fz = np.interp(xs, ex, ey), np.interp(xs, ex, ez); w = sm(0, 1.1, 4-np.abs(xs)); vs, bd = [], []; calm = np.array([np.interp(q+np.linspace(-.9, .9, 13), ex, ez).mean() for q in xs])
    notch = sm(-.4, -1.3, fz-8)*w if hand else 0*xs; ln = noise(xs*.8, k*3.7); lobes = .42*ln*w; thick = np.clip(1+.75*noise(xs*.6+9, k*2.1)*w, .35, 1.7); hill = 8.12+(np.minimum(np.array([np.interp(q, ex, ez) for q in xs])-8, 0) if hand else 0*xs)*sm(-.3, -1.2, fz-8)
    slope = np.array([abs(np.interp(q+.2, ex, ez)-np.interp(q-.2, ex, ez))/.4 for q in xs]); flank = sm(.5, 1.4, slope)*(1 if hand else 0)        # ART-CLIFF-8: on the notch's steep sides the snow comes out to the rock's edge, so no bare rim shows from the top
    for i, q in enumerate(xs):
        for t, u, b in ROLL:
            far = float(sm(3.1, 5.0, t)) if fz[i] > 8.05 else float(sm(.4, 2.8, t)); fr = max(fz[i]+.02, .45*fz[i]+.55*calm[i]) if w[i] > 0 and not notch[i] else fz[i]; lev = fr*(1-far)+hill[i]*far; tt = t*(deep if t > 1 else 1); u = u*(thick[i] if u < 0 or t < 2 else 1)*(1-.45*notch[i]) if t < 5 else u
            yy = fy[i]+tt+(lobes[i]*float(sm(1.2, .2, t)) if t < 1.2 else 0)+.75*notch[i]*(1-flank[i])*float(sm(2.5, 1, t))-.22*flank[i]*notch[i]*float(sm(1.2, .3, t))-(.14*w[i]*noise(q*2.3, k) if t <= 0 else 0); zz = lev+u+(.09*noise(q*.7+t*.5, t*1.6+k)*w[i]*float(sm(.1, 1, t)) if t < 5 else 0)
            if .2 < t < 4.5 and u > 0: zz = max(zz, fz[i]+.10)
            vs.append((q, yy, zz)); bd.append(b)
    m = len(ROLL); FC = [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(len(xs)-1) for j in range(m-1)]; return finish(name, vs, FC, bd, bend, 2)
def finish(name, vs, FC, bd, bend=None, row=0, drop=.55):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(map(float, p)) for p in vs], [], FC); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    if bend: q = C.bent(o, dict(bend=bend), row); bpy.data.objects.remove(o); o = q; o.name = o.data.name = name; me = o.data
    b = bmesh.new(); b.from_mesh(me); bmesh.ops.triangulate(b, faces=b.faces, quad_method="SHORT_EDGE"); bmesh.ops.recalc_face_normals(b, faces=b.faces)
    if sum(f.normal.z*f.calc_area() for f in b.faces) < 0: bmesh.ops.reverse_faces(b, faces=b.faces)
    b.to_mesh(me); b.free(); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); u0, u1 = me.uv_layers.new(name="cover"), me.uv_layers.new(name="bend")
    for l in me.loops: u0.data[l.index].uv = (1, 1); u1.data[l.index].uv = (bd[l.vertex_index], 0)
    me.update(); mark(me, -1, all="Skirt" in name)      # the ends stand on steep banks: all of a drift is marked
    m = bpy.data.materials.get("Snow_GroundShader") or bpy.data.materials.new("Snow_GroundShader"); m.diffuse_color = (.8, .82, .85, 1); me.materials.append(m)
    c = me.copy(); b = bmesh.new(); b.from_mesh(c); g = bmesh.ops.extrude_edge_only(b, edges=[e for e in b.edges if e.is_boundary]); bmesh.ops.translate(b, verts=[v for v in g["geom"] if isinstance(v, bmesh.types.BMVert)], vec=(0, 0, -drop))
    bmesh.ops.holes_fill(b, edges=[e for e in b.edges if e.is_boundary], sides=0); bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces)      # solid: the drawn snow, sides going down, a plain bottom
    if b.calc_volume(signed=True) < 0: bmesh.ops.reverse_faces(b, faces=b.faces)
    print("OPEN", name, sum(not e.is_manifold for e in b.edges))
    c.name = "COL_"+name; b.to_mesh(c); b.free(); c.materials.clear(); [c.uv_layers.remove(q) for q in list(c.uv_layers)]; COL[name] = c; return o
COL = {}; SNOW = []; P = "Cliff_Snow_"
def flat(n, **k): d = {**LG.KIT, **TP.KIT, **S0}; return dict(d["Cliff_Steep_"+n], **k)
SNOW.append(cap(P+"Cap_Plain", flat("A"), 1))
for i, n in enumerate("ABCDE"): SNOW.append(cap(P+"Cap_"+n, flat("Top_"+n), 2+i))
for i, (n, a) in enumerate((("L", -1), ("R", 1))): SNOW.append(cap(P+"Cap_End_"+n, flat("Top_End_"+n), 8+i, ("end", a)))
for i, (n, a) in enumerate((("Out", 45), ("In", -45))): SNOW.append(cap(P+"Cap_"+n, flat(n), 11+i, ("corner", a), deep=.45))
for i, n in enumerate("AB"): SNOW.append(cap(P+"Cap_Hand_"+n, W.KIT[f"Cliff_Hand_{n}3"], 14+i, hand=True))
def skirt(name, a, k):
    """a drift blown against the end of the cliff: it follows the rock's bow, low at the front, highest where the rock turns away, a sharp crest a little off the rock with a scoured hollow behind it. Lay it on the ground"""
    U = np.linspace(-3.4, 8.2, 18); vs, bd = [], []; r = 5.2/math.radians(70); T = [(-.9, -9), (.05, .72), (.45, .60), (.95, 1.0), (1.25, .80), (1.9, .42), (2.8, .15), (3.9, -9)]; rim0 = lambda q: float(np.interp(q, *(lambda X: (X, F.rim(X[:, None])[:, 0]))(np.linspace(-4, 4, 81))))
    for i, u in enumerate(U):
        if u < 0: p, n = V((-1.2+u, rim0(np.clip((-1.2+u)*a, -4, 4)), 0)), V((0, -1, 0))
        else: t = min(u, 5.2)/r; e = max(u-5.2, 0); p = V((-1.2+r*math.sin(t)+e*math.cos(t), rim0(min(-1.2+u, 4)*a if u < 5.2 else 4)+r*(1-math.cos(t))+e*math.sin(t), 0)); n = V((math.sin(t), -math.cos(t), 0))
        f = i/(len(U)-1); h = 2.3*float(sm(0, .62, f))**1.2*float(sm(1.02, .80, f))*(1+.14*noise(u*.9, k)); g = .45+.55*float(sm(0, .5, f)); wob = .30*noise(u*.6, k+2)
        for j, (d, c) in enumerate(T):
            q = p+n*(d*(g if d > 0 else 1)+(wob if .3 < d < 3 else 0)); edge = c < 0 or i in (0, len(U)-1); z = -.15 if edge and d > 0 else (-.15 if edge else h*c); z = h*.72 if d < 0 and 0 < i < len(U)-1 else z; vs.append((q.x*a, q.y, z)); bd.append(-.35 if c == 1 else .25 if .4 < c < .9 and d > 1 else 0)
    m = len(T); return finish(name, vs, [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(len(U)-1) for j in range(m-1)], bd, drop=.7)
for n, a in (("L", -1), ("R", 1)): SNOW.append(skirt(P+"Skirt_End_"+n, a, 3 if a > 0 else 8))
def solid(o):
    """the solid shape of a rock piece: the drawn rock itself without paint. RATIO < 1 thins it out inside, its border stays"""
    k = float(os.environ.get("RATIO", .75)); c = o.data.copy(); c.name = "COL_"+o.name; c.materials.clear()
    b = bmesh.new(); b.from_mesh(c); bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-4); b.to_mesh(c); b.free(); [c.uv_layers.remove(q) for q in list(c.uv_layers)]; [c.attributes.remove(c.attributes[n]) for n in ("hid", "custom_normal") if n in c.attributes]
    t = math.radians(45 if "_Out_" in o.name else -45 if "_In_" in o.name else 0); r = 2*(int(o.name[-1])-1) if t else 0; border = lambda p: abs(p.x+4) < .01 or abs(p.x*math.cos(t)+(p.y+r)*math.sin(t)-4) < .01      # ART-CLIFF-9: a corner's right side is turned, so it is looked for in the neighbour's own frame
    if k < 1:
        q = bpy.data.objects.new("t", c); bpy.context.scene.collection.objects.link(q); g = q.vertex_groups.new(name="in"); g.add([v.index for v in c.vertices if not border(v.co) and .9 < v.co.z < 7.2], 1, "REPLACE"); m = q.modifiers.new("d", "DECIMATE"); m.ratio = k; m.vertex_group = "in"; m.vertex_group_factor = 1000; bpy.context.view_layer.objects.active = q; q.select_set(True); bpy.ops.object.modifier_apply(modifier="d"); c = q.data; bpy.data.objects.remove(q)
    COL[o.name] = c
for o in ROCK: solid(o)
if "RATIO" in os.environ:                                                  # test only: the thinned solids under the rocks' own names
    for o in ROCK: o.data = COL[o.name]
    bpy.ops.wm.save_as_mainfile(filepath=sys.argv[-1]); print("SOLID", sum(len(COL[o.name].polygons) for o in ROCK)); sys.exit()
for o in ROCK+SNOW:
    c = bpy.data.objects.new("COL_"+o.name, COL[o.name]); bpy.context.scene.collection.objects.link(c); bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); c.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f"{FBX}/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    o.data.calc_loop_triangles(); c.data.calc_loop_triangles(); e = max((o.data.vertices[q.vertices[0]].co-o.data.vertices[q.vertices[1]].co).length for q in o.data.edges); print("PIECE", o.name, "| drawn", len(o.data.loop_triangles), "| solid", len(c.data.loop_triangles), "| size", [round(v, 1) for v in o.dimensions], "| longest edge %.2f" % e, "|", *[q.name for q in o.data.materials])
bpy.ops.wm.save_as_mainfile(filepath=os.environ.get("OUTB", H8+"/CliffGame_v08.blend"))
