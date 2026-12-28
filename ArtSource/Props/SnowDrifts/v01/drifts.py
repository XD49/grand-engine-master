# ART-DRIFT-1: wind drifts that bank against wreck steel, for the game's own snow shader, and one thin dirty piece for snow blown into a hull.
#   python inside_tex.py ; blender -b --factory-startup -P drifts.py       writes SnowDrifts_v01.fbx, SnowInside_v01.fbx, SnowDrifts_v01.blend, stats.json here
# Every piece: x along the wall, y = 0 is the flat back (the wall), the snow lies on -y, z = 0 is the ground, origin in the middle of the back at the ground.
# Section: a long gentle windward side up to a sharp crest, a short steep lee side down to the wall, a flat back. No noise on purpose: wind snow is smooth.
# The crest and the back's top edge are SPLIT (two corners in one place), so they stay sharp when Unity makes the normals again.
# uv 0 = (1, 1): full fresh snow. uv 1 x = bend: 0.26 or more keeps the shader's bare rock off steep snow (see keep_snow.py of ART-BANK-1).
import bpy, math, os, json, sys; H = os.path.dirname(os.path.abspath(__file__)); D = bpy.data; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
SINK, HJ, ST = .15, .8, .16                                            # under the ground at every free edge; height where two pieces meet; straight bit at a joint, so both sides get the same normals
sm = lambda t: (lambda t: t*t*(3-2*t))(min(1, max(0, t)))
def section(x, h, k, sway, g, wide):                                            # k = 1 whole section, 0 = all under the ground
    deep, c = (.3+2.0*wide)*g, (.07+.30*h)*(1+sway); r = []
    for t in (0, .27, .53, .78, 1): z = h*(.85*t**1.12+.15*sm(t)); r.append((x, -deep+(deep-c)*t, -SINK if t == 0 else z-SINK*(1-k)))
    crest = r[-1]; back = (x, 0, .6*h-SINK*(1-k)); return r+[crest, back, back, (x, 0, -SINK)]   # 0-4 windward, 5-6 lee, 7-8 back
def piece(name, L, peak, left, right, n):
    """left / right: True = a joint at full section HJ, False = the end sinks into the ground"""
    xs = [i/n for i in range(n+1)]; cols = []
    if left: xs = [0]+[ST/L+(1-ST/L)*x for x in xs]
    if right: xs = [x*(1-ST/L) for x in xs]+[1]
    for u in xs:
        joint = (left and u*L <= ST+1e-6) or (right and (1-u)*L <= ST+1e-6); g = 1.
        if left and right: a = sm((u*L-ST)/(.44*L-ST)) if u < .5 else sm(((1-u)*L-ST)/(.44*L-ST)); h, k = HJ+(peak-HJ)*a, 1     # one long drift, only slowly higher or lower
        else:                                                          # a free end: up over the first part, a long nearly level crest, a longer tail down the wind
            tail = lambda v: (1-v)**1.4*(1+1.4*v)                      # level at the crest, then thinner and thinner until it lies in the ground
            if left: v = (u*L-ST)/(L-ST); a = tail(min(1, max(0, v)))
            elif right: v = ((1-u)*L-ST)/(L-ST); a = tail(min(1, max(0, v)))
            else: a = sm(u/.30) if u < .30 else tail((u-.30)/.70)
            h, k = peak*a, sm(a/.2); g = .16+.84*(math.sin(math.pi/2*u/.30) if u < .30 and not (left or right) else math.cos(math.pi/2*(min(1, max(0, v)) if left or right else (u-.30)/.70))**.85)   # a round toe line
            if (left or right) and joint: g = 1.
        cols.append(section((u-.5)*L, h, k, 0 if joint else .22*math.sin(2*math.pi*u)*sm(4*u)*sm(4-4*u), g, h if left and right else peak))
    m = 9; vs = [p for c in cols for p in c]; F = []; N = len(cols)-1
    for i in range(N):
        for j in (0, 1, 2, 3, 5, 7):
            a, b, c, d = i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1; F += [(a, b, c), (a, c, d)] if i < N/2 else [(a, b, d), (b, c, d)]  # the cuts are mirrored, so a joint is the same from both sides
    F = [f for f in F if len({tuple(round(q, 5) for q in vs[i]) for i in f}) == 3 and not all(vs[i][2] <= -SINK+1e-6 for i in f)]
    used = sorted({i for f in F for i in f}); re = {i: q for q, i in enumerate(used)}; row = [i % m for i in used]; me = D.meshes.new(name); me.from_pydata([vs[i] for i in used], [], [tuple(re[i] for i in f) for f in F]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons))
    a, c = me.uv_layers.new(name="cover"), me.uv_layers.new(name="bend")
    for l in me.loops: j = row[l.vertex_index]; a.data[l.index].uv = (1, 1); c.data[l.index].uv = ((0 if j == 0 else -.26 if j < 4 else -.4) if j < 5 else .26, 0)
    k = set()                                                          # near a steep free end the mark goes down to the ground line, or the shader could paint rock there
    for p in me.polygons:
        if row[p.vertices[0]] < 5 and max(row[i] for i in p.vertices) < 5 and p.normal.z < math.cos(math.radians(25)): k |= {i for i in p.vertices if row[i] == 0}
    for l in me.loops:
        if l.vertex_index in k: c.data[l.index].uv = (-.26, 0)
    me.materials.append(SNOW); o = D.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
SNOW = D.materials.new("GroundSnow"); SNOW.use_nodes = True; SNOW.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.74, .75, .77, 1)
P = [piece("DRIFT_S", 2.0, .6, False, False, 7), piece("DRIFT_M", 3.4, .85, False, False, 10), piece("DRIFT_L", 5.4, 1.15, False, False, 13),
     piece("DRIFT_S_Join", 1.5, .72, True, True, 4), piece("DRIFT_M_Join", 3.0, 1.05, True, True, 6), piece("DRIFT_L_Join", 5.0, 1.4, True, True, 8),
     piece("DRIFT_End_Left", 2.2, HJ, False, True, 6), piece("DRIFT_End_Right", 2.2, HJ, True, False, 6)]
# snow blown in through a hole at (0, 0): a thin tongue on the floor, 3.6 m into the hull (-y), 22 cm at most, its ragged edge cut by the picture
def inside():
    A, R = [-1, -.62, -.25, .12, .5, 1], [0, .1, .24, .45, .72, 1]; vs, uv = [], []
    for r in R:
        for a in A:
            y = -3.6*r; w = .42+.5*sm(r*2.2); x = a*w+.5*(r**1.5)-.12; z = .22*(1-abs(a-.12)/1.12)**1.0*(1-r)**1.7*(.75+.25*sm(r*9)); vs.append((x, y, .015+max(0, z))); uv.append((-y/4, (x+1)/2))
    n = len(A); F = []
    for i in range(len(R)-1):
        for j in range(n-1): a, b, c, d = i*n+j, (i+1)*n+j, (i+1)*n+j+1, i*n+j+1; F += [(a, b, c), (a, c, d)] if j > 2 else [(a, b, d), (b, c, d)]
    me = D.meshes.new("SNOW_Inside"); me.from_pydata(vs, [], F); me.polygons.foreach_set("use_smooth", [True]*len(F)); u = me.uv_layers.new(name="UVMap")
    for l in me.loops: u.data[l.index].uv = uv[l.vertex_index]
    m = D.materials.new("SnowInside"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; i = t.nodes.new("ShaderNodeTexImage"); i.image = D.images.load(H+"/SnowInside_256.png"); g = t.nodes.new("ShaderNodeMath"); g.operation = "GREATER_THAN"; g.inputs[1].default_value = .5
    t.links.new(i.outputs[0], b.inputs["Base Color"]); t.links.new(i.outputs[1], g.inputs[0]); t.links.new(g.outputs[0], b.inputs["Alpha"]); b.inputs["Roughness"].default_value = .95; me.materials.append(m); o = D.objects.new("SNOW_Inside", me); bpy.context.scene.collection.objects.link(o); return o
I = inside()
for o in P+[I]:                                                        # every face looks away from the snow
    if sum(p.normal.z*p.area for p in o.data.polygons) < 0: o.data.flip_normals()
def export(objs, f):
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in objs]; bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=H+"/"+f, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False, path_mode="STRIP")
export(P, "SnowDrifts_v01.fbx"); export([I], "SnowInside_v01.fbx"); bpy.ops.file.make_paths_relative() if D.filepath else None
json.dump({o.name: dict(tris=len(o.data.polygons), corners=len(o.data.vertices), long=round(o.dimensions.x, 2), deep=round(o.dimensions.y, 2), high=round(max(v.co.z for v in o.data.vertices), 2)) for o in P+[I]}, open(H+"/stats.json", "w"), indent=1)
bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=H+"/SnowDrifts_v01.blend"); bpy.ops.file.make_paths_relative(); bpy.ops.wm.save_mainfile(); print(open(H+"/stats.json").read())
