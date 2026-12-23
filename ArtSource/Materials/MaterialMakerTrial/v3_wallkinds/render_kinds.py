# Wood, stone and steel walls with a column each, beside a 1.8 m figure, three lights (Eevee + ray tracing). The 128 px pictures are laid on in metres, as the game should do it.
# blender -b --factory-startup -P render_kinds.py -- <out folder> [Wood_Dry Wood_Frosted Stone_Dry Stone_Frosted Steel_Dry Tiers_Dry Tiers_Frosted ...]
import bpy, math, sys, os
from mathutils import Vector as V
HERE = os.path.dirname(os.path.abspath(__file__)); A, B = HERE+"/128", HERE+"/../v2_frontier/128"; O, *TAGS = sys.argv[sys.argv.index("--")+1:]; sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64; sc.view_settings.view_transform = "Standard"; sc.render.resolution_x, sc.render.resolution_y = 1280, 720
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; FOG = []
def fog(m, b):                                                         # distance fog in every material, so far things fade the same way
    t = m.node_tree; L = t.links.new; N = t.nodes.new; e = N("ShaderNodeEmission"); mx = N("ShaderNodeMixShader"); cd = N("ShaderNodeCameraData"); k = N("ShaderNodeMath"); k.operation = "MULTIPLY"; x = N("ShaderNodeMath"); x.operation = "EXPONENT"; o = N("ShaderNodeMath"); o.operation = "SUBTRACT"; o.inputs[0].default_value = 1
    L(cd.outputs["View Distance"], k.inputs[0]); L(k.outputs[0], x.inputs[0]); L(x.outputs[0], o.inputs[1]); L(o.outputs[0], mx.inputs[0]); L(b.outputs[0], mx.inputs[1]); L(e.outputs[0], mx.inputs[2]); L(mx.outputs[0], t.nodes["Material Output"].inputs["Surface"]); FOG.append((k, e)); return m
MATS = {}
def flat(n, c):
    if n not in MATS: m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = .95; MATS[n] = fog(m, b)
    return MATS[n]
def mat(d, n):
    if n in MATS: return MATS[n]
    m = bpy.data.materials.new(n); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; L = t.links.new
    def im(p, cs, uv):
        i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(p, check_existing=True); i.image.colorspace_settings.name = cs; q = t.nodes.new("ShaderNodeUVMap"); q.uv_map = uv; L(q.outputs[0], i.inputs[0]); return i.outputs[0]
    s = t.nodes.new("ShaderNodeSeparateColor"); L(im(B+"/IndustrialWall_macro.png", "Non-Color", "macro"), s.inputs[0]); r = t.nodes.new("ShaderNodeMapRange"); r.inputs[3].default_value, r.inputs[4].default_value = (.78, 1.22); L(s.outputs[0], r.inputs[0])
    x = t.nodes.new("ShaderNodeVectorMath"); x.operation = "SCALE"; L(im(f"{d}/{n}_colour.png", "sRGB", "tile"), x.inputs[0]); L(r.outputs[0], x.inputs["Scale"]); L(x.outputs[0], b.inputs["Base Color"])
    L(im(f"{d}/{n}_metal.png", "Non-Color", "tile"), b.inputs["Metallic"]); L(im(f"{d}/{n}_rough.png", "Non-Color", "tile"), b.inputs["Roughness"]); q = t.nodes.new("ShaderNodeNormalMap"); q.uv_map = "tile"; L(im(f"{d}/{n}_normal.png", "Non-Color", "tile"), q.inputs["Color"]); L(q.outputs[0], b.inputs["Normal"]); MATS[n] = fog(m, b); return m
OBJ = []
def mesh(vs, faces, uvs, ms, mi=None, smooth=False):                   # faces with a uv per corner
    me = bpy.data.meshes.new("m"); me.from_pydata(vs, [], faces); a, b = me.uv_layers.new(name="tile"), me.uv_layers.new(name="macro"); k = 0
    for p, us in zip(me.polygons, uvs):
        for l, u in zip(p.loop_indices, us): c = me.vertices[me.loops[l].vertex_index].co; a.data[l].uv = u; b.data[l].uv = ((c.x+c.y*.7+3.3)/7.3, c.z/7.3)
    [me.materials.append(m) for m in ms]
    for i, p in enumerate(me.polygons): p.material_index = mi[i] if mi else 0; p.use_smooth = smooth and len(p.vertices) == 4
    o = bpy.data.objects.new("o", me); sc.collection.objects.link(o); OBJ.append(o); return o
def box(x0, x1, y0, y1, z0, z1, m, top, U, TU=lambda x, y: (x, y)):                            # U(metres along, metres up, side) -> uv
    P = [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]; vs = [(*p, z0) for p in P]+[(*p, z1) for p in P]; F, uv = [], []; run = [0, x1-x0, y1-y0, x1-x0, y1-y0]
    for i in range(4):
        j = (i+1) % 4; F.append((i, j, j+4, i+4)); L = run[i+1]; s = x0 if i == 0 else i*.37; uv.append([U(s, z0, i, L, 0), U(s+L, z0, i, L, 1), U(s+L, z1, i, L, 1), U(s, z1, i, L, 0)])
    F.append((4, 5, 6, 7)); uv.append([TU(*q) for q in P]); mesh(vs, F, uv, [m, top], [0, 0, 0, 0, 1])
def log(a, b, r, bark, end, cell, sides=10):                           # bark wraps once round (0.25 m radius = 1.57 m round = one tile), a cut ring disc on each end
    a, b = V(a), V(b); ax = (b-a).normalized(); s = ax.orthogonal().normalized(); t = ax.cross(s); ln = (b-a).length; vs = [tuple(e+(s*math.cos(g)+t*math.sin(g))*r) for e in (a, b) for g in [i*2*math.pi/sides for i in range(sides)]]; F, uv = [], []; rep = max(.5, round(r/.25*2)/2)
    for i in range(sides): j = (i+1) % sides; F.append((i, j, j+sides, i+sides)); u0, u1 = i/sides*rep, (i+1)/sides*rep; uv.append([(u0, 0), (u1, 0), (u1, ln/1.6), (u0, ln/1.6)])
    for e in (0, 1): c = cell+e; cx, cy = ((c % 3)+.5)/3, ((c//3 % 3)+.5)/3; R = .238/1.6; ix = list(range(sides)); ix = ix if e else ix[::-1]; F.append([i+e*sides for i in ix]); uv.append([(cx+R*math.cos(i*2*math.pi/sides), cy+R*math.sin(i*2*math.pi/sides)) for i in ix])
    mesh(vs, F, uv, [bark, end], [0]*sides+[1, 1], True)
def stick(a, b, wd, m, bark, k):                                       # split lengthwise: a wedge, two fresh faces and one bark face
    a, b = V(a), V(b); ax = (b-a).normalized(); s = ax.cross(V((0, 0, 1))).normalized(); up = s.cross(ax); T = [(-.5, 0), (.5, 0), (.05, .75)]; vs = [tuple(e+(s*x+up*y)*wd) for e in (a, b) for x, y in T]; ln = (b-a).length/1.6; u = lambda i: ((k+i) % 8)/8
    F = [(1, 2, 5, 4), (2, 0, 3, 5), (0, 1, 4, 3), (0, 2, 1), (3, 4, 5)]; uv = [[(u(q)+.012, 0), (u(q)+.113, 0), (u(q)+.113, ln), (u(q)+.012, ln)] for q in range(3)]+[[(u(0)+.02, .1), (u(0)+.06, .2), (u(0)+.1, .1)]]*2; mesh(vs, F, uv, [m, bark], [0, 0, 1, 0, 0])
snow = flat("snow", (.62, .66, .72)); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.mesh.primitive_plane_add(size=300); bpy.context.object.data.materials.append(snow)
def body(x, y):
    g = flat("body", (.25, .25, .25))
    for px, z, r, h in ((0, 1.66, .10, .27), (0, 1.22, .19, .62), (-.10, .46, .085, .92), (.10, .46, .085, .92), (-.26, 1.12, .06, .66), (.26, 1.12, .06, .66)):
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, location=(x+px, y, z)); o = bpy.context.object; o.scale = (r, r, h/2); o.data.materials.append(g); [setattr(p, "use_smooth", True) for p in o.data.polygons]; OBJ.append(o)
def kit(kind, st, x, wide):                                            # wall from x to x + wide, 2 m high, column at its right end
    fr = st == "Frosted"; e = x+wide
    if kind == "Wood":
        m, bk, en = (mat(A, f"Wood{n}_{st}") for n in ("Stick", "Bark", "End"))
        for lv in (0, 1): box(x, e, 0, .375, lv, lv+1, m, snow if fr else m, lambda a, z, i, L, r, lv=lv: (a/1.3333+lv*.375+i*.25, z/1.6+lv*.31))
        log((e+.25, .1875, 0), (e+.25, .1875, 2.1), .25, bk, en, 3); log((x+1.0, -1.75, .2), (x+.75, -.55, .2), .2, bk, en, 0)
        for k, (dx, dy, dz) in enumerate(((0, 0, 0), (.19, .02, 0), (.38, -.01, 0), (.10, .0, .125), (.29, .02, .125))): stick((x+1.45+dx, -1.6+dy, dz), (x+1.5+dx, -.62+dy, dz), .17, m, bk, k*2)
    elif kind == "Stone":
        m, c = mat(A, f"StoneBlock_{st}"), mat(A, f"StoneColumn_{st}"); box(x, e, -.0625, .4375, 0, 2, m, snow if fr else m, lambda a, z, i, L, r: (a/1.6+i*.3, z/1.6)); box(e, e+.65, -.1375, .5125, 0, 2.2, c, snow if fr else c, lambda a, z, i, L, r: ((.4+.8*(i % 2)+(r-.5)*L)/1.6, z/1.6))
        one = lambda a, z, i, L, r: ((.4+(r-.5)*min(L, .7))/1.6, .02+(z % .45)/1.6*.9); box(x+.55, x+1.15, -1.45, -1.05, 0, .38, c, c, one, lambda a, b: (.75+(a-x-1.15)*.6, .125+(b+1.2)*.5)); box(x+1.3, x+1.75, -1.3, -.95, 0, .3, c, c, one, lambda a, b: (.75+(a-x-1.15)*.6, .125+(b+1.2)*.5))
        rock = flat("terrain rock", tuple(((v+.055)/1.055)**2.4 for v in (.40, .39, .38))); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=1, location=(x-1.0, .5, .3)); o = bpy.context.object; o.scale = (.95, .7, 1.15); o.data.materials.append(rock); OBJ.append(o)
        for v in o.data.vertices: h = math.sin(v.co.x*7+v.co.y*13+v.co.z*5)*43758.5; v.co *= .82+.32*(h-math.floor(h))
    else:
        m, p = mat(B, f"IndustrialPlate_{st}"), mat(B, f"IndustrialPost_{st}"); box(x, e, 0, .375, 0, 2, m, snow if fr else m, lambda a, z, i, L, r: (a/1.6, z/1.6)); box(e, e+.5, -.0625, .4375, 0, 2.1, p, snow if fr else p, lambda a, z, i, L, r: ((.2667+.5333*(i % 3)+(r-.5)*L)/1.6, z/1.6))
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = "VERTICAL"
def look(a, b, fv): cam.location = a; cam.rotation_euler = (V(b)-V(a)).to_track_quat("-Z", "Y").to_euler(); cam.data.angle_y = math.radians(fv)
fl = bpy.data.lights.new("fire", "POINT"); fire = bpy.data.objects.new("fire", fl); sc.collection.objects.link(fire); fl.color = (1, .36, .09); fl.shadow_soft_size = .22; sl = bpy.data.lights.new("sun", "SUN"); sun = bpy.data.objects.new("sun", sl); sc.collection.objects.link(sun); sl.angle = 1.; sl.color = (.9, .95, 1); sun.rotation_euler = (math.radians(40), 0, math.radians(-60))
def light(n, tiers):
    c, e, s, d, back = {"night": ((.012, .017, .024), 1, .03, .004, .12), "day": ((.43, .47, .54), 0, .5, .008, 1), "fog": ((.36, .40, .46), 0, .1, .075, 1)}[n]; bg.inputs[0].default_value = (*c, 1); fl.energy = e*(520 if tiers else 170); sl.energy = s
    for k, em in FOG: k.inputs[1].default_value = -d; em.inputs[0].default_value = (*c, 1); em.inputs[1].default_value = 1
for tag in TAGS:
    kind, st = tag.split("_"); [bpy.data.objects.remove(o) for o in OBJ]; OBJ.clear(); T = kind == "Tiers"
    if T: [kit(k, st, x, 2.4) for k, x in (("Wood", -5.05), ("Stone", -1.5), ("Steel", 2.15))]; bpy.data.objects.remove(OBJ.pop(next(i for i, o in enumerate(OBJ) if o.data.materials[0].name == "terrain rock"))); body(-1.82, -.5); body(1.86, -.5); fire.location = (.1, -3.4, .7); views = {"": ((0, -9.6, 1.75), (0, 0, .85), 36)}
    else: kit(kind, st, -2.4, 3.6); body(-2.0 if kind != "Stone" else -1.6, -.6); fire.location = (2.6, -1.5, .55); views = {"": ((.2, -4.1, 1.7), (-.1, 0, .92), 50), "_close": ((1.0, -1.75, 1.55), (1.15, 0, 1.15), 55)}
    for lt in ("night", "day", "fog"):
        light(lt, T)
        for v, a in views.items():
            if v and lt == "fog": continue
            look(*a); sc.render.resolution_y = 560 if T else 720; cam.data.angle_y *= 560/720 if T else 1; sc.render.filepath = f"{O}/{tag}{v}_{lt}.png"; bpy.ops.render.render(write_still=True)
