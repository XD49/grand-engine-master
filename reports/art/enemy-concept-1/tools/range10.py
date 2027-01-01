"""SHEPHERD-10: how far each pivot of the Crane can turn before a part passes through another part.
  blender -b <PH_ShepherdCrane_s0_v02.blend> -P range10.py -- <out.json>
Two tests, in the rest pose (frame 0):
  1 each pivot alone, swept both ways until something touches;
  2 the leg solved for a foot put higher (a step) and the foot tipped (a slope).
Touching right at a pivot (hub in fork, pin in hole) is not counted: only parts that did not touch in the rest pose."""
import bpy, bmesh, sys, math, json
from mathutils import Vector
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index('--') + 1]
R = math.radians; scene = bpy.context.scene; scene.frame_set(0)
OBJ = {o.name: o for o in bpy.data.objects}; MESH = [n for n, o in OBJ.items() if o.type == 'MESH']
def kids(n): return [n] + [k for c in OBJ[n].children for k in kids(c.name)]
def tree(n):
    o = OBJ[n]; bm = bmesh.new(); bm.from_mesh(o.data); bm.transform(o.matrix_world); bm.faces.ensure_lookup_table()
    cen = [f.calc_center_median() for f in bm.faces]; t = BVHTree.FromBMesh(bm); bm.free(); return t, cen
def upd(): bpy.context.view_layer.update()
def piv(n): return OBJ[n].matrix_world.translation.copy()
IGN = 0.50                                   # metres round a pivot where contact is the joint itself
def hits(moving, spheres, cache):
    """pairs (moving part, other part) that touch outside the joint spheres"""
    upd(); out = {}
    for a in moving:
        if a not in MESH: continue
        ta, ca = tree(a)
        for b in MESH:
            if b in moving: continue
            if b not in cache: cache[b] = tree(b)
            n = sum(1 for i, j in ta.overlap(cache[b][0]) if all((ca[i] - s).length > IGN for s in spheres))
            if n: out[(a, b)] = n
    return out
# ------------------------------------------------------------------ 0 every frame of every clip: which parts pass through each other
def pairs_now():
    upd(); T = {n: tree(n) for n in MESH}; out = set()
    for i, a in enumerate(MESH):
        for b_ in MESH[i + 1:]:
            if T[a][0].overlap(T[b_][0]): out.add(a + '/' + b_)
    return out
def kin(a, b_): return OBJ[a].parent == OBJ[b_] or OBJ[b_].parent == OBJ[a] or OBJ[a].parent == OBJ[b_].parent
scene.frame_set(0); base0 = pairs_now(); CLIP = {}
for f in range(scene.frame_start, scene.frame_end + 1):
    scene.frame_set(f)
    for p in pairs_now() - base0: CLIP.setdefault(p, []).append(f)
RES0 = dict(rest_touching_not_joined=sorted(p for p in base0 if not kin(*p.split('/'))), rest_touching_joined=sorted(p for p in base0 if kin(*p.split('/'))), in_clips={p: [v[0], v[-1], len(v)] for p, v in sorted(CLIP.items())})
print('CLIPSCAN', json.dumps(RES0))
scene.frame_set(0)
for o in bpy.data.objects: o.animation_data_clear()
upd()
REST = {n: OBJ[n].rotation_euler.x for n in OBJ}
def reset():
    for n, v in REST.items(): OBJ[n].rotation_euler.x = v
RES = dict(clips=RES0, sweeps={}, steps={}, slopes={}, lengths={})
# ------------------------------------------------------------------ 1 each pivot alone
TIP = dict(Thigh_L='Shin_L', Thigh_R='Shin_R', Shin_L='Foot_L', Shin_R='Foot_R', UpperArm='Forearm', Forearm='Staff')
for J in ('Thigh_L', 'Shin_L', 'Foot_L', 'Thigh_R', 'Shin_R', 'Foot_R', 'UpperArm', 'Forearm', 'Staff', 'Body'):
    reset(); upd(); mv = kids(J); sph = [piv(J)]; cache = {}; base = hits(mv, sph, cache); r = dict(base=sorted('%s/%s' % k for k in base))
    p0 = piv(TIP[J]) if J in TIP else None
    for sgn in (1, -1):
        free = 0; why = None
        for deg in range(2, 182, 2):
            OBJ[J].rotation_euler.x = REST[J] + sgn * R(deg); h = {k: v for k, v in hits(mv, sph, cache).items() if k not in base}
            if h: why = sorted('%s/%s' % k for k in h); break
            free = deg
        word = ''
        if p0 is not None:
            OBJ[J].rotation_euler.x = REST[J] + sgn * R(10); upd(); dq = piv(TIP[J]) - p0; word = ('forward' if dq.y < 0 else 'back') + (' and up' if dq.z > 0 else ' and down')
        r['plus' if sgn > 0 else 'minus'] = dict(free_deg=free, stops_on=why, far_end_goes=word)
    RES['sweeps'][J] = r; print('SWEEP', J, json.dumps(r))
# ------------------------------------------------------------------ 2 the leg on a step and on a slope
def ang(v): return math.atan2(v.z, v.y)
def leg(nm, dy, dz, tip=0.0, hips=0.0):
    """put the ankle dy forward and dz up from rest (foot kept level, or tipped), hips lowered by 'hips'. Returns the touching pairs, or None if out of reach."""
    reset(); OBJ['Hips'].location.z = HZ - hips; upd()
    T, S, F = OBJ['Thigh_' + nm], OBJ['Shin_' + nm], OBJ['Foot_' + nm]; P, K, A = piv(T.name), piv(S.name), piv(F.name); a, b = (K - P).length, (A - K).length
    Q = Vector((A.x, A0[nm].y - dy, A0[nm].z + dz)); d = (Q - P).length
    if d > a + b - 0.01 or d < abs(a - b) + 0.01: return None
    side = 1 if (K - P).cross(A - P).x > 0 else -1
    th = ang(Q - P) - side * math.acos((a * a + d * d - b * b) / (2 * a * d)); Kn = P + Vector((0, a * math.cos(th), a * math.sin(th)))
    dT = th - ang(K - P); dS = ang(Q - Kn) - ang(A - K)
    T.rotation_euler.x = REST[T.name] + dT; S.rotation_euler.x = REST[S.name] + dS - dT; F.rotation_euler.x = REST[F.name] - dS + R(tip); upd()
    assert (piv(F.name) - Q).length < 0.01, (piv(F.name), Q)
    mv = kids(T.name); h = {}
    for J in (T.name, S.name, F.name): h.update(hits(kids(J), [piv(T.name), piv(S.name), piv(F.name)], {}))
    return {k: v for k, v in h.items() if k[1] not in mv or k[0] != k[1]}
HZ = OBJ['Hips'].location.z; upd(); A0 = {nm: piv('Foot_' + nm) for nm in 'LR'}
def inner(nm, mv):      # parts of the same leg touching each other away from their joints
    out = {}; sph = [piv('Thigh_' + nm), piv('Shin_' + nm), piv('Foot_' + nm)]
    for a, b in (('Thigh_' + nm, 'Shin_' + nm), ('Thigh_' + nm, 'Foot_' + nm), ('Shin_' + nm, 'Foot_' + nm)):
        ta, ca = tree(a); tb, cb = tree(b); n = sum(1 for i, j in ta.overlap(tb) if all((ca[i] - s).length > IGN for s in sph) and all((cb[j] - s).length > IGN for s in sph))
        if n: out[(a, b)] = n
    return out
for nm in 'LR':
    for dy in (-0.4, 0.0, 0.5, 0.9):
        for hips in (0.0, 0.25):
            best = 0.0; why = 'out of reach'
            for k in range(0, 17):
                dz = k * 0.1; h = leg(nm, dy, dz, hips=hips)
                if h is None: why = 'out of reach'; break
                h = {k_: v for k_, v in h.items() if k_[1] not in kids('Thigh_' + nm)}; h.update(inner(nm, None))
                if h: why = sorted('%s/%s' % k_ for k_ in h); break
                best = dz
            RES['steps']['%s fwd %.1f hips -%.2f' % (nm, dy, hips)] = dict(foot_up_m=best, stops_on=why); print('STEP', nm, dy, hips, best, why)
    for dz in (0.0, 1.0):
        r = {}
        for sgn in (1, -1):
            free = 0; why = None
            for deg in range(0, 62, 2):
                h = leg(nm, 0.5 if dz else 0.0, dz, tip=sgn * deg)
                h = {k_: v for k_, v in h.items() if k_[1] not in kids('Thigh_' + nm)}; h.update(inner(nm, None))
                if h: why = sorted('%s/%s' % k_ for k_ in h); break
                free = deg
            OBJ['Foot_' + nm].rotation_euler.x += sgn * R(10); upd()
            r['plus' if sgn > 0 else 'minus'] = dict(free_deg=free, stops_on=why)
        RES['slopes']['%s foot up %.1f' % (nm, dz)] = r; print('SLOPE', nm, dz, json.dumps(r))
reset(); OBJ['Hips'].location.z = HZ; upd()
RES['lengths'] = dict(thigh=round((piv('Shin_L') - piv('Thigh_L')).length, 3), shin=round((piv('Foot_L') - piv('Shin_L')).length, 3), ankle_above_sole=round(piv('Foot_L').z, 3), hip_height=round(piv('Thigh_L').z, 3),
                      upper_arm=round((piv('Forearm') - piv('UpperArm')).length, 3), forearm_to_grip=round((piv('Staff') - piv('Forearm')).length, 3), shoulder_height=round(piv('UpperArm').z, 3), grip_height=round(piv('Staff').z, 3))
json.dump(RES, open(OUT, 'w'), indent=1); print('RANGE DONE', json.dumps(RES['lengths']))
