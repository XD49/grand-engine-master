"""SHEPHERD-33: the approved brain canister (31b) goes into the real play model, on top of v14b. No redesign: brain31b.py builds it, this file only
  - renames the three textures and writes them beside the FBX (T_Crane_Brain.png, T_Crane_Brain_N.png, T_Crane_BrainGlass.png)
  - calms the frost on the glass a little (CALM=0 gives the 31b glass back, for the before / after)
  - gives the seven parts clean local transforms: children of Body (the head block is part of the body frame; there is no separate head object),
    origin = the middle of the glass = the middle of the hit place, local Z = the canister's axis. No parent-inverse, nothing scaled
  - checks clashes (CHECK=1): the seven parts against every other part, on every frame 402 to 1840
  - saves the .blend, writes the numbers to <work dir>/<NAME>.json, exports the FBX (NOFBX=1 skips it)
  STATE=alive|hit|dead [CALM=0] [CHECK=1] [NOFBX=1] [NAME=PH_ShepherdCrane_s0_v15_play] blender -b <v14b play.blend> -P brain33.py -- <fbx dir> <work dir>
Only STATE=alive is the model. hit and dead are looks the shader makes from the one "alive" number; they are built here only for the check pictures."""
import bpy, sys, os, json, math
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); a_ = sys.argv[sys.argv.index('--') + 1:]; FBXDIR, WORK = a_[0], a_[1]; E = os.environ.get; NAME = E('NAME', 'PH_ShepherdCrane_s0_v15_play')
os.environ['HOOD'] = '1'; os.environ['TEX'] = FBXDIR; os.environ.setdefault('STATE', 'alive'); os.environ.pop('CHECK31', None); CHECK = E('CHECK') == '1'; os.environ['CHECK'] = '0'
src = open(os.path.join(HERE, 'brain31b.py'), encoding='utf-8').read()
for a, b in (("'brain31b_brain_n'", "'T_Crane_Brain_N'"), ("'brain31b_brain'", "'T_Crane_Brain'"), ("'brain31b_glass'", "'T_Crane_BrainGlass'")): assert src.count(a) == 1; src = src.replace(a, b)
if E('CALM', '1') != '0':                                                                # the small polish: softer, lower frost that stays nearer the two rims, and a smooth (not blocky) read of the glass texture
    a = "frost = np.clip((rim + 0.34 * n1 - 0.30) * 1.8, 0, 1) * (0.75 + 0.25 * band(TS, 20, 50, 8))"; assert src.count(a) == 1
    src = src.replace(a, "n1 = band(TS, 2, 6, 7); frost = np.clip((rim + 0.22 * n1 - 0.33) * 1.25, 0, 1) ** 1.3 * (0.88 + 0.12 * band(TS, 10, 24, 8))")
    a = "np.maximum.reduce([frost * 0.92, dirt, scr])"; assert src.count(a) == 1; src = src.replace(a, "np.maximum.reduce([frost * 0.74, dirt, scr])")
    a = "t.image = T_GLASS; t.interpolation = 'Closest'"; assert src.count(a) == 1; src = src.replace(a, "t.image = T_GLASS; t.interpolation = 'Linear'")
sys.argv = sys.argv[:sys.argv.index('--') + 1] + [os.path.join(FBXDIR, NAME + '.blend')]
g = dict(__name__='__main__', __file__=os.path.join(HERE, 'brain31b.py')); exec(compile(src, 'brain31b.py', 'exec'), g)
sc = bpy.context.scene; O = bpy.data.objects; BD = O['Body']; M = g['M']; R = g['R']; H = g['H']; PARTS = ['Brain', 'Brain_Fluid', 'Brain_Base', 'Brain_Glass', 'Brain_Cradle', 'Brain_Wires', 'Brain_WiresIn']
sc.frame_set(790); bpy.context.view_layer.update(); LOC = BD.matrix_world.inverted() @ M; Mi = M.inverted()
for n in PARTS:                                                                          # mesh into canister space, object = the canister's place in Body space
    o = O[n]; assert o.parent == BD; o.data.transform(Mi @ o.matrix_world); o.matrix_parent_inverse = Matrix.Identity(4); o.matrix_basis = LOC.copy(); o.data.update()
bpy.context.view_layer.update()
ntris = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons)
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
OBJS = kids(O['Crane']); per = {o.name: ntris(o) for o in OBJS if o.type == 'MESH'}; q = LOC.to_quaternion(); eu = LOC.to_euler('XYZ')
info = dict(name=NAME, objects=len(OBJS), meshes=len(per), tris=sum(per.values()), brain_tris={n: per[n] for n in PARTS}, brain_added=sum(per[n] for n in PARTS), parent='Body',
            hit_centre_body=[round(x, 4) for x in LOC.translation], hit_size=0.25, glass_radius=R, glass_half_height=H, axis_body=[round(x, 4) for x in (LOC.to_3x3() @ Vector((0, 0, 1)))],
            local_quat_wxyz=[round(x, 5) for x in q], local_euler_xyz_deg=[round(math.degrees(x), 2) for x in eu], hit_centre_world_f790=[round(x, 3) for x in M.translation],
            materials={n: [m.name for m in O[n].data.materials] for n in PARTS}, vertex_colour={n: [c.name for c in O[n].data.color_attributes] for n in PARTS}, uv={n: [u.name for u in O[n].data.uv_layers] for n in PARTS})
print('BRAIN33', json.dumps(info))
if CHECK:
    tree = lambda o, mw: BVHTree.FromPolygons([mw @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons])
    bt = {n: tree(O[n], LOC) for n in PARTS}; others = [o for o in OBJS if o.type == 'MESH' and o.name not in PARTS]; SAMP = (402, 486, 640, 712, 811, 956, 1160, 1250, 1412, 1570, 1640, 1760)
    rel = {}
    for f in SAMP:
        sc.frame_set(f); bpy.context.view_layer.update(); bi = BD.matrix_world.inverted()
        for o in others: rel.setdefault(o.name, []).append(bi @ o.matrix_world)
    def same(ms): return all(max(abs(a - b) for ra, rb in zip(m, ms[0]) for a, b in zip(ra, rb)) < 1e-5 for m in ms)
    static = [o for o in others if same(rel[o.name])]; moving = [o for o in others if o not in static]; print('STATIC to the body', sorted(o.name for o in static)); print('MOVING', sorted(o.name for o in moving))
    hits = {}; gap = {}
    def test(o, mw, f, dist):
        t = tree(o, mw)
        for n in PARTS:
            k = len(t.overlap(bt[n]))
            if k: hits.setdefault((n, o.name), []).append(f)
            if dist:
                d = min(bt[n].find_nearest(mw @ v.co)[3] for v in o.data.vertices); d2 = min(t.find_nearest(LOC @ v.co)[3] for v in O[n].data.vertices); d = min(d, d2)
                key = (n, o.name, 'walk' if 402 <= f <= 570 else 'fight' if f <= 1200 else 'neck clips')
                if d < gap.get(key, (9, 0))[0]: gap[key] = (round(d, 4), f)
    for o in static: test(o, rel[o.name][0], 0, o.name == 'Plate_1_Hood')
    NEAR = {'Neck_1', 'Neck_2', 'Neck_3', 'Neck_Root', 'Lamp_Yoke', 'Lamp_Head', 'Lamp_Lens', 'Forearm', 'Staff', 'Weight', 'Cable_Hoist_Drop_A', 'Cable_Hoist_Drop_B', 'Cable_Hoist_Run', 'UpperArm'}
    for f in range(402, 1841):
        sc.frame_set(f); bpy.context.view_layer.update(); bi = BD.matrix_world.inverted()
        for o in moving: test(o, bi @ o.matrix_world, f, o.name in NEAR)
    info['clash'] = {'%s x %s' % k: (len(v), v[0], v[-1]) for k, v in sorted(hits.items())}; print('CLASH (part x part: frames, first, last; frame 0 = fixed to the body)', info['clash'])
    worst = {}
    for (n, on, ph), v in gap.items():
        k = (on, ph)
        if v[0] < worst.get(k, (9, 0, ''))[0]: worst[k] = (v[0], v[1], n)
    info['gap'] = {'%s, %s' % k: v for k, v in sorted(worst.items())}; print('GAP m (nearest brain part, frame)', info['gap'])
    sc.frame_set(790)
json.dump(info, open(os.path.join(WORK, NAME + ('' if g['STATE'] == 'alive' else '_' + g['STATE']) + '.json'), 'w'), indent=1)
for o in O: o.select_set(o in OBJS)
bpy.context.view_layer.objects.active = O['Crane']; sc.frame_set(0)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FBXDIR, NAME + '.blend')); print('SAVED', NAME, info['objects'], 'objects', info['tris'], 'tris')
if E('NOFBX') != '1':
    bpy.ops.export_scene.fbx(filepath=os.path.join(FBXDIR, NAME + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', mesh_smooth_type='OFF', path_mode='COPY', embed_textures=True,
                             bake_anim=True, bake_anim_use_all_bones=False, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, add_leaf_bones=False)
    print('FBX', NAME)
