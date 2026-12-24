# ART-CLOTH-1 (a): three ways a frozen dead crewman can carry the cloth.   make(kind, pose, link) -> objects, in the crewman's own space (metres, +Z up, front -Y, origin on the ground)
#   A blanket pulled over him     B blanket tied to a broken strut beside him     C strips bound round neck, arm and shin, one end on the snow
import bpy, bmesh, math, os, random; from mathutils import Vector as V, Matrix as M; from mathutils.bvhtree import BVHTree
UVB = {"blanket": (0, 0, 144, 192), "flag": (152, 0, 96, 144), "strip": (0, 200, 248, 24), "strip2": (0, 228, 248, 24)}
def uvof(k, u, v): x, y, w, h = UVB[k]; return ((x+.5+u*(w-1))/256, 1-(y+.5+v*(h-1))/256)
def sheet(name, P, k, n, m, uv=None):
    """P: (n+1)*(m+1) points, row by row; u along a row, v down the rows"""
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(p) for p in P], [], [(j*(n+1)+i, j*(n+1)+i+1, (j+1)*(n+1)+i+1, (j+1)*(n+1)+i) for j in range(m) for i in range(n)]); L = me.uv_layers.new(name="UVMap")
    for l in me.loops: j, i = divmod(l.vertex_index, n+1); L.data[l.index].uv = uvof(k, *(uv(i/n, j/m) if uv else (i/n, j/m)))
    me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); return bpy.data.objects.new(name, me)
def tree(*obs):
    v, f = [], []
    for o in obs: b = len(v); v += [o.matrix_world @ q.co for q in o.data.vertices]; f += [[b+i for i in p.vertices] for p in o.data.polygons]
    return BVHTree.FromPolygons(v, f)
def drape(body, X, w, h, pin=None, frames=70, seed=0, onto=False):
    """a real cloth fall on the man and the snow, then thinned to PS2 size"""
    sc = bpy.context.scene; n, m = 22, 30; r = random.Random(seed); P = [X @ V(((i/n-.5)*w, (.5-j/m)*h, .015*math.sin(i*.9+j*.5)+r.uniform(-.004, .004))) for j in range(m+1) for i in range(n+1)]
    if onto:                                                         # the pinned part starts on the coat itself, the rest hangs level with it
        t = tree(body); hit = {k: t.ray_cast(V((p.x, p.y, 3)), V((0, 0, -1)))[0] for k, p in enumerate(P) if pin(*divmod(k, n+1))}
        for k, h_ in hit.items():
            if h_: P[k] = h_+V((0, 0, .03))
        md_ = max(p.z for p in P[:]); P = [p if k in hit and hit[k] else V((p.x, p.y, max(p.z, (t.ray_cast(V((p.x, p.y, 3)), V((0, 0, -1)))[0] or V((0, 0, 0))).z+.05))) for k, p in enumerate(P)]
    o = sheet("Cloth_Blanket", P, "blanket", n, m); sc.collection.objects.link(o); b = body.copy(); b.data = body.data.copy(); sc.collection.objects.link(b); b.modifiers.clear(); b.modifiers.new("c", "COLLISION"); b.collision.thickness_outer = .016; b.collision.cloth_friction = 30
    bpy.ops.mesh.primitive_plane_add(size=8); g = bpy.context.object; g.modifiers.new("c", "COLLISION"); g.collision.thickness_outer = .012; g.collision.cloth_friction = 40
    md = o.modifiers.new("k", "CLOTH"); s = md.settings; s.quality = 12; s.mass = .5; s.tension_stiffness = s.compression_stiffness = 25; s.shear_stiffness = 12; s.bending_stiffness = 1.2; s.air_damping = 2; md.collision_settings.distance_min = .014; md.collision_settings.collision_quality = 5; md.collision_settings.use_self_collision = False; md.collision_settings.self_distance_min = .012
    if pin: vg = o.vertex_groups.new(name="pin"); vg.add([i for i in range(len(P)) if pin(*divmod(i, n+1))], 1, "REPLACE"); s.vertex_group_mass = "pin"
    md.point_cache.frame_start, md.point_cache.frame_end = 1, frames
    for f in range(1, frames+1): sc.frame_set(f); bpy.context.view_layer.update()
    e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()); me = bpy.data.meshes.new_from_object(e); o.modifiers.clear(); o.data = me; [bpy.data.objects.remove(q) for q in (b, g)]; sc.frame_set(1)
    d = o.modifiers.new("d", "DECIMATE"); d.ratio = .34; me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); o.modifiers.clear(); o.data = me
    t = tree(body)                                                  # what the thinning pushed into him comes out again
    for v in me.vertices:
        q, nn, _, dd = t.find_nearest(v.co)
        if q and dd < .06 and (v.co-q).dot(nn) < .012: v.co = q+nn*.014
        v.co.z = max(v.co.z, .012)
    me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); sc.collection.objects.unlink(o); return o
def lay(body, X, w, h, n=13, m=16, seed=5):
    """a blanket lying over a low body: it rests on the coat and hangs in slack to the snow, a few folds, a corner turned"""
    t = tree(body); r = random.Random(seed); xy = [[X @ V(((i/n-.5)*w*(1-.05*math.sin(j*.7)), (.5-j/m)*h+.03*math.sin(i*1.3), 0)) for i in range(n+1)] for j in range(m+1)]
    H_ = [[max(((t.ray_cast(V((p.x+a, p.y+b, 2)), V((0, 0, -1)))[0] or V((0, 0, 0))).z for a, b in ((0, 0), (.035, 0), (-.035, 0), (0, .035), (0, -.035))), default=0)+.020 for p in q] for q in xy]; Z = [q[:] for q in H_]
    for _ in range(90): Z = [[max(H_[j][i], sum(Z[min(max(j+b, 0), m)][min(max(i+a, 0), n)] for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))/4-.0045) for i in range(n+1)] for j in range(m+1)]
    P = [V((p.x, p.y, max(.012, Z[j][i]+(.020*math.sin(i*1.9+j*.6)+.012*math.sin(j*1.7+i*.5))*(.4+.6*(Z[j][i] > H_[j][i]+.01))+r.uniform(0, .008)))) for j, q in enumerate(xy) for i, p in enumerate(q)]; return sheet("Cloth_Blanket", P, "blanket", n, m)
def band(body, c, ax, wide, turns=1, off=.012, n=10, k="strip", seed=1, tilt=.18, rmax=.24):
    """strips wound round a limb: rays from outside find the coat, each turn lies half over the last"""
    t = tree(body); c, ax = V(c), V(ax).normalized(); r = random.Random(seed); u = ax.orthogonal().normalized(); w = ax.cross(u); P = []; cols = n+1; out = []
    for j in range(turns):
        a0 = ax*((j-(turns-1)/2)*wide*.72); tl = r.uniform(-tilt, tilt)
        for e, lift in ((-.5, off*.4), (0., off*1.6), (.5, off*1.1)):
            for i in range(cols):
                a = 2*math.pi*i/n; d = u*math.cos(a)+w*math.sin(a); o = c+a0+ax*(e*wide+tl*wide*math.sin(a+j)); h = t.ray_cast(o+d*rmax, -d, rmax)[0]; q = (h-o).length if h and (h-o).dot(d) > 0 else .05; P.append(o+d*(q+lift+r.uniform(0, .004)))
        out.append(sheet(f"Cloth_Band{j}", P, k, n, 2, lambda u_, v_, j=j: ((.03+.30*(j % 3)+u_*.32), .06+v_*.88))); P = []
    return out
def tail(pts, wide, side, k="strip", u0=.45, lift=.0):
    """a loose end: a strip along points"""
    p = [V(q) for q in pts]; P = []; side = V(side)
    for i, q in enumerate(p): d = (p[min(i+1, len(p)-1)]-p[max(i-1, 0)]).normalized(); s = (side-d*side.dot(d)).normalized(); P += [q-s*wide/2, q+s*wide/2]
    return sheet("Cloth_Tail", P, k, 1, len(p)-1, lambda u, v: (u0+(1-u0)*v, .02+.96*u))
def strut(h, lean, turn, at):
    bm = bmesh.new(); L = bm.loops.layers.uv.new("UVMap"); R = []; X = M.Translation(V(at)) @ M.Rotation(turn, 4, "Z") @ M.Rotation(lean, 4, "Y")
    for z, r, x in ((-.25, .024, 0), (h*.62, .024, 0), (h*.94, .022, .012), (h, .018, .05), (h+.07, .010, .11)): R.append([bm.verts.new(X @ V((x+r*math.cos(a*math.pi/3), r*math.sin(a*math.pi/3), z))) for a in range(6)])
    for a, b in zip(R, R[1:]):
        for i in range(6): f = bm.faces.new((a[i], a[(i+1) % 6], b[(i+1) % 6], b[i])); f.smooth = True; [setattr(l[L], "uv", (.02+.1*(l.vert.co.x*3 % 1), l.vert.co.z*.4)) for l in f.loops]
    bm.faces.new(R[-1]); me = bpy.data.meshes.new("Strut"); bm.to_mesh(me); bm.free(); return bpy.data.objects.new("Strut", me), X
def flag(X, top, w, h, drop=.95, seed=3):
    """frozen stiff as the last wind left it: tied at the strut, half fallen, in hard folds"""
    n, m = 9, 8; r = random.Random(seed); P = []
    for j in range(m+1):
        for i in range(n+1):
            u, v = i/n, j/m; a = drop*(.55+.45*u); x = w*u*math.cos(a)*(.96+.04*v); z = top-h*v*(1-.10*u)-w*u*math.sin(a)*.62; y = .055*math.sin(u*9+v*1.4)*min(1, u*2.5)+.05*u*math.sin(v*4+1)
            P.append(X @ V((x+.026, y, z)))
    return sheet("Cloth_Flag", P, "flag", n, m)
def make(kind, pose, body):
    sl = pose == "Slumped"; O = []; hard = []
    if kind == "A":
        # hung on him first (his chest, or his side), then it falls
        if sl: X = M.Translation((-.02, .08, .90)) @ M.Rotation(math.radians(8), 4, "Z"); O = [drape(body, X, 1.55, 1.55, pin=lambda j, i: 6 <= j <= 7 and 9 <= i <= 12, seed=4, onto=True)]
        else: O = [lay(body, M.Translation((-.10, .02, 0)) @ M.Rotation(math.radians(62), 4, "Z"), 1.25, 1.45)]
    if kind == "D":                                                  # after the search: the body lies bare, the cloth lies beside him as a crumpled roll
        c = V((-.74, -.42, 0)) if sl else V((.16, -.74, 0)); n, m = 9, 6; P = []; r = random.Random(9); A_ = M.Rotation(-1.0 if sl else -.9, 4, "Z")
        for j in range(m+1):
            for i in range(n+1): a = 2*math.pi*i/n; e = (0, .72, 1., .90, 1.04, .74, 0)[j]; q = 1+.13*math.sin(i*2.7+j*1.9); P.append(c+A_ @ V(((j/m-.5)*.62, .140*e*q*math.cos(a), max(.0, .075+.085*e*q*math.sin(a)))))
        for j in range(m+1): P[j*(n+1)+n] = P[j*(n+1)].copy()
        O = [sheet("Cloth_Drop", P, "blanket", n, m, lambda u, v: (.05+.5*u, .55+.38*v))]
    if kind == "B":
        at = (-.62, .32, 0) if sl else (-.25, .62, 0); s, X = strut(1.62, math.radians(9), math.radians(200 if sl else 160), at); hard = [s]; O = [flag(X, 1.56, .86, 1.12)]
        O += [tail([X @ V((.03, .03, 1.50)), X @ V((-.035, .03, 1.44)), X @ V((-.03, -.035, 1.40)), X @ V((.035, -.03, 1.36))], .07, X.to_3x3() @ V((0, 0, 1)), u0=.2)]
    if kind == "C":
        d = (-.025, .4336, 0) if sl else (-.2587, .1422, 0); D = lambda p: V(p)+V(d)
        if sl: O = band(body, D((.03, .07, .70)), (0, -.35, 1), .11, 2, .014, 10, rmax=.32, seed=2)+band(body, D((.345, .07, .38)), (.30, -.25, -.9), .10, 3, .012, 8, seed=5, rmax=.16)+band(body, D((-.184, -.65, .19)), (0, -.6, -.8), .10, 2, .012, 8, seed=7, rmax=.14)+[tail([D(q) for q in ((.13, -.10, .70), (.17, -.13, .56), (.15, -.15, .42), (.20, -.16, .30))], .15, (1, 0, 0), "strip2"), tail([D(q) for q in ((.43, .02, .30), (.52, .02, .12), (.66, -.04, .02), (.86, -.02, .015), (1.05, -.10, .02))], .17, (0, 1, 0))]
        else: O = band(body, D((-.47, -.02, .22)), (-.8, -.45, -.1), .11, 2, .014, 10, rmax=.32, seed=2)+band(body, D((-.25, -.02, .41)), (.9, -.15, -.1), .10, 3, .012, 8, seed=5, rmax=.16)+band(body, D((.62, -.25, .15)), (.8, .6, -.2), .10, 2, .012, 8, seed=7, rmax=.12)+[tail([D(q) for q in ((-.36, .14, .36), (-.38, .30, .20), (-.42, .42, .03), (-.55, .58, .015), (-.74, .66, .02))], .17, (1, .2, 0))]
    return O, hard
