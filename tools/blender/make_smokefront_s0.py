# Stage-0 looks for the R3 smoke front ("the Blow-by": Cold Smoke leaking past the Gasket). Art, 2026-12-02.
# Numbers: Systems - R3 smoke fronts numbers.md (front 30-60 m wide, 30 + 1 m per 10 raid points; 10-15 m deep; shifts 30-60 deg
# along the edge each surge; big raids = 2 fronts of 30 m, >= 90 deg apart) and LD raid routes v2 (south half open, map +-112 m,
# spawn at the map edge ~14 s walk; the bank thins at the warm ring so raiders step out of the fog near the base).
# Three looks on the same map, each from the game camera and from the Pulpit (3.9 m up on the engine's south face):
#   A "Rolling bank": one dense, dark wall of billows, 8-10 m tall, a hard front edge
#   B "Ground crawl + marker stacks": low fog 2-3 m high with tongues reaching in, two tall dark stacks mark the front's ends
#   C "Stack curtain": a row of leaning smoke columns 18-25 m tall over a thin base (readable over the engine from anywhere)
# Fog is PS2-style: low-poly puffs with soft alpha edges (Eevee), no volumetrics.
# Run: blender -b --factory-startup --python tools/blender/make_smokefront_s0.py [-- A B C]
import bpy, bmesh, math, os, sys, random
from mathutils import Vector, Matrix
sys.path.insert(0, os.path.dirname(__file__))
import make_forecourt_s0 as FC
R, P = FC.R, FC.P
VER = "v01"
OUT = os.path.join(R.ROOT, "ArtSource", "Environment", "SmokeFront")
RD = os.path.join(OUT, "renders"); os.makedirs(RD, exist_ok=True)
MAPH, EDGE_R = 112.0, 104.0                       # map half size; front sits just inside the map edge
FRONT_DEG = -105.0                                # this surge: south-south-west
R.PAL.update(driver="#E8C020", drill="#9A948C", drilldark="#5A5652", band="#F2B226")

def fog_mat(name, col, alpha, emit=0.15):
    m = bpy.data.materials.new(name); m.use_backface_culling = False; m.surface_render_method = "BLENDED"
    nt = m.node_tree; nt.nodes.clear()
    o = nt.nodes.new("ShaderNodeOutputMaterial"); mix = nt.nodes.new("ShaderNodeMixShader")
    tr = nt.nodes.new("ShaderNodeBsdfTransparent"); pb = nt.nodes.new("ShaderNodeBsdfPrincipled")
    lw = nt.nodes.new("ShaderNodeLayerWeight"); lw.inputs["Blend"].default_value = 0.45
    inv = nt.nodes.new("ShaderNodeMath"); inv.operation = "SUBTRACT"; inv.inputs[0].default_value = 1.0
    pw = nt.nodes.new("ShaderNodeMath"); pw.operation = "POWER"; pw.inputs[1].default_value = 1.6
    mul = nt.nodes.new("ShaderNodeMath"); mul.operation = "MULTIPLY"; mul.inputs[1].default_value = alpha
    c = (*R.lin(col)[:3], 1.0)
    pb.inputs["Base Color"].default_value = c; pb.inputs["Roughness"].default_value = 1.0
    pb.inputs["Emission Color"].default_value = c; pb.inputs["Emission Strength"].default_value = emit
    L = nt.links.new
    L(lw.outputs["Facing"], inv.inputs[1]); L(inv.outputs[0], pw.inputs[0]); L(pw.outputs[0], mul.inputs[0])
    L(mul.outputs[0], mix.inputs[0]); L(tr.outputs[0], mix.inputs[1]); L(pb.outputs[0], mix.inputs[2]); L(mix.outputs[0], o.inputs[0])
    return m

def puffs(name, items, mat):
    """items: (centre, radius, z-squash). One mesh of low-poly icospheres (PS2 billows)."""
    bm = bmesh.new()
    for (c, r, sq) in items:
        res = bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1.0)
        bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ Matrix.Diagonal((r, r, r * sq, 1)), verts=res["verts"])
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); me.materials.append(mat)
    o.visible_shadow = True
    return o

def arc(deg, s, depth):
    """point on the front: s = metres along the edge from the front centre, depth = metres in from the edge (toward the court)"""
    a = math.radians(deg) + s / EDGE_R; r = EDGE_R - depth
    return Vector((r * math.cos(a), r * math.sin(a), 0))

def cold_smoke(rng):
    """the ambient Cold Smoke all round the edge: pale, thin, low"""
    it = []
    for i in range(170):
        a = rng.uniform(0, 2 * math.pi); r = rng.uniform(EDGE_R + 2, MAPH + 14)
        it.append((Vector((r * math.cos(a), r * math.sin(a), rng.uniform(0.5, 3))), rng.uniform(5, 9), 0.45))
    puffs("ColdSmoke", it, fog_mat("FOG_cold", "#A8B0B8", 0.32, 0.35))

def look_A(rng, w=40, dpt=13):
    m = fog_mat("FOG_A", "#3C3A3C", 0.9, 0.06); it = []
    for i in range(int(w * dpt / 7)):
        s, d = rng.uniform(-w / 2, w / 2), rng.uniform(0, dpt)
        edge = 1.0 - (abs(s) / (w / 2)) ** 3
        h = (8 + 3 * rng.random()) * edge * (0.55 + 0.45 * (1 - d / dpt) ** 0.3)
        c = arc(FRONT_DEG, s, d); c.z = rng.uniform(0.3, max(0.5, h * 0.7))
        it.append((c, rng.uniform(3, 5.5) * (0.6 + 0.4 * edge), 0.8))
    for i in range(int(w / 2.5)):                                     # the rolling lip: low billows pushed forward
        s = rng.uniform(-w / 2 + 3, w / 2 - 3); c = arc(FRONT_DEG, s, dpt + rng.uniform(0, 3)); c.z = 1.2
        it.append((c, rng.uniform(2.2, 3.4), 0.6))
    puffs("Front_A", it, m)

def look_B(rng, w=40, dpt=13):
    m = fog_mat("FOG_B", "#403C3C", 0.85, 0.06); it = []
    for i in range(int(w * dpt / 5)):
        s, d = rng.uniform(-w / 2, w / 2), rng.uniform(0, dpt)
        c = arc(FRONT_DEG, s, d); c.z = rng.uniform(0.2, 1.2); it.append((c, rng.uniform(3, 5), 0.32))
    for t in range(5):                                                # tongues reaching toward the court along the walk-in
        s0 = -w / 2 + (t + 0.5) * w / 5 + rng.uniform(-2, 2); L = rng.uniform(10, 22)
        for k in range(int(L / 2.2)):
            c = arc(FRONT_DEG, s0 + rng.uniform(-1, 1) * k * 0.2, dpt + k * 2.2); c.z = 0.3
            it.append((c, 2.6 - 1.6 * k / (L / 2.2), 0.3))
    for s in (-w / 2, w / 2):                                         # end stacks: the front's width reads from anywhere
        for k in range(14):
            c = arc(FRONT_DEG, s + k * 0.35, 2 + rng.uniform(-1, 1)); c.z = 1 + k * 1.6
            it.append((c, 1.6 + k * 0.17, 1.0))
    puffs("Front_B", it, m)

def look_C(rng, w=40, dpt=13):
    m = fog_mat("FOG_C", "#383840", 0.88, 0.05); it = []
    n = 6
    for j in range(n):
        s = -w / 2 + (j + 0.5) * w / n + rng.uniform(-1.5, 1.5); H = rng.uniform(18, 25); base = arc(FRONT_DEG, s, rng.uniform(2, dpt - 2))
        lean = Vector((math.cos(math.radians(FRONT_DEG + 90)), math.sin(math.radians(FRONT_DEG + 90)), 0)) * 0.18
        for k in range(int(H / 1.5)):
            z = k * 1.5; c = base + lean * z + Vector((rng.uniform(-0.4, 0.4), rng.uniform(-0.4, 0.4), z))
            it.append((c, 1.4 + z * 0.12, 1.0))
    for i in range(int(w * dpt / 9)):
        s, d = rng.uniform(-w / 2, w / 2), rng.uniform(0, dpt)
        c = arc(FRONT_DEG, s, d); c.z = rng.uniform(0.3, 1.5); it.append((c, rng.uniform(2.5, 4), 0.5))
    puffs("Front_C", it, m)

def raiders(rng, w=40, dpt=13):
    """a few Siphon-sized blocks stepping out of the fog (scale only)"""
    parts = []
    for i in range(7):
        c = arc(FRONT_DEG, rng.uniform(-w / 2 + 3, w / 2 - 3), dpt + rng.uniform(1, 9))
        parts.append(R.p_box((c.x - 0.6, c.y - 0.6, 0), (c.x + 0.6, c.y + 0.6, 1.1)))
    R.obj("Raiders", parts, "raider")

def base_scene():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    R.MATS.clear()
    R.PAL.update(raider="#7A2E22")
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"
    sc.eevee.taa_render_samples = 48
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.42, 0.46, 0.52, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.2; sun.angle = math.radians(8)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    sc.view_settings.view_transform = "Standard"
    rng = random.Random(11)
    R.obj("Ground", [R.p_box((-MAPH - 40, -MAPH - 40, -0.2), (MAPH + 40, MAPH + 40, 0))], "fc_ground")
    R.obj("MapEdge", [R.p_box((-MAPH, -MAPH, 0), (MAPH, -MAPH + 0.3, 0.05)), R.p_box((-MAPH, MAPH - 0.3, 0), (MAPH, MAPH, 0.05)),
                      R.p_box((-MAPH, -MAPH, 0), (-MAPH + 0.3, MAPH, 0.05)), R.p_box((MAPH - 0.3, -MAPH, 0), (MAPH, MAPH, 0.05))], "fc_foot")
    FC.engine_standin()
    for k in range(4):
        for side in (-1, 1): FC.piece(k, side, rng)
    for (x, y) in ((-6, -42), (8, -40), (-30, -62), (-14, -66), (20, -64), (-40, -80), (-22, -84)): P.drill(x, y)
    P.driver(-2.0, -47.0)
    return rng

def nodeify():
    """Eevee needs node colours: copy each PH_ material's diffuse colour into its Principled base"""
    for m in bpy.data.materials:
        if not m.name.startswith("PH_"): continue
        pb = next((n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
        if pb is None:
            nt = m.node_tree; nt.nodes.clear(); pb = nt.nodes.new("ShaderNodeBsdfPrincipled"); o = nt.nodes.new("ShaderNodeOutputMaterial")
            nt.links.new(pb.outputs[0], o.inputs[0])
        pb.inputs["Base Color"].default_value = m.diffuse_color; pb.inputs["Roughness"].default_value = 0.85

def shot(name, cam, w=1600, h=900):
    sc = bpy.context.scene; sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = os.path.join(RD, "SF_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)

def cams():
    fc = arc(FRONT_DEG, 0, 6)
    tgt = (fc * 0.72); tgt.z = 2
    a = FC.iso_cam("C_iso", tuple(tgt), 125)
    b = R.cam("C_pulpit", (0, -24.5, 3.9 + 1.6), look=(fc.x, fc.y, 5.0), lens=22); b.data.clip_end = 3000
    return a, b

if __name__ == "__main__":
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else ["A", "B", "C"]
    for L in argv:
        rng = base_scene()
        cold_smoke(rng); {"A": look_A, "B": look_B, "C": look_C}[L](rng); raiders(rng)
        nodeify()
        a, b = cams()
        shot("%s_iso" % L, a); shot("%s_pulpit" % L, b)
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PH_SmokeFront_%s_s0_%s.blend" % (L, VER)))
