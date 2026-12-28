# ART-WRECK-S2: look T (the tail) again: a wider door for the game's real body, snow that fits a slope, a far version, and places for what he finds inside. ../v01 is kept.
# The rule for a slope: the broken front end points UP the hill, the door is at the side, so the ground at the door is level with his feet whatever the slope. The hull itself is level.
# Export: blender -b --factory-startup -P tail2.py -- <folder>
import sys, os, math, random; H2 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H2+"/../v01"]; import wreck; from wreck import *
DOOR_W, MID = 1.3, 2.40                                              # the hole in the skin; the frame takes 13 cm of it
FINDS = [("CF_Locker_Standing", (.95, 5.02, .05), 0.), ("CF_AmmoCase_Closed", (.98, 2.88, .05), 1.45), ("CF_KitBag", (.82, .78, .47), 1.7)]
def rise(slope): t = math.tan(math.radians(slope)); return lambda y: (MID-y)*t      # the hill's height along the hull, 0 at the door
def bank2(s, x, y0, y1, h, seed, hu, way, gz):
    """v01's bank on a slope: against the skin the snow is as high as before over the hill, and never lower than just under the floor; its foot runs out until it meets the hill"""
    r = random.Random(seed); n = 56; hy = (y1-y0)/2; cy = (y0+y1)/2; P = []
    for k, (d, f) in enumerate(((-.28, 1.), (.35, .82), (1.1, .42), (2.6, 0.))):
        row = []
        for i in range(n):
            a = 2*math.pi*i/n; u = V((math.cos(a), math.sin(a), 0)); t = min(x/max(abs(u.x), 1e-6), hy/max(abs(u.y), 1e-6)); p = V((0, cy, 0))+u*t; X, Y = abs(abs(p.x)-x) < .02, abs(abs(p.y-cy)-hy) < .02
            q = V((max(-1, min(1, p.x/x*1.02)), max(-1, min(1, (p.y-cy)/hy*1.02)), 0)); nrm = u if abs(abs(p.x)-x) < .3 and abs(abs(p.y-cy)-hy) < .3 else V((q.x if X else 0, q.y if Y else 0, 0)).normalized()
            low = max(0, -gz(p.y)-.25); p = p+nrm*(d+low*max(0, d)*.55)*(1+r.uniform(-.1, .1)*(k > 0)); g = way(p); H = max(h(a)*g, low*.80*g)*(1+r.uniform(-.10, .10)); z = gz(p.y)+(H*f if f else -.15); z = z if not f else max(z, gz(p.y)-.10)
            if k == 0: a_, b_ = hx(z, p.y, *hu); p = V((math.copysign(a_-.015, p.x) if abs(abs(p.x)-(x-.28)) < .06 else max(-a_+.015, min(a_-.015, p.x))+b_, p.y, 0)); p.y = -.03 if Y and p.y < cy else p.y                # it ends on the front bulkhead, not behind it
            row.append(V((p.x, p.y, z)))
        P.append(row)
    for k in range(3):
        for i in range(n): j = (i+1) % n; s.face([P[k][i], P[k+1][i], P[k+1][j], P[k][j]], [(0, 0)]*4, SN)
def tail2(slope=0., door=DOOR_W, far=False):
    s, w, pl = Shape(), Shape(), Shape(); a, b = MID-door/2, MID+door/2; ys = [0, .45, a, b, 4.5, 5.4, 7.3, 9.4]; k = [.90, 1, 1, 1, 1, .93, .62, .30]; dz = [0, 0, 0, 0, 0, .06, .30, .62]; gz = rise(slope)
    DOOR = {(2, i) for i in (11, 12, 13, 14, 15)}; TEAR = {(3, 9), (3, 8)}; G = hull(s, ys, k, dz, set() if far else DOOR | TEAR, {}, roll=3, inside=not far)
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
    way = lambda p: max(.06, min(1, (abs(p.y-MID)-door/2-.05)/.8)) if p.x < 0 else 1.
    bank2(w, 1.9, .1, 7.4, lambda t: 1.0-.35*math.cos(t)+.20*math.sin(2*t), 8, (ys, k, dz, 3), way, gz); roof(w, G, (1, 2, 3, 4, 5), range(6, 13), .20, 9, holes=TEAR | DOOR)
    t = Shape(); slab(t, [V(p) for p in ((-3.0, -.9, .04), (-3.1, .05, .10), (-4.75, .1, .30), (-4.6, -.85, .24))], .07); [s.face([V(t.v[i])+V((0, 0, gz(-.4)-.07)) for i in f], u, m) for f, u, m in zip(t.F, t.uv, t.mi)]          # the door leaf, thrown up the hill
    c = lambda y: MID+(y-2.45)*door/1.0
    R_ = [[(x, c(y), z+(gz(c(y)) if x < -2 else 0)) for x, y, z in row] for row in ([(-1.35, 1.85, .06), (-1.35, 2.45, .06), (-1.35, 3.05, .06)], [(-1.62, 1.85, 1.02), (-1.60, 2.45, 1.28), (-1.62, 3.05, 1.10)], [(-2.05, 1.8, 1.05), (-2.1, 2.45, 1.32), (-2.05, 3.1, 1.08)], [(-2.75, 1.6, .62), (-2.85, 2.45, .74), (-2.75, 3.3, .60)], [(-4.0, 1.4, -.08), (-4.2, 2.45, -.08), (-4.0, 3.5, -.08)])]
    for e, g in zip(R_, R_[1:]):
        for i in range(2): pl.face([V(e[i]), V(e[i+1]), V(g[i+1]), V(g[i])], [(0, 0)]*4, SN)
    for i in (0, 2): e = [V(x[i]) for x in R_]; g = [V((p.x, p.y, min(p.z, gz(p.y))-.1)) for p in e]; [pl.face(([g[j], e[j], e[j+1], g[j+1]] if i else [g[j], g[j+1], e[j+1], e[j]]), [(0, 0)]*4, SN) for j in range(4)]
    return s, w, pl, li, dict(look="T", floor=(-1.30, 1.30, .35, 5.2), bed=(.82, 1.45), fire=(-.30, 4.05), man=(.45, 3.15), G=G, gone=DOOR | TEAR, ys=ys)
def make2(mats, link, slope=0., door=DOOR_W, far=False, name="Small_Wreck_T2"):
    s, w, pl, li, f = tail2(slope, door, far); T = [obj(s, name+("_Far" if far else ""), mats, link), smooth(obj(w, f"{name}_Snow{slope:g}{'_Far' if far else ''}", mats, link)), smooth(obj(pl, f"{name}_DoorSnow{slope:g}", mats, link))]; return T, li, f
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow")]; Lk = bpy.context.scene.collection.objects.link; n = "Small_Wreck_T2"
    def out(T, f):
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]; bpy.context.view_layer.objects.active = T[0]; bpy.context.view_layer.update()
        for o in T:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("WRECK", f, o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{f}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    T, li, f = make2(ms, Lk, 3); s = tail2(3)[0]; me = bpy.data.meshes.new("COL"); me.from_pydata(s.v, [], s.F); c = bpy.data.objects.new("COL_"+n, me); Lk(c); E = [c]
    for t, p, r_ in [("LIGHT_"+n, li, 0), ("FIRE_"+n, (*f["fire"], .05), 0), ("BED_"+n, (*f["bed"], .47), 0)]+[("PLACE_"+a, p, r_) for a, p, r_ in FINDS]: e = bpy.data.objects.new(t, None); e.location = p; e.rotation_euler.z = r_; Lk(e); E.append(e)
    out([T[0]]+E, n); out(T[1:], n+"_Snow_3deg"); out(make2(ms, Lk, 11)[0][1:], n+"_Snow_11deg"); out(make2(ms, Lk, 3, far=True)[0][:1], n+"_Far")
