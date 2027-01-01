# BODY-2K-1 head: hand-designed loop head for the PS2 style. Rings follow feature lines (neck, jaw, chin, mouth,
# nose base, nose, eyes, brow, forehead, crown); features placed per ring and angle. Ears are separate closed shells.
# import: build_head(collection) -> object in world space, v03 scale (crown 1.80 m, faces -y).
import bpy, bmesh, math
from mathutils import Vector

ANG = [0, 6, 14, 26, 40, 58, 80, 100, 125, 152, 180]      # degrees from the front, one half; dense at the face
#        zF     zB     w      yF      yB     p
RINGS = [(1.515, 1.515, .060, -.056, .052, .85),  # 0 neck base
         (1.548, 1.548, .057, -.060, .050, .85),  # 1 NECK RING: level, gear collars seat here
         (1.568, 1.578, .058, -.064, .054, .85),  # 2 throat / under jaw
         (1.582, 1.606, .054, -.090, .062, .85),  # 3 chin bottom / jaw line
         (1.598, 1.628, .057, -.098, .068, .85),  # 4 chin
         (1.612, 1.645, .061, -.099, .073, .82),  # 5 lower lip
         (1.620, 1.655, .064, -.100, .076, .8),   # 6 mouth line
         (1.630, 1.665, .068, -.102, .078, .8),   # 7 upper lip
         (1.641, 1.675, .070, -.104, .080, .8),   # 8 nose base
         (1.656, 1.688, .072, -.104, .081, .8),   # 9 nose tip / cheek
         (1.672, 1.700, .074, -.104, .082, .8),   # 10 under the eyes
         (1.688, 1.712, .075, -.105, .082, .82),  # 11 eyes
         (1.708, 1.728, .075, -.114, .082, .82),  # 12 brow
         (1.744, 1.744, .074, -.114, .078, .85),  # 13 CAP LINE: level ring, helmet rim / wrap edge sits here
         (1.770, 1.774, .067, -.106, .068, .9),   # 14 upper forehead
         (1.792, 1.790, .049, -.076, .046, 1.0)]  # 15 crown ring
TOP = (0.0, -0.012, 1.803)
# feature offsets: (ring, angle) -> (x scale, dy, dz)
FEAT = {(9, 0): (1, -.027, 0), (9, 6): (1, -.022, 0), (9, 14): (1, -.010, 0),      # nose tip, wings
        (8, 0): (1, -.016, 0), (8, 6): (1, -.013, 0), (8, 14): (1, -.007, 0),      # under the nose
        (10, 0): (1, -.019, 0), (10, 6): (1, -.012, 0), (10, 26): (1, .006, 0),                            # nose ridge
        (11, 0): (1, -.014, 0), (11, 6): (1, -.008, 0), (11, 14): (1, .008, 0),    # bridge
        (11, 26): (1, .017, 0), (11, 40): (1, .010, 0),                            # eye sockets
        (12, 0): (1, .000, 0), (12, 14): (1, -.005, 0), (12, 26): (1, -.006, .002), (12, 40): (1, -.003, 0),   # brow
        (7, 0): (1, -.004, 0), (7, 6): (1, -.004, 0), (7, 14): (1, -.003, 0),      # upper lip
        (6, 0): (1, .003, 0), (6, 6): (1, .003, 0), (6, 14): (1, .002, 0), (6, 26): (1, .005, 0),                                                     # mouth corner
        (5, 0): (1, -.003, 0), (5, 6): (1, -.003, 0), (5, 14): (1, -.002, 0),      # lower lip
        (4, 0): (1, -.014, 0), (4, 6): (1, -.011, 0), (4, 14): (1, -.003, 0), (4, 26): (0.95, 0, 0),      # chin
        (3, 0): (1, -.010, 0), (3, 6): (1, -.007, 0), (3, 26): (0.9, 0, 0), (3, 40): (0.95, 0, 0), (3, 80): (1.1, 0, 0), (3, 100): (1.08, 0, 0),   # jaw
        (10, 58): (1.05, 0, 0), (10, 40): (1, -.006, 0)}                          # cheekbones

def ring_pts(i):
    zF, zB, w, yF, yB, p = RINGS[i]; pts = []
    full = ANG + [360 - a for a in reversed(ANG[1:-1])]
    for a in full:
        t = math.radians(a); s, c = math.sin(t), math.cos(t)
        x = w * math.copysign(abs(s) ** p, s)
        y = (yF if c > 0 else yB) * math.copysign(abs(c) ** p, c) * (1 if c > 0 else -1) * -1
        y = -yF * 0 + (yF * abs(c) ** p if c > 0 else yB * abs(c) ** p)
        k = (1 - c) / 2; z = zF * (1 - k) + zB * k
        aa = a if a <= 180 else 360 - a
        if (i, aa) in FEAT:
            sx, dy, dz = FEAT[(i, aa)]; x *= sx; y += dy; z += dz
        pts.append(Vector((x, y - 0.012, z)))
    return pts

def ear(side):
    # flat ear shell: outline 6 points, pushed out from the skull, closed back face
    o = [(0.004, 1.704), (0.019, 1.706), (0.027, 1.692), (0.024, 1.664), (0.013, 1.647), (0.003, 1.656)]
    bm = bmesh.new()
    inner = [bm.verts.new((side * 0.066, y, z)) for y, z in o]
    outer = [bm.verts.new((side * (0.079 + 0.005 * (j in (1, 2)) - 0.004 * (j == 4)), y + 0.013, z)) for j, (y, z) in enumerate(o)]   # ear leans back from the skull
    n = len(o)
    for j in range(n):
        bm.faces.new((inner[j], inner[(j + 1) % n], outer[(j + 1) % n], outer[j]))
    c = bm.verts.new((side * 0.074, 0.022, 1.678))                  # bowl centre, sunk towards the skull
    for j in range(n): bm.faces.new((outer[j], outer[(j + 1) % n], c))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm

def build_head(col, name="Head2k"):
    bm = bmesh.new()
    rings = [[bm.verts.new(p) for p in ring_pts(i)] for i in range(len(RINGS))]
    n = len(rings[0])
    for r in range(len(rings) - 1):
        for j in range(n):
            a, b = rings[r][j], rings[r][(j + 1) % n]; c, d = rings[r + 1][(j + 1) % n], rings[r + 1][j]
            bm.faces.new((a, b, c, d))
    top = bm.verts.new(TOP)
    for j in range(n): bm.faces.new((rings[-1][j], rings[-1][(j + 1) % n], top))
    bm.faces.new(list(reversed(rings[0])))                              # neck cap (hidden inside the collar)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for s in (1, -1):
        e = ear(s); m2 = bpy.data.meshes.new("ear"); e.to_mesh(m2); e.free()
        b2 = bmesh.new(); b2.from_mesh(me); b2.from_mesh(m2); b2.to_mesh(me); b2.free(); bpy.data.meshes.remove(m2)
    ob = bpy.data.objects.new(name, me); col.objects.link(ob)
    return ob
