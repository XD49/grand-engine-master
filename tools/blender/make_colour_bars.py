# Colour plan #6 add-on: bar piles on the P2 bar shelf (Art, 2026-12-02). The colour plan itself is LOCKED (art-colours, 2026-12-01);
# this checks only the new pieces since then: iron and copper bars stacked on the 9 x 2 brass shelf in front of the engine face,
# next to ore piles, the Driver (yellow = yours) and a Siphon carrying copper. Three options, each in iso and third person.
# Uses the locked DRAFT colours (make_colour_plan.py). Eevee + ray tracing (house rule).
# Run: blender -b --factory-startup --python tools/blender/make_colour_bars.py
# Output: ArtSource/Board/Colours/bars_*_v01.png (+ a grey squint of the pick)
import bpy, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
import make_colour_plan as CP
V, R = CP.V, CP.R
VER = "v01"
OUT = CP.OUT

OPTS = {   # shelf dish + lip, iron bar, copper bar
    "A": dict(title="A: as modelled (brass shelf)", shelf="#C9A227", lip="#9C7A1E", bar_iron="#B4B9C2", bar_copper="#D9773A"),
    "B": dict(title="B: dark steel shelf (yellow stays for your things)", shelf="#5E6168", lip="#4E5156", bar_iron="#B4B9C2", bar_copper="#D9773A"),
    "C": dict(title="C: B + cool iron bars (apart from steel machines)", shelf="#5E6168", lip="#4E5156", bar_iron="#AEC0D6", bar_copper="#D9773A"),
}

def bar(x, y, z, job, along_y=True):
    """the s0 ingot: 0.35 x 0.3 x 0.7, 3 cm draft, 2 cm top chamfer; long side across the shelf (y) by default"""
    W, Hh, L, D, CH = 0.35, 0.30, 0.70, 0.03, 0.02
    hw, hl = (W / 2, L / 2) if along_y else (L / 2, W / 2)
    def ring(zz, d): return [(x - hw + d, y - hl + d, z + zz), (x + hw - d, y - hl + d, z + zz), (x + hw - d, y + hl - d, z + zz), (x - hw + d, y + hl - d, z + zz)]
    v = ring(0, 0) + ring(Hh - CH, D) + ring(Hh, D + CH)
    f = [(3, 2, 1, 0), (8, 9, 10, 11)] + [(a + i, a + (i + 1) % 4, b + (i + 1) % 4, b + i) for a, b in ((0, 4), (4, 8)) for i in range(4)]
    return v, f

def scene(o):
    V.reset(); CP.C.clear(); CP.C.update(CP.DRAFT); CP.C.update({k: v for k, v in o.items() if k != "title"})
    CP.ground_checker()
    CP.box("EngineFace", (-9, 0, 0), (9, 3, 2.2), "relic")                      # step 0 of the engine, face at y = 0 (camera side -y)
    CP.box("Step1", (-8, 1.5, 2.2), (8, 4, 4.4), "relic")
    for x in (-3, 0, 3):                                                         # the 3 bar mouths (dark), brass frames
        CP.box("Mouth", (x - 0.3, -0.01, 1.1), (x + 0.3, 0.0, 1.5), "soot")
        for a in (x - 0.36, x + 0.3): CP.box("MouthFrame", (a, -0.06, 1.1), (a + 0.06, 0, 1.56), "lip")
        CP.box("MouthFrame", (x - 0.36, -0.06, 1.5), (x + 0.36, 0, 1.56), "lip")
    CP.box("ShelfPlinth", (-4.5, -2.0, 0), (4.5, 0, 0.40), "rock")              # P2 shelf: plinth, dish floor 0.42, lip to 0.5
    CP.box("ShelfDish", (-4.5, -2.0, 0.40), (4.5, 0, 0.42), "shelf")
    CP.box("ShelfLip", (-4.5, -2.0, 0.42), (4.5, -1.9, 0.5), "lip")
    for sx in (-1, 1): CP.box("ShelfLipEnd", (sx * 4.5 - (0.1 if sx > 0 else 0), -2.0, 0.42), (sx * 4.5 + (0.1 if sx < 0 else 0), 0, 0.5), "lip")
    iron, copper = [], []
    for zone, xs, lst, layers in (("iron", (-4.1, -3.7, -3.3, -2.9, -2.5), iron, (5, 4, 2)), ("copper", (2.5, 2.9, 3.3, 3.7), copper, (4, 3, 1)),
                                  ("any_i", (-0.6, -0.2), iron, (1,)), ("any_c", (0.2,), copper, (1,))):
        for lay, n in enumerate(layers):
            for i in range(n):
                for row in ((-1.45,) if lay else (-1.45, -0.6)):
                    lst.append(bar(xs[i] + 0.2 * (lay % 2), row, 0.42 + lay * 0.30, None))
    V.obj("BarsIron", iron, CP.k("bar_iron")); V.obj("BarsCopper", copper, CP.k("bar_copper"))
    CP.pile(-6.5, -4.0, "ore_iron", n=9, r=0.8); CP.pile(7.2, -1.6, "ore_copper", n=9, r=0.8); CP.pile(-7.6, -2.2, "coal", n=6)
    CP.machine(-6.8, -7.5, "smelter"); CP.machine(6.8, -7.6, "machine")
    CP.player(-1.0, -3.6, face=90, fight=False)
    CP.gleaner(4.6, -6.2, face=-60, sack="ore_copper")
    CP.finish("haze")
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True

def main():
    P = lambda n: os.path.join(OUT, "bars_%s_%s.png" % (n, VER))
    iso_paths, third_paths = [], []
    for key, o in OPTS.items():
        scene(o)
        CP.render(V.iso_cam((0, -2.5, 0.5), 17), [(o["title"], "bone")], P("iso_" + key)); iso_paths.append(P("iso_" + key))
        CP.render(R.cam("C_t", (-2.2, -9.5, 2.7), look=(0.3, -1.0, 0.7), vfov=55), [(o["title"] + "  (third person)", "bone")], P("third_" + key))
        third_paths.append(P("third_" + key))
    V.stack(iso_paths, P("iso_compare")); V.stack(third_paths, P("third_compare"))
    CP.grey(P("iso_B"), P("iso_B_grey"))
    V.save_blend(os.path.join(OUT, "PH_ColourBars_s0_%s.blend" % VER))

if __name__ == "__main__":
    main()
