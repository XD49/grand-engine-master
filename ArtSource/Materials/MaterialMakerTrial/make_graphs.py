# ART-MM-1: writes the Material Maker 1.8 graphs (.ptex is JSON; open them in the program to edit by hand).  python make_graphs.py
# One tile = 1.6 m, so 128 px = 80 px per metre (the same as our lockers).
import json, os
HERE = os.path.dirname(os.path.abspath(__file__))
class G:
    def __init__(s): s.n, s.c, s.d = [], [], {}
    def add(s, name, typ, ins=(), seed=0, **p):
        s.d[name] = d = 1+max([s.d[(i if isinstance(i, str) else i[0])] for i in ins if i is not None] or [-1]); row = sum(v == d for v in s.d.values())
        s.n.append({"name": name, "type": typ, "node_position": {"x": d*330, "y": row*240}, "parameters": p, "seed_int": int(seed*1e6) if seed else 0, "seed": seed})
        for k, i in enumerate(ins):
            if i is not None: f, port = (i, 0) if isinstance(i, str) else i; s.c.append({"from": f, "from_port": port, "to": name, "to_port": k})
        return name
    # small words for the nodes used most
    def step(s, n, i, v, w=.03, inv=False): return s.add(n, "tones_step", [i], value=v, width=w, invert=inv)
    def ramp(s, n, i, *pts): return s.add(n, "colorize", [i], gradient={"type": "Gradient", "interpolation": 1, "points": [{"pos": p, "r": c[0], "g": c[1], "b": c[2], "a": 1} for p, c in pts]})
    def math(s, n, op, a, b=None, k=0., cl=False): return s.add(n, "math", [a, b], op=["add", "sub", "mul"].index(op) if op in ("add", "sub", "mul") else {"min": 13, "max": 14}[op], default_in1=0, default_in2=k, clamp=cl)
    def over(s, n, top, bottom, mask, amount=1, mode=0): return s.add(n, "blend", [top, bottom, mask], blend_type=mode, amount=amount)
    def noise(s, n, scale, it=4, pers=.55, kind=1, seed=.1, sy=None, folds=0): return s.add(n, "fbm2", [], seed, noise=kind, scale_x=scale, scale_y=sy or scale, folds=folds, iterations=it, persistence=pers, offset=0)
    def save(s, path, alb, met, rou, hgt, strength):
        s.add("normal", "normal_map2", [hgt], size=9, strength=strength, param2=0, buffer=True)
        s.add("Material", "material", [alb, met, rou, None, "normal"], albedo_color={"type": "Color", "r": 1, "g": 1, "b": 1, "a": 1}, metallic=1, roughness=1, emission_energy=1, normal=1, ao=1, depth_scale=1, size=9, sss=0)
        for suffix, src in (("colour", alb), ("metal", met), ("rough", rou), ("normal", "normal")): s.add("save_"+suffix, "export", [src], size=9, format=0, suffix="$project_"+suffix)
        s.write(path)
    def write(s, path): json.dump({"name": "graph", "label": "Graph", "type": "graph", "node_position": {"x": 0, "y": 0}, "parameters": {}, "nodes": s.n, "connections": s.c}, open(path, "w"), indent=1)
g3 = lambda v, w=0: (v+w, v, v-w)

# (a) forged dark steel: hammer marks 7 cm wide, bright only on the ridges between the marks in rubbed areas, frost only in the bottom of the marks in cold areas
g = G()
g.noise("scale_noise", 30, 5, .65, seed=.21); g.noise("big_noise", 5, 4, .5, seed=.37); g.noise("bend", 14, 3, .5, seed=.58)
g.add("hammer", "voronoi", [], .52, scale_x=18, scale_y=18, stretch_x=1, stretch_y=1, intensity=1, randomness=.8)      # out 0: 0 in the middle of a mark; out 1: 0 on the ridge line
g.add("marks", "warp", [("hammer", 0), "bend"], mode=0, amount=.035, eps=.03); g.add("ridges", "warp", [("hammer", 1), "bend"], mode=0, amount=.035, eps=.03)
g.math("h1", "mul", "marks", k=.75); g.math("h2", "mul", "scale_noise", k=.25); g.math("height", "add", "h1", "h2")
# "slow_*" adds nothing you can see. Material Maker 1.8 crashes at start when the first shader builds too quickly, so this makes it slower (see the report).
g.add("slow_0", "bricks", [], .3, pattern=0, repeat=1, rows=2, columns=2, row_offset=.5, mortar=.02, bevel=.05, round=0, corner=.1)
for i in range(1, 16): g.add(f"slow_b{i}", "bricks", [], .3, pattern=i % 5, repeat=1, rows=2, columns=2, row_offset=.5, mortar=.02+.01*i, bevel=.05, round=0, corner=.1); g.math(f"slow_{i}", "add", f"slow_{i-1}", f"slow_b{i}")
g.math("slow_zero", "mul", "slow_15", k=.00005); g.math("height_out", "add", "height", "slow_zero")
g.ramp("scale_colour", "scale_noise", (.25, g3(.30, -.004)), (.5, g3(.355)), (.75, g3(.42, .004))); g.ramp("mark_shade", "marks", (.05, g3(.70)), (.7, g3(1.))); g.over("shaded", "mark_shade", "scale_colour", None, 1, 2)
g.ramp("patches", "big_noise", (.3, g3(.84)), (.7, g3(1.))); g.over("steel", "patches", "shaded", None, 1, 2)
g.math("w1", "mul", "big_noise", k=.34); g.math("w2", "mul", "scale_noise", k=.10); g.math("w3", "add", "w1", "w2"); g.math("w4", "sub", "w3", "ridges"); g.step("wear", "w4", .235, .06)       # worn: close to a ridge line AND in a rubbed area
g.step("rust_a", "scale_noise", .60, .08); g.step("rust_b", "big_noise", .40, .1, True); g.math("rust", "mul", "rust_a", "rust_b")
g.noise("cold_noise", 6, 4, .55, seed=.77); g.math("f1", "mul", "cold_noise", k=.80); g.math("f2", "mul", "marks", k=.9); g.math("f3", "sub", "f1", "f2"); g.math("f4", "mul", "scale_noise", k=.12); g.math("f5", "add", "f3", "f4"); g.step("frost", "f5", .52, .05)
g.over("c1", g.ramp("rust_colour", "scale_noise", (.4, (.27, .215, .18)), (.8, (.37, .285, .23))), "steel", "rust", .8)
g.over("c2", g.ramp("wear_colour", "scale_noise", (.3, g3(.46)), (.7, g3(.58))), "c1", "wear"); g.over("albedo", g.ramp("frost_colour", "scale_noise", (.3, (.60, .63, .66)), (.7, (.74, .77, .80))), "c2", "frost")
g.math("m1", "mul", "wear", k=.35); g.math("m2", "add", "m1", k=.45); g.math("dull", "max", "rust", "frost"); g.math("metal", "sub", "m2", "dull", cl=True)
g.ramp("r_base", "scale_noise", (.3, g3(.66)), (.7, g3(.84))); g.over("r2", g.ramp("r_wear", "scale_noise", (0, g3(.40)), (1, g3(.48))), "r_base", "wear"); g.over("rough", g.ramp("r_dull", "scale_noise", (0, g3(.93)), (1, g3(.97))), "r2", "dull")
g.save(HERE+"/ForgedSteel.ptex", "albedo", "metal", "rough", "height_out", .24)

# (b) hull plate: 0.8 m plates, rivets every 10 cm along each seam, cold grey paint, chips that start at seams and rivets, rust only inside a chip
g = G()
br = dict(pattern=0, repeat=1, rows=2, columns=2, row_offset=.5, round=0, corner=.1)
g.add("plates", "bricks", [], .3, mortar=.011, bevel=.012, **br); g.add("rivet_lane", "bricks", [], .3, mortar=.125, bevel=.001, **br); g.add("near_seam", "bricks", [], .3, mortar=.03, bevel=.35, **br)
g.add("dot", "sdcircle", [], r=.23, cx=0, cy=0); g.add("dome", "sdshow", ["dot"], bevel=.16, base=0)
g.add("rivet_grid", "transform2", ["dome"], translate_x=1/32, translate_y=1/32, rotate=0, scale_x=1/16, scale_y=1/16, mode=1)
g.math("lane", "sub", None, "rivet_lane", cl=True); g.n[-1]["parameters"]["default_in1"] = 1; g.math("rivets", "mul", "rivet_grid", "lane")
g.noise("grain", 40, 4, .7, seed=.18); g.noise("wide", 4, 4, .5, seed=.63); g.noise("chip_noise", 11, 5, .62, seed=.44)
g.math("e0", "sub", None, "near_seam"); g.n[-1]["parameters"]["default_in1"] = 1; g.math("e1", "mul", "e0", k=.16); g.math("e2", "mul", "wide", k=.35); g.math("e3", "add", "e1", "e2"); g.math("e4", "mul", "rivets", k=.10); g.math("e5", "add", "e3", "e4"); g.math("chip_value", "add", "chip_noise", "e5")
g.step("chip", "chip_value", .925, .02); g.step("chip_rim", "chip_value", .90, .02)
g.step("rust_mask", "grain", .40, .12)
g.ramp("paint", "grain", (.25, (.47, .485, .49)), (.75, (.57, .585, .585))); g.ramp("fade", "wide", (.3, g3(.84)), (.7, g3(1.))); g.over("paint2", "fade", "paint", None, 1, 2)
g.add("grey_tone", "ensure_greyscale", [("plates", 1)]); g.ramp("plate_tone", "grey_tone", (0, g3(.90)), (1, g3(1.))); g.over("paint3", "plate_tone", "paint2", None, 1, 2)
g.over("under", g.ramp("rust_col", "chip_noise", (.35, (.235, .185, .155)), (.7, (.375, .28, .225))), g.ramp("bare", "grain", (.3, g3(.30)), (.7, g3(.42))), "rust_mask")
g.over("a1", g.ramp("primer", "grain", (0, (.60, .61, .60)), (1, (.68, .69, .68))), "paint3", "chip_rim"); g.over("a2", "under", "a1", "chip")
g.step("seam", "plates", .5, .4, True); g.over("a3a", g.ramp("seam_dark", "grain", (0, g3(.14)), (1, g3(.20))), "a2", "seam")
g.add("dot_big", "sdcircle", [], r=.33, cx=.07, cy=.09); g.add("dot_big_show", "sdshow", ["dot_big"], bevel=.05, base=0); g.add("shadow_grid", "transform2", ["dot_big_show"], translate_x=1/32, translate_y=1/32, rotate=0, scale_x=1/16, scale_y=1/16, mode=1); g.math("rivet_shadow", "mul", "shadow_grid", "lane")
g.over("a3b", g.ramp("shadow_col", "grain", (0, g3(.20)), (1, g3(.26))), "a3a", "rivet_shadow"); g.step("rivet_top", "rivets", .45, .2); g.over("a3", g.ramp("rivet_col", "wide", (.35, (.44, .45, .455)), (.65, (.62, .63, .63))), "a3b", "rivet_top")
g.noise("frost_noise", 13, 3, .5, seed=.91); g.step("frost_a", "near_seam", .10, .05, True); g.step("frost_b", "frost_noise", .63, .04); g.math("frost", "mul", "frost_a", "frost_b"); g.over("albedo", g.ramp("frost_colour", "grain", (.3, (.64, .67, .70)), (.7, (.78, .81, .84))), "a3", "frost")
g.step("bare_mask", "grain", .40, .12, True); g.math("b1", "mul", "chip", "bare_mask"); g.math("b2", "sub", "b1", "frost", cl=True); g.math("metal", "mul", "b2", k=.8)
g.ramp("r0", "grain", (.3, g3(.66)), (.7, g3(.80))); g.over("rough", g.ramp("r1", "grain", (.3, g3(.55)), (.7, g3(.94))), "r0", "chip")
g.math("k1", "mul", "plates", k=.42); g.math("k2", "mul", "rivets", k=.40); g.math("k3", "add", "k1", "k2"); g.math("k4", "mul", "chip", k=.07); g.math("k5", "sub", "k3", "k4"); g.math("k6", "mul", "grain", k=.05); g.math("height", "add", "k5", "k6")
g.save(HERE+"/HullPlate.ptex", "albedo", "metal", "rough", "height", .8)

# (c) edge wear for one prop: reads a picture of the distance to the model's real edges (bake_edges.py) and breaks it up into chips.  One graph per prop, only the picture differs.
for prop in ("CF_AmmoCase", "CF_Locker_Standing"):
    g = G()
    g.add("edges", "image", [], image=f"%PROJECT_PATH%/edges/{prop}_edges.png", fix_ar=False, clamp=False, filter=True)
    g.noise("breakup", 26, 4, .6, seed=.33); g.noise("areas", 6, 3, .5, seed=.71)
    g.math("n1", "mul", "breakup", k=.55); g.math("n2", "mul", "areas", k=.75); g.math("n3", "add", "n1", "n2"); g.add("edge_grey", "ensure_greyscale", ["edges"]); g.math("n4", "mul", "edge_grey", k=.40); g.math("n5", "add", "n3", "n4")
    g.step("worn_a", "n5", .97, .06); g.step("on_edge", "edge_grey", .60, .1); g.math("worn", "mul", "worn_a", "on_edge")
    g.add("slow_0", "bricks", [], .3, pattern=0, repeat=1, rows=2, columns=2, row_offset=.5, mortar=.02, bevel=.05, round=0, corner=.1)
    for i in range(1, 16): g.add(f"slow_b{i}", "bricks", [], .3, pattern=i % 5, repeat=1, rows=2, columns=2, row_offset=.5, mortar=.02+.01*i, bevel=.05, round=0, corner=.1); g.math(f"slow_{i}", "add", f"slow_{i-1}", f"slow_b{i}")
    g.math("slow_zero", "mul", "slow_15", k=.00005); g.math("worn_out", "add", "worn", "slow_zero")
    g.add("save_wear", "export", ["worn_out"], size=8, format=0, suffix="$project_wear"); g.write(HERE+f"/EdgeWear_{prop}.ptex")
