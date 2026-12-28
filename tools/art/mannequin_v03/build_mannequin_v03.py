# MANNEQUIN-3: Mannequin_v02 -> v03. New mitten hands that can make a fist (palm + 3-segment finger block + 3-segment thumb
# set apart), a shoulder loop (mid upper arm + vertical chest loop near the armpit), a hip loop (top of the thigh).
# Same zone marks (15 material slots + vertex groups). One closed mesh, 1.80 m, T-pose, flat grey.
# blender -b <v01>/Mannequin_v02.blend --python build_mannequin_v03.py -- <out_dir>
import bpy, bmesh, os, sys, math
from mathutils import Vector, Matrix

OUT = sys.argv[sys.argv.index("--") + 1]
os.makedirs(os.path.join(OUT, "review"), exist_ok=True)
bpy.context.preferences.filepaths.save_version = 0
sc = bpy.context.scene
body = bpy.data.objects["Mannequin_v02"]
for o in list(bpy.data.objects):
    if o is not body: bpy.data.objects.remove(o)
body.name = body.data.name = "Mannequin_v03"

WRIST, ELBOW_X = 0.738, 0.4908
bm = bmesh.new(); bm.from_mesh(body.data)

# ---------------------------------------------------------------- loops
def bisect(co, no, pick):
    geom = [f for f in bm.faces if pick(f.calc_center_median())]
    g = list({e for f in geom for e in f.edges}) + list({v for f in geom for v in f.verts}) + geom
    bmesh.ops.bisect_plane(bm, geom=g, plane_co=co, plane_no=no)
for s in (1, -1):
    bisect(Vector((s * 0.34, 0, 0)), Vector((1, 0, 0)), lambda c, s=s: c.z > 1.25 and 0.25 < s * c.x < 0.46)       # mid upper arm
    bisect(Vector((s * 0.14, 0, 0)), Vector((1, 0, 0)), lambda c, s=s: 1.03 < c.z < 1.52 and 0.0 < s * c.x < 0.205) # chest/back near the armpit
    bisect(Vector((0, 0, 0.83)), Vector((0, 0, 1)), lambda c, s=s: 0.54 < c.z < 0.925 and s * c.x > 0)              # top of the thigh

# ---------------------------------------------------------------- hands
def ring_pts(cen, u, v, W, T, n=8, e=0.5):
    pts = []
    for k in range(n):
        t = 2 * math.pi * k / n; c, s = math.cos(t), math.sin(t)
        pts.append(cen + u * (W / 2 * math.copysign(abs(c) ** e, c)) + v * (T / 2 * math.copysign(abs(s) ** e, s)))
    return pts
def quads(A, B):
    n = len(A)
    for i in range(n):
        bm.faces.new((A[i], A[(i + 1) % n], B[(i + 1) % n], B[i]))
HAND_INFO = {}
for s in (1, -1):
    hand = [f for f in bm.faces if s * f.calc_center_median().x > WRIST and f.calc_center_median().z > 1.25]
    hv = {v for f in hand for v in f.verts}
    ring = [v for v in hv if any(f not in hand for f in v.link_faces)]
    assert len(ring) == 4, len(ring)
    elbow = [v.co for v in bm.verts if abs(s * v.co.x - ELBOW_X) < 0.002 and v.co.z > 1.25]
    wc = sum((v.co for v in ring), Vector()) / 4
    ec = sum(elbow, Vector()) / len(elbow)
    a = (wc - ec).normalized()
    v_ = (Vector((0, 0, 1)) - a * a.z).normalized()
    u = Vector((0, -1, 0)); u = (u - a * u.dot(a) - v_ * u.dot(v_)).normalized()      # forward (thumb side)
    bmesh.ops.delete(bm, geom=[x for x in hv if x not in ring], context="VERTS")
    # diamond order: front(+u), top(+v), back(-u), bottom(-v)
    D = [max(ring, key=lambda x: (x.co - wc).dot(u)), max(ring, key=lambda x: (x.co - wc).dot(v_)),
         min(ring, key=lambda x: (x.co - wc).dot(u)), min(ring, key=lambda x: (x.co - wc).dot(v_))]
    assert len(set(D)) == 4
    # rings: (distance from wrist, width, thickness, centre drop)
    spec = [(0.025, 0.074, 0.046, 0.000),   # R1 palm heel
            (0.060, 0.094, 0.044, -0.002),  # R2 mid palm
            (0.100, 0.094, 0.036, -0.004),  # R3 knuckle loop
            (0.145, 0.088, 0.027, -0.006),  # R4 middle loop
            (0.173, 0.084, 0.024, -0.007),  # R5 tip loop
            (0.195, 0.078, 0.020, -0.008)]  # R6 finger end
    R = [[bm.verts.new(p) for p in ring_pts(wc + a * d + v_ * dz, u, v_, W, T)] for d, W, T, dz in spec]
    R1 = R[0]
    for k in range(4):                      # diamond (4) -> R1 (8)
        d0, d1 = D[k], D[(k + 1) % 4]; r0, r1, r2 = R1[2 * k], R1[2 * k + 1], R1[(2 * k + 2) % 8]
        bm.faces.new((d0, r0, r1)); bm.faces.new((d0, r1, d1)); bm.faces.new((d1, r1, r2))
    R2 = R[1]
    for i in range(8):                      # R1 -> R2, leaving the two front quads open for the thumb
        if i in (7, 0): continue
        bm.faces.new((R1[i], R1[(i + 1) % 8], R2[(i + 1) % 8], R2[i]))
    for A, B in zip(R[1:-1], R[2:]): quads(A, B)
    tip = bm.verts.new(wc + a * 0.203 + v_ * -0.008)
    for i in range(8): bm.faces.new((R[-1][i], R[-1][(i + 1) % 8], tip))
    # thumb: base loop of the open front, 3 segments out, forward + outward + a little down, set apart from the palm
    base = [R1[7], R1[0], R1[1], R2[1], R2[0], R2[7]]
    bc = sum((x.co for x in base), Vector()) / 6
    td = (u * 0.80 + a * 0.50 - v_ * 0.25).normalized()
    tspec = [(0.022, 0.034, 0.028), (0.052, 0.028, 0.024), (0.080, 0.024, 0.021), (0.100, 0.020, 0.017)]   # dist, width, thick
    tv = (v_ - td * v_.dot(td)).normalized(); tu = td.cross(tv)
    prev = base; TH = []
    for d, W, T in tspec:
        cen = bc + td * d
        cur = []
        for x in base:
            off = x.co - bc; off -= td * off.dot(td)
            ang = math.atan2(off.dot(tv), off.dot(tu))
            cur.append(bm.verts.new(cen + tu * (W / 2 * math.cos(ang)) + tv * (T / 2 * math.sin(ang))))
        quads(prev, cur); prev = cur; TH.append(cur)
    ttip = bm.verts.new(bc + td * 0.110)
    for i in range(6): bm.faces.new((prev[i], prev[(i + 1) % 6], ttip))
    HAND_INFO[s] = dict(a=a, u=u, v=v_, wc=wc, rings=R, tip=tip, thumb=TH, ttip=ttip)

bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
# checks
bm.verts.ensure_lookup_table()
seen, islands = set(), 0
for v0 in bm.verts:
    if v0 in seen: continue
    islands += 1; st = [v0]; seen.add(v0)
    while st:
        x = st.pop()
        for e in x.link_edges:
            y = e.other_vert(x)
            if y not in seen: seen.add(y); st.append(y)
open_e = sum(1 for e in bm.edges if e.is_boundary); nonman = sum(1 for e in bm.edges if not e.is_manifold)
tris = sum(len(f.verts) - 2 for f in bm.faces)
bm.to_mesh(body.data); bm.free()
for p in body.data.polygons: p.use_smooth = False
zs = [v.co.z for v in body.data.vertices]
stats = f"verts {len(body.data.vertices)}, tris {tris}, islands {islands}, open edges {open_e}, non-manifold edges {nonman}, height {max(zs) - min(zs):.3f} m"
print("STATS", stats)

# ---------------------------------------------------------------- zones (same cut lines as mark_zones_v02.py)
NECK_HALF = 0.085
NECK, WAIST, CROTCH, KNEE, ANKLE = 1.495, 1.03, 0.925, 0.48, 0.139
SHOULDER, ELBOW = 0.205, 0.491
def zone(c):
    ax, side = abs(c.x), ("_L" if c.x > 0 else "_R")
    if c.z > 1.25 and ax > SHOULDER:
        return ("Hand" if ax > WRIST else "ForeArm" if ax > ELBOW else "UpperArm") + side
    if c.z > NECK and ax < NECK_HALF: return "Head"
    if c.z > WAIST: return "Torso"
    if c.z > CROTCH: return "Hips"
    if c.z > KNEE: return "UpperLeg" + side
    if c.z > ANKLE: return "LowerLeg" + side
    return "Foot" + side
ZONES = ["Head", "Torso", "Hips"] + [z + s for z in ("UpperArm", "ForeArm", "Hand", "UpperLeg", "LowerLeg", "Foot") for s in ("_L", "_R")]
grey = body.data.materials[0]
body.data.materials.clear()
for z in ZONES:
    m = grey.copy(); m.name = "Zone_" + z; body.data.materials.append(m)
for g in list(body.vertex_groups): body.vertex_groups.remove(g)
groups = {z: body.vertex_groups.new(name=z) for z in ZONES}
count = {z: 0 for z in ZONES}
for p in body.data.polygons:
    z = zone(p.center); p.material_index = ZONES.index(z); count[z] += 1
    groups[z].add(list(p.vertices), 1.0, "REPLACE")
print("ZONES", count)

# ---------------------------------------------------------------- export + save
bpy.ops.object.select_all(action="DESELECT"); body.select_set(True); bpy.context.view_layer.objects.active = body
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Mannequin_v03.fbx"), use_selection=True, object_types={"MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                         mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
bpy.ops.wm.obj_export(filepath=os.path.join(OUT, "Mannequin_v03.obj"), export_selected_objects=True, forward_axis="NEGATIVE_Z", up_axis="Y")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Mannequin_v03.blend"))
with open(os.path.join(OUT, "mesh_report.txt"), "w") as f:
    f.write(stats + "\n\nzone faces:\n" + "\n".join(f"{i:2d} Zone_{z}: {count[z]}" for i, z in enumerate(ZONES)) + "\n")

# ---------------------------------------------------------------- stills
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30))); bpy.context.object.data.energy = 1.5
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x = sc.render.resolution_y = 1100
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"
cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, az, t, scale, el=0):
    a, e = math.radians(az), math.radians(el)
    d = Vector((math.sin(a) * math.cos(e), -math.cos(a) * math.cos(e), math.sin(e)))
    cam.location = t + d * 10; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cd.ortho_scale = scale
    sc.render.filepath = os.path.join(OUT, "review", name + ".png"); bpy.ops.render.render(write_still=True)
cols = [(0.9, 0.75, 0.1), (0.15, 0.4, 0.85), (0.5, 0.2, 0.7), (0.85, 0.15, 0.15), (0.95, 0.5, 0.1),
        (0.1, 0.6, 0.25), (0.45, 0.85, 0.2), (0.95, 0.9, 0.2), (0.55, 0.45, 0.1), (0.1, 0.65, 0.7), (0.4, 0.85, 0.95),
        (0.8, 0.2, 0.55), (0.95, 0.55, 0.8), (0.25, 0.25, 0.25), (0.6, 0.6, 0.6)]
def colour(on):
    for z, c in zip(ZONES, cols):
        bpy.data.materials["Zone_" + z].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*(c if on else (0.42, 0.43, 0.45)), 1)
C = Vector((0, 0, 0.95))
shot("front", 0, C, 2.3); shot("side", 90, C, 2.3); shot("back", 180, C, 2.3); shot("three_quarter", 40, C, 2.3)
colour(True); shot("zones_front", 0, C, 2.3); shot("zones_34", 40, C, 2.3); colour(False)
H = HAND_INFO[1]; hc = H["wc"] + H["a"] * 0.1
shot("hand_open_top", 0, hc, 0.36, el=89); shot("hand_open_front", 0, hc, 0.36); shot("hand_open_34", 35, hc, 0.36, el=25)
shot("shoulder_hip_34", 35, Vector((0.12, 0, 1.15)), 0.9, el=10)

# curl test on a copy of the left hand: finger block bent at the knuckle, middle and tip loops round a 4 cm grip
cur = body.copy(); cur.data = body.data.copy(); sc.collection.objects.link(cur); body.hide_render = True
me = cur.data; P = [v.co.copy() for v in me.vertices]; P0 = [x.copy() for x in P]
a, u, v_ = H["a"], H["u"], H["v"]; axis = v_.cross(a).normalized()
def dist(p): return (p - H["wc"]).dot(a)
def lateral(p): return abs((p - H["wc"]).dot(u))
hand_idx = [i for i, p in enumerate(P) if p.x > WRIST - 0.01 and p.z > 1.2]
thumb_set = set()
for i in hand_idx:
    if (P[i] - H["wc"]).dot(u) > 0.05: thumb_set.add(i)
JOINTS = [(0.100, 70), (0.145, 90), (0.173, 50)]     # knuckle, middle, tip loops: degrees
for jd, ang in JOINTS:
    ring = [i for i in hand_idx if i not in thumb_set and abs(dist(P0[i]) - jd) < 0.004]
    piv = sum((P[i] for i in ring), Vector()) / len(ring)
    for i in hand_idx:
        if i in thumb_set: continue
        dd = dist(P0[i])
        if dd > jd + 0.004: f = 1.0
        elif abs(dd - jd) <= 0.004: f = 0.5
        else: continue
        P[i] = piv + Matrix.Rotation(math.radians(ang * f), 3, axis) @ (P[i] - piv)
# thumb swings down over the grip
for i in thumb_set:
    P[i] = H["wc"] + a * 0.04 + Matrix.Rotation(math.radians(30), 3, a) @ (P[i] - (H["wc"] + a * 0.04))
for i, p in enumerate(P): me.vertices[i].co = p
palm_pt = H["wc"] + a * 0.075 - v_ * 0.024
mid = [P[i] for i in hand_idx if i not in thumb_set and 0.14 < dist(P0[i]) < 0.18]
mid_c = sum(mid, Vector()) / len(mid)
grip_c = (palm_pt + mid_c) / 2; grip_c -= u * (grip_c - H["wc"]).dot(u)
bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.020, depth=0.16, location=grip_c)
g = bpy.context.object; g.rotation_euler = u.to_track_quat("Z", "Y").to_euler()
gm = bpy.data.materials.new("grip"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.75, 0.35, 0.1, 1); g.data.materials.append(gm)
bpy.context.view_layer.update()
# how close the curled finger block comes to the grip surface (inner side)
fin = [cur.matrix_world @ me.vertices[i].co for i in hand_idx if i not in thumb_set and dist(P0[i]) > 0.10]
def to_axis(p):
    q = p - grip_c; q -= u * q.dot(u); return q.length - 0.020
gaps = [to_axis(p) for p in fin]
print(f"CURL min surface distance {min(gaps) * 1000:.1f} mm, finger verts within 15 mm of the grip: {sum(1 for x in gaps if x < 0.015)}/{len(gaps)}")
gc = grip_c
shot("hand_fist_front", 0, gc + a * 0.02, 0.30); shot("hand_fist_34", 35, gc + a * 0.02, 0.30, el=20); shot("hand_fist_below", 0, gc, 0.30, el=-70)
with open(os.path.join(OUT, "mesh_report.txt"), "a") as f:
    f.write(f"\ncurl test (still only, not in the file): finger block bent 70/90/50 deg at the knuckle/middle/tip loops round a 4 cm grip; "
            f"closest finger surface {min(gaps) * 1000:.1f} mm from the grip, {sum(1 for x in gaps if x < 0.015)}/{len(gaps)} finger verts within 15 mm\n")
print("DONE")
