# ART-3: hand-built hand tools at D0 (no Tripo): AXE (felling axe, scavenged) and PISTOL (plain heavy service pistol).
# Rigid parts, pivot at the grip. Look as ART-2: washed grey, forged steel (not near-black), worn wood, no branding.
# Own 256 atlas per tool, procedural texels (numpy): forged steel, dark steel, wood (grain along the handle), leather wrap, grip panel.
# Axes: Blender Z up. Axe: handle along +Z, blade edge toward -Y. Pistol: muzzle toward -Y (= Unity +Z with forward -Z / up Y FBX).
# Usage: blender -b --python tools/art/art_hand_tools.py -- tool=axe|pistol out=<dir> [render=1]
import bpy, bmesh, os, sys, math, json, random
import numpy as np
from mathutils import Vector, Matrix

a = sys.argv[sys.argv.index("--") + 1:]; KV = dict(x.split("=", 1) for x in a)
TOOL = KV["tool"]; OUT = os.path.abspath(KV["out"]); os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True)
NAME = {"axe": "AxeA", "pistol": "PistolA"}[TOOL]; PFX = {"axe": "AXE", "pistol": "PIS"}[TOOL]
N = 256; PXM = 340.0  # texels per metre (pick d0 = 330)
rng = np.random.default_rng(7 if TOOL == "axe" else 11); random.seed(3)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene

# ---------- 1. atlas ----------
def noise(h, w, scales=(4, 8, 16, 32), amps=(0.5, 0.25, 0.15, 0.1)):
    out = np.zeros((h, w), np.float32)
    for s, am in zip(scales, amps):
        g = rng.random((max(2, h * s // N + 2), max(2, w * s // N + 2))).astype(np.float32)
        yi = np.linspace(0, g.shape[0] - 1.001, h); xi = np.linspace(0, g.shape[1] - 1.001, w)
        y0 = yi.astype(int); x0 = xi.astype(int); fy = (yi - y0)[:, None]; fx = (xi - x0)[None]
        v = g[y0][:, x0] * (1 - fy) * (1 - fx) + g[y0 + 1][:, x0] * fy * (1 - fx) + g[y0][:, x0 + 1] * (1 - fy) * fx + g[y0 + 1][:, x0 + 1] * fy * fx
        out += am * v
    return out / sum(amps)
A = np.zeros((N, N, 3), np.float32)
# slots in pixel rows (y from bottom = v): wood strip 256x64 at v 0-64; steel 128x128 at (0,64); dark steel (128,64); leather 128x64 (0,192); grip (128,192)
SLOT = {"wood": (0, 0, 256, 64), "steel": (0, 64, 128, 128), "dark": (128, 64, 128, 128), "leather": (0, 192, 128, 64), "grip": (128, 192, 128, 64)}
def fill(key, fn):
    x, y, w, h = SLOT[key]; A[y:y + h, x:x + w] = fn(h, w)
def steel(base, wear):
    def f(h, w):
        n = noise(h, w, (16, 32, 64), (0.4, 0.35, 0.25)); fine = rng.random((h, w)).astype(np.float32)
        c = np.array(base, np.float32)[None, None] * (0.86 + 0.22 * n[..., None]) * (0.93 + 0.07 * fine[..., None])
        for _ in range(int(14 * wear)):  # light scratches
            y0, x0 = rng.integers(0, h), rng.integers(0, w); ang = rng.random() * math.pi; L = rng.integers(6, 30)
            for t in range(L):
                yy, xx = int(y0 + t * math.sin(ang)) % h, int(x0 + t * math.cos(ang)) % w; c[yy, xx] *= 1.22
        pits = noise(h, w, (32, 64), (0.6, 0.4)) > 0.68; c[pits] *= 0.72
        rust = noise(h, w, (8, 16), (0.6, 0.4)); rm = np.clip((rust - 0.66) * 4, 0, 1)[..., None] * 0.25
        return c * (1 - rm) + np.array((0.36, 0.30, 0.25), np.float32) * rm  # faint dull rust, kept grey
    return f
fill("steel", steel((0.37, 0.38, 0.40), 1.0))
fill("dark", steel((0.27, 0.28, 0.29), 0.6))
def wood(h, w):
    yy = np.arange(h)[:, None].astype(np.float32); n = noise(h, w, (4, 8, 32), (0.5, 0.3, 0.2))
    grain = 0.5 + 0.5 * np.sin(yy * 0.9 + n * 9.0)  # grain lines run along u (= along the handle)
    c = np.array((0.36, 0.32, 0.27), np.float32)[None, None] * (0.78 + 0.18 * grain[..., None] + 0.12 * n[..., None])
    return c
fill("wood", wood)
def leather(h, w):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); n = noise(h, w)
    wrap = 0.80 + 0.20 * (np.sin((xx + yy * 0.5) * 2 * math.pi / 9.0) > -0.4)
    return np.array((0.25, 0.21, 0.18), np.float32)[None, None] * (wrap * (0.85 + 0.25 * n))[..., None]
fill("leather", leather)
def grip(h, w):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); n = noise(h, w)
    chk = 0.85 + 0.15 * ((np.sin(xx * 1.4 + yy * 1.4) > 0) ^ (np.sin(xx * 1.4 - yy * 1.4) > 0))  # checkering
    return np.array((0.23, 0.22, 0.21), np.float32)[None, None] * (chk * (0.88 + 0.2 * n))[..., None]
fill("grip", grip)
A = np.clip(A, 0, 1)
img = bpy.data.images.new(f"{NAME}_d0_atlas_{N}", N, N); px = np.ones((N, N, 4), np.float32); px[..., :3] = A
img.pixels.foreach_set(px.ravel()); img.filepath_raw = os.path.join(OUT, f"{NAME}_d0_atlas_{N}.png"); img.file_format = 'PNG'; img.save()
mat = bpy.data.materials.new(f"{NAME}_M"); mat.use_nodes = True; bsdf = mat.node_tree.nodes["Principled BSDF"]
tn = mat.node_tree.nodes.new("ShaderNodeTexImage"); tn.image = img; tn.interpolation = 'Linear'
mat.node_tree.links.new(tn.outputs[0], bsdf.inputs["Base Color"]); bsdf.inputs["Roughness"].default_value = 0.8; bsdf.inputs["Metallic"].default_value = 0.0

# ---------- 2. geometry helpers ----------
root = bpy.data.objects.new(NAME, None); root.empty_display_size = 0.1; sc.collection.objects.link(root)
PARTS = {}
def new_part(name):
    me = bpy.data.meshes.new(name); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.parent = root
    bm = bmesh.new(); PARTS[name] = (o, bm, []); return bm
def tag(name, faces, slot, along=None):
    PARTS[name][2].append((faces, slot, along))
def box(name, slot, size, loc, rot=(0, 0, 0), taper=None, along=None):
    bm = PARTS[name][1]; r = bmesh.ops.create_cube(bm, size=1.0); vs = r["verts"]
    for v in vs:
        co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
        if taper:  # taper = (axis_along, axis_shrink, factor at + end)
            ax, sh, f = taper; t = (v.co[ax] + 0.5); co[sh] *= (1 - t) + t * f
        v.co = Matrix.Translation(loc) @ (Matrix.Rotation(rot[0], 4, 'X') @ Matrix.Rotation(rot[1], 4, 'Y') @ Matrix.Rotation(rot[2], 4, 'Z')).to_3x3().to_4x4() @ co
    fs = list({f for v in vs for f in v.link_faces}); tag(name, fs, slot, along); return fs
def cyl(name, slot, r1, r2, length, loc, rot=(0, 0, 0), seg=8, along='Z', jitter=0.0):
    bm = PARTS[name][1]; res = bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r1, radius2=r2, depth=length)
    vs = res["verts"]; M = Matrix.Translation(loc) @ (Matrix.Rotation(rot[0], 4, 'X') @ Matrix.Rotation(rot[1], 4, 'Y') @ Matrix.Rotation(rot[2], 4, 'Z'))
    for v in vs:
        if jitter: v.co.x *= 1 + random.uniform(-jitter, jitter)
        v.co = M @ v.co
    fs = list({f for v in vs for f in v.link_faces}); tag(name, fs, slot, along); return fs
def poly(name, slot, prof, thick, loc=Vector((0, 0, 0))):
    """extrude a YZ profile (list of (y,z)) along X by thick, centred"""
    bm = PARTS[name][1]; vs0 = [bm.verts.new((-thick / 2, y, z)) for y, z in prof]; vs1 = [bm.verts.new((thick / 2, y, z)) for y, z in prof]
    n = len(prof); fs = [bm.faces.new(vs0[::-1]), bm.faces.new(vs1)]
    for i in range(n): fs.append(bm.faces.new((vs0[i], vs0[(i + 1) % n], vs1[(i + 1) % n], vs1[i])))
    for v in vs0 + vs1: v.co += loc
    tag(name, fs, slot); return fs
def empty(name, loc):
    e = bpy.data.objects.new(name, None); e.empty_display_size = 0.03; e.location = loc; sc.collection.objects.link(e); e.parent = root; return e

# ---------- 3. the tools ----------
if TOOL == "axe":
    # grip = origin, 0.10 m above the butt; handle 0.74 m, slight curve by two segments; head at the top
    new_part("AXE_Handle")
    cyl("AXE_Handle", "wood", 0.0165, 0.0145, 0.77, Vector((0, 0, 0.315)), seg=8, jitter=0.25)      # one straight handle, -0.07..0.70
    cyl("AXE_Handle", "wood", 0.021, 0.017, 0.035, Vector((0, 0.004, -0.085)), seg=8)               # swelled knob at the butt
    cyl("AXE_Handle", "leather", 0.0185, 0.0185, 0.15, Vector((0, 0, 0.0)), seg=8)                  # leather wrap over the grip
    new_part("AXE_Head")
    # head profile in YZ: bearded blade toward -Y, cheeks narrow to the eye, short poll at +Y (single bit)
    prof = [(-0.160, 0.565), (-0.162, 0.660), (-0.155, 0.748), (-0.10, 0.722), (-0.045, 0.705), (-0.030, 0.716), (0.030, 0.716), (0.052, 0.698),
            (0.052, 0.625), (0.030, 0.606), (-0.030, 0.606), (-0.045, 0.622), (-0.10, 0.615)]
    poly("AXE_Head", "steel", prof, 0.034)
    bm = PARTS["AXE_Head"][1]
    for v in bm.verts:   # thin the blade toward the edge
        if v.co.y < -0.045: v.co.x *= 0.20 + 0.80 * max(0.0, (v.co.y + 0.162) / 0.117)
    box("AXE_Head", "dark", (0.036, 0.004, 0.11), Vector((0, 0.0, 0.661)))   # dark seam where the eye meets the cheeks
    empty("AXE_Hit", Vector((0, -0.160, 0.66)))          # blade edge centre (hit point)
    empty("AXE_Grip", Vector((0, 0, 0)))
    empty("AXE_Tip", Vector((0, 0, 0.74)))
    pivot_txt = "grip centre (hand), 0.10 m above the butt; handle up +Z, blade edge toward -Y"
else:
    # pistol: grip centre = origin. Slide on top, muzzle toward -Y, grip raked 18 degrees.
    rake = math.radians(16)   # bottom of the grip toward the rear (+Y)
    GC = Vector((0, 0.014, 0.0)); GH = 0.092
    def onGrip(local): return GC + Matrix.Rotation(rake, 3, 'X') @ local
    new_part("PIS_Frame")
    box("PIS_Frame", "grip", (0.033, 0.048, GH), GC, rot=(rake, 0, 0))                                        # grip with checkered panels
    box("PIS_Frame", "dark", (0.030, 0.052, 0.010), onGrip(Vector((0, 0.002, -GH / 2 - 0.005))), rot=(rake, 0, 0))  # magazine base plate
    box("PIS_Frame", "dark", (0.028, 0.050, 0.022), onGrip(Vector((0, 0.0, GH / 2 + 0.006))), rot=(rake, 0, 0))     # grip top into the frame
    box("PIS_Frame", "dark", (0.029, 0.160, 0.024), Vector((0, -0.045, 0.062)))                              # frame / dust cover
    box("PIS_Frame", "dark", (0.020, 0.048, 0.006), Vector((0, -0.030, 0.028)))                              # trigger guard bottom
    box("PIS_Frame", "dark", (0.020, 0.006, 0.030), Vector((0, -0.054, 0.042)))                              # trigger guard front
    box("PIS_Frame", "dark", (0.022, 0.026, 0.016), Vector((0, 0.050, 0.058)))                               # beavertail
    new_part("PIS_Slide")
    box("PIS_Slide", "steel", (0.030, 0.205, 0.034), Vector((0, -0.048, 0.092)))                             # slide
    cyl("PIS_Slide", "dark", 0.0085, 0.0085, 0.012, Vector((0, -0.153, 0.090)), rot=(math.radians(90), 0, 0), seg=8)  # barrel bushing
    box("PIS_Slide", "dark", (0.006, 0.010, 0.008), Vector((0, -0.140, 0.113)))                              # front sight
    box("PIS_Slide", "dark", (0.024, 0.010, 0.008), Vector((0, 0.045, 0.113)))                               # rear sight
    for i in range(6): box("PIS_Slide", "dark", (0.0315, 0.0025, 0.024), Vector((0, 0.018 + i * 0.006, 0.094)))  # serrations
    new_part("PIS_Trigger")
    box("PIS_Trigger", "dark", (0.008, 0.008, 0.024), Vector((0, -0.030, 0.042)), rot=(math.radians(-12), 0, 0))
    new_part("PIS_Hammer")
    box("PIS_Hammer", "dark", (0.010, 0.016, 0.020), Vector((0, 0.060, 0.090)), rot=(math.radians(25), 0, 0))
    empty("PIS_Muzzle", Vector((0, -0.160, 0.090)))
    empty("PIS_Grip", Vector((0, 0, 0)))
    empty("PIS_MagOut", onGrip(Vector((0, 0, -GH / 2 - 0.05))))
    pivot_txt = "grip centre (hand); muzzle toward -Y (Unity +Z), up +Z"

# ---------- 4. UVs: per-face planar projection into its slot (grain along the handle for wood) ----------
def finish(name):
    o, bm, tags = PARTS[name]
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    uvl = bm.loops.layers.uv.new("UVMap")
    for faces, slot, along in tags:
        x0, y0, w, h = SLOT[slot]
        for f in faces:
            if not f.is_valid: continue
            nrm = f.normal; ax = max(range(3), key=lambda i: abs(nrm[i]))
            if slot == "wood":  # u = height along the handle, v = around
                uv2 = [(l.vert.co.z, math.atan2(l.vert.co.x, l.vert.co.y - 0.0) * 0.017 + 0.03) for l in f.loops]
            else:
                ij = [(1, 2), (0, 2), (0, 1)][ax]; uv2 = [(l.vert.co[ij[0]], l.vert.co[ij[1]]) for l in f.loops]
            us = [p[0] * PXM for p in uv2]; vs = [p[1] * PXM for p in uv2]
            du, dv = max(us) - min(us), max(vs) - min(vs); s = min(1.0, (w - 2) / max(du, 1e-6), (h - 2) / max(dv, 1e-6))
            ou = x0 + 1 + random.uniform(0, max(0.0, w - 2 - du * s)); ov = y0 + 1 + random.uniform(0, max(0.0, h - 2 - dv * s))
            if slot == "wood":  # place by real height so the grain runs on along the handle
                s = min(s, (w - 2) / (0.80 * PXM)); ou = x0 + 1 + min(max(0.0, (min(us) + 0.115 * PXM) * s), w - 2 - du * s)
            for l, uu, vv in zip(f.loops, us, vs):
                l[uvl].uv = ((ou + (uu - min(us)) * s) / N, (ov + (vv - min(vs)) * s) / N)
    bm.to_mesh(o.data); bm.free(); o.data.materials.append(mat)
    for p in o.data.polygons: p.use_smooth = False
    return o
objs = [finish(n) for n in list(PARTS)]

# ---------- 5. export ----------
for o in bpy.data.objects: o.select_set(o == root or o.parent == root)
fbx = os.path.join(OUT, f"{NAME}_d0_{N}.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', path_mode='COPY', embed_textures=False, mesh_smooth_type='FACE')
V = np.array([(o.matrix_world @ v.co)[:] for o in objs for v in o.data.vertices])
tris = 0
for o in objs: o.data.calc_loop_triangles(); tris += len(o.data.loop_triangles)
info = dict(name=NAME, fbx=os.path.basename(fbx), objects=sorted(o.name for o in bpy.data.objects if o == root or o.parent == root), tris=tris,
            size_m=[round(float(x), 3) for x in np.ptp(V, 0)], bbox_min=[round(float(x), 3) for x in V.min(0)], bbox_max=[round(float(x), 3) for x in V.max(0)],
            atlas=f"{NAME}_d0_atlas_{N}.png", texels_per_m=PXM, filter="Bilinear", pivot=pivot_txt,
            axes="Blender Z-up; export forward -Z up Y (Raider4 settings)", source="hand-built, tools/art/art_hand_tools.py, no Tripo")
json.dump(info, open(os.path.join(OUT, f"{NAME}_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(info))
open(os.path.join(OUT, "VERSION.txt"), "w").write("d0 v1\n")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_d0_{N}.blend"))
if KV.get("render", "1") == "0": sys.exit(0)

# ---------- 6. renders: same grey rig; tool lying on the ground is unreadable, so it stands as held (close 0.6 m, mid 2 m) ----------
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
def sun(nm_, e, rot):
    L = bpy.data.objects.new(nm_, bpy.data.lights.new(nm_, 'SUN')); L.data.energy = e; L.rotation_euler = rot; sc.collection.objects.link(L)
sun("TT_Sun", 3.2, (math.radians(50), 0, math.radians(35))); sun("TT_Fill", 1.1, (math.radians(65), 0, math.radians(-140)))
lift = 1.0 - float(V.min(0)[2])  # held at 1 m above the ground
root.location.z = lift
bpy.ops.mesh.primitive_plane_add(size=80); gp = bpy.context.active_object; gm = bpy.data.materials.new("Ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35
cz = Vector(((V.min(0)[0] + V.max(0)[0]) / 2, (V.min(0)[1] + V.max(0)[1]) / 2, lift + (V.min(0)[2] + V.max(0)[2]) / 2))
def shot(nm_, d, ang, el=12, res=640):
    r, e = math.radians(ang), math.radians(el); sc.render.resolution_x = sc.render.resolution_y = res
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(OUT, "turntable", f"{NAME}_d0_{nm_}.png"); bpy.ops.render.render(write_still=True)
close = 1.25 if TOOL == "axe" else 0.45
shot("close_a", close, 270); shot("close_b", close, 90); shot("close_c", close, 215, el=25); shot("2m", 2.0, 240)
print("RENDERS done")
