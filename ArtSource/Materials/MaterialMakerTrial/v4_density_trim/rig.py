# ART-MM-4: the shared Blender scene: the game's own wall sizes (GridWall.cs: arm 0.375 m thick and 0.875 m high on the top level, pole 0.5 x 0.5 x 1.0 m), the 1.79 m body, the game's 70 degree view at 1920 x 1080.
# Day is set so a steel wall comes out near 79 and the snow near 176 of 255, as in the coder's newest stills (MAT-WALL-2). Eevee + ray tracing.
import bpy, math, os
from mathutils import Vector as V
HERE = os.path.dirname(os.path.abspath(__file__)); TEX = HERE+"/tex"; sc = bpy.context.scene; MAN = HERE+"/../../../Characters/BaseMesh/v03/Mannequin_v03.obj"
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; t = w.node_tree; lp = t.nodes.new("ShaderNodeLightPath"); bg2 = t.nodes.new("ShaderNodeBackground"); mw = t.nodes.new("ShaderNodeMixShader")
t.links.new(lp.outputs["Is Camera Ray"], mw.inputs[0]); t.links.new(bg.outputs[0], mw.inputs[1]); t.links.new(bg2.outputs[0], mw.inputs[2]); t.links.new(mw.outputs[0], t.nodes["World Output"].inputs[0]); FOG = []; MATS = {}; OBJ = []
def lin(v): v /= 255; return ((v+.055)/1.055)**2.4 if v > .04 else v/12.92
def fog(m, b):
    t = m.node_tree; L = t.links.new; N = t.nodes.new; e = N("ShaderNodeEmission"); mx = N("ShaderNodeMixShader"); cd = N("ShaderNodeCameraData"); k = N("ShaderNodeMath"); k.operation = "MULTIPLY"; x = N("ShaderNodeMath"); x.operation = "EXPONENT"; o = N("ShaderNodeMath"); o.operation = "SUBTRACT"; o.inputs[0].default_value = 1
    L(cd.outputs["View Distance"], k.inputs[0]); L(k.outputs[0], x.inputs[0]); L(x.outputs[0], o.inputs[1]); L(o.outputs[0], mx.inputs[0]); L(b.outputs[0], mx.inputs[1]); L(e.outputs[0], mx.inputs[2]); L(mx.outputs[0], t.nodes["Material Output"].inputs["Surface"]); FOG.append((k, e)); return m
def flat(n, c):
    if n not in MATS: m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = .95; MATS[n] = fog(m, b)
    return MATS[n]
def mat(n, point=False, snow=0.):                                      # snow: white on faces that point up, its edge broken by the wall's own noise (the coder's rule)
    key = f"{n}{point}{snow}"
    if key in MATS: return MATS[key]
    m = bpy.data.materials.new(key); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; L = t.links.new; N = t.nodes.new
    def im(p, cs, uv):
        i = N("ShaderNodeTexImage"); i.image = bpy.data.images.load(p, check_existing=True); i.image.colorspace_settings.name = cs; i.interpolation = "Closest" if point and uv == "tile" else "Linear"; q = N("ShaderNodeUVMap"); q.uv_map = uv; L(q.outputs[0], i.inputs[0]); return i.outputs[0]
    s = N("ShaderNodeSeparateColor"); L(im(HERE+"/../v2_frontier/128/IndustrialWall_macro.png", "Non-Color", "macro"), s.inputs[0]); r = N("ShaderNodeMapRange"); r.inputs[3].default_value, r.inputs[4].default_value = .78, 1.22; L(s.outputs[0], r.inputs[0])
    x = N("ShaderNodeVectorMath"); x.operation = "SCALE"; L(im(f"{TEX}/{n}_colour.png", "sRGB", "tile"), x.inputs[0]); L(r.outputs[0], x.inputs["Scale"]); col, met, rou = x.outputs[0], im(f"{TEX}/{n}_metal.png", "Non-Color", "tile"), im(f"{TEX}/{n}_rough.png", "Non-Color", "tile")
    q = N("ShaderNodeNormalMap"); q.uv_map = "tile"; L(im(f"{TEX}/{n}_normal.png", "Non-Color", "tile"), q.inputs["Color"]); L(q.outputs[0], b.inputs["Normal"])
    if snow:
        g = N("ShaderNodeNewGeometry"); z = N("ShaderNodeSeparateXYZ"); L(g.outputs["True Normal"], z.inputs[0]); up = N("ShaderNodeMapRange"); up.inputs[1].default_value, up.inputs[2].default_value = .55, .75; L(z.outputs[2], up.inputs[0])
        a = N("ShaderNodeMath"); a.operation = "MULTIPLY_ADD"; L(up.outputs[0], a.inputs[0]); a.inputs[1].default_value = .55; L(im(f"{TEX}/{n}_snowtop.png", "Non-Color", "tile"), a.inputs[2]); e = N("ShaderNodeMapRange"); e.inputs[1].default_value, e.inputs[2].default_value = 1.03-.12*snow, 1.09-.12*snow; L(a.outputs[0], e.inputs[0]); f = e.outputs[0]
        def mx(typ, a_, c): k = N("ShaderNodeMix"); k.data_type = typ; i = {"RGBA": (6, 7, 2), "FLOAT": (2, 3, 0)}[typ]; L(f, k.inputs[0]); L(a_, k.inputs[i[0]]); k.inputs[i[1]].default_value = c; return k.outputs[i[2]]
        col, met, rou = mx("RGBA", col, (.62, .66, .72, 1)), mx("FLOAT", met, 0.), mx("FLOAT", rou, .95)
    L(col, b.inputs["Base Color"]); L(met, b.inputs["Metallic"]); L(rou, b.inputs["Roughness"]); MATS[key] = fog(m, b); return m
def mesh(vs, F, uvs, ms, mi=None, smooth=False, name="o"):
    me = bpy.data.meshes.new(name); me.from_pydata(vs, [], F); a, b = me.uv_layers.new(name="tile"), me.uv_layers.new(name="macro")
    for p, us in zip(me.polygons, uvs):
        for l, u in zip(p.loop_indices, us): c = me.vertices[me.loops[l].vertex_index].co; a.data[l].uv = u; b.data[l].uv = ((c.x+c.y*.7+3.3)/7.3, c.z/7.3)
    [me.materials.append(m) for m in ms]
    for i, p in enumerate(me.polygons): p.material_index = mi[i] if mi else 0; p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); OBJ.append(o); return o
def box(x0, x1, y0, y1, z0, z1, m, U):                                 # U(metres along the face from its left, metres up, side 0-3 or 4 = top, face length) -> uv
    P = [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]; vs = [(*p, z0) for p in P]+[(*p, z1) for p in P]; F, uv = [], []; ln = [x1-x0, y1-y0]*2
    for i in range(4): j = (i+1) % 4; L = ln[i]; F.append((i, j, j+4, i+4)); uv.append([U(a, z, i, L) for a, z in ((0, z0), (L, z0), (L, z1), (0, z1))])
    F.append((4, 5, 6, 7)); uv.append([U(a, b, 4, x1-x0) for a, b in ((0, 0), (x1-x0, 0), (x1-x0, y1-y0), (0, y1-y0))]); return mesh(vs, F, uv, [m])
def body(x, y, turn=0):
    bpy.ops.wm.obj_import(filepath=MAN, forward_axis="NEGATIVE_Z", up_axis="Y"); o = bpy.context.selected_objects[0]; me = o.data; me.transform(o.matrix_world); o.matrix_world.identity(); k = 1.79/max(v.co.z for v in me.vertices)
    for v in me.vertices:                                              # arms down from the T pose
        v.co *= k; s = 1 if v.co.x > 0 else -1; a = abs(v.co.x)
        if a > .17 and v.co.z > 1.2: f = min(1, (a-.17)/.06); g = math.radians(74)*f; dx, dz = a-.18, v.co.z-1.42; v.co.x = s*(.18+dx*math.cos(g)+dz*math.sin(g)); v.co.z = 1.42-dx*math.sin(g)+dz*math.cos(g)
    [me.attributes.remove(me.attributes[n]) for n in ("sharp_edge", "sharp_face", "custom_normal") if n in me.attributes]
    me.materials.clear(); me.materials.append(flat("body", (lin(118),)*3)); o.location = (x, y, 0); o.rotation_euler = (0, 0, turn)
    for p in me.polygons: p.use_smooth = True; p.material_index = 0
    OBJ.append(o); return o
bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.mesh.primitive_plane_add(size=600); bpy.context.object.data.materials.append(flat("snow", (.74, .75, .77)))
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = "VERTICAL"
def look(a, b, fv=70): cam.location = a; cam.rotation_euler = (V(b)-V(a)).to_track_quat("-Z", "Y").to_euler(); cam.data.angle_y = math.radians(fv)
fl = bpy.data.lights.new("fire", "POINT"); fire = bpy.data.objects.new("fire", fl); sc.collection.objects.link(fire); fl.color = (1, .36, .09); fl.shadow_soft_size = .22
sl = bpy.data.lights.new("sun", "SUN"); sun = bpy.data.objects.new("sun", sl); sc.collection.objects.link(sun); sl.angle = .6; sun.rotation_euler = (math.radians(38), 0, math.radians(-50))
def light(n, power=230):
    c, seen, e, s, d = {"night": ((.010, .015, .021), (.012, .019, .026), 1, .02, .004), "day": ((.315, .32, .33), (.40, .41, .43), 0, .20, .006)}[n]; bg.inputs[0].default_value = (*c, 1); bg2.inputs[0].default_value = (*seen, 1); fl.energy = e*power; sl.energy = s
    q = MATS["snow"].node_tree.nodes["Principled BSDF"]; q.inputs["Emission Color"].default_value = (.98, .99, 1, 1); q.inputs["Emission Strength"].default_value = .20 if n == "day" else 0
    for k, em in FOG: k.inputs[1].default_value = -d; em.inputs[0].default_value = (*seen, 1); em.inputs[1].default_value = 1
def clear(): [bpy.data.objects.remove(o) for o in OBJ]; OBJ.clear()
def shoot(p, crop=None):                                               # crop in pixels of the 1920 x 1080 frame: x0, y0, x1, y1 from the top left
    r = sc.render; r.use_border = r.use_crop_to_border = bool(crop)
    if crop: r.border_min_x, r.border_max_x = crop[0]/1920, crop[2]/1920; r.border_min_y, r.border_max_y = 1-crop[3]/1080, 1-crop[1]/1080
    r.filepath = p; bpy.ops.render.render(write_still=True)
def oldwall(kind, tag, x0, n, lv, point=False, snow=0.):               # today's wall: n cells in a row from the post at x0 to the post at x0 + n, lv levels; arms stop at 0.875 on the top level
    top = lv-.125; W = dict(Steel=("Plate", "Post"), Wood=("WoodStick", "WoodBark"), Stone=("StoneBlock", "StoneColumn"))[kind]; m, p = (mat(q+tag, point, snow) for q in W)
    if kind == "Wood":
        for l in range(lv): box(x0, x0+n, -.1875, .1875, l, min(l+1, top), m, lambda a, z, i, L, l=l: (a/1.3333+l*.375+i*.25, z/1.6+l*.31))
        U = lambda a, z, i, L: ((a+i*.5)/1.6, z/1.6)
    else:
        box(x0, x0+n, -.1875, .1875, 0, top, m, lambda a, z, i, L: (a/1.6+i*.3, z/1.6))
        U = (lambda a, z, i, L: ((.2667+.5333*(i % 3)+a-L/2)/1.6, z/1.6)) if kind == "Steel" else (lambda a, z, i, L: ((.4+.8*(i % 2)+a-L/2)/1.6, z/1.6))
    for x in (x0, x0+n): box(x-.25, x+.25, -.25, .25, 0, lv, p, U)
