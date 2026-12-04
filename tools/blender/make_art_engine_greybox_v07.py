# Art, 2026-12-03: ENGINE GREY BOX v07. The director on v06: "I like +25% but I think the tower is too big; I drew the height
# I think is nice to try" (markup: reports/board/refs/Director markup - grey box v06 tower height*.png/.jpg).
# Measured from the markup over the v06 +25% far-front silhouette (110 m camera, front-tower depth): the drawn tower tops sit at
# about 21.3 m, level on screen with the Governor balls, 3.8 m below the crown top (25.08 m).
# v07 = the SIGNED v05 at 1.25x (opened, not rebuilt), crown E at +25% (fixed), and the v06 pick 4 towers (same r, caps, plinth)
# at 4 lower heights: one step below the drawing, the drawing, halfway to the crown top, and the crown top.
# Same views as v06 (ground and Pulpit use the v06b aim). Beam (D4) and Governor balls (D3b) unchanged, still DRAFT.
# Plan: reports/explore/Art - Engine grey box v07 plan.md
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_greybox_v07.py
import bpy, bmesh, math, os, json
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
SRC = os.path.join(GBD, "ART_EngineGreyBox_v05.blend")
BLEND = os.path.join(GBD, "ART_EngineGreyBox_v07.blend")
RD = os.path.join(GBD, "renders")
TAG = "ART_EngineGreyBox_%s_v07.png"
NUMJ = os.path.join(RD, "ART_EngineGreyBox_numbers_v07.json")
CROWN_P = 0.25                                                # crown E at +25% (director's pick on v06)
T_OPTS = {"t195": 19.5, "t213": 21.3, "t232": 23.2, "t251": 25.075}   # tower cap tops (m): step below, DRAWN, halfway, crown top
VIEWS = ("thirdp", "pulpit", "far", "farbeam", "sil")
for p in [BLEND, NUMJ] + [os.path.join(RD, TAG % ("%s_%s" % (h, v))) for h in T_OPTS for v in VIEWS]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; vl = bpy.context.view_layer
ZT = 13.2                      # pyramid top (v05)
B = ZT + 0.35                  # crown base: top of the beam-mouth ring; the ribs start here
RIB_TOP = ZT + 8.2             # v05 rib top = collar bottom
CROWN_H0 = 22.7 - ZT           # v05 crown: 13.2 -> 22.7 (cap top) = 9.5 m
TOWER = {"c": 8.5, "r": 2.0, "z0": 6.6, "cap": 0.8, "cap_r": 2.6, "bands": (10.6, 14.6, 18.6, 22.6, 26.6)}   # v06 pick 4

DRAFT = bpy.data.materials["A_draft"]

# ---- the pick 4 towers (DRAFT): delete v05 towers, rebuild on the same corners ----
for o in [o for o in bpy.data.objects if o.name.split(".")[0] in ("Tower", "TowerCap", "TowerBand", "TowerFoot", "TowerPlinth")]:
    bpy.data.objects.remove(o, do_unlink=True)
def link(me, name, m):
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob); ob.data.materials.append(m); return ob
def cyl(name, p0, p1, r, m, n=24):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=n, radius1=r, radius2=r, depth=d.length)
    bm.to_mesh(me); bm.free(); ob = link(me, name, m)
    ob.location = (p0 + p1) / 2; ob.rotation_mode = "QUATERNION"; ob.rotation_quaternion = d.to_track_quat("Z", "Y"); return ob
def box(name, x0, x1, y0, y1, z0, z1, m):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector(((x0 + x1) / 2 + v.co.x * (x1 - x0), (y0 + y1) / 2 + v.co.y * (y1 - y0), (z0 + z1) / 2 + v.co.z * (z1 - z0)))
    bm.to_mesh(me); bm.free(); return link(me, name, m)
T = TOWER
def build_towers(top):
    """the v06 pick 4 towers with the cap top at `top`; bands only where they clear the cap neck by 1 m"""
    for o in [o for o in bpy.data.objects if o.name.startswith("Tower") and "_v07" in o.name]:
        bpy.data.objects.remove(o, do_unlink=True)
    st = top - T["cap"]; bands = [h for h in T["bands"] if h + 0.45 < st - 0.6 - 1.0]
    for sx in (-1, 1):
        for sy in (-1, 1):
            x, y = sx * T["c"], sy * T["c"]
            box("TowerPlinth_v07", x - T["r"] - 0.5, x + T["r"] + 0.5, y - T["r"] - 0.5, y + T["r"] + 0.5, T["z0"], T["z0"] + 0.9, DRAFT)
            cyl("Tower_v07", (x, y, T["z0"]), (x, y, st), T["r"], DRAFT)
            cyl("TowerCap_v07", (x, y, st), (x, y, top), T["cap_r"], DRAFT)
            cyl("TowerCapNeck_v07", (x, y, st - 0.6), (x, y, st), T["r"] + 0.25, DRAFT)
            for h in bands: cyl("TowerBand_v07", (x, y, h), (x, y, h + 0.45), T["r"] + 0.18, DRAFT)
    vl.update(); return bands

# ---- crown E: same design, taller. Store v05 state, then set a height ----
def base(o): return o.name.split(".")[0]
RIBS = [o for o in bpy.data.objects if base(o) == "CrE_rib"]
RIB_Z = {o.name: [v.co.z for v in o.data.vertices] for o in RIBS}
SCALED = [o for o in bpy.data.objects if base(o) in ("CrE_hoop", "CrownLight")]                    # centres scale about B
RIDE = [o for o in bpy.data.objects if base(o).startswith(("Crown_TopCollar", "Crown_Cap", "Crown_Sleeve", "Crown_Arm", "Crown_Link", "Crown_Ball", "Beam_halo"))]
GLOW = [o for o in bpy.data.objects if base(o) == "Crown_InnerGlow"]
LOC0 = {o.name: o.location.z for o in SCALED + RIDE + GLOW}
SCL0 = {o.name: o.scale.z for o in GLOW}
for o in RIBS:                              # rib verts are in world z (object at the origin, turned about z only)
    assert o.location.length < 1e-4 and o.parent is None, o.name

def set_crown(p):
    """p = extra crown height as a fraction of the v05 crown (9.5 m); the ribs (7.85 m) carry all of it"""
    k = 1.0 + CROWN_H0 * p / (RIB_TOP - B); ride = (RIB_TOP - B) * (k - 1)
    for o in RIBS:
        for v, z in zip(o.data.vertices, RIB_Z[o.name]): v.co.z = B + (z - B) * k
        o.data.update()
    for o in SCALED: o.location.z = B + (LOC0[o.name] - B) * k
    for o in RIDE: o.location.z = LOC0[o.name] + ride
    for o in GLOW: o.location.z = B + (LOC0[o.name] - B) * k; o.scale.z = SCL0[o.name] * k
    vl.update(); return k, ZT + CROWN_H0 * (1 + p)

def set_state(st):
    for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_" + st)
    vl.update()

# ---- cameras: the v05 third person and Pulpit cameras, + far front at 110 m, eye height ----
def newcam(name, loc, at, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
CAMS = {"thirdp": bpy.data.objects["Cam_thirdp"], "pulpit": bpy.data.objects["Cam_pulpit_eye"],
        "far": newcam("Cam_far110_v07", (0.0, 110.0, 1.7), (0.0, 0.0, 14.5), 50)}
CAMS["farbeam"] = CAMS["far"]
# v05's thirdp / pulpit cameras were framed for a 22.7 m crown; widen them a little so a 30 m tower top fits
CAMS["thirdp"].data.lens = 17.0
CAMS["pulpit"].data.lens = 20.0
for k, at in (("thirdp", (2.0, 0.0, 18.0)), ("pulpit", (0.0, 0.0, 20.0))):   # the v06b aim
    c = CAMS[k]; c.rotation_mode = "QUATERNION"; c.rotation_quaternion = (Vector(at) - c.location).to_track_quat("-Z", "Y")
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1600, 1000, 100

k, ctop = set_crown(CROWN_P); set_state("rev")
balls = [o.matrix_world.translation.z for o in bpy.data.objects if base(o) == "Crown_Ball"]
numbers = {"tower": TOWER, "crown_p": CROWN_P, "rib_stretch": round(k, 4), "crown_height": round(CROWN_H0 * (1 + CROWN_P), 3),
           "crown_top": round(ctop, 3), "governor_ball_z_all_states": sorted(set(round(z, 2) for z in balls)), "options": {}}
def shoot(tag):
    sc.render.filepath = os.path.join(RD, TAG % tag); bpy.ops.render.render(write_still=True); print("RENDERED", tag)

for h, top in T_OPTS.items():
    bands = build_towers(top)
    numbers["options"][h] = {"tower_top": top, "shaft_top": round(top - T["cap"], 3), "bands": bands,
                             "tower_vs_crown_top": round(top - ctop, 3)}
    set_state("rev")
    for v in ("thirdp", "pulpit", "far"): sc.camera = CAMS[v]; shoot("%s_%s" % (h, v))
    set_state("shift"); sc.camera = CAMS["farbeam"]; shoot("%s_farbeam" % h)

# save the working file at the drawn height before the silhouette pass changes the materials
build_towers(T_OPTS["t213"]); set_state("rev"); bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True)

# ---- the silhouette pass: everything black except the Masters (blue), ground and sky white; no lines, no lights ----
def flat(m, rgb):
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    e = nt.nodes.new("ShaderNodeEmission"); e.inputs[0].default_value = (*rgb, 1.0)
    o = nt.nodes.new("ShaderNodeOutputMaterial"); nt.links.new(e.outputs[0], o.inputs[0])
for m in bpy.data.materials:
    flat(m, (0.0144, 0.0802, 1.0) if m.name == "A_master" else (1, 1, 1) if m.name in ("A_ground", "A_halo") else (0, 0, 0))
for o in sc.objects:
    if o.type == "LIGHT": o.hide_render = True
w = bpy.data.worlds.new("Wsil"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0
sc.render.use_freestyle = False; sc.view_settings.view_transform = "Standard"
sc.camera = CAMS["far"]
for h, top in T_OPTS.items():
    build_towers(top); set_state("rev"); shoot("%s_sil" % h)
json.dump(numbers, open(NUMJ, "w"), indent=1); print("NUMBERS", json.dumps(numbers))
