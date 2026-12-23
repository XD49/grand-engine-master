# ART-MM-4 part B: wall and post pictures that fit the 1 m build grid, and one trim picture per tier.  python make_grid.py
# One tile = 2 x 2 m = 128 px (64 px per metre). Every metre has a joint at its foot and a finished strip in its top 0.15 m (0.85 to 1.0), so a wall of 1, 2 or 3 m never ends in the middle of a plate, stick or block. Post pictures hold four faces of 0.5 m.
# Trim pictures, metres up from the bottom: 0-0.2 strip, 0.2-0.5 plain face, 0.5-1.0 square ends; the upper metre is the same again with other wear.
import os
D4 = os.path.dirname(os.path.abspath(__file__)); STEEL = open(D4+"/../v2_frontier/make_frontier.py").read(); KIND = open(D4+"/../v3_wallkinds/make_wallkinds.py").read()
def noise(s, n, scale, it=4, pers=.55, kind=1, seed=.1, sy=None, folds=0): return s.add(n, "fbm2", [], seed, noise=kind, scale_x=min(44, round(scale*1.25)), scale_y=min(44, max(2, round((sy or scale)*1.25))), folds=folds, iterations=min(it, 3), persistence=pers, offset=0)
e = {"__file__": D4+"/../v2_frontier/make_frontier.py", "__name__": "x"}; exec(STEEL, e); e["G"].noise = noise
def layout(name, gl, below): return dict(e["PLATE"], name=name, shortdesc=name, longdesc=name, inputs=[], **{"global": gl}, outputs=[e["pout"](x, n) for x, n in (
    ("sg_h(sg_p($uv))", "Height"), ("sg_edge(sg_p($uv))", "Edges"), ("1.0-clamp(min(sg_s(sg_p($uv)), abs(sg_b(sg_p($uv))-0.004)*1.5)/0.045, 0.0, 1.0)", "Hollows"), (below, "Below a bar"), ("0.0*$uv.x", "Ledges"), ("1.0-smoothstep(0.005, 0.014, sg_s(sg_p($uv)))", "Seams"),
    ("smoothstep(0.004, -0.006, sg_b(sg_p($uv)))", "Bolts"), ("1.0-clamp(sg_s(sg_p($uv))/0.07, 0.0, 1.0)", "Corners"), ("0.2+0.0*$uv.x", "Drift"), ("sg_tone(sg_p($uv))", "Tone"))])
SG = """
vec2 sg_p(vec2 u) { u = fract(vec2(u.x, 1.0-u.y)); return u*2.0; }
float sg_l(float a, float at) { return abs(fract(a-at+0.5)-0.5); }
float sg_h(vec2 p) { float b = sg_b(p); return 0.45+sg_lift(p)-0.30*(1.0-smoothstep(0.004, 0.016, sg_s(p)))+0.34*sqrt(clamp(-b/0.026, 0.0, 1.0)); }
"""
# wall plates: 1 m wide, some halved, a bolted strip in the top 0.15 m of each metre
PL = """
float sg_s(vec2 p) { float y = fract(p.y); float r = floor(p.y); float c = floor(p.x); float d = min(sg_l(p.x, 0.0), min(sg_l(p.y, 0.0), abs(y-0.85))); if (y < 0.85 && mod(c+r, 2.0) > 0.5) d = min(d, sg_l(p.x, 0.5)); return d; }
float sg_b(vec2 p) { float y = fract(p.y); float x4 = (fract(p.x*4.0)-0.5)/4.0; float d = length(vec2(x4, y-0.925)); if (mod(floor(p.x)+floor(p.y), 2.0) > 0.5) d = min(d, length(vec2(abs(sg_l(p.x, 0.5))-0.06, (fract(y*4.0)-0.5)/4.0))+step(0.85, y)); return d-0.024; }
float sg_lift(vec2 p) { return 0.14*step(0.85, fract(p.y)); }
float sg_edge(vec2 p) { return 1.0-clamp((sg_s(p)-0.012)/0.045, 0.0, 1.0); }
float sg_tone(vec2 p) { vec2 c = vec2(floor(p.x*2.0), floor(p.y)); return fract(p.y) > 0.85 ? 0.30 : 0.40+0.35*fract(sin(dot(c, vec2(12.9, 78.2)))*43758.5); }
"""
# posts: four faces, each with two flanges (or angle irons) and a sunk web; a joint at every metre
PO = """
float sg_x(vec2 p) { return abs(fract(p.x*2.0)-0.5)*0.5; }
float sg_s(vec2 p) { return abs(sg_x(p)-0.135); }
float sg_b(vec2 p) { return length(vec2(sg_x(p)-0.190, (fract(p.y*4.0)-0.5)/4.0))-0.027; }
float sg_lift(vec2 p) { return 0.40*smoothstep(0.130, 0.146, sg_x(p)); }
float sg_edge(vec2 p) { return max(1.0-clamp((0.25-sg_x(p))/0.040, 0.0, 1.0), 0.7*(1.0-clamp(abs(sg_x(p)-0.150)/0.022, 0.0, 1.0))); }
float sg_tone(vec2 p) { return sg_x(p) < 0.140 ? 0.10 : 0.45; }
"""
TR = """
vec2 sg_q(vec2 p) { return vec2((fract(p.x*2.0)-0.5)*0.5, fract(p.y)-0.75); }
float sg_s(vec2 p) { float y = fract(p.y); return min(min(y, 1.0-y), min(abs(y-0.2), abs(y-0.5)))+0.010; }
float sg_b(vec2 p) { float y = fract(p.y); if (y < 0.35) return length(vec2((fract(p.x*4.0)-0.5)/4.0, y-0.10))-0.027; vec2 q = abs(sg_q(p))-0.185; return length(q)-0.030+step(y, 0.5); }
float sg_lift(vec2 p) { return 0.20; }
float sg_edge(vec2 p) { float y = fract(p.y); float d = y < 0.2 ? min(y, 0.2-y) : y < 0.5 ? min(y-0.2, 0.5-y)+0.02 : 0.25-max(abs(sg_q(p).x), abs(sg_q(p).y)); return 1.0-clamp(d/0.038, 0.0, 1.0); }
float sg_tone(vec2 p) { return fract(p.y) < 0.2 ? 0.55 : 0.35; }
"""
order = lambda gl: SG.split("float sg_h")[0]+gl+"float sg_h"+SG.split("float sg_h")[1]
for s, v in e["STATES"].items():
    for n, gl, b in (("PlateGrid", PL, "0.8*clamp((fract(sg_p($uv).y)-0.30)/0.55, 0.0, 1.0)*step(fract(sg_p($uv).y), 0.85)"), ("PostGrid", PO, "0.30+0.0*$uv.x"), ("TrimSteel", TR, "0.25+0.0*$uv.x")): e["build"](f"{D4}/{n}_{s}.ptex", dict(v, Frame=1., Snow=0.), layout(n, order(gl), b))

k = {"__file__": D4+"/../v3_wallkinds/make_wallkinds.py", "__name__": "x"}; exec(KIND, k); k["G"].noise = noise; k["HERE"] = D4; K, C = k["KINDS"], k["COMMON"]
def sub(s, *pairs):
    for a, b in pairs: assert a in s, a; s = s.replace(a, b)
    return s
# sticks: six per metre, each metre its own sticks, ends a little uneven
stick = sub(k["STICK"], ("float wk_i(vec2 u) { return floor(fract(u.x)*8.0); }", "float wk_i(vec2 u) { return floor(fract(u.x)*12.0)+12.0*floor(fract(1.0-u.y)*2.0); }\nfloat wk_top(vec2 u) { float y = fract(fract(1.0-u.y)*2.0); return min(y+0.012*wk_h(vec2(wk_i(u), 12.0)), 1.0-y-0.045*wk_h(vec2(wk_i(u), 11.0))); }"),
            ("fract(u.x*8.0)-0.5", "fract(u.x*12.0)-0.5"), ("(w-abs(wk_f(u)))*0.2", "min((w-abs(wk_f(u)))*0.1667, wk_top(u))"), ("smoothstep(-0.002, 0.016, wk_gap(u))", "smoothstep(-0.002, 0.020, wk_gap(u))"), ("smoothstep(-0.001, 0.007, wk_gap(u))", "smoothstep(0.000, 0.012, wk_gap(u))"))
row = "vec2 wk_row(float r) { "+"".join(f"if (r < {i}.5) return vec2({a}, {b}); " for i, (a, b) in enumerate(zip((0., .3, .6, .85, 1., 1.35, 1.6), (.3, .6, .85, 1., 1.35, 1.6, 1.85))))+"return vec2(1.85, 2.0); }"
def stone(cuts):
    s = k["blocks"](cuts); a = s.index("vec2 wk_row"); b = s.index("\n", a); s = s[:a]+row+s[b:]; return sub(s, ("r = y < 0.4 ? 0.0 : y < 0.7 ? 1.0 : y < 1.0 ? 2.0 : y < 1.4 ? 3.0 : 4.0", "r = y < 0.3 ? 0.0 : y < 0.6 ? 1.0 : y < 0.85 ? 2.0 : y < 1.0 ? 3.0 : y < 1.35 ? 4.0 : y < 1.6 ? 5.0 : y < 1.85 ? 6.0 : 7.0"), ("/1.6", "/2.0"), ("*1.6", "*2.0"), ("fract(1.0-u.y", "fract(1.0-u.y") if "fract(1.0-u.y" in s else ("k < 8", "k < 8"))
block = stone("""
float wk_num(float r) { return mod(r, 4.0) == 3.0 ? 3.0 : mod(r, 3.0) == 0.0 ? 4.0 : 5.0; }
float wk_cut(float k, float r, float n) { return (k+0.5*fract(r*0.5+0.1)+0.50*(wk_h(vec2(mod(k, n), r+3.0))-0.5))/n; }
""")
column = stone("""
float wk_num(float r) { return 4.0; }
float wk_cut(float k, float r, float n) { return (k+(mod(r, 2.0) < 0.5 ? 0.34 : 0.66))/4.0; }
""")
bark = sub(k["BARK"], ("vec2(16.0, 3.0)", "vec2(16.0, 4.0)"))
# wood trim: 0-0.2 a pole with bark lying along the picture, 0.2-0.35 rope, 0.35-0.5 split face, 0.5-1.0 cut ends
wtrim = C+"""
vec2 wt_p(vec2 u) { u = fract(vec2(u.x, 1.0-u.y)); return vec2(u.x*2.0, fract(u.y*2.0)); }
vec2 wt_e(vec2 p) { return vec2((fract(p.x*2.0)-0.5)*0.5, p.y-0.75); }
float wt_r(vec2 p) { vec2 q = wt_e(p); float a = atan(q.y, q.x); return length(q)*(1.0+0.03*sin(a*2.0+floor(p.x*2.0))+0.02*sin(a*5.0)); }
vec4 wt_b(vec2 u) { return wk_cell(fract(vec2(u.x+0.004*sin(u.y*60.0), u.y)), vec2(5.0, 40.0), vec2(0.95, 0.7), 0.5); }
float wt_c(vec2 p) { return fract((p.y-0.2)/0.075); }                 // two fat turns of rope, 7.5 cm each
float wt_t(vec2 p) { return fract(p.x*12.0+0.9*wt_c(p)); }              // its twist: a slanted strand every 8 cm (5 px)
float wk_gap(vec2 u) { vec2 p = wt_p(u); if (p.y < 0.2) return wt_b(u).x*0.12; if (p.y < 0.35) return min(0.075*(0.5-abs(wt_c(p)-0.5)), 0.004+0.0833*(0.5-abs(wt_t(p)-0.5))); if (p.y < 0.5) return 0.02+0.02*sin(p.y*90.0+2.0*sin(p.x*6.2832)); return 0.247-wt_r(p); }
float wk_height(vec2 u) { vec2 p = wt_p(u); if (p.y < 0.2) return 0.2+0.4*smoothstep(0.0, 0.035, wk_gap(u)); if (p.y < 0.35) { float c = wt_c(p); return 0.2+0.55*sqrt(max(0.0, 1.0-pow(2.0*c-1.0, 2.0)))-0.22*pow(abs(2.0*wt_t(p)-1.0), 2.0); } if (p.y < 0.5) return 0.5+0.1*sin(p.y*90.0+2.0*sin(p.x*6.2832)); float r = wt_r(p); return 0.5+0.06*sin(6.2832*r/0.05)-0.3*smoothstep(0.235, 0.250, r); }
float wk_edge(vec2 u) { return 1.0-clamp(wk_gap(u)/0.030, 0.0, 1.0); }
float wk_seam(vec2 u) { vec2 p = wt_p(u); float k = p.y < 0.2 ? 0.022 : p.y < 0.35 ? 0.018 : 0.008; return 1.0-smoothstep(0.0, k, wk_gap(u)); }
float wk_tone(vec2 u) { vec2 p = wt_p(u); if (p.y < 0.2) return 0.35*wt_b(u).w; if (p.y < 0.35) return 1.0-0.25*wt_t(p); if (p.y < 0.5) return 0.5; return 0.4+0.3*sin(6.2832*wt_r(p)/0.05); }
float wk_char(vec2 u) { vec2 p = wt_p(u); return p.y < 0.2 ? 0.45 : p.y < 0.35 ? 0.0 : 0.25; }
"""
# stone trim: rough dressed faces, no joints (each cap stone and quoin is its own model); drill marks along the top of the 0-0.3 strip
strim = C+"""
vec2 st_p(vec2 u) { u = fract(vec2(u.x, 1.0-u.y)); return vec2(u.x*2.0, fract(u.y*2.0)); }
float wk_char(vec2 u) { vec2 p = st_p(u); float t = abs(fract(p.x/0.125)-0.5)*0.125; return p.y > 0.3 ? 0.0 : (1.0-smoothstep(0.013, 0.026, t))*smoothstep(0.12, 0.19, p.y)*step(0.55, wk_h(vec2(floor(p.x*2.0), 3.0+floor(fract(1.0-u.y)*2.0)))); }
float wk_gap(vec2 u) { return 1.0; }
float wk_height(vec2 u) { vec2 q = fract(vec2(u.x, 1.0-u.y)); vec4 c = wk_cell(q, vec2(9.0, 11.0), vec2(0.95, 0.95), 0.5); float a = 6.2832*c.w; return 0.5+0.22*dot(c.yz, vec2(cos(a), sin(a)))-0.12*wk_char(u); }
float wk_edge(vec2 u) { vec2 p = st_p(u); float d = p.y < 0.3 ? min(p.y, 0.3-p.y) : 0.05; return 0.55*(1.0-clamp(d/0.035, 0.0, 1.0)); }
float wk_seam(vec2 u) { return 0.0*u.x; }
float wk_tone(vec2 u) { return 0.45+0.35*wk_h(floor(st_p(u)*vec2(2.0, 1.0))+2.0); }
"""
K["WoodGrid"] = dict(K["WoodStick"], gl=stick); K["BarkGrid"] = dict(K["WoodBark"], gl=bark); K["TrimWood"] = dict(K["WoodBark"], gl=wtrim, grain=(5, 34), wide=(3, 9), col=((.53, .49, .44), (.67, .62, .56)), tone=(.72, 1.), h=1.0)
K["StoneGrid"] = dict(K["StoneBlock"], gl=block); K["ColumnGrid"] = dict(K["StoneColumn"], gl=column); K["TrimStone"] = dict(K["StoneBlock"], gl=strim, tone=(.78, .94), h=.8)
src = KIND[KIND.index("def kind("):KIND.index("if __name__")].replace('name in ("StoneBlock", "StoneColumn")', 'name in ("StoneGrid", "ColumnGrid", "TrimStone")').replace('name.startswith("Wood")', 'name in ("WoodGrid", "BarkGrid", "TrimWood")').replace('name == "WoodStick"', 'name == "WoodGrid"'); exec(src, k)
for n in ("WoodGrid", "BarkGrid", "TrimWood", "StoneGrid", "ColumnGrid", "TrimStone"):
    for s, v in k["STATES3"].items(): k["kind"](n, s, v)
