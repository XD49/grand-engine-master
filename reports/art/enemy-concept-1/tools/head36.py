"""SHEPHERD-36: the real play model v16 = v15 with the canister square to the head (reading B), the new mount, and cowl 2 SHORT as Plate_1_Hood.
Runs head35.py (DES=2) with three changes from my own weak points:
  WIN=1 (default)  the front lip becomes a low wide window cut in the front face; the corner faces and the sides run straight down to the foot plate. A box standing on its mount, not a brim. WIN=0 gives the 35 cowl back (before / after).
  the five outer wires are spread: each leaves the cowl at its own height, makes its own loop and lands at its own place on the clamp bar
  EXPORT=1 saves <fbx dir>/<NAME>.blend and exports <NAME>.fbx with the same settings as v15 (brain33.py)
  [WIN=0] [CHECK=1] [FR=a-b,..] [EXPORT=1] [NAME=PH_ShepherdCrane_s0_v16_play] blender -b <v15 play.blend> -P head36.py -- <work dir> [<fbx dir>]"""
import os, sys, json
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ['DES'] = '2'; s = open(os.path.join(HERE, 'head35.py'), encoding='utf-8').read()
def rep(a, b):
    global s; assert s.count(a) == 1, a; s = s.replace(a, b)
rep("HERE = os.path.dirname(os.path.abspath(__file__));", "HERE = %r;" % HERE)
if os.environ.get('WIN', '1') == '1':
    rep("cuts.append(solid('g', [lp(x, y, z) for x in (-0.6, 0.6) for (y, z) in ((-0.6, -0.6), (-0.6, lip), (-0.07, lip), (0.24, -0.6))]))",
        "cuts.append(solid('g', [lp(x, y, z) for x in (-0.138, 0.138) for y in (-0.6, -0.10) for z in (-0.6, lip)]))")
rep("outer = solid('o', shell(0, yr, ZT)); cuts = [solid('i', shell(th, 0.9, -0.7))]", "outer = solid('o', shell(0, yr, ZT + 0.002)); cuts = [solid('i', shell(th, 0.9, -0.7))]")          # the cowl stands 2 mm off the foot plate: no shared faces
i = s.index("for a, x in ((30, 0.12)"); j = s.index("finish(o, bm)", i)
s = s[:i] + """for a, x, rise, hl in ((30, 0.13, 0.050, -0.322), (60, 0.065, 0.005, -0.356), (90, 0.0, 0.075, -0.322), (120, -0.065, 0.020, -0.356), (150, -0.13, 0.055, -0.322)):
    p0 = Vector((0.07 * math.cos(math.radians(a)), 0.07 * math.sin(math.radians(a)), 0.150)); p1 = p0 + Vector((0, 0.03, top - th - 0.172)); p2 = Vector((x * 0.9, 0.215, top - th - 0.075 + rise * 0.3)); c2 = p2 + Vector((0, -0.08, 0.015))
    p3 = L(x, hl, -0.045); cm = (p2 + p3) / 2 + Vector((0, 0.02, 0.03 + rise * 2))
    tube(bm, [p0 * (1 - u) ** 3 + p1 * 3 * u * (1 - u) ** 2 + c2 * 3 * u * u * (1 - u) + p2 * u ** 3 for u in (0, 0.3, 0.65, 1)] + [p2 * (1 - u) ** 2 + cm * 2 * u * (1 - u) + p3 * u * u for u in (0.25, 0.5, 0.75, 1)], 0.008)
""" + s[j:]
exec(compile(s, 'head35.py', 'exec'))
# ---- what the note needs: the cowl's hit box and the place for the glow, in Body space
bb = [Mi @ (Mh @ v.co) for v in hd.data.vertices]; lo = Vector([min(p[k] for p in bb) for k in range(3)]); hi = Vector([max(p[k] for p in bb) for k in range(3)])
note = dict(cowl_box_centre_body=[round(x, 4) for x in M @ ((lo + hi) / 2)], cowl_box_size_xyz=[round(x, 3) for x in (hi - lo)], cowl_box_rot_euler_xyz_deg=[round(math.degrees(x), 2) for x in M.to_euler('XYZ')],
            glow_place_body=[round(x, 4) for x in M @ Vector((0, -0.13, -0.125))], glow_place_canister_local=[0, -0.13, -0.125], hit_centre_body=[round(x, 4) for x in M.translation], hit_facing_body=[round(x, 4) for x in M.to_3x3() @ Vector((0, -1, 0))],
            hood_local_origin=[round(x, 4) for x in hd.matrix_local.translation], wires_tris=ntris(O['Brain_Wires']), cradle_tris=ntris(O['Brain_Cradle']), hood_tris=ntris(hd))
print('HEAD36', json.dumps(note)); argv = sys.argv[sys.argv.index('--') + 1:]; json.dump(note, open(os.path.join(argv[0], 'note36.json'), 'w'), indent=1)
if os.environ.get('EXPORT') == '1':
    NAME = os.environ.get('NAME', 'PH_ShepherdCrane_s0_v16_play'); FBXDIR = argv[1]
    def kids(o): return [o] + [k for c in o.children for k in kids(c)]
    OBJS = kids(O['Crane'])
    for o in O: o.select_set(o in OBJS)
    bpy.context.view_layer.objects.active = O['Crane']; sc.frame_set(0)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FBXDIR, NAME + '.blend')); print('SAVED', NAME, len(OBJS), 'objects', sum(ntris(o) for o in OBJS if o.type == 'MESH'), 'tris')
    bpy.ops.export_scene.fbx(filepath=os.path.join(FBXDIR, NAME + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', mesh_smooth_type='OFF', path_mode='COPY', embed_textures=True,
                             bake_anim=True, bake_anim_use_all_bones=False, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, add_leaf_bones=False)
    print('FBX', NAME)
