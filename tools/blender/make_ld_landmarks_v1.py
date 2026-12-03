# Landmarks v1 sight-line shots (Level Designer, 2026-12-03). Stage-0 grey boxes in a flat 4 km test world.
# Third-person camera (4.5 m behind a 1.8 m Driver, 2.4 m up, 28 mm). The Cold Smoke is faked per shot: every mesh corner is
# lit (sun + ambient) and mixed toward the ring's smoke colour by height fog:  f = 1 - exp(-(d / L) * exp(-z / Hs)).
# The home beacon is a lit column (fog x0.12). Workbench, FLAT light, ATTRIBUTE colour (grey-box view).
# Numbers PROPOSED, shared with tools/level/ld_landmarks_v1.py.
# Run: blender -b --factory-startup --python tools/blender/make_ld_landmarks_v1.py
import bpy, bmesh, math, os
from mathutils import Vector, noise

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "Landmarks", "renders"); os.makedirs(RD, exist_ok=True)
BLEND = os.path.join(ROOT, "ArtSource", "Environment", "Landmarks", "LD_Landmarks_s0_v1.blend")

RINGS = [("Home", 0, 150, (0.48, 0.38, 0.27)), ("Outskirts", 150, 600, (0.40, 0.38, 0.34)),
         ("Wilds", 600, 1400, (0.34, 0.38, 0.42)), ("Deep", 1400, 2000, (0.25, 0.27, 0.31))]
SMOKE = {"Home": (1500, 70, (0.66, 0.64, 0.60)), "Outskirts": (900, 50, (0.62, 0.64, 0.65)),     # L (m), Hs (m), smoke colour
         "Wilds": (500, 35, (0.58, 0.63, 0.69)), "Deep": (260, 25, (0.44, 0.49, 0.55))}
EDGE_NOISE, WORLD_R, WALL, ENGINE = 60, 2000, 73, 23.5
FACES = {"S": ((0, -1), (0.91, 0.75, 0.13)), "E": ((1, 0), (0.85, 0.47, 0.23)), "N": ((0, 1), (0.50, 0.69, 0.88)), "W": ((-1, 0), (0.73, 0.54, 0.85))}
PYLON_R, FALLEN_R, STACK_R = 400, 1000, 1700
PYLON_OFF, FALLEN_OFF, STACK_OFF = 20, 150, -150   # sideways from the road (m); big ones >=150 m off so the road keeps its view home
BEACON_H, BEACON_W = 150, 12         # PROPOSED: plume column top above ground and width (v1 test: 130 x 8 read too thin at 2 km)
STONE, IRON, DARK = (0.56, 0.53, 0.49), (0.30, 0.31, 0.33), (0.18, 0.17, 0.17)
SUN = Vector((0.45, -0.35, 0.82)).normalized()

OBJS = []           # (object, base colour per face list or None, glow factor)


def ring_of(r, th=0.0):
    for i, (n, r0, r1, c) in enumerate(RINGS):
        w = 0 if i in (0, len(RINGS) - 1) else EDGE_NOISE * (0.6 * math.sin(3 * th + i) + 0.4 * math.sin(7 * th + 2.1 * i))
        if r <= r1 + w: return n, c
    return RINGS[-1][0], RINGS[-1][3]


def add(name, bm, col, glow=1.0):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    me.color_attributes.new("Col", "FLOAT_COLOR", "CORNER")
    OBJS.append((o, col, glow)); return o


def vbox(bm, x0, x1, y0, y1, z0, z1, nz=1, tilt=0.0):
    """a box split into nz vertical slices (so height fog varies up it); tilt leans it in +x (radians)"""
    zs = [z0 + (z1 - z0) * k / nz for k in range(nz + 1)]
    rings = []
    for z in zs:
        dx = (z - z0) * math.tan(tilt)
        rings.append([bm.verts.new((x + dx, y, z)) for (x, y) in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))])
    for k in range(nz):
        A, B = rings[k], rings[k + 1]
        for i in range(4):
            j = (i + 1) % 4; bm.faces.new((A[i], A[j], B[j], B[i]))
    bm.faces.new(rings[-1]); bm.faces.new(list(reversed(rings[0])))


def tower(bm, x, y, r0, r1, h, z0=0.0, n=8, nz=10):
    rings = []
    for k in range(nz + 1):
        t = k / nz; r = r0 + (r1 - r0) * t; z = z0 + h * t
        rings.append([bm.verts.new((x + r * math.cos(2 * math.pi * i / n), y + r * math.sin(2 * math.pi * i / n), z)) for i in range(n)])
    for k in range(nz):
        A, B = rings[k], rings[k + 1]
        for i in range(n):
            j = (i + 1) % n; bm.faces.new((A[i], A[j], B[j], B[i]))
    bm.faces.new(rings[-1])


def place(face, r, off):
    (dx, dy), _ = FACES[face]
    return dx * r - dy * off, dy * r + dx * off


def build():
    # ground: 40 m grid, ring colour with wobbly edges; roads painted in each face's colour (darkened)
    bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=120, y_segments=120, size=2300)
    g = add("Ground", bm, None)
    roads = bmesh.new()
    for f, ((dx, dy), col) in FACES.items():
        a, b = WALL, WORLD_R
        x0, x1 = sorted((dx * a - abs(dy) * 3, dx * b + abs(dy) * 3)); y0, y1 = sorted((dy * a - abs(dx) * 3, dy * b + abs(dx) * 3))
        vbox(roads, x0, x1, y0, y1, 0.0, 0.08)
    add("Roads", roads, (0.30, 0.28, 0.25))
    # engine + beacon
    bm = bmesh.new(); vbox(bm, -ENGINE, ENGINE, -ENGINE, ENGINE, 0, 9, 2); vbox(bm, -18.5, 18.5, -18.5, 18.5, 9, 18, 2); add("Engine", bm, STONE)
    bm = bmesh.new(); tower(bm, 0, 0, BEACON_W / 2, BEACON_W * 0.9, BEACON_H - 18, z0=18, n=10, nz=16); add("Beacon", bm, (1.0, 0.82, 0.36), glow=0.12)
    # the Gasket (4 m) with ports, masts (12 m) in face colours, corner ruins (6 m)
    bm = bmesh.new()
    for f, ((dx, dy), col) in FACES.items():
        for s in (-1, 1):
            a0, a1 = sorted((s * 12.5, s * (WALL - 3.5)))
            if dx == 0: vbox(bm, a0, a1, dy * WALL - 0.5, dy * WALL + 0.5, 0, 4)
            else: vbox(bm, dx * WALL - 0.5, dx * WALL + 0.5, a0, a1, 0, 4)
    add("Gasket", bm, STONE)
    for f, ((dx, dy), col) in FACES.items():
        bm = bmesh.new(); bt = bmesh.new()
        for s in (-1, 1):
            x, y = (s * 14.5, dy * WALL) if dx == 0 else (dx * WALL, s * 14.5)
            tower(bm, x, y, 0.35, 0.25, 11, n=6, nz=6); tower(bt, x, y, 0.9, 0.9, 1.2, z0=11, n=6, nz=1)
        add("Mast_" + f, bm, IRON); add("MastTop_" + f, bt, col, glow=0.6)
    bm = bmesh.new()
    for sx in (-1, 1):
        for sy in (-1, 1):
            cx, cy = sx * (WALL + 5), sy * (WALL + 5)
            vbox(bm, cx - 2.5, cx + 2.5, cy - 2.5, cy + 2.5, 0, 6, 3, tilt=0.15 * sx * sy); vbox(bm, cx + 3, cx + 6, cy - 4, cy - 1, 0, 1.5)
    add("CornerRuins", bm, STONE)
    # world layer, one per wedge: Pylon (25 m), Fallen Engine (35 m wreck), Stack (90 m), each with a face-colour band/lamp
    for f, ((dx, dy), col) in FACES.items():
        x, y = place(f, PYLON_R, PYLON_OFF)
        bm = bmesh.new(); tower(bm, x, y, 2.2, 1.2, 25, n=4, nz=8); add("Pylon_" + f, bm, STONE)
        bm = bmesh.new(); tower(bm, x, y, 1.8, 1.8, 2.0, z0=25, n=4, nz=1); add("PylonLamp_" + f, bm, col, glow=0.6)
        x, y = place(f, FALLEN_R, FALLEN_OFF)
        bm = bmesh.new(); vbox(bm, x - 25, x + 25, y - 12, y + 12, 0, 22, 6, tilt=0.12)
        tower(bm, x - 10, y + 18, 6, 6, 35, n=10, nz=10); tower(bm, x + 14, y + 20, 6, 5, 20, n=10, nz=6)
        add("Fallen_" + f, bm, IRON)
        bm = bmesh.new(); tower(bm, x - 10, y + 18, 6.3, 6.3, 3, z0=27, n=10, nz=1); add("FallenBand_" + f, bm, col, glow=0.6)
        x, y = place(f, STACK_R, STACK_OFF)
        bm = bmesh.new(); tower(bm, x, y, 7, 4.5, 90, n=10, nz=18); add("Stack_" + f, bm, DARK)
        bm = bmesh.new(); tower(bm, x, y, 5.0, 5.0, 4, z0=84, n=10, nz=1); add("StackLamp_" + f, bm, col, glow=0.35)


def recolour(cam_loc, smoke_ring):
    L, Hs, sc = SMOKE[smoke_ring]
    for o, col, glow in OBJS:
        me = o.data; at = me.color_attributes["Col"]
        for poly in me.polygons:
            n = poly.normal
            lit = 0.55 + 0.45 * max(0.0, n.dot(SUN))
            for li in poly.loop_indices:
                p = me.vertices[me.loops[li].vertex_index].co
                if col is None:
                    r = math.hypot(p.x, p.y); base = ring_of(r, math.atan2(p.y, p.x))[1]
                    j = 0.92 + 0.08 * noise.noise(Vector((p.x / 90, p.y / 90, 0))); base = tuple(c * j for c in base)
                else: base = col
                c = [b * (lit if glow == 1.0 else 1.0) for b in base]
                d = (p - cam_loc).length
                f = (1 - math.exp(-(d / L) * math.exp(-max(p.z, 0) / Hs))) * glow
                at.data[li].color = (c[0] * (1 - f) + sc[0] * f, c[1] * (1 - f) + sc[1] * f, c[2] * (1 - f) + sc[2] * f, 1)
        me.color_attributes.active_color = at
    bpy.context.scene.world.color = sc


def shot(name, player_xy, target, smoke_ring, look_z=None):
    px, py = player_xy; tx, ty, tz = target
    d = Vector((tx - px, ty - py, 0)).normalized()
    drv = bpy.data.objects["Driver"]; drv.location = (px, py, 0); drv.rotation_euler = (0, 0, math.atan2(d.y, d.x))
    cam = bpy.data.objects["Cam3p"]; cam.location = Vector((px, py, 2.4)) - d * 4.5
    aim = Vector((tx, ty, tz if look_z is None else look_z)); cam.rotation_euler = (aim - cam.location).to_track_quat("-Z", "Y").to_euler()
    # the Driver keeps its own (near, unfogged) colour
    recolour(cam.location, smoke_ring)
    sc = bpy.context.scene; sc.render.filepath = os.path.join(RD, "LD_Landmarks_v1_%s.png" % name)
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene; sc.world = bpy.data.worlds.new("W")
    build()
    bm = bmesh.new(); vbox(bm, -0.25, 0.25, -0.15, 0.15, 0, 1.45); vbox(bm, -0.14, 0.14, -0.14, 0.14, 1.45, 1.8)
    drv = add("Driver", bm, (0.91, 0.78, 0.38)); OBJS.pop()          # the Driver: own colour, set once
    for li in range(len(drv.data.loops)): drv.data.color_attributes["Col"].data[li].color = (0.91, 0.78, 0.38, 1)
    drv.data.color_attributes.active_color = drv.data.color_attributes["Col"]
    cd = bpy.data.cameras.new("Cam3p"); cd.lens = 28; cd.clip_end = 6000; cd.clip_start = 0.1
    co = bpy.data.objects.new("Cam3p", cd); sc.collection.objects.link(co); sc.camera = co
    sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading
    sh.light = "FLAT"; sh.color_type = "VERTEX"; sh.show_cavity = False; sh.show_shadows = False
    sc.render.resolution_x, sc.render.resolution_y = 1280, 720
    # 1) the home beacon from each ring's outer edge (looking home along the south road, a little off it)
    for n, r0, r1, c in RINGS:
        shot("beacon_from_%s_edge" % n, (60, -r1), (0, 0, 0), n, look_z=min(30, BEACON_H * 0.2))
    # 2) one distant landmark per ring
    shot("home_masts_ruin", (-35, -118), (-78, -78, 4), "Home", look_z=5)
    x, y = place("S", PYLON_R, PYLON_OFF); shot("outskirts_pylon", (170, -230), (x, y, 0), "Outskirts", look_z=12)
    x, y = place("S", FALLEN_R, FALLEN_OFF); shot("wilds_fallen_engine", (-260, -740), (x, y, 0), "Wilds", look_z=15)
    x, y = place("S", STACK_R, STACK_OFF); shot("deep_stack_from_wilds", (160, -1330), (x, y, 0), "Wilds", look_z=40)
    bpy.ops.wm.save_as_mainfile(filepath=BLEND)


main()
