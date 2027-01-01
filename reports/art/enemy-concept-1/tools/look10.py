"""SHEPHERD-10: look at a Crane .blend (v01 or v02) in the approved day look: hazy sun, our 19 m fog, snow, the player for scale.
  blender -b <file.blend> -P look10.py -- <outdir> <prefix> check|stills|clip
check = no fog, close, plates on and off (to hunt faults). stills = the two phone views. clip = walk, wind-up, swing, plant, hammer."""
import bpy, bmesh, sys, os, math, random
from mathutils import Vector, Matrix
argv = sys.argv[sys.argv.index('--') + 1:]; OUT, PRE, MODE = argv[0], argv[1], argv[2]; os.makedirs(OUT, exist_ok=True)
STEP = int(argv[3]) if len(argv) > 3 else 1
R = math.radians; scene = bpy.context.scene; coll = scene.collection; OBJ = {o.name: o for o in bpy.data.objects}
FOGLEN = 1e6 if MODE == 'check' else 42.0; FOG = tuple(((c / 255) ** 2.2) for c in (203, 207, 214))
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
sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); sun.data.energy = 3.2 if MODE == 'check' else 2.2; sun.data.angle = R(40); sun.rotation_euler = (R(58), 0, R(-140)); coll.objects.link(sun)
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); coll.objects.link(cam); scene.camera = cam; cam.data.clip_end = 500
mover = bpy.data.objects.new('Mover', None); coll.objects.link(mover); OBJ['Crane'].parent = mover
def view(az, dist, aim, h, lens=50):
    a = R(az); cam.data.lens = lens; cam.location = (aim[0] + dist * math.sin(a), aim[1] - dist * math.cos(a), h); cam.rotation_euler = (Vector(aim) - cam.location).to_track_quat('-Z', 'Y').to_euler()
def shot(name, f, res, off=()):
    scene.frame_set(f)
    for n, o in OBJ.items(): o.hide_render = any(n.startswith(x) for x in off)
    scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = os.path.join(OUT, name + '.png'); bpy.ops.render.render(write_still=True)
if MODE == 'check':
    man.location = (30, 30, 0)
    for nm, az, d, aim, h, f in (('fl', 40, 8.5, (0, -0.6, 2.6), 2.8, 0), ('fr', -40, 8.5, (-0.4, -0.8, 2.8), 2.8, 0), ('right', -88, 9.5, (0, -0.6, 2.8), 2.6, 0), ('left', 88, 8.0, (0, -0.3, 2.3), 2.2, 0), ('back', 165, 9.0, (0, 0, 2.6), 3.2, 0),
                                 ('legs', 60, 5.0, (0.3, 0.1, 1.1), 1.3, 30), ('arm', -60, 6.5, (-1.0, -1.8, 4.0), 4.2, 0), ('plant', -55, 10.5, (-0.6, -1.2, 3.0), 3.0, 183), ('plantL', 70, 10.5, (0, -1.0, 3.0), 2.6, 183)):
        view(az, d, aim, h); shot('%s_chk_%s' % (PRE, nm), f, (1100, 1100))
        if nm in ('fl', 'right', 'left', 'plant'): shot('%s_chk_%s_off' % (PRE, nm), f, (1100, 1100), off=('Plate_',))
elif MODE == 'stills':
    man.location = (3.3, 0.8, 0); man.rotation_euler = (0, 0, R(20))
    view(38, 12.0, (0.5, 0.1, 2.55), 2.2); shot(PRE + '_look_tq', 0, (1100, 1100))
    man.location = (-2.6, -3.0, 0)
    view(-86, 15.0, (0, 1.0, 2.7), 2.0); shot(PRE + '_look_right', 0, (1100, 1100))
    view(-86, 13.0, (0, -0.8, 3.0), 2.0); shot(PRE + '_look_right_planted', 183, (1100, 1100))
else:
    man.location = (0.3, -4.3, 0); random.seed(3)
    W1 = list(range(2, 60)); seq = [(f, i) for i, f in enumerate(W1 + W1)] ; nw = len(seq); T = 2.4 / 58
    seq = [(f, None) for f, _ in seq] + [(f, None) for f in range(60, 98)] + [(f, None) for f in range(98, 128)] + [(127, None)] * 4 + [(f, None) for f in range(128, 154)] + [(154, None)] * 3
    seq += [(f, None) for f in range(155, 203)] + [(202, None)] * 3 + [(f, None) for f in range(155, 203)] + [(202, None)] * 3 + [(f, None) for f in range(155, 190)]
    hits = {}; k = 0
    for i, (f, _) in enumerate(seq):
        if (f == 127 and seq[i - 1][0] == 126): hits[i] = 0.16
        if (f in (154, 202) and seq[i - 1][0] != f): hits[i] = 0.10
        if i < nw and (i % 58) in (10, 39): hits[i] = 0.035
    scene.render.resolution_x, scene.render.resolution_y = 1280, 720; amp = 0.0
    for i, (f, _) in enumerate(seq):
        if STEP > 1 and i % STEP: continue
        mover.location = (0, max(0.0, (nw - i) * T * 0.75), 0); scene.frame_set(f)
        amp = max(amp * 0.80, hits.get(i, 0.0)); view(-52, 16.5, (-0.3, -0.3, 3.3), 2.1, lens=42); cam.location.z += amp * random.uniform(-1, 1); cam.location.x += amp * 0.5 * random.uniform(-1, 1)
        scene.render.filepath = os.path.join(OUT, '%s_%04d.png' % (PRE, i)); bpy.ops.render.render(write_still=True)
print('LOOK DONE', MODE)
