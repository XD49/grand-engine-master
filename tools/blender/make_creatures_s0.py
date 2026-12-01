# Stage 0 grey boxes for the Milestone 1 enemies: Siphon and Knocker. Art Director, 2026-12-01 (work list #12).
# Stage 0 = the mechanic: size matched to today's colliders (Gleaner.cs), moving parts as separate objects
# with their pivots, named sockets, flat colours on materials named by job (easy to swap; the colour plan is a draft).
# Run: blender -b --factory-startup --python tools/blender/make_creatures_s0.py
# Output: ArtSource/Creatures/<Asset>/PH_<Asset>_s0_v01.{blend,fbx} + renders/ + log.md (never overwritten)
#
# Axes: built facing Blender -Y, Z up. Exported with forward -Z / up Y (same as the relic), so in Unity the
# creature faces +Z (the code's LookRotation forward) with its feet at the root's origin.
import bpy, bmesh, math, os, sys
from mathutils import Vector

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_colour_plan as P
R = V.R

VER = "v01"

_label = V.label
def _label_noshadow(cam, lines, sc):   # the label plate must not cast a sun shadow into the shot
    made = _label(cam, lines, sc)
    for o in made:
        try: o.visible_shadow = False
        except Exception: pass
    return made
V.label = _label_noshadow
BASE = os.path.join(V.ROOT, "ArtSource", "Creatures")

# ---------- materials by job (draft colours from the colour plan; code can swap them by name) ----------
JOBS = {   # name: (hex, emission strength)
    "Hide":      ("#6A2E28", 0),     # enemy body (Siphon)
    "HideDark":  ("#4A221E", 0),     # legs, tube, stalk
    "KnockHide": ("#7A3A2E", 0),     # Knocker body
    "KnockDark": ("#5A2A22", 0),     # Knocker limbs
    "Lantern":   ("#FF7040", 3.0),   # Siphon light
    "Eye":       ("#FF3B2E", 3.0),   # Knocker eye bar
    "Sack":      ("#D97333", 0),     # the code sets the ore colour
    "Ring":      ("#FF3B2E", 2.0),   # Knocker ground ring (draft plan; hide it if the plan changes)
}
MAT = {}
def jm(job):
    if job not in MAT:
        hx, em = JOBS[job]
        m = bpy.data.materials.new("M_PH_" + job)
        c = R.lin(hx); m.diffuse_color = c
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
        out = nt.nodes.new("ShaderNodeOutputMaterial")
        b = nt.nodes.new("ShaderNodeBsdfPrincipled")
        b.inputs["Base Color"].default_value = c; b.inputs["Roughness"].default_value = 0.65
        if em:
            b.inputs["Emission Color"].default_value = c; b.inputs["Emission Strength"].default_value = em
        nt.links.new(b.outputs[0], out.inputs[0])
        MAT[job] = m
    return MAT[job]

# ---------- building parts: each moving part is its own object, origin = pivot ----------
def part(name, parts, job, pivot, parent=None):
    pv = Vector(pivot)
    Vs, Fs = [], []
    for v, f in parts:
        k = len(Vs); Vs += [tuple(Vector(p) - pv) for p in v]; Fs += [tuple(i + k for i in fc) for fc in f]
    me = bpy.data.meshes.new(name); me.from_pydata(Vs, [], Fs); me.update()
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = False
    me.materials.append(jm(job))
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    attach(ob, pv, parent)
    return ob

def empty(name, pivot, parent=None, size=0.15):
    ob = bpy.data.objects.new(name, None); ob.empty_display_type = "ARROWS"; ob.empty_display_size = size
    bpy.context.scene.collection.objects.link(ob)
    attach(ob, Vector(pivot), parent)
    return ob

def attach(ob, world_pivot, parent):
    if parent is None:
        ob.location = world_pivot
    else:
        ob.parent = parent
        ob.location = world_pivot - Vector(parent["pivot_world"])
    ob["pivot_world"] = world_pivot

def frustum(c0, c1, w0, d0, w1, d1, dy=0.0):
    """box tapering from (w0,d0) at height c0 to (w1,d1) at c1; c = (x, y, z) centres; dy shifts the top in y"""
    (x0, y0, z0), (x1, y1, z1) = c0, c1
    v = [(x0 - w0/2, y0 - d0/2, z0), (x0 + w0/2, y0 - d0/2, z0), (x0 + w0/2, y0 + d0/2, z0), (x0 - w0/2, y0 + d0/2, z0),
         (x1 - w1/2, y1 - d1/2, z1), (x1 + w1/2, y1 - d1/2, z1), (x1 + w1/2, y1 + d1/2, z1), (x1 - w1/2, y1 + d1/2, z1)]
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return v, f

def gem(c, r, n=6, h=None):
    """low-poly double cone (a lantern / bulb), n sides"""
    c = Vector(c); h = h or r
    v = [tuple(c + Vector((0, 0, -h)))] + [tuple(c + Vector((r * math.cos(2 * math.pi * i / n), r * math.sin(2 * math.pi * i / n), 0))) for i in range(n)] + [tuple(c + Vector((0, 0, h)))]
    f = [(0, 1 + (i + 1) % n, 1 + i) for i in range(n)] + [(n + 1, 1 + i, 1 + (i + 1) % n) for i in range(n)]
    return v, f

# ---------- Siphon: fast swarmer thief. Collider: capsule r 0.45, h 1.3, centre y 0.65 (Gleaner.cs line 54) ----------
def siphon():
    root = empty("PH_Siphon", (0, 0, 0), size=0.3)
    body = part("Body", [R.p_cyl((0, 0.42, 0.58), (0, -0.36, 0.6), 0.3, 8, r2=0.22),          # abdomen to thorax, 8 sides
                         R.p_cyl((0, 0.42, 0.58), (0, 0.5, 0.6), 0.3, 8, r2=0.18)],
                "Hide", (0, 0, 0.58), root)
    for nm, sx, sy in (("Leg_FL", -1, -1), ("Leg_FR", 1, -1), ("Leg_BL", -1, 1), ("Leg_BR", 1, 1)):
        hip = Vector((0.2 * sx, 0.22 * sy, 0.5)); knee = Vector((0.36 * sx, 0.27 * sy, 0.58)); foot = Vector((0.4 * sx, 0.3 * sy, 0.0))
        part(nm, [R.p_cyl(hip, knee, 0.045, 6), R.p_cyl(knee, foot, 0.04, 6, r2=0.025)], "HideDark", hip, body)
    part("Tube", [R.p_cyl((0, -0.34, 0.55), (0, -0.62, 0.22), 0.06, 6, r2=0.035)], "HideDark", (0, -0.34, 0.55), body)   # the siphon: bites, drinks ore
    stalk = part("Stalk", [R.p_cyl((0, -0.22, 0.8), (0, -0.3, 1.18), 0.025, 6)], "HideDark", (0, -0.22, 0.8), body)
    part("Lantern", [gem((0, -0.31, 1.29), 0.12, 6, 0.14)], "Lantern", (0, -0.31, 1.29), stalk)
    sock = empty("Socket_Sack", (0, 0.3, 0.98), body)
    sack = part("Sack", [R.p_box((-0.5, -0.5, -0.5), (0.5, 0.5, 0.5))], "Sack", (0, 0, 0), None)   # unit cube like today's
    sack.parent = sock; sack.location = (0, 0, 0); sack.scale = (0.34, 0.34, 0.34)
    return root, dict(kind="capsule", r=0.45, h=1.3, cz=0.65)

# ---------- Knocker: slow tank, smashes. Collider: box 1.6 x 2 x 1.4, centre y 1 (Gleaner.cs line 44) ----------
def knocker():
    root = empty("PH_Knocker", (0, 0, 0), size=0.5)
    hips = empty("Hips", (0, 0.05, 0.62), root)
    for nm, sx in (("Leg_L", -1), ("Leg_R", 1)):
        hip = Vector((0.36 * sx, 0.05, 0.62))
        part(nm, [frustum((0.38 * sx, 0.08, 0.0), (0.36 * sx, 0.05, 0.62), 0.42, 0.58, 0.36, 0.42)], "KnockDark", hip, hips)
    torso = part("Torso", [frustum((0, 0.12, 0.6), (0, -0.05, 1.82), 1.0, 0.8, 1.5, 1.1)], "KnockHide", (0, 0.05, 0.62), hips)
    head = part("Head", [frustum((0, -0.42, 1.38), (0, -0.52, 1.72), 0.78, 0.5, 0.7, 0.36)], "KnockHide", (0, -0.4, 1.6), torso)
    part("Eye", [R.p_box((-0.36, -0.735, 1.52), (0.36, -0.69, 1.64))], "Eye", (0, -0.7, 1.58), head)
    for nm, sx in (("Arm_L", -1), ("Arm_R", 1)):
        sh = Vector((0.72 * sx, -0.05, 1.6)); el = Vector((0.92 * sx, -0.2, 1.05))
        arm = part(nm, [R.p_cyl(sh, el, 0.17, 6, r2=0.14)], "KnockDark", sh, torso)
        fore = part("Fore" + nm[3:], [R.p_cyl(el, (0.95 * sx, -0.38, 0.42), 0.15, 6, r2=0.18)], "KnockDark", el, arm)
        part("Fist" + nm[3:], [frustum((0.95 * sx, -0.38, 0.06), (0.95 * sx, -0.38, 0.46), 0.46, 0.5, 0.4, 0.42)], "KnockHide", (0.95 * sx, -0.38, 0.42), fore)
    sock = empty("Socket_Sack", (0, 0.45, 1.98), torso)
    sack = part("Sack", [R.p_box((-0.5, -0.5, -0.5), (0.5, 0.5, 0.5))], "Sack", (0, 0, 0), None)
    sack.parent = sock; sack.location = (0, 0, 0); sack.scale = (0.34, 0.34, 0.34)
    part("Marker_Ring", [R.p_ring((0, 0, 0.02), "z", 1.75, 1.55, 0.02, 16)], "Ring", (0, 0, 0), root)
    return root, dict(kind="box", sx=1.6, sy=1.4, sz=2.0, cz=1.0)

# ---------- checks and renders ----------
def tree(root):
    out = [root]
    for c in root.children: out += tree(c)
    return out

def audit(root):
    dg = bpy.context.evaluated_depsgraph_get()
    v = t = 0; area = 0.0
    for o in tree(root):
        if o.type != "MESH": continue
        me = o.evaluated_get(dg).to_mesh(); me.calc_loop_triangles()
        v += len(me.vertices); t += len(me.loop_triangles)
        sc = o.matrix_world.to_scale()
        area += sum(p.area for p in me.polygons) * (sc.x * sc.y)
        o.evaluated_get(dg).to_mesh_clear()
    return v, t, area

def collider(spec, mat):
    if spec["kind"] == "box":
        bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, spec["cz"]))
        o = bpy.context.active_object; o.scale = (spec["sx"], spec["sy"], spec["sz"])
    else:
        r, h = spec["r"], spec["h"]
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=r, location=(0, 0, r))
        o = bpy.context.active_object
        for vv in o.data.vertices:
            if vv.co.z > 0.001: vv.co.z += h - 2 * r
    o.name = "Collider_today"
    w = o.modifiers.new("wire", "WIREFRAME"); w.thickness = 0.012; w.use_replace = True
    o.data.materials.append(mat)
    return o

def flat_mat(name, hx, em=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); e = nt.nodes.new("ShaderNodeEmission")
    e.inputs[0].default_value = R.lin(hx); e.inputs[1].default_value = em
    nt.links.new(e.outputs[0], out.inputs[0]); m.diffuse_color = R.lin(hx)
    return m

def pivot_marks(root, cam_dir, mat, label=True, skip=()):
    made = []
    for o in tree(root)[1:]:
        if o.name in skip or o.name.startswith("Sack"): continue
        p = o.matrix_world.translation
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.06, location=p)
        d = bpy.context.active_object; d.data.materials.append(mat); d.name = "PivotDot"; made.append(d)
    return made

def setup_scene():
    V.reset()
    sc = bpy.context.scene
    sc.render.resolution_x, sc.render.resolution_y = 1000, 563
    return sc

def ground():
    bpy.ops.mesh.primitive_plane_add(size=60, location=(0, 0, 0))
    g = bpy.context.active_object; g.name = "Ground"
    m = bpy.data.materials.new("M_ground"); m.use_nodes = True; g.data.materials.append(m)
    b = m.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = R.lin("#7A6C5A"); b.inputs["Roughness"].default_value = 0.9
    return g

def export_fbx(root, path):
    if os.path.exists(path):
        print("EXISTS, not overwriting:", path); return
    bpy.ops.object.select_all(action="DESELECT")
    for o in tree(root): o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False)
    print("EXPORTED", path)

def build_asset(name, maker, hero_cam, front_ortho, side_ortho):
    d = os.path.join(BASE, name); rd = os.path.join(d, "renders"); os.makedirs(rd, exist_ok=True)
    stem = "PH_%s_s0_%s" % (name, VER)
    # 1) clean file for export: only the creature
    V.reset(); MAT.clear()
    root, spec = maker()
    v, t, area = audit(root)
    for o in tree(root):
        if "pivot_world" in o: del o["pivot_world"]
    bpy.context.view_layer.update()
    blend = os.path.join(d, stem + ".blend")
    if os.path.exists(blend): print("EXISTS, not overwriting:", blend)
    else: bpy.ops.wm.save_as_mainfile(filepath=blend, copy=True)
    export_fbx(root, os.path.join(d, stem + ".fbx"))
    # 2) check renders
    sc = setup_scene(); MAT.clear()
    root, spec = maker(); ground()
    wire = flat_mat("M_collider", "#F2F0E6", 1.0); dot = flat_mat("M_pivot", "#73B3FF", 2.0)
    col = collider(spec, wire)
    P.C.clear(); P.C.update(P.DRAFT)
    px = -1.6 if name == "Siphon" else -2.3
    P.player(px, 0.4, face=-90, fight=False)
    P.finish("haze")
    R_ = lambda tag: os.path.join(rd, "%s_s0_%s_%s.png" % (name, VER, tag))
    V.shoot(hero_cam(), [("%s, stage 0 grey box (%d tris)" % (name, t), "bone"),
                         ("White wire = today's collider. The Driver for scale.", "bone")], R_("hero"))
    col.hide_render = True
    dots = pivot_marks(root, None, dot)
    for o in bpy.context.scene.objects:
        if o.name.startswith(("Torso", "Helmet", "Visor", "Pack", "Legs", "Gun")) and o.parent is None and o.type == "MESH" and o.name not in [x.name for x in tree(root)]:
            o.hide_render = True
    col.hide_render = False
    sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"   # x-ray so the pivots inside the bodies show
    sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "MATERIAL"; sh.show_xray = True; sh.xray_alpha = 0.55
    sh.show_shadows = False; sh.show_cavity = False
    V.shoot(R.cam("C_front", (0, -12, spec.get("cz", 0.65)), look=(0, 0, spec.get("cz", 0.65)), ortho=front_ortho),
            [("Front (x-ray): blue dots = pivots of the moving parts", "bone")], R_("front"))
    V.shoot(R.cam("C_side", (12, 0, spec.get("cz", 0.65)), look=(0, 0, spec.get("cz", 0.65)), ortho=side_ortho),
            [("Side (x-ray): faces left, which is +Z in Unity", "bone")], R_("side"))
    V.save_blend(os.path.join(rd, stem + "_check.blend"))
    return dict(v=v, t=t, area=area, dens=(v / area) ** 0.5 if area else 0)

def factory_view(path):
    """both creatures at the game's real factory zoom (ortho size 10 -> ~54 px/m at 1080p; here ~54 px/m at 1000 px wide)"""
    setup_scene(); MAT.clear(); ground()
    P.C.clear(); P.C.update(P.DRAFT)
    for i, (x, y) in enumerate(((-3, 1), (-2, -0.5), (-1.2, 1.4), (-4, -1.2), (-2.8, 2.6), (0.2, 0.2))):
        r, _ = siphon(); r.location = (x, y, 0); r.rotation_euler = (0, 0, math.radians(-60 + 25 * i))
        for o in tree(r):
            if o.name.startswith("Sack") and i != 5: o.hide_render = True   # sacks show only when loaded
    for o in bpy.context.scene.objects:
        if o.name.startswith("Sack") and o.type == "MESH" and not o.hide_render: o.material_slots[0].material = jm("Sack")
    k, _ = knocker(); k.location = (2.4, 0.2, 0); k.rotation_euler = (0, 0, math.radians(-70))
    P.player(-6.5, 0.2, face=0)
    P.finish("haze")
    yaw, pitch = math.radians(45), math.radians(35)
    d = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
    look = Vector((-1.2, 1.2, 0.9))
    c = R.cam("C_fac", tuple(look - d * 40), look=tuple(look), ortho=1000 / 54.0)
    V.shoot(c, [("Factory view at the game's zoom (about 54 px per metre)", "bone"), ("6 Siphons, a Knocker, the Driver", "bone")], path)

def main():
    stats = {}
    stats["Siphon"] = build_asset("Siphon", siphon, lambda: R.cam("C_hero", (3.0, -4.0, 1.8), look=(-0.6, 0, 0.6), lens=35), 3.2, 3.2)
    stats["Knocker"] = build_asset("Knocker", knocker, lambda: R.cam("C_hero", (5.0, -7.0, 3.0), look=(-1.0, 0, 1.0), lens=35), 4.8, 4.8)
    os.makedirs(os.path.join(BASE, "renders"), exist_ok=True)
    fp = os.path.join(BASE, "renders", "Creatures_s0_%s_factory.png" % VER)
    if not os.path.exists(fp): factory_view(fp)
    for n, s in stats.items():
        print("STATS %s verts %d tris %d area %.2f m2 density %.2f" % (n, s["v"], s["t"], s["area"], s["dens"]))
        lp = os.path.join(BASE, n, "log.md")
        line = "| %s | 2026-12-01 | s0 | %d | %d | %.2f | %.2f | flat colour | Art Director | first stage-0 grey box (work list #12) |\n" % (VER, s["v"], s["t"], s["area"], s["dens"])
        if not os.path.exists(lp):
            open(lp, "w", encoding="utf-8").write("# PH_%s log\n\n| Version | Date | Stage | Verts | Tris | Area m² | Density √(v/area) | Texels | Who | What changed |\n|---|---|---|---|---|---|---|---|---|---|\n" % n + line)
        elif VER not in open(lp, encoding="utf-8").read():
            open(lp, "a", encoding="utf-8").write(line)

if __name__ == "__main__":
    main()
