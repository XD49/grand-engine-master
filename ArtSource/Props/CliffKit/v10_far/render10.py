# blender -b --factory-startup -P render10.py -- <out folder> [pics]      near kit against far kit against the 48 m block, in the game's own day fog; prints how much the picture changes at the swap
import sys, os, numpy as np; H10 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H10+"/../v08_game"]; A10 = sys.argv[sys.argv.index("--")+1:]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A10[0]]
import render8 as R8; from render8 import *
with bpy.data.libraries.load(H10+"/CliffFar_v10.blend") as (s, d): names = list(s.objects); d.objects = names[:]
for n, o in zip(names, d.objects):
    D[n] = o; m = o.data.materials[0]
    if "Snow" in n: o.data.materials.clear(); o.data.materials.append(MATS["snow"])
    elif m not in seen: seen.add(m); fog(m, m.node_tree.nodes["Principled BSDF"])
# the crash world's measured day fog (Coder 3's DayFog.cs and its settings, start-site sight x 3): clear 0, 10 % at 30 m, half at 90, 90 % at 135, 98 % from 180 m, thinner with height, then a haze 180 to 850 m
def her(d, xa, xb, va, vb, ma, mb): h = xb-xa; t = np.clip((d-xa)/h, 0, 1); return (2*t**3-3*t*t+1)*va+(t**3-2*t*t+t)*h*ma+(-2*t**3+3*t*t)*vb+(t**3-t*t)*h*mb
def veil(d):
    l, h, n, k, c, ls = 30., 90., 135., 180., .98, .1; s0, s1, s2, s3 = ls/l, (.5-ls)/(h-l), .4/(n-h), (c-.9)/(k-n); m0, m1, m2 = min(s0, 3*s1), .5*(s1+s2), min(.5*(s2+s3), 3*s3)
    return ls*d/l if d <= l else her(d, l, h, ls, .5, m0, m1) if d <= h else her(d, h, n, .5, .9, m1, m2) if d <= n else her(d, n, k, .9, c, m2, 0) if d <= k else c
MODE = []; FOOT = []
def lift(h): [setattr(q, "default_value", 10.+h) for q in FOOT]        # the cliff's foot stands h metres over the crash: the game's fog is thinner up there
for m in {m for m in bpy.data.materials if m.node_tree and any(k.name in m.node_tree.nodes and m.node_tree.nodes[k.name] == k for k, _ in FOG)}:
    t = m.node_tree; N, L = t.nodes.new, t.links.new; mx = next(n for n in t.nodes if n.type == "MIX_SHADER"); cd = next(n for n in t.nodes if n.type == "CAMERA"); g = N("ShaderNodeNewGeometry"); xy = N("ShaderNodeSeparateXYZ"); L(g.outputs["Position"], xy.inputs[0])
    def M(op, a, b=None, c=None):
        q = N("ShaderNodeMath"); q.operation = op
        for i, v in enumerate((a, b, c)):
            if v is None: continue
            if isinstance(v, (int, float)): q.inputs[i].default_value = v
            else: L(v, q.inputs[i])
        return q.outputs[0]
    z = cd.outputs["View Z Depth"]; r = N("ShaderNodeValToRGB"); e = r.color_ramp.elements; P = [0, 15, 30, 42, 55, 65, 75, 85, 95, 105, 115, 125, 135, 145, 155, 165, 175, 185]
    for i, d in enumerate(P): q = e[i] if i < 2 else e.new(d/200); q.position = d/200; v = veil(d); q.color = (v, v, v, 1)
    foot = N("ShaderNodeValue"); foot.outputs[0].default_value = 10.; FOOT.append(foot.outputs[0]); L(M("DIVIDE", z, 200.), r.inputs[0]); k = M("SUBTRACT", 1., M("DIVIDE", M("ADD", xy.outputs[2], foot.outputs[0]), 110.)); q = k.node; q.use_clamp = True; kk = M("MULTIPLY", M("MULTIPLY", k, k), M("SUBTRACT", 3., M("MULTIPLY", k, 2.))); v = M("MULTIPLY", r.outputs[0], M("ADD", .35, M("MULTIPLY", kk, .65)))
    b = M("DIVIDE", M("SUBTRACT", z, 180.), 670.); b.node.use_clamp = True; game = M("SUBTRACT", 1., M("MULTIPLY", M("SUBTRACT", 1., v), M("SUBTRACT", 1., b))); nz = M("MULTIPLY", z, .05); night = M("SUBTRACT", 1., M("EXPONENT", M("MULTIPLY", M("MULTIPLY", nz, nz), -1.)))
    sel, on = N("ShaderNodeValue"), N("ShaderNodeValue"); MODE.append((sel.outputs[0], on.outputs[0])); f = M("ADD", M("MULTIPLY", game, M("SUBTRACT", 1., sel.outputs[0])), M("MULTIPLY", night, sel.outputs[0])); L(M("MULTIPLY", f, on.outputs[0]), mx.inputs[0])
def air(kind): light("night" if kind == "night" else "day", 0); [(setattr(a, "default_value", 1. if kind == "night" else 0.), setattr(b, "default_value", 0. if kind == "clear" else 1.)) for a, b in MODE]
near_put = R8.put
def far_put(n, *a, **k): near_put(n+"_Far" if "Cliff_"+n+"_Far" in D else n, *a, **k)
def lay(far, k="A"): clear(); R8.put = far_put if far else near_put; R8.scene(k)
def px(p):
    i = bpy.data.images.load(p); w, h = i.size; a = np.empty(w*h*4, np.float32); i.pixels.foreach_get(a); bpy.data.images.remove(i); return a.reshape(h, w, 4)[..., :3].mean(2)*255
def change(a, b):
    """mean over the cliff's part of the picture, and the worst 8 x 8 pixel patch"""
    d = px(a)-px(b); h, w = d.shape; q = d[:h//8*8, :w//8*8].reshape(h//8, 8, w//8, 8).mean((1, 3)); s = np.abs(q); hit = s > .15; return s[hit].mean() if hit.any() else 0, np.quantile(s[hit], .99) if hit.any() else 0, s.max()
if __name__ == "__main__":
    R(1920, 1080); DI = () if "along" in A10 else (30, 45, 60, 75, 90, 105, 120, 135, 150, 180)
    for far in (0, 1):
        lay(far)
        for kind in ("game", "clear"):
            air(kind)
            for d in DI: look((-14, -d, 3), (-6, 0, 12), 70); shoot(f"{OUT}/{kind}_{d}_{'far' if far else 'near'}.png")
    for kind in ("game", "clear"):
        for d in DI: print("CHANGE", kind, d, "m: mean %.2f, worst 1 in 100 patches %.2f, worst patch %.2f grey steps" % change(f"{OUT}/{kind}_{d}_near.png", f"{OUT}/{kind}_{d}_far.png"))
    # along the wall, and the 48 m block against six near columns and six far ones
    for kind in ("game", "clear"):
        for far in (0, 1): lay(far); air(kind); look((-130, -44, 3), (0, 0, 12), 40); shoot(f"{OUT}/{kind}_along_{'far' if far else 'near'}.png")
        print("CHANGE", kind, "seen from the side at 20 degrees, 110 to 170 m away: mean %.2f, worst 1 in 100 patches %.2f, worst patch %.2f grey steps" % change(f"{OUT}/{kind}_along_near.png", f"{OUT}/{kind}_along_far.png"))
    if "along" in A10: sys.exit()
    BL = [["Steep_B", "Steep_C", "Steep_Ledge_6", "Steep_A", "Steep_C", "Steep_B"], ["Steep_C", "Steep_Ledge_4", "Steep_B", "Steep_A", "Steep_B", "Steep_A"], ["Steep_Top_D", "Steep_Top_B", "Steep_Top_E", "Steep_Top_A", "Steep_Top_C", "Steep_Top_D"]]
    for t in ("near", "far", "block"):
        clear()
        if t == "block": o = D["Cliff_Block48_Far"].copy(); sc.collection.objects.link(o); OBJ.append(o)
        else: [(far_put if t == "far" else near_put)(q, 8*c-20, 2*r, 8*r) for r in range(3) for c in range(6) for q in ([BL[r][c]]+(["Snow_Cap_"+BL[2][c][-1]] if r == 2 else []))]
        me = bpy.data.meshes.new("g"); me.from_pydata([(-400, -500, 0), (400, -500, 0), (400, 1, 0), (-400, 1, 0), (-24, 9, 23.7), (24, 9, 23.7), (24, 60, 26), (-24, 60, 26)], [], [(0, 1, 2, 3), (4, 5, 6, 7)]); me.materials.append(MATS["snow"]); o = bpy.data.objects.new("g", me); sc.collection.objects.link(o); OBJ.append(o)
        for kind in ("game", "clear"):
            air(kind)
            for d in (120, 180, 250, 400): look((-14, -d, 3), (0, 0, 12), 70); shoot(f"{OUT}/b_{kind}_{d}_{t}.png")
    for kind in ("game", "clear"):
        for t in ("far", "block"):
            for d in (120, 180, 250, 400): print("CHANGE", kind, t, d, "m: mean %.2f, worst 1 in 100 patches %.2f, worst patch %.2f grey steps" % change(f"{OUT}/b_{kind}_{d}_near.png", f"{OUT}/b_{kind}_{d}_{t}.png"))
