# Campfire A by hand (ART-2, 9 Dec): no paid call. Logs come from LogPileA (dead tree C, Tripo), D0 texture kept.
#   4 split logs laid in a star, inner ends lifted, inner ends charred in a COPY of the atlas (darken only, no recolour elsewhere)
#   + CAMP_Ember: low ash/ember bed, own 64 px emit texture (Coder drives the strength: lit / low / out)
#   + CAMP_Flame: empty at the flame point (Coder hangs the flame there)
# Usage: blender -b --python tools/art/art_campfire.py -- src=<LogPileA_d0_256.blend> out=<dir> [render=1]
import bpy, bmesh, os, sys, math, json, random
import numpy as np
from mathutils import Vector, Matrix

KV = dict(x.split("=", 1) for x in sys.argv[sys.argv.index("--") + 1:] if "=" in x)
OUT = os.path.abspath(KV["out"]); os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True); NAME = "CampfireA"
bpy.ops.wm.open_mainfile(filepath=os.path.abspath(KV["src"]))
sc = bpy.context.scene; random.seed(7)
src = [o for o in bpy.data.objects if o.name.endswith("_Body")][0]
for o in list(bpy.data.objects):
    if o is not src: bpy.data.objects.remove(o, do_unlink=True)
src.parent = None; src.matrix_world = Matrix.Identity(4)
simg = [n.image for n in src.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]

# ---- 1. bark + end grain texels from dead tree C (LogPileA atlas): crop inside the biggest bark face and the biggest cut-end face
bpy.ops.import_scene.fbx(filepath=os.path.abspath(KV["srcfbx"]))           # full-res Tripo source of dead tree C (2048 texture)
tobj = [o for o in bpy.context.selected_objects if o.type == 'MESH'][0]
timg = [n.image for m in tobj.data.materials if m and m.use_nodes for n in m.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image][0]
w, h = timg.size; P0 = np.empty(w * h * 4, np.float32); timg.pixels.foreach_get(P0); P0 = P0.reshape(h, w, 4)[..., :3].copy()
me0 = tobj.data; me0.calc_loop_triangles(); uv0 = me0.uv_layers.active.data
def uv_area(t):
    (ax, ay), (bx, by), (cx, cy) = [uv0[l].uv[:] for l in t.loops]; return abs((bx - ax) * (cy - ay) - (cx - ax) * (by - ay)) / 2
def crop_in(t, frac=0.55):
    U = np.array([uv0[l].uv[:] for l in t.loops]); c = U.mean(0); r = math.sqrt(uv_area(t)) * frac
    x0, x1 = int((c[0] - r / 2) * w), int((c[0] + r / 2) * w); y0, y1 = int((c[1] - r / 2) * h), int((c[1] + r / 2) * h)
    return P0[max(0, y0):max(y0 + 2, y1), max(0, x0):max(x0 + 2, x1)]
tri = list(me0.loop_triangles)
def tcol(t):
    q = crop_in(t); return q.reshape(-1, 3).mean(0)
side = [t for t in tri if abs(t.normal.z) < 0.4]
# bark = darker, browner side faces (not snow); end grain = warm orange faces (the cut ends of the split logs)
bark_t = max([t for t in side if (lambda c: c[0] > c[2] * 1.12 and 0.18 < c.mean() < 0.55)(tcol(t))] or side, key=uv_area)   # brown wood, not snow
ends = [t for t in tri if (lambda c: c[0] > c[2] * 1.25 and c.mean() > 0.25)(tcol(t))]
end_t = max(ends or tri, key=uv_area)
def fit(arr, W_, H_):
    im = bpy.data.images.new("tmp", arr.shape[1], arr.shape[0], alpha=False); q = np.ones(arr.shape[:2] + (4,), np.float32); q[..., :3] = arr
    im.pixels.foreach_set(q.ravel()); im.scale(W_, H_); o = np.empty(W_ * H_ * 4, np.float32); im.pixels.foreach_get(o); bpy.data.images.remove(im)
    return o.reshape(H_, W_, 4)[..., :3]
AT = 256; atl = np.zeros((AT, AT, 3), np.float32)
bark = np.rot90(fit(crop_in(bark_t, 0.6), 128, 96)).copy(); atl[:, :192] = np.tile(bark, (2, 2, 1))[:AT, :192]          # bark strip, u 0..0.75 along the log
grain = fit(crop_in(end_t), 64, 64); atl[128:, 192:] = np.tile(grain, (2, 1, 1))[:128, :64]      # outer cut end, u .75-1, v .5-1
atl[:128, 192:] = np.tile(grain, (2, 1, 1))[:128, :64] * 0.16                                     # inner end: burnt to near black
ramp = np.clip(0.14 + 0.86 * (np.arange(192) / 70.0) ** 1.4, 0, 1)                                # bark chars toward the inner end (u=0)
atl[:, :192] *= ramp[None, :, None]
print("BARK", np.round(bark.reshape(-1, 3).mean(0), 2), "GRAIN", np.round(grain.reshape(-1, 3).mean(0), 2))
bpy.data.objects.remove(src, do_unlink=True)
for o in [o for o in bpy.data.objects if o.type == 'MESH']: bpy.data.objects.remove(o, do_unlink=True)

# ---- 2. logs by hand: 6-sided, uneven lengths, rough cut ends; OUTER end on the ground, inner ends meet raised over the embers
nb = bmesh.new(); nuv = nb.loops.layers.uv.new("UVMap"); NL = 5; SIDES = 6; logs = list(range(NL))
for k in range(NL):
    L = random.uniform(0.55, 0.8); r = random.uniform(0.07, 0.095); ang = 2 * math.pi * k / NL + random.uniform(-0.22, 0.22)
    tilt = math.radians(random.uniform(13, 19)); spin = random.uniform(0, math.pi)
    rings = []
    for e, x in ((0, 0.0), (1, L)):
        ring = []
        for i in range(SIDES):
            a = 2 * math.pi * i / SIDES + spin; rr = r * random.uniform(0.88, 1.08)
            ring.append(nb.verts.new((x + random.uniform(-0.025, 0.025), rr * math.cos(a), rr * math.sin(a))))   # rough, slanted cut
        rings.append(ring)
    caps = [nb.verts.new((random.uniform(-0.01, 0.02), 0, 0)), nb.verts.new((L + random.uniform(-0.02, 0.01), 0, 0))]
    M = (Matrix.Rotation(ang, 4, 'Z') @ Matrix.Translation((0.05, 0, 0)) @ Matrix.Rotation(tilt, 4, 'Y'))  # +tilt about Y: outer end (x=L) goes DOWN
    for v in rings[0] + rings[1] + caps: v.co = M @ v.co
    for i in range(SIDES):
        j = (i + 1) % SIDES; f = nb.faces.new((rings[0][i], rings[1][i], rings[1][j], rings[0][j]))
        vo = k * 0.37                                                            # each log starts on another bark row
        for l, (uu, vv) in zip(f.loops, ((0.0, vo + i / SIDES), (0.75, vo + i / SIDES), (0.75, vo + (i + 1) / SIDES), (0.0, vo + (i + 1) / SIDES))): l[nuv].uv = (uu, vv)
    for e, (c, ring) in enumerate(zip(caps, rings)):
        cu, cv = 0.875, (0.25 if e == 0 else 0.75)                       # inner cap -> burnt block, outer cap -> end grain
        for i in range(SIDES):
            j = (i + 1) % SIDES; f = nb.faces.new((c, ring[j], ring[i]) if e == 0 else (c, ring[i], ring[j]))
            for l in f.loops:
                if l.vert is c: l[nuv].uv = (cu, cv)
                else:
                    a = 2 * math.pi * ring.index(l.vert) / SIDES; l[nuv].uv = (cu + 0.11 * math.cos(a), cv + 0.22 * math.sin(a))
bmesh.ops.recalc_face_normals(nb, faces=nb.faces[:])
z0 = min(v.co.z for v in nb.verts)
for v in nb.verts: v.co.z -= z0                  # outer ends rest on the ground (z=0)
me = bpy.data.meshes.new(NAME + "_Logs"); nb.to_mesh(me); nb.free()
logs_o = bpy.data.objects.new(NAME + "_Logs", me); sc.collection.objects.link(logs_o)
inner_z = max(v.co.z for v in me.vertices); print("LOGS", NL, "inner top z", round(inner_z, 2))

# ---- 3. log material: own 256 atlas built from dead tree C texels (bark + end grain), char baked into the strip
cimg = bpy.data.images.new(NAME + "_d0_atlas_256", AT, AT, alpha=False); q = np.ones((AT, AT, 4), np.float32); q[..., :3] = np.clip(atl * 1.0, 0, 1)
cimg.pixels.foreach_set(q.ravel()); cimg.filepath_raw = os.path.join(OUT, cimg.name + ".png"); cimg.file_format = 'PNG'; cimg.save()
lm = bpy.data.materials.new(NAME + "_Mat"); lm.use_nodes = True; bs = lm.node_tree.nodes["Principled BSDF"]
tx = lm.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = cimg; tx.interpolation = 'Linear'; lm.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"])
bs.inputs["Roughness"].default_value = 0.95; bs.inputs["Specular IOR Level"].default_value = 0.15
me.materials.clear(); me.materials.append(lm)

# ---- 4. CAMP_Ember: low 10-sided mound, planar UV, own 64 px emit texture (ash grey with ember cracks)
eb = bmesh.new(); euv = eb.loops.layers.uv.new("UVMap"); S = 10; R = 0.34
ring = [eb.verts.new((R * math.cos(2 * math.pi * i / S) * random.uniform(0.85, 1.1), R * math.sin(2 * math.pi * i / S) * random.uniform(0.85, 1.1), 0.0)) for i in range(S)]
mid = [eb.verts.new((0.55 * v.co.x, 0.55 * v.co.y, 0.045)) for v in ring]; top = eb.verts.new((0, 0, 0.06))
fs = [eb.faces.new((ring[i], ring[(i + 1) % S], mid[(i + 1) % S], mid[i])) for i in range(S)] + [eb.faces.new((mid[i], mid[(i + 1) % S], top)) for i in range(S)]
for f in fs:
    for l in f.loops: l[euv].uv = (0.5 + l.vert.co.x / (2.2 * R), 0.5 + l.vert.co.y / (2.2 * R))
em = bpy.data.meshes.new("CAMP_Ember"); eb.to_mesh(em); eb.free()
ember = bpy.data.objects.new("CAMP_Ember", em); sc.collection.objects.link(ember)
E = 64; rng = np.random.default_rng(3); n = rng.random((E, E)).astype(np.float32)
for _ in range(3): n = (n + np.roll(n, 1, 0) + np.roll(n, -1, 0) + np.roll(n, 1, 1) + np.roll(n, -1, 1)) / 5
n = (n - n.min()) / np.ptp(n); yy2, xx2 = np.mgrid[0:E, 0:E]; rr = np.hypot(xx2 - E / 2, yy2 - E / 2) / (E / 2)
glow = np.clip((n - 0.45) * 3.0, 0, 1) * np.clip(1.15 - rr, 0, 1)        # cracks, strongest in the middle
base = np.stack([0.16 + 0.05 * n] * 3, -1)                                 # ash grey
emc = np.stack([1.0 * glow, 0.32 * glow ** 1.4, 0.06 * glow ** 2], -1)    # ember orange (the only saturated thing)
for nm_, arr in (("CAMP_Ember_albedo_64", base), ("CAMP_Ember_emit_64", emc)):
    q = np.ones((E, E, 4), np.float32); q[..., :3] = arr; im = bpy.data.images.new(nm_, E, E, alpha=False); im.pixels.foreach_set(q.ravel())
    im.filepath_raw = os.path.join(OUT, nm_ + ".png"); im.file_format = 'PNG'; im.save()
emat = bpy.data.materials.new("CAMP_Ember_Mat"); emat.use_nodes = True; eb_ = emat.node_tree.nodes["Principled BSDF"]
ta = emat.node_tree.nodes.new("ShaderNodeTexImage"); ta.image = bpy.data.images["CAMP_Ember_albedo_64"]
te = emat.node_tree.nodes.new("ShaderNodeTexImage"); te.image = bpy.data.images["CAMP_Ember_emit_64"]
emat.node_tree.links.new(ta.outputs[0], eb_.inputs["Base Color"]); emat.node_tree.links.new(te.outputs[0], eb_.inputs["Emission Color"])
eb_.inputs["Emission Strength"].default_value = float(KV.get("emit", 3.0)); eb_.inputs["Roughness"].default_value = 0.95
em.materials.append(emat)

# ---- 5. root + nodes, export
root = bpy.data.objects.new(NAME, None); sc.collection.objects.link(root)
logs_o.parent = root; ember.parent = root
fl = bpy.data.objects.new("CAMP_Flame", None); sc.collection.objects.link(fl); fl.location = (0, 0, 0.22); fl.parent = root
tk = bpy.data.objects.new("CAMP_Feed", None); sc.collection.objects.link(tk); tk.location = (0, -0.6, 0.1); tk.parent = root
objs = [root, logs_o, ember, fl, tk]
for o in bpy.data.objects: o.select_set(o in objs)
fbx = os.path.join(OUT, f"{NAME}_d0_256.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
for o in (logs_o, ember): o.data.calc_loop_triangles()
V = np.array([v.co[:] for v in me.vertices])
info = dict(name=NAME, fbx=os.path.basename(fbx), objects=sorted(o.name for o in objs), logs=NL,
            tris={"logs": len(me.loop_triangles), "ember": len(em.loop_triangles)}, size_m=[round(float(x), 2) for x in np.ptp(V, 0)],
            atlas=cimg.name + ".png", ember_textures=["CAMP_Ember_albedo_64.png", "CAMP_Ember_emit_64.png"],
            states="lit = CAMP_Flame on + ember emit ~3; low = flame off, ember emit ~1; out = flame off, ember emit 0",
            source="hand-built logs; bark + end-grain texels cropped from LogPileA (dead tree C, Tripo Nexus v2) - no paid call")
json.dump(info, open(os.path.join(OUT, f"{NAME}_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(info))
open(os.path.join(OUT, "VERSION.txt"), "w").write("d0_256 hand-built")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_d0_256.blend"), copy=True)
if KV.get("render", "1") == "0": sys.exit(0)

# ---- 6. renders: grey rig + an orange point light at the flame point (render only, lit state)
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'
wd = sc.world or bpy.data.worlds.new("W"); sc.world = wd; wd.use_nodes = True; bg = wd.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
def sun(nm_, e, rot):
    L_ = bpy.data.objects.new(nm_, bpy.data.lights.new(nm_, 'SUN')); L_.data.energy = e; L_.rotation_euler = rot; sc.collection.objects.link(L_)
sun("TT_Sun", 3.2, (math.radians(50), 0, math.radians(35))); sun("TT_Fill", 1.1, (math.radians(65), 0, math.radians(-140)))
pl = bpy.data.objects.new("TT_Fire", bpy.data.lights.new("TT_Fire", 'POINT')); pl.data.energy = 22; pl.data.color = (1.0, 0.45, 0.15); pl.location = (0, 0, 0.3); sc.collection.objects.link(pl)
bpy.ops.mesh.primitive_plane_add(size=80); gp = bpy.context.active_object; gm = bpy.data.materials.new("Ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35
cz = Vector((0, 0, 0.15))
def shot(nm_, d, ang=205, el=22, res=640):
    r, e = math.radians(ang), math.radians(el); sc.render.resolution_x = sc.render.resolution_y = res
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(OUT, "turntable", f"{NAME}_d0_{nm_}.png"); bpy.ops.render.render(write_still=True)
shot("2m", 2.2); shot("10m", 10)
pl.data.energy = 0; eb_.inputs["Emission Strength"].default_value = 0.0; shot("2m_out", 2.2); shot("10m_out", 10)
print("RENDERS done")
