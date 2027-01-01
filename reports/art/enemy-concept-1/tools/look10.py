"""SHEPHERD-10: look at a Crane .blend (v01 or v02) in the approved day look: hazy sun, our 19 m fog, snow, the player for scale.
  blender -b <file.blend> -P look10.py -- <outdir> <prefix> check|stills|clip
check = no fog, close, plates on and off (to hunt faults). stills = the two phone views. clip = walk, wind-up, swing, plant, hammer."""
import bpy, bmesh, sys, os, math, random
from mathutils import Vector, Matrix
argv = sys.argv[sys.argv.index('--') + 1:]; OUT, PRE, MODE = argv[0], argv[1], argv[2]; os.makedirs(OUT, exist_ok=True)
STEP = int(argv[3]) if len(argv) > 3 else 1
for _im in bpy.data.images:                                     # SHEPHERD-12: try another paint on the same model (env ARMOUR_TEX / YELLOW_TEX = a png path)
    for _k, _e in (('T_Crane_Armour', 'ARMOUR_TEX'), ('T_Crane_Yellow', 'YELLOW_TEX')):
        if _im.name.startswith(_k) and os.environ.get(_e): _im.filepath = os.environ[_e]; _im.reload()
_HIDE = [x for x in os.environ.get('HIDE', '').split(',') if x]                      # SHEPHERD-17: plates shot off
R = math.radians; scene = bpy.context.scene; coll = scene.collection; OBJ = {o.name: o for o in bpy.data.objects}
FOGLEN = 1e6 if MODE == 'check' else float(os.environ.get('FOG', 42.0)); FOG = tuple(((c / 255) ** 2.2) for c in (203, 207, 214))
try: scene.render.engine = 'BLENDER_EEVEE'
except Exception: scene.render.engine = 'BLENDER_EEVEE_NEXT'
scene.view_settings.view_transform = 'Standard'; scene.render.image_settings.file_format = 'PNG'; scene.render.image_settings.color_mode = 'RGB'
world = bpy.data.worlds.new('w'); scene.world = world; world.use_nodes = True; bg = world.node_tree.nodes['Background']; bg.inputs[0].default_value = (*FOG, 1); bg.inputs[1].default_value = 1.0
def plain(name, col):
    m = bpy.data.materials.new(name); m.use_nodes = True; s = m.node_tree.nodes['Principled BSDF']; s.inputs['Base Color'].default_value = (*col, 1); s.inputs['Roughness'].default_value = 1.0; return m
bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=1, y_segments=1, size=300); me = bpy.data.meshes.new('ground'); bm.to_mesh(me); bm.free(); gnd = bpy.data.objects.new('ground', me); me.materials.append(plain('snow', (0.80, 0.82, 0.86))); coll.objects.link(gnd)
bm = bmesh.new()
for c_, s_ in (((0, 0, 0.45), (0.40, 0.28, 0.9)), ((0, 0, 1.20), (0.52, 0.32, 0.62)), ((0, 0, 1.66), (0.22, 0.22, 0.26))): bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation(c_) @ Matrix.Diagonal((*s_, 1)))
me = bpy.data.meshes.new('man'); bm.to_mesh(me); bm.free(); man = bpy.data.objects.new('man', me); me.materials.append(plain('man', (0.05, 0.045, 0.04))); coll.objects.link(man)
def fogwrap(m, k=1.0):
    nt = m.node_tree; N = nt.nodes.new; L = nt.links.new; out = [n for n in nt.nodes if n.type == 'OUTPUT_MATERIAL'][0]; src = out.inputs['Surface'].links[0].from_socket
    mix = N('ShaderNodeMixShader'); em = N('ShaderNodeEmission'); em.inputs[0].default_value = (*FOG, 1); cd = N('ShaderNodeCameraData'); m1 = N('ShaderNodeMath'); m1.operation = 'MULTIPLY'; m1.inputs[1].default_value = -k / FOGLEN
    m2 = N('ShaderNodeMath'); m2.operation = 'EXPONENT'; m3 = N('ShaderNodeMath'); m3.operation = 'SUBTRACT'; m3.inputs[0].default_value = 1.0
    L(cd.outputs['View Distance'], m1.inputs[0]); L(m1.outputs[0], m2.inputs[0]); L(m2.outputs[0], m3.inputs[1]); L(m3.outputs[0], mix.inputs[0]); L(src, mix.inputs[1]); L(em.outputs[0], mix.inputs[2]); L(mix.outputs[0], out.inputs['Surface'])
for m in bpy.data.materials:
    if m.use_nodes and m.node_tree and any(n.type == 'OUTPUT_MATERIAL' for n in m.node_tree.nodes): fogwrap(m, 0.5 if any(x in m.name for x in ('Core', 'Glow', 'Fire')) else 1.0)
# ------------------------------------------------------------------ the EMITS, drawn by hand here (in the game they are effects at the Emit_ empties)
HAS = 'Emit_Core' in OBJ
def fxmat(name, col, emit, soft):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; N = nt.nodes.new; L = nt.links.new; out = [n for n in nt.nodes if n.type == 'OUTPUT_MATERIAL'][0]
    em = N('ShaderNodeEmission'); em.inputs[0].default_value = (*col, 1); em.inputs[1].default_value = emit; tr = N('ShaderNodeBsdfTransparent'); mix = N('ShaderNodeMixShader'); oi = N('ShaderNodeObjectInfo')
    if soft:
        lw = N('ShaderNodeLayerWeight'); lw.inputs[0].default_value = 0.35; inv = N('ShaderNodeMath'); inv.operation = 'SUBTRACT'; inv.inputs[0].default_value = 1.0; mu = N('ShaderNodeMath'); mu.operation = 'MULTIPLY'
        L(lw.outputs['Facing'], inv.inputs[1]); L(inv.outputs[0], mu.inputs[0]); L(oi.outputs['Alpha'], mu.inputs[1]); L(mu.outputs[0], mix.inputs[0])
    else: L(oi.outputs['Alpha'], mix.inputs[0])
    L(tr.outputs[0], mix.inputs[1]); L(em.outputs[0], mix.inputs[2]); L(mix.outputs[0], out.inputs['Surface'])
    try: m.surface_render_method = 'BLENDED'
    except Exception: m.blend_method = 'BLEND'
    return m
def pool(name, n, m, sub):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1.0); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(m)
    for p in me.polygons: p.use_smooth = True
    out = []
    for i in range(n): o = bpy.data.objects.new('%s_%d' % (name, i), me); o.scale = (0, 0, 0); o.visible_shadow = False; coll.objects.link(o); out.append(o)
    return out
if HAS:
    SMOKE = pool('smoke', 44, fxmat('fx_smoke', (0.012, 0.011, 0.010), 1.0, True), 2); SPARK = pool('spark', 70, fxmat('fx_spark', (1.0, 0.50, 0.10), 2.6, False), 1)
    glow = bpy.data.objects.new('coreglow', bpy.data.lights.new('coreglow', 'POINT')); glow.data.color = (1.0, 0.16, 0.04); glow.data.energy = 260; glow.data.shadow_soft_size = 0.3; coll.objects.link(glow); glow.parent = OBJ['Emit_Core']
    CORE = bpy.data.materials['M_Crane_Core'].node_tree.nodes['Principled BSDF'].inputs['Emission Strength']
def wpos(n): return OBJ[n].matrix_world.translation.copy()
def put(objs, parts):
    for o, p in zip(objs, parts + [None] * len(objs)):
        if p is None: o.scale = (0, 0, 0)
        else: o.location = p['p']; o.scale = (p['r'],) * 3; o.color = (1, 1, 1, p['a'])
def fx_still(work_arm=True):
    """one frozen moment of the pick: black smoke from the walk drive's stack, sparks from the arm drive's gear"""
    if not HAS: return
    bpy.context.view_layer.update(); rnd = random.Random(5); E = wpos('Emit_WalkDrive'); A = wpos('Emit_ArmDrive')
    put(SMOKE, [dict(p=E + Vector((rnd.uniform(-0.05, 0.05) * k, 0.07 * k + 0.018 * k * k, 0.05 + 0.30 * k - 0.010 * k * k)), r=0.13 + 0.075 * k, a=max(0.0, 0.95 - 0.10 * k)) for k in range(9)])
    put(SPARK, [dict(p=A + Vector((rnd.uniform(-0.25, 0.25), rnd.uniform(-0.55, 0.15), -abs(rnd.gauss(0, 0.45)))), r=rnd.uniform(0.02, 0.04), a=1.0) for k in range(22)] if work_arm else [])
sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); sun.data.energy = 3.2 if MODE == 'check' else 2.2; sun.data.angle = R(40); sun.rotation_euler = (R(58), 0, R(-140)); coll.objects.link(sun)
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); coll.objects.link(cam); scene.camera = cam; cam.data.clip_end = 500
mover = bpy.data.objects.new('Mover', None); coll.objects.link(mover); OBJ['Crane'].parent = mover
def view(az, dist, aim, h, lens=50):
    a = R(az); cam.data.lens = lens; cam.location = (aim[0] + dist * math.sin(a), aim[1] - dist * math.cos(a), h); cam.rotation_euler = (Vector(aim) - cam.location).to_track_quat('-Z', 'Y').to_euler()
def shot(name, f, res, off=()):
    scene.frame_set(f); fx_still()
    for n, o in OBJ.items(): o.hide_render = any(n.startswith(x) for x in off) or n in _HIDE
    scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = os.path.join(OUT, name + '.png'); bpy.ops.render.render(write_still=True)
if MODE == 'check':
    man.location = (30, 30, 0)
    for nm, az, d, aim, h, f in (('fl', 40, 8.5, (0, -0.6, 2.6), 2.8, 0), ('fr', -40, 8.5, (-0.4, -0.8, 2.8), 2.8, 0), ('right', -88, 9.5, (0, -0.6, 2.8), 2.6, 0), ('left', 88, 8.0, (0, -0.3, 2.3), 2.2, 0), ('back', 165, 9.0, (0, 0, 2.6), 3.2, 0),
                                 ('legs', 60, 5.0, (0.3, 0.1, 1.1), 1.3, 30), ('arm', -60, 6.5, (-1.0, -1.8, 4.0), 4.2, 0), ('plant', -55, 10.5, (-0.6, -1.2, 3.0), 3.0, 183), ('plantL', 70, 10.5, (0, -1.0, 3.0), 2.6, 183), ('gap', 12, 6.0, (0.1, -0.4, 2.7), 2.4, 0)):
        view(az, d, aim, h); shot('%s_chk_%s' % (PRE, nm), f, (1100, 1100))
        if nm in ('fl', 'right', 'left', 'plant'): shot('%s_chk_%s_off' % (PRE, nm), f, (1100, 1100), off=('Plate_',))
elif MODE == 'fit':                                            # close looks at what the terrain order changed: forked thigh, forked heel, drag shoe, slim shoulder stack, the heavy walk
    man.location = (30, 30, 0)
    for nm, az, d, aim, h, f in (('legsF', 25, 5.2, (0.1, 0.1, 1.0), 1.2, 0), ('legsB', 150, 5.2, (0.1, 0.2, 1.0), 1.5, 0), ('legsR', -80, 5.5, (0, 0.2, 1.0), 1.0, 0), ('shoe', -70, 3.6, (-1.55, 2.7, 0.35), 0.7, 0), ('shoeU', -100, 3.2, (-1.55, 2.6, 0.3), 0.12, 0),
                                 ('shoulder', -20, 5.0, (-1.2, -0.9, 3.1), 3.3, 0), ('hw_fall', -80, 15.0, (0, 0.8, 2.7), 2.0, 242), ('hw_lift', -80, 15.0, (0, 0.8, 2.7), 2.0, 272), ('hw_fallL', 70, 9.0, (0, 0, 2.2), 2.0, 284)):
        view(az, d, aim, h); shot('%s_fit_%s' % (PRE, nm), f, (900, 900))
elif MODE == 'step':                                           # what the game will do, posed by hand: left foot on a 1 m block, the staff's shoe on a 1 m bump, then in a 1 m dip
    man.location = (2.6, -2.2, 0); scene.frame_set(0)
    for o in bpy.data.objects: o.animation_data_clear()
    U = bpy.context.view_layer.update; U(); P_ = lambda n: OBJ[n].matrix_world.translation.copy(); ang = lambda v: math.atan2(v.z, v.y)
    rock = plain('rock', (0.16, 0.17, 0.19)); fogwrap(rock)
    def block(x0, x1, y0, y1, z0, z1):
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2)) @ Matrix.Diagonal((x1 - x0, y1 - y0, z1 - z0, 1)))
        me = bpy.data.meshes.new('blk'); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new('blk', me); me.materials.append(rock); coll.objects.link(o); return o
    T, S, F = OBJ['Thigh_L'], OBJ['Shin_L'], OBJ['Foot_L']; P, K, A = P_('Thigh_L'), P_('Shin_L'), P_('Foot_L'); a, b = (K - P).length, (A - K).length
    Q = Vector((A.x, A.y - 0.5, A.z + 1.0)); d = (Q - P).length; side = 1 if (K - P).cross(A - P).x > 0 else -1
    th = ang(Q - P) - side * math.acos((a * a + d * d - b * b) / (2 * a * d)); Kn = P + Vector((0, a * math.cos(th), a * math.sin(th))); dT = th - ang(K - P); dS = ang(Q - Kn) - ang(A - K)
    T.rotation_euler.x += dT; S.rotation_euler.x += dS - dT; F.rotation_euler.x -= dS; U()
    block(A.x - 0.55, A.x + 0.75, Q.y - 1.6, Q.y + 0.75, 0, 1.0)
    G = P_('Staff'); gl = 6.0; r0 = OBJ['Staff'].rotation_euler.x; a0 = -math.asin(G.z / gl)
    def staff(dz): a1 = -math.asin((G.z - dz) / gl); OBJ['Staff'].rotation_euler.x = r0 + (a1 - a0); U(); return G.y + gl * math.cos(a1), math.degrees(a1 - a0)
    y1, d1 = staff(1.0); bl = block(G.x - 0.9, G.x + 0.9, y1 - 1.3, y1 + 1.5, 0, 1.0); print('STAFF UP 1 m: turn', round(d1, 1))
    view(-62, 17.5, (0.2, 1.4, 2.5), 2.4); shot(PRE + '_step_up', 0, (1400, 1000))
    mp = tuple(man.location); man.location = (30, 30, 0); view(82, 7.5, (0.6, -0.3, 1.5), 1.7); shot(PRE + '_step_leg', 0, (1000, 1000)); man.location = mp
    view(-75, 5.0, (G.x, y1 - 0.2, 1.1), 1.5); shot(PRE + '_step_shoe', 0, (1000, 1000))
    y2, d2 = staff(-1.0); print('STAFF DOWN 1 m: turn', round(d2, 1))
elif MODE == 'close':                                          # v03: close looks at the armour with its markings, and at each drive with its cover on and off
    man.location = (30, 30, 0)
    for nm, az, d, aim, h, f, off in (('armourF', 28, 4.6, (0.1, -0.75, 2.45), 2.5, 0, ()), ('armourB', 150, 5.2, (0.1, 0.0, 2.7), 3.3, 0, ()), ('walk', 75, 4.4, (0.9, 0.0, 1.75), 1.9, 0, ()), ('walk_off', 75, 4.4, (0.9, 0.0, 1.75), 1.9, 0, ('Plate_7',)),
                                      ('arm', -72, 4.6, (-0.9, -1.0, 3.1), 3.0, 0, ()), ('arm_off', -72, 4.6, (-0.9, -1.0, 3.1), 3.0, 0, ('Plate_6',)), ('armF', -28, 5.4, (-0.6, -0.9, 2.9), 2.9, 0, ())):
        view(az, d, aim, h); shot('%s_close_%s' % (PRE, nm), f, (1000, 1000), off=off)
elif MODE == 'ab':                                             # SHEPHERD-13: the armour's SHAPE: three-quarter, the front from where the player stands, the back, the left side
    man.location = (3.3, 0.8, 0); man.rotation_euler = (0, 0, R(20)); view(38, 12.6, (0.3, 0.1, 2.75), 2.2); shot(PRE + '_tq', 0, (860, 1100)); man.location = (30, 30, 0)
    for nm, az, d, aim, h in (('front', 12, 5.6, (0.55, 0.0, 2.55), 1.3), ('back', 150, 5.2, (0.1, 0.0, 2.7), 3.3), ('left', 78, 5.6, (0.5, 0.0, 2.3), 2.0), ('right', -62, 6.2, (-0.5, -0.8, 2.6), 2.6)):
        view(az, d, aim, h); shot('%s_%s' % (PRE, nm), 0, (900, 900))
elif MODE == 'body':                                           # SHEPHERD-14: the body's small systems. One full look with a 1.8 m figure, then close looks: legs (figure beside the foot), the arm, the staff head, the back
    man.location = (2.2, 1.9, 0); man.rotation_euler = (0, 0, R(20)); view(40, 12.4, (0.3, 0.1, 2.75), 2.2); shot(PRE + '_tq', 0, (1000, 1280))
    man.location = (1.0, 1.75, 0); view(62, 5.4, (0.25, 0.3, 1.25), 1.5); shot(PRE + '_legs', 0, (1000, 1000)); man.location = (30, 30, 0)
    man.location = (-0.2, -2.6, 0); view(-95, 6.0, (0.1, -0.6, 1.5), 1.6); shot(PRE + '_rleg', 0, (900, 900)); man.location = (30, 30, 0)
    for nm, az, d, aim, h in (('arm', -78, 8.5, (1.7, -1.1, 3.9), 3.0), ('armin', 60, 8.5, (1.7, -0.6, 3.9), 2.6), ('back', 150, 5.2, (0.1, 0.0, 2.7), 3.3), ('left', 78, 5.6, (0.5, 0.0, 2.3), 2.0)):
        view(az, d, aim, h); shot('%s_%s' % (PRE, nm), 0, (900, 900))
elif MODE == 'dist':                                           # SHEPHERD-16b: the whole machine from where the player fights, 12 m and 20 m away (run with env FOG=19, the game's fog)
    man.location = (2.4, -1.0, 0)
    for d_ in (12, 20): view(28, d_, (0.2, 0.0, 3.3), 1.7, lens=40); shot('%s_d%d' % (PRE, d_), 0, (900, 900))
elif MODE == 'faith':                                          # SHEPHERD-12: one paint scheme: the three-quarter view, a close one, and far off in the game's own 19 m fog (run that one with env FOG=19)
    if os.environ.get('CLOTH'):                                # mock-up only: strips of old cloth hung from the breastplate and the hip guard (not in the model)
        bpy.context.view_layer.update(); cl = plain('cloth', (0.13, 0.115, 0.10)); fogwrap(cl); bm = bmesh.new(); rnd = random.Random(2)
        for nm, n_, wd, ln_ in (('Plate_2_BodyFront', 2, 0.30, 0.85), ('Plate_7_HipGuardLeft', 1, 0.34, 0.75)):
            o = OBJ[nm]; pts = sorted((o.matrix_world @ v.co for v in o.data.vertices), key=lambda q: q.z)[:6]; c = sum(pts, Vector()) / len(pts); ax = Vector((1, 0, 0)) if nm.endswith('Front') else Vector((0, 1, 0)); out = Vector((0, -0.05, 0)) if nm.endswith('Front') else Vector((0.05, 0, 0))
            for i in range(n_):
                p = c + ax * (i - (n_ - 1) / 2) * wd * 1.25 + out; L_ = ln_ * rnd.uniform(0.6, 1.0); sw = out * rnd.uniform(0.5, 3.0)
                vs = [bm.verts.new(q) for q in (p - ax * wd / 2 + Vector((0, 0, 0.30)), p + ax * wd / 2 + Vector((0, 0, 0.30)), p + ax * wd * 0.5 + sw - Vector((0, 0, L_ * 0.5)), p - ax * wd * 0.45 + sw - Vector((0, 0, L_ * 0.55)), p + ax * wd * 0.35 + sw * 1.5 - Vector((0, 0, L_ * 0.93)), p - ax * wd * 0.3 + sw * 1.5 - Vector((0, 0, L_)))]
                bm.faces.new((vs[0], vs[1], vs[2], vs[3])); bm.faces.new((vs[3], vs[2], vs[4], vs[5]))
        me = bpy.data.meshes.new('cloth'); bm.to_mesh(me); bm.free(); me.materials.append(cl); coll.objects.link(bpy.data.objects.new('cloth', me))
    if FOGLEN < 30: man.location = (3.3, 0.8, 0); view(38, 26.0, (0.5, 0.1, 3.0), 2.0, lens=70); shot(PRE + '_far', 0, (700, 900))
    else:
        man.location = (3.3, 0.8, 0); man.rotation_euler = (0, 0, R(20)); view(38, 12.6, (0.3, 0.1, 2.75), 2.2); shot(PRE + '_tq', 0, (860, 1100))
        man.location = (30, 30, 0); view(28, 4.6, (0.1, -0.75, 2.45), 2.5); shot(PRE + '_closeF', 0, (900, 900)); view(-60, 6.2, (-0.5, -0.8, 2.6), 2.6); shot(PRE + '_closeR', 0, (900, 900))
elif MODE == 'seq':                                            # SHEPHERD-12: the whole act (heavy walk, wind-up, swing, plant, hammer) for any version, frames read from its json (env RIGJSON). Half a screen wide: two versions go side by side.
    import json as _j
    J = _j.load(open(os.environ['RIGJSON'])); CL = {c['name']: (c['first'], c['last']) for c in J['clips']}; E = J.get('events') or dict(staff_plant=127, weight_starts_up=161, weight_starts_down=190, footfall_left=242, footfall_right=284, walk_speed_m_s=1.8 / 84)
    SL = 2 if 'events' in J else 1; TOTAL = int(os.environ.get('TOTAL', 0)); PARTS, PART = int(os.environ.get('PARTS', 1)), int(os.environ.get('PART', 0))
    man.location = (0.3, -4.3, 0); random.seed(3); (W0, W1), (U0, U1), (S0, S1), (H0, H1) = CL['WalkHeavy'], CL['WindUp'], CL['SwingPlant'], CL['HammerLoop']; PL = E['staff_plant']; NX = 8 * SL
    def snap(f): scene.frame_set(f); return {n: (o.location.copy(), o.rotation_euler.x) for n, o in OBJ.items()}
    A_ = snap(W1)
    for k in range(NX):                                        # the pose pops between the walk and the wind-up: cross-fade, as the game will (spare frames 900+ of this open file only)
        B_ = snap(U0 + k); w = (k + 1) / (NX + 1.0); w = w * w * (3 - 2 * w)
        for n, o in OBJ.items():
            if n not in A_ or o.animation_data is None: continue
            d = (B_[n][1] - A_[n][1] + math.pi) % (2 * math.pi) - math.pi; o.location = A_[n][0].lerp(B_[n][0], w); o.rotation_euler.x = A_[n][1] + d * w
            o.keyframe_insert('location', frame=900 + k); o.keyframe_insert('rotation_euler', frame=900 + k)
    walk = list(range(W0, W1)) + [W0]; nw = len(walk); SPD = E['walk_speed_m_s'] / 24.0; loop = [H1] * 3 + list(range(H0 + 1, H1 + 1))
    seq = walk + [900 + k for k in range(NX)] + list(range(U0 + NX, U1 + 1)) + list(range(S0, PL + 1)) + [PL] * 4 + list(range(PL + 1, S1 + 1)) + [H0] * 3 + list(range(H0 + 1, H1 + 1)) + loop + [H1] * 3 + list(range(H0 + 1, H0 + int((H1 - H0) * 0.7)))
    while len(seq) < TOTAL: seq += loop
    if TOTAL: seq = seq[:TOTAL]
    print('SEQ LEN', len(seq), 'walk', nw)
    hits = {}
    for i, f in enumerate(seq):
        if f == PL and seq[i - 1] != PL: hits[i] = 0.16
        if f in (H0, H1) and seq[i - 1] != f and i > nw: hits[i] = 0.10
        if f in (E['footfall_left'], E['footfall_right']): hits[i] = 0.05
    scene.render.resolution_x, scene.render.resolution_y = 640, 720; amp = 0.0; PUF = []; SPK = []; FF = [E['footfall_left'] + k for k in range(4)] + [E['footfall_right'] + k for k in range(4)]
    for i, f in enumerate(seq):
        mover.location = (0, max(0.0, (nw - 1 - i) * SPD), 0); scene.frame_set(f)
        bpy.context.view_layer.update(); Ew = wpos('Emit_WalkDrive'); Aw = wpos('Emit_ArmDrive'); walking = i < nw
        if f in FF: PUF.append(dict(p=Ew.copy(), v=Vector((random.uniform(-0.008, 0.008), 0.016, 0.055)), r0=0.17, a0=0.95, age=0, life=60))
        elif i % (5 if walking else 11) == 0: PUF.append(dict(p=Ew.copy(), v=Vector((random.uniform(-0.005, 0.005), 0.010, 0.035)), r0=0.09, a0=0.55, age=0, life=42))
        ns = 14 if (i in hits and hits[i] > 0.06) else 2 if (U0 <= f <= U1 or f >= 900) and i % SL == 0 else 1 if (E['weight_starts_up'] <= f <= E['weight_starts_down'] and seq[i - 1] != f and i % SL == 0) else 0
        for _ in range(ns): SPK.append(dict(p=Aw + Vector((random.uniform(-0.2, 0.2), random.uniform(-0.3, 0.1), 0)), v=Vector((random.uniform(-0.05, 0.05), random.uniform(-0.09, 0.03), random.uniform(-0.02, 0.07))), age=0, life=random.randint(9, 18)))
        for q in PUF: q['p'] += q['v']; q['v'] *= 0.975; q['age'] += 1; q['r'] = q['r0'] + 0.011 * q['age']; q['a'] = q['a0'] * (1 - q['age'] / q['life'])
        for q in SPK: q['v'].z -= 0.011; q['p'] += q['v']; q['age'] += 1; q['r'] = 0.032; q['a'] = 1.0
        PUF[:] = [q for q in PUF if q['age'] < q['life']][-len(SMOKE):]; SPK[:] = [q for q in SPK if q['age'] < q['life'] and q['p'].z > 0.02][-len(SPARK):]
        put(SMOKE, PUF); put(SPARK, SPK); k = 0.72 + 0.28 * math.sin(i * 2 * math.pi / 36); CORE.default_value = 1.9 * k; glow.data.energy = 300 * k
        amp = max(amp * 0.80, hits.get(i, 0.0)); view(-52, 13.5, (-0.6, -0.6, 4.7), 2.1, lens=42); cam.location.z += amp * random.uniform(-1, 1); cam.location.x += amp * 0.5 * random.uniform(-1, 1)
        if i % PARTS != PART or (STEP > 1 and i % STEP): continue
        scene.render.filepath = os.path.join(OUT, '%s_%04d.png' % (PRE, i)); bpy.ops.render.render(write_still=True)
elif MODE == 'combo':                                          # SHEPHERD-15: the three-swing combo. env FRAMES "a-b", CAM player|side|top, RES "w,h". A 1.8 m figure stands 6 m in front.
    a_, b_ = [int(x) for x in os.environ['FRAMES'].split('-')]; CAMN = os.environ.get('CAM', 'player'); scene.render.resolution_x, scene.render.resolution_y = [int(x) for x in os.environ.get('RES', '960,720').split(',')]
    man.location = (0.0, -float(os.environ.get('MAN', 6.0)), 0); NEAR = 'MAN' in os.environ; GK = None
    if os.environ.get('RIGJSON'):
        import json as _j
        _J = _j.load(open(os.environ['RIGJSON'])); _C = {c['name']: (c['first'], c['last']) for c in _J['clips']}; GK = _J['combo'].get('core_glow_combo_time'); OFF = _J['combo'].get('combo_frame_of')
        def glowat(f):
            n = [k for k, (p, q) in _C.items() if p <= f <= q][0]
            if n not in OFF: return 1.0 + 2.0 * (f - _C[n][0]) / (_C[n][1] - _C[n][0])
            t = f - OFF[n]
            for (t0, v0), (t1, v1) in zip(GK, GK[1:]):
                if t <= t1: return v0 + (v1 - v0) * (t - t0) / (t1 - t0)
            return GK[-1][1]
    for i, f in enumerate(range(a_, b_ + 1)):
        if STEP > 1 and i % STEP: continue
        scene.frame_set(f); fx_still(False)
        if GK and HAS: g = glowat(f); CORE.default_value = 1.9 * g; glow.data.energy = 300 * g
        if CAMN == 'player' and NEAR: view(12, 14.0, (0, -0.5, 4.2), 2.4, lens=26)
        elif CAMN == 'top' and NEAR: cam.data.lens = 24; cam.location = (0, -1.5, 13); cam.rotation_euler = (0, 0, 0)
        elif CAMN == 'player': view(12, 17.0, (0, -0.5, 3.6), 2.6, lens=30)
        elif CAMN == 'waist': view(float(os.environ.get('AZ', 25)), 7.5, (0, 0, 2.3), 2.0, lens=35)
        elif CAMN == 'side': view(-90, 22.0, (0, -2.0, 3.6), 3.0, lens=30)
        else: cam.data.lens = 24; cam.location = (0, -2.5, 17); cam.rotation_euler = (0, 0, 0)
        scene.render.filepath = os.path.join(OUT, '%s_%04d.png' % (PRE, f)); bpy.ops.render.render(write_still=True)
elif MODE == 'stills':
    man.location = (3.3, 0.8, 0); man.rotation_euler = (0, 0, R(20))
    view(38, 12.0, (0.5, 0.1, 2.55), 2.2); shot(PRE + '_look_tq', 0, (1100, 1100))
    man.location = (-2.6, -3.0, 0)
    view(-86, 15.0, (0, 1.0, 2.7), 2.0); shot(PRE + '_look_right', 0, (1100, 1100))
    view(-86, 13.0, (0, -0.8, 3.0), 2.0); shot(PRE + '_look_right_planted', 183, (1100, 1100))
elif MODE == 'cmp':                                            # one wide strip of the walk, seen from its right: v01 plays Walk at 0.75 m/s, v02 plays WalkHeavy at 0.51 m/s
    man.location = (-2.2, -4.6, 0); scene.render.resolution_x, scene.render.resolution_y = 1280, 360; random.seed(3); PUF = []
    F0, N, SPD = (230, 84, 1.8 / 84) if HAS else (2, 58, 1.8 / 58)
    for i in range(168):
        if STEP > 1 and i % STEP: continue
        f = F0 + i % N; mover.location = (0, 4.2 - i * SPD, 0); scene.frame_set(f)
        if HAS:
            bpy.context.view_layer.update(); E = wpos('Emit_WalkDrive')
            if f in (242, 243, 244, 245, 284, 285, 286, 287): PUF.append(dict(p=E.copy(), v=Vector((random.uniform(-0.008, 0.008), 0.016, 0.055)), r0=0.17, a0=0.95, age=0, life=60))
            elif i % 6 == 0: PUF.append(dict(p=E.copy(), v=Vector((random.uniform(-0.005, 0.005), 0.010, 0.035)), r0=0.09, a0=0.55, age=0, life=42))
            for q in PUF: q['p'] += q['v']; q['v'] *= 0.975; q['age'] += 1; q['r'] = q['r0'] + 0.011 * q['age']; q['a'] = q['a0'] * (1 - q['age'] / q['life'])
            PUF[:] = [q for q in PUF if q['age'] < q['life']][-len(SMOKE):]; put(SMOKE, PUF); put(SPARK, []); k = 0.72 + 0.28 * math.sin(i * 2 * math.pi / 36); CORE.default_value = 1.9 * k; glow.data.energy = 300 * k
        view(-90, 27.0, (0, 0.6, 2.7), 2.3); scene.render.filepath = os.path.join(OUT, '%s_%04d.png' % (PRE, i)); bpy.ops.render.render(write_still=True)
else:
    man.location = (0.3, -4.3, 0); random.seed(3)
    # the pose pops between the end of WalkHeavy and the start of WindUp: cross-fade over 8 frames, as the game will (written to spare frames 400 to 407 of this open file only)
    def snap(f): scene.frame_set(f); return {n: (o.location.copy(), o.rotation_euler.x) for n, o in OBJ.items()}
    A_ = snap(314)
    for k in range(8):
        B_ = snap(61 + k); w = (k + 1) / 9.0; w = w * w * (3 - 2 * w)
        for n, o in OBJ.items():
            if n not in A_ or o.animation_data is None: continue
            d = (B_[n][1] - A_[n][1] + math.pi) % (2 * math.pi) - math.pi; o.location = A_[n][0].lerp(B_[n][0], w); o.rotation_euler.x = A_[n][1] + d * w
            o.keyframe_insert('location', frame=400 + k); o.keyframe_insert('rotation_euler', frame=400 + k)
    W1 = list(range(230, 314)); seq = [(f, i) for i, f in enumerate(W1 + W1[:1])]; nw = len(seq); SPD = 1.8 / 84
    seq = [(f, None) for f, _ in seq] + [(400 + k, None) for k in range(8)] + [(f, None) for f in range(69, 98)] + [(f, None) for f in range(98, 128)] + [(127, None)] * 4 + [(f, None) for f in range(128, 154)] + [(154, None)] * 3
    seq += [(f, None) for f in range(155, 203)] + [(202, None)] * 3 + [(f, None) for f in range(155, 203)] + [(202, None)] * 3 + [(f, None) for f in range(155, 190)]
    hits = {}; k = 0
    for i, (f, _) in enumerate(seq):
        if (f == 127 and seq[i - 1][0] == 126): hits[i] = 0.16
        if (f in (154, 202) and seq[i - 1][0] != f): hits[i] = 0.10
        if f in (242, 284): hits[i] = 0.05
    scene.render.resolution_x, scene.render.resolution_y = 1280, 720; amp = 0.0; PUF = []; SPK = []
    for i, (f, _) in enumerate(seq):
        if STEP > 1 and i % STEP: continue
        mover.location = (0, max(0.0, (nw - i) * SPD), 0); scene.frame_set(f)
        if HAS:                                                   # the emits, stepped frame by frame
            bpy.context.view_layer.update(); E = wpos('Emit_WalkDrive'); A = wpos('Emit_ArmDrive'); walking = i < nw
            if f in (242, 243, 244, 245, 284, 285, 286, 287): PUF.append(dict(p=E.copy(), v=Vector((random.uniform(-0.008, 0.008), 0.016, 0.055)), r0=0.17, a0=0.95, age=0, life=60))
            elif i % (5 if walking else 11) == 0: PUF.append(dict(p=E.copy(), v=Vector((random.uniform(-0.005, 0.005), 0.010, 0.035)), r0=0.09, a0=0.55, age=0, life=42))
            ns = 14 if (i in hits and f in (127, 154, 202)) else 2 if (61 <= f <= 126 or f >= 400) else 1 if (161 <= f <= 190 and seq[i - 1][0] != f) else 0
            for _ in range(ns): SPK.append(dict(p=A + Vector((random.uniform(-0.2, 0.2), random.uniform(-0.3, 0.1), 0)), v=Vector((random.uniform(-0.05, 0.05), random.uniform(-0.09, 0.03), random.uniform(-0.02, 0.07))), age=0, life=random.randint(9, 18)))
            for q in PUF: q['p'] += q['v']; q['v'] *= 0.975; q['age'] += 1; q['r'] = q['r0'] + 0.011 * q['age']; q['a'] = q['a0'] * (1 - q['age'] / q['life'])
            for q in SPK: q['v'].z -= 0.011; q['p'] += q['v']; q['age'] += 1; q['r'] = 0.032; q['a'] = 1.0
            PUF[:] = [q for q in PUF if q['age'] < q['life']][-len(SMOKE):]; SPK[:] = [q for q in SPK if q['age'] < q['life'] and q['p'].z > 0.02][-len(SPARK):]
            put(SMOKE, PUF); put(SPARK, SPK); k = 0.72 + 0.28 * math.sin(i * 2 * math.pi / 36); CORE.default_value = 1.9 * k; glow.data.energy = 300 * k
        amp = max(amp * 0.80, hits.get(i, 0.0)); view(-52, 16.5, (-0.3, -0.3, 3.3), 2.1, lens=42); cam.location.z += amp * random.uniform(-1, 1); cam.location.x += amp * 0.5 * random.uniform(-1, 1)
        scene.render.filepath = os.path.join(OUT, '%s_%04d.png' % (PRE, i)); bpy.ops.render.render(write_still=True)
print('LOOK DONE', MODE)
