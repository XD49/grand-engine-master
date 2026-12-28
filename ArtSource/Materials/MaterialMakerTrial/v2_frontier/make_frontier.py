# ART-MM-1 v2: ONE Material Maker graph for old industrial plate (Frontier v01 look), with sliders. The files differ only in the slider values.  python make_frontier.py
# One tile = 1.6 m; 128 px = 80 px per metre. Open a .ptex in Material Maker 1.8 and move the values on the node called "Sliders".
import os
HERE = os.path.dirname(os.path.abspath(__file__)); H2 = HERE
src = open(HERE+"/../make_graphs.py").read().split("# (a) forged")[0]; exec(src); HERE = H2
RELIEF = 1.7                                                          # normal map strength; was 0.9
STATES = {"Dry": dict(Paint=.50, Rust=.30, Grime=.50, Frost=0., Snow=0.), "Frosted": dict(Paint=.38, Rust=.40, Grime=.50, Frost=.55, Snow=.60)}

# our own node: only the layout (plates, one post, two bars, bolts). y grows downward. Everything else is standard nodes.
GL = """
float fr_per(float a) { return abs(fract(a+0.5)-0.5); }
float fr_right(vec2 u) { return step(0.55, u.x); }
float fr_post(vec2 u) { return fr_per(u.x)-0.034; }
float fr_bar(vec2 u) { return fr_per(u.y)-0.024; }
float fr_seam(vec2 u) { float d = abs(u.y-0.62); return u.y > 0.62 ? min(d, abs(u.x-0.55)) : d; }
float fr_bolt(vec2 u) {
	float y8 = (fract(u.y*8.0)-0.5)/8.0; float x8 = (fract(u.x*8.0)-0.5)/8.0;
	float d = min(length(vec2(fr_per(u.x), y8)), length(vec2(x8, fr_per(u.y)))); d = min(d, length(vec2(x8, u.y-0.660)));
	return d-0.0145; }
float fr_raised(vec2 u) { u = fract(u); float h = 0.20*smoothstep(0.005, -0.005, fr_bar(u)); h = max(h, 0.26*smoothstep(0.005, -0.005, fr_post(u))); return h+0.34*sqrt(clamp(-fr_bolt(u)/0.0145, 0.0, 1.0)); }
float fr_h(vec2 u) { u = fract(u); float h = 0.45+fr_raised(u); float cover = max(step(fr_bar(u), 0.0), step(fr_post(u), 0.0)); return h-0.30*(1.0-cover)*smoothstep(0.0085, 0.003, fr_seam(u)); }
float fr_edge(vec2 u) { float d = min(min(abs(fr_post(u)), abs(fr_bar(u))), min(fr_seam(u)-0.007, max(fr_bolt(u), 0.0)+0.003)); return 1.0-clamp(d/0.035, 0.0, 1.0); }
float fr_hollow(vec2 u) { float d = min(max(fr_post(u), 0.0)+step(fr_post(u), 0.0), max(fr_bar(u), 0.0)+step(fr_bar(u), 0.0)); d = min(d, fr_seam(u)); d = min(d, abs(fr_bolt(u)-0.003)*1.5); return 1.0-clamp(d/0.030, 0.0, 1.0); }
float fr_below(vec2 u) { float t = u.y; if (u.y > 0.62) t = min(t, u.y-0.62+0.10); return 1.0-clamp(t/0.42, 0.0, 1.0); }
float fr_ledge(vec2 u) { float up = fract(-u.y-0.024+0.5)-0.5; return up < -0.008 ? 0.0 : (1.0-clamp(up/0.05, 0.0, 1.0)); }
float fr_tone(vec2 u) { if (fr_post(u) < 0.0 || fr_bar(u) < 0.0) return 0.35; if (u.y < 0.62) return 0.60; return u.x < 0.55 ? 0.42 : 0.55; }
float fr_drift(vec2 u) { return 1.0-clamp((1.0-u.y)/0.30, 0.0, 1.0); }
float fr_corner(vec2 u) { float d = max(fr_post(u), 0.0)+step(fr_post(u), 0.0); d = min(d, fr_seam(u)); return 1.0-clamp(d/0.045, 0.0, 1.0); }
"""
# a post face is 0.5 m wide and one tile holds three of them side by side, 0.533 m apart (all different wear). Two thick flanges with one row of bolts each, a sunk web between. Nothing runs across.
GP = """
float fp_x(vec2 u) { return abs(fract(u.x*3.0)-0.5)*0.5333; }
float fp_bolt(vec2 u) { return length(vec2(fp_x(u)-0.190, (fract(u.y*8.0)-0.5)*0.2))-0.026; }
float fp_h(vec2 u) { float x = fp_x(u); float h = 0.30+0.42*smoothstep(0.132, 0.148, x); h -= 0.30*smoothstep(0.238, 0.256, x); return h+0.34*sqrt(clamp(-fp_bolt(u)/0.026, 0.0, 1.0)); }
float fp_edge(vec2 u) { float x = fp_x(u); return max(1.0-clamp(abs(x-0.247)/0.040, 0.0, 1.0), 0.75*(1.0-clamp(abs(x-0.150)/0.022, 0.0, 1.0))); }
float fp_hollow(vec2 u) { float x = fp_x(u); float d = min(abs(x-0.130), abs(fp_bolt(u)-0.005)*1.5); return 1.0-clamp(d/0.040, 0.0, 1.0); }
float fp_below(vec2 u) { float x = abs(fp_x(u)-0.190); return 0.45*(1.0-clamp(x/0.035, 0.0, 1.0))+0.30; }
float fp_corner(vec2 u) { float x = fp_x(u); return x > 0.142 ? 0.0 : 1.0-clamp((0.142-x)/0.055, 0.0, 1.0); }
float fp_tone(vec2 u) { return fp_x(u) < 0.140 ? 0.10 : 0.35; }
"""
PLAIN = {"Height": .45, "Below a bar": .30, "Corners": .45, "Drift": .20, "Tone": .5}                # what a plain sheet gets instead
out = lambda e, n: {"type": "f", "f": f"mix({PLAIN.get(n, 0.):.2f}, {e}, $fr($uv))", "shortdesc": n, "longdesc": n}
PLATE = {"name": "Plate layout", "shortdesc": "Plate layout", "longdesc": "Plates, post, bars and bolts", "code": "", "instance": "", "global": GL, "parameters": [], "inputs": [{"name": "fr", "type": "f", "label": "Frame", "default": "1.0", "shortdesc": "Frame", "longdesc": "1 = post, bars, seams and bolts; 0 = plain sheet"}],
         "outputs": [out("fr_h($uv)", "Height"), out("fr_edge(fract($uv))", "Edges"), out("fr_hollow(fract($uv))", "Hollows"), out("fr_below(fract($uv))", "Below a bar"), out("fr_ledge(fract($uv))", "Ledges"),
                     out("(1.0-max(step(fr_bar(fract($uv)), 0.0), step(fr_post(fract($uv)), 0.0)))*smoothstep(0.009, 0.004, fr_seam(fract($uv)))", "Seams"), out("smoothstep(0.002, -0.003, fr_bolt(fract($uv)))", "Bolts"), out("fr_corner(fract($uv))", "Corners"), out("fr_drift(fract($uv))", "Drift"), out("fr_tone(fract($uv))", "Tone")]}

pout = lambda e, n: {"type": "f", "f": e, "shortdesc": n, "longdesc": n}
POST = dict(PLATE, name="Post layout", shortdesc="Post layout", longdesc="Three post faces, 0.5 m wide each", **{"global": GP}, outputs=[pout(e, n) for e, n in (("fp_h($uv)", "Height"), ("fp_edge($uv)", "Edges"), ("fp_hollow($uv)", "Hollows"), ("fp_below($uv)", "Below a bar"), ("0.0*$uv.x", "Ledges"), ("0.0*$uv.x", "Seams"), ("smoothstep(0.003, -0.005, fp_bolt($uv))", "Bolts"), ("fp_corner($uv)", "Corners"), ("0.10+0.0*$uv.x", "Drift"), ("fp_tone($uv)", "Tone"))])

def slow(g):                                                           # invisible; keeps Material Maker 1.8 from crashing at start
    g.add("slow_0", "bricks", [], .3, pattern=0, repeat=1, rows=2, columns=2, row_offset=.5, mortar=.02, bevel=.05, round=0, corner=.1)
    for i in range(1, 16): g.add(f"slow_b{i}", "bricks", [], .3, pattern=i % 5, repeat=1, rows=2, columns=2, row_offset=.5, mortar=.02+.01*i, bevel=.05, round=0, corner=.1); g.math(f"slow_{i}", "add", f"slow_{i-1}", f"slow_b{i}")

def macro(path):
    """One slow picture for the whole wall, 128 px over 7.3 m: red = lighter or darker, green = duller or shinier, blue = where ledges hold snow."""
    g = G(); slow(g); g.math("zero", "mul", "slow_15", k=.00005); w = {}
    for n, sx, sy, sd in (("value", 5, 3, .13), ("shine", 6, 4, .52), ("snowy", 6, 5, .87)): g.noise(n, sx, 4, .55, seed=sd, sy=sy); g.ramp(n+"_c", g.math(n+"_z", "add", n, "zero"), (.34, g3(0.)), (.66, g3(1.))); w[n] = g.add(n+"_g", "ensure_greyscale", [n+"_c"])
    g.add("rgb", "combine", [w["value"], w["shine"], w["snowy"]]); g.add("Material", "material", ["rgb"], albedo_color={"type": "Color", "r": 1, "g": 1, "b": 1, "a": 1}, metallic=1, roughness=1, emission_energy=1, normal=1, ao=1, depth_scale=1, size=9, sss=0)
    g.add("save_macro", "export", ["rgb"], size=9, format=0, suffix="$project_macro"); g.write(path)

def build(path, val, layout=PLATE):
    g = G()
    for k, v in val.items(): g.math("v_"+k, "add", None); g.n[-1]["parameters"]["default_in1"] = v
    g.add("plate", "shader", ["v_Frame"]); g.n[-1]["shader_model"] = layout; P = {k: ("plate", i) for i, k in enumerate(("height", "edge", "hollow", "below", "ledge", "seam", "bolt", "corner", "drift", "tone"))}
    g.noise("wide", 3, 3, .5, seed=.63); g.noise("blotch", 7, 5, .6, seed=.44); g.noise("grain", 30, 3, .6, seed=.18); g.noise("drip", 34, 3, .5, seed=.27, sy=3); g.noise("drip_wide", 11, 3, .5, seed=.71, sy=2)
    def mix(n, *t):                                                    # weighted sum: (source, weight) ...
        last = None
        for i, (s, w) in enumerate(t): a = g.math(f"{n}_w{i}", "mul", s, k=w); last = a if last is None else g.math(f"{n}_s{i}", "add", last, a)
        return last
    # bare blue-grey steel, then what is left of a thin grey-green paint: gone at edges, whole in the middle of a plate
    g.ramp("steel", mix("sm", ("grain", .5), ("blotch", .5)), (.32, (.435, .455, .48)), (.68, (.515, .535, .56)))
    g.step("paint_left", mix("pl", ("blotch", .60), ("wide", .30), ("grain", .16), (P["edge"], -.20), ("v_Paint", .50)), .69, .05)
    g.over("c1", g.ramp("paint", mix("pm", ("wide", .6), ("grain", .4)), (.32, (.53, .55, .57)), (.68, (.62, .64, .655))), "steel", "paint_left", .72)
    # dirty water ran down from every bar: long dark stains, fading out
    g.step("stain", mix("gm", ("drip", .42), ("drip_wide", .45), (P["below"], .30), ("v_Grime", .30)), .74, .22); g.over("c2", g.ramp("stain_col", "grain", (.3, (.40, .41, .42)), (.7, (.45, .46, .47))), "c1", "stain", .70)
    # scraped edges, thin and broken
    g.step("scrape", mix("sc", (P["edge"], .62), ("blotch", .55), ("grain", .30)), 1.04, .05); g.over("c3", g.ramp("scrape_col", "grain", (.3, (.52, .55, .58)), (.7, (.60, .63, .66))), "c2", "scrape", .50)
    # rust: starts in seams and round bolts, and runs down in thin streaks under the bars
    g.step("rust_seat", mix("rs", (P["hollow"], .42), ("blotch", .55), ("grain", .25), ("v_Rust", .40)), .93, .07); g.step("rust_run", mix("rr", ("drip", .60), ("drip_wide", .30), (P["below"], .34), ("v_Rust", .40)), .93, .16)
    g.math("rust_run2", "mul", "rust_run", k=.62); g.math("rust", "max", "rust_seat", "rust_run2"); g.over("c4", g.ramp("rust_col", mix("rm", ("grain", .7), ("blotch", .3)), (.3, (.38, .305, .27)), (.7, (.485, .37, .31))), "c3", "rust", .80)
    g.math("hollow_dark", "mul", P["hollow"], P["hollow"]); g.over("c5", g.ramp("dirt_col", "grain", (0, (.27, .285, .30)), (1, (.32, .335, .35))), "c4", "hollow_dark", .30); g.over("c6", g.ramp("seam_col", "grain", (0, (.17, .18, .19)), (1, (.22, .23, .24))), "c5", P["seam"], .70)
    # frost: a thin grey bloom that grows out of the hollows; snow: packed white on top of bars and bolts only
    g.math("frost_seen", "mul", g.step("frost_a", mix("fr", (P["corner"], .30), (P["drift"], .34), ("blotch", .70), ("grain", .35), ("v_Frost", .30)), 1.05, .22), g.step("frost_any", "v_Frost", .03, .02)); g.ramp("tone", P["tone"], (0., g3(.66 if layout is POST else .80)), (1., g3(1.))); g.over("c6b", "tone", "c6", None, 1, 2); g.over("c7", g.ramp("frost_col", "grain", (.3, (.60, .645, .70)), (.7, (.70, .745, .80))), "c6b", "frost_seen", .62)
    g.math("snow", "mul", g.step("snow_a", mix("sn", (P["ledge"], .62), ("blotch", 1.10), ("grain", .30), ("v_Snow", .50)), 1.36, .06), g.math("snow_ok", "mul", g.step("snow_any", "v_Snow", .03, .02), g.step("on_ledge", P["ledge"], .06, .05))); g.add("save_snowledge", "export", ["snow"], size=9, format=0, suffix="$project_snowledge")
    g.math("d1", "max", "rust", "stain"); g.math("dull", "max", "d1", "frost_seen")
    g.over("m1", g.ramp("m_paint", "grain", (0, g3(.05)), (1, g3(.05))), g.ramp("m_steel", "grain", (0, g3(.25)), (1, g3(.25))), "paint_left"); g.over("metal", g.ramp("m_dull", "grain", (0, g3(0.)), (1, g3(0.))), "m1", "dull")
    # roughness does the work at night: worn steel and paint give a broad dull shine, rust and snow give none
    g.over("r1", g.ramp("r_paint", "grain", (.3, g3(.44)), (.7, g3(.66))), g.ramp("r_steel", "grain", (.3, g3(.32)), (.7, g3(.48))), "paint_left"); g.over("rough", g.ramp("r_dull", "grain", (0, g3(.80)), (1, g3(.95))), "r1", "dull")
    h9 = mix("h9", (P["height"], 1.), ("wide", .45), ("grain", .025), ("paint_left", .016))
    slow(g)
    g.math("slow_zero", "mul", "slow_15", k=.00005); g.math("height_out", "add", h9, "slow_zero")
    g.add("save_snowtop", "export", [mix("st", ("blotch", .75), ("grain", .25))], size=9, format=0, suffix="$project_snowtop")
    g.save(path, "c7", "metal", "rough", "height_out", RELIEF)
    link = lambda k: {"label": k, "name": k, "shortdesc": k, "longdesc": "", "type": "linked_control", "linked_widgets": [{"node": "v_"+k, "widget": "default_in1"}]}
    g.n.append({"name": "Sliders", "type": "remote", "node_position": {"x": -500, "y": -400}, "parameters": dict(val), "widgets": [link(k) for k in val]}); g.write(path)
if __name__ == "__main__":
    macro(f"{HERE}/IndustrialWall.ptex")
    for s, v in STATES.items():
        for n, f in (("Plate", 1.), ("Sheet", 0.)): build(f"{HERE}/Industrial{n}_{s}.ptex", dict(v, Frame=f))
        build(f"{HERE}/IndustrialPost_{s}.ptex", dict(v, Frame=1., Snow=0.), POST)
