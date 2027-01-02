"""SHEPHERD-24: REAL DETAIL on the bone white plates, as STILLS FIRST. Builds in memory on the v11b .blend (armour21.py's pass first), renders through look21.py. Saves nothing.
  OPT24=after|flat  VIEWS=...  blender -b <v11b.blend> -P armour24.py -- <outdir> <prefix>
Director, 2 Jan: "the texture noise slap-on make it look like camouflage which kinda help hide the details ... We need real detailing"; the chest strip: "please use real fabric texture and alpha edge like what we gave before".
1. every flat face of a plate is mapped onto a tile of the new sheet (tex24.py): plain white, chips only on the face's real edges, bolts, panel lines, frost on faces that look up.
2. the biggest slabs get overlapping lames (parts of the same plate object: still eight shoot-off plates).   3. the head: the same sheet.   4. the Rags bars become torn cloth (ART-CLOTH-2's picture, alpha clip 0.5)."""
import bpy, bmesh, sys, os, math
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ['NOLOOK'] = '1'; os.environ['OPT'] = 'after'
exec(compile(open(os.path.join(HERE, 'armour21.py'), encoding='utf-8').read(), 'armour21.py', 'exec'))
sys.path.insert(0, HERE); from tex24 import TILES
T1 = tris(); OPT24 = os.environ.get('OPT24', 'after')
def shingle(obj, top, bot, th=0.035):
    """a lame: four world points across its top edge and bottom edge (outer face), pushed in by th along the face normal"""
    a, b, c, d_ = [Vector(p) for p in (*top, *bot)]; n = (b - a).cross(c - a).normalized(); n = n if n.dot(OUTV) > 0 else -n; hull(obj, ARM, [p - n * k for p in (a, b, c, d_) for k in (0, th)])
if OPT24 == 'after':
    # ---------------- HIP GUARDS: three tassets, each overlapping the next, narrower downward; two bolts hold each
    for P_, s in (('Plate_7_HipGuardLeft', 1), ('Plate_8_HipGuardRight', -1)):
        xo = 1.30 if s > 0 else -1.22; OUTV = Vector((s, 0, 0))
        for z1, z0, w in ((1.98, 1.60, 0.58), (1.66, 1.28, 0.52), (1.34, 0.96, 0.45)):
            shingle(P_, ((xo + s * 0.02, -w, z1), (xo + s * 0.02, w, z1)), ((xo + s * 0.075, -w + 0.05, z0), (xo + s * 0.075, w - 0.05, z0)))
            for y_ in (-w + 0.12, w - 0.12): wbox(P_, STEEL, (min(xo + s * 0.02, xo + s * 0.065), y_ - 0.035, z1 - 0.11), (max(xo + s * 0.02, xo + s * 0.065), y_ + 0.035, z1 - 0.04))
    # ---------------- BODY BACK: three lames down the back
    OUTV = -N
    for u1, u0, w in ((0.66, 0.26, 0.43), (0.32, -0.08, 0.41), (-0.02, -0.44, 0.38)):
        shingle('Plate_3_BodyBack', (Bf(-w, u1, -0.79), Bf(w, u1, -0.79)), (Bf(-w + 0.04, u0, -0.845), Bf(w - 0.04, u0, -0.845)))
        for x_ in (-w + 0.10, w - 0.10): box('Plate_3_BodyBack', STEEL, (x_ - 0.035, x_ + 0.035), (u1 - 0.11, u1 - 0.04), (-0.835, -0.80))
    # ---------------- BODY FRONT: the apron below the chest becomes two lames
    OUTV = N
    for u1, u0, w in ((-0.58, -0.80, 0.42), (-0.76, -0.99, 0.37)):
        shingle('Plate_2_BodyFront', (Bf(-w, u1, 0.585), Bf(w, u1, 0.585)), (Bf(-w + 0.04, u0, 0.635), Bf(w - 0.04, u0, 0.635)))
    # ---------------- SHOULDER GUARD: four ribs that split the disc into segments
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2; c_, s_ = math.cos(a), math.sin(a)
        hull('Plate_6_ShoulderGuard', STEEL, [Bf(xx, 0.845 + r * c_ + k * -s_, 0.035 + r * s_ + k * c_) for xx in (-1.36, -1.39) for r in (0.20, 0.66) for k in (-0.025, 0.025)])
# ---------------- 1 + 3: the new sheet on every bone white face
def remap(o):
    me = o.data; names = [m.name for m in me.materials]
    if ARM not in names: return 0
    mi = names.index(ARM); M = o.matrix_world; M3 = M.to_3x3(); bm = bmesh.new(); bm.from_mesh(me); uv = bm.loops.layers.uv.verify(); bm.faces.ensure_lookup_table(); seen = set(); ng = 0
    for f0 in bm.faces:
        if f0.index in seen or f0.material_index != mi: continue
        grp = [f0]; seen.add(f0.index); i = 0
        while i < len(grp):
            for e in grp[i].edges:
                for g in e.link_faces:
                    if g.index not in seen and g.material_index == mi and g.normal.dot(f0.normal) > 0.9995: seen.add(g.index); grp.append(g)
            i += 1
        n = (M3 @ f0.normal).normalized(); up = Vector((0, 0, 1)); b = up - up.dot(n) * n
        if b.length < 0.35: b = Vector((0, -1, 0)) - Vector((0, -1, 0)).dot(n) * n
        b.normalize(); t = b.cross(n); pts = [(l, (M @ l.vert.co).dot(t), (M @ l.vert.co).dot(b)) for g in grp for l in g.loops]
        a0, a1 = min(p[1] for p in pts), max(p[1] for p in pts); b0, b1 = min(p[2] for p in pts), max(p[2] for p in pts); W, H = max(a1 - a0, 1e-4), max(b1 - b0, 1e-4); h_ = (f0.index * 7 + len(grp)) % 3; upf = n.z > 0.55; flip = False
        if min(W, H) < 0.10: key = 'STRIP_F' if upf else 'STRIP_' + 'ABC'[h_]; flip = H > W
        elif upf: key = 'FROST' if min(W, H) > 0.2 else 'SMALL_F'
        elif max(W, H) / min(W, H) > 2.6: key = 'WIDE_' + 'AB'[h_ % 2]; flip = H > W
        elif min(W, H) > 0.42: key = 'BIG_' + 'AB'[h_ % 2]
        elif min(W, H) > 0.20: key = 'MED_' + 'AB'[h_ % 2]
        else: key = 'SMALL_' + 'ABC'[h_]
        x0, y0, w, h = TILES[key]; ng += 1
        for l, a, bb in pts:
            p, q = (a - a0) / W, (bb - b0) / H
            if flip: p, q = q, 1 - p
            l[uv].uv = ((x0 + 0.5 + p * (w - 1)) / 512, 1 - (y0 + 0.5 + (1 - q) * (h - 1)) / 512)
    bm.to_mesh(me); bm.free(); return ng
NG = sum(remap(o) for o in list(O) if o.type == 'MESH' and o.name.startswith('Plate_'))
os.environ['ARMOUR_TEX'] = os.environ.get('TEX24', os.path.join(HERE, '..', '..', '..', '..', 'ArtSource', 'Creatures', 'Shepherd', 'textures', 'T_Crane_Armour_24.png'))
for im in bpy.data.images:
    if im.name.startswith('T_Crane_Armour'): im.filepath = os.path.abspath(os.environ['ARMOUR_TEX']); im.reload()
for m in bpy.data.materials:
    if m.name == ARM:
        for nd in m.node_tree.nodes:
            if nd.type == 'TEX_IMAGE': nd.interpolation = 'Closest'
# ---------------- 4: the chest strips. They are the object Rags (since v01: bars meant as rags). Now torn cloth: two hangings from the lower edge of the chest plate, the picture and the cut-out of ART-CLOTH-2
CLOTH = os.environ.get('CLOTH', '1')
if CLOTH != 'keep':
    rg = O['Rags']; me = rg.data; bm = bmesh.new(); bm.to_mesh(me); bm.free()
if CLOTH == '1':
    cm = bpy.data.materials.new('M_Crane_Cloth'); cm.use_nodes = True; nt = cm.node_tree; bs = nt.nodes['Principled BSDF']; ti = nt.nodes.new('ShaderNodeTexImage')
    ti.image = bpy.data.images.load(os.path.abspath(os.path.join(HERE, '..', '..', '..', '..', 'ArtSource', 'Props', 'TornCloth', 'v02', 'tex', 'Cloth_Torn_A.png'))); ti.interpolation = 'Closest'; ti.extension = 'CLIP'
    gt = nt.nodes.new('ShaderNodeMath'); gt.operation = 'GREATER_THAN'; gt.inputs[1].default_value = 0.5; nt.links.new(ti.outputs['Alpha'], gt.inputs[0]); nt.links.new(gt.outputs[0], bs.inputs['Alpha']); nt.links.new(ti.outputs['Color'], bs.inputs['Base Color']); bs.inputs['Roughness'].default_value = 1.0
    try: cm.surface_render_method = 'DITHERED'
    except Exception: cm.blend_method = 'CLIP'
    cm.use_backface_culling = False; me.materials.clear(); me.materials.append(cm); inv = rg.matrix_world.inverted(); bm = bmesh.new(); uv = bm.loops.layers.uv.verify()
    def hang(xa, xb, top, ln, px, fwd):
        """a cloth from a top edge straight down, four rows, bellied a little. px = (x0, y0, x1, y1) in the 512 picture"""
        rows = 4; g = [[bm.verts.new(inv @ (Vector((xa + (xb - xa) * i / 2, top.y - fwd * math.sin(math.pi * j / rows) - 0.05 * j / rows, top.z - ln * j / rows)))) for i in range(3)] for j in range(rows + 1)]
        for j in range(rows):
            for i in range(2):
                f = bm.faces.new((g[j][i], g[j][i + 1], g[j + 1][i + 1], g[j + 1][i]))
                for l, (ii, jj) in zip(f.loops, ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))): l[uv].uv = ((px[0] + (px[2] - px[0]) * ii / 2) / 512, 1 - (px[1] + (px[3] - px[1]) * jj / rows) / 512)
    tp = Bf(0, -0.68, 0.60)
    hang(-0.40, 0.06, tp, 1.00, (0, 258, 160, 500), 0.07); hang(0.02, 0.40, tp + Vector((0, 0.05, 0.0)), 0.82, (160, 258, 384, 470), 0.05)
    bmesh.ops.triangulate(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
    rod('Cage', STEEL, Bf(-0.42, -0.68, 0.60), Bf(0.42, -0.68, 0.60), 0.03, 5)                                  # the rail the cloth is tied to
T2 = tris(); per = {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in O if o.type == 'MESH'}
print('ARMOUR24 tris v11b+21 %d, now %d; face groups mapped %d' % (T1, T2, NG), {k: per[k] for k in sorted(per) if k.startswith(('Plate_', 'Rags'))})
exec(compile(open(os.path.join(HERE, 'look21.py'), encoding='utf-8').read(), 'look21.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look21.py')))
