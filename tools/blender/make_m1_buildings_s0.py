# Stage 0 grey boxes for the 5 M1 machines that had none: Forge, Assembler, Lab, Splitter, Chest.
# Office Art 3D, 2026-12-04 (road map M1, Art 3D NOW). Same method as make_buildings_s0.py / make_logistics_s0.py:
# sized to today's code, one object per code-driven part with its pivot, sockets as empties, materials named by job.
#   Forge     Deposit.cs Forge.Make     Machine.Body 0.94 x 1.3, Out front, glow Window back, 3 charge orbs at 1.45 m
#   Assembler Assembler.cs Make         Machine.Body 0.94 x 0.9, Out front, Window back, Recipe flag 0.4 x 0.12 on top
#   Lab       Lab.cs Make               Machine.Body 0.94 x 0.7 + Dome (today its centre is at 0.45 m: buried in the body)
#   Splitter  Deposit.cs Splitter.Make  2 tiles wide (origin + right), track 1.9 x 0.12 x 1, body 1.9 x 0.5 x 0.35, filter flag over the left lane
#   Chest     Machines2.cs Chest.Make   box 0.86 x 0.6 x 0.86, band 0.9 x 0.08 at 0.45 m
# Run: blender -b --factory-startup --python tools/blender/make_m1_buildings_s0.py
# Output: ArtSource/Buildings/<Asset>/PH_<Asset>_s0_v01.{blend,fbx} + renders/ + log.md (never overwritten)
# Front (code local +Z) = Blender -Y; Unity +X = Blender +X; origin = the code root (tile centre on the ground;
# Splitter: the middle of its two tiles, as Splitter.Make places it).
import bpy, math, os, sys
from mathutils import Vector

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_colour_plan as P
import make_creatures_s0 as Cr
import make_buildings_s0 as B
import make_logistics_s0 as L      # belt jobs (BeltFrame, BeltSurface, FlowArrow, Roller)
R = V.R

VER = "v01"; B.VER = VER
DATE = "2026-12-04"
FACTORY_ONLY = "factory" in sys.argv
for nm in ([] if FACTORY_ONLY else ["Forge", "Assembler", "Lab", "Splitter", "Chest"]):
    p = os.path.join(B.BASE, nm, "PH_%s_s0_%s.fbx" % (nm, VER))
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)

Cr.JOBS.update({
    "CodeFlag":  ("#D8D8D8", 0),     # recipe / filter tag: code sets its colour (Refresh())
    "LabDome":   ("#8FB0C8", 0),     # pale glass; not field blue (that colour is the power field's)
    "Crate":     ("#6E6458", 0),     # chest body: low-colour, so ore piles carry the colour
    "Anvil":     ("#3E4046", 0),     # forge anvil / dark iron
})
part, empty, frustum, tree, box, cyl = Cr.part, Cr.empty, Cr.frustum, Cr.tree, B.box, B.cyl

def machine(name, h, body_job="Steel"):
    """Machine.Body: 0.94 square x h, Out chute at the front low, glow Window on the back at h/2."""
    root = empty(name, (0, 0, 0), size=0.4)
    body = part("Body", [frustum((0, 0, 0), (0, 0, h), 0.94, 0.94, 0.86, 0.86)], body_job, (0, 0, 0), root)
    part("Band", [frustum((0, 0, h - 0.16), (0, 0, h - 0.1), 0.885, 0.885, 0.875, 0.875)], "OwnerBand", (0, 0, h - 0.16), body)
    part("Out", [box((-0.2, -0.53, 0.1), (0.2, -0.43, 0.35)), box((-0.14, -0.6, 0.12), (0.14, -0.53, 0.2))], "OutMarker", (0, -0.47, 0.22), body)
    empty("Socket_Out", (0, -0.5, 0.3), root)
    wz = h * 0.5
    part("Window", [box((-0.25, 0.44, wz - 0.125), (0.25, 0.48, wz + 0.125))], "FurnaceGlow", (0, 0.46, wz), body)   # Glow() drives it
    part("Lamp", [cyl((0.36, -0.36, h), (0.36, -0.36, h + 0.1), 0.045, 6)], "StatusLamp", (0.36, -0.36, h), body)
    return root, body

# ---------- Forge: tall 1.3 m body, hood + chimney, anvil shelf at the front, 3 charge orb sockets at 1.45 m ----------
def forge():
    root, body = machine("PH_Forge", 1.3, "Brick")
    part("Hood", [frustum((0, 0, 1.3), (0, 0, 1.38), 0.9, 0.9, 0.8, 0.8)], "SteelDark", (0, 0, 1.3), body)
    part("Stack", [cyl((-0.26, 0.24, 1.3), (-0.26, 0.24, 1.9), 0.09, 8)], "SteelDark", (-0.26, 0.24, 1.3), body)
    part("Anvil", [box((-0.3, -0.56, 0.62), (0.3, -0.45, 0.68)), box((-0.18, -0.6, 0.68), (0.18, -0.46, 0.76))], "Anvil", (0, -0.5, 0.62), body)
    rack = part("ChargeRack", [box((-0.38, -0.08, 1.38), (0.38, 0.08, 1.42))], "SteelDark", (0, 0, 1.38), body)
    for i in range(3):   # today: spheres 0.22 at (-0.25 + 0.25 i, 1.45, 0)
        empty("Socket_Charge%d" % (i + 1), (-0.25 + 0.25 * i, 0, 1.45), rack)
    for sx in (-1, 1):   # intake slots on both sides: lens + cut aurite come in from any side but the front
        part("Intake_%s" % ("L" if sx < 0 else "R"), [box((sx * 0.47 - 0.03, -0.18, 0.55), (sx * 0.47 + 0.03, 0.18, 0.75))], "SteelDark", (sx * 0.47, 0, 0.55), body)
    return root, dict(kind="box", sx=0.94, sy=0.94, sz=1.3, cz=0.65)

# ---------- Assembler: 0.9 m body, two arms on top round the Recipe flag ----------
def assembler():
    root, body = machine("PH_Assembler", 0.9, "Steel")
    flag = part("Recipe", [box((-0.2, -0.2, 0.9), (0.2, 0.2, 1.02))], "CodeFlag", (0, 0, 0.9), body)   # today: 0.4 x 0.12 x 0.4 at 0.95
    for sx in (-1, 1):
        a = part("Arm_%s" % ("L" if sx < 0 else "R"),
                 [cyl((sx * 0.32, 0.25, 0.9), (sx * 0.32, 0.25, 1.15), 0.05, 6), box((sx * 0.32 - 0.03, -0.1, 1.1), (sx * 0.32 + 0.03, 0.28, 1.16))],
                 "SteelDark", (sx * 0.32, 0.25, 0.9), body)        # can swing about Z (Unity Y) while working
    empty("Socket_Work", (0, 0, 1.08), root)                       # where a part being made could show
    return root, dict(kind="box", sx=0.94, sy=0.94, sz=0.9, cz=0.45)

# ---------- Lab: 0.7 m body + dome on top (today's dome sits inside the body; here it sits on it) ----------
def lab():
    root, body = machine("PH_Lab", 0.7, "Steel")
    for o in list(tree(root)):
        if o.name.startswith("Out") or o.name == "Socket_Out": bpy.data.objects.remove(o, do_unlink=True)   # labs output nothing
    dome = part("Dome", [cyl((0, 0, 0.7), (0, 0, 0.92), 0.32, 8, 0.24), cyl((0, 0, 0.92), (0, 0, 1.02), 0.24, 8, 0.1)], "LabDome", (0, 0, 0.7), body)
    part("Ring", [cyl((0, 0, 0.7), (0, 0, 0.75), 0.36, 8)], "SteelDark", (0, 0, 0.7), body)
    for i in range(4):   # pack slots on all four sides (CanRotate false; takes from any side)
        a = i * math.pi / 2; x, y = 0.47 * math.sin(a), -0.47 * math.cos(a)
        part("PackSlot%d" % (i + 1), [box((x - 0.12 if abs(x) < 0.1 else x - 0.03, y - 0.03 if abs(x) < 0.1 else y - 0.12, 0.3),
                                          (x + 0.12 if abs(x) < 0.1 else x + 0.03, y + 0.03 if abs(x) < 0.1 else y + 0.12, 0.42))], "SteelDark", (x, y, 0.3), body)
    empty("Socket_Packs", (0, 0, 0.75), root)
    return root, dict(kind="box", sx=0.94, sy=0.94, sz=0.7, cz=0.35)

# ---------- Splitter: 2 tiles wide, one belt track, divider body across the middle, two exits at the front ----------
def splitter():
    root = empty("PH_Splitter", (0, 0, 0), size=0.4)
    track = part("Track", [box((-0.95, -0.5, 0.0), (-0.87, 0.5, 0.16)), box((0.87, -0.5, 0.0), (0.95, 0.5, 0.16)),
                           box((-0.87, -0.5, 0.0), (0.87, 0.5, 0.06))], "BeltFrame", (0, 0, 0), root)
    for nm, x in (("Surface_L", -0.5), ("Surface_R", 0.5)):
        s = part(nm, [box((x - 0.37, -0.5, 0.06), (x + 0.37, 0.5, 0.12))], "BeltSurface", (x, 0, 0.12), track)
        a = [(-0.15, 0.1), (0.0, -0.1), (0.15, 0.1), (0.15, 0.02), (0.0, -0.18), (-0.15, 0.02)]
        v = [(x + px_, py - 0.28, 0.121) for px_, py in a] + [(x + px_, py - 0.28, 0.135) for px_, py in a]
        f = [(0, 1, 4, 5), (1, 2, 3, 4), (6, 11, 10, 7), (7, 10, 9, 8)] + [(i, (i + 1) % 6, 6 + (i + 1) % 6, 6 + i) for i in range(6)]
        part("Chevron" + nm[-2:], [(v, f)], "FlowArrow", (x, -0.28, 0.12), track)
    body = part("Body", [box((-0.95, -0.175, 0.12), (0.95, 0.175, 0.5)),                       # today 1.9 x 0.5 x 0.35, centred
                         box((-0.04, -0.5, 0.12), (0.04, -0.175, 0.3))], "Steel", (0, 0, 0.12), root)   # divider fin between the exits
    part("Band", [box((-0.96, -0.18, 0.42), (0.96, 0.18, 0.46))], "OwnerBand", (0, 0, 0.42), body)
    part("Filter", [box((-0.68, -0.18, 0.5), (-0.32, 0.18, 0.7))], "CodeFlag", (-0.5, 0, 0.5), body)  # today at (-0.5, 0.5, 0): over the left lane
    for nm, x in (("Socket_InL", -0.5), ("Socket_InR", 0.5)): empty(nm, (x, 0.5, 0.28), root)
    for nm, x in (("Socket_OutL", -0.5), ("Socket_OutR", 0.5)): empty(nm, (x, -0.5, 0.28), root)
    return root, dict(kind="box", sx=1.9, sy=1.0, sz=0.5, cz=0.25)

# ---------- Chest: box 0.86 x 0.6, band at 0.45, lid seam, corner straps ----------
def chest():
    root = empty("PH_Chest", (0, 0, 0), size=0.4)
    bx = part("Box", [frustum((0, 0, 0), (0, 0, 0.5), 0.86, 0.86, 0.86, 0.86)], "Crate", (0, 0, 0), root)
    part("Lid", [frustum((0, 0, 0.5), (0, 0, 0.6), 0.88, 0.88, 0.8, 0.8)], "SteelDark", (0, 0.43, 0.5), bx)   # hinge at the back edge: can open later
    part("Band", [frustum((0, 0, 0.45), (0, 0, 0.5), 0.9, 0.9, 0.9, 0.9)], "OwnerBand", (0, 0, 0.45), bx)
    straps = []
    for sx in (-1, 1):
        for sy in (-1, 1): straps.append(box((sx * 0.43 - 0.04, sy * 0.43 - 0.04, 0), (sx * 0.43 + 0.04, sy * 0.43 + 0.04, 0.45)))
    part("Straps", straps, "SteelDark", (0, 0, 0), bx)
    empty("Socket_Contents", (0, 0, 0.62), root)     # where a top-up pile / count tag could show
    return root, dict(kind="box", sx=0.86, sy=0.86, sz=0.6, cz=0.3)

def build(name, maker, hero, ortho):
    d = os.path.join(B.BASE, name); rd = os.path.join(d, "renders"); os.makedirs(rd, exist_ok=True)
    stem = "PH_%s_s0_%s" % (name, VER)
    V.reset(); Cr.MAT.clear()
    root, spec = maker()
    v, t, area = Cr.audit(root)
    for o in tree(root):
        if "pivot_world" in o: del o["pivot_world"]
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(d, stem + ".blend"), copy=True)
    Cr.export_fbx(root, os.path.join(d, stem + ".fbx"))
    B.check_renders(name, maker, rd, hero, ortho)
    lp = os.path.join(d, "log.md")
    if not os.path.exists(lp):
        open(lp, "w", encoding="utf-8").write("# PH_%s log\n\n| Version | Date | Stage | Verts | Tris | Area m² | Density √(v/area) | Texels | Who | What changed |\n|---|---|---|---|---|---|---|---|---|---|\n" % name +
            "| %s | %s | s0 | %d | %d | %.2f | %.2f | flat colour | Office Art 3D | first stage-0 grey box (M1 road map) |\n" % (VER, DATE, v, t, area, (v / area) ** 0.5))
    print("STATS %s verts %d tris %d area %.2f density %.2f" % (name, v, t, area, (v / area) ** 0.5), flush=True)

def factory_view(path):
    V.reset(); Cr.MAT.clear(); Cr.ground()
    P.C.clear(); P.C.update(P.DRAFT)
    def at(r, x, y, yaw=0.0): r.location = (x, y, 0); r.rotation_euler = (0, 0, math.radians(yaw))
    r, _ = B.smelter(); at(r, -3.0, 1.0)
    r, _ = forge(); at(r, -1.5, 1.0)
    r, _ = assembler(); at(r, 0.0, 1.0)
    r, _ = assembler(); at(r, 1.5, 1.0)
    for x in (3.5, 5.0): r, _ = lab(); at(r, x, 1.0)
    r, _ = splitter(); at(r, -0.5, -1.5)
    for x in (-3.0, 3.0): r, _ = chest(); at(r, x, -1.5)
    r, _ = L.inserter(); at(r, 1.5, -1.5)
    P.player(4.6, -1.6, face=180)
    P.finish("haze")
    yaw, pitch = math.radians(45), math.radians(35)
    dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
    look = Vector((0.8, -0.2, 0.6))
    c = R.cam("C_fac", tuple(look - dvec * 40), look=tuple(look), ortho=1000 / 54.0)
    V.shoot(c, [("M1 machines, stage 0, at the game's factory zoom (about 54 px per metre)", "bone"),
                ("smelter | forge | 2 assemblers | 2 labs  /  splitter | chests | inserter | the Driver", "bone")], path)

def main():
    if FACTORY_ONLY:
        fp = os.path.join(B.BASE, "renders", "M1_Buildings_s0_%s_factory.png" % VER)
        if os.path.exists(fp): sys.exit("exists: never overwrite " + fp)
        factory_view(fp); print("ALL DONE", flush=True); return
    hero = lambda: R.cam("C_hero", (2.6, -3.4, 2.4), look=(-0.6, 0, 0.8), lens=35)
    build("Forge", forge, lambda: R.cam("C_hero", (2.9, -3.8, 2.7), look=(-0.6, 0, 0.95), lens=35), 4.2)
    build("Assembler", assembler, hero, 3.8)
    build("Lab", lab, hero, 3.8)
    build("Splitter", splitter, lambda: R.cam("C_hero", (3.2, -4.0, 2.4), look=(-0.4, 0, 0.3), lens=35), 4.2)
    build("Chest", chest, lambda: R.cam("C_hero", (2.4, -3.1, 2.0), look=(-0.6, 0, 0.5), lens=35), 3.4)
    fp = os.path.join(B.BASE, "renders", "M1_Buildings_s0_%s_factory.png" % VER)
    if not os.path.exists(fp): factory_view(fp)
    print("ALL DONE", flush=True)

if __name__ == "__main__":
    main()
