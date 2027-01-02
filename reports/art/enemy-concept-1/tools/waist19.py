"""SHEPHERD-19: three ways to lose the cut at the Crane's waist, as STILLS (no animation yet). Director, 2 Jan: "i also dont like the cut at the waist. Remove the cut."
  A  skirt      the v09 file + a round armoured skirt on the body's underside, over the hips; the turning ring is hidden inside it.
  B  feet       the deep v06 body (crane_rig9.py with WAIST=DEEP), no waist turn: the whole machine is turned.
  C  shoulder   the deep v06 body, no waist turn: the ARM DRIVE at the right shoulder turns on an upright post, like a crane's jib (post moved 0.55 m out).
Run on a .blend:   OPT=A|B|C ACT=render|measure blender -b <file.blend> -P waist19.py -- <outdir> <prefix>
render  = one still of frame F (default 647, the body turned 84 degrees) through look10.py (env CAM, AZ, RES as there).
measure = which parts pass through which, over every combo frame and over a sweep of the turn, printed as a json line 'WAIST19 ...'.
Changes nothing on disk: the options live in memory only."""
import bpy, bmesh, sys, os, math, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); argv = sys.argv[sys.argv.index('--') + 1:]
OPT = os.environ.get('OPT', 'A'); ACT = os.environ.get('ACT', 'render'); F = int(os.environ.get('F', 647)); DX = float(os.environ.get('DX', -0.55))
R = math.radians; scene = bpy.context.scene; O = bpy.data.objects
def yaw_at(f): scene.frame_set(f); return O['SlewRing'].rotation_euler.z
YAWS = {f: yaw_at(f) for f in range(571, 1110)}; YAW = YAWS[F]

def skirt():
    """a 12-sided skirt in the Body's own space, centred on the waist pivot: an upright lower band with a lip, a band leaning in above it. The rim is higher at the back."""
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); N = 12
    def rim(a): return 0.36 + 0.16 * (0.5 + 0.5 * math.cos(a)) ** 1.5              # a = 0 is the back (+y)
    rings = []
    for k, (hr, dz) in enumerate(((0.72, None), (0.78, None), (0.78, 0.06), (0.76, 0.10), (0.76, 0.30), (0.62, 0.50))):     # lip inside, lip outside, lip top, band, band top, under the body
        ring = []
        for i in range(N):
            a = 2 * math.pi * (i + 0.5) / N; z0 = rim(a); z = z0 if dz is None else z0 + dz
            if k == 5: z = 0.88
            ring.append(bm.verts.new((hr * math.sin(a), hr * math.cos(a), z)))
        rings.append(ring)
    for r0, r1 in zip(rings, rings[1:]):
        for i in range(N):
            f = bm.faces.new((r0[i], r0[(i + 1) % N], r1[(i + 1) % N], r1[i]))
            for l in f.loops: a = math.atan2(l.vert.co.x, l.vert.co.y); l[uv].uv = ((a if i < N - 1 or a > 0 else a + 2 * math.pi) * 0.42, l.vert.co.z * 0.5)
    for i in range(N):                                                               # a rib on every corner of the band
        a = 2 * math.pi * (i + 0.5) / N; c, s = math.cos(a), math.sin(a); z0 = rim(a)
        vs = [bm.verts.new((hr * s + w * c, hr * c - w * s, z0 + dz)) for hr, dz in ((0.76, 0.10), (0.80, 0.10), (0.80, 0.26), (0.76, 0.32)) for w in (-0.035, 0.035)]
        for q in ((0, 2, 3, 1), (2, 4, 5, 3), (4, 6, 7, 5), (0, 2, 4, 6), (1, 7, 5, 3)):
            f = bm.faces.new([vs[j] for j in q])
            for l in f.loops: l[uv].uv = (l.vert.co.x * 0.5 + l.vert.co.y * 0.5, l.vert.co.z * 0.5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=bm.faces); me = bpy.data.meshes.new('Skirt'); bm.to_mesh(me); n = len(bm.faces); bm.free()
    me.materials.append(bpy.data.materials['M_Crane_Frame']); o = bpy.data.objects.new('Skirt', me); scene.collection.objects.link(o); o.parent = O['Body']; return n
def collar():
    """the hull's side of it: a 12-sided ring wall on the HIPS, between the hip guards, that the skirt turns inside. Higher at the sides (up to the guards' tops), lower front and back for the thighs."""
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); N = 12; rings = []
    for hr, k in ((0.90, 0), (0.96, 0), (0.99, 1), (0.96, 2), (0.90, 2)):
        ring = []
        for i in range(N):
            a = 2 * math.pi * (i + 0.5) / N; side = abs(math.sin(a)) ** 1.5; z = (0.10 + 0.04 * side, 0.26 + 0.06 * side, 0.40 + 0.08 * side)[k]
            ring.append(bm.verts.new((hr * math.sin(a), hr * math.cos(a), z)))
        rings.append(ring)
    for r0, r1 in zip(rings, rings[1:]):
        for i in range(N):
            f = bm.faces.new((r0[i], r0[(i + 1) % N], r1[(i + 1) % N], r1[i]))
            for l in f.loops: a = math.atan2(l.vert.co.x, l.vert.co.y); l[uv].uv = ((a if i < N - 1 or a > 0 else a + 2 * math.pi) * 0.46, l.vert.co.z * 0.5 + 0.3)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=bm.faces); me = bpy.data.meshes.new('Collar'); bm.to_mesh(me); n = len(bm.faces); bm.free()
    me.materials.append(bpy.data.materials['M_Crane_Frame']); o = bpy.data.objects.new('Collar', me); scene.collection.objects.link(o); o.parent = O['Hips']; return n
def box(name, parent, lo, hi, mat='M_Crane_Frame'):
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector((lo[i] + (v.co[i] + 0.5) * (hi[i] - lo[i]) for i in range(3)))
    for f in bm.faces:
        for l in f.loops: l[uv].uv = ((l.vert.co.x + l.vert.co.z) * 0.5, (l.vert.co.y + l.vert.co.z * 0.3) * 0.5)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(bpy.data.materials[mat]); o = bpy.data.objects.new(name, me); scene.collection.objects.link(o); o.parent = parent; return o
def drum(name, parent, c, r, z0, z1, n=10):
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); bmesh.ops.create_cone(bm, cap_ends=True, segments=n, radius1=r, radius2=r, depth=z1 - z0)
    for v in bm.verts: v.co += Vector((c[0], c[1], (z0 + z1) / 2))
    for f in bm.faces:
        for l in f.loops: l[uv].uv = (math.atan2(l.vert.co.x - c[0], l.vert.co.y - c[1]) * r * 0.5, l.vert.co.z * 0.5)
    bmesh.ops.triangulate(bm, faces=bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(bpy.data.materials['M_Crane_Frame']); o = bpy.data.objects.new(name, me); scene.collection.objects.link(o); o.parent = parent; return o

ARM = ('UpperArm', 'Module_ArmDrive', 'Plate_6_ShoulderGuard', 'Emit_ArmDrive')
def no_waist_turn():
    O['SlewRing'].animation_data_clear(); O['SlewRing'].rotation_euler = (0, 0, 0); O['SlewRing'].location = (0, 0, 0); O['SlewRing'].hide_render = True
def shoulder():
    """the arm, its drive and its guard hang on a new upright post (ArmSlew) DX metres further out; a bracket and a bearing drum fill the space"""
    sh = O['UpperArm'].location.copy(); ax = Vector((sh.x + 0.12, sh.y, sh.z))                 # the post stands through the middle of the drive
    s = bpy.data.objects.new('ArmSlew', None); scene.collection.objects.link(s); s.parent = O['Body']; s.location = ax + Vector((DX, 0, 0))
    for n in ARM: O[n].parent = s; O[n].matrix_parent_inverse = Matrix.Translation(-ax)
    drum('ArmSlewDrum', O['Body'], (ax.x + DX, ax.y), 0.34, ax.z - 0.86, ax.z - 0.64); drum('ArmSlewPost', O['Body'], (ax.x + DX, ax.y), 0.16, ax.z - 0.66, ax.z - 0.30, 8)
    box('ArmSlewBracket', O['Body'], (ax.x + DX - 0.30, ax.y - 0.30, ax.z - 1.02), (-0.55, ax.y + 0.30, ax.z - 0.84)); box('ArmSlewStrut', O['Body'], (ax.x + DX - 0.05, ax.y - 0.10, ax.z - 1.30), (-0.55, ax.y + 0.10, ax.z - 1.02)); return s
NEW = []
if OPT == 'A': print('SKIRT tris', skirt(), 'COLLAR tris', collar()); NEW = ['Skirt', 'Collar']
elif OPT == 'B': no_waist_turn(); O['Crane'].delta_rotation_euler = (0, 0, YAW)
elif OPT == 'C': no_waist_turn(); SLEW = shoulder(); SLEW.rotation_euler = (0, 0, YAW); NEW = ['ArmSlewDrum', 'ArmSlewPost', 'ArmSlewBracket', 'ArmSlewStrut']

if ACT == 'measure':
    MESH = [o.name for o in O if o.type == 'MESH']
    def tree(n):
        o = O[n]; bm = bmesh.new(); bm.from_mesh(o.data); bm.transform(o.matrix_world); t = BVHTree.FromBMesh(bm); bm.free(); return t
    def pairs():
        bpy.context.view_layer.update(); T = {n: tree(n) for n in MESH}; return {a + '/' + b for i, a in enumerate(MESH) for b in MESH[i + 1:] if T[a].overlap(T[b])}
    if OPT == 'C': SLEW.rotation_euler = (0, 0, 0)
    if OPT == 'B': O['Crane'].delta_rotation_euler = (0, 0, 0)
    scene.frame_set(0); base = pairs(); CL = {}
    for f in range(571, 1110):
        scene.frame_set(f)
        if OPT == 'C': SLEW.rotation_euler = (0, 0, YAWS[f])
        for p in pairs() - base: CL.setdefault(p, []).append(f)
    out = dict(opt=OPT, rest_new=sorted(p for p in base if any(n in p.split('/') for n in NEW)), combo={p: [v[0], v[-1], len(v)] for p, v in sorted(CL.items())})
    if OPT in 'AC':                                                                   # the turn alone, in the pose of frame F: how far each way before something new touches
        scene.frame_set(F); tgt = SLEW if OPT == 'C' else O['SlewRing']; tgt.animation_data_clear(); sw = {}
        for d in range(-180, 181, 5):
            tgt.rotation_euler = (0, 0, R(d)); new = pairs() - base
            if new: sw[d] = sorted(new)
        out['turn_sweep_deg_to_pairs'] = sw
    print('WAIST19 ' + json.dumps(out))
else:
    os.environ['FRAMES'] = '%d-%d' % (F, F); sys.argv = sys.argv[:sys.argv.index('--') + 1] + [argv[0], argv[1], 'combo']
    exec(compile(open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read(), 'look10.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look10.py')))
