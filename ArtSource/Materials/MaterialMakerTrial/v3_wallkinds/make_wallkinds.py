# ART-MM-3: wood and stone for the early walls, same method as the steel (one graph per material, Dry and Frosted differ only in slider values).  python make_wallkinds.py
# One tile = 1.6 x 1.6 m, 128 px, 80 px per metre. Grain and bark run up the picture (v), so turn the UV a quarter for a lying piece.
import os
HERE = os.path.dirname(os.path.abspath(__file__)); ME = HERE; __file__ = HERE+"/../v2_frontier/make_frontier.py"; exec(open(__file__).read().split("def build(")[0]); HERE = ME
COMMON = """
float wk_h(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7)))*43758.5453); }
vec4 wk_cell(vec2 u, vec2 n, vec2 jit, float shift) {            // distance to the joint (cells), place inside the cell, cell number; repeats
	vec2 p = u*n; vec2 best = vec2(0.0); float d1 = 9.0; float id = 0.0; vec2 ip = floor(p);
	for (int k = 0; k < 25; k++) { vec2 c = ip+vec2(float(k-(k/5)*5)-2.0, float(k/5)-2.0); vec2 w = mod(c, n); vec2 q = c+0.5+vec2(shift*mod(w.y, 2.0), 0.0)+jit*(vec2(wk_h(w), wk_h(w+17.3))-0.5)-p; float d = dot(q, q); if (d < d1) { d1 = d; best = q; id = wk_h(w+5.1); } }
	float b = 9.0;
	for (int k = 0; k < 25; k++) { vec2 c = ip+vec2(float(k-(k/5)*5)-2.0, float(k/5)-2.0); vec2 w = mod(c, n); vec2 q = c+0.5+vec2(shift*mod(w.y, 2.0), 0.0)+jit*(vec2(wk_h(w), wk_h(w+17.3))-0.5)-p; vec2 e = q-best; if (dot(e, e) > 0.0001) b = min(b, dot(0.5*(q+best), normalize(e))); }
	return vec4(b, -best.x, -best.y, id); }
"""
# eight split sticks side by side, 0.2 m each: every one has its own tilt, its own ragged edge and its own tone
STICK = COMMON+"""
float wk_i(vec2 u) { return floor(fract(u.x)*8.0); }
float wk_f(vec2 u) { return fract(u.x*8.0)-0.5; }
float wk_gap(vec2 u) { float i = wk_i(u); float s = wk_f(u) > 0.0 ? 3.0 : 8.0; float w = 0.462-0.035*wk_h(vec2(i, s))-0.022*sin(6.2832*(u.y*(1.0+floor(2.0*wk_h(vec2(i, s+1.0))))+wk_h(vec2(i, s+2.0)))); return (w-abs(wk_f(u)))*0.2; }
float wk_height(vec2 u) { float i = wk_i(u); float f = wk_f(u); float r = (wk_h(vec2(i, 1.0))-0.5)*0.5; float h = 0.62-0.42*abs(f-r)+(wk_h(vec2(i, 2.0))-0.5)*0.20; return h*smoothstep(-0.002, 0.016, wk_gap(u)); }
float wk_edge(vec2 u) { return 1.0-clamp(wk_gap(u)/0.030, 0.0, 1.0); }
float wk_seam(vec2 u) { return 1.0-smoothstep(-0.001, 0.007, wk_gap(u)); }
float wk_tone(vec2 u) { return wk_h(vec2(wk_i(u), 4.0)); }
float wk_char(vec2 u) { float i = wk_i(u); return step(0.60, wk_h(vec2(i, 6.0)))*smoothstep(-0.05, 0.5, wk_f(u)*(wk_h(vec2(i, 7.0)) > 0.5 ? 1.0 : -1.0)); }
"""
# bark: long plates with deep cracks between
BARK = COMMON+"""
vec4 wk_b(vec2 u) { u = fract(u); u.x += 0.006*sin(6.2832*(u.y*2.0+0.2))+0.004*sin(6.2832*(u.y*5.0+u.x*2.0)); vec4 c = wk_cell(fract(u), vec2(16.0, 3.0), vec2(0.75, 0.95), 0.5); c.x += 0.07*sin(6.2832*(u.y*4.0+u.x*3.0))+0.05*sin(6.2832*(u.y*9.0-u.x*5.0)); return c; }
float wk_gap(vec2 u) { return wk_b(u).x; }
float wk_height(vec2 u) { vec4 c = wk_b(u); return 0.20+0.55*smoothstep(0.02, 0.30, c.x)+0.12*(c.w-0.5); }
float wk_edge(vec2 u) { return 1.0-clamp(wk_gap(u)/0.24, 0.0, 1.0); }
float wk_seam(vec2 u) { return 1.0-smoothstep(0.04, 0.16, wk_gap(u)); }
float wk_tone(vec2 u) { return wk_b(u).w; }
float wk_char(vec2 u) { return 0.5+0.5*sin(6.2832*(u.x+0.1)); }
"""
# nine sawn or chopped log ends, 0.533 m apart, each made for a log 0.5 m thick
END = COMMON+"""
vec2 wk_p(vec2 u) { return (fract(u*3.0)-0.5)*0.5333; }
float wk_n(vec2 u) { vec2 c = floor(fract(u)*3.0); return c.x+3.0*c.y+1.0; }
float wk_r(vec2 u) { vec2 p = wk_p(u); float n = wk_n(u); float a = atan(p.y, p.x); return length(p-0.018*vec2(wk_h(vec2(n, 1.0))-0.5, wk_h(vec2(n, 2.0))-0.5)*2.0)*(1.0+0.035*sin(a*2.0+n)+0.022*sin(a*5.0+n*2.0)); }
float wk_ring(vec2 u) { float r = wk_r(u); return 0.5+0.5*sin(6.2832*(r/0.044+0.35*sin(r*40.0+wk_n(u)))); }
float wk_split(vec2 u) { vec2 p = wk_p(u); float n = wk_n(u); float a = atan(p.y, p.x); float r = wk_r(u); float m = 0.0; for (int k = 0; k < 4; k++) { float t = 6.2832*(float(k)/4.0+0.20*wk_h(vec2(n, 3.0+float(k)))); float d = abs(atan(sin(a-t), cos(a-t)))*r; float l = 0.05+0.13*wk_h(vec2(n, 9.0+float(k))); m = max(m, (1.0-smoothstep(0.004, 0.011*(0.4+r/0.25), d))*step(l, r)*(k == 0 ? 1.0 : 0.75)); } return m; }
float wk_height(vec2 u) { float r = wk_r(u); return (0.55+0.07*wk_ring(u))*(1.0-0.75*wk_split(u))*(1.0-0.5*smoothstep(0.236, 0.252, r))-0.10*smoothstep(0.212, 0.222, r)*(1.0-smoothstep(0.222, 0.230, r)); }
float wk_edge(vec2 u) { return smoothstep(0.215, 0.224, wk_r(u)); }
float wk_seam(vec2 u) { return max(wk_split(u), smoothstep(0.245, 0.256, wk_r(u))); }
float wk_tone(vec2 u) { return wk_ring(u); }
float wk_char(vec2 u) { return clamp((wk_r(u)-0.10)/0.15, 0.0, 1.0)*step(0.45, wk_h(vec2(wk_n(u), 20.0))); }
"""
# rough field stones laid flat, 0.25 to 0.4 m long, rows shifted half a stone
STONE = COMMON+"""
vec4 wk_s(vec2 u) { u = fract(u); u += vec2(0.006*sin(6.2832*(u.y*9.0+0.3)), 0.014*sin(6.2832*(u.x*2.0+0.1))+0.006*sin(6.2832*u.x*7.0)); vec4 c = wk_cell(fract(u), vec2(5.0, 9.0), vec2(0.85, 0.30), 0.5); c.x += 0.035*sin(6.2832*(u.x*6.0+u.y*3.0))+0.03*sin(6.2832*(u.y*11.0-u.x*4.0)); return c; }
float wk_gap(vec2 u) { return wk_s(u).x; }
float wk_height(vec2 u) { vec4 c = wk_s(u); float a = 6.2832*fract(c.w*7.0); return sqrt(clamp(c.x/0.42, 0.0, 1.0))*(0.62+0.25*c.w)+0.30*dot(c.yz, vec2(cos(a), sin(a)))*step(0.05, c.x); }
float wk_edge(vec2 u) { return 1.0-clamp(wk_gap(u)/0.22, 0.0, 1.0); }
float wk_seam(vec2 u) { return 1.0-smoothstep(0.03, 0.11, wk_gap(u)); }
float wk_tone(vec2 u) { return wk_s(u).w; }
float wk_char(vec2 u) { vec4 c = wk_s(u); return smoothstep(0.05, 0.30, -c.z)*(1.0-smoothstep(0.02, 0.17, c.x-0.02)); }
"""
# quarried blocks in level courses 0.4, 0.3, 0.3, 0.4 and 0.2 m high, so a joint falls on every 1 m wall level up to 3 m (1.0, 0.4 and 1.4 m up the tile); some keep the half-round drill marks they were split along
def blocks(cuts): return COMMON+"""
vec2 wk_row(float r) { return r < 0.5 ? vec2(0.0, 0.4) : r < 1.5 ? vec2(0.4, 0.7) : r < 2.5 ? vec2(0.7, 1.0) : r < 3.5 ? vec2(1.0, 1.4) : vec2(1.4, 1.6); }
"""+cuts+"""
vec4 wk_q(vec2 u) {                                                // metres to the joint, place in the block (metres), block number
	u = fract(vec2(u.x, 1.0-u.y)); vec2 w = vec2(0.007*sin(6.2832*(u.y*3.0+u.x*5.0+0.2))+0.005*sin(6.2832*(u.y*8.0-u.x*7.0)), 0.010*sin(6.2832*(u.x*3.0+0.4))+0.008*sin(6.2832*(u.x*10.0+u.y*2.0)));
	float x = u.x+w.x/1.6; float y = fract(u.y+w.y/1.6)*1.6; float r = y < 0.4 ? 0.0 : y < 0.7 ? 1.0 : y < 1.0 ? 2.0 : y < 1.4 ? 3.0 : 4.0; vec2 b = wk_row(r); float n = wk_num(r); float a0 = 0.0; float a1 = 1.0; float id = 0.0;
	for (int k = -1; k < 8; k++) { float c0 = wk_cut(float(k), r, n); float c1 = wk_cut(float(k)+1.0, r, n); if (x >= c0 && x < c1) { a0 = c0; a1 = c1; id = wk_h(vec2(mod(float(k), n), r+31.0)); } }
	vec2 d = vec2(min(x-a0, a1-x)*1.6, min(y-b.x, b.y-y)); float c = 0.035+0.05*fract(id*9.0); vec2 q = max(vec2(c)-d, vec2(0.0)); float g = min(min(d.x, d.y), c-length(q)); if (q.x == 0.0 && q.y == 0.0) g = min(d.x, d.y);
	return vec4(g-0.010-0.006*id-0.008*sin(id*40.0+(x*6.0+y*5.0)*6.2832), (x-0.5*(a0+a1))*1.6, y-0.5*(b.x+b.y), id); }
float wk_gap(vec2 u) { return wk_q(u).x; }
float wk_char(vec2 u) { vec4 c = wk_q(u); float t = abs(fract(c.y/0.12+c.w)-0.5)*0.12; return step(0.58, c.w)*(1.0-smoothstep(0.012, 0.024, t))*smoothstep(-0.02, 0.03, c.z)*smoothstep(0.0, 0.02, c.x); }
float wk_height(vec2 u) { vec4 c = wk_q(u); float a = 6.2832*fract(c.w*7.0); float f = 6.2832*fract(c.w*13.0); vec2 e = vec2(cos(f), sin(f)); return smoothstep(-0.004, 0.030, c.x)*(0.50+0.16*c.w+0.10*smoothstep(0.0, 0.11, c.x))+smoothstep(0.0, 0.02, c.x)*(0.55*dot(c.yz, vec2(cos(a), sin(a)))-1.3*max(0.0, dot(c.yz, e)-0.05)-0.8*max(0.0, dot(c.yz, vec2(-e.y, e.x))-0.08)-0.09*wk_char(u)); }
float wk_edge(vec2 u) { return 1.0-clamp(wk_gap(u)/0.045, 0.0, 1.0); }
float wk_seam(vec2 u) { return 1.0-smoothstep(-0.004, 0.009, wk_gap(u)); }
float wk_tone(vec2 u) { return wk_q(u).w; }
"""
BLOCK = blocks("""
float wk_num(float r) { return r < 0.5 ? 3.0 : r < 1.5 ? 4.0 : r < 2.5 ? 3.0 : r < 3.5 ? 4.0 : 5.0; }
float wk_cut(float k, float r, float n) { return (k+0.5*fract(r*0.5+0.1)+0.55*(wk_h(vec2(mod(k, n), r+3.0))-0.5))/n; }
""")
# two column faces, 0.8 m apart, for a column up to 0.65 m wide: courses as high as the wall's, one long block, then two short ones; nothing is cut at the corner, so blocks turn round it
COLUMN = blocks("""
float wk_num(float r) { return mod(r, 2.0) < 0.5 ? 2.0 : 4.0; }
float wk_cut(float k, float r, float n) { return n < 3.0 ? k/2.0 : k/4.0+(mod(k, 2.0) > 0.5 ? 0.16*(wk_h(vec2(mod(k, n), r+8.0))-0.5) : 0.0); }
""")
WK = [("wk_height", "Height"), ("wk_edge", "Edges"), ("wk_seam", "Gaps"), ("wk_tone", "Tone"), ("wk_char", "Side")]
def node(name, gl): return dict(PLATE, name=name, shortdesc=name, longdesc=name, inputs=[], outputs=[{"type": "f", "f": f"{f}($uv)", "shortdesc": n, "longdesc": n} for f, n in WK], **{"global": gl})
# grain = (how many across, how many up); col = dark and light of the clean face; low, high tone = one piece against the next; gap = colour in the joints
KINDS = {
    "WoodStick": dict(gl=STICK, grain=(52, 3), wide=(20, 2), col=((.545, .505, .455), (.70, .655, .60)), old=((.48, .455, .43), (.58, .555, .525)), gap=(.23, .205, .185), tone=(.84, 1.), rough=(.74, .92), h=.9, hg=.10),
    "WoodBark": dict(gl=BARK, grain=(34, 9), wide=(9, 3), col=((.43, .395, .365), (.555, .515, .48)), old=((.52, .49, .46), (.61, .58, .545)), gap=(.255, .23, .215), tone=(.88, 1.), rough=(.86, .97), h=1.0, hg=.16),
    "WoodEnd": dict(gl=END, grain=(40, 40), wide=(8, 8), col=((.525, .48, .43), (.675, .625, .565)), old=((.45, .425, .40), (.55, .52, .49)), gap=(.22, .195, .175), tone=(.80, 1.), rough=(.80, .94), h=1.0, hg=.05),
    "StoneWall": dict(gl=STONE, grain=(38, 38), wide=(8, 8), col=((.425, .415, .405), (.565, .55, .535)), old=((.375, .367, .36), (.465, .455, .447)), gap=(.235, .23, .225), tone=(.80, 1.), rough=(.78, .94), h=1.1, hg=.16)}
KINDS["StoneBlock"] = dict(KINDS["StoneWall"], gl=BLOCK, grain=(26, 26), h=1.5, hg=.12); KINDS["StoneColumn"] = dict(KINDS["StoneBlock"], gl=COLUMN)
STATES3 = {"Dry": dict(Age=.50, Char=.50, Frost=0.), "Frosted": dict(Age=.55, Char=.42, Frost=.55)}
def kind(name, state, val):
    k = KINDS[name]; g = G(); wood = name.startswith("Wood"); cut = name in ("StoneBlock", "StoneColumn")
    for n, v in val.items(): g.math("v_"+n, "add", None); g.n[-1]["parameters"]["default_in1"] = v
    g.add("shape", "shader", []); g.n[-1]["shader_model"] = node(name+" shape", k["gl"]); P = {n: ("shape", i) for i, n in enumerate(("height", "edge", "gap", "tone", "side"))}
    g.noise("grain", k["grain"][0], 3, .6, seed=.18, sy=k["grain"][1]); g.noise("wide", k["wide"][0], 3, .5, seed=.63, sy=k["wide"][1]); g.noise("blotch", 6, 5, .6, seed=.44); g.noise("fine", 48, 2, .5, seed=.27)
    def mix(n, *t):
        last = None
        for i, (s, w) in enumerate(t): a = g.math(f"{n}_w{i}", "mul", s, k=w); last = a if last is None else g.math(f"{n}_s{i}", "add", last, a)
        return last
    g.ramp("clean", mix("cm", ("grain", .62), ("wide", .38)), (.32, k["col"][0]), (.68, k["col"][1]))
    # weathered: silver-grey wood where the bark is gone or the face is old; damp dark stone
    g.step("aged", mix("ag", ("blotch", .70), ("wide", .35), ("v_Age", .30)), .74, .14); g.over("c1", g.ramp("old", "grain", (.3, k["old"][0]), (.7, k["old"][1])), "clean", "aged", .75)
    g.ramp("tone", P["tone"], (0., g3(k["tone"][0])), (1., g3(k["tone"][1]))); g.over("c2", "tone", "c1", None, 1, 2)
    if wood:                                                           # soot from the old forest fire: patches with a soft edge, dark grey, never pure black
        g.step("char", mix("ch", ("blotch", .62), ("wide", .26), (P["side"], .30), ("v_Char", .30)), .83, .16); g.over("c3", g.ramp("char_col", "grain", (.3, (.155, .15, .15)), (.7, (.26, .25, .245))), "c2", "char", .45 if name == "WoodStick" else .68); g.step("crack", "wide", .70, .04); g.over("c4", g.ramp("crack_col", "grain", (0, k["gap"]), (1, k["gap"])), "c3", "crack", .40 if name == "WoodStick" else .25)
        if name == "WoodEnd": g.over("c4b", g.ramp("rim", "fine", (.3, (.29, .26, .24)), (.7, (.42, .385, .355))), "c4", P["edge"], .95)
    else:                                                              # thin pale scratches and chips, as on the river cobbles
        g.step("chip", mix("cp", ("fine", .5), ("blotch", .4), (P["edge"], .16)), .60, .05); g.over("c4", g.ramp("chip_col", "fine", (0, (.52, .515, .505)), (1, (.60, .595, .585))), "c2", "chip", .45)
        if cut: g.over("c4m", g.ramp("mark_col", "fine", (0, (.56, .55, .535)), (1, (.63, .62, .605))), "c4", P["side"], .5)
    last = "c4b" if name == "WoodEnd" else "c4m" if cut else "c4"
    g.over("c5", g.ramp("gap_col", "fine", (0, k["gap"]), (1, tuple(v*1.35 for v in k["gap"]))), last, P["gap"], .85)
    # rime sits in the grooves and on the side the wind came from
    g.math("frost", "mul", g.step("frost_a", mix("fr", (P["edge"], .22 if cut else .38), ("blotch", .62), ("grain", .30), ("v_Frost", .30)), .90, .20), g.step("frost_any", "v_Frost", .03, .02)); g.over("c6", g.ramp("frost_col", "grain", (.3, (.60, .63, .67)), (.7, (.72, .755, .80))), "c5", "frost", .78)
    if cut and val["Frost"]:                                           # joints packed with snow and ice, a few left open
        g.math("pack", "mul", P["gap"], g.step("pack_n", mix("pk", ("blotch", .75), ("fine", .25)), .50, .07)); g.over("c6p", g.ramp("pack_col", "fine", (0, (.60, .635, .68)), (1, (.71, .745, .79))), "c6", "pack", .85)
    g.over("rough", g.ramp("r_frost", "fine", (0, g3(.9)), (1, g3(.98))), g.ramp("r_base", "grain", (.3, g3(k["rough"][0])), (.7, g3(k["rough"][1]))), "frost"); g.ramp("metal", "fine", (0, g3(0.)), (1, g3(0.)))
    if name == "StoneWall" and val["Frost"]: g.math("ledge", "mul", P["side"], g.step("ledge_n", mix("ln", ("blotch", .7), ("fine", .3)), .44, .10)); g.add("save_snowledge", "export", ["ledge"], size=9, format=0, suffix="$project_snowledge")
    h = mix("hh", (P["height"], 1.), ("grain", k["hg"]), ("wide", .10 if wood else .22)); slow(g); g.math("slow_zero", "mul", "slow_15", k=.00005); g.math("height_out", "add", h, "slow_zero")
    g.add("save_snowtop", "export", [mix("st", ("blotch", .75), ("fine", .25))], size=9, format=0, suffix="$project_snowtop")
    path = f"{HERE}/{name}_{state}.ptex"; g.save(path, "c6p" if cut and val["Frost"] else "c6", "metal", "rough", "height_out", k["h"])
    link = lambda n: {"label": n, "name": n, "shortdesc": n, "longdesc": "", "type": "linked_control", "linked_widgets": [{"node": "v_"+n, "widget": "default_in1"}]}
    g.n.append({"name": "Sliders", "type": "remote", "node_position": {"x": -500, "y": -400}, "parameters": dict(val), "widgets": [link(n) for n in val]}); g.write(path)
if __name__ == "__main__":
    for n in KINDS:
        for s, v in STATES3.items(): kind(n, s, v)
