# ART-MM-4 part A: the same steel, wood and stone at 40, 64, 80 and 160 px per metre (64, 102, 128, 256 px for 1.6 m; the 64 ones are only for the comparison, the pick itself is make_grid.py). Not one picture scaled: bolts, joints, grain and wear are drawn again so that the smallest mark is about 2 to 3 pixels at each size.  python make_density.py
import os
D4 = os.path.dirname(os.path.abspath(__file__)); STEEL = open(D4+"/../v2_frontier/make_frontier.py").read(); KIND = open(D4+"/../v3_wallkinds/make_wallkinds.py").read()
def sub(s, pairs):
    for a, b in pairs: assert a in s, a; s = s.replace(a, b)
    return s
# steel: bolt size and spacing, bar and post width, seam width.   40: few fat bolts.  160: many small rivets, thin seams
S = {40: [("0.0145", "0.0230"), ("*8.0", "*4.0"), (")/8.0", ")/4.0"), ("*0.2))-0.026", "*0.4))-0.038"), ("fp_bolt(u)/0.026", "fp_bolt(u)/0.038"), ("-0.034;", "-0.042;"), ("-0.024;", "-0.034;"), ("smoothstep(0.0085, 0.003", "smoothstep(0.0180, 0.009"), ("smoothstep(0.009, 0.004", "smoothstep(0.0170, 0.009"), ("d/0.035", "d/0.050"), ("0.660", "0.675")],
     64: [("0.0145", "0.0172"), ("*8.0", "*6.0"), (")/8.0", ")/6.0"), ("*0.2))-0.026", "*0.2667))-0.030"), ("fp_bolt(u)/0.026", "fp_bolt(u)/0.030"), ("-0.034;", "-0.037;"), ("-0.024;", "-0.028;"), ("smoothstep(0.0085, 0.003", "smoothstep(0.0115, 0.005"), ("smoothstep(0.009, 0.004", "smoothstep(0.0115, 0.006"), ("d/0.035", "d/0.040")],
     80: [], 160: [("0.0145", "0.0092"), ("*8.0", "*16.0"), (")/8.0", ")/16.0"), ("*0.2))-0.026", "*0.1))-0.017"), ("fp_bolt(u)/0.026", "fp_bolt(u)/0.017"), ("smoothstep(0.0085, 0.003", "smoothstep(0.0050, 0.0015"), ("smoothstep(0.009, 0.004", "smoothstep(0.0055, 0.002"), ("d/0.035", "d/0.022"), ("0.660", "0.645")]}
# wood: gaps between sticks and bark plates.  stone: joints; the drill marks go at 40 (too small to draw) and get closer at 160
W = {40: [("smoothstep(-0.002, 0.016, wk_gap(u))", "smoothstep(-0.004, 0.030, wk_gap(u))"), ("smoothstep(-0.001, 0.007, wk_gap(u))", "smoothstep(0.004, 0.020, wk_gap(u))"), ("vec2(16.0, 3.0)", "vec2(10.0, 2.0)"), ("return step(0.58, c.w)", "return 0.0*step(0.58, c.w)"), ("smoothstep(-0.004, 0.009, wk_gap(u))", "smoothstep(0.000, 0.020, wk_gap(u))"), ("smoothstep(-0.004, 0.030, c.x)", "smoothstep(0.000, 0.045, c.x)")],
     64: [("smoothstep(-0.002, 0.016, wk_gap(u))", "smoothstep(-0.002, 0.020, wk_gap(u))"), ("smoothstep(-0.001, 0.007, wk_gap(u))", "smoothstep(0.000, 0.011, wk_gap(u))"), ("vec2(16.0, 3.0)", "vec2(13.0, 3.0)"), ("c.y/0.12+c.w)-0.5)*0.12", "c.y/0.15+c.w)-0.5)*0.15"), ("(0.012, 0.024, t)", "(0.015, 0.030, t)"), ("smoothstep(-0.004, 0.009, wk_gap(u))", "smoothstep(-0.003, 0.012, wk_gap(u))")],
     80: [], 160: [("smoothstep(-0.002, 0.016, wk_gap(u))", "smoothstep(-0.002, 0.010, wk_gap(u))"), ("smoothstep(-0.001, 0.007, wk_gap(u))", "smoothstep(-0.001, 0.004, wk_gap(u))"), ("vec2(16.0, 3.0)", "vec2(26.0, 5.0)"), ("c.y/0.12+c.w)-0.5)*0.12", "c.y/0.08+c.w)-0.5)*0.08"), ("(0.012, 0.024, t)", "(0.006, 0.013, t)"), ("smoothstep(-0.004, 0.009, wk_gap(u))", "smoothstep(-0.006, 0.004, wk_gap(u))")]}
def noise_for(d):
    def f(s, n, scale, it=4, pers=.55, kind=1, seed=.1, sy=None, folds=0):
        sy = sy or scale
        if d == 40: scale, sy, it = min(scale, 20), min(sy, 20), min(it, 2)          # nothing finer than about 3 pixels
        if d == 64: scale, sy, it = min(scale, 38), min(sy, 38), min(it, 3)
        if d == 160 and max(scale, sy) >= 20: scale, sy, it, pers = scale*1.8, sy*(1.8 if sy >= 20 else 1.3), it+1, pers+.05
        return s.add(n, "fbm2", [], seed, noise=kind, scale_x=round(scale), scale_y=round(sy), folds=folds, iterations=it, persistence=pers, offset=0)
    return f
for d in (40, 64, 80, 160):
    e = {"__file__": D4+"/../v2_frontier/make_frontier.py", "__name__": "x"}; exec(sub(STEEL, S[d]), e); e["G"].noise = noise_for(d); v = e["STATES"]["Dry"]
    e["build"](f"{D4}/Plate_{d}.ptex", dict(v, Frame=1.)); e["build"](f"{D4}/Post_{d}.ptex", dict(v, Frame=1., Snow=0.), e["POST"])
    e = {"__file__": D4+"/../v3_wallkinds/make_wallkinds.py", "__name__": "x"}; exec(sub(KIND, W[d]), e); e["G"].noise = noise_for(d); e["HERE"] = D4
    for n in ("WoodStick", "WoodBark", "StoneBlock", "StoneColumn"): e["kind"](n, str(d), e["STATES3"]["Dry"])
