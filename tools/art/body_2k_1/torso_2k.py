# BODY-2K-1 upper torso: grows out of the head's neck (one welded mesh). Neck base ring (8) -> trapezius / throat-pit
# ring (16) -> collarbone + shoulder-top ring (16) -> armpit / chest ring (16) -> chest cut ring (16) at z 1.28, whose
# shape is read from the v03 torso so the rest of the v03 body meets it. Arm sockets are capped (arms still v03).
# Hand-placed points, half ring = front centre (0) .. back centre (8), mirrored. World space, faces -y, v03 proportions.
import bpy, bmesh, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree

CUTZ = 1.28
R1 = [(0, -0.060, 1.474), (0.030, -0.064, 1.480), (0.068, -0.056, 1.489), (0.098, -0.034, 1.500), (0.110, 0.002, 1.505),   # throat pit, clavicle heads,
      (0.098, 0.034, 1.500), (0.068, 0.052, 1.500), (0.034, 0.062, 1.502), (0, 0.064, 1.505)]                              # trapezius over the top, back of neck
R2 = [(0, -0.088, 1.432), (0.042, -0.094, 1.452), (0.092, -0.086, 1.462), (0.170, -0.054, 1.474), (0.188, -0.004, 1.492),  # sternum top, collarbone ridge,
      (0.172, 0.050, 1.474), (0.104, 0.078, 1.458), (0.052, 0.088, 1.462), (0, 0.084, 1.466)]                              # shoulder top, scapula, spine
R2B = [(0, -0.122, 1.408), (0.050, -0.123, 1.410), (0.108, -0.116, 1.418), (0.176, -0.062, 1.434), (0.188, -0.004, 1.440), # upper chest: flat pec plane
       (0.178, 0.056, 1.434), (0.120, 0.094, 1.425), (0.058, 0.104, 1.425), (0, 0.098, 1.428)]                             # shoulder blades
R3 = [(0, -0.146, 1.366), (0.052, -0.147, 1.366), (0.118, -0.134, 1.362), (0.178, -0.062, 1.390), (0.184, -0.004, 1.386),  # chest, pec, front armpit fold,
      (0.178, 0.056, 1.392), (0.126, 0.106, 1.382), (0.062, 0.116, 1.382), (0, 0.110, 1.382)]                              # armpit, back fold, lat, spine
SOCKET = [(2, 3), (2, 4), (2, 5), (3, 5), (4, 5), (4, 4), (4, 3), (3, 3)]   # (ring, index) round the capped arm socket, in order
SHARP = [((2, 1), (2, 2)), ((2, 2), (2, 3))]                    # collarbone ridge only

def full(half):
    """half ring 0..8 -> full ring of 16 (front centre, character-left side, back centre, right side)."""
    return [Vector(p) for p in half] + [Vector((-x, y, z)) for (x, y, z) in reversed(half[1:-1])]

def cut_ring(torso_ob, n_half=9):
    """Ring at CUTZ read from the v03 torso, at the same angles as R3's points (so the v03 body meets it)."""
    dg = bpy.context.evaluated_depsgraph_get(); ev = torso_ob.evaluated_get(dg)
    bm = bmesh.new(); bm.from_mesh(ev.to_mesh()); bm.transform(torso_ob.matrix_world); bvh = BVHTree.FromBMesh(bm); bm.free(); ev.to_mesh_clear()
    c = Vector((0, -0.015, CUTZ)); out = []
    for (x, y, z) in R3:
        d = Vector((x, y - c.y, 0)).normalized(); hit = None
        for r in (0.35,):
            h = bvh.ray_cast(c + d * r, -d, r)
            hit = h[0]
        out.append((abs(hit.x) if x > 0 else 0.0, hit.y, CUTZ) if hit else (x, y, CUTZ))
    return out

def attach(head_ob, torso_v03):
    """Weld the upper torso onto the head mesh: remove the neck cap, bridge the neck base ring (z 1.515) outward and down."""
    bm = bmesh.new(); bm.from_mesh(head_ob.data); bm.verts.ensure_lookup_table()
    capf = min((f for f in bm.faces if len(f.verts) == 8), key=lambda f: f.calc_center_median().z)   # the neck cap (8-gon)
    base = list(capf.verts)
    for v in base: v.co.z = 1.515                                       # keep the neck base level (the snap may have moved the front)
    bmesh.ops.delete(bm, geom=[capf], context="FACES_ONLY")
    ang = lambda p: math.atan2(p.x, -(p.y + 0.0))                       # 0 = front, + = character left
    base.sort(key=lambda v: ang(v.co) % (2 * math.pi))                  # front centre first, going round the left side
    rings = [base]
    for half in (R1, R2, R2B, R3, cut_ring(torso_v03)):
        rings.append([bm.verts.new(p) for p in full(half)])
    # neck base (8) -> R1 (16): each base edge fans into two R1 edges
    r0, r1 = rings[0], rings[1]
    for j in range(8):
        bm.faces.new((r0[j], r0[(j + 1) % 8], r1[(2 * j + 2) % 16], r1[2 * j + 1], r1[2 * j]))
    hole = set()
    for sd in (1, -1):
        for (ri, i) in SOCKET:
            hole.add((ri, i if sd > 0 else (16 - i) % 16))
    def socket_face(ra, j):
        k = (j + 1) % 16
        return {(ra, j), (ra, k), (ra + 1, j), (ra + 1, k)} <= hole
    for ri in (1, 2, 3, 4):
        a, b = rings[ri], rings[ri + 1]
        for j in range(16):
            if socket_face(ri, j): continue
            bm.faces.new((a[j], a[(j + 1) % 16], b[(j + 1) % 16], b[j]))
    for sd in (1, -1):                                                  # cap each arm socket (the v03 arm plugs in here for now)
        bm.faces.new([rings[ri][i if sd > 0 else (16 - i) % 16] for (ri, i) in (SOCKET if sd > 0 else list(reversed(SOCKET)))])
    bm.edges.ensure_lookup_table()
    for (ra, ia), (rb, ib) in SHARP:
        for sd in (1, -1):
            f = lambda i: i if sd > 0 else (16 - i) % 16
            e = bm.edges.get((rings[ra][f(ia)], rings[rb][f(ib)]))
            if e: e.smooth = False
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces: f.smooth = True
    neck = set(rings[0]) | set(rings[1])                                # skin shows only at the neck: smooth there
    for f in bm.faces:                                                  # chest, shoulders, back: flat planes like the v03 body (under-suit panels)
        if any(v in rings[2] or v in rings[3] or v in rings[4] or v in rings[5] for v in f.verts) and not all(v in neck for v in f.verts):
            if not any(v in rings[0] for v in f.verts): f.smooth = False
    bm.to_mesh(head_ob.data); bm.free()
    return head_ob

def cut_v03_torso(torso_ob):
    """Show the v03 torso only below the chest line (the new upper torso replaces it above)."""
    bm = bmesh.new(); bm.from_mesh(torso_ob.data); bm.transform(torso_ob.matrix_world)
    r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, CUTZ), plane_no=(0, 0, 1), clear_outer=True)
    bm.transform(torso_ob.matrix_world.inverted()); bm.to_mesh(torso_ob.data); bm.free()
    for m in list(torso_ob.modifiers):
        if m.type == "ARMATURE": torso_ob.modifiers.remove(m)
