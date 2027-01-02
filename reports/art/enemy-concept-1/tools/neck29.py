"""SHEPHERD-29: the work light on a jointed NECK rooted on the body (no lock). Geometry and poses for stills and checks only (no FBX, no clip).
  POSE=watch|high|down3|left|right|behind|back|walk [FRAME=790] [CONE=1] [TARGET=x,y,z] blender -b <v13c play.blend> -P neck29.py -- <out.blend>
  CHECK=1 [ONLY=pose,pose] blender -b <v13c play.blend> -P neck29.py -- <out.json>      every pose against every other part, frames 571..1200; the walk hang 402..620
Director, 2 Jan: "I want the joint arm to be longer. And when it is in raise position it is not lock. But it function as a robotic neck. Where it turns realistically. Like a creature neck and the lamp is the head and the eye. I also want same as watcher / searcher light cone effect too."
Chain: Neck_Root (turret on the body frame at the right shoulder, turns about the body's up) > Neck_1 > Neck_2 (new booms, 1.3 m each, local +Z along the boom, bend about local X at the base)
 > Neck_3 (the old lamp frame 'Censer', 1.1 m, local -Z along it) > Lamp_Yoke (pans about local Z) > Lamp_Head (tilts about local X) > Lamp_Lens, Lamp_Cone.
The hook bar at the elbow is taken off the upper arm: the neck carries the lamp by itself. Walk: the two booms hold a fixed arch to where the hook was, the last joint is limp, the frame hangs and swings as v13c.
Poses are given as (azimuth, elevation) of each of the three links in world space; 0 azimuth = forward (-Y), + = the machine's left; the head then aims at TARGET by pan and tilt."""
import bpy, sys, os, json, math, bmesh
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
out = sys.argv[sys.argv.index('--') + 1]; E = os.environ.get; POSE = E('POSE', 'watch'); FRAME = int(E('FRAME', '790')); CONE = E('CONE'); CHECK = E('CHECK')
sc = bpy.context.scene; O = bpy.data.objects; VL = bpy.context.view_layer; C = O['Censer']; HD = O['Lamp_Head']; LN = O['Lamp_Lens']; UA = O['UpperArm']; BD = O['Body']; MAT = bpy.data.materials['M_Crane_Frame']
L = 1.3; PIV = 0.70; ZS = -1.1; ROOT_W = Vector((-0.5, -0.55, 3.60)); CONE_LEN = 14.0; CONE_HALF = 12.0          # root: world place at frame 790, on the cage behind the hood's back edge, inside of the arm drive; above the back plate and the flank plate; a fixed foot (Neck_Mount) reaches the cage's top rail, a post lifts the first joint 0.7 m above it
POSES = dict(watch=([(0, 95), (0, 60), (0, -55)], (0, -11, 1.6)), high=([(0, 90), (0, 85), (0, -25)], (0, -25, 1.6)), down3=([(0, 30), (0, -35), (0, -75)], (0, -4.8, 1.5)),
             left=([(30, 95), (65, 60), (85, -55)], (9, -1, 1.6)), right=([(0, 95), (0, 60), (0, -55)], (-9, -1, 1.6)), behind=([(150, 95), (165, 60), (175, -55)], (1.5, 9, 1.6)), back=([(0, 130), (0, 70), (0, -50)], (0, -11, 1.6)), walk=(None, None))
def dvec(az, el): a, e = math.radians(az), math.radians(el); return Vector((math.sin(a) * math.cos(e), -math.cos(a) * math.cos(e), math.sin(e)))
def frame_of(x, z, o):          # a matrix with the given Z, X as near the given x as it can be, at o
    z = z.normalized(); x = (x - z * x.dot(z)).normalized(); y = z.cross(x); m = Matrix((x, y, z)).transposed().to_4x4(); m.translation = o; return m
def new_obj(name, parent, bm):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(MAT); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.parent = parent; o.matrix_parent_inverse = Matrix(); return o
def box(bm, lo, hi):
    vs = [bm.verts.new((x, y, z)) for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]
    for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in q])
def drum(bm, axis, r, a, b, n=8, c=(0, 0, 0)):          # a cylinder along axis 0 (x) or 2 (z), from a to b
    ring = lambda t: [bm.verts.new(((t, r * math.cos(k * 2 * math.pi / n) + c[1], r * math.sin(k * 2 * math.pi / n) + c[2]) if axis == 0 else (r * math.cos(k * 2 * math.pi / n), r * math.sin(k * 2 * math.pi / n), t))) for k in range(n)]
    A, B = ring(a), ring(b); bm.faces.new(A); bm.faces.new(B)
    for k in range(n): bm.faces.new([A[k], A[(k + 1) % n], B[(k + 1) % n], B[k]])
def ntris(o): o.data.calc_loop_triangles(); return len(o.data.loop_triangles)
# ---------------- what the approved walk does: the old frame's place and the head's tilt on every frame (read before anything is changed)
CW, HDX = {}, {}
for f in range(402, 1201): sc.frame_set(f); VL.update(); CW[f] = C.matrix_world.copy(); HDX[f] = HD.rotation_euler.x
sc.frame_set(790); VL.update(); ROOT_L = BD.matrix_world.inverted() @ ROOT_W; TRI0 = ntris(UA) + ntris(C)
# ---------------- the yoke comes off the frame (as SHEPHERD-28): Lamp_Yoke pans about the frame's axis, the head tilts in it
sc.frame_set(0); VL.update()
bm = bmesh.new(); bm.from_mesh(C.data); low = [f for f in bm.faces if all(v.co.z < ZS for v in f.verts)]; by = bmesh.new(); vm = {}
for f in low: by.faces.new([vm.setdefault(v.index, by.verts.new((v.co.x, v.co.y, v.co.z - ZS))) for v in f.verts])
box(by, (-0.07, -0.07, -0.12), (0.07, 0.07, 0.02)); bmesh.ops.delete(bm, geom=low, context='FACES'); bm.to_mesh(C.data); bm.free()
hw = HD.matrix_world.copy(); cw0 = C.matrix_world.copy(); YK = new_obj('Lamp_Yoke', C, by); YK.matrix_world = cw0 @ Matrix.Translation((0, 0, ZS)); VL.update()
HD.animation_data_clear(); C.animation_data_clear(); HD.parent = YK; HD.matrix_parent_inverse = Matrix(); HD.matrix_world = hw; VL.update(); HLOC = HD.location.copy(); HD.rotation_euler = (0, 0, 0); VL.update(); LENS_REL = HD.matrix_world.inverted() @ LN.matrix_world
# ---------------- the hook bar leaves the upper arm (every separate piece that reaches inward past x = -0.75)
bm = bmesh.new(); bm.from_mesh(UA.data); bm.verts.ensure_lookup_table(); seen = set(); kill = []
for v in bm.verts:
    if v.index in seen: continue
    st = [v]; grp = []; seen.add(v.index)
    while st:
        a = st.pop(); grp.append(a)
        for e in a.link_edges:
            b = e.other_vert(a)
            if b.index not in seen: seen.add(b.index); st.append(b)
    if max((UA.matrix_world @ x.co).x for x in grp) > -0.75: kill += grp
bmesh.ops.delete(bm, geom=kill, context='VERTS'); bm.to_mesh(UA.data); bm.free()
# ---------------- new parts: the turret and two booms
bt = bmesh.new(); drum(bt, 2, 0.07, 0.06, PIV - 0.30); box(bt, (-0.10, -0.10, PIV - 0.30), (0.10, 0.10, PIV - 0.12)); RT = new_obj('Neck_Root', BD, bt)          # the post that turns, and the saddle the first knuckle sits on
bf = bmesh.new(); box(bf, (-0.09, -0.08, 0.0), (0.16, 0.08, 0.12)); MT = new_obj('Neck_Mount', BD, bf); sc.frame_set(790); VL.update(); MT.matrix_world = BD.matrix_world @ Matrix.Translation(ROOT_L); VL.update()          # the fixed foot on the cage rail
def boom():
    b = bmesh.new(); drum(b, 0, 0.13, -0.105, 0.105); box(b, (-0.07, -0.09, 0.0), (0.07, 0.09, L - 0.16)); box(b, (-0.10, -0.12, 0.30), (0.10, 0.12, 0.42))          # knuckle, boom, the collar it twists in
    box(b, (-0.155, -0.10, L - 0.22), (-0.112, 0.10, L + 0.13)); box(b, (0.112, -0.10, L - 0.22), (0.155, 0.10, L + 0.13)); box(b, (-0.155, -0.10, L - 0.26), (0.155, 0.10, L - 0.16)); return b
N1 = new_obj('Neck_1', RT, boom()); N2 = new_obj('Neck_2', N1, boom()); C.name = 'Neck_3'; cw = C.matrix_world.copy(); C.parent = N2; C.matrix_parent_inverse = Matrix(); C.matrix_world = cw
mc = bpy.data.materials.new('M_Lamp_Cone'); mc.use_nodes = True; nt = mc.node_tree; nt.nodes.clear(); o_ = nt.nodes.new('ShaderNodeOutputMaterial'); mx = nt.nodes.new('ShaderNodeMixShader'); tr = nt.nodes.new('ShaderNodeBsdfTransparent'); em = nt.nodes.new('ShaderNodeEmission')
em.inputs[0].default_value = (1.0, 0.72, 0.25, 1); em.inputs[1].default_value = 1.6; mx.inputs[0].default_value = 0.22; nt.links.new(tr.outputs[0], mx.inputs[1]); nt.links.new(em.outputs[0], mx.inputs[2]); nt.links.new(mx.outputs[0], o_.inputs['Surface'])
try: mc.surface_render_method = 'BLENDED'
except Exception: mc.blend_method = 'BLEND'
CN = None
if CONE:
    bc = bmesh.new(); r0 = 0.24; r1 = r0 + CONE_LEN * math.tan(math.radians(CONE_HALF)); n = 20; A = [bc.verts.new((r0 * math.cos(k * 2 * math.pi / n), -0.1, r0 * math.sin(k * 2 * math.pi / n))) for k in range(n)]; B = [bc.verts.new((r1 * math.cos(k * 2 * math.pi / n), -CONE_LEN, r1 * math.sin(k * 2 * math.pi / n))) for k in range(n)]
    for k in range(n): bc.faces.new([A[k], A[(k + 1) % n], B[(k + 1) % n], B[k]])
    CN = new_obj('Lamp_Cone', HD, bc); CN.data.materials.clear(); CN.data.materials.append(mc); CN.visible_shadow = False
    sc.frame_set(0); VL.update(); CN.location = HD.matrix_world.inverted() @ (sum((LN.matrix_world @ Vector(c) for c in LN.bound_box), Vector()) / 8)
NECK = [RT, N1, N2, C, YK, HD, LN]
# ---------------- the pose: where every part of the neck is, by arithmetic (Bm = the body's matrix on that frame)
def solve(Bm, pose, f, target=None, dirs=None):
    R3 = Bm.to_3x3(); bz = (R3 @ Vector((0, 0, 1))).normalized(); Rw = Bm @ ROOT_L; P0 = Rw + bz * PIV; walk = pose == 'walk'
    if walk:
        hook = CW[f].translation; D = hook - P0; dist = D.length; Dh = D / dist; a = math.acos(min(1.0, dist / (2 * L))); up = (Vector((0, 0, 1)) - Dh * Dh.z).normalized(); d = [Dh * math.cos(a) + up * math.sin(a), Dh * math.cos(a) - up * math.sin(a), -(CW[f].to_3x3() @ Vector((0, 0, 1))).normalized()]
    else: d = [dvec(*x) for x in (dirs or POSES[pose][0])]; target = Vector(target or POSES[pose][1])
    hd = d[0] + d[1] + d[2]; hd = (hd - bz * hd.dot(bz)).normalized(); tx = bz.cross(hd).normalized(); m = {}
    m['Neck_Root'] = frame_of(tx, bz, Rw); h = tx; p = P0; prev = bz; bends = []
    for i, nm in enumerate(('Neck_1', 'Neck_2', 'Neck_3')):
        cr = prev.cross(d[i])
        if i and cr.length > 0.05: h2 = cr.normalized(); h = h2 if h2.dot(h) >= 0 else -h2
        bends.append(math.degrees(prev.angle(d[i])) * (1 if cr.dot(h) >= 0 else -1))
        m[nm] = CW[f].copy() if (walk and i == 2) else frame_of(h, d[i] if i < 2 else -d[i], p); p = p + d[i] * L; prev = d[i]
    Cm = m['Neck_3']
    if walk: pan = 0.0; tilt = HDX[f]
    else: pin = Cm @ Vector((0, 0, ZS + HLOC.z)); tc = (Cm.to_3x3().inverted() @ (target - pin)).normalized(); pan = math.atan2(tc.x, -tc.y); tilt = -math.asin(max(-1, min(1, tc.z)))
    m['Lamp_Yoke'] = Cm @ Matrix.Translation((0, 0, ZS)) @ Matrix.Rotation(pan, 4, 'Z'); m['Lamp_Head'] = m['Lamp_Yoke'] @ Matrix.Translation(HLOC) @ Matrix.Rotation(tilt, 4, 'X'); m['Lamp_Lens'] = m['Lamp_Head'] @ LENS_REL
    info = dict(root=[round(x, 2) for x in Rw], pivot=[round(x, 2) for x in P0], bend=[round(x, 1) for x in bends], pan=round(math.degrees(pan), 1), tilt=round(math.degrees(tilt), 1), head_pin=[round(x, 2) for x in m['Lamp_Head'].translation], lens=[round(x, 2) for x in m['Lamp_Lens'].translation])
    return m, info
def apply(m):
    for o in NECK: o.matrix_world = m[o.name]; VL.update()
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
if not CHECK:
    sc.frame_set(FRAME); VL.update(); tg = [float(x) for x in E('TARGET').split(',')] if E('TARGET') else None; m, info = solve(BD.matrix_world.copy(), POSE, FRAME, tg); apply(m)
    info.update(pose=POSE, frame=FRAME, tris_added=sum(ntris(o) for o in (RT, MT, N1, N2, C, YK)) - TRI0 + ntris(UA), tris_new_parts={o.name: ntris(o) for o in (RT, MT, N1, N2, C, YK)}, cone=dict(half_angle=CONE_HALF, lens_radius=0.24, length_drawn=CONE_LEN))
    json.dump(info, open(out.replace('.blend', '.json'), 'w'), indent=1); print('NECK29', info); bpy.ops.wm.save_as_mainfile(filepath=out)
else:
    REST = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons) and o not in NECK and o is not CN]; JOINT = {('Neck_Root', 'Cage'), ('Neck_Root', 'Neck_Mount')}; END = 1170          # by the end of the pull-out the arm is back in front and the neck is back in its hang
    def tree(o, mw): return BVHTree.FromPolygons([mw @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons])
    res = {}; hts = {}; bends = {}; aim = {}; ONLY = E('ONLY')
    def run(pose, f, rt, key, dirs=None, target=None):
        m, info = solve(Bm, pose, f, target, dirs); hts.setdefault(key, []).append(info['head_pin'][2]); bends.setdefault(key, []).append(info['bend']); aim.setdefault(key, []).append((info['pan'], info['tilt'])); hit = False
        for o in NECK:
            t = tree(o, m[o.name])
            for nme, tb in rt.items():
                n = len(t.overlap(tb))
                if n and (o.name, nme) not in JOINT: e = res.setdefault('%s | %s|%s' % (key, o.name, nme), [0, 0, f, f]); e[0] += 1; e[1] = max(e[1], n); e[3] = f; hit = True
        return hit
    yaw = {}
    for f in range(402, 1201):
        sc.frame_set(f); VL.update(); Bm = BD.matrix_world.copy(); rt = {o.name: tree(o, o.matrix_world) for o in REST}
        if f <= 620 and not ONLY: run('walk', f, rt, 'walk hang 402-620')
        if 571 <= f <= END:
            for p in POSES:
                if p != 'walk' and (not ONLY or p in ONLY): run(p, f, rt, p)
            if f % 6 == 0 and not ONLY:          # how far round the raised neck can turn: the 'far' shape turned about the root
                for az in range(-180, 181, 15):
                    if run('watch', f, rt, 'yaw %+d' % az, [(az, 95), (az, 60), (az, -55)], tuple(dvec(az, 0) * 11 + Vector((0, 0, 1.6)))): yaw.setdefault(az, []).append(f)
    for k in sorted(res):
        if not k.startswith('yaw'): print('CHK', k, 'frames %d max %d first %d last %d' % tuple(res[k]))
    for k in hts:
        if not k.startswith('yaw'): b = bends[k]; print('POSE', k, 'lamp pin height %.2f..%.2f' % (min(hts[k]), max(hts[k])), 'bend root/2/3 min', [min(x[i] for x in b) for i in range(3)], 'max', [max(x[i] for x in b) for i in range(3)], 'pan %.0f..%.0f tilt %.0f..%.0f' % (min(a[0] for a in aim[k]), max(a[0] for a in aim[k]), min(a[1] for a in aim[k]), max(a[1] for a in aim[k])))
    print('YAW blocked (watch shape turned), frames that cross out of 105:', {az: len(v) for az, v in sorted(yaw.items())}); print('YAWPAIRS', sorted({k.split(' | ')[1] for k in res if k.startswith('yaw')}))
    json.dump(dict(clash=res, yaw_blocked={str(k): v for k, v in yaw.items()}), open(out, 'w'), indent=1)
