"""Glowplug A stage 1 model v01 (DECIDED 12-03: low wolf, fins on the spine; build = yes, director 12-03). Office Art Director.
From the Glowplug A refined v01 build guide (reports/board/img/Art - Glowplug A refined v01.png):
~2.8 m plug tip to rear legs (~3.3 m with the tail); back line ~1.2 m, fin tips ~1.65 m (under the Master's head);
head = one spark plug held low and level like a lance: ringed collar (5 rings), pale ceramic band, threaded screw tip ~0.6 m;
only the very tip glows #FF7040. 6 bent curved fins neck to hip, biggest over the shoulders; 4 coiled-spring piston legs with
hooked clawed feet, front legs reaching forward; body of riveted plate boxes; a thin cable tail ending in loose DULL copper wires
(not lit: the refined sheet's orange tail ends were an Art pass artefact). Eyes #B8452E, not lit.
+X forward, +Y = its left, Z up. Eevee + ray tracing (never Cycles), ortho, the Master (1.8 m, no gun) beside it.
Renders: ArtSource/Creatures/Glowplug/renders/s1A_v01/GpA_s1_{front,side,back,threeq}_v01.png (+ stats.txt).
Saves ArtSource/Creatures/Glowplug/PH_GlowplugA_s1_v01.blend (+ .fbx beside it, NOT in GrandEngine/Assets).
Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_glowplug_a_s1_v01.py
"""
import bpy, math, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R
import creature_s1_common as C
from creature_s1_common import group, add, cyl, cone, box, ring, ellipsoid, prism, chain

VER = "v01"
DIR = os.path.join(R.ROOT, "ArtSource", "Creatures", "Glowplug")
BLEND = os.path.join(DIR, "PH_GlowplugA_s1_%s.blend" % VER)
RDIR = os.path.join(DIR, "renders", "s1A_" + VER)
if os.path.exists(BLEND) or os.path.exists(RDIR):
    sys.exit("exists: bump VER, never overwrite")
os.makedirs(RDIR)

R.PAL.update(gp_body="#7A3A2E", gp_plate="#6A2E28", gp_worn="#8A4A3A", gp_dark="#4A2620", gp_rivet="#8A6A5A",
             spring="#4C4F57", steel="#3E3A40", ceramic="#A89E88", copper="#8A5A3A", eye="#B8452E", tell="#FF7040",
             **C.MASTER_PAL)


def glowplug_a():
    g = group("GlowplugA")
    # body: riveted plate boxes, shoulders a little higher than the hips (back line ~1.2 m)
    segs = [(-1.25, -0.8, 0.78, 1.08, 0.24), (-0.82, -0.3, 0.76, 1.14, 0.27), (-0.32, 0.18, 0.74, 1.2, 0.3), (0.16, 0.56, 0.72, 1.16, 0.28)]
    add(g, "Body", [box((x0, -w, z0), (x1, w, z1)) for (x0, x1, z0, z1, w) in segs], "gp_plate")
    add(g, "BodyUnder", [box((-1.15, -0.18, 0.62), (0.45, 0.18, 0.78))], "gp_dark")
    add(g, "PlateSeams", [box((x - 0.03, -0.31, 0.73), (x + 0.03, 0.31, 1.21)) for x in (-0.8, -0.31, 0.17)], "gp_worn")
    add(g, "Rivets", [cyl((x, s * 0.31, z), (x, s * 0.34, z), 0.025, 6) for x in (-1.0, -0.55, -0.05, 0.36) for z in (0.85, 1.05) for s in (-1, 1)], "gp_rivet")
    # neck collar: 5 rings, then the plug held low and level like a lance (axis z ~0.92)
    zc = 0.92
    add(g, "Collar", [ring((0.6 + i * 0.085, 0, zc), "x", 0.3 - i * 0.012, 0.18, 0.06, 10) for i in range(5)], "steel")
    add(g, "CollarCore", [cyl((0.56, 0, zc), (0.99, 0, zc), 0.2, 10)], "gp_dark")
    add(g, "Hex", [cyl((0.99, 0, zc), (1.07, 0, zc), 0.27, 6)], "steel")
    add(g, "Ceramic", [cyl((1.07, 0, zc), (1.33, 0, zc), 0.22, 10, 0.2)], "ceramic")
    add(g, "Thread", [cyl((1.33, 0, zc), (1.8, 0, zc), 0.15, 8, 0.09)], "steel")
    add(g, "ThreadRings", [ring((1.38 + i * 0.07, 0, zc), "x", 0.165 - i * 0.009, 0.1, 0.025, 8) for i in range(6)], "spring")
    add(g, "Tip", [cone((1.8, 0, zc), (1.92, 0, zc), 0.07, 6)], "tell")
    add(g, "Eyes", [box((0.62, s * 0.28, 1.0), (0.7, s * 0.31, 1.05)) for s in (-1, 1)], "eye")
    # fins: 6 bent curved blades, neck to hip, the biggest over the shoulders, swept back
    fins = []
    for (x, base, h, sw) in [(0.48, 1.14, 0.3, 0.18), (0.22, 1.18, 0.45, 0.26), (-0.06, 1.19, 0.47, 0.3), (-0.38, 1.15, 0.38, 0.28),
                             (-0.68, 1.12, 0.3, 0.24), (-0.98, 1.07, 0.2, 0.18)]:
        poly = [(x + 0.14, base), (x - 0.2, base), (x - 0.2 - sw * 0.6, base + h * 0.6), (x - 0.1 - sw, base + h), (x + 0.02 - sw * 0.5, base + h * 0.7)]
        fins.append(prism(poly, "y", -0.035, 0.035))
    add(g, "Fins", fins, "gp_body")
    # legs: coiled-spring pistons, hooked clawed feet; front legs reach forward
    for s in (-1, 1):
        for (nm, hip, knee, foot, fx) in [("Front", (0.36, s * 0.34, 0.82), (0.6, s * 0.42, 0.56), (0.72, s * 0.44, 0.1), 0.25),
                                          ("Rear", (-0.98, s * 0.3, 0.84), (-0.75, s * 0.4, 0.52), (-1.02, s * 0.42, 0.1), 0.2)]:
            hip, knee, foot = Vector(hip), Vector(knee), Vector(foot)
            add(g, nm + "Hip%d" % s, [cyl(hip - Vector((0, s * 0.06, 0)), hip + Vector((0, s * 0.08, 0)), 0.12, 8)], "steel")
            add(g, nm + "Upper%d" % s, [cyl(hip, knee, 0.09, 6)], "gp_body")
            add(g, nm + "Knee%d" % s, [cyl(knee - Vector((0, 0.07, 0)), knee + Vector((0, 0.07, 0)), 0.09, 8)], "steel")
            add(g, nm + "Rod%d" % s, [cyl(knee, foot, 0.04, 6)], "steel")
            coils = [ring(tuple(knee.lerp(foot, 0.12 + 0.11 * i)), "z", 0.11, 0.07, 0.035, 8) for i in range(7)]
            add(g, nm + "Spring%d" % s, coils, "spring")
            add(g, nm + "Foot%d" % s, [box((foot.x - 0.16, foot.y - 0.11, 0.0), (foot.x + 0.12, foot.y + 0.11, 0.12))], "gp_plate")
            add(g, nm + "Claws%d" % s, [cone((foot.x + 0.1, foot.y + d, 0.08), (foot.x + 0.1 + fx, foot.y + d, 0.0), 0.04, 5) for d in (-0.07, 0.07)], "steel")
    # cable tail: arcs up from the rump, ends in loose dull copper wires (not lit)
    tp = [Vector((-1.25, 0, 0.98)), Vector((-1.45, 0, 1.12)), Vector((-1.68, 0, 1.12)), Vector((-1.85, 0, 1.0)), Vector((-1.95, 0, 0.84))]
    add(g, "Tail", chain(tp, 0.04, 6), "steel")
    end = tp[-1]
    add(g, "Wires", [cyl(end, end + Vector((-0.18 + 0.05 * k, 0.05 * (k - 1.5), -0.16 + 0.04 * k)), 0.012, 4) for k in range(4)], "copper")
    return g


sc = C.scene_setup()
G = glowplug_a()
M = C.master((0.0, 1.3, 0.0))
C.finish_materials(emit={"tell": 2.5}, metal={"steel", "spring", "gp_rivet", "copper", "m_steel", "m_steel_hi", "m_dark"}, shiny={"m_steel_hi"})
C.light_and_render(sc, G, M, RDIR, "GpA_s1", VER, cen=(-0.35, 0.2, 0.9), ortho=5.2,
                   master_at={"front": (0.0, 1.25, 0), "side": (-2.45, 0.0, 0), "back": (0.0, 1.25, 0), "threeq": (-1.4, 1.5, 0)},
                   lights=[("TipLight", "#FF7040", 10, (2.0, 0, 0.92))], blend=BLEND)
