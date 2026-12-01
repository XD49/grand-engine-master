# Glowplug v0: grey box of the GM's hunter brief (reports/Mechanist - Hunter name v0.md).
# Art Director, 2026-12-01. Lean scrap hound: rust red, 1.8 m nose to tail, 0.9 m high, four coiled-piston legs,
# thin cut-cable tail, blunt glow-plug head (hex body + tip) with two small red eyes. Tell: the tip goes dull -> orange-white.
# Renders: side view next to a Siphon and the Driver; pounce strip (crouch+glow, leap, stuck); pack of 3 circling (iso camera).
# Run: blender -b --factory-startup --python tools/blender/make_glowplug.py
import bpy, math, os, sys
from mathutils import Vector, Matrix, Euler
sys.path.insert(0, os.path.dirname(__file__))
import make_playtest1 as P
import make_creatures_s0 as Cr
R = P.R
VER = "v01"
OUT = os.path.join(R.ROOT, "ArtSource", "Creatures", "Glowplug")
RD = os.path.join(OUT, "renders"); os.makedirs(RD, exist_ok=True)
R.PAL.update(gp_hide="#8A3A26", gp_dark="#5A2A1E", gp_plate="#A04A2E", gp_steel="#6E6A66", gp_dull="#4E4642",
             gp_hot="#FFF0D0", gp_heat="#FF9A3A", gp_eye="#FF2A1E", gp_cable="#2E2A28", gp_copper="#C8743A",
             tileA="#9A9EA4", tileB="#8C9096", ring="#E8D070", dust="#9A9088")

def place(o, root):
    o.parent = root; o.matrix_parent_inverse = Matrix.Identity(4)

def hull(sec):
    """loft of rectangular sections (x, half width, z bottom, z top), tail to nose: a low dart, thick at the shoulders"""
    v, f = [], []
    for x, w, z0, z1 in sec: v += [(x, -w, z0), (x, w, z0), (x, w, z1), (x, -w, z1)]
    n = len(sec)
    for i in range(n - 1):
        a, b = 4 * i, 4 * i + 4
        for j in range(4): f.append((a + j, a + (j + 1) % 4, b + (j + 1) % 4, b + j))
    f += [(3, 2, 1, 0), (4 * n - 4, 4 * n - 3, 4 * n - 2, 4 * n - 1)]
    return v, f

def fin(x, z0, z1):
    """a swept-back blade on the spine"""
    v = [(x + 0.08, -0.02, z0), (x + 0.08, 0.02, z0), (x - 0.14, 0.02, z0), (x - 0.14, -0.02, z0),
         (x - 0.06, -0.02, z1), (x - 0.06, 0.02, z1), (x - 0.16, 0.02, z1), (x - 0.16, -0.02, z1)]
    return v, [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]

def glowplug(name, loc, yaw=0.0, pitch=0.0, pose="stand", hot=False):
    """+X is forward in local space; body centre at local origin. pitch > 0 = nose down."""
    root = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(root)
    root.location = loc; root.rotation_euler = Euler((0, math.radians(pitch), math.radians(yaw)), "XYZ")
    bpy.context.view_layer.update(); M = root.matrix_world.copy(); Mi = M.inverted()
    def add(nm, parts, key): place(R.obj(name + "_" + nm, parts, key), root)
    # body: flat armoured wedge, a fin row on the spine (the 0.9 m high point when standing)
    add("Body", [hull([(-0.64, 0.12, -0.04, 0.05), (-0.1, 0.2, -0.11, 0.1), (0.3, 0.24, -0.15, 0.14), (0.52, 0.17, -0.11, 0.1)])], "gp_hide")
    add("Plates", [R.p_box((-0.42 + 0.22 * i, -0.09 - 0.02 * i, 0.07 + 0.02 * i), (-0.26 + 0.22 * i, 0.09 + 0.02 * i, 0.12 + 0.025 * i)) for i in range(4)], "gp_plate")
    add("Fins", [fin(-0.3 + 0.2 * i, 0.1 + 0.025 * i, 0.2 + 0.04 * i) for i in range(4)], "gp_dark")
    add("Belly", [R.p_box((-0.12, -0.15, -0.17), (0.36, 0.15, -0.1))], "gp_dark")
    # head: neck, hex body of the plug, thread rings, the tip that glows
    add("Neck", [R.p_cyl((0.45, 0, 0.0), (0.62, 0, 0.02), 0.12, 6)], "gp_dark")
    add("Hex", [R.p_cyl((0.6, 0, 0.02), (0.76, 0, 0.02), 0.17, 6)], "gp_steel")
    add("Thread", [R.p_cyl((0.77 + 0.035 * i, 0, 0.02), (0.795 + 0.035 * i, 0, 0.02), 0.115, 8) for i in range(2)], "gp_dark")
    add("Tip", [R.p_cyl((0.84, 0, 0.02), (0.95, 0, 0.02), 0.085, 8, r2=0.06)], "gp_hot" if hot else "gp_dull")
    if hot: add("Heat", [R.p_cyl((0.78, 0, 0.02), (0.88, 0, 0.02), 0.13, 8, r2=0.1)], "gp_heat")
    add("Eyes", [R.p_box((0.66, s * 0.17, 0.08), (0.72, s * 0.19, 0.12)) for s in (-1, 1)], "gp_eye")
    # tail: thin cut cable, frayed copper ends
    t0, t1, t2 = Vector((-0.6, 0, 0.02)), Vector((-0.75, 0, -0.04)), Vector((-0.85, 0, -0.14))
    add("Tail", [R.p_cyl(t0, t1, 0.028, 6), R.p_cyl(t1, t2, 0.024, 6)], "gp_cable")
    add("Fray", [R.p_cyl(t2, t2 + Vector((-0.04, s * 0.03, -0.05)), 0.008, 4) for s in (-1, 0, 1)], "gp_copper")
    # legs: piston housing hip->knee, thin rod knee->foot, a spring ring at the knee, a foot pad
    hips = {"FL": (0.32, 0.2), "FR": (0.32, -0.2), "BL": (-0.42, 0.2), "BR": (-0.42, -0.2)}
    for k, (hx, hy) in hips.items():
        front = k[0] == "F"; s = 1 if hy > 0 else -1
        hip = Vector((hx, hy, -0.08))
        if pose == "stand":
            foot_w = M @ Vector((hx + (0.06 if front else -0.04), hy + s * 0.1, 0)); foot_w.z = 0
            foot = Mi @ foot_w; knee = Vector((hx + (-0.14 if front else 0.14), hy + s * 0.12, -0.32))
        elif pose == "crouch":     # coiled: knees up above the back, feet wide on the ground
            foot_w = M @ Vector((hx + (0.18 if front else -0.1), hy + s * 0.2, 0)); foot_w.z = 0
            foot = Mi @ foot_w; knee = Vector((hx + (-0.2 if front else 0.22), hy + s * 0.3, 0.12))
        elif pose == "leap":       # sprung: front legs reach forward, back legs straight out behind
            foot = Vector((hx + 0.5, hy + s * 0.06, -0.3)) if front else Vector((hx - 0.62, hy + s * 0.05, -0.25))
            knee = hip.lerp(foot, 0.5) + Vector((0, 0, -0.05 if front else 0.04))
        else:                      # stuck: splayed flat, feet wide
            foot_w = M @ Vector((hx + (0.1 if front else -0.25), hy + s * 0.42, 0)); foot_w.z = 0
            foot = Mi @ foot_w; knee = Vector((hx, hy + s * 0.32, 0.04))
        add("Leg" + k, [R.p_cyl(hip, knee, 0.055, 6), R.p_cyl(knee, foot, 0.026, 6)], "gp_dark")
        add("Coil" + k, [R.p_cyl(knee.lerp(hip, 0.1 + 0.18 * i), knee.lerp(hip, 0.16 + 0.18 * i), 0.072, 6) for i in range(3)], "gp_steel")
        add("Pad" + k, [R.p_cyl(foot + Vector((0, 0, -0.01)), foot + Vector((0, 0, 0.04)), 0.06, 6)], "gp_steel")
    return root

def ground(x0, x1, y0, y1):
    for ix in range(int(x0), int(x1)):
        for iy in range(int(y0), int(y1)):
            R.obj("Tile", [R.p_box((ix, iy, -0.05), (ix + 1, iy + 1, 0))], "tileA" if (ix + iy) % 2 else "tileB")

def siphon(x, y, yaw):
    root = P.creature("siphon", 0.0); root.location = (x, y, 0); root.rotation_euler.z = math.radians(yaw)
    return root

def shot(name, cam, w, h):
    sc = bpy.context.scene; sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = os.path.join(RD, "GP_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True)
    print("WROTE", sc.render.filepath)

def hide_all(names, on):
    for o in bpy.data.objects:
        if o.name.split("_")[0] in names: o.hide_render = on

def iso_cam(name, tgt, ortho):
    p, yw = math.radians(35), math.radians(45)
    d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    c = R.cam(name, tuple(Vector(tgt) - d * 200), look=tgt, ortho=ortho); c.data.clip_end = 2000; return c

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    P.workbench(bg=(0.62, 0.66, 0.72)); bpy.context.scene.display.shading.show_cavity = True
    # ---- 1. side view: Driver, Siphon, Glowplug, on 1 m tiles; height posts at 0.9 and 1.8 m ----
    ground(-3, 5, -1, 2)
    P.driver(-1.6, 0.3); siphon(0.0, 0.3, -90); glowplug("GPside", (2.2, 0.3, 0.6))
    for z in (0.9, 1.8): R.obj("Mark", [R.p_box((3.4, 0.25, z - 0.012), (3.7, 0.35, z + 0.012))], "ring")
    c = R.cam("C_side", (0.6, -30, 0.95), look=(0.6, 0.3, 0.95), ortho=7.2); c.data.clip_end = 2000
    shot("side", c, 1600, 800)
    for o in list(bpy.data.objects):
        if o.type != "CAMERA": bpy.data.objects.remove(o)
    # ---- 2. pounce strip: three frames, same 3/4 camera, the Driver 5 m ahead ----
    X = 100.0; ground(X - 3, X + 7, -3, 3); P.driver(X + 4.9, 1.1)   # sidestepped: the dodge
    poses = [("crouch", (X, 0, 0.3), 9, True), ("leap", (X + 2.2, 0, 1.25), -14, True), ("stuck", (X + 4.1, 0, 0.36), 26, False)]
    for i, (ps, loc, pit, hot) in enumerate(poses): glowplug("F%d" % i, loc, 0, pit, ps, hot)
    R.obj("Rubble", [R.p_box((X + 4.5 + dx, dy - 0.06, 0), (X + 4.6 + dx, dy + 0.06, 0.08)) for dx, dy in ((0.05, 0.2), (0.1, -0.25), (-0.1, 0.32), (0.2, 0.0))], "dust")
    for p in P.arc_pts((X + 0.9, 0, 0.4), (X + 4.9, 0, 0.3), 1.3, 13)[2:-2:2]:
        R.obj("ArcDot", [R.p_box((p[0] - 0.05, p[1] - 0.05, p[2] - 0.05), (p[0] + 0.05, p[1] + 0.05, p[2] + 0.05))], "gp_heat")
    c = R.cam("C_pounce", (X + 4.0, -9.5, 3.2), look=(X + 2.4, 0, 0.6), lens=40); c.data.clip_end = 2000
    for i in range(3):
        for o in bpy.data.objects:
            n = o.name
            if n[:1] == "F" and n[1:2].isdigit(): o.hide_render = n[1] != str(i)
            if n.startswith("ArcDot"): o.hide_render = i != 1
        lx = poses[i][1][0] + 0.3; lz = max(0.5, poses[i][1][2] * 0.8)
        ci = R.cam("C_f%d" % i, (lx + 2.0, -4.6, lz + 1.4), look=(lx, 0, lz), lens=45); ci.data.clip_end = 2000
        shot("pounce_%d_%s" % (i + 1, poses[i][0]), ci, 1000, 800)
    for o in bpy.data.objects:
        if o.name[:1] == "F" and o.name[1:2].isdigit(): o.hide_render = False
        if o.name.startswith("ArcDot"): o.hide_render = False
    shot("pounce_all", c, 1600, 800)
    # ---- 3. pack of 3 circling the Driver at 7 m, from the game's iso camera; one crouches to pounce ----
    X, Y = 200.0, 0.0; ground(X - 11, X + 11, Y - 11, Y + 11); P.driver(X, Y)
    for i in range(48):
        a = 2 * math.pi * i / 48
        if i % 2 == 0: R.obj("PathDot", [R.p_box((X + 7 * math.cos(a) - 0.06, Y + 7 * math.sin(a) - 0.06, 0), (X + 7 * math.cos(a) + 0.06, Y + 7 * math.sin(a) + 0.06, 0.02))], "ring")
    for k, ang in enumerate((200, 320, 80)):
        a = math.radians(ang); px, py = X + 7 * math.cos(a), Y + 7 * math.sin(a)
        if k == 2: glowplug("P%d" % k, (px, py, 0.3), math.degrees(a) + 180, 9, "crouch", True)
        else:
            glowplug("P%d" % k, (px, py, 0.6), ang + 90)    # tangent: running anticlockwise
            for j in range(1, 4):                            # trail: where it just ran
                b = a - math.radians(7 * j); tx, ty = X + 7 * math.cos(b), Y + 7 * math.sin(b)
                R.obj("Trail", [R.p_box((tx - 0.1, ty - 0.1, 0), (tx + 0.1, ty + 0.1, 0.03))], "gp_heat")
    shot("pack_iso", iso_cam("C_pack", (X, Y, 0.5), 24), 1600, 900)
    shot("pack_iso_close", iso_cam("C_pack2", (X + 0.6, Y + 3.4, 0.5), 11), 1600, 900)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PH_Glowplug_s0_%s.blend" % VER))
