"""SHEPHERD-28: the work light LOCKED UPRIGHT in the attack form, two readings, geometry for stills only (no FBX, no clip).
  READ=A blender -b <v13c play.blend> -P lamp28.py -- <out.blend> <lamp_swing13c.json>
Director, 2 Jan: "What if in attack mode the lamp swing up into upright position and the leg kinda lock the lamp in upright position. And the lamp head can rotate freely to lock on to us player. Indicate that it still agro to us."
Walk: the lamp hangs and swings as v13c. After the plant hit (712..742) the stalk swings up, forward and over, and is locked; it unlocks in the pull-out (1055..1085).
 A: MAST. The stalk stands square on the forearm; a strut hinged on the stalk drops its foot into a toothed shelf on the forearm (child of Forearm). The lamp is rigid with the forearm.
 B: CATCH ARM. A bar as long as the upper arm, hinged on a post above the shoulder and always parallel to the upper arm, carries a fork that grips a collar on the stalk. The lamp is rigid with the BODY.
Both: the yoke is split off the boom as Lamp_Yoke so the head can PAN about the stalk; it tilts in the yoke as before. HEADPAN / HEADTILT (degrees) turn the head away from the player (stills of the limits). TARGET=x,y,z is the player."""
import bpy, sys, os, json, math, bmesh
from mathutils import Vector, Matrix
out, simf = sys.argv[sys.argv.index('--') + 1:][:2]; E = os.environ.get; READ = E('READ', 'A'); HEADPAN = float(E('HEADPAN', '0')); HEADTILT = float(E('HEADTILT', '0')); TARGET = Vector([float(x) for x in E('TARGET', '0,-11,1.6').split(',')])
sc = bpy.context.scene; O = bpy.data.objects; C = O['Censer']; HD = O['Lamp_Head']; UA = O['UpperArm']; FA = O['Forearm']; BD = O['Body']; sim = json.load(open(simf)); MAT = bpy.data.materials['M_Crane_Frame']
F0, F1, F2, F3, REF = 712, 742, 1055, 1085, 790
def sm(u): u = max(0.0, min(1.0, u)); return u * u * (3 - 2 * u)
def lock(f): return sm((f - F0) / (F1 - F0)) if f < F2 else 1 - sm((f - F2) / (F3 - F2))
def new_obj(name, parent, world, bm):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(MAT); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.parent = parent; o.matrix_parent_inverse = Matrix(); o.matrix_world = world; return o
def box(bm, lo, hi):
    vs = [bm.verts.new((x, y, z)) for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]
    for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in q])
def done(bm): bmesh.ops.recalc_face_normals(bm, faces=bm.faces); return bm
# ---------------- the yoke comes off the boom: Lamp_Yoke pans about the stalk, the head tilts in it
sc.frame_set(0); bpy.context.view_layer.update(); ZS = -1.1
bm = bmesh.new(); bm.from_mesh(C.data); low = [f for f in bm.faces if all(v.co.z < ZS for v in f.verts)]; keep = [f for f in bm.faces if f not in low]
by = bmesh.new(); vm = {}
for f in low: by.faces.new([vm.setdefault(v.index, by.verts.new((v.co.x, v.co.y, v.co.z - ZS))) for v in f.verts])
box(by, (-0.07, -0.07, -0.12), (0.07, 0.07, 0.02))          # the swivel collar the yoke turns on
bmesh.ops.delete(bm, geom=low, context='FACES'); bm.to_mesh(C.data); bm.free()
YK = new_obj('Lamp_Yoke', C, C.matrix_world @ Matrix.Translation((0, 0, ZS)), done(by)); YK.rotation_mode = 'XYZ'
hw = HD.matrix_world.copy(); HD.parent = YK; HD.matrix_parent_inverse = Matrix(); HD.matrix_world = hw; bpy.context.view_layer.update(); HLOC = HD.location.copy()
# ---------------- what "upright" is rigid with
sc.frame_set(REF); bpy.context.view_layer.update(); UP = Vector((0, 0, 1)); ANCH = FA if READ == 'A' else BD; d_anch = ANCH.matrix_world.to_3x3().inverted() @ UP          # the stalk's direction, fixed in the anchor's space, straight up at REF
# ---------------- new parts (built at REF, locked)
Cw = None
def stalk_world(f):
    return (ANCH.matrix_world.to_3x3() @ d_anch).normalized()
keys = {}
for f in range(402, 1201):
    sc.frame_set(f); bpy.context.view_layer.update(); par = C.matrix_world @ C.matrix_basis.inverted(); dl = par.to_3x3().inverted() @ stalk_world(f); rxl = math.degrees(math.atan2(dl.y, -dl.z)); t = lock(f); k = str(f)
    keys[f] = (sim['rx'][k] + (rxl - sim['rx'][k]) * t, sim['ry'][k] * (1 - t), t, sim['tilt'][k], UA.rotation_euler.x)
for f, (rx, ry, t, tl, uax) in keys.items(): C.rotation_euler = (math.radians(rx), math.radians(ry), 0); C.keyframe_insert('rotation_euler', frame=f)
# the head: hangs level in the walk, aims at the player when locked
lim = {}
for f, (rx, ry, t, tl, uax) in keys.items():
    sc.frame_set(f); bpy.context.view_layer.update(); tc = (C.matrix_world.to_3x3().inverted() @ (TARGET - C.matrix_world @ Vector((0, 0, ZS + HLOC.z)))).normalized()
    pan = math.degrees(math.atan2(tc.x, -tc.y)); tilt = -math.degrees(math.asin(max(-1, min(1, tc.z))))
    if t <= 0: pan = 0.0
    pan = pan + 360 if pan < -1 else pan          # one way round, no flip
    YK.rotation_euler = (0, 0, math.radians((pan + HEADPAN) * t)); YK.keyframe_insert('rotation_euler', frame=f)
    HD.rotation_euler = (math.radians(tl * (1 - t) + (tilt + HEADTILT) * t), 0, 0); HD.keyframe_insert('rotation_euler', frame=f); HD.location = HLOC; lim[f] = (pan, tilt)
sc.frame_set(REF); bpy.context.view_layer.update(); Cw = C.matrix_world.copy(); Ci = Cw.inverted(); hook = Cw.translation.copy(); up = stalk_world(REF); X = Vector((1, 0, 0))
info = dict(read=READ, lock_frames=[F0, F1, F2, F3], head_pin_height={}, aim={str(f): lim[f] for f in (REF, 811, 904, 957)})
if READ == 'A':
    fa_m = FA.matrix_world.copy(); fwd = (UP.cross(X)).normalized() * -1          # forward, square to the stalk: along the forearm
    if fwd.y > 0: fwd = -fwd
    SP, SQ, SH, XO = 0.75, 0.45, 0.35, -0.19; P = hook + up * SP; Q = hook + fwd * SQ + up * SH; Ls = (Q - P).length
    # the strut: hinged on a collar on the stalk; folded it lies up along the stalk toward the hook, locked its foot sits in the shelf
    bs = bmesh.new(); box(bs, (XO - 0.045, -0.07, 0.0), (XO + 0.045, 0.07, Ls)); box(bs, (XO - 0.10, -0.09, Ls - 0.12), (XO + 0.07, 0.09, Ls + 0.03)); box(bs, (XO - 0.07, -0.09, -0.09), (XO + 0.07, 0.09, 0.09))
    Pc = Ci @ P; Qc = Ci @ Q; dq = (Qc - Pc).normalized(); alpha = math.atan2(-dq.y, dq.z)          # turn about X that takes local +Z onto the foot's direction
    ST = new_obj('Lamp_Strut', C, Cw @ Matrix.Translation(Pc), done(bs)); ST.rotation_mode = 'XYZ'; ST.location = Pc + Vector((0, 0.0, 0))
    for f, (rx, ry, t, tl, uax) in keys.items(): fold = 0.0; u = sm((t - 0.55) / 0.45) if f < F2 else sm(t / 0.45 - 0.2); ST.rotation_euler = (fold + (alpha - fold) * u, 0, 0); ST.keyframe_insert('rotation_euler', frame=f)
    bc = bmesh.new(); box(bc, (-0.11, -0.10, -0.07), (0.11, 0.10, 0.07)); box(bc, (XO - 0.09, -0.04, -0.04), (0.0, 0.04, 0.04)); new_obj('Lamp_StrutCollar', C, Cw @ Matrix.Translation(Pc), done(bc))
    # the shelf on the forearm: a bar out from the forearm's inner face under the stalk's plane, three teeth, a side cheek
    bf = bmesh.new(); xin = hook.x + XO; xf = -0.95
    box(bf, (xf, Q.y - 0.24, hook.z - 0.05), (xf + 0.16, Q.y + 0.24, Q.z - 0.04))          # a post against the forearm's inner face
    box(bf, (xf, Q.y - 0.24, Q.z - 0.14), (xin + 0.12, Q.y + 0.24, Q.z - 0.04))          # its top reaches over to the strut
    for k_ in range(3): y0 = Q.y - 0.24 + k_ * 0.20; box(bf, (xin - 0.12, y0, Q.z - 0.04), (xin + 0.12, y0 + 0.08, Q.z + 0.07))
    new_obj('Lamp_LockShelf', FA, Matrix(), done(bf)); info.update(strut_len=Ls, strut_from_hook=SP, shelf_from_elbow=SQ)
else:
    sh = UA.matrix_world.translation.copy(); VL = 0.80; v = up * VL; XL = -0.60; S1 = Vector((XL, sh.y, sh.z)) + v; T1 = Vector((XL, hook.y, hook.z)) + v; Ll = (T1 - S1).length
    # the catch arm: child of Body, turns with the upper arm's own key so it is always parallel to it
    bl = bmesh.new(); box(bl, (-0.045, -0.06, 0.0), (0.045, 0.06, Ll)); box(bl, (-0.07, -0.10, -0.10), (0.07, 0.10, 0.10))
    for y0, y1 in ((-0.22, -0.11), (0.11, 0.22)): box(bl, (0.0, y0, Ll - 0.10), (hook.x - XL + 0.15, y1, Ll + 0.10))          # the fork: two prongs either side of the stalk
    box(bl, (-0.045, -0.22, Ll - 0.10), (0.05, 0.22, Ll + 0.10))
    zax = (T1 - S1).normalized(); yax = zax.cross(X).normalized() * -1; rot = Matrix((X, yax, zax)).transposed().to_4x4(); LK = new_obj('Lamp_Catch', BD, Matrix.Translation(S1) @ rot, done(bl)); LK.rotation_mode = 'XYZ'; bpy.context.view_layer.update()
    S1b = BD.matrix_world.inverted() @ S1
    for f in keys:          # always parallel to the upper arm: shoulder pin to elbow pin
        sc.frame_set(f); bpy.context.view_layer.update(); za = (FA.matrix_world.translation - UA.matrix_world.translation).normalized(); ya = za.cross(X).normalized() * -1; m = Matrix((X, ya, za)).transposed().to_4x4(); m.translation = BD.matrix_world @ S1b
        LK.matrix_world = m; bpy.context.view_layer.update(); LK.keyframe_insert('rotation_euler', frame=f); LK.keyframe_insert('location', frame=f)
    sc.frame_set(REF); bpy.context.view_layer.update()
    bp = bmesh.new(); box(bp, (XL - 0.07, S1.y - 0.09, sh.z + 0.50), (XL + 0.07, S1.y + 0.09, S1.z + 0.10)); box(bp, (XL - 0.16, S1.y - 0.24, sh.z + 0.50), (XL + 0.10, S1.y + 0.24, sh.z + 0.62)); new_obj('Lamp_CatchPost', BD, Matrix(), done(bp))
    bc = bmesh.new(); box(bc, (-0.10, -0.10, -0.07), (0.10, 0.10, 0.07)); box(bc, (-0.19, -0.04, -0.04), (0.19, 0.04, 0.04)); new_obj('Lamp_CatchCollar', C, Cw @ Matrix.Translation((0, 0, -VL)), done(bc)); info.update(arm_len=Ll, collar_from_hook=VL, arm_x=XL)
for f in (REF, 811, 904, 920, 957, 1004):
    sc.frame_set(f); bpy.context.view_layer.update(); info['head_pin_height'][str(f)] = round(HD.matrix_world.translation.z, 2)
sc.frame_set(REF); json.dump(info, open(out.replace('.blend', '.json'), 'w'), indent=1); print('LAMP28', READ, info)
bpy.ops.wm.save_as_mainfile(filepath=out)
