# Stage-0 GAME MODEL of the bar ingot (iron + copper), stacked in rows and layers on the P2 bar shelf.
# One mesh: 0.35 (x, width) x 0.30 (z, height) x 0.70 (y, length) m. Flat top and bottom so it stacks; sides have a slight draft
# (top 0.03 m in on every side) and a small chamfer round the top so the iso camera reads the top face as a separate light plane.
# 12 verts, 20 tris, flat shading, box UVs. Pivot = bottom centre (layer n sits at height n * 0.30).
# Format = the Gasket / lever box: 1 m, Y up, forward -Z / up Y, FBX_SCALE_ALL. Colours: sRGB hex in Base Color.
# Exports ArtSource/Props/Bar/PH_BarIron_s0_<ver>.fbx and PH_BarCopper_s0_<ver>.fbx (same mesh, own material); never overwrites.
# Preview: Eevee + ray tracing (house rule), a small mixed stack from an iso view.
# Run: blender -b --factory-startup --python tools/blender/make_bar_s0.py [-- --ver v01]
import bpy, os, sys, math
from mathutils import Vector

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(k, d): return argv[argv.index(k) + 1] if k in argv else d
VER = arg("--ver", "v01")
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "Props", "Bar"); RD = os.path.join(OUT, "renders"); os.makedirs(RD, exist_ok=True)

W, H, L = 0.35, 0.30, 0.70            # width, height, length
DRAFT, CH = 0.03, 0.02                # side draft (inset at the top) and the top chamfer
VARIANTS = {"Iron": ("#B4B9C2", 0.55, 0.45), "Copper": ("#D9773A", 0.55, 0.40)}   # base colour, metallic (< 1, PS2 rule), roughness

def srgb(h): return [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)] + [1]
def mat(name, hexc, metal, rough):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = srgb(hexc); b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    m.diffuse_color = srgb(hexc); return m

def bar_mesh(name):
    hw, hl = W / 2, L / 2
    def ring(z, d): return [(-hw + d, -hl + d, z), (hw - d, -hl + d, z), (hw - d, hl - d, z), (-hw + d, hl - d, z)]
    v = ring(0.0, 0.0) + ring(H - CH, DRAFT) + ring(H, DRAFT + CH)   # bottom, top of the drafted side, top face
    f = [(3, 2, 1, 0), (8, 9, 10, 11)]                                   # bottom (down), top (up)
    for a, b in ((0, 4), (4, 8)):                                         # the 4 sides, then the 4 chamfers
        for i in range(4):
            j = (i + 1) % 4; f.append((a + i, a + j, b + j, b + i))
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); me.update()
    uv = me.uv_layers.new(name="UVMap")                                   # box UVs: each face projected on its main axis, 1 UV = 1 m
    for p in me.polygons:
        n = p.normal; ax = max(range(3), key=lambda k: abs(n[k])); u_, v_ = [k for k in range(3) if k != ax]
        for li in p.loop_indices:
            co = me.vertices[me.loops[li].vertex_index].co; uv.data[li].uv = (co[u_] + 0.5, co[v_] + 0.5)
    for p in me.polygons: p.use_smooth = False
    return me

def build():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    me = bar_mesh("Bar"); obs = {}
    for k, (c, m_, r) in VARIANTS.items():
        m2 = me.copy(); m2.name = "Bar_" + k; m2.materials.append(mat("M_Bar_" + k, c, m_, r))
        ob = bpy.data.objects.new("Bar_" + k, m2); bpy.context.scene.collection.objects.link(ob); obs[k] = ob
    return obs

def check(me):
    vol = 0.0
    for p in me.polygons:
        vs = [me.vertices[i].co for i in p.vertices]
        for j in range(1, len(vs) - 1): vol += vs[0].dot(vs[j].cross(vs[j + 1])) / 6
    zs = [v.co.z for v in me.vertices]
    return vol, min(zs), max(zs), sum(len(p.vertices) - 2 for p in me.polygons)

if __name__ == "__main__":
    obs = build()
    for k, ob in obs.items():
        path = os.path.join(OUT, "PH_Bar%s_s0_%s.fbx" % (k, VER))
        if os.path.exists(path): print("EXISTS, not overwriting:", path); sys.exit(0)
        bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
        bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                                 bake_space_transform=False, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False,
                                 mesh_smooth_type="FACE")
        vol, z0, z1, tris = check(ob.data)
        print("EXPORTED %s  volume %.4f (box %.4f)  z %.3f..%.3f  verts %d tris %d" % (path, vol, W * H * L, z0, z1, len(ob.data.vertices), tris))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PH_Bar_s0_%s.blend" % VER))

    # ---------- preview: a shelf-like stack (3 rows x 2 layers + a part layer), iron and copper, iso view, Eevee + ray tracing ----------
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True
    sc.view_settings.view_transform = "Standard"
    fl = bpy.data.meshes.new("Floor"); fl.from_pydata([(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [], [(0, 1, 2, 3)])
    fl.materials.append(mat("M_Floor", "#8E877D", 0.0, 0.9)); fo = bpy.data.objects.new("Floor", fl); sc.collection.objects.link(fo)
    gap = 0.02
    for k, x0 in (("Iron", -1.25), ("Copper", 0.25)):
        src = obs[k]
        for layer, n in ((0, 3), (1, 3), (2, 2)):
            for i in range(n):
                if layer == 0 and i == 0: o = src
                else: o = src.copy(); sc.collection.objects.link(o)
                o.location = (x0 + i * (W + gap), 0.0, layer * H)
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.5; sun.angle = math.radians(4)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(35))
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.30, 0.31, 0.34, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.8
    cd = bpy.data.cameras.new("Iso"); cd.type = "ORTHO"; cd.ortho_scale = 3.6
    cam = bpy.data.objects.new("Iso", cd); sc.collection.objects.link(cam); sc.camera = cam
    tgt = Vector((0.0, 0.0, 0.35)); d = Vector((math.cos(math.radians(-45)) * math.cos(math.radians(35)) * -1,
                                                math.sin(math.radians(-45)) * math.cos(math.radians(35)), math.sin(math.radians(35))))
    cam.location = tgt + d * 10; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
    sc.render.resolution_x, sc.render.resolution_y = 1000, 700
    sc.render.filepath = os.path.join(RD, "Bar_iso_%s.png" % VER)
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
