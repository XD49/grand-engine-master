# Glowplug stage 1 sheet v02 (World Book 05a art layer). v02: collar rings r 0.16 so ring 1 shows past the hex; eyes dimmer; deep night a touch brighter. Office Art Director, 2026-12-02.
# Builds the s1 Glowplug (s0 shape + PROPOSED A hooked con-rod forelegs + PROPOSED B three-ring heat collar,
# palette from reports/world-book/05a - Glowplug - Art.md section 3) and renders the sheet panels in
# Eevee + ray tracing (never Cycles). The sheet is composed afterwards by tools/art2d/compose_glowplug_sheet_s1_v02.py.
# Run (GPU must be cleared by the Office Lead first):
#   blender -b --factory-startup --python tools/blender/make_glowplug_sheet_s1_v01.py
import bpy, math, os, sys
from mathutils import Vector, Matrix, Euler
sys.path.insert(0, os.path.dirname(__file__))
import make_playtest1 as P
R = P.R
VER = "v02"
OUT = os.path.join(R.ROOT, "ArtSource", "Creatures", "Glowplug")
RD = os.path.join(OUT, "renders", "s1_" + VER)
BLEND = os.path.join(OUT, "PH_Glowplug_s1_%s.blend" % VER)
if os.path.exists(RD) or os.path.exists(BLEND):
    sys.exit("s1 %s exists: bump VER, never overwrite" % VER)
os.makedirs(RD)

# palette: World Book 05a Art section 3 (PROPOSED values inside the locked families)
R.PAL.update(
    gp_body="#6A2E28", gp_plate="#8A4A3A", gp_recess="#4A2620", gp_leg="#4E5A6E", gp_rod="#A39784",
    gp_iron="#5C5852", gp_hex="#7E7A72", gp_cable="#4A4646", gp_copper="#D9773A", gp_eye="#B8452E",
    gp_tip_dull="#5C5852", gp_tell="#FF7040", gp_white="#FFD98A", gp_ember="#FF7A26",
    gp_ring_cold="#6A2E28", gp_ring_hot="#FF7040", dustg="#9A9283", gridA="#9A9EA4", gridB="#8C9096", mark="#E8D070")
EMIT = {"gp_eye": 0.7, "gp_tell": 12.0, "gp_white": 30.0, "gp_ember": 18.0, "gp_ring_hot": 10.0}
ROUGH = {"gp_hex": 0.35, "gp_rod": 0.3, "gp_copper": 0.35, "gp_iron": 0.5}

def place(o, root):
    o.parent = root; o.matrix_parent_inverse = Matrix.Identity(4)

def hull(sec):
    v, f = [], []
    for x, w, z0, z1 in sec: v += [(x, -w, z0), (x, w, z0), (x, w, z1), (x, -w, z1)]
    n = len(sec)
    for i in range(n - 1):
        a, b = 4 * i, 4 * i + 4
        for j in range(4): f.append((a + j, a + (j + 1) % 4, b + (j + 1) % 4, b + j))
    f += [(3, 2, 1, 0), (4 * n - 4, 4 * n - 3, 4 * n - 2, 4 * n - 1)]
    return v, f

def fin(x, z0, z1):
    v = [(x + 0.08, -0.02, z0), (x + 0.08, 0.02, z0), (x - 0.14, 0.02, z0), (x - 0.14, -0.02, z0),
         (x - 0.06, -0.02, z1), (x - 0.06, 0.02, z1), (x - 0.16, 0.02, z1), (x - 0.16, -0.02, z1)]
    return v, [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]

def glowplug(name, loc, yaw=0.0, pitch=0.0, pose="stand", tip="dull", rings=0):
    """s1 Glowplug. +X forward. tip: dull | tell | white. rings: how many collar rings are lit (0-3), tail to nose."""
    root = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(root)
    root.location = loc; root.rotation_euler = Euler((0, math.radians(pitch), math.radians(yaw)), "XYZ")
    bpy.context.view_layer.update(); M = root.matrix_world.copy(); Mi = M.inverted()
    def add(nm, parts, key): place(R.obj(name + "_" + nm, parts, key), root)
    add("Body", [hull([(-0.64, 0.12, -0.04, 0.05), (-0.1, 0.2, -0.11, 0.1), (0.3, 0.24, -0.15, 0.14), (0.52, 0.17, -0.11, 0.1)])], "gp_body")
    add("Plates", [R.p_box((-0.42 + 0.22 * i, -0.09 - 0.02 * i, 0.07 + 0.02 * i), (-0.26 + 0.22 * i, 0.09 + 0.02 * i, 0.12 + 0.025 * i)) for i in range(4)], "gp_plate")
    add("Fins", [fin(-0.3 + 0.2 * i, 0.1 + 0.025 * i, 0.2 + 0.04 * i) for i in range(4)], "gp_recess")
    add("Belly", [R.p_box((-0.12, -0.15, -0.17), (0.36, 0.15, -0.1))], "gp_recess")
    add("Neck", [R.p_cyl((0.45, 0, 0.0), (0.62, 0, 0.02), 0.12, 8)], "gp_recess")
    # PROPOSED B: heat collar, three thin cooling rings on the neck (0.25 m across), lit tail to nose during the tell
    for i in range(3):
        x = 0.47 + 0.05 * i
        add("Ring%d" % i, [R.p_cyl((x, 0, 0.005), (x + 0.022, 0, 0.007), 0.165, 12)], "gp_ring_hot" if i < rings else "gp_ring_cold")
    add("Hex", [R.p_cyl((0.6, 0, 0.02), (0.76, 0, 0.02), 0.17, 6)], "gp_hex")
    add("Thread", [R.p_cyl((0.77 + 0.035 * i, 0, 0.02), (0.795 + 0.035 * i, 0, 0.02), 0.115, 8) for i in range(2)], "gp_iron")
    add("Tip", [R.p_cyl((0.84, 0, 0.02), (0.95, 0, 0.02), 0.085, 8, r2=0.06)],
        {"dull": "gp_tip_dull", "tell": "gp_tell", "white": "gp_white"}[tip])
    add("Eyes", [R.p_box((0.66, s * 0.17, 0.08), (0.72, s * 0.19, 0.12)) for s in (-1, 1)], "gp_eye")
    t0, t1, t2 = Vector((-0.6, 0, 0.02)), Vector((-0.75, 0, -0.04)), Vector((-0.85, 0, -0.14))
    add("Tail", [R.p_cyl(t0, t1, 0.028, 6), R.p_cyl(t1, t2, 0.024, 6)], "gp_cable")
    add("Fray", [R.p_cyl(t2, t2 + Vector((-0.04, s * 0.03, -0.05)), 0.008, 4) for s in (-1, 0, 1)], "gp_copper")
    hips = {"FL": (0.32, 0.2), "FR": (0.32, -0.2), "BL": (-0.42, 0.2), "BR": (-0.42, -0.2)}
    for k, (hx, hy) in hips.items():
        front = k[0] == "F"; s = 1 if hy > 0 else -1
        hip = Vector((hx, hy, -0.08))
        if pose == "stand":
            foot_w = M @ Vector((hx + (0.06 if front else -0.04), hy + s * 0.1, 0)); foot_w.z = 0
            foot = Mi @ foot_w; knee = Vector((hx + (-0.14 if front else 0.14), hy + s * 0.12, -0.32))
        elif pose == "crouch":
            foot_w = M @ Vector((hx + (0.18 if front else -0.1), hy + s * 0.2, 0)); foot_w.z = 0
            foot = Mi @ foot_w; knee = Vector((hx + (-0.2 if front else 0.22), hy + s * 0.3, 0.12))
        elif pose == "leap":
            foot = Vector((hx + 0.5, hy + s * 0.06, -0.3)) if front else Vector((hx - 0.62, hy + s * 0.05, -0.25))
            knee = hip.lerp(foot, 0.5) + Vector((0, 0, -0.05 if front else 0.04))
        else:  # stuck / dead: splayed flat
            foot_w = M @ Vector((hx + (0.1 if front else -0.25), hy + s * 0.42, 0)); foot_w.z = 0
            foot = Mi @ foot_w; knee = Vector((hx, hy + s * 0.32, 0.04))
        add("Leg" + k, [R.p_cyl(hip, knee, 0.055, 6)], "gp_leg")
        add("Rod" + k, [R.p_cyl(knee, foot, 0.026, 6)], "gp_rod")
        add("Coil" + k, [R.p_cyl(knee.lerp(hip, 0.1 + 0.18 * i), knee.lerp(hip, 0.16 + 0.18 * i), 0.072, 6) for i in range(3)], "gp_leg")
        if front:  # PROPOSED A: hooked con-rod ends, two hooks per foreleg (the close claw)
            fwd = (foot - knee).normalized()
            parts = [R.p_cyl(foot, foot + Vector((0, 0, 0.05)), 0.05, 8)]          # snapped big-end eye
            for side in (-1, 1):
                a = foot + Vector((0.02, side * 0.035, 0.03)); b = a + fwd * 0.05 + Vector((0.11, 0, 0.02))
                c = b + Vector((0.05, 0, -0.07))
                parts += [R.p_cyl(a, b, 0.016, 5), R.p_cyl(b, c, 0.013, 5)]
            add("Hook" + k, parts, "gp_rod")
        else:
            add("Pad" + k, [R.p_cyl(foot + Vector((0, 0, -0.01)), foot + Vector((0, 0, 0.04)), 0.06, 6)], "gp_hex")
    return root

# ---------- materials: node Principled from the palette, low-freq paint variation (PS2 level B feel), emission for heat ----------
DONE = set()
def finish_materials():
    for key, m in R.MATS.items():
        if m.name in DONE: continue
        DONE.add(m.name)
        m.use_nodes = True; nt = m.node_tree; ns = nt.nodes
        bsdf = ns.get("Principled BSDF")
        col = list(m.diffuse_color)
        bsdf.inputs["Roughness"].default_value = ROUGH.get(key, 0.75)
        if key in ("gp_rod", "gp_hex", "gp_copper"): bsdf.inputs["Metallic"].default_value = 0.6
        if key in EMIT:
            bsdf.inputs["Base Color"].default_value = col
            bsdf.inputs["Emission Color"].default_value = col
            bsdf.inputs["Emission Strength"].default_value = EMIT[key]
            continue
        noise = ns.new("ShaderNodeTexNoise"); noise.inputs["Scale"].default_value = 9.0; noise.inputs["Detail"].default_value = 3.0
        ramp = ns.new("ShaderNodeValToRGB")
        ramp.color_ramp.elements[0].color = [c * 0.78 for c in col[:3]] + [1]
        ramp.color_ramp.elements[1].color = [min(1, c * 1.18) for c in col[:3]] + [1]
        ramp.color_ramp.interpolation = "CONSTANT"   # stepped, painted look rather than smooth CG noise
        nt.links.new(noise.outputs["Fac"], ramp.inputs["Fac"]); nt.links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])

def ground_plane(x, y, size, key="dustg"):
    return R.obj("Ground", [R.p_box((x - size, y - size, -0.05), (x + size, y + size, 0))], key)

def grid(x0, x1, y0, y1):
    for ix in range(int(x0), int(x1)):
        for iy in range(int(y0), int(y1)):
            R.obj("Tile", [R.p_box((ix, iy, -0.05), (ix + 1, iy + 1, 0))], "gridA" if (ix + iy) % 2 else "gridB")

def tree_of(root):
    out, st = [], [root]
    while st:
        o = st.pop(); out.append(o); st += list(o.children)
    return out

def bbox_x(root):
    bpy.context.view_layer.update(); xs = []
    for o in tree_of(root):
        if o.type == "MESH": xs += [(o.matrix_world @ v.co).x for v in o.data.vertices]
    return min(xs), max(xs)

def world(color, strength):
    w = bpy.context.scene.world or bpy.data.worlds.new("W"); bpy.context.scene.world = w; w.use_nodes = True
    bg = w.node_tree.nodes["Background"]; bg.inputs["Color"].default_value = (*R.lin(color)[:3], 1); bg.inputs["Strength"].default_value = strength

def sun(energy, rot, color="#FFFFFF"):
    for o in [o for o in bpy.data.objects if o.name.startswith("Sun")]: bpy.data.objects.remove(o)
    l = bpy.data.lights.new("Sun", "SUN"); l.energy = energy; l.angle = math.radians(3); l.color = R.lin(color)[:3]
    o = bpy.data.objects.new("Sun", l); bpy.context.scene.collection.objects.link(o); o.rotation_euler = [math.radians(a) for a in rot]

def point(name, loc, color, energy, radius=0.05):
    l = bpy.data.lights.new(name, "POINT"); l.energy = energy; l.color = R.lin(color)[:3]; l.shadow_soft_size = radius
    o = bpy.data.objects.new(name, l); bpy.context.scene.collection.objects.link(o); o.location = loc; return o

def shot(name, cam, w, h):
    sc = bpy.context.scene; sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = os.path.join(RD, "GP_s1_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True)
    print("WROTE", sc.render.filepath)

def only(prefixes):
    """render only objects whose name starts with one of the prefixes (plus lights, cameras)"""
    for o in bpy.data.objects:
        if o.type in ("LIGHT", "CAMERA"): continue
        keep = o.name.startswith(tuple(prefixes))
        if not keep and o.parent:
            top = tree_root(o); keep = top.name.startswith(tuple(prefixes))
        o.hide_render = not keep

def tree_root(o):
    while o.parent: o = o.parent
    return o

def iso_cam(name, tgt, ortho):
    p, yw = math.radians(35), math.radians(45)
    d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    c = R.cam(name, tuple(Vector(tgt) - d * 200), look=tgt, ortho=ortho); c.data.clip_end = 2000; return c

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True
    sc.eevee.taa_render_samples = 48
    sc.view_settings.view_transform = "Standard"
    try: sc.eevee.use_bloom = True
    except AttributeError: pass

    # ---- 1. line-up on a 1 m grid: Master, Siphon, Glowplug, Knocker (s0 shapes for the others) ----
    grid(-6, 8, -1, 2)
    roots = []
    m = P.driver(0, 0.3); m.name = "L_Master"; roots.append(m)
    s = P.creature("siphon", 0.0); s.name = "L_Siphon"; s.rotation_euler.z = math.radians(-90); roots.append(s)
    g = glowplug("L_Glowplug", (0, 0.3, 0.6)); roots.append(g)
    import make_creatures_s0 as Cr
    k, _ = Cr.knocker(); k.name = "L_Knocker"; k.rotation_euler.z = math.radians(-90)
    for o in [o for o in bpy.data.objects if o.name.startswith(("Sack", "Marker_Ring"))]: bpy.data.objects.remove(o)
    roots.append(k)
    x = -5.0
    for r in roots:                               # lay out left to right with 0.8 m gaps
        a, b = bbox_x(r); r.location.x += x - a; x += (b - a) + 0.8
    for z in (0.9, 1.8): R.obj("Mark", [R.p_box((x, 0.25, z - 0.012), (x + 0.4, 0.35, z + 0.012))], "mark")
    mid = (-5.0 + x) / 2
    world("#B3B2AC", 0.9); sun(3.0, (55, 0, 30))
    finish_materials()
    c = R.cam("C_side", (mid, -40, 1.1), look=(mid, 0.3, 1.1), ortho=(x + 5.6) * 1.0); c.data.clip_end = 2000
    shot("lineup", c, 1600, 560)
    for o in list(bpy.data.objects):
        if o.type not in ("CAMERA", "LIGHT"): bpy.data.objects.remove(o)

    # ---- 2. pounce strip, 4 frames: tell 1 ring / tell 3 rings + tip / leap white-hot / stuck dark ----
    X = 100.0; ground_plane(X + 2, 0, 12)
    frames = [("tell_a", (X, 0, 0.3), 9, "crouch", "dull", 1), ("tell_b", (X, 0, 0.3), 9, "crouch", "tell", 3),
              ("leap", (X + 2.2, 0, 1.25), -14, "leap", "white", 3), ("stuck", (X + 4.1, 0, 0.36), 26, "stuck", "dull", 0)]
    for i, (nm, loc, pit, pose, tip, rings) in enumerate(frames):
        glowplug("F%d" % i, loc, 0, pit, pose, tip, rings)
    finish_materials()
    world("#B3B2AC", 0.8); sun(3.0, (50, 0, 20))
    for i, (nm, loc, pit, pose, tip, rings) in enumerate(frames):
        only(["F%d" % i, "Ground"])
        lx = loc[0] + 0.3; lz = max(0.45, loc[2] * 0.8)
        ci = R.cam("C_f%d" % i, (lx + 2.0, -4.2, lz + 1.3), look=(lx, 0, lz), lens=45); ci.data.clip_end = 2000
        shot("pounce_%d_%s" % (i + 1, nm), ci, 900, 700)
    for o in list(bpy.data.objects):
        if o.type not in ("CAMERA", "LIGHT"): bpy.data.objects.remove(o)

    # ---- 3 + 4. pack of 3 circling the Master at 7 m, iso camera: day, then deep night (eyes only + one tell) ----
    X, Y = 200.0, 0.0; ground_plane(X, Y, 14); P.driver(X, Y)
    for kk, ang in enumerate((200, 320, 80)):
        a = math.radians(ang); px, py = X + 7 * math.cos(a), Y + 7 * math.sin(a)
        if kk == 2: glowplug("P%d" % kk, (px, py, 0.3), math.degrees(a) + 180, 9, "crouch", "tell", 3)
        else: glowplug("P%d" % kk, (px, py, 0.6), ang + 90)
    finish_materials()
    for o in bpy.data.objects: o.hide_render = False
    world("#B3B2AC", 0.8); sun(3.0, (50, 0, 20))
    shot("pack_day", iso_cam("C_pack", (X, Y + 1.0, 0.5), 20), 1200, 800)
    # deep night (palette v2 5th state): very low moon, dark sky; the tell lights the ground
    world("#2A3040", 0.22); sun(0.12, (60, 0, -40), "#BFC9DA")
    tip = bpy.data.objects["P2_Tip"]; bpy.context.view_layer.update()
    point("TellLight", tip.matrix_world.translation + Vector((0, 0, 0.15)), "#FF7040", 60)
    shot("pack_night", iso_cam("C_pack_n", (X, Y + 1.0, 0.5), 20), 1200, 800)
    for o in list(bpy.data.objects):
        if o.type not in ("CAMERA",): bpy.data.objects.remove(o)

    # ---- 5. death: the crack at the tip, then the spark streak running home (toward the engine, +Y off frame) ----
    X = 300.0; ground_plane(X, 0, 10)
    g = glowplug("D", (X, 0, 0.36), 20, 18, "stuck", "white", 0)
    bpy.context.view_layer.update(); t = bpy.data.objects["D_Tip"].matrix_world.translation.copy()
    shards = []
    for j in range(7):                         # crack: thin white-hot shards out of the tip
        a = math.radians(j * 51 + 10); d = Vector((math.cos(a) * 0.25, math.sin(a) * 0.25, 0.12 + 0.05 * (j % 3)))
        shards.append(R.p_cyl(t, t + d, 0.008, 4))
    R.obj("DCrack", shards, "gp_white")
    sparks = []
    for j in range(22):                        # streak: an arc toward the engine, sparks thinning out
        u = j / 21.0
        p = t.lerp(Vector((X + 1.5, 9.0, 0.3)), u) + Vector((0, 0, math.sin(u * math.pi) * 0.9))
        r = 0.05 * (1 - u) + 0.012
        sparks.append(R.p_box((p.x - r, p.y - r, p.z - r), (p.x + r, p.y + r, p.z + r)))
    R.obj("DSpark", sparks, "gp_ember")
    finish_materials()
    world("#6A6670", 0.35); sun(1.2, (40, 0, 60), "#E08A5A")       # dusk state, so the sparks read
    point("CrackLight", t + Vector((0, 0, 0.2)), "#FFD98A", 80)
    c = R.cam("C_death", (X + 3.4, -3.6, 1.9), look=(X + 0.6, 2.0, 0.5), lens=32); c.data.clip_end = 2000
    shot("death", c, 900, 700)

    # ---- the s1 model itself, standing, saved for the record (never overwritten) ----
    for o in list(bpy.data.objects):
        if o.type not in ("CAMERA",): bpy.data.objects.remove(o)
    glowplug("Glowplug_s1", (0, 0, 0.6))
    finish_materials()
    bpy.ops.wm.save_as_mainfile(filepath=BLEND)
    print("SAVED", BLEND)
