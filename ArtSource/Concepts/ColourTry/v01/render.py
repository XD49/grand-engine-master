# blender -b --factory-startup -P render.py -- <folder with Nose_A.png ...> <A|B|C|0> <day> <night> <machine>     three views in one direction; 0 = today's colours. Blender, not the game
import sys, os; ME = os.path.dirname(os.path.abspath(__file__)); AA = sys.argv[sys.argv.index("--")+1:]; OUTD, Q, JOBS = AA[0], AA[1], AA[2:]; AS = ME+"/../../.."; sys.argv = ["x", "--", OUTD, "Hauler_Nose"]
P_ = AS+"/Vehicles/HaulerPieces/v02_skin/render.py"; exec(open(P_, encoding="utf8").read().split("\nJ = A[2:]")[0].replace("os.path.abspath(__file__)", "os.path.abspath(P_)", 1))
sys.path.insert(0, ME); from dirs import D, lin as LIN; from mathutils import Matrix, Vector
COL = D.get(Q); GREY = (120, 118, 112); hu, lo, ma = (COL[k] for k in ("human", "loot", "machine")) if COL else (GREY, GREY, (255, 120, 50))
if COL:
    for nd in SK.node_tree.nodes:
        if nd.type == "TEX_IMAGE" and "colour" in nd.image.name: nd.image = bpy.data.images.load(f"{OUTD}/Nose_{Q}.png")
def bring(path, tex, at, turn=0., tilt=(0, 0), size=1., how=None, rough=.85, closest=False):
    """a prop from its own file with its own picture; how(nodes, link, colour socket) -> colour socket lays the accent on by mask"""
    bpy.ops.object.select_all(action="DESELECT"); bpy.ops.import_scene.fbx(filepath=path); bpy.context.view_layer.update(); new = [o for o in bpy.context.selected_objects]; T_ = Matrix.Translation(at) @ Matrix.Rotation(turn, 4, "Z") @ Matrix.Rotation(tilt[0], 4, "X") @ Matrix.Rotation(tilt[1], 4, "Y") @ Matrix.Scale(size, 4); res = []
    m = bpy.data.materials.new("p"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(tex, check_existing=True); c = i.outputs[0]; c = how(t, c) if how else c; t.links.new(c, b.inputs["Base Color"]); b.inputs["Roughness"].default_value = rough; fog(m, b)
    for o in new:
        if o.type != "MESH": continue
        w = o.matrix_world.copy(); o.parent = None; [o.modifiers.remove(k) for k in list(o.modifiers)]; o.data = o.data.copy(); o.data.transform(w); o.matrix_world = T_; o.data.materials.clear(); o.data.materials.append(m); res.append(o); OBJ.append(o)
    for o in new:
        if o.type != "MESH": bpy.data.objects.remove(o)
    return res, T_
def paint(shape, col, a=.88, scale=7.):
    """old paint: only inside `shape` (a python expression of object x, y, z turned into nodes), chipped by noise, gone where the picture is snow"""
    def how(t, c):
        N, K = t.nodes.new, t.links.new; o = N("ShaderNodeTexCoord"); s = N("ShaderNodeSeparateXYZ"); K(o.outputs["Object"], s.inputs[0])
        def M(op, x, y=0., z=0.):
            n = N("ShaderNodeMath"); n.operation = op
            for k, v in enumerate((x, y, z)): K(v, n.inputs[k]) if hasattr(v, "node") else setattr(n.inputs[k], "default_value", v)
            return n.outputs[0]
        f = shape(M, *s.outputs[:3]); n = N("ShaderNodeTexNoise"); n.inputs["Scale"].default_value = scale; n.inputs["Detail"].default_value = 6; n.inputs["Roughness"].default_value = .7; K(o.outputs["Object"], n.inputs["Vector"])
        w = N("ShaderNodeMapRange"); w.inputs[1].default_value, w.inputs[2].default_value = .36, .43; K(n.outputs[0], w.inputs[0]); bw = N("ShaderNodeRGBToBW"); K(c, bw.inputs[0]); sn = N("ShaderNodeMapRange"); sn.inputs[1].default_value, sn.inputs[2].default_value, sn.inputs[3].default_value, sn.inputs[4].default_value = .22, .38, 1, 0; K(bw.outputs[0], sn.inputs[0])
        g = M("MULTIPLY", M("MULTIPLY", f, w.outputs[0]), M("MULTIPLY", sn.outputs[0], a)); sh = M("MULTIPLY_ADD", bw.outputs[0], 3.2, .55); v = N("ShaderNodeVectorMath"); v.operation = "SCALE"; v.inputs[0].default_value = LIN(col); K(sh, v.inputs["Scale"]); x = N("ShaderNodeMix"); x.data_type = "RGBA"; K(g, x.inputs[0]); K(c, x.inputs[6]); K(v.outputs[0], x.inputs[7]); return x.outputs[2]
    return how
rng = lambda M, v, a, b: M("MULTIPLY", M("GREATER_THAN", v, a), M("LESS_THAN", v, b))
def crate_mark(M, x, y, z):
    if Q == "A": return M("MAXIMUM", rng(M, y, -.17, .13), rng(M, y, .19, .23))                       # one band round it
    if Q == "B": return M("MULTIPLY", rng(M, z, .47, .68), M("GREATER_THAN", M("FRACT", M("MULTIPLY", M("ADD", M("ADD", x, y), z), 4.6)), .42))          # a barred strip under the lid
    return M("GREATER_THAN", x, -9)                                                                      # painted all over
CRT = AS+"/Props/Pickups/SupplyCrate/v02_closed/SupplyCrateA_v02"
def crate(at, turn, tilt=(0, 0), size=1.): return bring(CRT+".fbx", CRT+"_atlas_256.png", at, turn, tilt, size, paint(crate_mark, hu) if COL else None)
CF = AS+"/Props/CrashField/"
def glow(kind, at, col, w, h, power, up=True):
    """a soft light standing in the frost, always turned to the camera"""
    m = bpy.data.materials.new("glow"); m.use_nodes = True; t = m.node_tree; N, K = t.nodes.new, t.links.new; t.nodes.remove(t.nodes["Principled BSDF"]); uv = N("ShaderNodeTexCoord"); s = N("ShaderNodeSeparateXYZ"); K(uv.outputs["UV"], s.inputs[0])
    def M(op, *a):
        n = N("ShaderNodeMath"); n.operation = op
        for k, v in enumerate(a): K(v, n.inputs[k]) if hasattr(v, "node") else setattr(n.inputs[k], "default_value", v)
        return n.outputs[0]
    u = M("ABSOLUTE", M("MULTIPLY_ADD", s.outputs[0], 2., -1.)); v = s.outputs[1]
    if kind == "column": f = M("MULTIPLY", M("POWER", M("SUBTRACT", 1., u), 2.2), M("POWER", M("SUBTRACT", 1., v), 1.6))
    else: q = M("MULTIPLY_ADD", v, 2., -1.); r_ = M("SQRT", M("ADD", M("MULTIPLY", u, u), M("MULTIPLY", q, q))); f = M("POWER", M("MAXIMUM", M("SUBTRACT", 1., M("DIVIDE", M("ABSOLUTE", M("SUBTRACT", r_, .55)), .42)), 0.), 2.6) if kind == "ring" else M("POWER", M("MAXIMUM", M("SUBTRACT", 1., r_), 0.), 2.)
    e = N("ShaderNodeEmission"); e.inputs[0].default_value = (*LIN(col), 1); e.inputs[1].default_value = 1.; tr = N("ShaderNodeBsdfTransparent"); x = N("ShaderNodeMixShader"); K(M("MINIMUM", M("MULTIPLY", f, power), .95), x.inputs[0]); K(tr.outputs[0], x.inputs[1]); K(e.outputs[0], x.inputs[2]); K(x.outputs[0], t.nodes["Material Output"].inputs["Surface"]); m.surface_render_method = "BLENDED"
    z = 0 if up else -h/2; me = bpy.data.meshes.new("glow"); me.from_pydata([(-w/2, 0, z), (w/2, 0, z), (w/2, 0, z+h), (-w/2, 0, z+h)], [], [(0, 1, 2, 3)]); u_ = me.uv_layers.new(); [setattr(u_.data[k], "uv", c) for k, c in enumerate(((0, 0), (1, 0), (1, 1), (0, 1)))]; me.materials.append(m); o = bpy.data.objects.new("glow", me); sc.collection.objects.link(o); o.location = at; o.visible_shadow = False; OBJ.append(o); return o
def lamp(at, col, power, size=.1): l = bpy.data.lights.new("l", "POINT"); l.color = LIN(col); l.energy = power; l.shadow_soft_size = size; o = bpy.data.objects.new("l", l); o.location = at; sc.collection.objects.link(o); OBJ.append(o); return o
def face(o): d = cam.location-o.location; o.rotation_euler = (0, 0, math.atan2(d.y, d.x)+math.pi/2)
def loot(at, turn, night):
    """a bag with a dyed cloth tied over it, and the low light every drop has"""
    how = paint(lambda M, x, y, z: M("MAXIMUM", rng(M, x, -.17, .15), M("GREATER_THAN", z, 9)), lo, .95, 5.) if COL else None
    bring(CF+"v02_stage1/CF_KitBag.fbx", CF+"v04_dirt/tex/CF_KitBag_A.png", at, turn, how=how, rough=.95); at = Vector(at)
    if COL: bk = (at-cam.location)*Vector((1, 1, 0)); face(glow("column", at+bk.normalized()*.42+Vector((0, 0, .05)), lo, .8, 1.35, .8 if night else .75)); lamp(at+Vector((0, 0, .75)), lo, 9 if night else 14)
def blanket(top, turn, w=1.35, h=1.9):
    """a wool blanket dropped over a crate (cloth simulation), dyed where the direction says"""
    me = bpy.data.meshes.new("wool"); nx, ny = 34, 46; V_ = [((i/(nx-1)-.5)*w, (j/(ny-1)-.5)*h, 0) for j in range(ny) for i in range(nx)]; F = [(j*nx+i, j*nx+i+1, (j+1)*nx+i+1, (j+1)*nx+i) for j in range(ny-1) for i in range(nx-1)]; me.from_pydata(V_, [], F); u = me.uv_layers.new()
    for l in me.loops: c = me.vertices[l.vertex_index].co; u.data[l.index].uv = (c.x/w+.5, c.y/h+.5)
    m = bpy.data.materials.new("wool"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(AS+"/Props/MadeClothes/v01/tex/Wool.png"); mp = t.nodes.new("ShaderNodeMapping"); uv = t.nodes.new("ShaderNodeTexCoord"); t.links.new(uv.outputs["UV"], mp.inputs[0]); mp.inputs["Scale"].default_value = (.98, .24, 1); mp.inputs["Location"].default_value = (.01, .74, 0); t.links.new(mp.outputs[0], i.inputs[0]); c = i.outputs[0]
    if COL:
        s = t.nodes.new("ShaderNodeSeparateXYZ"); t.links.new(uv.outputs["UV"], s.inputs[0])
        def M(op, *a):
            n = t.nodes.new("ShaderNodeMath"); n.operation = op
            for k, v in enumerate(a): t.links.new(v, n.inputs[k]) if hasattr(v, "node") else setattr(n.inputs[k], "default_value", v)
            return n.outputs[0]
        v = s.outputs[1]; f = {"A": lambda: M("MAXIMUM", M("MAXIMUM", rng(M, v, .08, .20), rng(M, v, .80, .92)), M("MAXIMUM", rng(M, v, .23, .25), rng(M, v, .75, .77))), "B": lambda: rng(M, v, -1, 2), "C": lambda: M("MAXIMUM", M("LESS_THAN", v, .86), M("GREATER_THAN", v, .92))}[Q]()
        bw = t.nodes.new("ShaderNodeRGBToBW"); t.links.new(c, bw.inputs[0]); sc_ = t.nodes.new("ShaderNodeVectorMath"); sc_.operation = "SCALE"; sc_.inputs[0].default_value = LIN(hu); t.links.new(M("MULTIPLY_ADD", bw.outputs[0], 6., .35), sc_.inputs["Scale"]); x = t.nodes.new("ShaderNodeMix"); x.data_type = "RGBA"; t.links.new(M("MULTIPLY", f, .88), x.inputs[0]); t.links.new(c, x.inputs[6]); t.links.new(sc_.outputs[0], x.inputs[7]); c = x.outputs[2]
    t.links.new(c, b.inputs["Base Color"]); b.inputs["Roughness"].default_value = 1.; fog(m, b); me.materials.append(m); o = bpy.data.objects.new("wool", me); sc.collection.objects.link(o); o.location = top; o.rotation_euler = (0, 0, turn); [setattr(p, "use_smooth", True) for p in me.polygons]
    k = o.modifiers.new("c", "CLOTH"); k.settings.quality = 8; k.settings.mass = .5; k.settings.bending_stiffness = 1.5; k.collision_settings.distance_min = .012; k.collision_settings.use_self_collision = False; k.point_cache.frame_start = 1; k.point_cache.frame_end = 60
    for f in range(1, 61): sc.frame_set(f)
    dg = bpy.context.evaluated_depsgraph_get(); e = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data = e; g = o.modifiers.new("s", "SOLIDIFY"); g.thickness = .012; OBJ.append(o); return o
def hard(obs):
    for o in obs: q = o.modifiers.new("col", "COLLISION"); o.collision.thickness_outer = .012; o.collision.cloth_friction = 40
def slab(z, x, y): me = bpy.data.meshes.new("f"); me.from_pydata([(x-3, y-3, z), (x+3, y-3, z), (x+3, y+3, z), (x-3, y+3, z)], [], [(0, 1, 2, 3)]); o = bpy.data.objects.new("f", me); sc.collection.objects.link(o); hard([o]); o.hide_render = True; OBJ.append(o)
def machine(at, turn):
    R5 = AS+"/Creatures/Raider5/model_v01/"; bpy.ops.object.select_all(action="DESELECT"); obs, T_ = bring(R5+"Raider5_model_v01.fbx", R5+"Raider5_atlas_512.png", at, turn, rough=.42); im = obs[0].data.materials[0].node_tree.nodes['Image Texture'].image; px = np.array(im.pixels[:]).reshape(-1, 4); hot = px[:, 0]-px[:, 2] > .12; px[hot, :3] = px[hot, :3].mean(1, keepdims=True)*.35; im.pixels[:] = px.ravel().tolist()          # its own orange lights go out
    em = bpy.data.materials.new("lit"); em.use_nodes = True; b = em.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Emission Color"].default_value = (*LIN(ma), 1); b.inputs["Emission Strength"].default_value = 1.25
    for o in obs:
        if o.name.startswith("Eye"): o.data.materials.clear(); o.data.materials.append(em)
        if o.name.startswith("Ring") and "Mount" not in o.name: o.hide_render = True          # its saw ring lies flat; the thin halo below stands in for the faith ring
    c = T_ @ Vector((0, .30, 1.66)); bpy.ops.mesh.primitive_torus_add(major_radius=.58, minor_radius=.012, major_segments=40, minor_segments=6, location=c, rotation=(math.pi/2, 0, turn)); h = bpy.context.object; h.data.materials.append(em); OBJ.append(h)
    d = T_.to_3x3() @ Vector((0, 1, 0)); g = glow("ring", c+d*.02, ma, 2.1, 2.1, .30, up=False); g.rotation_euler = (0, 0, turn); lamp(c+d*.12, ma, 26, .5); lamp(T_ @ Vector((-.08, -.5, 1.5)), ma, 2.5, .05)
def white(t, c):
    """snow lies on what looks up"""
    N, K = t.nodes.new, t.links.new; g = N("ShaderNodeNewGeometry"); z = N("ShaderNodeSeparateXYZ"); K(g.outputs["Normal"], z.inputs[0]); o = N("ShaderNodeTexCoord"); n = N("ShaderNodeTexNoise"); n.inputs["Scale"].default_value = 5; n.inputs["Detail"].default_value = 6; K(o.outputs["Object"], n.inputs["Vector"]); a = N("ShaderNodeMath"); a.operation = "MULTIPLY_ADD"; a.inputs[1].default_value = .7; K(n.outputs[0], a.inputs[0]); K(z.outputs[2], a.inputs[2]); e = N("ShaderNodeMapRange"); e.inputs[1].default_value, e.inputs[2].default_value = .92, 1.04; K(a.outputs[0], e.inputs[0]); m = N("ShaderNodeMix"); m.data_type = "RGBA"; K(e.outputs[0], m.inputs[0]); K(c, m.inputs[6]); m.inputs[7].default_value = (.50, .53, .58, 1); return m.outputs[2]
def plain(t, c, k=2.6):
    """ordinary nature: the picture without its colour"""
    h = t.nodes.new("ShaderNodeHueSaturation"); h.inputs["Saturation"].default_value = .12; h.inputs["Value"].default_value = k; t.links.new(c, h.inputs["Color"]); return white(t, h.outputs[0])
def vein(t, c):
    """the ore itself: slanting seams of grains through the rock and thin threads off them, in the mineral's own colour, darker and lighter grain by grain. No light of its own"""
    c = plain(t, c); N, K = t.nodes.new, t.links.new; o = N("ShaderNodeTexCoord"); s = N("ShaderNodeSeparateXYZ"); K(o.outputs["Object"], s.inputs[0])
    def M(op, *a):
        n = N("ShaderNodeMath"); n.operation = op
        for k, v in enumerate(a): K(v, n.inputs[k]) if hasattr(v, "node") else setattr(n.inputs[k], "default_value", v)
        return n.outputs[0]
    def noise(q, d=5): n = N("ShaderNodeTexNoise"); n.inputs["Scale"].default_value = q; n.inputs["Detail"].default_value = d; K(o.outputs["Object"], n.inputs["Vector"]); return n.outputs[0]
    x, y, z = s.outputs[:3]; wob = M("MULTIPLY", M("SUBTRACT", noise(3.2), .5), .42); q = M("ADD", M("ADD", M("MULTIPLY_ADD", x, .8, z), M("MULTIPLY", y, .4)), wob); d = M("ABSOLUTE", M("SUBTRACT", M("FRACT", M("MULTIPLY_ADD", q, 2.9, .25)), .5)); grain = M("MULTIPLY", M("SUBTRACT", noise(26., 2), .5), .34); th = M("ADD", M("MULTIPLY_ADD", noise(2.3), .62, -.20), grain); seam = M("LESS_THAN", d, th); thr = M("LESS_THAN", M("ABSOLUTE", M("SUBTRACT", noise(3.4, 3), .5)), .007); f = M("MAXIMUM", seam, thr)
    v = N("ShaderNodeTexVoronoi"); v.inputs["Scale"].default_value = 42; K(o.outputs["Object"], v.inputs["Vector"]); w = N("ShaderNodeSeparateColor"); K(v.outputs["Color"], w.inputs[0]); sc_ = N("ShaderNodeVectorMath"); sc_.operation = "SCALE"; sc_.inputs[0].default_value = LIN(lo); K(M("MULTIPLY_ADD", w.outputs[0], 1.5, .22), sc_.inputs["Scale"]); m = N("ShaderNodeMix"); m.data_type = "RGBA"; K(M("MULTIPLY", f, .94), m.inputs[0]); K(c, m.inputs[6]); K(sc_.outputs[0], m.inputs[7]); return m.outputs[2]
PK = AS+"/Props/Pickups/"
def nature():
    """ordinary rock and dead trees in grey, and one rock with ore in it"""
    ra, rb, tr = (PK+p for p in ("OreRock/d0_256_A/OreRockA_d0", "OreRock/d0_256_B/OreRockB_d0", "DeadTree/d0_256/DeadTreeA_d0"))
    bring(rb+"_256.fbx", rb+"_atlas_256.png", (8.5, -5.0, -.30), .3, size=1.25, how=vein, rough=.6); bring(ra+"_256.fbx", ra+"_atlas_256.png", (9.55, -5.6, -.45), 1.1, size=.8, how=plain); bring(ra+"_256.fbx", ra+"_atlas_256.png", (7.35, -4.6, -.38), 2.6, size=.7, how=plain)
    for p, a, q in (((9.6, -2.6, -.1), .4, 1.2), ((8.1, -2.2, -.1), 2.2, .95)): bring(tr+"_256.fbx", tr+"_atlas_256.png", p, a, size=q, how=lambda t, c: plain(t, c, .8))
def dusk():
    air("night"); fl.energy = 0; bg.inputs[0].default_value = (.060, .072, .092, 1); bg2.inputs[0].default_value = (.085, .102, .128, 1); sl.energy = .05
    for k, e in FOG: k.inputs[1].default_value = -.016; e.inputs[0].default_value = (.085, .102, .128, 1)
if "day" in JOBS:
    i = put_nose(); f = (i["fire"][0]-i["cx"], i["fire"][1]); flames(*f); man(4.6, -5.0, -.6); look((8.6, -16.5, 2.2), (.4, 0, 1.9), 40); crate((-1.5, -5.6, -.05), .5, (.05, .03)); crate((-3.2, -5.1, -.10), -.35, (-.06, .10)); crate((-1.62, -5.5, .72), 1.2, size=.62); loot((1.6, -6.4, -.16), .5, False); nature(); air("day", f); shoot(f"{Q}_day"); look((7.6, -9.0, 1.5), (8.55, -5.0, .62), 26); shoot(f"{Q}_ore", 1600, 600)
if "night" in JOBS:
    i = put_nose(); f = (i["fire"][0]-i["cx"], i["fire"][1]); flames(*f); look((6.0, -1.5, 1.8), (1.2, .7, 1.45), 78); c, _ = crate((.35, 1.35, DECK), .25, size=.85); hard(c); slab(DECK, .3, 1.2); blanket((.42, 1.15, DECK+.85), .35); loot((2.2, -.75, DECK), .9, True); air("night", f); shoot(f"{Q}_night")
if "machine" in JOBS:
    clear(); snow(); bpy.context.view_layer.update(); machine((0, 0, .02), -.12); look((-1.7, -4.6, 1.30), (0, 0, 1.12), 40); dusk(); shoot(f"{Q}_machine")
