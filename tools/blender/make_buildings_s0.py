# Stage 0 grey boxes for the first-side buildings players look at most: Drill (2x2 and the 3x3 big drill), Wall, Smelter.
# Art Director, 2026-12-01 (work list #14). Same method as the creatures (make_creatures_s0.py):
# sized to today's code (Deposit.cs Drill.Place / Machine.Body / Smelter, Fight.cs Wall), one object per moving or
# code-driven part with its pivot, sockets as empties, materials named by job (draft colours; swap by material).
# Run: blender -b --factory-startup --python tools/blender/make_buildings_s0.py
# Output: ArtSource/Buildings/<Asset>/PH_<Asset>_s0_v01.{blend,fbx} + renders/ + log.md (never overwritten)
#
# Axes: front (the code's local +Z, Grid.Rot(dir)) is Blender -Y; exported forward -Z / up Y like the relic.
# Origin = the root's origin in code: tile centre at ground for Wall and Smelter; for the Drill the deposit centre,
# 0.5 m up (the drill stands on the deposit's 0.5 m base).
import bpy, math, os, sys
from mathutils import Vector

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_colour_plan as P
import make_creatures_s0 as Cr      # part(), empty(), frustum(), gem(), tree(), audit(), collider(), flat_mat(), export_fbx()
R = V.R

VER = "v01"
BASE = os.path.join(V.ROOT, "ArtSource", "Buildings")

Cr.JOBS.update({
    "Steel":      ("#6B6E78", 0),     # machine body
    "SteelDark":  ("#55575C", 0),     # frames, feet, pipes
    "Brick":      ("#7A6A60", 0),     # furnace body
    "OwnerBand":  ("#F2B226", 0),     # "yours" band (draft colour plan)
    "OreTint":    ("#8C9199", 0),     # drill head; code sets the ore colour
    "StatusLamp": ("#5ED16A", 3.0),   # working lamp
    "FurnaceGlow":("#FF6A1A", 3.0),   # code drives the emission (Glow())
    "OutMarker":  ("#B8B2A6", 0),     # output chute; today orange, but orange is enemy light in the draft plan, so pale steel + shape
    "WallBody":   ("#8A8478", 0),
    "WallCap":    ("#8E9199", 0),
})
part, empty, frustum, tree = Cr.part, Cr.empty, Cr.frustum, Cr.tree

def cyl(a, b, r, n=8, r2=None): return R.p_cyl(a, b, r, n, r2)
def box(mn, mx): return R.p_box(mn, mx)

# ---------- Drill: footprint s x s on its deposit. Today: frame (s-0.2) x 0.4, tower 0.45s x 0.7s, spinning head ----------
def drill(s=2, name="PH_Drill"):
    root = empty(name, (0, 0, 0), size=0.5)
    f = s - 0.2; h = f / 2; top = 0.4 + 0.7 * s          # tower top (today: 0.4 + 0.7 s)
    feet = []
    for sx in (-1, 1):
        for sy in (-1, 1):
            xa, xb = sorted((sx * h, sx * (h - 0.28))); ya, yb = sorted((sy * h, sy * (h - 0.28)))
            feet.append(box((xa, ya, 0), (xb, yb, 0.12)))
    frame = part("Frame", [box((-h, -h, 0.12), (h, h, 0.4))] + feet, "SteelDark", (0, 0, 0), root)   # plate on 4 feet
    tw = 0.45 * s
    tower = part("Tower", [frustum((0, 0, 0.4), (0, 0, top), tw, tw, tw * 0.78, tw * 0.78)], "Steel", (0, 0, 0.4), frame)
    part("Band", [frustum((0, 0, top - 0.3), (0, 0, top - 0.18), tw * 0.83 + 0.04, tw * 0.83 + 0.04, tw * 0.81 + 0.04, tw * 0.81 + 0.04)],
         "OwnerBand", (0, 0, top - 0.3), tower)
    hr = 0.15 * s   # today's head: a cylinder 0.3 s wide
    head = part("Head", [cyl((0, 0, top), (0, 0, top + 0.3), hr, 8), box((-hr * 0.2, -hr - 0.12, top + 0.05), (hr * 0.2, -hr + 0.02, top + 0.25))],
                "OreTint", (0, 0, top), tower)                         # spins about Z; the tooth shows the spin
    part("Shaft", [cyl((0, 0, -0.5), (0, 0, 0.12), 0.12 * s, 6)], "SteelDark", (0, 0, 0.12), frame)   # bit into the deposit
    hop = part("Hopper", [frustum((0, -h + 0.05, 0.4), (0, -h - 0.05, 0.85), 0.5 * s * 0.6, 0.35, 0.6 * s * 0.6, 0.45)], "Steel", (0, -h, 0.4), frame)
    empty("Socket_Buffer", (0, -h - 0.02, 0.8), hop)                   # where the buffered ore shows (Siphons rob it)
    part("Lamp", [cyl((tw / 2 + 0.06, -tw / 2 - 0.06, 0.4), (tw / 2 + 0.06, -tw / 2 - 0.06, 0.55), 0.06, 6)], "StatusLamp", (tw / 2 + 0.06, -tw / 2 - 0.06, 0.4), frame)
    empty("Socket_Charge", (0, 0, 0.6 + 0.7 * s + 0.6), root)          # today's charge orb spot
    return root, dict(kind="box", sx=s - 0.2, sy=s - 0.2, sz=top + 0.3, cz=(top + 0.3) / 2)

# ---------- Wall: 1 x 1 tile, block 1.4 m + cap 0.12 (Fight.cs) ----------
def wall():
    root = empty("PH_Wall", (0, 0, 0), size=0.4)
    blk = part("Block", [frustum((0, 0, 0), (0, 0, 1.4), 1.0, 1.0, 0.9, 0.9),
                         box((-0.5, -0.5, 0), (-0.38, 0.5, 0.35)), box((0.38, -0.5, 0), (0.5, 0.5, 0.35))],   # footing lips
               "WallBody", (0, 0, 0), root)
    part("Cap", [frustum((0, 0, 1.4), (0, 0, 1.52), 1.04, 1.04, 0.98, 0.98)], "WallCap", (0, 0, 1.4), blk)
    part("Band", [frustum((0, 0, 1.28), (0, 0, 1.34), 0.94, 0.94, 0.93, 0.93)], "OwnerBand", (0, 0, 1.28), blk)
    return root, dict(kind="box", sx=1.0, sy=1.0, sz=1.52, cz=0.76)

# ---------- Smelter: 1 x 1, body 0.94 x 1.1, output spout at the front, glow window at the back (Machine.Body) ----------
def smelter():
    root = empty("PH_Smelter", (0, 0, 0), size=0.4)
    body = part("Furnace", [frustum((0, 0, 0), (0, 0, 1.1), 0.94, 0.94, 0.8, 0.8)], "Brick", (0, 0, 0), root)
    part("Band", [frustum((0, 0, 0.92), (0, 0, 0.98), 0.85, 0.85, 0.84, 0.84)], "OwnerBand", (0, 0, 0.92), body)
    part("Hood", [frustum((0, 0, 1.1), (0, 0, 1.25), 0.84, 0.84, 0.5, 0.5)], "SteelDark", (0, 0, 1.1), body)
    part("Stack", [cyl((0.18, 0.18, 1.2), (0.18, 0.18, 1.75), 0.11, 8)], "SteelDark", (0.18, 0.18, 1.2), body)
    part("Window", [box((-0.25, 0.43, 0.42), (0.25, 0.47, 0.67))], "FurnaceGlow", (0, 0.45, 0.55), body)   # back (-Z in Unity), as today
    part("Out", [box((-0.2, -0.53, 0.1), (0.2, -0.41, 0.35)), box((-0.14, -0.6, 0.12), (0.14, -0.53, 0.2))], "OutMarker", (0, -0.47, 0.22), body)
    empty("Socket_Out", (0, -0.5, 0.3), root)                          # where processed ore leaves (the front tile)
    part("Lamp", [cyl((0.34, -0.34, 1.1), (0.34, -0.34, 1.22), 0.05, 6)], "StatusLamp", (0.34, -0.34, 1.1), body)
    return root, dict(kind="box", sx=0.94, sy=0.94, sz=1.1, cz=0.55)

# ---------- renders ----------
def deposit(s, ore="#8C9199"):
    m = Cr.flat_mat("M_dep_base", "#5F5A54", 0); mb = Cr.flat_mat("M_dep_ore", ore, 0)
    for mm, hx in ((m, "#5F5A54"), (mb, ore)):     # lit, not emissive
        mm.node_tree.nodes.clear(); out = mm.node_tree.nodes.new("ShaderNodeOutputMaterial")
        b = mm.node_tree.nodes.new("ShaderNodeBsdfPrincipled"); b.inputs["Base Color"].default_value = R.lin(hx)
        mm.node_tree.links.new(b.outputs[0], out.inputs[0])
    o = V.obj("Deposit", [box((-(s - 0.05) / 2, -(s - 0.05) / 2, 0), ((s - 0.05) / 2, (s - 0.05) / 2, 0.5))], "#5F5A54"); o.data.materials[0] = m
    bits = []
    for i in range(s * s * 2 + 2):
        a = 2.4 * i; r = (s * 0.42) * (0.25 + 0.75 * ((i * 37) % 10) / 10); z = 0.32 + 0.06 * s
        x, y = r * math.cos(a), r * math.sin(a)
        if abs(x) < 0.55 and abs(y) < 0.55: continue
        bits.append(box((x - 0.14, y - 0.14, 0.5), (x + 0.14, y + 0.14, 0.5 + 0.2)))
    if bits:
        b = V.obj("Bits", bits, "#8C9199"); b.data.materials[0] = mb

def check_renders(name, maker, rd, hero, ortho, lift=0.0, setup=None):
    V.reset(); Cr.MAT.clear(); Cr.ground()
    root, spec = maker(); root.location.z = lift
    if setup: setup()
    wire = Cr.flat_mat("M_collider", "#F2F0E6", 1.0); dot = Cr.flat_mat("M_pivot", "#73B3FF", 2.0)
    col = Cr.collider(spec, wire); col.location.z += lift
    P.C.clear(); P.C.update(P.DRAFT)
    P.player(-1.6 - spec["sx"] / 2, 0.6, face=-90, fight=False)
    P.finish("haze")
    _, t, _ = Cr.audit(root)
    path = lambda tag: os.path.join(rd, "%s_s0_%s_%s.png" % (name, VER, tag))
    V.shoot(hero(), [("%s, stage 0 grey box (%d tris)" % (name, t), "bone"),
                     ("White wire = today's size in code. The Driver for scale.", "bone")], path("hero"))
    for o in bpy.context.scene.objects:      # hide the Driver for the x-ray views
        if o.type == "MESH" and o.parent is None and o.name not in ("Ground", "Deposit", "Bits", "Collider_today") and o not in tree(root):
            o.hide_render = True
    dots = Cr.pivot_marks(root, None, dot)
    sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "MATERIAL"; sh.show_xray = True; sh.xray_alpha = 0.55
    sh.show_shadows = False; sh.show_cavity = False
    cz = spec["cz"] + lift
    V.shoot(R.cam("C_front", (0, -14, cz), look=(0, 0, cz), ortho=ortho), [("Front (x-ray): blue dots = pivots and sockets", "bone")], path("front"))
    V.shoot(R.cam("C_side", (14, 0, cz), look=(0, 0, cz), ortho=ortho), [("Side (x-ray): the front faces left, +Z in Unity", "bone")], path("side"))

def build(name, maker, hero, ortho, lift=0.0, setup=None):
    d = os.path.join(BASE, name); rd = os.path.join(d, "renders"); os.makedirs(rd, exist_ok=True)
    stem = "PH_%s_s0_%s" % (name, VER)
    V.reset(); Cr.MAT.clear()
    root, spec = maker()
    v, t, area = Cr.audit(root)
    for o in tree(root):
        if "pivot_world" in o: del o["pivot_world"]
    blend = os.path.join(d, stem + ".blend")
    if os.path.exists(blend): print("EXISTS, not overwriting:", blend)
    else: bpy.ops.wm.save_as_mainfile(filepath=blend, copy=True)
    Cr.export_fbx(root, os.path.join(d, stem + ".fbx"))
    check_renders(name, maker, rd, hero, ortho, lift, setup)
    lp = os.path.join(d, "log.md")
    line = "| %s | 2026-12-01 | s0 | %d | %d | %.2f | %.2f | flat colour | Art Director | first stage-0 grey box (work list #14) |\n" % (VER, v, t, area, (v / area) ** 0.5)
    if not os.path.exists(lp):
        open(lp, "w", encoding="utf-8").write("# PH_%s log\n\n| Version | Date | Stage | Verts | Tris | Area m² | Density √(v/area) | Texels | Who | What changed |\n|---|---|---|---|---|---|---|---|---|---|\n" % name + line)
    print("STATS %s verts %d tris %d area %.2f density %.2f" % (name, v, t, area, (v / area) ** 0.5))

def factory_view(path):
    V.reset(); Cr.MAT.clear(); Cr.ground()
    P.C.clear(); P.C.update(P.DRAFT)
    def at(r, x, y, z=0.0, yaw=0.0): r.location = (x, y, z); r.rotation_euler = (0, 0, math.radians(yaw))
    for (x, y, s) in ((-4.5, 1.5, 2), (-1.5, 1.5, 2), (-3.0, -2.0, 3)):
        r, _ = drill(s, "PH_Drill" if s == 2 else "PH_BigDrill"); at(r, x, y, 0.5)
        n0 = set(bpy.context.scene.objects); deposit(s, "#D97333" if s == 3 else "#8C9199")
        for o in set(bpy.context.scene.objects) - n0: o.location = (x, y, 0)
    for i, x in enumerate((1.5, 2.5, 3.5)):
        r, _ = smelter(); at(r, x, 3.0, 0, 0)
    P.belt(1.5, 1.6, 3.5, 1.6, items=((2.0, 1.6, "ore_iron"), (3.0, 1.6, "ore_copper")))
    for y in range(-5, 6):
        r, _ = wall(); at(r, 6.5, y)
    P.player(4.4, -1.5, face=180)
    P.finish("haze")
    yaw, pitch = math.radians(45), math.radians(35)
    dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
    look = Vector((0.6, 1.3, 0.9))
    c = R.cam("C_fac", tuple(look - dvec * 40), look=tuple(look), ortho=1000 / 54.0)
    V.shoot(c, [("Factory view at the game's zoom (about 54 px per metre)", "bone"),
                ("Drills (2x2 and big 3x3), smelters, a wall line, the Driver", "bone")], path)

def main():
    build("Drill", lambda: drill(2), lambda: R.cam("C_hero", (4.4, -5.6, 3.6), look=(-0.3, 0, 1.1), lens=35), 6.0, lift=0.5, setup=lambda: deposit(2))
    build("BigDrill", lambda: drill(3, "PH_BigDrill"), lambda: R.cam("C_hero", (6.0, -7.6, 4.8), look=(-0.4, 0, 1.4), lens=35), 8.0, lift=0.5, setup=lambda: deposit(3, "#D97333"))
    build("Wall", wall, lambda: R.cam("C_hero", (2.8, -3.6, 2.4), look=(-0.6, 0, 0.8), lens=35), 3.8)
    build("Smelter", smelter, lambda: R.cam("C_hero", (2.6, -3.4, 2.4), look=(-0.6, 0, 0.8), lens=35), 3.8)
    os.makedirs(os.path.join(BASE, "renders"), exist_ok=True)
    fp = os.path.join(BASE, "renders", "Buildings_s0_%s_factory.png" % VER)
    if not os.path.exists(fp): factory_view(fp)

if __name__ == "__main__":
    main()
