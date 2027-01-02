"""SHEPHERD-22: DAMAGE STATES of the Crane as STILLS. Builds on armour21.py (the new armour), in memory, and renders through look21.py. Saves nothing.
  STATE=arm,walk,b75,b50,b25,c1,c2,c3  [FX=0]  FRAME=..  VIEWS=..  HIDE=..  blender -b <v10.blend> -P damage22.py -- <outdir> <prefix>
Director, 2 Jan: "the look for mockup is still very rough. It should be more realistic. We also have many state we have to design. 2.1 Module broken. 2.2 Core health... (state of core cracking? Core brighter rising to explosion?)"
Every state is its own OBJECT that the game switches on (nothing is cut into the base meshes), plus EMPTIES named FX_... where the Coder puts smoke, sparks, fire and oil.
  arm  = Dmg_ArmDrive   walk = Dmg_WalkDrive   b75/b50/b25 = Dmg_Body_75/_50/_25 (they add up)   c1/c2/c3 = Core_Cracks_1/_2/_3 (they add up) + the seam colour
The smoke, flames and sparks in the pictures are RenderOnly_ stand-ins at the FX_ points (FX=0 leaves them out): they are not in any model."""
import bpy, bmesh, sys, os, math, random
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ['NOLOOK'] = '1'; os.environ.setdefault('OPT', 'after')
G = dict(__name__='__main__', __file__=os.path.join(HERE, 'armour21.py')); exec(compile(open(os.path.join(HERE, 'armour21.py'), encoding='utf-8').read(), 'armour21.py', 'exec'), G)
Bf, hull, rod, wbox, tris, X, U, N, C = [G[k] for k in ('Bf', 'hull', 'rod', 'wbox', 'tris', 'X', 'U', 'N', 'C')]
O, MAT, scene = bpy.data.objects, bpy.data.materials, bpy.context.scene; STATE = [s for s in os.environ.get('STATE', '').split(',') if s]; FX = os.environ.get('FX', '1') == '1'; STEEL = 'M_Crane_Frame'
def mk(name, col, rough=0.8, emit=0.0, alpha=1.0, ecol=None):
    m = MAT.new(name); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (*col, 1); b.inputs['Roughness'].default_value = rough
    b.inputs['Emission Color'].default_value = (*(ecol or col), 1); b.inputs['Emission Strength'].default_value = emit; b.inputs['Alpha'].default_value = alpha
    if alpha < 1: m.surface_render_method = 'BLENDED'
    return name
BURNT, SOOT, OIL, HOT, EMBER = mk('M_Dmg_Burnt', (0.006, 0.005, 0.005), 0.95), mk('M_Dmg_Soot', (0.02, 0.018, 0.017), 1.0), mk('M_Dmg_Oil', (0.004, 0.004, 0.005), 0.12), mk('M_Dmg_Fire', (1.0, 0.45, 0.06), 0.6, 3.0), mk('M_Dmg_Ember', (1.0, 0.16, 0.02), 0.6, 1.2)
BARE = mk('M_Dmg_BareSteel', (0.50, 0.50, 0.53), 0.38); BLADE = mk('M_Core_LightBlade', (1.0, 0.72, 0.30), 0.5, 2.2, 0.30)
COPPER = mk('M_Dmg_Wire', (0.45, 0.20, 0.08), 0.5)
def child(name, parent, at):
    m = bpy.data.meshes.new(name); m.uv_layers.new(name='UVMap'); o = bpy.data.objects.new(name, m); scene.collection.objects.link(o); bpy.context.view_layer.update()
    o.parent = O[parent]; o.matrix_parent_inverse = O[parent].matrix_world.inverted(); o.location = at; bpy.context.view_layer.update(); return o
def empty(name, parent, at):
    o = bpy.data.objects.new(name, None); scene.collection.objects.link(o); bpy.context.view_layer.update(); o.parent = O[parent]; o.matrix_parent_inverse = O[parent].matrix_world.inverted(); o.location = at; o.empty_display_size = 0.15; bpy.context.view_layer.update(); FXP[name] = (parent, Vector(at)); return o
FXP = {}
def poly(obj, mat, pts):
    o = O[obj]; me = o.data; names = [m.name for m in me.materials]; mi = names.index(mat) if mat in names else (me.materials.append(MAT[mat]) or len(me.materials) - 1)
    inv = o.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(me); uv = bm.loops.layers.uv.verify(); f = bm.faces.new([bm.verts.new(inv @ Vector(p)) for p in pts]); f.material_index = mi
    for l in f.loops: l[uv].uv = (l.vert.co.x * 0.5, l.vert.co.z * 0.5)
    bm.to_mesh(me); bm.free(); me.update()
def frame(nrm): nrm = Vector(nrm).normalized(); s = nrm.orthogonal().normalized(); return nrm, s, nrm.cross(s)
def hole(obj, c, nrm, r, seed, fire=False, k=7):
    """a torn hole: soot round it, a black cavity, the skin peeled outward in petals, fire inside if asked. An overlay: the base mesh is not cut."""
    rnd = random.Random(seed); nrm, s, t = frame(nrm); c = Vector(c); ang = [2 * math.pi * (i + rnd.uniform(-0.25, 0.25)) / k for i in range(k)]; rr = [r * rnd.uniform(0.7, 1.1) for _ in range(k)]
    rim = [c + rr[i] * (math.cos(ang[i]) * s + math.sin(ang[i]) * t) for i in range(k)]
    poly(obj, SOOT, [c + nrm * 0.004 + 1.75 * (p - c) * rnd.uniform(0.85, 1.1) for p in rim]); poly(obj, BURNT, [p + nrm * 0.009 for p in rim])
    if fire: poly(obj, HOT, [c + nrm * 0.013 + 0.5 * (p - c) for p in rim]); poly(obj, EMBER, [c + nrm * 0.011 + 0.78 * (p - c) for p in rim])
    for i in range(k):
        a, b = rim[i], rim[(i + 1) % k]; m = (a + b) / 2; out = (m - c).normalized(); tip = m + out * r * rnd.uniform(0.18, 0.4) + nrm * r * rnd.uniform(0.25, 0.6)
        poly(obj, BARE, [a + nrm * 0.01, b + nrm * 0.01, tip]); poly(obj, BURNT, [b + nrm * 0.006, a + nrm * 0.006, tip - nrm * 0.012])
def hang(obj, mat, p, length, r, drift=(0, 0, 0), seed=0, fray=True, segs=4):
    """a torn pipe or cable hanging from p: it leaves along `drift`, then sags straight down; a frayed end"""
    rnd = random.Random(seed); p = Vector(p); d = Vector(drift); pts = [p]; n = 4
    for i in range(1, n + 1): f = i / n; pts.append(p + d * (1 - (1 - f) ** 2) + Vector((rnd.uniform(-0.03, 0.03), rnd.uniform(-0.03, 0.03), -length * f * f)))
    for a, b in zip(pts, pts[1:]): rod(obj, mat, a, b, r, segs)
    if fray:
        for i in range(3): rod(obj, COPPER, pts[-1], pts[-1] + Vector((rnd.uniform(-0.07, 0.07), rnd.uniform(-0.07, 0.07), -rnd.uniform(0.04, 0.12))), r * 0.35, 3, 0.001)
    return pts[-1]
def drips(obj, p, q, n, seed, lo=0.08, hi=0.4):
    """oil running off an edge from p to q: a wet black band and hanging runs"""
    rnd = random.Random(seed); p, q = Vector(p), Vector(q)
    for i in range(n): a = p.lerp(q, (i + rnd.uniform(0.1, 0.9)) / n); L = rnd.uniform(lo, hi); rod(obj, OIL, a, a - Vector((0, 0, L)), rnd.uniform(0.012, 0.022), 4, 0.004)
def cast(a, b, skip=()):
    """first surface between world points a and b, plates left out: (point, normal)"""
    hid = [o for o in O if o.name.startswith(skip) and not o.hide_viewport] if skip else []
    for o in hid: o.hide_viewport = True
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); d = (Vector(b) - Vector(a)); ok, loc, nrm, _, ob, _ = scene.ray_cast(dg, Vector(a), d.normalized(), distance=d.length)
    for o in hid: o.hide_viewport = False
    bpy.context.view_layer.update()
    if not ok: print('CAST MISS', a, b); return Vector(b), -d.normalized()
    if nrm.dot(d) > 0: nrm = -nrm
    print('CAST', ob.name, [round(v, 2) for v in loc]); return loc.copy(), nrm.normalized()
# ---------------- render-only stand-ins for the effects, so the stills say where they sit
SMK = mk('RenderOnly_Smoke', (0.012, 0.011, 0.010), 1.0, 0, 0.55); SPK = mk('RenderOnly_Spark', (1.0, 0.6, 0.15), 0.5, 6.0); FLM = mk('RenderOnly_Flame', (1.0, 0.5, 0.08), 0.5, 5.0); FLM2 = mk('RenderOnly_FlameCore', (1.0, 0.85, 0.35), 0.5, 7.0)
def ro(name, at): return child('RenderOnly_' + name, 'Crane', at).name
def fx_smoke(p, size=0.3, rise=2.2, lean=(0.5, 0.6, 0), seed=0, n=7):
    rnd = random.Random(seed); p = Vector(p); nm = ro('Smoke%d' % seed, p)
    for i in range(n):
        f = i / (n - 1); c = p + Vector(lean) * f * f * rise * 0.6 + Vector((rnd.uniform(-0.1, 0.1) * f, rnd.uniform(-0.1, 0.1) * f, rise * f)); r = size * (0.45 + 1.5 * f)
        bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r); me = O[nm].data; tmp = bpy.data.meshes.new('t'); bm.to_mesh(tmp); bm.free()
        hull(nm, SMK, [c + v.co for v in tmp.vertices]); bpy.data.meshes.remove(tmp)
def fx_fire(p, size=0.3, seed=0):
    rnd = random.Random(seed); p = Vector(p); nm = ro('Fire%d' % seed, p)
    for i in range(5):
        b = p + Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)) * size * 0.35; h = size * rnd.uniform(0.7, 1.6); w = size * rnd.uniform(0.18, 0.32)
        hull(nm, FLM if i else FLM2, [b + Vector((w, 0, 0)), b + Vector((-w * 0.5, w * 0.87, 0)), b + Vector((-w * 0.5, -w * 0.87, 0)), b + Vector((0, 0, -w * 0.6)), b + Vector((rnd.uniform(-0.3, 0.3) * w, rnd.uniform(-0.3, 0.3) * w, h))])
def fx_sparks(p, d=(0, 0, -1), size=0.5, seed=0, n=14):
    rnd = random.Random(seed); p = Vector(p); d = Vector(d).normalized(); nm = ro('Sparks%d' % seed, p)
    for i in range(n):
        v = (d + Vector((rnd.uniform(-0.7, 0.7), rnd.uniform(-0.7, 0.7), rnd.uniform(-0.7, 0.7)))).normalized(); a = p + v * size * rnd.uniform(0.1, 0.9) + Vector((0, 0, -0.25 * size * rnd.random())); rod(nm, SPK, a, a + v * size * rnd.uniform(0.05, 0.16), 0.008, 3)
def swapglow(obj, to=BURNT):
    me = O[obj].data
    for i, m in enumerate(me.materials):
        if m and m.name == 'M_Crane_Glow': me.materials[i] = MAT[to]
T0 = tris(); COUNT = {}
def done(name): COUNT[name] = sum(len(p.vertices) - 2 for p in O[name].data.polygons)
PL = ('Plate_',)
# ================= (a) MODULE BROKEN
if 'arm' in STATE:                                                       # the ARM DRIVE at the right shoulder: drum torn open, the belt snapped and hanging, cables out, oil; its glow dies; it stops turning
    Dc = Bf(-0.97, 0.845, 0.035); D = 'Dmg_ArmDrive'; child(D, 'Body', Dc)
    c, nr = Bf(-1.335, 1.02, 0.22), -X; hole(D, c, nr, 0.27, 11, fire=True)
    c2, nr2 = Bf(-1.335, 0.50, -0.28), -X; hole(D, c2, nr2, 0.13, 12)
    for i, (u_, n_) in enumerate(((0.35, 0.45), (0.30, 0.10), (0.42, -0.30))): hang(D, STEEL if i != 1 else 'M_Crane_Module', Bf(-1.25 + 0.2 * i, u_, n_), 0.75 + 0.3 * i, 0.03 - 0.006 * i, (-0.18 + 0.1 * i, -0.1, 0), 20 + i)
    a0 = math.radians(200)                                                # the drive belt, snapped: one end thrown out and hanging
    bp = [Bf(-1.20, 0.845 + 0.70 * math.cos(a0 + k * 0.32), 0.035 + 0.70 * math.sin(a0 + k * 0.32)) for k in range(4)]; bp += [bp[-1] + Vector((-0.12, -0.10, -0.35)), bp[-1] + Vector((-0.16, -0.16, -0.85))]
    for a, b in zip(bp, bp[1:]): wbox(D, BURNT, (min(a.x, b.x) - 0.07, min(a.y, b.y) - 0.012, min(a.z, b.z) - 0.012), (max(a.x, b.x) + 0.07, max(a.y, b.y) + 0.012, max(a.z, b.z) + 0.012)) if False else hull(D, BURNT, [e + Vector((sx * 0.08, 0, 0)) + Vector((0, sy * 0.012, sy * 0.012)) for e in (a, b) for sx in (-1, 1) for sy in (-1, 1)])
    drips(D, Bf(-1.28, 0.25, 0.30), Bf(-0.70, 0.22, 0.42), 7, 31, 0.1, 0.55); swapglow('Module_ArmDrive')
    empty('FX_ArmDrive_Sparks', 'Body', c + nr * 0.05); empty('FX_ArmDrive_Smoke', 'Body', c + nr * 0.1 + Vector((0, 0, 0.2))); empty('FX_ArmDrive_Oil', 'Body', Bf(-1.0, 0.22, 0.36)); done(D)
    if FX: fx_sparks(c + nr * 0.05, nr + Vector((0, 0, -0.6)), 0.7, 1); fx_smoke(c + nr * 0.1 + Vector((0, 0, 0.2)), 0.22, 2.0, (0.3, 0.5, 0), 2, 6)
if 'walk' in STATE:                                                      # the WALK DRIVE at the left hip: flywheel holed, a spoke snapped out, the stack kinked over, oil down the leg; its glow dies
    D = 'Dmg_WalkDrive'; child(D, 'Hips', Vector((1.0, 0, 1.83))); SK = PL + ('Thigh', 'Shin', 'Foot')
    c, nr = Vector((1.10, 0.18, 2.04)), X; hole(D, c, nr, 0.22, 41, fire=True); c2, nr2 = Vector((1.10, -0.25, 1.58)), X; hole(D, c2, nr2, 0.12, 42)
    rod(D, STEEL, (1.10, -0.05, 1.86), (1.42, -0.30, 1.98), 0.035, 5, 0.02); rod(D, STEEL, (1.42, -0.30, 1.98), (1.50, -0.38, 1.80), 0.02, 5, 0.012)       # the snapped spoke
    hang(D, STEEL, (1.12, 0.30, 1.55), 0.7, 0.028, (0.16, 0.05, 0), 43); hang(D, 'M_Crane_Module', (1.12, 0.05, 1.42), 0.5, 0.02, (0.12, -0.05, 0), 44)
    drips(D, (1.13, -0.40, 1.36), (1.13, 0.40, 1.36), 8, 45, 0.1, 0.6); swapglow('Module_WalkDrive')
    st = O['Stack_WalkDrive']; cs = [st.matrix_world @ Vector(b) for b in st.bound_box]; base = Vector((sum(p.x for p in cs) / 8, min(p.y for p in cs) + 0.2, min(p.z for p in cs) + 0.25))      # kink the stack over its base (the Coder turns the object the same way)
    st.matrix_world = Matrix.Translation(base) @ Matrix.Rotation(math.radians(-34), 4, 'Y') @ Matrix.Rotation(math.radians(14), 4, 'X') @ Matrix.Translation(-base) @ st.matrix_world; bpy.context.view_layer.update()
    hole(D, base + Vector((0.09, 0, 0.05)), (1, 0, 0.3), 0.10, 46)
    top = max((st.matrix_world @ Vector(b) for b in st.bound_box), key=lambda p: p.z)
    empty('FX_WalkDrive_Sparks', 'Hips', c + nr * 0.05); empty('FX_WalkDrive_Smoke', 'Hips', base + Vector((0.05, 0, 0.1))); empty('FX_WalkDrive_Oil', 'Hips', (1.13, 0, 1.36)); done(D)
    if FX: fx_sparks(c + nr * 0.05, nr + Vector((0, 0, -0.5)), 0.6, 3); fx_smoke(base + Vector((0.05, 0, 0.15)), 0.2, 2.2, (0.4, 0.5, 0), 4, 6)
# ================= (b) BODY 75 / 50 / 25 %
BODY = [s for s in ('b75', 'b50', 'b25') if s in STATE]; lvl = 3 if 'b25' in STATE else 2 if 'b50' in STATE else 1 if 'b75' in STATE else 0
if lvl >= 1:                                                             # 75 %: first hole in the engine box, two pipes torn and hanging under the belly, oil starts to run
    D = 'Dmg_Body_75'; child(D, 'Body', Bf(0, 0, 0))
    c, nr = cast(Bf(1.8, 0.95, -0.15), Bf(0, 0.95, -0.15), PL); hole(D, c, nr, 0.22, 51); H1 = c + nr * 0.05
    hang(D, STEEL, Bf(0.22, -0.55, 0.50), 0.55, 0.03, (0.05, -0.12, 0), 52); hang(D, 'M_Crane_Module', Bf(-0.20, -0.40, 0.52), 0.38, 0.022, (-0.06, -0.08, 0), 53)
    drips(D, Bf(-0.30, -0.69, 0.50), Bf(0.30, -0.69, 0.50), 5, 54, 0.08, 0.3)
    empty('FX_Body_Smoke_A', 'Body', Bf(0.05, 1.02, -0.50)); empty('FX_Body_Oil_A', 'Body', Bf(0.0, -0.69, 0.50)); done(D)
    if FX: fx_smoke(Bf(0.05, 1.02, -0.50), 0.16, 1.6, (0.3, 0.5, 0), 5, 5)
if lvl >= 2:                                                             # 50 %: a hole in the spine with fire behind it, a frame strut snapped and bent out, a pipe spraying, sparks at the hip shaft
    D = 'Dmg_Body_50'; child(D, 'Body', Bf(0, 0, 0))
    c, nr = cast(Bf(-0.22, 0.25, -2.0), Bf(-0.22, 0.25, 0), PL); hole(D, c, nr, 0.30, 61, fire=True); H2 = c + nr * 0.05
    a, b, e = Bf(0.50, -0.55, -0.30), Bf(0.86, -0.15, -0.50), Bf(0.95, -0.10, -0.50) + Vector((0, 0, -0.45)); rod(D, STEEL, a, b, 0.035, 5); rod(D, STEEL, b, e, 0.035, 5, 0.02)
    p1 = hang(D, STEEL, Bf(0.05, -0.20, 0.50), 0.85, 0.032, (0.0, -0.25, 0), 62); hang(D, 'M_Crane_Module', Bf(-0.28, -0.60, 0.50), 0.7, 0.02, (-0.1, -0.1, 0), 63); hang(D, STEEL, Bf(0.30, 0.10, 0.48), 0.5, 0.022, (0.1, -0.1, 0), 64)
    drips(D, Bf(-0.42, -0.69, 0.46), Bf(0.42, -0.69, 0.46), 7, 65, 0.15, 0.55)
    empty('FX_Body_Fire_A', 'Body', Bf(0.22, 1.02, 0.30)); empty('FX_Body_Steam', 'Body', p1); empty('FX_Body_Sparks_A', 'Hips', (0.0, -0.12, 1.55)); empty('FX_Body_Smoke_B', 'Body', H2); done(D)
    if FX: fx_fire(Bf(0.22, 1.02, 0.30), 0.22, 6); fx_sparks((0.0, -0.12, 1.55), (0, -0.4, -1), 0.5, 7, 10); fx_smoke(H2, 0.2, 2.2, (0.3, 0.5, 0), 8, 6)
if lvl >= 3:                                                             # 25 %: the chest torn wide open and burning, a cable bundle dragging, a second strut gone, fire under the belly, oil pouring
    D = 'Dmg_Body_25'; child(D, 'Body', Bf(0, 0, 0))
    c, nr = cast(Bf(0.75, 0.80, 2.0), Bf(0.12, 0.80, 0), PL); hole(D, c, nr, 0.42, 71, fire=True, k=9); H3 = c + nr * 0.05
    c4, nr4 = cast(Bf(1.8, -0.20, -0.10), Bf(0, -0.20, -0.10), PL); hole(D, c4, nr4, 0.25, 72, fire=True)
    for i in range(4): hang(D, STEEL if i % 2 else 'M_Crane_Module', Bf(-0.10 + 0.07 * i, -0.45, 0.52), 1.25 + 0.12 * i, 0.02, (0.04 * i - 0.05, -0.15, 0), 73 + i)
    a, b, e = Bf(-0.50, 0.30, -0.32), Bf(-0.80, 0.55, -0.62), Bf(-0.82, 0.60, -0.62) + Vector((0, 0, -0.5)); rod(D, STEEL, a, b, 0.035, 5); rod(D, STEEL, b, e, 0.035, 5, 0.02)
    drips(D, Bf(-0.45, -0.69, 0.42), Bf(0.45, -0.69, 0.42), 9, 77, 0.3, 0.9)
    empty('FX_Body_Fire_B', 'Body', H3); empty('FX_Body_Fire_C', 'Body', Bf(0.0, -0.30, 0.55)); empty('FX_Body_Smoke_C', 'Body', Bf(0.0, -0.55, -0.55)); empty('FX_Body_Oil_B', 'Body', Bf(0.0, -0.69, 0.42)); done(D)
    if FX: fx_fire(H3, 0.3, 9); fx_fire(Bf(0.0, -0.30, 0.62), 0.25, 10); fx_smoke(Bf(0.0, -0.55, -0.55), 0.28, 2.8, (0.3, 0.6, 0), 11, 7); fx_smoke(H3, 0.22, 2.4, (0.3, 0.5, 0), 12, 6)
# ================= (c) CORE: whole / cracked / badly cracked / about to go
cl = 3 if 'c3' in STATE else 2 if 'c2' in STATE else 1 if 'c1' in STATE else 0
if any(s in STATE for s in ('c0', 'c1', 'c2', 'c3')):
    R = 0.275; seam = MAT['M_Crane_Glow'].copy(); seam.name = 'M_Crane_CoreSeam'                                                              # the seams round the core get their OWN material, driven by core health
    for i, m in enumerate(O['Cage'].data.materials):
        if m and m.name == 'M_Crane_Glow': O['Cage'].data.materials[i] = seam
    COL = [((1.0, 0.13, 0.02), 1.7, (1.0, 0.22, 0.03), 1.25), ((1.0, 0.13, 0.02), 1.7, (1.0, 0.26, 0.03), 1.45), ((1.0, 0.24, 0.03), 1.9, (1.0, 0.40, 0.05), 1.9), ((1.0, 0.45, 0.08), 2.3, (1.0, 0.62, 0.16), 2.6)][cl]
    def setm(m, col, e):
        b = m.node_tree.nodes.get('Principled BSDF')
        if b: b.inputs['Base Color'].default_value = (*col, 1); b.inputs['Emission Color'].default_value = (*col, 1); b.inputs['Emission Strength'].default_value = e
        else: print('NO BSDF', m.name, [n.type for n in m.node_tree.nodes])
    setm(MAT['M_Crane_Core'], COL[0], COL[1]); setm(seam, COL[2], COL[3])
    CRK = [mk('M_Core_Crack_%d' % i, c_, 0.5, e_) for i, (c_, e_) in enumerate((((1.0, 0.70, 0.22), 3.0), ((1.0, 0.85, 0.45), 4.0), ((1.0, 0.97, 0.80), 5.0)))]
    def crack(obj, mat, seed, steps, w):
        rnd = random.Random(seed); d = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 0.2), rnd.uniform(-1, 1))).normalized(); t = d.orthogonal().normalized(); pts = []
        for i in range(steps):
            pts.append(d.copy()); t = (t + Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(-1, 1))) * 0.9).normalized(); t = (t - t.dot(d) * d).normalized(); d = (d + t * rnd.uniform(0.18, 0.34)).normalized()
        for i in range(steps - 1):
            a, b = pts[i], pts[i + 1]; s = (b - a).cross(a).normalized(); wa = w * math.sin(math.pi * (i + 0.5) / steps) + 0.004; wb = w * math.sin(math.pi * (i + 1.5) / steps) + 0.004
            poly(obj, mat, [C + a * R * 1.012 - s * wa, C + b * R * 1.012 - s * wb, C + b * R * 1.012 + s * wb, C + a * R * 1.012 + s * wa])
        return pts
    def shard(obj, seed):                                                  # a piece of the core's skin lifted off, dark, with light under it
        rnd = random.Random(seed); d = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 0.1), rnd.uniform(-1, 1))).normalized(); n_, s, t = frame(d); k = 5; rim = [C + (d + (math.cos(6.283 * i / k) * s + math.sin(6.283 * i / k) * t) * rnd.uniform(0.16, 0.3)).normalized() * R * 1.015 for i in range(k)]
        poly(obj, CRK[min(cl, 2)], rim); tilt = s * rnd.uniform(-0.05, 0.05) + d * rnd.uniform(0.04, 0.09); poly(obj, BURNT, [C + (p - C) * 0.8 + (C + d * R * 0.2 - C) + tilt for p in rim])
    if cl >= 1:
        D = 'Core_Cracks_1'; child(D, 'Core', C)
        for i in range(4): crack(D, CRK[0], 100 + i, 7, 0.012)
        done(D)
    if cl >= 2:
        D = 'Core_Cracks_2'; child(D, 'Core', C)
        for i in range(7): crack(D, CRK[1], 200 + i, 9, 0.02)
        for i in range(3): shard(D, 250 + i)
        done(D)
    if cl >= 3:
        D = 'Core_Cracks_3'; child(D, 'Core', C)
        for i in range(8): crack(D, CRK[2], 300 + i, 9, 0.03)
        for i in range(4): shard(D, 350 + i)
        for i, (sx, sn) in enumerate(((1, 1), (-1, 1), (1, -1), (-1, -1))):                                                                     # light forcing its way out through the four plate seams: blades of light (part of the model, on Core_Cracks_3)
            for u_ in (-0.35, 0.0, 0.35):
                a = Bf(sx * 0.53, u_, sn * 0.41); o_ = (sx * X + sn * N * 0.8).normalized(); L = 0.22 + 0.12 * ((i + int(u_ * 10)) % 3)
                poly(D, BLADE, [a - U * 0.16, a + U * 0.16, a + o_ * L + U * 0.05, a + o_ * L - U * 0.05])
        done(D)
    for i, (sx, sn) in enumerate(((1, 1), (-1, 1), (1, -1), (-1, -1))): empty('FX_Core_Jet_%d' % (i + 1), 'Body', Bf(sx * 0.55, 0.0, sn * 0.42))
    if FX and cl >= 2:
        for i, (sx, sn) in enumerate(((1, 1), (-1, 1), (1, -1), (-1, -1))): fx_sparks(Bf(sx * 0.58, 0.1 * i - 0.15, sn * 0.44), sx * X + sn * N, 0.35 + 0.25 * (cl - 2), 20 + i, 6 + 8 * (cl - 2))
print('DAMAGE22 state %s tris base %d, added by state objects %s = %d' % (STATE, T0, COUNT, sum(COUNT.values())))
print('DAMAGE22 FX ' + '; '.join('%s (child of %s) at %s' % (k, v[0], [round(x, 2) for x in v[1]]) for k, v in FXP.items()))
exec(compile(open(os.path.join(HERE, 'look21.py'), encoding='utf-8').read(), 'look21.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look21.py')))
