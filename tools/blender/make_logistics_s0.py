# Stage 0 grey boxes for logistics: Belt and Inserter. Art Director, 2026-12-01 (work list #17).
# Same method as make_buildings_s0.py: sized to today's code (Deposit.cs BeltTile.Make, Machines2.cs Inserter.Make),
# one object per code-driven part with its pivot, sockets as empties, materials named by job (draft colours).
# Run: blender -b --factory-startup --python tools/blender/make_logistics_s0.py
# Output: ArtSource/Buildings/<Asset>/PH_<Asset>_s0_v01.{blend,fbx} + renders/ + log.md (never overwritten)
# Front (code local +Z) = Blender -Y; origin = tile centre on the ground.
import bpy, math, os, sys
from mathutils import Vector

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_colour_plan as P
import make_creatures_s0 as Cr
import make_buildings_s0 as B
R = V.R

VER = "v01"
B.VER = VER

Cr.JOBS.update({
    "BeltFrame":   ("#4A4C52", 0),    # side rails and frame
    "BeltSurface": ("#55575C", 0),    # the moving surface: neutral so items carry the colour (draft plan)
    "FlowArrow":   ("#B8B2A6", 0),    # direction marks; pale steel = "this way out", same as the smelter's Out chute
    "Roller":      ("#6B6E78", 0),
    "InserterArm": ("#6B6E78", 0),    # today yellow; the draft plan keeps yellow for thin "yours" bands
})
part, empty, frustum, tree, box, cyl = Cr.part, Cr.empty, Cr.frustum, Cr.tree, B.box, B.cyl

# ---------- Belt: track 0.92 x 0.12 x 1 tile, chevrons pointing forward, a corner filler at x +-0.3 ----------
def belt():
    root = empty("PH_Belt", (0, 0, 0), size=0.3)
    track = part("Track", [box((-0.46, -0.5, 0.0), (-0.38, 0.5, 0.16)), box((0.38, -0.5, 0.0), (0.46, 0.5, 0.16)),   # side rails
                           box((-0.38, -0.5, 0.0), (0.38, 0.5, 0.06))], "BeltFrame", (0, 0, 0), root)                    # floor
    part("Surface", [box((-0.38, -0.5, 0.06), (0.38, 0.5, 0.12))], "BeltSurface", (0, 0, 0.12), track)   # stage 1: scroll its UVs
    for nm, y in (("Roller_F", -0.44), ("Roller_B", 0.44)):
        part(nm, [cyl((-0.37, y, 0.07), (0.37, y, 0.07), 0.055, 6)], "Roller", (0, y, 0.07), track)       # spin about X
    # chevron: a flat arrow pointing to the front (-Y), like today's two 45-degree bars
    a = [(-0.2, 0.12), (0.0, -0.12), (0.2, 0.12), (0.2, 0.02), (0.0, -0.22), (-0.2, 0.02)]
    v = [(x, y, 0.121) for x, y in a] + [(x, y, 0.135) for x, y in a]
    f = [(0, 1, 4, 5), (1, 2, 3, 4), (6, 11, 10, 7), (7, 10, 9, 8)] + [(i, (i + 1) % 6, 6 + (i + 1) % 6, 6 + i) for i in range(6)]
    part("Chevron", [(v, f)], "FlowArrow", (0, 0, 0.12), track)
    part("Corner", [box((-0.25, -0.2, 0.0), (0.25, 0.2, 0.13))], "BeltSurface", (0, 0, 0), root)          # code moves it to x +-0.3 and hides it
    empty("Socket_ItemLine", (0, 0, 0.28), root)                                                          # item centres ride at 0.28 m
    return root, dict(kind="box", sx=0.92, sy=1.0, sz=0.15, cz=0.075)

# ---------- Inserter: base 0.6 x 0.2, boom at 0.3 m swings 180 degrees about Y, arm reaches 0.65 m forward ----------
def inserter():
    root = empty("PH_Inserter", (0, 0, 0), size=0.3)
    base = part("Base", [frustum((0, 0, 0), (0, 0, 0.2), 0.6, 0.6, 0.5, 0.5)], "SteelDark", (0, 0, 0), root)
    arrow = [(-0.12, 0.05), (0.0, -0.17), (0.12, 0.05)]
    part("BaseArrow", [([(x, y, 0.201) for x, y in arrow] + [(x, y, 0.21) for x, y in arrow], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)])],
         "FlowArrow", (0, 0, 0.2), base)                                                                   # points to the front: where it drops
    empty("Socket_Filter", (0, 0, 0.2), root)                                                             # the filter tag sits here
    boom = part("Boom", [cyl((0, 0, 0.2), (0, 0, 0.36), 0.1, 8),                                          # hub, turns about Z (Unity Y)
                         box((-0.06, -0.65, 0.28), (0.06, 0.05, 0.36))], "InserterArm", (0, 0, 0.3), base)
    part("Band", [cyl((0, 0, 0.3), (0, 0, 0.34), 0.105, 8)], "OwnerBand", (0, 0, 0.3), boom)
    claw = part("Claw", [box((-0.1, -0.7, 0.2), (-0.06, -0.58, 0.36)), box((0.06, -0.7, 0.2), (0.1, -0.58, 0.36))], "Roller", (0, -0.6, 0.32), boom)
    empty("Socket_Hand", (0, -0.6, 0.42), boom)                                                           # today's hand item spot (0, 0.12, 0.6)
    return root, dict(kind="box", sx=0.6, sy=0.6, sz=0.36, cz=0.18)

# ---------- factory view: a drill line feeding a smelter, with a corner ----------
def factory_view(path):
    V.reset(); Cr.MAT.clear(); Cr.ground()
    P.C.clear(); P.C.update(P.DRAFT)
    def at(r, x, y, yaw=0.0, z=0.0): r.location = (x, y, z); r.rotation_euler = (0, 0, math.radians(yaw))
    d, _ = B.drill(2); at(d, -3.5, 0.5, 0, 0.5)
    n0 = set(bpy.context.scene.objects); B.deposit(2)
    for o in set(bpy.context.scene.objects) - n0: o.location = (-3.5, 0.5, 0)
    ins, _ = inserter(); at(ins, -2.0, 0.5, 90)                 # drill (west) -> belt (east): front = +X
    # belt runs east along y=0.5, turns north at x=2, ends at the smelter
    items = {(-1, 0.5): "#8C9199", (1, 0.5): "#8C9199", (2, 2.5): "#8C9199"}
    for x in range(-1, 2):
        b, _ = belt(); at(b, x, 0.5, 90)
    c, _ = belt(); at(c, 2, 0.5, 180)                          # corner tile: flows north, fed from its side
    for o in tree(c):
        if o.name.startswith("Corner"): o.location = (0.3, 0, 0)   # code: corner.localPosition = (+-0.3, 0, 0)
    for y in (1.5, 2.5):
        b, _ = belt(); at(b, 2, y, 180)
    ins2, _ = inserter(); at(ins2, 2, 3.5, 180)
    s, _ = B.smelter(); at(s, 2, 4.5, 180)
    for i, ((x, y), hx) in enumerate(items.items()):
        V.PAL[hx] = hx
        V.obj("Item", [box((x - 0.15, y - 0.15, 0.13), (x + 0.15, y + 0.15, 0.43))], hx)
    P.player(-0.5, -2.2, face=90)
    P.finish("haze")
    yaw, pitch = math.radians(45), math.radians(35)
    dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
    look = Vector((-0.3, 1.4, 0.4))
    cam = R.cam("C_fac", tuple(look - dvec * 40), look=tuple(look), ortho=1000 / 54.0)
    V.shoot(cam, [("Factory view at the game's zoom (about 54 px per metre)", "bone"),
                  ("Drill, inserter, belts with a corner, inserter, smelter", "bone")], path)

def main():
    B.build("Belt", belt, lambda: R.cam("C_hero", (1.6, -2.0, 1.3), look=(-0.2, 0, 0.1), lens=35), 1.6)
    B.build("Inserter", inserter, lambda: R.cam("C_hero", (1.5, -1.9, 1.3), look=(-0.25, 0, 0.2), lens=35), 1.6)
    fp = os.path.join(B.BASE, "renders", "Logistics_s0_%s_factory.png" % VER)
    if not os.path.exists(fp): factory_view(fp)

if __name__ == "__main__":
    main()
