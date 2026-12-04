# Stage 0 grey box: Wall v3 (Systems - Wall v3.md, option 1: one breakable wall, 4.0 m, Factorio-style break-in).
# Office Art 3D, 2026-12-04 (road map M1: "Wall v3 on the Gasket footing; wreck and ruin looks").
# 1 x 1 tile, origin = tile centre on the ground (as Wall.Make). Total height 4.0 m = Fight.WallH (wall_h).
#   Plinth  0 - 0.6 m  old stone, the Gasket footing's colour and height. On the Gasket's wall row the code hides
#                      `Plinth` (the Gasket stone is already there, 0.6 m), so the wall reads as steel stacked on the footing.
#   Body    0.6 - 3.88 m bolted steel plates, half-ribs at both side edges (two tiles side by side make one full rib)
#   Cap     3.88 - 4.0 m
# States are sibling groups under the root; the code shows one: Whole (default), Damaged (< half hp), Wreck (the
# break-in hole: low and passable), Ruin (old abandoned wall for map dressing). The plinth is shared by all four.
# Run: blender -b --factory-startup --python tools/blender/make_wall_v3_s0.py
# Output: ArtSource/Buildings/Wall/PH_Wall_s0_v03.{blend,fbx} + renders/*_v03_* (never overwritten). v01 is kept.
import bpy, math, os, sys, random
from mathutils import Vector

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_colour_plan as P
import make_creatures_s0 as Cr
import make_buildings_s0 as B
R = V.R

VER = "v03"; B.VER = VER; DATE = "2026-12-04"
D = os.path.join(B.BASE, "Wall"); RD = os.path.join(D, "renders"); STEM = "PH_Wall_s0_" + VER
for p in (os.path.join(D, STEM + ".fbx"), os.path.join(RD, "Wall_s0_%s_states.png" % VER)):
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
H, PL, CAP = 4.0, 0.6, 0.12

Cr.JOBS.update({
    "GasketStone": ("#C4BCB0", 0),   # = the Gasket's whole stone (make_forecourt_s0 fc_stone)
    "GasketFoot":  ("#8E877D", 0),   # = the Gasket footing slab
    "WallPlate":   ("#7C7F86", 0),   # steel plate (building-steel family, a touch lighter than machines)
    "WallRib":     ("#5C5F66", 0),
    "Soot":        ("#4E4943", 0),   # damaged (colour plan)
    "HotCrack":    ("#FF5A2E", 2.5), # damaged cracks (colour plan)
    "Slag":        ("#5E4E44", 0),   # wrecked: slag, never black (colour plan)
    "RuinStone":   ("#A8A096", 0),   # = Gasket broken stone
    "RuinRust":    ("#6A5A4E", 0),
})
part, empty, frustum, tree, box = Cr.part, Cr.empty, Cr.frustum, Cr.tree, B.box
rng = random.Random(3)

def plates(z0, z1, job_plate="WallPlate", job_rib="WallRib", dent=None):
    """steel plate slab 0.8 m thick (inside the plinth lip), seams every ~0.8 m, half-ribs at x +-0.5."""
    pl = [box((-0.5, -0.4, z0), (0.5, 0.4, z1))]
    ribs = [box((-0.5, -0.46, z0), (-0.44, 0.46, z1)), box((0.44, -0.46, z0), (0.5, 0.46, z1))]
    z = z0 + 0.8
    while z < z1 - 0.2:
        ribs += [box((-0.44, -0.42, z - 0.025), (0.44, -0.4, z + 0.025)), box((-0.44, 0.4, z - 0.025), (0.44, 0.42, z + 0.025))]
        z += 0.8
    return pl, ribs

def wall_v3():
    root = empty("PH_Wall", (0, 0, 0), size=0.4)
    plinth = part("Plinth", [box((-0.5, -0.5, 0), (0.5, 0.5, PL - 0.04)), box((-0.52, -0.52, PL - 0.04), (0.52, 0.52, PL))],
                  "GasketStone", (0, 0, 0), root)
    part("PlinthFoot", [box((-0.5, -0.62, -0.02), (0.5, 0.62, 0.1))], "GasketFoot", (0, 0, 0), plinth)   # the Gasket footing slab lip
    # ---- Whole ----
    whole = empty("Whole", (0, 0, PL), root)
    pl, ribs = plates(PL, H - CAP)
    part("Body", pl, "WallPlate", (0, 0, PL), whole)
    part("Ribs", ribs, "WallRib", (0, 0, PL), whole)
    part("Cap", [box((-0.52, -0.46, H - CAP), (0.52, 0.46, H))], "WallRib", (0, 0, H - CAP), whole)
    part("Band", [box((-0.5, -0.43, 3.45), (0.5, 0.43, 3.55))], "OwnerBand", (0, 0, 3.45), whole)
    # ---- Damaged: same outline, a dented plate, soot, two hot cracks ----
    dmg = empty("Damaged", (0, 0, PL), root)
    pl, ribs = plates(PL, H - CAP)
    part("Body_D", pl + [box((-0.3, -0.36, 1.4), (0.25, -0.4, 2.2))], "Soot", (0, 0, PL), dmg)        # dent pushed in on the outer face
    part("Ribs_D", ribs, "WallRib", (0, 0, PL), dmg)
    part("Cap_D", [frustum((0, 0, H - CAP), (0.03, 0, H - 0.02), 1.04, 0.92, 1.0, 0.9)], "WallRib", (0, 0, H - CAP), dmg)
    part("Band_D", [box((-0.5, -0.43, 3.45), (0.5, 0.43, 3.55))], "OwnerBand", (0, 0, 3.45), dmg)
    cracks = [box((-0.22, -0.415, 1.5), (-0.17, -0.4, 2.3)), box((-0.17, -0.415, 2.25), (0.2, -0.4, 2.3)),
              box((0.1, -0.415, 2.6), (0.14, -0.4, 3.1)), box((0.1, 0.4, 1.2), (0.14, 0.415, 1.9))]
    part("Cracks", cracks, "HotCrack", (0, -0.4, 2.0), dmg)
    # ---- Wreck: the break-in hole. Plinth + bent stubs to ~1.1 m, slag, rubble spill; passable ----
    wr = empty("Wreck", (0, 0, PL), root)
    stubs = [frustum((-0.4, 0, PL), (-0.48, -0.05, 1.15), 0.14, 0.86, 0.1, 0.8), frustum((0.42, 0, PL), (0.5, 0.06, 0.95), 0.14, 0.86, 0.1, 0.8)]
    part("Stubs", stubs, "Slag", (0, 0, PL), wr)
    bits = []
    for i in range(7):
        x, y = rng.uniform(-0.35, 0.35), rng.uniform(-0.9, 0.9); s = rng.uniform(0.12, 0.26)
        z0 = PL if abs(y) < 0.5 else 0.0
        bits.append(frustum((x, y, z0), (x + rng.uniform(-0.05, 0.05), y, z0 + s), s * 1.4, s * 1.1, s, s * 0.8))
    part("Rubble", bits, "Slag", (0, 0, PL), wr)
    # ---- Ruin: an old wall nobody owns: stone to ~1.6 m, one leaning rusted plate to ~2.4 m; no owner band ----
    ru = empty("Ruin", (0, 0, PL), root)
    part("RuinStone", [frustum((0, 0, PL), (0.04, 0, 1.25), 0.98, 0.9, 0.86, 0.8), frustum((-0.15, 0, 1.25), (-0.2, 0, 1.6), 0.6, 0.8, 0.45, 0.7)],
         "RuinStone", (0, 0, PL), ru)
    part("RuinPlate", [frustum((0.25, 0.05, 1.25), (0.38, 0.08, 2.4), 0.36, 0.08, 0.3, 0.06)], "RuinRust", (0.25, 0, 1.25), ru)
    # sockets / helpers
    empty("Socket_BreakIn", (0, -0.55, 1.0), root)        # where the break-in marker and alarm sit (outer face)
    empty("Socket_Mend", (0, 0.55, 1.2), root)            # where the mending sparks show (inner face)
    for nm, (z0, z1) in (("COL_Whole", (0, H)), ("COL_Wreck", (0, PL))):   # the wreck collider is the plinth only: raiders walk through
        c = part(nm, [box((-0.5, -0.5, z0), (0.5, 0.5, z1))], "WallRib", (0, 0, 0), root); c.hide_render = True
    return root, dict(kind="box", sx=1.0, sy=1.0, sz=H, cz=H / 2)

def show(root, state):
    for o in tree(root):
        nm = o.name.split(".")[0]                         # duplicates get .001 suffixes
        if nm in ("Whole", "Damaged", "Wreck", "Ruin"):
            for c in tree(o): c.hide_render = (nm != state); c.hide_viewport = (nm != state)
        if o.name.startswith("COL_"): o.hide_render = True

def only_whole(): r, s = wall_v3(); show(r, "Whole"); return r, s

def states_view(path):
    V.reset(); Cr.MAT.clear(); Cr.ground()
    P.C.clear(); P.C.update(P.DRAFT)
    # a 9-tile run on a Gasket footing strip: whole, whole, damaged, whole, WRECK (break-in), whole, damaged, whole, ruin
    seq = ["Whole", "Whole", "Damaged", "Whole", "Wreck", "Whole", "Damaged", "Whole", "Ruin"]
    for i, st in enumerate(seq):
        r, _ = wall_v3(); show(r, st); r.location = (i - 4, 0, 0)
    P.player(-0.2, 2.2, face=0)
    P.finish("haze")
    c = R.cam("C_states", (6.5, -11.0, 5.2), look=(0, 0, 1.8), lens=32)
    V.shoot(c, [("Wall v3, stage 0: 4.0 m steel on the 0.6 m Gasket-stone plinth. A 9-tile run, outer face", "bone"),
                ("whole | damaged (soot, dent, hot cracks) | WRECK = the break-in hole, passable | ruin (unowned). Driver 1.8 m", "bone")], path)

def main():
    os.makedirs(RD, exist_ok=True)
    V.reset(); Cr.MAT.clear()
    root, spec = wall_v3(); show(root, "Whole")
    for o in tree(root): o.hide_viewport = False          # export every state; the code toggles them
    v, t, area = Cr.audit(root)
    for o in tree(root):
        if "pivot_world" in o: del o["pivot_world"]
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(D, STEM + ".blend"), copy=True)
    Cr.export_fbx(root, os.path.join(D, STEM + ".fbx"))
    B.check_renders("Wall", only_whole, RD, lambda: R.cam("C_hero", (4.6, -6.2, 4.0), look=(-0.6, 0, 1.9), lens=35), 6.0)
    states_view(os.path.join(RD, "Wall_s0_%s_states.png" % VER))
    open(os.path.join(D, "log.md"), "a", encoding="utf-8").write(
        "| %s | %s | s0 | %d | %d | %.2f | %.2f | flat colour | Office Art 3D | wall v3: 4.0 m, Gasket-stone plinth, states Whole/Damaged/Wreck/Ruin, COL_Whole + COL_Wreck |\n" % (VER, DATE, v, t, area, (v / area) ** 0.5))
    print("STATS Wall v3 verts %d tris %d (all four states)" % (v, t), flush=True)
    print("ALL DONE", flush=True)

if __name__ == "__main__":
    main()
