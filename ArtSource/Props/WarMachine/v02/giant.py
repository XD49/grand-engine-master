# ART-SIDES-1: the rebels' war machine, a GREY SHAPE only. It knelt and died; you walk under its body. Metres. blender -b --factory-startup -P giant.py -- <out>
# v02, a MOURNER: the head hangs below the shoulders, a shawl over head and shoulders falls to the snow on its left, the right hand is on the ground.
# Human and bolted: every limb is an open frame round a thin leg, joints are drums, plates hang on the outside. No face, no head: a low hood with nothing in it. The cloth is a cloth simulation dropped on it, then thinned.
import os, sys, math, json; H_ = os.path.dirname(os.path.abspath(__file__)); OUT_ = sys.argv[sys.argv.index("--")+1]; R_ = H_+"/../../../Materials/MaterialMakerTrial/v4_density_trim/rig.py"; sys.dont_write_bytecode = True
exec(compile(open(R_, encoding="utf8").read().replace("__file__", "R_"), "rig.py", "exec")); import bmesh; from mathutils import Matrix as M, noise as NZ
G, G2 = flat("grey", (.105, .108, .112)), flat("cloth", (.20, .198, .19)); PV, PF = [], []
def add(vs, fs): i = len(PV); PV.extend(tuple(v) for v in vs); PF.extend(tuple(i+k for k in f) for f in fs)
def frame(p, q, up): p, q = V(p), V(q); z = (q-p).normalized(); x = V(up).cross(z).normalized(); return p, q, x, z.cross(x), z
def loft(p, q, up, secs):                                                # secs: (t along, half width, half depth, corner cut)
    p, q, x, y, z = frame(p, q, up); R = []
    for t, w, d, c in secs: o = p.lerp(q, t); R.append([o+x*a+y*b for a, b in ((-w+c, -d), (w-c, -d), (w, -d+c), (w, d-c), (w-c, d), (-w+c, d), (-w, d-c), (-w, -d+c))])
    n = len(R); add([v for r in R for v in r], [(i*8+j, i*8+(j+1) % 8, i*8+8+(j+1) % 8, i*8+8+j) for i in range(n-1) for j in range(8)]+[tuple(range(8))[::-1], tuple(range(n*8-8, n*8))])
def bar(p, q, w, up=(0, 0, 1)): p_, q_, x, y, z = frame(p, q, up if abs((V(q)-V(p)).normalized().dot(V(up))) < .95 else (0, 1, 0)); add([o+x*a*w+y*b*w for o in (p_, q_) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])
def drum(p, ax, r, l, n=10): z = V(ax).normalized(); x = z.orthogonal().normalized(); y = z.cross(x); P = [V(p)+z*s*l/2+(x*math.cos(a*2*math.pi/n)+y*math.sin(a*2*math.pi/n))*r for s in (-1, 1) for a in range(n)]; add(P, [(a, (a+1) % n, n+(a+1) % n, n+a) for a in range(n)]+[tuple(range(n))[::-1], tuple(range(n, 2*n))])
def limb(p, q, up, w0, w1, plate=1., bays=3):                            # four rails and their braces round a core, one long plate on the outside
    p_, q_, x, y, z = frame(p, q, up); c = [[p_.lerp(q_, t)+x*a*(w0+(w1-w0)*t)+y*b*(w0+(w1-w0)*t) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for t in [i/bays for i in range(bays+1)]]
    [bar(c[0][k], c[-1][k], .085*max(w0, .6), up) for k in range(4)]; [bar(c[i][k], c[i+1][(k+1) % 4], .05*max(w0, .6), up) for i in range(bays) for k in (range(4) if i % 2 else (1, 3, 0, 2))]; loft(p, q, up, [(0, w0*.42, w0*.42, .08), (1, w1*.42, w1*.42, .08)])
    if plate: o = y*(w0*1.18); loft(p_+o+(q_-p_)*.06, q_+y*(w1*1.25)-(q_-p_)*.12, up, [(0, w0*.7, .07, .02), (.18, w0*1.12*plate, .1, .03), (.75, w1*1.1*plate, .1, .03), (1, w1*.6, .07, .02)])
# the pose. It faces +y. Left foot (x-) planted, right knee down, left arm hangs over the raised knee, right arm driven into the ground as a prop; the back bowed. Way through: between the propping arm and the raised shin.
HL, HR = V((-1.5, -1.6, 5.4)), V((1.5, -1.8, 5.1)); KL, FL = V((-2.3, 3.4, 6.3)), V((-2.6, 3.9, .7)); KR, FR = V((2.0, 1.1, .95)), V((2.3, -4.6, .7)); SL, SR = V((-2.35, 2.5, 9.2)), V((2.6, 2.8, 8.7)); EL, WL = V((-3.3, 4.4, 6.6)), V((-1.7, 6.2, 5.4)); ER, WR = V((4.2, 4.6, 5.3)), V((3.9, 6.2, 1.0))
limb(HL, KL, (0, 0, 1), .95, .72); limb(KL, FL, (0, 1, 0), .78, .52, 1.1, 4); limb(HR, KR, (0, 1, 0), .95, .72); limb(KR, FR, (0, 0, 1), .75, .5); limb(SL, EL, (-1, .2, .3), .62, .5); limb(EL, WL, (0, 0, 1), .6, .42); limb(SR, ER, (1, 0, .3), .78, .6); limb(ER, WR, (1, .4, 0), .7, .5, 1.15, 4)
for p, ax, r, l in ((HL, (1, .1, 0), 1.0, 1.3), (HR, (1, .1, 0), 1.0, 1.3), (KL, (1, 0, 0), .92, 1.75), (KR, (1, 0, 0), .9, 1.7), (SL, (1, 0, .3), .8, 1.2), (SR, (1, 0, -.3), .85, 1.2), (EL, (1, .3, 0), .68, 1.3), (ER, (1, -.2, 0), .74, 1.4), (FL, (1, 0, 0), .5, 1.2)): drum(p, ax, r, l)
loft((-2.6, 2.9, .3), (-2.7, 6.3, .22), (0, 0, 1), [(0, .75, .3, .1), (.3, .95, .55, .2), (1, .7, .2, .08)]); loft((2.25, -4.4, .5), (2.5, -6.2, .25), (0, 0, 1), [(0, .7, .5, .15), (1, .85, .28, .1)])   # feet
for a in (-.55, 0, .55): loft((3.9+a, 5.9, 1.1), (3.85+a*1.9, 7.1, .0), (0, 0, 1), [(0, .2, .22, .05), (.6, .2, .2, .05), (1, .1, .1, .03)])
loft((0, -1.75, 4.6), (.1, -.7, 6.7), (0, 1, 0), [(0, 1.3, .8, .3), (.5, 1.55, 1.0, .35), (1, 1.0, .75, .25)])                     # hips
for i in range(5): t = i/4; o = V((.05, -1.0, 6.6)).lerp(V((.2, 1.0, 8.2)), t)-V((0, .5*math.sin(t*math.pi), 0)); loft(o, o+V((0, .25, .32)), (0, 1, 0), [(0, .62, .62, .15), (1, .55, .55, .15)])   # an open spine, you see the sky through the waist
[bar((s*1.0, -.4, 6.4), (s*1.4, 1.2, 8.0), .13) for s in (-1, 1)]
loft((.15, .6, 7.8), (.2, 3.4, 9.5), (0, -1, .6), [(0, 1.1, .8, .3), (.3, 1.7, 1.2, .45), (.7, 1.7, 1.0, .4), (1, .8, .4, .15)]); loft((.15, .0, 8.7), (.2, 1.2, 10.0), (0, -1, .6), [(0, 1.0, .5, .2), (1, .8, .45, .2)])   # chest, the engine on its back
HEAD0 = 0
loft((.2, 2.9, 9.0), (.2, 4.7, 7.9), (0, 0, 1), [(0, .75, .6, .2), (1, .6, .55, .2)])   # the neck, reaching forward
HEAD0 = len(PV); loft((.2, 4.4, 8.65), (.1, 5.5, 5.5), (0, 1, .4), [(0, .55, .5, .25), (.22, 1.0, .95, .4), (.6, 1.0, .9, .4), (.9, .72, .6, .28), (1, .5, .4, .2)])   # the head: plain, no face, bowed to the ground
def obj(n, vs, fs, m, smooth=False):
    me = bpy.data.meshes.new(n); me.from_pydata([tuple(v) for v in vs], [], fs); me.materials.append(m); o = bpy.data.objects.new(n, me); sc.collection.objects.link(o); b = bmesh.new(); b.from_mesh(me); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(me); b.free(); me.polygons.foreach_set("use_smooth", [smooth]*len(me.polygons)); return o
giant = obj("WarMachine_Kneeling", PV, PF, G); from mathutils.bvhtree import BVHTree as B_; bv = B_.FromPolygons([V(p) for p in PV], PF)
def top(x, y): h = bv.ray_cast(V((x, y, 30)), V((0, 0, -1)))[0]; return h.z if h else -9
# the cloth: one torn sheet over the shoulders and back, pinned where it was lashed
import numpy as np; HX = .16; XS, YS = np.arange(-7.0, 5.2, HX), np.arange(-6.5, 9.0, HX); Z0 = np.array([[top(x, y) for y in YS] for x in XS])
XX, YY = np.meshgrid(XS, YS, indexing="ij"); Z0[(Z0 < 4.6)] = -9; Z0[(XX > 3.3)] = -9; E = np.where(Z0 > 0, Z0+.16, -9.)
def steep(z): return np.where(z > 8.0, 1.5, 4.2)                          # the cloak: a tent over head, shoulders, left arm and knee; the sides fall nearly straight
for _ in range(110):
    Q = E.copy()
    for ax in (0, 1):
        for d in (-1, 1): m = np.roll(E, d, ax); Q = np.maximum(Q, m-steep(m)*HX)
    for d in (-1, 1):
        for e in (-1, 1): m = np.roll(np.roll(E, d, 0), e, 1); Q = np.maximum(Q, m-steep(m)*HX*1.414)
    E = Q
E = E+.26*np.sin(XX*5.2+np.sin(YY*1.1)*1.5)*np.clip((9-E)/4, 0, 1)+.26*np.sin(YY*4.6+np.sin(XX)*1.4)*np.clip((9-E)/4, 0, 1)   # a start for the folds
def torn(u, v): return NZ.noise(V((u*1.1, v*1.1, 3)))*.6+NZ.noise(V((u*3.1, v*3.1, 8)))*.4
nx, ny = len(XS), len(YS); cv = [(XS[i], YS[j], max(E[i, j], -1.2)) for i in range(nx) for j in range(ny)]; cf = []
for i in range(nx-1):
    for j in range(ny-1):
        x, y, z = XS[i]+HX/2, YS[j]+HX/2, E[i:i+2, j:j+2].mean(); t = torn(x+z*.6, y-z*.6); hem = .15
        if x > 2.0: hem = 6.9                                            # the right arm stays bare, its hand is on the ground
        elif x > -1.0 and y > 4.0: hem = 5.7 if x > -.9 else 4.6          # open under the brow
        elif x > -.6: hem = 3.6                                          # the back is torn short on this side: you can walk through
        if z < hem+1.0*t+(0 if hem > 1 else -.6): continue
        if z < 6 and torn(x*1.7+9, z*1.2+y) > .40: continue
        q = i*ny+j; cf.append((q, q+ny, q+ny+1, q+1))
par = list(range(len(cv)))                                               # keep only the one big piece
def fd(a):
    while par[a] != a: par[a] = par[par[a]]; a = par[a]
    return a
for f in cf: [par.__setitem__(fd(f[0]), fd(k)) for k in f[1:]]
from collections import Counter; bg_ = Counter(fd(f[0]) for f in cf).most_common(1)[0][0]; cf = [f for f in cf if fd(f[0]) == bg_]
cloth = obj("WarMachine_Cloth", cv, cf, G2, True); b = bmesh.new(); b.from_mesh(cloth.data); bmesh.ops.delete(b, geom=[v for v in b.verts if not v.link_faces], context="VERTS"); b.to_mesh(cloth.data); b.free(); vg = cloth.vertex_groups.new(name="pin"); vg.add([v.index for v in cloth.data.vertices if v.co.z > 9.4], 1, "REPLACE"); floor = obj("floor", [(-30, -30, .12), (30, -30, .12), (30, 30, .12), (-30, 30, .12)], [(0, 1, 2, 3)], G); floor.modifiers.new("c", "COLLISION")
giant.modifiers.new("c", "COLLISION"); giant.collision.thickness_outer = .06; giant.collision.cloth_friction = 40
md = cloth.modifiers.new("cl", "CLOTH"); s_ = md.settings; s_.vertex_group_mass = "pin"; s_.quality = 10; s_.mass = 1.2; s_.tension_stiffness = s_.compression_stiffness = 60; s_.shear_stiffness = 25; s_.bending_stiffness = 1.0; s_.shrink_min = -.10; s_.air_damping = 2; md.collision_settings.distance_min = .06; md.collision_settings.collision_quality = 4; md.point_cache.frame_end = 70; sc.frame_end = 70
for f in range(1, 71): sc.frame_set(f)
dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(cloth.evaluated_get(dg)); cloth.modifiers.clear(); cloth.data = me; giant.modifiers.clear(); bpy.data.objects.remove(floor); z = [v.co.z for v in me.vertices]; print("CLOTH z", round(min(z), 2), round(max(z), 2), "verts", len(z))
dm = cloth.modifiers.new("d", "DECIMATE"); dm.ratio = .3; bpy.context.view_layer.objects.active = cloth; cloth.select_set(True); bpy.ops.object.modifier_apply(modifier="d"); cloth.data.polygons.foreach_set("use_smooth", [True]*len(cloth.data.polygons))
b = bmesh.new(); b.from_mesh(cloth.data); bmesh.ops.delete(b, geom=[f for f in b.faces if max(v.co.z for v in f.verts) < -.1], context="FACES"); b.to_mesh(cloth.data); b.free()
tr = lambda o: sum(len(p.vertices)-2 for p in o.data.polygons); J = dict(giant_triangles=tr(giant), cloth_triangles=tr(cloth), height_m=round(max(v.co.z for v in giant.data.vertices), 1), head_low_m=round(min(v[2] for v in PV[HEAD0:]), 1), head_top_m=round(max(v[2] for v in PV[HEAD0:]), 1), shoulders_m=[SL.z, SR.z]); json.dump(J, open(H_+"/stats.json", "w"), indent=1); print("STATS", J)
bpy.ops.object.select_all(action="DESELECT"); giant.select_set(True); cloth.select_set(True); bpy.ops.export_scene.fbx(filepath=H_+"/WarMachine_v02.fbx", use_selection=True, bake_space_transform=True, mesh_smooth_type="FACE"); bpy.ops.wm.save_as_mainfile(filepath=H_+"/WarMachine_v02.blend")
def bank(x, y, a, b, h, k=0):
    n = 22; vs = [(x+u*a, y+v*b, h*(1-min(1, math.hypot(u, v))**2)**2*(1+.25*math.sin(3*u+k)*math.cos(2*v))-.03) for u in [i/n*2-1 for i in range(n+1)] for v in [j/n*2-1 for j in range(n+1)]]; o = obj("bank", vs, [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)], MATS["snow"], True); OBJ.append(o)
for q in ((2.2, -1.4, 2.6, 2.6, .5, 0), (-2.7, 4.2, 2.6, 3.4, .75, 1), (6.0, 4.2, 2.2, 2.0, .5, 2), (-13, 24, 12, 6, 2.2, 3), (16, 20, 13, 6, 1.8, 4), (-9, -2, 6, 3, .8, 5)): bank(*q)
body(-.7, 9.4, .15+math.pi); fire.location = (1.6, 4.4, 1.0); gm = bpy.data.materials.new("ember"); gm.use_nodes = True; q_ = gm.node_tree.nodes["Principled BSDF"]; q_.inputs["Emission Color"].default_value = (1, .25, .04, 1); q_.inputs["Emission Strength"].default_value = 2; fog(gm, q_); emb = obj("ember", [(1.6+.32*math.cos(a), 4.4+.32*math.sin(a), -.03) for a in range(6)]+[(1.62, 4.42, .16)], [(i, (i+1) % 6, 6) for i in range(6)], gm)
S_ = dict(g1_day=((-4.6, 17.5, 1.7), (.7, 2, 5.6), 62, "day"), g2_under=((1.0, 11.6, 1.6), (.4, 0, 6.6), 74, "day"), g3_night=((-7.0, 16.5, 1.7), (.9, 2, 5.3), 62, "night"), g4_side=((15, 7.5, 1.7), (.4, .6, 5.6), 60, "day"), g5_back=((-9, -14, 1.7), (.2, .5, 5.4), 60, "day"))
for n, (a, b_, fv, t) in S_.items(): emb.hide_render = t == "day"; look(a, b_, fv); light(t, 1000); sl.energy = .35 if t == "day" else .05; shoot(f"{OUT_}/{n}.png")
