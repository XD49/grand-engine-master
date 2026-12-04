# Stage-0 look test: the frost crust on ore in the sealed faces' ring-0 slots (LD start area v2). Art, 2026-12-02.
# A sealed side's slot holds that side's richer ore under a frost crust; it thaws when the side opens.
# One ore slot = a ring-0 "pair": 2 veins of 2x2 m with a 1-tile lane (5 x 2 m), flush ore (0.05 m). Copper here.
# Three looks, each with FROZEN (left) and THAWED (right) side by side:
#   A "Ice sheet": a clear blue-white slab over the vein, cracked; the ore glows dimly through it
#   B "Hoarfrost": white rime crystals grow on the ore and creep 1 m onto the ground; the ore is coated, not hidden
#   C "Cold Smoke cap": a low pale haze sits on the vein and the ore is drained to grey; colour comes back on thaw
# Thawed (all looks): wet dark ground ring, small meltwater puddles, the ore at full colour.
# Run: blender -b --factory-startup --python tools/blender/make_frostcrust_s0.py
import bpy, bmesh, math, os, sys, random
from mathutils import Vector, Matrix
sys.path.insert(0, os.path.dirname(__file__))
import make_smokefront_s0 as SF
import make_creatures_s0 as Cr
R, P = SF.R, SF.P
VER = "v01"
OUT = os.path.join(R.ROOT, "ArtSource", "Environment", "FrostCrust")
RD = os.path.join(OUT, "renders"); os.makedirs(RD, exist_ok=True)
ROW = {"A": 16.0, "B": 0.0, "C": -16.0}          # y of each look's row
FX, TX = -4.5, 4.5                              # x centre of the frozen / thawed slot

def clear_mat(name, col, alpha, rough=0.12):
    m = bpy.data.materials.new(name); m.surface_render_method = "BLENDED"; m.use_backface_culling = False
    nt = m.node_tree; nt.nodes.clear()
    o = nt.nodes.new("ShaderNodeOutputMaterial"); mix = nt.nodes.new("ShaderNodeMixShader"); mix.inputs[0].default_value = alpha
    tr = nt.nodes.new("ShaderNodeBsdfTransparent"); pb = nt.nodes.new("ShaderNodeBsdfPrincipled")
    c = (*R.lin(col)[:3], 1.0); pb.inputs["Base Color"].default_value = c; pb.inputs["Roughness"].default_value = rough
    pb.inputs["Emission Color"].default_value = c; pb.inputs["Emission Strength"].default_value = 0.12
    nt.links.new(tr.outputs[0], mix.inputs[1]); nt.links.new(pb.outputs[0], mix.inputs[2]); nt.links.new(mix.outputs[0], o.inputs[0])
    return m

def mesh_obj(name, parts, mat):
    o = R.obj(name, parts, "fc_ground"); o.data.materials.clear(); o.data.materials.append(mat); return o

def veins(cx, cy):
    """the two 2x2 veins of a ring-0 pair, x-centres cx-1.5 and cx+1.5"""
    return [(cx - 1.5, cy), (cx + 1.5, cy)]

def ore(cx, cy, key, rng, tag):
    """flush vein: a dark ore-bed plate 0.05 m, nuggets poking up to ~0.1 m"""
    bed, nug = [], []
    for vx, vy in veins(cx, cy):
        bed.append(R.p_box((vx - 1, vy - 1, 0), (vx + 1, vy + 1, 0.05)))
        for i in range(16):
            p = (vx + rng.uniform(-0.8, 0.8), vy + rng.uniform(-0.8, 0.8), 0.05)
            nug.append(Cr.gem(p, rng.uniform(0.1, 0.2), 5, rng.uniform(0.04, 0.08)))
    R.obj("OreBed_" + tag, bed, "orebed"); return R.obj("Ore_" + tag, nug, key)

def wet_ring(cx, cy, rng, tag):
    """thawed: a wet, dark ring of ground and a few meltwater puddles"""
    R.obj("Wet_" + tag, [R.p_box((cx - 3.6, cy - 1.8, 0), (cx + 3.6, cy + 1.8, 0.008))], "wet")
    pud = []
    for i in range(6):
        a = rng.uniform(0, 2 * math.pi); x, y = cx + 3.2 * math.cos(a), cy + 1.5 * math.sin(a); r = rng.uniform(0.25, 0.55)
        pud.append(R.p_cyl((x, y, 0.009), (x, y, 0.014), r, n=10))
    mesh_obj("Puddles_" + tag, pud, clear_mat("M_puddle_" + tag, "#6E7C88", 0.5, 0.03))

def look_A(cx, cy, rng):
    ice = []
    for vx, vy in veins(cx, cy):
        ice.append(R.p_box((vx - 1.15, vy - 1.15, 0), (vx + 1.15, vy + 1.15, 0.22)))
    mesh_obj("Ice_A", ice, clear_mat("M_ice", "#CFE6F2", 0.62, 0.08))
    cr = []
    for vx, vy in veins(cx, cy):                                          # cracks: thin white lines on the slab top
        for k in range(4):
            x0, y0 = vx + rng.uniform(-1, 1), vy + rng.uniform(-1, 1); a = rng.uniform(0, math.pi); L = rng.uniform(0.5, 1.2)
            x1, y1 = x0 + L * math.cos(a), y0 + L * math.sin(a)
            x1, y1 = max(vx - 1.1, min(vx + 1.1, x1)), max(vy - 1.1, min(vy + 1.1, y1))
            d = Vector((x1 - x0, y1 - y0, 0)); n = Vector((-d.y, d.x, 0)).normalized() * 0.02
            cr.append(([(x0 - n.x, y0 - n.y, 0.222), (x1 - n.x, y1 - n.y, 0.222), (x1 + n.x, y1 + n.y, 0.222), (x0 + n.x, y0 + n.y, 0.222)], [(0, 1, 2, 3)]))
    R.obj("IceCracks", cr, "rime")

def rime(cx, cy, rng, n, spread, h):
    sh = []
    for i in range(n):
        x, y = cx + rng.uniform(-spread[0], spread[0]), cy + rng.uniform(-spread[1], spread[1])
        r = rng.uniform(0.04, 0.09); hh = rng.uniform(0.6, 1.0) * h
        tip = (x + rng.uniform(-0.05, 0.05), y + rng.uniform(-0.05, 0.05), hh)
        v = [(x + r * math.cos(2 * math.pi * k / 4), y + r * math.sin(2 * math.pi * k / 4), 0.03) for k in range(4)] + [tip]
        sh.append((v, [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4), (3, 2, 1, 0)]))
    return sh

def look_B(cx, cy, rng):
    R.obj("FrostGround_B", [R.p_box((cx - 3.5, cy - 1.9, 0), (cx + 3.5, cy + 1.9, 0.012))], "frostground")
    R.obj("Rime_B", rime(cx, cy, rng, 260, (2.6, 1.1), 0.28), "rime")

def look_C(cx, cy, rng):
    R.obj("FrostGround_C", [R.p_box((cx - 3.0, cy - 1.6, 0), (cx + 3.0, cy + 1.6, 0.012))], "frostground")
    R.obj("Rime_C", rime(cx, cy, rng, 70, (2.6, 1.0), 0.12), "rime")
    it = []
    for i in range(12):
        it.append((Vector((cx + rng.uniform(-2.6, 2.6), cy + rng.uniform(-1, 1), rng.uniform(0.15, 0.3))), rng.uniform(0.6, 0.9), 0.35))
    SF.puffs("Haze_C", it, SF.fog_mat("FOG_haze", "#C8D2DC", 0.3, 0.4))

def label_plates():
    """tiny ground arrows: none (labels go on the card)"""

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    R.MATS.clear()
    R.PAL.update(orebed="#4A3A30", wet="#3E3B38", rime="#F2F6FA", frostground="#C9D3DC", ore_grey="#8C8A88", fc_ground="#7A756C")
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.54, 0.6, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.2; sun.angle = math.radians(6)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    sc.view_settings.view_transform = "Standard"
    rng = random.Random(5)
    R.obj("Ground", [R.p_box((-40, -40, -0.2), (40, 40, 0))], "fc_ground")
    for L, y in ROW.items():
        ore(FX, y, "ore_grey" if L == "C" else "ore_cu", rng, L + "f")
        {"A": look_A, "B": look_B, "C": look_C}[L](FX, y, rng)
        ore(TX, y, "ore_cu", rng, L + "t"); wet_ring(TX, y, rng, L)
    P.driver(0.0, 0.0)
    SF.nodeify()
    for L, y in ROW.items():
        SF.shot("crust_%s_iso" % L, SF.FC.iso_cam("C_" + L, (0, y, 0.1), 19.5, yaw=0))
    SF.shot("crust_all_game", SF.FC.iso_cam("C_all", (0, 0, 0.1), 60))
    import shutil
    for f in os.listdir(SF.RD):
        if f.startswith("SF_crust_"): shutil.move(os.path.join(SF.RD, f), os.path.join(RD, f[3:]))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PH_FrostCrust_s0_%s.blend" % VER))
