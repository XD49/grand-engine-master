# blender -b --factory-startup -P render_charger.py -- <out folder> [A B C U] [extra]     extra: only whole ice from behind, from the side, and from 30 m without a fire.   concept stills, Blender, not the game
import sys, os; H = os.path.dirname(os.path.abspath(__file__)); L = H+"/../look_v01"; KL = [a for a in sys.argv[sys.argv.index("--")+2:] if a in "ABCU"] or list("ABCU"); FAST = "fast" in sys.argv; EXTRA = "extra" in sys.argv; sys.argv = sys.argv[:sys.argv.index("--")+2]; sys.path[:0] = [H, L]
src = open(L+"/render_looks.py", encoding="utf-8").read().split("for k in KL:")[0].split("\n", 2)[2].replace("KL = ", "KL_ = "); HL = L; sys.path[:0] = [L+"/../../../Vehicles/Plane1/v01"]; import render_plane as RP; from render_plane import *; import looks
exec("\n".join(l for l in src.split("\n") if not l.startswith("import render_plane")))
import charger as CH, knocker as KN, bmesh, random; from mathutils import noise
M[0] = tint(ST[0], (.62, .66, .74)); M[1] = tint(ST[1], (.60, .63, .70)); M[3] = tint(ST[1], (.80, .62, .52)); I.node_tree.nodes["Principled BSDF"].inputs["Alpha"].default_value = .62
def frost(a):
    for m in (M[0], M[1], M[3], M[9]):
        for n in m.node_tree.nodes:
            if n.type == "MAP_RANGE" and n.inputs[1].default_value > .6 and .7 < n.inputs[2].default_value < 1.1: n.inputs[1].default_value, n.inputs[2].default_value = (.70, .80) if a else (.92, 1.02)
ICE = I; SN = MATS["snow"]
def ice(pts, cut, name, grow=.28, seed=1, squash=None):
    """a block of ice: the hull round the points, made rough, cut by planes [(point, normal)] whose far side is gone; what looks up is snow"""
    b = bmesh.new(); [b.verts.new(p) for p in pts]; r = bmesh.ops.convex_hull(b, input=b.verts); bmesh.ops.delete(b, geom=[v for v in b.verts if not v.link_faces], context="VERTS"); c = sum((v.co for v in b.verts), V())/len(b.verts)
    for v in b.verts: d = (v.co-c); d.z *= .6; v.co += d.normalized()*grow
    bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.35)
    for _ in range(3): bmesh.ops.subdivide_edges(b, edges=[e for e in b.edges if e.calc_length() > .75], cuts=1); bmesh.ops.triangulate(b, faces=b.faces)
    for p, n in cut:
        bmesh.ops.bisect_plane(b, geom=b.verts[:]+b.edges[:]+b.faces[:], plane_co=p, plane_no=n, clear_outer=True); bmesh.ops.holes_fill(b, edges=[e for e in b.edges if e.is_boundary]); bmesh.ops.triangulate(b, faces=b.faces)
        for _ in range(2): bmesh.ops.subdivide_edges(b, edges=[e for e in b.edges if e.calc_length() > .75], cuts=1); bmesh.ops.triangulate(b, faces=b.faces)
    for v in b.verts: v.co += noise.noise_vector(v.co*1.1+V((seed*7, 0, 0)))*.24+noise.noise_vector(v.co*2.7+V((seed*3, 5, 0)))*.09
    bmesh.ops.recalc_face_normals(b, faces=b.faces); me = bpy.data.meshes.new(name); me.materials.append(ICE); me.materials.append(SN)
    for f in b.faces: f.normal_update(); f.material_index = int(f.normal.z > .66 and f.calc_center_median().z > .9)
    b.to_mesh(me); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); OBJ.append(o); return o
def chips(c, seed, n=18):
    r = random.Random(seed); s = looks.S3()
    for i in range(n): t = r.uniform(3.3, 6.1); q = r.uniform(1.0, 2.4); p = V((c.x+math.cos(t)*q*1.5, c.y+math.sin(t)*q, 0)); w = r.uniform(.10, .32); s.beam(p+V((0, 0, -.1)), p+V((r.uniform(-.2, .2), r.uniform(-.2, .2), w*1.1)), w*1.5, w, 8, .5)
    put(s)
def fire_at(x, y):
    s = looks.S3(); r = random.Random(3)
    for i in range(7): a = i*.9; s.beam((x+math.cos(a)*.55, y+math.sin(a)*.55, .03), (x+math.cos(a)*.08, y+math.sin(a)*.08, .28), .11, m=5)
    for i in range(9): a = i*.7; s.beam((x+math.cos(a)*.72, y+math.sin(a)*.72, -.05), (x+math.cos(a)*.74, y+math.sin(a)*.74, .13), .2, m=1, k=.6)
    s.round((x, y, .12), (0, 0, 1), [(0, .17), (.22, .22), (.62, .02)], 7, 6); put(s)
# what each block of ice keeps: whole, then half thawed. (points kept by a test, planes)
def body_pts(k, s):
    v = [V(p) for p in s.v]
    if k == "A": return [p for p in v if p.z > -.2 and not (p.x < -1.2 and p.y < -.7)]
    if k == "B": return [p for p in v if p.z > -.3 and p.z < 1.95 and not (p.x < -1.12 and p.z > .9)]
    return [p for p in v if p.z > -.2 and p.x > -1.35]
def base(P): return P+[V((p.x*1.12, p.y*1.08+.0, -.4)) for p in P[::9]]
PRE = dict(A=[], B=[(V((.9, 0, 1.55)), V((.8, .2, .6)))], C=[(V((1.0, 0, 1.75)), V((.75, -.1, .65))), (V((-.6, 1.0, 1.9)), V((-.35, .5, .8)))])
HALF = dict(A=[(V((0, .2, .80)), V((0, -.35, 1))), (V((0, -1.05, 0)), V((0, -1, .25)))], B=[(V((0, .1, .85)), V((0, -.45, 1))), (V((0, -.55, 0)), V((0, -1, .3)))], C=[(V((0, .3, .95)), V((0, -.40, 1))), (V((0, -1.0, 0)), V((0, -1, .3)))])
W = dict(A=1.6, B=1.6, C=1.6); SEEDS = dict(A=2, B=4, C=7)
def drift(k): ground(W[k], True)
def man(x, y, yaw=2.0): b = body(x, y, yaw); b.location.z = 0; return b
def light(): day()
if __name__ == "__main__":
    for k in KL:
        if k == "U": continue
        s, c, ax, J = CH.build(CH.POSES[k]); P = base(body_pts(k, s)); f = c+ax*.35; fx = V((.15, c.y-1.75, 0))
        def scene(stage, fire=True):
            clear(); frost(1); drift(k); put(s); put(KN.icicles(s, SEEDS[k], .35, 34)); fire and fire_at(fx.x, fx.y)
            if stage == "whole": o = ice(P, PRE[k], "ice", seed=SEEDS[k])
            elif stage == "half": o = ice(P, HALF[k], "ice", seed=SEEDS[k]); chips(V((0, c.y-.2, 0)), SEEDS[k])
            else: o = None; chips(V((0, c.y-.2, 0)), SEEDS[k], 26)
            return o
        for q, e, t in (("wback", (6.2, 7.6, 2.6), (0, .4, 1.0)), ("wside", (8.6, c.y+1.6, 2.0), (0, c.y+1.2, 1.0))):      # whole ice from behind and from the side
            scene("whole"); man(2.4, 3.6, -2.6) if q == "wback" else man(1.2, c.y-2.6, -2.6); light(); lamp(V((fx.x, fx.y, .75)), 60); R(1200, 1000); persp(e, t, 42); shoot(f"{OUT}/{k}_{q}.png")
        scene("whole", False); man(2.75, c.y-.6, -2.2); air("game"); fogsync(); lamp(f, 6); R(1200, 600); persp((9, c.y-28, 1.75), (0, 0, 1.6), 26); shoot(f"{OUT}/{k}_30n.png")          # no fire yet, only the core's own light
        if EXTRA: continue
        cams = lambda: persp((4.4, c.y-7.6, 2.0), (-.1, .1, .95), 40)
        for st in ("whole", "half"):
            scene(st); man(2.75, c.y-.6, -2.2); light(); lamp(V((fx.x, fx.y, .75)) if st == "whole" else f+V((0, -.1, -.05)), 60 if st == "whole" else 28); R(1200, 1000); cams(); shoot(f"{OUT}/{k}_{st}.png")
        scene("whole"); man(2.3, c.y-2.0, -2.4); air("night"); fogsync(); lamp(V((fx.x, fx.y, .8)), 90); R(1200, 800); persp((4.0, c.y-6.4, 1.8), (0, .1, .95), 46); shoot(f"{OUT}/{k}_night.png")
        for st in ("whole", "half"):
            scene(st); man(2.75, c.y-.6, -2.2); air("game"); fogsync(); lamp(f if st == "half" else V((fx.x, fx.y, .75)), 25 if st == "half" else 60); R(1200, 600); persp((9, c.y-28, 1.75), (0, 0, 1.6), 26); shoot(f"{OUT}/{k}_30{'w' if st == 'whole' else ''}.png")
        scene("off"); man(.66, c.y-.82 if k != 'B' else c.y-1.35, 3.05); light(); lamp(f, 22); R(1200, 1000); persp((-2.7, c.y-3.6, 1.9), (0, c.y+.3, 1.0), 50); shoot(f"{OUT}/{k}_take.png")
        if not FAST: scene("half"); man(2.4, 3.6, -2.6); light(); lamp(f, 25); R(1200, 1000); persp((6.2, 7.6, 2.6), (0, .4, 1.0), 42); shoot(f"{OUT}/{k}_back.png")
    if "U" in KL:
        clear(); frost(0); ground(3, False); s, c, ax, J = CH.build(CH.STAND); put(s); g = looks.S3(); KN.add(g, KN.played(), Matrix.Translation((3.6, .2, 0)) @ Matrix.Rotation(math.radians(-28), 4, "Z")); Q = Matrix.Translation((-.2, 0, 0)) @ Matrix.Rotation(math.radians(-28), 4, "Z"); clear(); ground(3, False); t = looks.S3(); KN.add(t, s, Q); put(t); put(g); man(-2.6, -.7, 1.6); light(); lamp(Q @ (c+ax*.5), 25); R(1600, 1000); persp((1.0, -10.5, 1.9), (.9, 0, 1.05), 34); shoot(f"{OUT}/up.png")
        clear(); ground(3, False); put(s); light(); lamp(c+ax*.5, 25); R(1200, 1000); persp((4.6, 6.4, 2.6), (0, .1, .95), 40); shoot(f"{OUT}/up_back.png")
