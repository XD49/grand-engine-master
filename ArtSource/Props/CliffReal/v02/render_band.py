# blender -b --factory-startup -P render_band.py -- <out> <picture ...>      ART-CLIFF-REAL-2 stills: the lumps on a real piece of the game's land (seed 2). Blender, not the game
import sys, os, math, json; HBAND = os.path.dirname(os.path.abspath(__file__)); ABAND = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HBAND, HBAND+"/../v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[ABAND[0], "none"]
from render_crag import *
LD = HBAND+"/../../../../reports/level/ld-cliff-patch-1/"; J = json.load(open(LD+"patch.json")); PH = np.load(LD+"patch_height.npy")+np.load(HBAND+"/heap.npy"); WH = np.load(LD+"wide_height.npy"); BAND = json.load(open(HBAND+"/band.json"))
WO = [J["wide"]["low_corner_from_crash_xz"][i]-J["patch"]["low_corner_from_crash_xz"][i] for i in (0, 1)]
def gh(x, y):
    """the height of the land, metres; the crash lies at 13.94"""
    a, u, v = (PH, x/.5, y/.5) if 0 <= x <= 399 and 0 <= y <= 399 else (WH, (x-WO[0])/2, (y-WO[1])/2); i, j = int(v), int(u); i, j = min(max(i, 0), a.shape[0]-2), min(max(j, 0), a.shape[1]-2); p, q = u-j, v-i; return float((a[i, j]*(1-p)+a[i, j+1]*p)*(1-q)+(a[i+1, j]*(1-p)+a[i+1, j+1]*p)*q)
def grid(a, s, ox, oy, name, mat, hole=0):
    n = a.shape[0]; j, i = np.mgrid[0:n, 0:n]; co = np.stack([ox+i*s, oy+j*s, a], -1).reshape(-1, 3).astype("f4"); k = (j[:-1, :-1]*n+i[:-1, :-1]).ravel(); f = np.stack([k, k+1, k+n+1, k+n], -1)
    if hole: x, y = co[k, 0], co[k, 1]; f = f[~((x >= 0) & (x < hole) & (y >= 0) & (y < hole))]
    m = bpy.data.meshes.new(name); m.vertices.add(n*n); m.vertices.foreach_set("co", co.ravel()); m.loops.add(f.size); m.loops.foreach_set("vertex_index", f.ravel().astype("i4")); m.polygons.add(len(f)); m.polygons.foreach_set("loop_start", np.arange(0, f.size, 4, dtype="i4")); m.update(calc_edges=True); m.shade_smooth(); m.materials.append(mat); return bpy.data.objects.new(name, m)
with bpy.data.libraries.load(HBAND+"/Lumps_v02.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Rock_")]
LP = {o.name: o for o in b.objects}
def world_rock():
    """the rock picture is laid on by the place in the world, not by the lump, so two of the same lump do not carry the same stains"""
    m = RM.copy(); t = m.node_tree; tc = next(n for n in t.nodes if n.type == "TEX_COORD"); g = t.nodes.new("ShaderNodeNewGeometry")
    for l in list(t.links):
        if l.from_node == tc: s = l.to_socket; t.links.remove(l); t.links.new(g.outputs["Position"], s)
    # snow blown onto the faces: more of it than on the single crag, and more on one stretch of the hill than on the next
    mr = next(n for n in t.nodes if n.type == "MAP_RANGE"); mr.inputs[1].default_value, mr.inputs[2].default_value = .93, 1.15; big = t.nodes.new("ShaderNodeTexNoise"); big.inputs["Scale"].default_value = .045; big.inputs["Detail"].default_value = 3; t.links.new(g.outputs["Position"], big.inputs["Vector"]); ad = t.nodes.new("ShaderNodeMath"); ad.operation = "MULTIPLY_ADD"; ad.inputs[1].default_value = 1.3; ad.inputs[2].default_value = -.48; t.links.new(big.outputs[0], ad.inputs[0]); a2 = t.nodes.new("ShaderNodeMath"); src = mr.inputs[0].links[0].from_socket; t.links.new(src, a2.inputs[0]); t.links.new(ad.outputs[0], a2.inputs[1]); t.links.new(a2.outputs[0], mr.inputs[0])
    LK.append(m); return m
WR = world_rock()
for n, o in LP.items():
    o.data.materials.clear()
    if "_Snow" in n: o.data.materials.append(MATS["snow"]); [p.__setattr__("use_smooth", True) for p in o.data.polygons]
    else: dark(o); o.data.materials.append(WR)
def lay(far=0., eye=None, only=None, kit='_Far'):
    """far: past so many metres from the eye the far lump stands"""
    n = [0, 0, 0]
    for o in BAND:
        if only and not only(o): continue
        e = kit if eye is not None and math.dist(eye, (o["x"], o["y"], o["z"])) > far else ""; M = Matrix.Translation((o["x"], o["y"], o["z"])) @ Matrix.Rotation(o["turn"], 4, "Z") @ Matrix.Scale(o["size"], 4); n[2] += 1
        for q in ("Rock_"+o["lump"]+e, "Rock_"+o["lump"]+"_Snow"+e): add(LP[q].copy(), M); n[bool(e)] += len(LP[q].data.polygons)
    print("LAID", n[2], "lumps, near triangles", n[0], "far", n[1])
GR = [grid(PH, .5, 0, 0, "Patch", MATS["snow"]), grid(WH, 2., *WO, "Wide", MATS["snow"], 400)]
def stand(rock=True): clear(); [add(g.copy(), Matrix()) for g in GR]; rock and lay()
def air3(k): air2(k); [setattr(q, "default_value", -3.94) for q in FOOT]          # the game's fog counts height from its own zero: the crash at 13.94 is 10 m in the older pictures
def shot(n, e, t, f, kind, me=None, lift=1.7):
    e, t = V(e), V(t)
    if len(e) == 3 and lift: e.z = gh(e.x, e.y)+lift
    if me: man(*me[:2], me[2], me[3] if len(me) > 3 else gh(*me[:2]))
    air3(kind); aim(e, t, f); cam.data.clip_end = 4000; shoot(f"{OUT}/{n}.png")
FN = json.load(open(HBAND+"/finds.json")) if os.path.exists(HBAND+"/finds.json") else []
def over(x, y):
    bpy.context.view_layer.update(); h = sc.ray_cast(bpy.context.evaluated_depsgraph_get(), V((x, y, 400)), V((0, 0, -1))); return h[1].z
def seat(a, b, g, pick=0):
    """a place in the open air from which both the find and the man are seen"""
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); best = []
    for l in (6, 8, 10):
        for t in range(-75, 76, 15):
            for h in (1.5, 3, 4.5, 6):
                c = Matrix.Rotation(math.radians(t), 3, "Z") @ g; e = a+c*l+V((0, 0, h)); bad = False
                for q in (a, b):
                    w = e-q; hit = sc.ray_cast(dg, q+w.normalized()*.55, w.normalized(), distance=w.length); bad |= hit[0]
                if bad: continue
                gap = min([(lambda q: (q[1]-e).length if q[0] else 9.)(sc.ray_cast(dg, e, V((math.cos(i*.9)*math.cos(j), math.sin(i*.9)*math.cos(j), math.sin(j))), distance=9.)) for i in range(7) for j in (-1, 0, 1)]); v = min(gap, 3)-abs(t)/90-abs(h-3)/6
                best.append((v, tuple(e), t))
    best.sort(reverse=True); L = []
    for q in best:                                                       # seats that differ
        if all(abs(q[2]-o[2]) >= 30 for o in L): L.append(q)
    print("SEAT", len(best), L[:3]); return V(L[min(pick, len(L)-1)][1]) if L else a+g*9+V((0, 0, 5))
def tint(n):
    """the same lump painted orange everywhere, to show the repeat"""
    m = WR.copy(); b = m.node_tree.nodes["Principled BSDF"]; l = b.inputs["Base Color"].links[0]; q = m.node_tree.nodes.new("ShaderNodeMix"); q.data_type = "RGBA"; q.blend_type = "MULTIPLY"; q.inputs[0].default_value = 1; m.node_tree.links.new(l.from_socket, q.inputs[6]); q.inputs[7].default_value = (6., 2.2, .5, 1); m.node_tree.links.new(q.outputs[2], b.inputs["Base Color"]); LK.append(m)
    for o in OBJ:
        if o.type == "MESH" and o.data == LP["Rock_"+n].data: o.data = o.data.copy(); o.data.materials.clear(); o.data.materials.append(m)
VIEW = dict(valley300=((12, 262, 0), (285, 105, 108), 60, (24, 250, .6)), far300=((150, 340, 0), (240, 100, 105), 60, (158, 322, .4)), far150=((215, 235, 0), (225, 100, 108), 70, (212, 222, .4)), near50=((228, 165, 0), (240, 110, 105), 72, (231, 154, .4)), above=((150, 260, 210), (225, 95, 105), 60, None), side=((300, 190, 0), (215, 95, 108), 70, (296, 181, .4)))
if __name__ == "__main__":
    R(1600, 900)
    for k in ABAND[1:]:
        q = k.replace("_clear", ""); d = "clear" if "clear" in k else "game"
        if q in VIEW: stand(); e, t, f, m = VIEW[q]; shot(k, e, t, f, d, m, 0 if q == "above" else 1.7)
        if q == "bare": clear(); add(grid(np.load(LD+"patch_height.npy"), .5, 0, 0, "Today", MATS["snow"]), Matrix()); add(GR[1].copy(), Matrix()); e, t, f, m = VIEW["far300"]; shot(k, e, t, f, "clear", m)
        if q.startswith("same"): stand(); tint(q[4:]); e, t, f, m = VIEW["far150"]; shot(k, e, t, f, "clear", m)
        if q == "top":
            stand(); z = max((over(x, y), x, y) for x in range(228, 250) for y in range(66, 80)); x, y = z[1], z[2]; shot(k, (x-1.2, y-5.5, z[0]+2.6), (x+7, y+40, z[0]-30), 74, d, (x, y, 2.9, z[0]), 0); print("TOP", z)
        if q.startswith(("find", "way")):
            F = next(f for f in FN if f["find"] == int(q[-1])); stand(); a = V(F["at"]); g = V((gh(a.x-3, a.y)-gh(a.x+3, a.y), gh(a.x, a.y-3)-gh(a.x, a.y+3), 0)).normalized(); s_ = V((-g.y, g.x, 0)); w = [V(p) for p in F["way"]]; L_ = [V((a.x+i*.3, a.y+j*.3, over(a.x+i*.3, a.y+j*.3))) for i in range(-6, 7) for j in range(-6, 7) if 3 < math.hypot(i, j) < 6.5]; b = min(L_, key=lambda p: abs(p.z-a.z)); print('MAN', a[:], b[:]); man(b.x, b.y, .8, b.z)
            if q[0] == "w":
                m = glow((1, .35, .02))
                for u, v in zip(w, w[1:]):
                    n = max(1, round((v-u).length/.5))
                    for i in range(n): c = u.lerp(v, i/n); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=.16, location=(c.x+g.x*.4, c.y+g.y*.4, c.z+.3)); o = bpy.context.object; o.data.materials.append(m); OBJ.append(o)
                c = (w[0]+a)/2; e = c+g*34+s_*8+V((0, 0, 4))
                shot(k, e, c, 60, d, None, 0)
            else:
                e = seat(a+V((0, 0, .5)), b+V((0, 0, 1.)), g, int(os.environ.get('PICK', 0))); 
                dg = bpy.context.evaluated_depsgraph_get(); sees = lambda p: not sc.ray_cast(dg, p+V((0, 0, .3)), (e-p).normalized(), distance=(e-p).length-.1)[0]
                C = [p for p in L_ if abs(p.z-a.z) < .4 and (p-b).length > .8 and sees(p)]; c = min(C, key=lambda p: (p-e).length) if C else a; c = c.lerp(b, .3); print("CASE", c[:], len(C)); add(SRC["CF_AmmoCase_Closed"].copy(), Matrix.Translation((c.x, c.y, over(c.x, c.y)-.02)) @ Matrix.Rotation(.5, 4, "Z"))
                shot(k, e, (a+b)/2+V((0, 0, .5)), 58, d, None, 0)
        if q == "lod":
            for n in ("far300", "far150", "near50"):
                e, t, f, m = VIEW[n]; E = (e[0], e[1], gh(*e[:2])+1.7)
                for a in ("game", "clear"):
                    for far, kit in ((1e9, '_Far'), (60, '_Mid'), (100, '_Mid'), (150, '_Mid'), (150, '_Far'), (220, '_Far')): clear(); [add(g.copy(), Matrix()) for g in GR]; lay(far, E, kit=kit); shot("l_%d%s" % ((far, kit) if far < 1e9 else (0, '')), e, t, f, a)
                    print("LOD", n, a, {q: ["%.1f" % c for c in change(f"{OUT}/l_0.png", f"{OUT}/l_{q}.png")] for q in ("60_Mid", "100_Mid", "150_Mid", "150_Far", "220_Far")})
