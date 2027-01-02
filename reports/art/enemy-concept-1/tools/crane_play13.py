"""SHEPHERD-26: ONE MODEL FOR PLAY. The approved 24h armour (armour24h.py, as shown on the 24h sheet) built into the real model file on top of v12 (its clips untouched), plain flat materials only.
  TRIM=1 blender -b <v12.blend> -P crane_play13.py -- <fbxdir> <workdir>
Director, 2 Jan: "I love it. The best one so far. ... Plainly as this is enough for me in play. So we can pause here too."
Same eight shoot-off plate objects, same names and pivots. The chest bars (Rags) are out (object removed). No texture, no detail pass. TRIM=1 applies the cuts found by clash26.py (listed in TRIMS below)."""
import bpy, sys, os, json, math
HERE = os.path.dirname(os.path.abspath(__file__)); FBXDIR, WORK = sys.argv[sys.argv.index('--') + 1:][:2]; NAME = os.environ.get('NAME', 'PH_ShepherdCrane_s0_v13_play')
src = open(os.path.join(HERE, 'armour24h.py'), encoding='utf-8').read()
a = src.index('# ---------------- light for the stills only'); b = src.index('T2 = tris()'); src = src[:a] + src[b:]          # no still lights, no material flattening (done below), no look
a = src.index("if os.environ.get('COVERJSON'):"); src = src[:a]
A21 = [          # the same for armour21.py (the work light and the walk drive's pan)
 ('Walk drive pan (Drive_Pan): back disc 63 -> 55 cm radius and half as thick, rim kept only on the front top quarter: the smoke stack stands and rocks where the rest of the rim was',
  "hull('Drive_Pan', STEEL, [pt(x_, 0.63, t_) for x_ in (0.865, 0.895) for t_ in range(0, 360, 30)])", "hull('Drive_Pan', STEEL, [pt(x_, 0.55, t_) for x_ in (0.865, 0.88) for t_ in range(0, 360, 30)])"),
]
TRIMS = [          # (what, old text, new text): the part is cut, never the animation
 ('Shoulder shield (Plate_6): same outline, but now a 5 cm slab 13 cm nearer the body with no side walls, its boss only 8 mm proud, its hub flush. The staff and the drop weight are carried 6 cm outside the upper arm; the shield has to fit in that gap',
  "pan('Plate_6_ShoulderGuard', fr, sym([(0, 0.84), (0.40, 0.84), (0.72, 0.16), (0.72, -0.26), (0.44, -0.84), (0, -0.84)]), 1.50, 0.08, 0.14)", "pan('Plate_6_ShoulderGuard', fr, sym([(0, 0.84), (0.40, 0.84), (SH_W, 0.16), (0.72, -0.26), (0.44, -0.84), (0, -0.84)]), SH_H, SH_C, SH_D, SH_TH)"),
 ('', "(0.25, -0.40), (0, -0.40)]), 1.54, 0.04, 0)", "(0.25, -0.40), (0, -0.40)]), SH_H + 0.008, 0.008, 0)"),
 ('', "rod('Plate_6_ShoulderGuard', STEEL, Bf(-1.40, cu, cn), Bf(-1.60, cu, cn), 0.17, 8)", "rod('Plate_6_ShoulderGuard', STEEL, Bf(-(SH_H - SH_TH + 0.005), cu, cn), Bf(-(SH_H + 0.004), cu, cn), 0.17, 8)"),
 ('Shoulder back wing (Plate_6) cut from 76 cm wide to 22 cm and from 118 cm tall to 93 cm: the upper arm swings through the outer part every time it lifts the staff, the lamp through the top',
  "[(-0.64, 1.42), (-1.26, 1.42), (-1.40, 1.12), (-1.40, 0.50), (-1.28, 0.24), (-0.64, 0.24)]", "[(-0.64, WING_T), (WING_A + 0.06, WING_T), (WING_A, WING_T - 0.14), (WING_A, 0.40), (WING_A + 0.06, 0.24), (-0.64, 0.24)]"),
 ('Hip guard side walls shallower: left lower 24 -> 13 cm, left upper 26 -> 17 cm (the walk drive turns inside), right lower 24 -> 18 cm (the right thigh)',
  "for P_, s, hh in (('Plate_7_HipGuardLeft', 1, 1.34), ('Plate_8_HipGuardRight', -1, 1.28)):\n    fr = (ZERO, WY, WZ, Vector((s, 0, 0)))", "for P_, s, hh, d0_, d1_ in (('Plate_7_HipGuardLeft', 1, 1.34, HL0, HL1), ('Plate_8_HipGuardRight', -1, 1.28, HR0, HR1)):\n    fr = (ZERO, WY, WZ, Vector((s, 0, 0)))"),
 ('', "(0.30, 1.10), (0, 1.10)]), hh - 0.045, 0.07, 0.24)", "(0.30, 1.10), (0, 1.10)]), hh - 0.045, 0.07, d0_)"),
 ('', "(0.62, 2.02), (0, 1.74)]), hh, 0.07, 0.26)", "(0.62, 2.02), (0, 1.74)]), hh, 0.07, d1_)"),
 ('Left hip hinge bar: only the front 28 cm is left (was 112 cm) with both mounts on it; the rest crossed the smoke stack',
  "    xb = s * (hh - 0.14); rod('HipShaft', STEEL, (xb, -0.56, 2.60), (xb, 0.56, 2.60), 0.075, 8)\n    for y_ in (-0.30, 0.30):", "    xb = s * (hh - 0.14); rod('HipShaft', STEEL, (xb, -0.56, 2.60), (xb, 0.56 if s < 0 else BAR_Y, 2.60), 0.075, 8)\n    for y_ in ((-0.30, 0.30) if s < 0 else (-0.48, BAR_Y - 0.12)):"),
]
os.environ.setdefault('PAN0', '214')
E = lambda k, v: float(os.environ.get(k, v)); SH_H, SH_D, WING_A, HL0, HL1, HR0, HR1, LAMPK = E('SH_H', 1.372), E('SH_D', 0.0), E('WING_A', -0.86), E('HL0', 0.13), E('HL1', 0.17), E('HR0', 0.18), E('HR1', 0.26), E('LAMPK', 0.5); SH_C = E('SH_C', 0.05); SH_TH = E('SH_TH', 0.05); SH_W = E('SH_W', 0.72); WING_T = E('WING_T', 1.17); BAR_Y = E('BAR_Y', -0.28); NOCABLE = os.environ.get('NOCABLE', '0') == '1'
if os.environ.get('TRIM', '1') == '1':
    for what, old, new in TRIMS:
        assert src.count(old) == 1, old; src = src.replace(old, new)
    a21 = open(os.path.join(HERE, 'armour21.py'), encoding='utf-8').read()
    for what, old, new in A21:
        assert a21.count(old) == 1, old; a21 = a21.replace(old, new)
    old = "exec(compile(open(os.path.join(HERE, 'armour21.py'), encoding='utf-8').read(), 'armour21.py', 'exec'))"; assert src.count(old) == 1; src = src.replace(old, "exec(compile(A21SRC, 'armour21.py', 'exec'))"); A21SRC = a21
k = src.index('ZERO = Vector((0, 0, 0)); WY, WZ')          # every pan is written down (in its own object's space) so sweep26.py can measure what passes through it
src = src[:k] + """_pan0 = pan; PANS = []
def pan(obj, fr, outline, h, c, d, th=0.05, keel=0.0, mat=ARM):
    inv = O[obj].matrix_world.inverted(); r3 = inv.to_3x3(); PANS.append(dict(obj=obj, P0=list(inv @ Vector(fr[0])), A=list(r3 @ Vector(fr[1])), B=list(r3 @ Vector(fr[2])), H=list(r3 @ Vector(fr[3])), outline=[list(p) for p in ccw(outline)], h=h, c=c, d=d, th=th))
    _pan0(obj, fr, outline, h, c, d, th, keel, mat)
""" + src[k:]
exec(compile(src, 'armour24h.py', 'exec'))
# ---------------- the work light made smaller about its hanging point (boom, yoke, head, lens together), if it has to be
if NOCABLE and os.environ.get('TRIM', '1') == '1':          # the lamp's feed cable hung on the arm's side of the boom and cut the forearm: taken off
    import bmesh as _bm
    me = O['Censer'].data; b = _bm.new(); b.from_mesh(me); ki = [m.name for m in me.materials].index('M_Crane_Module'); _bm.ops.delete(b, geom=[f for f in b.faces if f.material_index == ki], context='FACES'); b.to_mesh(me); b.free()
if LAMPK != 1.0 and os.environ.get('TRIM', '1') == '1':
    from mathutils import Matrix
    P_ = O['Censer'].matrix_world.translation.copy(); mws = {n: O[n].matrix_world.copy() for n in ('Lamp_Head', 'Lamp_Lens')}
    for n in ('Censer', 'Lamp_Head', 'Lamp_Lens'):
        for v in O[n].data.vertices: v.co *= LAMPK
    for n in ('Lamp_Head', 'Lamp_Lens'):
        m = mws[n].copy(); m.translation = P_ + LAMPK * (mws[n].translation - P_); O[n].matrix_world = m; bpy.context.view_layer.update()
# ---------------- v13b: the work light keeps its approved size and gets a new swing instead (lampfree26.py -> lampplan26.py): only the Censer's rotation X, frames 402..1200; nothing else is keyed
LAMPCURVE = os.environ.get('LAMPCURVE')
if LAMPCURVE:
    cv = json.load(open(LAMPCURVE))['curve']; act = O['Censer'].animation_data.action
    try: fcl = list(act.fcurves)
    except AttributeError: fcl = [fc for l in act.layers for s_ in l.strips for cb in s_.channelbags for fc in cb.fcurves]
    fc = [f for f in fcl if f.data_path == 'rotation_euler' and f.array_index == 0][0]; n_ = 0
    for kp in fc.keyframe_points:
        k_ = str(int(round(kp.co.x)))
        if k_ in cv: kp.co.y = cv[k_]; kp.handle_left.y = cv[k_]; kp.handle_right.y = cv[k_]; kp.interpolation = 'LINEAR'; n_ += 1
    fc.update(); assert n_ == len(cv), (n_, len(cv)); print('PLAY13 lamp swing keys', n_)
    # the head tilts in its yoke (Lamp_Head rotation X, a new keyed channel): 0 when the boom hangs straight down, up to YOKE degrees when the boom is folded back, so the lens looks ahead-down and not at its own shoulder
    YOKE = E('YOKE', 28.0); sc_ = bpy.context.scene; hd = O['Lamp_Head']; hd.rotation_mode = 'XYZ'; tl = []
    for f_ in range(402, 1201):
        sc_.frame_set(f_); dv = O['Censer'].matrix_world.to_3x3() @ Vector((0, 0, -1)); tl.append(max(0.0, min(1.0, math.degrees(math.atan2(dv.y, -dv.z)) / 83.0)))
    for it_ in range(6): tl = [tl[0]] + [0.25 * tl[i - 1] + 0.5 * tl[i] + 0.25 * tl[i + 1] for i in range(1, len(tl) - 1)] + [tl[-1]]
    for g_ in ((402, 570, 1200), (761, 825, 1049), (905, 935)):
        v_ = sum(tl[f_ - 402] for f_ in g_) / len(g_)
        for f_ in g_: tl[f_ - 402] = v_
    for i, t_ in enumerate(tl): hd.rotation_euler = (-math.radians(YOKE) * t_, 0, 0); hd.keyframe_insert('rotation_euler', frame=402 + i)
    print('PLAY13 yoke tilt keys', len(tl), 'tilt %.0f..%.0f deg' % (YOKE * min(tl), YOKE * max(tl)))
# ---------------- v13c (SHEPHERD-27): the work light hangs in front again, full size, and its swing is a baked simulation (lampmap27.py -> lampsim27.py). Two-pin hook: Censer rotation X (fore-aft) and Y (sideways), Euler order YXZ; the head hangs level in its yoke (Lamp_Head rotation X). The hook sits HOOKDX nearer the body's centre line on a stub welded to the upper arm.
LAMPSIM = os.environ.get('LAMPSIM')
if LAMPSIM:
    sm = json.load(open(LAMPSIM)); cs = O['Censer']; hd = O['Lamp_Head']; old = cs.matrix_world.translation.copy(); dx_ = sm['loc'][0] - cs.location.x; cs.location.x = sm['loc'][0]; bpy.context.view_layer.update(); new_ = cs.matrix_world.translation.copy()
    ua = O['UpperArm']; ui = ua.matrix_world.inverted(); a_, b_ = ui @ old, ui @ new_; import bmesh as _bm2          # the stub: a square bar on the upper arm from the old hook to the new one, with an end cap plate
    bm_ = _bm2.new(); bm_.from_mesh(ua.data); r_ = 0.07
    def box_(lo, hi):
        vs_ = [bm_.verts.new((x_, y_, z_)) for x_ in (lo[0], hi[0]) for y_ in (lo[1], hi[1]) for z_ in (lo[2], hi[2])]
        for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm_.faces.new([vs_[i] for i in q])
    box_((min(a_.x, b_.x) - 0.10, a_.y - r_, a_.z - r_), (max(a_.x, b_.x) + 0.02, a_.y + r_, a_.z + r_))
    _bm2.ops.recalc_face_normals(bm_, faces=bm_.faces); bm_.to_mesh(ua.data); bm_.free()
    cs.rotation_mode = 'YXZ'; hd.rotation_mode = 'XYZ'; act = cs.animation_data.action
    try: fcl = list(act.fcurves)
    except AttributeError: fcl = [fc for l in act.layers for s_ in l.strips for cb in s_.channelbags for fc in cb.fcurves]
    for fl in [f for f in fcl if f.data_path == 'location' and f.array_index == 0]:          # the hook's place is keyed too (baked): every key moves with it
        for kp in fl.keyframe_points: kp.co.y += dx_; kp.handle_left.y += dx_; kp.handle_right.y += dx_
        fl.update()
    fc = [f for f in fcl if f.data_path == 'rotation_euler' and f.array_index == 0][0]; n_ = 0
    for kp in fc.keyframe_points:
        k_ = str(int(round(kp.co.x)))
        if k_ in sm['rx']: v_ = math.radians(sm['rx'][k_]); kp.co.y = v_; kp.handle_left.y = v_; kp.handle_right.y = v_; kp.interpolation = 'LINEAR'; n_ += 1
    fc.update(); assert n_ == len(sm['rx']), (n_, len(sm['rx']))
    for f_ in range(0, 1201):
        k_ = str(f_); cs.rotation_euler.y = math.radians(sm['ry'][k_]) if k_ in sm['ry'] else 0.0; cs.keyframe_insert('rotation_euler', index=1, frame=f_)
        hd.rotation_euler = (math.radians(sm['tilt'][k_]) if k_ in sm['tilt'] else 0.0, 0, 0); hd.keyframe_insert('rotation_euler', frame=f_)
    print('PLAY13 lamp sim keys', n_, 'hook moved', round(dx_, 3))
# ---------------- the chest bars stay out
for n_ in ('Rags',):
    if n_ in O: bpy.data.objects.remove(O[n_], do_unlink=True)
# ---------------- plain flat materials, as few as it needs: bone white armour, dark grey frame, glow (modules), core (own material so the Coder's core shader has one thing to replace), the lamp, and v12's charge light
COL = dict(M_Crane_Armour=((0.62, 0.595, 0.52), 0.0), M_Crane_Frame=((0.075, 0.078, 0.085), 0.0), M_Crane_Glow=((1.0, 0.30, 0.05), 1.6), M_Crane_Core=((1.0, 0.30, 0.05), 1.6), M_Crane_Fire=((1.0, 0.95, 0.55), 3.0))
def flat(m, col, emit):
    nt = m.node_tree; bs = [n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED'][0]
    for k in ('Base Color', 'Roughness', 'Metallic', 'Emission Color', 'Emission Strength', 'Normal'):
        for l in list(bs.inputs[k].links): nt.links.remove(l)
    for n in [n for n in nt.nodes if n.type not in ('BSDF_PRINCIPLED', 'OUTPUT_MATERIAL')]: nt.nodes.remove(n)
    bs.inputs['Base Color'].default_value = (*col, 1); bs.inputs['Roughness'].default_value = 0.75; bs.inputs['Metallic'].default_value = 0.0; bs.inputs['Emission Color'].default_value = (*col, 1); bs.inputs['Emission Strength'].default_value = emit
for n, (c, e) in COL.items(): flat(MAT[n], c, e)
def target(n): return n if n in COL or n == 'M_Crane_ChargeGlow' else 'M_Crane_Frame'
for o in [o for o in O if o.type == 'MESH']:
    me = o.data; old = [m.name for m in me.materials]; new = []
    for p in me.polygons:
        t = target(old[p.material_index])
        if t not in new: new.append(t)
        p.material_index = new.index(t) + 100
    for p in me.polygons: p.material_index -= 100
    me.materials.clear()
    for t in new: me.materials.append(MAT[t])
for m in list(MAT):
    if m.users == 0: MAT.remove(m)
for im in list(bpy.data.images):
    if im.users == 0: bpy.data.images.remove(im)
# ---------------- numbers, save, export with v12's clips
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
OBJS = kids(O['Crane']); per = {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in OBJS if o.type == 'MESH'}; empt = [n for n, t in per.items() if t == 0]
info = dict(name=NAME, objects=len(OBJS), tris=sum(per.values()), per_object=per, parents={o.name: o.parent.name if o.parent else None for o in OBJS}, materials={o.name: [m.name for m in o.data.materials] for o in OBJS if o.type == 'MESH'},
            uv={o.name: bool(o.data.uv_layers) and any(abs(d.uv[0]) + abs(d.uv[1]) > 1e-6 for d in o.data.uv_layers[0].data) for o in OBJS if o.type == 'MESH'}, pans=PANS, trims=[t[0] for t in TRIMS + A21 if t[0]] + (['Work light (Censer boom and yoke, Lamp_Head, Lamp_Lens) made half size about its hanging point: boom 1.78 -> 0.89 m, head 66 -> 33 cm across. At full size it cut the forearm through the whole walk, and the arm drive, shoulder, back plate, right hip guard and right thigh in the attacks'] if LAMPK != 1.0 else []) if os.environ.get('TRIM', '1') == '1' else [], trim_values=dict(WING_T=WING_T, BAR_Y=BAR_Y, NOCABLE=NOCABLE, PAN0=os.environ['PAN0'], SH_H=SH_H, SH_D=SH_D, WING_A=WING_A, HL0=HL0, HL1=HL1, HR0=HR0, HR1=HR1, LAMPK=LAMPK),
            core=dict(object='Core', tris=per['Core'], materials=[m.name for m in O['Core'].data.materials], pos=[round(v, 3) for v in O['Core'].matrix_world.translation]))
print('PLAY13', info['objects'], 'objects', info['tris'], 'tris', 'empty', empt, 'mats', sorted(m.name for m in MAT)); print('PLAY13 per', {k: per[k] for k in sorted(per)})
json.dump(info, open(os.path.join(WORK, NAME + '.json'), 'w'), indent=1)
for o in O: o.select_set(o in OBJS)
bpy.context.view_layer.objects.active = O['Crane']
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FBXDIR, NAME + '.blend'))
if os.environ.get('NOFBX') != '1':
    bpy.ops.export_scene.fbx(filepath=os.path.join(FBXDIR, NAME + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', mesh_smooth_type='OFF', path_mode='COPY', embed_textures=True,
                             bake_anim=True, bake_anim_use_all_bones=False, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, add_leaf_bones=False)
