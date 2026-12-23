# The plate on a wall three ways: first version, new tile alone, new tile + wall rule.  blender -b ../../../Props/CrashField/v02_stage1/CrashField_v02_stage1.blend -P render_wall.py -- <out folder> CF_Locker_Standing <folder with the first version>
import bpy, sys, os, math
RF = os.path.join(os.path.dirname(os.path.abspath(__file__)), "render_frontier.py"); src = open(RF).read().split("for tag, m in ((")[0]; __file__ = RF; exec(src); NEW, OLD = HERE, sys.argv[-1]
o.hide_render = True; wall.hide_render = False; W_, H_ = 12.8, 3.2; wall.scale = (W_, .12, H_); wall.location = (0, .06, H_/2); bpy.context.view_layer.update(); wm = wall.data
for nm_, k in (("wall", 1.6), ("macro", 7.3)):
    uv = wm.uv_layers.new(name=nm_)
    for p in wm.polygons:
        for l in p.loop_indices: c = wm.vertices[wm.loops[l].vertex_index].co; uv.data[l].uv = (c.x*W_/k+.2, (c.z if abs(p.normal.z) < .5 else c.y*.0375)*H_/k)
def rule(m, state):                                                    # what the engine's shader has to do
    t = m.node_tree; L = t.links.new; b = t.nodes["Principled BSDF"]; u = t.nodes.new("ShaderNodeUVMap"); u.uv_map = "macro"; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(NEW+"/128/IndustrialWall_macro.png", check_existing=True); i.image.colorspace_settings.name = "Non-Color"; L(u.outputs[0], i.inputs[0]); s = t.nodes.new("ShaderNodeSeparateColor"); L(i.outputs[0], s.inputs[0])
    def mth(op, a, c, d=0.):
        n = t.nodes.new("ShaderNodeMath"); n.operation = op
        for q, v in zip(n.inputs, (a, c, d)):
            if isinstance(v, (int, float)): q.default_value = v
            else: L(v, q)
        return n.outputs[0]
    col = b.inputs["Base Color"].links[0].from_socket; ro = b.inputs["Roughness"].links[0].from_socket; k = mth("MULTIPLY_ADD", s.outputs[0], .44, .78); v = t.nodes.new("ShaderNodeVectorMath"); v.operation = "SCALE"; L(col, v.inputs[0]); L(k, v.inputs["Scale"]); L(v.outputs[0], b.inputs["Base Color"]); L(mth("ADD", ro, mth("MULTIPLY_ADD", s.outputs[1], .30, -.15)), b.inputs["Roughness"])
    if state == "Frosted":
        su = t.nodes.new("ShaderNodeUVMap"); su.uv_map = "wall"; n = t.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(NEW+"/128/IndustrialPlate_Frosted_snowledge.png", check_existing=True); n.image.colorspace_settings.name = "Non-Color"; L(su.outputs[0], n.inputs[0])
        g = t.nodes.new("ShaderNodeClamp"); L(mth("MULTIPLY", mth("SUBTRACT", mth("ADD", s.outputs[2], mth("MULTIPLY", n.outputs[0], .35)), .82), 9.), g.inputs[0]); f = mth("MULTIPLY", g.outputs[0], n.outputs[0]); x = t.nodes.new("ShaderNodeMix"); x.data_type = "RGBA"; L(f, x.inputs["Factor"]); L(v.outputs[0], x.inputs[6]); x.inputs[7].default_value = (.56, .60, .66, 1); L(x.outputs[2], b.inputs["Base Color"])
    return m
sc.render.use_border = False; sc.render.resolution_x, sc.render.resolution_y = 1092, 560; cam.data.angle = math.radians(38)
for st in ("Dry", "Frosted"):
    HERE = MM = OLD; a = mm(st, 128, 0, "wall"); HERE = MM = NEW; b_ = mm(st, 128, 0, "wall"); c_ = rule(mm(st, 128, 0, "wall"), st)
    for tag, m in (("old", a), ("tile", b_), ("rule", c_)):
        wm.materials[0] = m; look((-3.2, -7, 1.75), (0, 0, 1.5)); fire.location = (-3.6, -1.7, .7)
        for lt, f in (("day", day), ("night", night)): f(); shoot(f"{st}_{tag}_{lt}")
