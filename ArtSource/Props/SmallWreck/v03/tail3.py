# ART-WRECK-S3: look T (the tail) again. ../v02 is kept.
# 1. the hole is no longer over the fire: it is in the slanted side of the roof, its skin peeled up like a lid, so the smoke goes out under the lid and snow does not fall straight in
# 2. the hill is not cut any more: the level hull is LIFTED until its front end lies on the snow; the low end is filled with drift, and a snow ramp goes up to the door
# 3. places for a dead crewman with a pistol, four pieces of wood inside and four at the broken end (the other plan; the main one is two loose by the ashes and eight under the bed)
# Export: blender -b --factory-startup -P tail3.py -- <folder>
import sys, os, math, random; H5 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H5+"/../v02", H5+"/../v01"]; import wreck, tail2 as T2_; from wreck import *; from tail2 import bank2
DOOR_W, MID = 1.3, 2.40; SLOPES = (3, 11, 15, 20)
FINDS = [("CF_Locker_Standing", (.80, 4.98, .05), -.12), ("CF_AmmoCase_Closed", (.98, 4.22, .05), 1.45), ("CF_KitBag", (.82, .78, .47), 1.7), ("CF_Crewman_Slumped", (.92, 3.12, .05), -1.45), ("Pistol", (.10, 2.78, .07), .6)]
WOOD_IN = [((-1.22, 1.05, .10), 1.52), ((-1.09, 1.07, .10), 1.60), ((-1.15, 1.05, .19), 1.55), ((-.92, 1.10, .10), 1.72)]          # the middle of each piece, 1.1 m long, and its turn; 3 m from the fire, so that it does not catch
WOOD_OUT = [(.95, -1.30, .3), (1.25, -1.55, 1.1), (.70, -1.75, -.2), (1.45, -1.15, .7)]                                                # x, y, turn; they lie on the snow
WOOD_LOOSE = [((-.68, 3.02, .10), .35), ((-.45, 2.74, .10), -.25)]                                                                # the main plan (SYS-FINDS-2): these two by the old ashes, and the eight under the bed
WOOD_BED = [(.53+.105*(i % 5)+.05*(i//5), 2.05, .10+.09*(i//5)) for i in range(8)]                                                    # the main plan: eight under the bed, their ends out at the foot, where the fire lights them
def lift(slope): return math.tan(math.radians(slope))*MID+.35                             # so that the hull's bottom at the front end just lies on the hill
def rise(slope): t, L = math.tan(math.radians(slope)), lift(slope); return lambda y: (MID-y)*t-L        # the hill's height along the hull, seen from the hull: his floor is .05
def tail3(slope=0., door=DOOR_W, far=False):
    s, w, pl = Shape(), Shape(), Shape(); a, b = MID-door/2, MID+door/2; ys = [0, .45, a, b, 4.5, 5.4, 7.3, 9.4]; k = [.90, 1, 1, 1, 1, .93, .62, .30]; dz = [0, 0, 0, 0, 0, .06, .30, .62]; gz = rise(slope)
    DOOR = {(2, i) for i in (11, 12, 13, 14, 15)}; TEAR = {(3, 7)}; G = hull(s, ys, k, dz, set() if far else DOOR | TEAR, {}, roll=3, inside=not far)
    if far:                                                         # one skin; the door and the tear are painted dark; no inside
        s2 = Shape()
        for f, u, m in zip(s.F, s.uv, s.mi): s2.face([V(s.v[i]) for i in f], u, m)
        s = s2
        for j, i in DOOR | TEAR: q = [G[0][j][i], G[0][j][(i+1) % 16], G[0][j+1][(i+1) % 16], G[0][j+1][i]]; c = V((0, sum(p.y for p in q)/4, 1.25)); n = (q[1]-q[0]).cross(q[3]-q[0]).normalized(); q = q if n.dot(q[0]-c) > 0 else q[::-1]; n = n if n.dot(q[0]-c) > 0 else -n; s.face([p+n*.02 for p in q], [(0, 0), (.3, 0), (.3, .3), (0, .3)], CL)
        for ring in (G[0][0], G[0][7]): c = sum(ring, V((0, 0, 0)))/16; [s.face(q, [(p.x+2, p.z) for p in q], PL) for i in range(0, 16, 2) for q in ([c, ring[i], ring[(i+2) % 16]], [c, ring[(i+2) % 16], ring[i]])]
    else:
        cap(s, G[0][0]); cap(s, G[1][5]); cap(s, G[0][7]); ribs(s, G, (1, 2, 3, 4), skip={(j, i) for j in (2, 3) for i in (11, 12, 13, 14, 15)}); deck(s, .0, 5.4, 1.50)
    for p, q in ((0, 6), (3, 9), (12, 5), (14, 7)): s.beam(G[0][0][p]+V((0, -.05, 0)), G[0][0][q]+V((0, -.05, 0)), .12, v0=.03)
    sd, fr = [[G[0][j][i] for i in (0, 15, 14, 13, 12, 11)] for j in (2, 3)]
    for q in (sd, fr): [s.beam(c+V((-.03, 0, 0)), d+V((-.03, 0, 0)), .13, v0=.03) for c, d in zip(q, q[1:])]
    s.beam(sd[-1]+V((-.03, 0, 0)), fr[-1]+V((-.03, 0, 0)), .13, v0=.03)
    fin = [V((0, 5.5, 2.55)), V((0, 9.0, 2.35)), V((0, 9.7, 7.6)), V((0, 8.75, 7.75)), V((0, 8.35, 7.35)), V((0, 8.05, 6.2))]; slab(s, fin, .20); li = s.lamp((0, 9.2, 7.6))
    slab(s, [V(p) for p in ((.55, 7.2, 1.95), (3.5, 8.0, 2.05), (3.4, 9.0, 2.05), (.4, 9.1, 2.0))], .13); slab(s, [V(p) for p in ((-.6, 7.3, 1.9), (-3.45, 8.35, -1.55), (-3.25, 9.35, -1.65), (-.4, 9.0, 1.9))], .13)       # the hanging one is long enough for an 11 degree hill
    if not far: bed(s, .82, 1.45)
    a_, b_ = G[0][3][8], G[0][4][8]; o1, o2, u1 = V((.52, 0, .10)), V((.95, 0, -.02)), V((0, .06, 0))                                    # the lid: the skin of the hole, peeled up along its top edge
    for p, q, r1, r2, k_ in ((a_+u1, b_-u1, a_+u1+o1, b_-u1*3+o1, 0), (a_+u1+o1, b_-u1*3+o1, a_+u1*5+o2, b_-u1*4+o2+V((0, 0, .10)), 1)): m_ = [p, q, r2, r1]; uv_ = [(p.y, .5*k_), (q.y, .5*k_), (r2.y, .5*k_+.5), (r1.y, .5*k_+.5)]; s.face(m_, uv_, PL); s.face([v_-V((0, 0, .02)) for v_ in m_][::-1], uv_[::-1], PL)
    way = lambda p: max(.06, min(1, (abs(p.y-MID)-door/2-.05)/.8)) if p.x < 0 else 1.
    bank2(w, 1.9, .1, 7.4, lambda t: 1.0-.35*math.cos(t)+.20*math.sin(2*t), 8, (ys, k, dz, 3), way, gz)
    for i_, v_ in enumerate(w.v):                                     # under the tail the inner rim goes down into the drift, or it stands up as a thin spike
        if v_[1] > 6.2 and abs(v_[0]) < 1.8 and v_[2] > gz(v_[1])+.1: w.v[i_] = V((v_[0], v_[1], gz(v_[1])+.72*(v_[2]-gz(v_[1]))))
    roof(w, G, (1, 2, 3, 4, 5), range(6, 13), .20, 9, holes=TEAR | DOOR)
    g0 = gz(MID); run = max(1.2, -g0/math.tan(math.radians(24))); hw = door/2+.25                                                     # the ramp to the door, 24 degrees; its sides fall off
    X_ = [(-1.70, .03), (-1.95, .02), (-1.95-run*.5, g0*.5+.03), (-1.95-run, g0-.02), (-2.6-run, g0-.25)]
    row_ = [[V((x_, MID+e_*(hw+(.0 if abs(e_) < 1.1 else (z_-g0)*1.0+.15)), (z_ if abs(e_) < 1.1 else gz(MID+e_*hw)-.25))) for e_ in (-1.3, -1, 0, 1, 1.3)] for x_, z_ in X_]
    for p_, q_ in zip(row_, row_[1:]):
        for i in range(4): w.face([p_[i], q_[i], q_[i+1], p_[i+1]], [(0, 0)]*4, SN)
    t = Shape(); slab(t, [V(p) for p in ((-3.0, -.9, .04), (-3.1, .05, .10), (-4.75, .1, .30), (-4.6, -.85, .24))], .07); [s.face([V(t.v[i])+V((0, 0, gz(-.4)-.07)) for i in f], u, m) for f, u, m in zip(t.F, t.uv, t.mi)]          # the door leaf, thrown up the hill
    c = lambda y, x=0: MID+max(-hw+.03, min(hw-.03, (y-2.45)*door)) if x < -2.2 else MID+(y-2.45)*door          # the drift in the door stays on the ramp
    R_ = [[(x, c(y, x), z+(max(-(-1.95-x)*0-(max(0, -1.95-x))*math.tan(math.radians(24)), g0) if x < -1.95 else 0)) for x, y, z in row] for row in ([(-1.35, 1.85, .06), (-1.35, 2.45, .06), (-1.35, 3.05, .06)], [(-1.62, 1.85, 1.02), (-1.60, 2.45, 1.28), (-1.62, 3.05, 1.10)], [(-2.05, 1.8, 1.05), (-2.1, 2.45, 1.32), (-2.05, 3.1, 1.08)], [(-2.75, 1.6, .62), (-2.85, 2.45, .74), (-2.75, 3.3, .60)], [(-4.0, 1.4, -.08), (-4.2, 2.45, -.08), (-4.0, 3.5, -.08)])]
    for e, g in zip(R_, R_[1:]):
        for i in range(2): pl.face([V(e[i]), V(e[i+1]), V(g[i+1]), V(g[i])], [(0, 0)]*4, SN)
    for i in (0, 2): e = [V(x[i]) for x in R_]; g = [V((p.x, p.y, min(p.z, gz(p.y))-.1)) for p in e]; [pl.face(([g[j], e[j], e[j+1], g[j+1]] if i else [g[j], g[j+1], e[j+1], e[j]]), [(0, 0)]*4, SN) for j in range(4)]
    return s, w, pl, li, dict(look="T", ramp=(run, -g0), floor=(-1.30, 1.30, .35, 5.2), bed=(.82, 1.45), fire=(-.30, 4.05), man=(.45, 3.15), G=G, gone=DOOR | TEAR, ys=ys)
def make3(mats, link, slope=0., door=DOOR_W, far=False, name="Small_Wreck_T3"):
    s, w, pl, li, f = tail3(slope, door, far); T = [obj(s, name+("_Far" if far else ""), mats, link), smooth(obj(w, f"{name}_Snow{slope:g}{'_Far' if far else ''}", mats, link)), smooth(obj(pl, f"{name}_DoorSnow{slope:g}", mats, link))]; return T, li, f
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow")]; Lk = bpy.context.scene.collection.objects.link; n = "Small_Wreck_T3"; from mathutils.bvhtree import BVHTree
    def col(q, nm): me = bpy.data.meshes.new("COL"); me.from_pydata(q.v, [], q.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); return c
    def pt(t, p, r_=0, tilt=0): e = bpy.data.objects.new(t, None); e.location = p; e.rotation_euler = (0, tilt, r_); Lk(e); return e
    def out(T, f):
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]; bpy.context.view_layer.objects.active = T[0]; bpy.context.view_layer.update()
        for o in T:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("WRECK", f, o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{f}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    T, li, f = make3(ms, Lk, 3); E = [col(tail3(3)[0], n), pt("LIGHT_"+n, li), pt("FIRE_"+n, (*f["fire"], .05)), pt("BED_"+n, (*f["bed"], .47)), pt("SMOKE_"+n, (1.35, 3.78, 2.60))]+[pt("PLACE_"+a, p, r_) for a, p, r_ in FINDS]+[pt(f"PLACE_Wood_Loose_{i+1}", p, r_) for i, (p, r_) in enumerate(WOOD_LOOSE)]+[pt(f"PLACE_WoodOther_In_{i+1}", p, r_) for i, (p, r_) in enumerate(WOOD_IN)]+[pt(f"PLACE_Wood_UnderBed_{i+1}", p, math.pi/2) for i, p in enumerate(WOOD_BED)]
    out([T[0]]+E, n); [bpy.data.objects.remove(o) for o in T[1:]]
    for sl in SLOPES:
        w = tail3(sl)[1]; X = make3(ms, Lk, sl)[0][1:]; t = BVHTree.FromPolygons(w.v, w.F); nm = f"{n}_Snow_{sl}deg"; gz = rise(sl)
        out(X+[col(w, nm), pt("GROUND_"+nm, (0, 0, gz(0)))]+[pt(f"PLACE_WoodOther_Out_{i+1}_{sl}deg", (x, y, max((t.ray_cast(V((x, y, 6)), V((0, 0, -1)))[0] or V((0, 0, -9))).z, gz(y))+.04), a) for i, (x, y, a) in enumerate(WOOD_OUT)], nm)
    out(make3(ms, Lk, 3, far=True)[0][:1], n+"_Far")
