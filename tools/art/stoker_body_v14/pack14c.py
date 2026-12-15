# MOB-BODY-2 pack v3 (director 12-15 via Lead: robot back wall closed; pack about a third of its height higher, top a little above the shoulder line at the hood base).
# = pack14b + option HIGH3 (Chest bone, centre 1.255 m, +5.5 cm over HIGH2 = +8 cm over HIGHC); the salvage keeps a closed wall plate at the cut (sooted inside),
# a rag pad between that wall and the scrap board (stand-off, no hot steel on the coat), and a hood check: head turned +-60 and looking up/down 35.
# usage: blender -b BodyB_v03.blend --python pack14c.py -- <v14b rig.blend> <outdir> HIGH3
# MOB-BODY-2 pack v2 (Lead 12-15: worn high like a real backpack, plate lying on the coat with no gap, straps that reach the frame, rough low tie).
# Built from pack14 (option HIGHC geometry), then: board tilted to the coat's back slope and sunk 5 mm, Body B's own Straps_B hidden,
# new shoulder straps from the frame top over the shoulders, down the front and under the arms back to the frame's lower corners,
# a rope tied round the waist from the frame bottom. Straps + rope carry "no_measure" so run14.py measures the pack only.
# usage: blender -b BodyB_v03.blend --python pack14b.py -- <v14 rig.blend> <outdir> HIGH2
# (older header follows)
# MOB-BODY-2 (v14 copy of pack13; only CUT is used now, Lead picked it): the first heater = the salvaged upper body of the v14 stoker carried on the back, rough (scrap board, rope, Body B's straps).
#  FULL: the whole upper body as it comes off at the waist (chest tube + grille door + basket + head; arms torn off, shoulder bosses left as stubs),
#        grille facing back/out, on the Chest bone.
#  CUT:  salvage cut down: chest cavity + basket only, head, shoulders, neck, waist ball and the back half of the tube torn off,
#        on the Spine bone at the same spot as old option C (centre 1.07 m), for a direct compare.
# Measures: out from the coat, width, top vs the shoulder joint, how far it rises above the shoulders. Renders game camera + side + back 3/4.
# Saves pack_option_<OPT>.blend in the same form as PACK-3 (pack meshes bone-parented, camera "cam") so tools/art/pack_v11/pack4.py can run it.
# usage: blender -b BodyB_v03.blend --python pack13.py -- <v13 rig.blend> <outdir> <FULL|CUT>
import bpy, bmesh, math, sys, json, os, random
from mathutils import Vector, Matrix, Euler
A_ = sys.argv[sys.argv.index("--") + 1:]; RIG, OUT, OPT = A_[0], A_[1], A_[2]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects; random.seed(5)
def upd(): bpy.context.view_layer.update()
ARM = OB["Armature"]; BODY = OB["Body_B"]; STR = OB["Straps_B"]
if "Pack_A2b" in OB: bpy.data.objects.remove(OB["Pack_A2b"])
if ARM.animation_data: ARM.animation_data.action = None
for pb in ARM.pose.bones: pb.rotation_mode = "QUATERNION"; pb.rotation_quaternion = (1, 0, 0, 0); pb.location = (0, 0, 0)
upd()
def emat(n, c, r=0.7, metal=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; b.inputs["Metallic"].default_value = metal; return m
def pts(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
def back_y(x_, z_):
    dg = bpy.context.evaluated_depsgraph_get(); best = None
    for o in (BODY,):
        e = o.evaluated_get(dg); mi = o.matrix_world.inverted()
        ok, loc, nr, _ = e.ray_cast(mi @ Vector((x_, 1.5, z_)), (mi.to_3x3() @ Vector((0, -1, 0))).normalized())
        if ok:
            y = (o.matrix_world @ loc).y; best = y if best is None else max(best, y)
    return best
# HIGH (director 12-15 "stick on the upper body like a real backpack"): same cut-down salvage, between the shoulder blades on UpperChest, top 1 cm under the shoulder joint
CFG = {"FULL": dict(bone="Chest", ZB=0.93), "CUT": dict(bone="Spine", ZC=1.07), "HIGH": dict(bone="UpperChest", ZC=1.365 - 0.1875), "HIGHC": dict(bone="Chest", ZC=1.365 - 0.1875), "HIGH2": dict(bone="Chest", ZC=1.20), "HIGH3": dict(bone="Chest", ZC=1.255)}[OPT]
# ---------------------------------------------------------------- bring the salvage in from the v13 rig (rest pose as saved)
NAMES = ["chest", "grille_door", "basket", "embers", "fuel"] + (["head"] if OPT == "FULL" else [])
with bpy.data.libraries.load(RIG, link=False) as (src, dst): dst.objects = NAMES + ["root", "torso"]
ALL = {o.name.split(".")[0]: o for o in dst.objects}
for o in ALL.values(): sc.collection.objects.link(o)
sc.frame_set(1); upd()                                                   # evaluate the rig chain at rest (frame 1)
MW = {n: o.matrix_world.copy() for n, o in ALL.items()}
SAL = {n: ALL[n] for n in NAMES}
for n, o in SAL.items(): o.animation_data_clear(); o.parent = None; o.rotation_mode = "XYZ"; o.matrix_world = MW[n]
for n in ("torso", "root"): bpy.data.objects.remove(ALL[n], do_unlink=True)
upd()
for n in ("embers", "fuel"): SAL[n].parent = SAL["basket"]; SAL[n].matrix_parent_inverse = SAL["basket"].matrix_world.inverted()
for n in ("grille_door", "basket") + (("head",) if OPT == "FULL" else ()): SAL[n].parent = SAL["chest"]; SAL[n].matrix_parent_inverse = SAL["chest"].matrix_world.inverted()
upd()
CH = SAL["chest"]
# torn-off stubs: drop the parts the salvage lost (faces by rest-pose world position of the robot)
def cull(o, keep, cut_y=None):
    me = o.data; bm = bmesh.new(); bm.from_mesh(me); M = o.matrix_world
    if cut_y is not None:                                                # tear the tube across at robot y = cut_y (open torn edge, no cap)
        Mi = M.inverted(); co = Mi @ Vector((0, cut_y, 0)); no = (Mi.to_3x3().transposed().inverted() @ Vector((0, 1, 0))).normalized()
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no, clear_outer=True)
    dead = [f for f in bm.faces if not keep([M @ v.co for v in f.verts])]
    bmesh.ops.delete(bm, geom=dead, context="FACES"); bm.to_mesh(me); bm.free()
if OPT == "FULL":
    cull(CH, lambda P: all(p.z > 0.555 for p in P) and all(abs(p.x) < 0.172 for p in P))            # waist ball + funnel bottom torn; boss ends torn
else:
    YC = 0.0   # CUT and HIGH                                                                                             # back half of the tube torn off
    cull(CH, lambda P: all(0.57 < p.z < 0.842 for p in P) and all(abs(p.x) < 0.15 for p in P), cut_y=YC)
    for n in ("basket",):                                                                               # basket shortened to the cut (children follow)
        o = SAL[n]; o.matrix_world = Matrix.Translation(Vector((0, -0.042, 0))) @ Matrix.Translation(MW["basket"].translation) @ Matrix.Diagonal((1, 0.5, 1, 1)) @ Matrix.Translation(-MW["basket"].translation) @ o.matrix_world
    # v14b: the robot's back wall is closed, so the salvage keeps a wall plate where it was torn (sooted inside, faces the carrier's back)
    MB = {m.name.split(".")[0]: m for m in CH.data.materials if m}
    bw = bmesh.new(); g = bmesh.ops.create_cone(bw, cap_ends=True, cap_tris=False, segments=10, radius1=0.133, radius2=0.133, depth=0.012,
                                                matrix=Matrix.Translation(Vector((0, 0.006, 0.705))) @ Matrix.Rotation(math.pi / 2, 4, "X") @ Matrix.Rotation(math.pi / 10, 4, "Z"))
    mw_ = bpy.data.meshes.new("pk_wall_salv"); bw.to_mesh(mw_); bw.free(); WALL = bpy.data.objects.new("salv_wall", mw_); sc.collection.objects.link(WALL)
    mw_.materials.append(MB["m14_body"]); mw_.materials.append(MB["m12_soot"])
    for p in mw_.polygons: p.material_index = 1 if p.normal.y < -0.9 else 0
    WALL.parent = CH; WALL.matrix_parent_inverse = CH.matrix_world.inverted(); SAL["salv_wall"] = WALL
upd()
# ---------------------------------------------------------------- turn: grille faces out (+Y in Body B space), then place on the back
PARTS = [o for o in SAL.values()]
TURN = Matrix.Rotation(math.pi, 4, "Z")
for o in PARTS:
    if o.parent is None: o.matrix_world = TURN @ o.matrix_world
upd()
P = pts(PARTS); lo = Vector([min(p[i] for p in P) for i in range(3)]); hi = Vector([max(p[i] for p in P) for i in range(3)])
dz = (CFG["ZB"] - lo.z) if OPT == "FULL" else (CFG["ZC"] - (lo.z + hi.z) / 2)
CH.matrix_world = Matrix.Translation(Vector((-(lo.x + hi.x) / 2, 0, dz))) @ CH.matrix_world; upd()
for o in PARTS:
    if o is not CH and o.parent is None: o.matrix_world = Matrix.Translation(Vector((-(lo.x + hi.x) / 2, 0, dz))) @ o.matrix_world
upd()
STR.hide_render = True; STR.hide_viewport = True                         # Body B's own straps end in the air: replaced by the pack's straps below
steel = emat("pk_scrap", (0.07, 0.066, 0.062), 0.65, 0.5); rope = emat("pk_rope", (0.16, 0.13, 0.09), 0.95); strap = emat("pk_strap", (0.10, 0.095, 0.09), 0.9)
P = pts(PARTS); lo = Vector([min(p[i] for p in P) for i in range(3)]); hi = Vector([max(p[i] for p in P) for i in range(3)])
zc = (lo.z + hi.z) / 2; BH = 0.37; BW = 0.30
def newbox(n, size, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot); o = bpy.context.object; o.name = n; o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); o.data.materials.append(m); return o   # keep the board's own frame (Blender 5 applies loc+rot by default)
def seg(n, a, b, w, t, m):                                               # flat strip from a to b, wide side facing the body
    a, b = Vector(a), Vector(b); d = b - a; zax = d.normalized()
    xax = Vector((1, 0, 0)) - zax * zax.x
    if xax.length < 1e-4: xax = Vector((0, 1, 0)) - zax * zax.y
    xax.normalize(); yax = zax.cross(xax); R = Matrix((xax, yax, zax)).transposed().to_4x4()
    bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object; o.name = n
    o.data.transform(Matrix.Diagonal((w, t, d.length + t, 1))); o.matrix_world = Matrix.Translation((a + b) / 2) @ R
    o.data.materials.append(m); return o
RAG = 0.022                                                              # rag pad: stand-off between the salvage's wall and the scrap board
rag = newbox("pk_rag", (0.25, RAG, 0.28), (0.0, lo.y - RAG / 2, zc), emat("pk_rag", (0.13, 0.115, 0.095), 0.97))
bm_ = bmesh.new(); bm_.from_mesh(rag.data); bmesh.ops.subdivide_edges(bm_, edges=bm_.edges[:], cuts=4, use_grid_fill=True); random.seed(7)
for v in bm_.verts: v.co += Vector((random.uniform(-0.004, 0.004), random.uniform(-0.003, 0.003), random.uniform(-0.004, 0.004)))
bm_.to_mesh(rag.data); bm_.free()
board = newbox("pk_board", (BW, 0.016, BH), (0.006, lo.y - RAG - 0.008, zc), steel, rot=(0, math.radians(3), 0))
for sx in (-1, 1):                                                       # rope lashings salvage -> board
    for dzr in (-0.09, 0.09): seg("pk_rope", (sx * 0.15, lo.y - 0.004, zc + dzr * 1.4), (sx * 0.135, lo.y + 0.1, zc + dzr), 0.013, 0.013, rope)
    seg("pk_rope", (sx * 0.145, lo.y - 0.006, zc - 0.14), (sx * 0.145, lo.y - 0.006, zc + 0.14), 0.016, 0.016, rope)
FRAME = PARTS + [o for o in OB if o.name.startswith(("pk_board", "pk_rope", "pk_rag"))]
# ---- tilt to the coat's back slope (fit y = a + b z over the board area), then sink 5 mm
ZS = [zc + f * BH / 2 for f in (-0.9, -0.45, 0, 0.45, 0.9)]
YB = [max(y for y in (back_y(x_, z_) for x_ in (-0.1, 0.0, 0.1)) if y is not None) for z_ in ZS]
n_ = len(ZS); mz = sum(ZS) / n_; my = sum(YB) / n_; slope = sum((z - mz) * (y - my) for z, y in zip(ZS, YB)) / sum((z - mz) ** 2 for z in ZS)
TILT = -math.atan(slope); PIV = Vector((0, lo.y, zc))
Rt = Matrix.Translation(PIV) @ Matrix.Rotation(TILT, 4, "X") @ Matrix.Translation(-PIV)
for o in FRAME:
    if o.parent is None: o.matrix_world = Rt @ o.matrix_world
upd()
def gaps_grid():                                                           # coat gap under the board's coat-side face (+ = air, - = sunk in)
    M = board.matrix_world; G = []; at = board.data.attributes.get("coat_side")
    if at: P = [M @ v.co for v, a in zip(board.data.vertices, at.data) if a.value == 1]
    else: P = [M @ Vector((u * BW, -0.008, v * BH)) for u in (-0.45, -0.22, 0, 0.22, 0.45) for v in (-0.45, -0.22, 0, 0.22, 0.45)]
    for p in P:
        by = back_y(p.x, p.z)
        if by is not None: G.append(p.y - by)
    return G
G = gaps_grid(); G.sort(); DY = -(G[len(G) // 2] + 0.005)                    # median point sunk 5 mm
for o in FRAME:
    if o.parent is None: o.matrix_world = Matrix.Translation(Vector((0, DY, 0))) @ o.matrix_world
upd()
# ---- bend the scrap plate onto the coat: its coat-side face follows the coat 3 mm sunk in, the outer face 16 mm above it
bm = bmesh.new(); bm.from_mesh(board.data)
bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=6, use_grid_fill=True)
M = board.matrix_world; Mi = M.inverted(); CS = bm.verts.layers.int.new("coat_side")
for v in bm.verts: v[CS] = 1 if v.co.y < 0 else 0
for v in bm.verts:
    w = M @ v.co; by = back_y(w.x, w.z)
    if by is None: continue
    w.y = by - 0.003 + (0.016 if v.co.y > 0 else 0.0); v.co = Mi @ w
bm.to_mesh(board.data); bm.free(); upd(); G = gaps_grid()
REST_GAP = {"tilt_deg": round(math.degrees(TILT), 1), "board_gap_cm_most": round(max(G) * 100, 1), "board_sunk_cm_most": round(-min(G) * 100, 1),
            "board_points_with_air_over_5mm": sum(1 for g in G if g > 0.005), "board_points": len(G)}
print("RESTGAP", REST_GAP)
# ---- shoulder straps: frame top -> over the shoulder -> down the front -> under the arm -> frame bottom corner, laid on the coat
def surf(c, d, off=0.012, r0=0.33):                                        # outermost coat surface along d, cast inward from r0 outside c, lifted off
    dg = bpy.context.evaluated_depsgraph_get(); e = BODY.evaluated_get(dg); mi = BODY.matrix_world.inverted(); d = Vector(d).normalized()
    ok, loc, nr, _ = e.ray_cast(mi @ (Vector(c) + d * r0), (mi.to_3x3() @ -d).normalized(), distance=r0)
    if not ok: return None
    return BODY.matrix_world @ loc + Vector(d).normalized() * off
M = board.matrix_world; EXTRA = []
for sx in (-1, 1):
    top = M @ Vector((sx * 0.085, 0.0, BH / 2 - 0.02)); bot = M @ Vector((sx * 0.13, 0.0, -BH / 2 + 0.03))
    C1 = Vector((sx * 0.155, 0.0, 1.27)); chain = [top]
    for th in (55, 75, 95, 115, 140, 165, 190, 205):
        t = math.radians(th); p = surf(C1, (0, math.cos(t), math.sin(t)))
        if p is not None and (th > 60 or p.z > top.z): chain.append(p)
    C2 = Vector((0.0, 0.0, bot.z + 0.02))
    for ph in (35, 60, 85, 110, 135):
        f = math.radians(ph); p = surf(C2, (sx * math.sin(f), -math.cos(f), 0))
        if p is not None: chain.append(p)
    chain.append(bot)
    for k, (p, q) in enumerate(zip(chain[:-1], chain[1:])): EXTRA.append(seg("pk_strap", p, q, 0.045, 0.008, strap))
    EXTRA.append(seg("pk_strap", top + (M.to_3x3() @ Vector((0, 0, -0.03))), top + (M.to_3x3() @ Vector((0, 0, 0.02))), 0.05, 0.02, steel))   # anchor plate at the top
    EXTRA.append(seg("pk_strap", bot + (M.to_3x3() @ Vector((0, 0, -0.02))), bot + (M.to_3x3() @ Vector((0, 0, 0.03))), 0.05, 0.02, steel))   # anchor plate at the bottom
# ---- rough rope tied round the waist from the frame bottom (salvaged, tied on)
ROPE = []; zr = (M @ Vector((0, 0, -BH / 2 + 0.05))).z; C3 = Vector((0, 0, zr)); ring = []
for k in range(14):
    f = 2 * math.pi * k / 14; p = surf(C3, (math.sin(f), math.cos(f), 0), 0.01)
    if p is not None: ring.append(p)
bb = [M @ Vector((sx * BW / 2, 0.01, -BH / 2 + 0.05)) for sx in (1, -1)]
ring = [p for p in ring if p.y < bb[0].y - 0.02]                           # the coat part of the loop, then across the frame back
ring.sort(key=lambda p: math.atan2(p.x, -p.y))
loop = [bb[1]] + ring + [bb[0]]
for p, q in zip(loop[:-1], loop[1:]): ROPE.append(seg("pk_tie", p, q, 0.014, 0.014, rope))
ROPE.append(seg("pk_tie", bb[0], bb[1] + Vector((0, 0.008, 0)), 0.014, 0.014, rope))
for o in EXTRA + ROPE: o["no_measure"] = 1
upd()
# skinned with the coat's own weights (plate, straps, waist rope follow the coat); the salvage + its lashings stay rigid on the Chest bone
def skin(o):
    mw = o.matrix_world.copy(); o.parent = ARM; o.parent_type = "OBJECT"; upd(); o.matrix_world = mw; upd()
    for vg in BODY.vertex_groups: o.vertex_groups.new(name=vg.name)
    dt = o.modifiers.new("dt", "DATA_TRANSFER"); dt.object = BODY; dt.use_vert_data = True; dt.data_types_verts = {"VGROUP_WEIGHTS"}
    dt.vert_mapping = "POLYINTERP_NEAREST"; dt.layers_vgroup_select_src = "ALL"; dt.layers_vgroup_select_dst = "NAME"
    with bpy.context.temp_override(object=o, active_object=o, selected_objects=[o]): bpy.ops.object.modifier_apply(modifier="dt")
    am = o.modifiers.new("arm", "ARMATURE"); am.object = ARM; o["skinned"] = 1
for o in [board] + EXTRA + ROPE:
    skin(o)
for o in FRAME:
    if o.parent is None and o is not board:
        mw = o.matrix_world.copy(); o.parent = ARM; o.parent_type = "BONE"; o.parent_bone = CFG["bone"]; upd(); o.matrix_world = mw
upd()
NEW = FRAME
print('SKINNED', [o.name for o in OB if o.get('skinned')][:3], len(board.vertex_groups))
# ---------------------------------------------------------------- numbers (standing)
P0 = pts(NEW); ymax = max(p.y for p in P0); coat_c = back_y(0.0, zc)
sh = max((ARM.matrix_world @ ARM.pose.bones[b].head).z for b in ("Left_UpperArm", "Right_UpperArm"))
neck = (ARM.matrix_world @ ARM.pose.bones["Neck"].head).z; headb = (ARM.matrix_world @ ARM.pose.bones["Head"].head).z
top = max(p.z for p in P0)
# ---- hood check: head turned and tilted; signed distance coat -> salvage points (- = the hood would sink into the pack)
from mathutils.bvhtree import BVHTree
SALP = [o for o in PARTS if o.type == "MESH"]
def hood_clear():
    dg = bpy.context.evaluated_depsgraph_get(); e = BODY.evaluated_get(dg); me = e.to_mesh()
    V = [BODY.matrix_world @ v.co for v in me.vertices]; bv = BVHTree.FromPolygons(V, [tuple(p.vertices) for p in me.polygons]); e.to_mesh_clear()
    best = 9.0
    for o in SALP:
        e2 = o.evaluated_get(dg); m2 = e2.to_mesh()
        for v in m2.vertices:
            p = o.matrix_world @ v.co
            if p.z < 1.36: continue                                         # only the pack's top band can meet the hood
            loc, nr, _, d = bv.find_nearest(p)
            if loc is None: continue
            best = min(best, d if (p - loc).dot(nr) > 0 else -d)
        e2.to_mesh_clear()
    return round(best * 100, 1)
HOOD = {}
for nm, rx, ry, rz in (("rest", 0, 0, 0), ("look_up", -35, 0, 0), ("look_down", 35, 0, 0), ("turn_L", 0, 60, 0), ("turn_R", 0, -60, 0), ("up_turn_L", -35, 60, 0), ("up_turn_R", -35, -60, 0), ("tilt_L", 0, 0, 30), ("tilt_R", 0, 0, -30)):
    for bn, f in (("Neck", 0.4), ("Head", 0.6)):
        pb = ARM.pose.bones[bn]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (math.radians(rx * f), math.radians(ry * f), math.radians(rz * f))
    upd(); HOOD[nm] = hood_clear()
    HOOD[nm + "_x"] = rx
for bn in ("Neck", "Head"): ARM.pose.bones[bn].rotation_euler = (0, 0, 0)
upd(); print("HOOD cm (coat to pack, + = clear)", {k: v for k, v in HOOD.items() if not k.endswith("_x")})
INFO = {"hood_clearance_cm": {k: v for k, v in HOOD.items() if not k.endswith("_x")}, "rest_gap": REST_GAP, "option": OPT, "bone": CFG["bone"], "out_from_coat_cm": round((ymax - coat_c) * 100, 1),
        "width_cm": round((max(p.x for p in P0) - min(p.x for p in P0)) * 100, 1), "height_cm": round((top - min(p.z for p in P0)) * 100, 1),
        "top_m": round(top, 3), "bottom_m": round(min(p.z for p in P0), 3), "top_above_shoulder_joint_cm": round((top - sh) * 100, 1),
        "top_above_head_bone_cm": round((top - headb) * 100, 1), "shoulder_joint_m": round(sh, 3), "neck_m": round(neck, 3),
        "salvage_tris": sum(len(p.vertices) - 2 for o in PARTS for p in o.data.polygons)}
print("INFO", json.dumps(INFO)); json.dump(INFO, open(f"{OUT}/info_{OPT}.json", "w"), indent=1)
# ---------------------------------------------------------------- scene + shots
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.65, 0.7, 1)
bpy.ops.mesh.primitive_plane_add(size=60); bpy.context.object.data.materials.append(emat("snow", (0.8, 0.82, 0.86), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 2.5; su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(55), 0, math.radians(200))
cd = bpy.data.cameras.new("cam"); cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "AgX"
sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
def game():
    cd.sensor_fit = "VERTICAL"; cd.lens_unit = "FOV"; cd.angle = math.radians(70)
    cam.location = (-0.45, 2.27, 1.95); cam.rotation_euler = (math.radians(90 - 11), 0, math.radians(180)); sc.render.resolution_x, sc.render.resolution_y = 1280, 720
game(); sc.render.filepath = f"{OUT}/{OPT}_game.jpg"; bpy.ops.render.render(write_still=True); print("SHOT game")
cd.sensor_fit = "AUTO"; cd.lens_unit = "MILLIMETERS"; cd.lens = 50; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
for n, loc, tgt in (("side", (2.6, 0.12, 1.1), (0, 0.05, 1.05)), ("back34", (1.2, 1.9, 1.55), (0, 0.15, 1.12))):
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = f"{OUT}/{OPT}_{n}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", n)
bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/pack_option_{OPT}.blend", compress=True); print("DONE")
