# Frost crust, step 5 (Art, 2026-12-02): the locked O1 Blob as a GAME MODEL (stage 0) for the ring-0 frozen ore.
# Lead OK (builds the locked pick; card at the end). Frozen ore in the game is only ever a ring-0 "pair" patch (Layout.FrozenSlots:
# ring 0 repeats on each sealed face): two 2x2 veins 3 m apart (ShapeVeins[0] = (0,0),(3,0), foot 5 x 2), types Iron, Coal, Copper.
# Outline = the LD's blob rule (patch_look 1, round 4 O1): a superellipse round the vein box with 2-3 lobes; every vein whole with
# >= 0.25 m margin; spill <= patch_pad_m (1 m); loose stones in the spill. A new seed per patch, so no two patches match.
# One FBX per ore type: GrandEngine/Assets/_Game/Art/Ore/PH_OrePatch_<Ore>_s0_v09.fbx (+ its PNGs next to it). Pivot = the centre of
# the pair's 5 x 2 foot, on the ground; long axis along Unity X; world-aligned convention (mesh turned 180 deg, like the Gasket).
#   OrePatch_<Ore>
#     OreDecal      quad 10 x 6 m, alpha-blended (128 px/m, 16 colours), M_OreDecal_<Ore>
#     Stones        loose ore stones in the spill (4)
#     Frost         empty: hide it (or fade it) when the face opens and the ore thaws
#       FrostDecal  quad 10 x 6 m, alpha-blended, M_FrostDecal_<Ore>
#       Ice         B1 shard clusters + two arcs of frost-crown shards, M_Ice
# Decor only: no colliders (drills sit on the vein squares). Replaces the Coder's code boxes (Deposit.Freeze, Layout.MakePatchLooks).
# Run: blender -b --factory-startup --python tools/blender/make_frostcrust_r5.py
import bpy, math, os, sys, random
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_frostcrust_r4 as R4
F3, FT, R, P, SF, V, FC0 = R4.F3, R4.FT, R4.R, R4.P, R4.SF, R4.V, R4.FC0
VER = "v09"; R4.VER = VER; FT.VER = VER
RD, TEXD = R4.RD, R4.TEXD
hexf = R4.hexf
OUTDIR = os.path.join(R.ROOT, "GrandEngine", "Assets", "_Game", "Art", "Ore"); os.makedirs(OUTDIR, exist_ok=True)
# ore look per type: bed, nugget, rim (copper = round 3; iron and coal match Ore.Color in GameState.cs)
ORES = {"Iron":   ("#4A4440", "#5C6168", "#8A4A2A"),          # grey-blue metal + rust (pale nuggets read as frost)
        "Coal":   ("#6E6458", "#2E2C2E", "#585450"),          # v09 director: a bit darker (v08 bed #8A7E70); lumps stay at the 0.26 floor (never near-black)
        "Copper": ("#4A3E38", "#D9773A", "#5E9A7A")}
ROWY = {"Iron": 8.0, "Coal": 0.0, "Copper": -8.0}
FX, TX = -5.0, 5.0                                                        # frozen / thawed render slots

def ore_tex(name, bed_hex, nug_hex, rim_hex, seed):
    N = 256
    bed = F3.BT.grain("rock", F3.BT.hexc(bed_hex), N)[:N, :N] * (0.85 + 0.25 * FT.noise(N, 10, 4))[..., None]
    nm, nh = FT.blobs(N, 34, 8, 17, seed)
    nug = hexf(nug_hex) * (0.8 + 0.5 * nh)[..., None]
    rim = (nm > 0) & (FT.blur(nm, 2) < 0.75)
    ore = np.where(nm[..., None] > 0, nug, bed); ore[rim] = ore[rim] * 0.4 + hexf(rim_hex) * 0.6
    FT.save("ore_" + name, np.maximum(FT.shade(ore, nh * 3 + FT.noise(N, 3, 6) * 0.3, 1.0), 0.26), seed=2)
    return np.array(bpy.data.images.load(os.path.join(TEXD, "ore_%s_%s.png" % (name, VER))).pixels[:]).reshape(N, N, 4)[::-1, :, :3]

def quad(name, im, cx, cy, z):
    """decal quad with real UVs (0..1 over the 10 x 6 m decal) so the FBX carries it"""
    x0, y0, x1, y1 = cx - F3.DW / 2, cy - F3.DH / 2, cx + F3.DW / 2, cy + F3.DH / 2
    me = bpy.data.meshes.new(name); me.from_pydata([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], [], [(0, 1, 2, 3)])
    uv = me.uv_layers.new(name="UVMap")
    for i, c in enumerate(((0, 0), (1, 0), (1, 1), (0, 1))): uv.data[i].uv = c
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    m = bpy.data.materials.new("M_" + name.split("_")[0] + "_" + name.split("_")[1]); m.surface_render_method = "BLENDED"
    nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); pb = nt.nodes.new("ShaderNodeBsdfPrincipled"); pb.inputs["Roughness"].default_value = 0.55
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Closest"; t.extension = "CLIP"
    nt.links.new(t.outputs["Color"], pb.inputs["Base Color"]); nt.links.new(t.outputs["Alpha"], pb.inputs["Alpha"])
    nt.links.new(pb.outputs[0], out.inputs[0]); me.materials.append(m)
    return o

def patch(ore, cx, cy, frozen, seed, ore_rgb):
    tag = "%s_%s" % (ore, "frozen" if frozen else "thawed")
    X, Y = F3.world_grid(cx, cy); d, vs = R4.sdf("O1", X, Y, cx, cy, seed)   # same seed frozen and thawed: the same patch
    oc, oa = R4.ore_decal("O1", d, vs, ore_rgb)
    oa = np.where(vs > R4.PAD["O1"], 0.0, oa)      # LD (v08): loose bits and the scuff halo also stay inside the 1 m pad
    objs = {"OreDecal": quad("OreDecal_%s_%s" % (ore, "f" if frozen else "t"), R4.save_rgba("oredecal_" + ore, oc, oa), cx, cy, 0.03)}
    R4.stones(tag, d, vs, X, Y, np.random.default_rng(seed + 100)); objs["Stones"] = bpy.data.objects["Stones_" + tag]
    if frozen:
        rng = np.random.default_rng(seed + 200)
        fc, fa = R4.frost_decal("O1", d, X, Y, cx, cy, rng)
        objs["FrostDecal"] = quad("FrostDecal_%s_f" % ore, R4.save_rgba("frostdecal_" + ore, fc, fa), cx, cy, 0.055)
        ice = R4.crown_and_clusters("O1", d, X, Y, cx, cy, rng); ice.name = "Ice_" + ore; objs["Ice"] = ice
    return objs

def export(ore, objs, cx, cy):
    """copy the frozen patch to the origin, name it for the game, turn it 180 deg (world-aligned convention), export"""
    path = os.path.join(OUTDIR, "PH_OrePatch_%s_s0_%s.fbx" % (ore, VER))
    if os.path.exists(path): print("EXISTS, not overwriting:", path); return
    sc = bpy.context.scene; made = []
    root = bpy.data.objects.new("OrePatch_" + ore, None); sc.collection.objects.link(root); made.append(root)
    frost = bpy.data.objects.new("Frost", None); sc.collection.objects.link(frost); frost.parent = root; made.append(frost)
    for key, src in objs.items():
        o = src.copy(); o.data = src.data.copy(); sc.collection.objects.link(o); o.name = key; o.data.name = "%s_%s" % (key, ore)
        for v in o.data.vertices: v.co.x, v.co.y = -(v.co.x - cx), -(v.co.y - cy)
        o.parent = frost if key in ("FrostDecal", "Ice") else root; made.append(o)
    ice = next(o for o in made if o.name.startswith("Ice"))
    m = bpy.data.materials.new("M_Ice"); m.diffuse_color = (*R.lin("#DCEBF7")[:3], 1); ice.data.materials.clear(); ice.data.materials.append(m)
    for o in made:                                                   # FBX colour = sRGB Base Color (as the Gasket and outline)
        for mm in (o.data.materials if o.type == "MESH" else []):
            b = mm.node_tree.nodes.get("Principled BSDF") if mm.use_nodes else None
            if b and not any(l.to_node == b and l.to_socket.name == "Base Color" for l in mm.node_tree.links):
                b.inputs["Base Color"].default_value = [((c * 12.92) if c <= 0.0031308 else (1.055 * c ** (1 / 2.4) - 0.055)) for c in mm.diffuse_color[:3]] + [1.0]
    bpy.ops.object.select_all(action="DESELECT")
    for o in made: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, add_leaf_bones=False, bake_anim=False,
                             mesh_smooth_type="FACE", path_mode="COPY", embed_textures=False)
    ms = [o for o in made if o.type == "MESH"]
    print("EXPORTED", path, "verts", sum(len(o.data.vertices) for o in ms), "tris", sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in ms),
          "| " + " ".join("%s:%d" % (o.name, len(o.data.vertices)) for o in ms))
    for o in made: bpy.data.objects.remove(o)
    import shutil                                                  # the decal PNGs next to the FBX, under the names it references
    for t in ("oredecal", "frostdecal"): shutil.copy(os.path.join(TEXD, "%s_%s_%s.png" % (t, ore, VER)), OUTDIR)

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.materials): bpy.data.materials.remove(m)
    R.MATS.clear()
    R.PAL.update(orebed="#4A3A30", wet="#3E3B38", rime="#F2F6FA", frostground="#C9D3DC", ore_grey="#8C8A88", fc_ground="#7A756C")
    TX_ = FT.make_textures()
    sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.54, 0.6, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.0; sun.angle = math.radians(6)
    so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    sc.view_settings.view_transform = "Standard"
    F3.SM = F3.shard_mat()
    gnd = R.obj("Ground", [R.p_box((-40, -40, -0.2), (40, 40, 0))], "fc_ground"); FT.put(gnd, FT.tex_mat("T_ground", TX_["ground"], 0.25))
    keep = {}
    for k, (ore, (bh, nh_, rh)) in enumerate(ORES.items()):
        ore_rgb = ore_tex(ore.lower(), bh, nh_, rh, 5 + k)
        y = ROWY[ore]; seed = 300 + 17 * k
        keep[ore] = patch(ore, FX, y, True, seed, ore_rgb)
        patch(ore, TX, y, False, seed, ore_rgb)
    P.driver(0.0, 0.0); SF.nodeify()
    def snap(name, cam, w=640, h=360):
        sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
        sc.render.filepath = os.path.join(RD, "crust_r5_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    for ore, y in ROWY.items():
        snap(ore + "_frozen", SF.FC.iso_cam("C_%s_f" % ore, (FX, y, 0.1), 9.5, yaw=20))
        snap(ore + "_thawed", SF.FC.iso_cam("C_%s_t" % ore, (TX, y, 0.1), 9.5, yaw=20))
    snap("game", SF.FC.iso_cam("C_all", (0, 0, 0.1), 30), 1280, 720)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FC0.OUT, "PH_FrostCrust_r5_%s.blend" % VER))
    for ore, y in ROWY.items(): export(ore, keep[ore], FX, y)
