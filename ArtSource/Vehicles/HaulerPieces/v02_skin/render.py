# blender -b --factory-startup -P render.py -- <out> <Hauler_X> <day|night>:<view> ...     a hull in its own skin, v01's scene and cameras. Blender, not the game
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); exec(open(HV+"/../v01/render.py", encoding="utf8").read().split('if __name__ == "__main__":')[0].replace("os.path.abspath(__file__)", "HV+'/../v01/render.py'").replace("HV = ", "V1 = ").replace("[HV, HV+", "[V1, V1+").replace("load(HV+", "load(V1+").replace("D_ = HV+", "D_ = V1+"))
sys.path.insert(0, HV); import skin; WHO = A[1]; TX = WHO[7:] if WHO in pieces.HULLS else "Small"; TINY = WHO in pieces.SMALL
def skinmat():
    m = bpy.data.materials.new("NoseSkin"); m.use_nodes = True; m.use_backface_culling = True; t = m.node_tree; N, K = t.nodes.new, t.links.new; b = t.nodes["Principled BSDF"]; u = N("ShaderNodeUVMap"); u.uv_map = "skin"
    def im(n, c): i = N("ShaderNodeTexImage"); i.image = bpy.data.images.load(os.environ.get("TEXDIR", HV+"/tex")+f"/{TX}_{n}.png"); i.image.colorspace_settings.name = c; i.image.alpha_mode = "CHANNEL_PACKED"; K(u.outputs[0], i.inputs[0]); return i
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
SK = skinmat(); S0, _ = skin.build(WHO)
def put_nose():
    clear(); o = pieces.drawn(WHO, MT, sc.collection.objects.link); me = o.data; assert len(me.polygons) == len(S0.F) and all(tuple(p.vertices) == tuple(f) for p, f in zip(me.polygons, S0.F)); me.materials.clear(); me.materials.append(SK); me.polygons.foreach_set("material_index", [0]*len(me.polygons)); u = me.uv_layers.new(name="skin"); u.data.foreach_set("uv", [c for f in S0.auv for p in f for c in p]); OBJ.append(o)
    s, i = pieces.make(WHO)
    if TINY: snow(); bpy.context.view_layer.update(); return i
    h = i["h"]; snow((h.rows[h.in0]-i["cx"], h.rows[h.in1]-i["cx"], 2.85), [(a-i["cx"], b-i["cx"], y) for a, b, y in i["gaps"]]); bpy.context.view_layer.update(); return i
VIEW = {"Hauler_Nose": (((7.5, -10.2, 2.3), (.2, .2, 2.3)), ((6.0, -1.5, 1.8), (1.2, .7, 1.75)), (4.4, -4.2, -.6), (2.2, -.3, .5)), "Hauler_Mid": (((-9.5, 14.5, 2.6), (-.6, .5, 2.4)), ((.2, -1.2, 1.8), (8.6, .5, 1.6)), (-3.4, 4.6, 2.6), (4.3, 1.4, -1.6)), "Hauler_Tail": (((-10.5, -8.2, 2.5), (.2, .1, 2.6)), ((-3.9, -.6, 1.8), (3.0, .2, 1.75)), (-6.3, -2.4, -1.), (1.9, 1.0, 2.4))}.get(WHO)          # v01's own cameras
J = A[2:]; EX = {"in_fwd": ((3.2, 1.2, 1.8), (-4.0, -.2, 1.7), 72), "in_fire": ((-3.0, 1.2, 1.8), (4.5, -.3, 1.7), 72), "far": ((-8.5, 10.5, 2.4), (0, 0, 2.3), 62), "front": ((-13., -8.0, 2.2), (-1, 0, 2.2), 58), "slide": ((3., -20., 2.2), (0, 0, 2.2), 58), "far20": ((13., -16., 2.0), (0, 0, 2.2), 50), "back": ((14., -8., 2.4), (0, 0, 2.4), 58), "back2": ((14., 8., 2.4), (0, 0, 2.4), 58), "top": ((-9., -10., 8.5), (0, 0, 3.), 62)}
for t in ("day", "night") if not TINY else ():
    V_ = [q.split(":")[1] for q in J if q.startswith(t+":")]
    if not V_: continue
    i = put_nose(); f = (i["fire"][0]-i["cx"], i["fire"][1]); (oc, oa), (ic, ia), mo, mi = VIEW; flames(*f); man(*mo[:2], mo[2]); man(mi[0], mi[1], mi[2], DECK); air(t, f)
    for q in V_: look(*((oc, oa, 62) if q == "outside" else (ic, ia, 78) if q == "inside" else EX[q])); shoot(f"{TX}_{t}_{q}")
CAM = {"Hauler_Engine": ((-6.5, -7.5, 2.0), (0, 0, 1.4), (-3.4, -3.2)), "Hauler_HullSlice": ((5.0, 7.5, 2.0), (0, 0, 2.2), (3.0, 2.6)), "Hauler_Propeller": ((-6.0, -5.5, 1.9), (0, 0, 1.8), (-1.6, -2.8)), "Hauler_Fin": ((-6.5, -10., 2.0), (0, 0, 3.7), (-3.6, -2.0)), "Hauler_WingEnd": ((-7.0, 6.0, 2.2), (0, 0, 1.2), (-3.4, .6))}          # v01's own cameras
LOW = dict(under=((4.2, -3.2, .45), (-.4, .2, 1.5), 90))          # low, from under the wing
if TINY:
    c, a, m = CAM[WHO]
    for q in J: put_nose(); man(*m, .6); air("day"); look(*LOW[q]) if q in LOW else look(c if q == "one" else (-c[0], -c[1], c[2]), a, 62); shoot(f"{WHO[7:]}_{q}", 1200, 675)
