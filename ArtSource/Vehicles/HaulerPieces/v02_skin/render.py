# blender -b --factory-startup -P render.py -- <out> [final] [look]     the Nose in its own skin, v01's scene and cameras. Blender, not the game
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); exec(open(HV+"/../v01/render.py", encoding="utf8").read().split('if __name__ == "__main__":')[0].replace("os.path.abspath(__file__)", "HV+'/../v01/render.py'").replace("HV = ", "V1 = ").replace("[HV, HV+", "[V1, V1+").replace("load(HV+", "load(V1+").replace("D_ = HV+", "D_ = V1+"))
sys.path.insert(0, HV); import skin
def skinmat():
    m = bpy.data.materials.new("NoseSkin"); m.use_nodes = True; m.use_backface_culling = True; t = m.node_tree; N, K = t.nodes.new, t.links.new; b = t.nodes["Principled BSDF"]; u = N("ShaderNodeUVMap"); u.uv_map = "skin"
    def im(n, c): i = N("ShaderNodeTexImage"); i.image = bpy.data.images.load(f"{HV}/tex/Nose_{n}.png"); i.image.colorspace_settings.name = c; i.image.alpha_mode = "CHANNEL_PACKED"; K(u.outputs[0], i.inputs[0]); return i
    c, n, k = im("colour", "sRGB"), im("normal", "Non-Color"), im("mask", "Non-Color"); nm = N("ShaderNodeNormalMap"); nm.uv_map = "skin"; K(n.outputs[0], nm.inputs["Color"]); K(nm.outputs[0], b.inputs["Normal"]); s = N("ShaderNodeSeparateColor"); K(k.outputs[0], s.inputs[0]); K(c.outputs[0], b.inputs["Base Color"])
    r = N("ShaderNodeMath"); r.operation = "SUBTRACT"; r.inputs[0].default_value = 1; K(k.outputs[1], r.inputs[1]); K(r.outputs[0], b.inputs["Roughness"]); K(s.outputs[0], b.inputs["Metallic"])
    # weather snow, as the game lays it: on what looks up, thicker behind the ledges, only where the mask lets it
    g = N("ShaderNodeNewGeometry"); z = N("ShaderNodeSeparateXYZ"); K(g.outputs["True Normal"], z.inputs[0]); o = N("ShaderNodeTexCoord"); q = N("ShaderNodeTexNoise"); q.inputs["Scale"].default_value = .75; q.inputs["Detail"].default_value = 7; q.inputs["Roughness"].default_value = .62; K(o.outputs["Object"], q.inputs["Vector"])
    a = N("ShaderNodeMath"); a.operation = "MULTIPLY_ADD"; a.inputs[1].default_value = .55; K(z.outputs[2], a.inputs[0]); K(q.outputs[0], a.inputs[2]); a2 = N("ShaderNodeMath"); a2.operation = "MULTIPLY_ADD"; a2.inputs[1].default_value = .35; K(s.outputs[2], a2.inputs[0]); K(a.outputs[0], a2.inputs[2]); e = N("ShaderNodeMapRange"); e.inputs[1].default_value, e.inputs[2].default_value = 1.10, 1.24; K(a2.outputs[0], e.inputs[0])
    ok = N("ShaderNodeMath"); ok.operation = "GREATER_THAN"; ok.inputs[1].default_value = .02; K(s.outputs[2], ok.inputs[0]); w = N("ShaderNodeMath"); w.operation = "MULTIPLY"; K(e.outputs[0], w.inputs[0]); K(ok.outputs[0], w.inputs[1])
    for nme, v in (("Base Color", (.50, .53, .58, 1)), ("Metallic", 0.), ("Roughness", .95)):
        l = b.inputs[nme].links[0].from_socket; x = N("ShaderNodeMix"); i = (0, 2, 3, 0)
        if nme == "Base Color": x.data_type = "RGBA"; i = (0, 6, 7, 2)
        K(w.outputs[0], x.inputs[0]); K(l, x.inputs[i[1]]); x.inputs[i[2]].default_value = v; K(x.outputs[i[3]], b.inputs[nme])
    fog(m, b); return m
SK = skinmat(); S0, _ = skin.build()
def put_nose():
    clear(); o = pieces.drawn("Hauler_Nose", MT, sc.collection.objects.link); me = o.data; assert len(me.polygons) == len(S0.F) and all(tuple(p.vertices) == tuple(f) for p, f in zip(me.polygons, S0.F)); me.materials.clear(); me.materials.append(SK); me.polygons.foreach_set("material_index", [0]*len(me.polygons)); u = me.uv_layers.new(name="skin"); u.data.foreach_set("uv", [c for f in S0.auv for p in f for c in p]); OBJ.append(o)
    s, i = pieces.make("Hauler_Nose"); h = i["h"]; snow((h.rows[h.in0]-i["cx"], h.rows[h.in1]-i["cx"], 2.85), [(a-i["cx"], b-i["cx"], y) for a, b, y in i["gaps"]]); bpy.context.view_layer.update(); return i
J = A[1:]; T_ = ("day", "night"); EX = {"in_fwd": ((3.2, 1.2, 1.8), (-4.0, -.2, 1.7), 72), "far": ((-8.5, 10.5, 2.4), (0, 0, 2.3), 62), "front": ((-13., -8.0, 2.2), (-1, 0, 2.2), 58), "close": ((2.0, -6.4, 1.9), (1.2, -2, 2.1), 62)}
for t in T_:
    if not [q for q in J if q.startswith(t) or q == t]: continue
    i = put_nose(); f = (i["fire"][0]-i["cx"], i["fire"][1]); flames(*f); man(4.4, -4.2, -.6); man(2.2, -.3, .5, DECK); air(t, f)
    for q in [q.split(":")[1] for q in J if q.startswith(t+":")]:
        if q == "outside": look((7.5, -10.2, 2.3), (.2, .2, 2.3), 62)
        elif q == "inside": look((6.0, -1.5, 1.8), (1.2, .7, 1.75), 78)
        else: look(*EX[q])
        shoot(f"Skin_{t}_{q}")
