"""Siphon A stage 1 model v01 (DECIDED 12-03: gorilla hunch, stalk lantern; build = yes, director 12-03). Office Art Director.
From the Siphon A refined v01 build guide (reports/board/img/Art - Siphon A refined v01.png):
body ~1.25 m to the back plate, ~1.4 m over the ore, lantern at ~1.5 m (shorter than the Master); ~1.5 m wide at the fists;
knuckle-walks on long thick arms, short bent legs tucked under, shoulders the highest point; no face: a ribbed hose snout
hangs from under the cape to the ground; riveted back plate, torn rag cape (skirt of rag points), ore sack + dark ore on top;
one bent stalk bolted at the back plate curling forward, the square lantern hanging in front, the only light (#FFB04A).
+X forward, +Y = its left, Z up. Eevee + ray tracing (never Cycles), ortho, the Master (1.8 m, no gun) beside it.
Renders: ArtSource/Creatures/Siphon/renders/s1A_v01/SiA_s1_{front,side,back,threeq}_v01.png (+ stats.txt).
Saves ArtSource/Creatures/Siphon/PH_SiphonA_s1_v01.blend (+ .fbx beside it, NOT in GrandEngine/Assets).
Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_siphon_a_s1_v01.py
"""
import bpy, math, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R
import creature_s1_common as C
from creature_s1_common import group, add, cyl, cone, box, ring, ellipsoid, prism, chain

VER = "v01"
DIR = os.path.join(R.ROOT, "ArtSource", "Creatures", "Siphon")
BLEND = os.path.join(DIR, "PH_SiphonA_s1_%s.blend" % VER)
RDIR = os.path.join(DIR, "renders", "s1A_" + VER)
if os.path.exists(BLEND) or os.path.exists(RDIR):
    sys.exit("exists: bump VER, never overwrite")
os.makedirs(RDIR)

R.PAL.update(si_body="#7A3A2E", si_plate="#6A2E28", si_worn="#8A4A3A", si_dark="#4A2620", si_rivet="#8A6A5A",
             cape="#6E5A44", cape_hi="#8C7656", hose="#3E3A40", hose_rib="#4C4F57", ore="#46536E", iron="#3E3A40",
             glass="#FFB04A", **C.MASTER_PAL)


def siphon_a():
    g = group("SiphonA")
    # torso: hunched, shoulders the highest point, low at the front under the cape
    add(g, "Torso", [ellipsoid((-0.05, 0, 0.82), 0.58, 0.52, 0.36, 12, 7, 0.06, 2)], "si_body")
    add(g, "Chest", [ellipsoid((0.28, 0, 0.72), 0.3, 0.42, 0.3, 10, 6, 0.05, 4)], "si_dark")
    # arms: long and thick, from high shoulders down to big fists on the ground, wide
    for s in (-1, 1):
        sh, el, wr = Vector((0.18, s * 0.5, 1.02)), Vector((0.42, s * 0.74, 0.6)), Vector((0.48, s * 0.74, 0.26))
        add(g, "Shoulder%d" % s, [ellipsoid(tuple(sh), 0.24, 0.22, 0.22, 8, 5, 0.05, 5 + s)], "si_body")
        add(g, "UpperArm%d" % s, [cyl(sh, el, 0.19, 8, 0.16)], "si_body")
        add(g, "Forearm%d" % s, [cyl(el, wr, 0.17, 8, 0.15)], "si_worn")
        add(g, "Fist%d" % s, [box((0.32, s * 0.74 - 0.17, 0.0), (0.66, s * 0.74 + 0.17, 0.3))], "si_body")
        add(g, "Knuckles%d" % s, [box((0.64, s * 0.74 - 0.15 + k * 0.08, 0.02), (0.7, s * 0.74 - 0.09 + k * 0.08, 0.14)) for k in range(4)], "si_worn")
        # short bent legs tucked under
        hip, kn, ft = Vector((-0.35, s * 0.3, 0.6)), Vector((-0.18, s * 0.36, 0.32)), Vector((-0.34, s * 0.36, 0.06))
        add(g, "Thigh%d" % s, [cyl(hip, kn, 0.16, 7, 0.14)], "si_body")
        add(g, "Shin%d" % s, [cyl(kn, ft, 0.13, 7, 0.12)], "si_worn")
        add(g, "Foot%d" % s, [box((-0.5, s * 0.36 - 0.13, 0.0), (-0.12, s * 0.36 + 0.13, 0.12))], "si_dark")
    # riveted back plate over the hump
    add(g, "BackPlate", [box((-0.5, -0.46, 1.1), (0.32, 0.46, 1.2)), box((-0.62, -0.42, 0.9), (-0.5, 0.42, 1.16))], "si_plate")
    add(g, "PlateRivets", [cyl((x, y, 1.2), (x, y, 1.24), 0.03, 6) for x in (-0.38, -0.05, 0.22) for y in (-0.34, 0, 0.34)], "si_rivet")
    # torn rag cape: front skirt (the hose comes out under it), side skirts, back skirt of rag points
    def torn(w, top, bot, n, seed):
        import random as _r; rnd = _r.Random(seed); pts = [(-w, top), (w, top)]
        for i in range(n, -1, -1):
            y = -w + 2 * w * i / n
            pts.append((y, bot + (0.0 if i % 2 else rnd.uniform(0.12, 0.22))))
        return pts
    add(g, "CapeFront", [prism(torn(0.5, 1.12, 0.48, 8, 1), "x", 0.34, 0.37)], "cape")
    add(g, "CapeBack", [prism(torn(0.48, 1.12, 0.42, 8, 2), "x", -0.66, -0.63)], "cape")
    for s in (-1, 1):
        pts = [(x, z) for (x, z) in torn(0.48, 1.12, 0.56, 6, 3 + s)]
        add(g, "CapeSide%d" % s, [prism([(x - 0.13, z) for x, z in pts], "y", s * 0.5, s * 0.53)], "cape_hi")
    # ore sack + dark ore on top
    add(g, "Sack", [ellipsoid((-0.15, 0.0, 1.3), 0.42, 0.38, 0.17, 10, 5, 0.08, 6)], "cape")
    add(g, "SackStraps", [box((-0.2, -0.4, 1.12), (-0.1, 0.4, 1.47)), box((-0.55, -0.05, 1.12), (0.25, 0.05, 1.47))], "si_dark")
    add(g, "Ore", [ellipsoid((-0.25 + dx, dy, 1.44), 0.1, 0.09, 0.07, 6, 4, 0.2, 9 + i) for i, (dx, dy) in
                   enumerate([(0, 0), (0.18, 0.12), (0.12, -0.14), (-0.12, 0.15), (0.3, -0.02)])], "ore")
    # hose snout: ribbed, from under the cape to the ground
    hp = [Vector((0.3, 0, 0.66)), Vector((0.42, 0, 0.5)), Vector((0.47, 0, 0.32)), Vector((0.46, 0, 0.14)), Vector((0.52, 0, 0.04))]
    add(g, "Hose", chain(hp, 0.085, 8), "hose")
    ribs = []
    for i in range(len(hp) - 1):
        for t in (0.25, 0.75):
            p = hp[i].lerp(hp[i + 1], t); ax = "z" if abs((hp[i + 1] - hp[i]).z) > 0.1 else "x"
            ribs.append(ring(tuple(p), ax, 0.11, 0.08, 0.035, 8))
    add(g, "HoseRibs", ribs, "hose_rib")
    add(g, "HoseMouth", [ring((0.53, 0, 0.04), "z", 0.12, 0.07, 0.05, 8)], "iron")
    # the stalk: one bent rod bolted at the back plate, curling up and forward; the lantern hangs in front
    sp = [Vector((-0.42, 0, 1.18)), Vector((-0.4, 0, 1.5)), Vector((-0.25, 0, 1.75)), Vector((0.0, 0, 1.84)),
          Vector((0.25, 0, 1.8)), Vector((0.4, 0, 1.68))]
    add(g, "Stalk", chain(sp, 0.035, 6), "si_worn")
    add(g, "StalkBolt", [box((-0.5, -0.08, 1.16), (-0.34, 0.08, 1.26))], "iron")
    add(g, "Hanger", [cyl((0.4, 0, 1.68), (0.4, 0, 1.6), 0.012, 4)], "iron")
    add(g, "LanternFrame", [box((0.32, -0.08, 1.58), (0.48, 0.08, 1.61)), box((0.32, -0.08, 1.39), (0.48, 0.08, 1.42))] +
        [box((0.32 + dx, -0.08 + dy, 1.41), (0.34 + dx, -0.06 + dy, 1.59)) for dx in (0, 0.14) for dy in (0, 0.14)], "iron")
    add(g, "LanternGlass", [box((0.335, -0.065, 1.42), (0.465, 0.065, 1.58))], "glass")
    add(g, "LanternCap", [cone((0.4, 0, 1.61), (0.4, 0, 1.68), 0.1, 4)], "iron")
    return g


sc = C.scene_setup()
S = siphon_a()
M = C.master((0.0, 1.5, 0.0))
C.finish_materials(emit={"glass": 1.5}, metal={"hose", "hose_rib", "iron", "si_rivet", "m_steel", "m_steel_hi", "m_dark"}, shiny={"m_steel_hi"})
C.light_and_render(sc, S, M, RDIR, "SiA_s1", VER, cen=(0, 0.35, 0.9), ortho=3.6,
                   master_at={"front": (0.0, 1.45, 0), "side": (1.3, 0.0, 0), "back": (0.0, 1.45, 0), "threeq": (0.9, 1.4, 0)},
                   lights=[("LanternLight", "#FFB04A", 18, (0.4, 0, 1.5))], blend=BLEND)
