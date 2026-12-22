# LD-CRASH-3: the crash site as a debris field (proposal, Level Designer 2026-12-22). Grey boxes, no Unity.
# Builds the CrashSite_v02 scene (make_ld_crashsite_v02.py, written into reports/level/ld-crash-3/_raw instead of
# ArtSource) with three changes: the tail lies further south, the skid trail starts further south, and the v02 fires,
# logs and standing trees near the wreck are removed (no fellable tree near the crash: burnt stumps only). Then it adds
# the new ship pieces and the new crash fires, checks fire-to-fire sight lines, renders a top-down plan and two night
# Eevee stills (wake spot -> nose; tail -> back up the field). Reach / hops are worked out in tools/level/ld_crash3_sheet.py.
# Run: "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_ld_crash3.py
import bpy, os, sys, json, math
from mathutils import Vector, Matrix

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
RAW = os.path.join(ROOT, "reports", "level", "ld-crash-3", "_raw")
os.makedirs(RAW, exist_ok=True)
src = open(os.path.join(HERE, "make_ld_crashsite_v02.py"), encoding="utf-8").read()
REPL = [('OD = os.path.join(ROOT, "ArtSource", "Levels", "CrashSite", "v02")', "OD = %r" % RAW),
        ("TAIL_M = frame(16.5, -33.0, 0.05, yaw=-95.0, roll=6.0)", "TAIL_M = frame(14.0, -55.0, 0.05, yaw=-95.0, roll=6.0)"),
        ("TRAIL = [(17.0, -78.0),", "TRAIL = [(17.0, -100.0), (17.0, -78.0),"),
        # LD-CRASH-3 lessons: the torn engine (and C4 beside it) lie further south, so no hop from the wake fire is short
        ("NAC_M = frame(9.0, -22.0, 0.0, yaw=40.0, roll=25.0)", "NAC_M = frame(11.0, -30.0, 0.0, yaw=40.0, roll=25.0)"),
        ("KEEP_OUT += [((9.0, -22.0), 3.5),", "KEEP_OUT += [((11.0, -30.0), 3.5),"),
        ('body("Crew_04", frame(13.0, -18.5, 0.0, 110)', 'body("Crew_04", frame(14.6, -29.0, 0.0, 110)')]
for a, b in REPL:
    assert a in src, a
    src = src.replace(a, b)
sys.argv = [sys.argv[0], "--", "none"]
G = {"__file__": os.path.join(HERE, "make_ld_crashsite_v02.py"), "__name__": "v02"}
exec(compile(src, "make_ld_crashsite_v02.py", "exec"), G)
sc, NOSE_M, TAIL_M, MID_M, CTX, mk, box, coll, frame, cyl_v, cone_v, box_v = (G[k] for k in (
    "sc", "NOSE_M", "TAIL_M", "MID_M", "CTX", "mk", "box", "coll", "frame", "cyl_v", "cone_v", "box_v"))
HULL, HULL_IN, BURNT, CRATE, BODY, TREE, FIRE = (G[k] for k in ("HULL", "HULL_IN", "BURNT", "CRATE", "BODY", "TREE", "FIRE"))

# ---------------- remove the v02 fires, logs (crash-only wood now) and their points
for o in list(bpy.data.objects):
    if o.name.startswith(("FX_Flame_", "FX_FireBed_", "L_PT_Fire_", "MRK_Log_", "PT_Fire_", "PT_Log_")):
        bpy.data.objects.remove(o)

NEW = coll("Crash3")
WOOD = "#8a8072"

# ---------------- ship pieces: (id, name, xy for the plan badge, holds [(what, kind, night|day)])
PIECES = []


def piece(pid, name, xy, holds, note=""):
    PIECES.append(dict(id=pid, name=name, x=round(xy[0], 1), y=round(xy[1], 1), holds=holds, note=note))


NOSE_IN = NOSE_M @ Vector((1.5, 0, 0))
piece(1, "Hull nose", (NOSE_M @ Vector((5.0, 0, 0))).xy,
      [("wood pile: enough to light, not to last", "wood", "night"), ("pilot + radio op: coats", "cloth", "night"),
       ("flight deck: radio parts", "parts", "day")], "the only roof; big fire here")
piece(2, "Cargo hold", (MID_M @ Vector((7.5, 0, 0))).xy,
      [("2 crew strapped in: coats", "cloth", "night"), ("burst crate: cut to sticks", "wood", "night"),
       ("supply locker + bench", "parts", "day")], "open both ends: not a shelter")
# thrown seat row by the wake spot (C1 lies beside it, the axe 2 m away)
box("P3_SeatRow", (-1.2, -0.3, 0.0), (1.2, 0.3, 0.9), NEW, HULL_IN, frame(4.2, -5.6, 0.0, 15))
piece(3, "Thrown seat row", (4.2, -5.6), [("C1: coat", "cloth", "night"), ("seat frames", "scrap", "day")], "axe 2 m away")
# pallets spilled west of the wake spot
for i, (x, y, yw) in enumerate([(-9.5, 3.0, 20), (-8.0, 5.2, 75), (-10.8, 5.6, 130), (-7.2, 2.4, 160), (-9.2, 7.0, 45)]):
    box("P4_Pallet_%d" % i, (-0.6, -0.5, 0.0), (0.6, 0.5, 0.15 + 0.15 * (i % 2)), NEW, WOOD, frame(x, y, 0, yw, 0, 6 * (i - 2)))
for i, (x, y) in enumerate([(-6.5, 4.5), (-11.0, 3.6)]):
    box("P4_Crate_%d" % i, (-0.45, -0.45, 0), (0.45, 0.45, 0.8), NEW, CRATE, frame(x, y, 0, 25 * i))
piece(4, "Pallet spill", (-9.0, 4.6), [("5 pallets + 2 crates: cut to sticks", "wood", "night")])
piece(5, "Left wing", (31.0, -8.0), [("C5 under its edge: coat", "cloth", "night"), ("skin panels", "scrap", "day")])
piece(6, "Torn engine", (11.0, -30.0), [("C4 beside it: coat", "cloth", "night"), ("engine parts", "parts", "day")])
piece(7, "Tail", (TAIL_M @ Vector((5.5, 0, 0))).xy,
      [("ammo locker + one weapon part", "rifle", "day")], "far end is dark")
# cargo ramp door torn off west, crates spilled round it
RAMP_M = frame(-28.0, -16.0, 0.2, yaw=35, roll=12)
box("P8_Ramp", (-2.0, -2.6, 0.0), (2.0, 2.6, 0.2), NEW, HULL, RAMP_M)
for i, (x, y, s) in enumerate([(-24.5, -19.5, 1.0), (-31.5, -13.0, 0.9), (-30.5, -19.8, 1.1), (-25.5, -11.0, 0.8)]):
    box("P8_Crate_%d" % i, (-s / 2, -s / 2, 0), (s / 2, s / 2, s * 0.85), NEW, CRATE, frame(x, y, 0, 30 * i, 0, 5))
piece(8, "Cargo ramp + crates", (-28.0, -16.0), [("4 burst crates: cut to sticks", "wood", "night"), ("ramp plate", "scrap", "day")])
# right engine + wing root, thrown east
mk("P9_Engine", *cyl_v(1.0, 4.2, 10, 0.0), NEW, BURNT, frame(55.0, 1.5, 1.0, 20) @ Matrix.Rotation(math.radians(90), 4, "Y") @ Matrix.Translation((0, 0, -2.1)))
box("P9_WingRoot", (-3.5, -1.0, 0.0), (3.5, 1.0, 0.45), NEW, HULL, frame(57.0, -3.5, 0.0, -15, 0, 8))
piece(9, "Right engine + wing root", (56.0, -1.0), [("engine parts", "parts", "day"), ("wing skin", "scrap", "day")])
# cabin floor section with seat stubs, flung north-west past the nose
FL_M = frame(2.0, 40.0, 0.05, yaw=-20, roll=7)
box("P10_Floor", (-1.6, -3.2, 0.0), (1.6, 3.2, 0.3), NEW, WOOD, FL_M)
for k in range(3):
    box("P10_Seat_%d" % k, (-0.3, -0.3, 0.3), (0.3, 0.3, 0.8), NEW, HULL_IN, FL_M @ Matrix.Translation((0.6, -2.0 + 2.0 * k, 0)))
piece(10, "Cabin floor", (2.0, 40.0), [("floor boards: cut to sticks", "wood", "night")])
# galley box with crew lockers, south-west, no fire near it
box("P11_Galley", (-1.0, -0.7, 0.0), (1.0, 0.7, 2.0), NEW, HULL_IN, frame(-7.0, -34.5, 0.0, 50, 0, 70))
piece(11, "Galley + crew lockers", (-7.0, -34.5), [("blankets", "cloth", "night"), ("tins, stove parts", "parts", "day")])
# life-raft canister far east, cargo container far west: day trips
mk("P12_Raft", *cyl_v(0.5, 1.6, 10, -0.8), NEW, "#9a978f", frame(85.0, -40.0, 0.5, 40) @ Matrix.Rotation(math.radians(90), 4, "Y"))
piece(12, "Life-raft canister", (85.0, -40.0), [("raft cloth + rope", "cloth", "day")])
box("P13_Container", (-3.0, -1.2, 0.0), (3.0, 1.2, 2.6), NEW, CRATE, frame(-60.0, -55.0, 0.0, 70, 0, 18))
piece(13, "Cargo container", (-60.0, -55.0), [("machine parts", "parts", "day")])
piece(14, "Impact scar", (17.0, -92.0), [("wheel, gear leg, panels", "scrap", "day")], "burnt stumps only")

# ---------------- crash fires: (id, xy, size, dies at, note). Warmth ring radius is worked out on the sheet.
TAIL_BREAK = (TAIL_M @ Vector((-1.6, 2.4, 0))).xy
# Lessons (director 12-22): fires last a good while, none the whole night; he learns it on the way back (update 4: flame-end times from Coder 3's thickness rule, 21:30-00:00).
# No other fire is near it: every first hop is 17-21 m of cold (lesson 1). The hold's mouth is cold (no F2 any more).
FIRES = [("F1", (2.0, -1.8), 0.4, "23:30", "his wake fire: small but steady"),
         ("F3", (13.5, -27.4), 0.8, "22:00", "torn engine"),
         ("F4", (25.0, -16.5), 0.9, "23:00", "wing fuel"),
         ("F5", tuple(TAIL_BREAK), 0.7, "22:30", "tail break"),
         ("F6", (15.0, 20.0), 0.6, "23:45", "fuel drums on the line to the nose"),
         ("F7", tuple((NOSE_M @ Vector((-1.8, -2.6, 0))).xy), 0.7, "00:00", "nose break"),
         ("F8", (17.0, -95.0), 0.5, "21:30", "impact scar"),
         ("F9", (-25.0, -12.5), 0.6, "21:45", "ramp crates"),
         ("F10", (52.0, -2.0), 0.6, "22:15", "right engine")]
FIRE_C = coll("Fires_noexport")
for fid, (x, y), size, dies, note in FIRES:
    for j, (dx, dy, hs, rs) in enumerate(((0, 0, 1.0, 0.55), (0.45, 0.25, 0.65, 0.4), (-0.35, 0.35, 0.75, 0.4), (0.1, -0.45, 0.55, 0.35))):
        mk("FX_%s_%d" % (fid, j), *cone_v(rs * size, 2.4 * hs * size, 6), FIRE_C, FIRE,
           frame(x + dx * size, y + dy * size, 0, 17 * j, 4 - 3 * j, 3 * j - 4), emit=12.0)
    mk("FXB_" + fid, *cyl_v(1.4 * size, 0.15, 10), FIRE_C, BURNT, frame(x, y))
    ld = bpy.data.lights.new("L_" + fid, "POINT"); ld.color = (1.0, 0.45, 0.12); ld.energy = 2500 * size; ld.shadow_soft_size = 0.6
    lo = bpy.data.objects.new("L_" + fid, ld); FIRE_C.objects.link(lo); lo.location = (x, y, 1.4 * size)

# the crash-only wood pile by the nose (as in LD-LEAD-1)
PILE = (NOSE_M @ Vector((-1.2, 3.2, 0))).xy
for i in range(9):
    a = i * 0.7
    box("PILE_%d" % i, (-0.7, -0.06, 0.05 + 0.08 * (i // 3)), (0.7, 0.06, 0.12 + 0.08 * (i // 3)), NEW, WOOD,
        frame(PILE.x + 0.25 * math.cos(a * 3), PILE.y + 0.25 * math.sin(a * 2), 0, yaw=20 + 55 * i))

# ---------------- no fellable tree near the crash: every stand-in tree within 45 m of a piece or fire -> burnt stump
anchors = [Vector((p["x"], p["y"])) for p in PIECES] + [Vector(f[1]) for f in FIRES] + [Vector((0, 0))]
stumps = 0
for o in list(CTX.objects):
    if not o.name.startswith("CTX_Tree"): continue
    p = o.location.xy
    if min((p - a).length for a in anchors) < 45.0:
        h = 0.5 + (hash(o.name) % 9) / 10.0
        mk("STUMP_%03d" % stumps, *cyl_v(0.25, h, 6), NEW, "#2c2b2a", frame(p.x, p.y)); stumps += 1
        bpy.data.objects.remove(o)
for o in list(bpy.data.objects):
    if o.name.startswith("DEB_Snapped_"): o.color = G["lin"]("#2c2b2a")

# ---------------- hop sight lines, every pair of fires (and his big fire) up to 50 m apart. He stands 1.5 m out of
# fire A towards B, eye 1.7 m, at the centre or 2 m to either side; B is seen if B's flames (0.9 / 1.8 m) are clear
# from any of those spots. Fires and context are hidden (the cones are not geometry; stumps do not block).
FP = {f[0]: Vector(f[1]) for f in FIRES}; FP["BF"] = NOSE_IN.xy
CTX.hide_viewport = True; FIRE_C.hide_viewport = True
bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
HOP_OUT = []
for a in FP:
    for b in FP:
        if a >= b: continue
        A = FP[a].to_3d(); B = FP[b].to_3d(); d = (B - A).length
        if d > 50: continue
        u = (B - A).normalized(); side = Vector((-u.y, u.x, 0)); res = {}
        for (P, Q, key) in ((A, B, a + ">" + b), (B, A, b + ">" + a)):
            uu = (Q - P).normalized(); sd = Vector((-uu.y, uu.x, 0)); ok = False; blk = set()
            for lat in (0.0, -2.0, 2.0):
                o = P + uu * 1.5 + sd * lat + Vector((0, 0, 1.7))
                for hz in (0.9, 1.8):
                    t = Q + Vector((0, 0, hz)); dv = t - o
                    hit, loc, nrm, idx, ob, _ = sc.ray_cast(dg, o, dv.normalized(), distance=dv.length - 0.8)
                    if hit: blk.add(ob.name)
                    else: ok = True
            res[key] = dict(clear=ok, blocked_by=sorted(blk) if not ok else [])
        HOP_OUT.append(dict(a=a, b=b, dist=round(d, 1), ab=res[a + ">" + b], ba=res[b + ">" + a]))
        print("HOP", a, b, round(d, 1), res[a + ">" + b]["clear"], res[b + ">" + a]["clear"])
# wake spot -> nose (the LD-LEAD-1 sight line, now with the trees gone)
EYE = Vector((0, 0, 1.7)); MOUTH = (NOSE_M @ Vector((0, 0, 0))).xy
dv = Vector((MOUTH.x, MOUTH.y, 1.6)) - EYE
hit, loc, nrm, idx, ob, _ = sc.ray_cast(dg, EYE, dv.normalized(), distance=dv.length - 0.3)
WAKE_LOS = dict(clear=not hit, hit=ob.name if hit else None)
CTX.hide_viewport = False; FIRE_C.hide_viewport = False
print("WAKE LOS", WAKE_LOS)

INFO = dict(pieces=PIECES, fires=[dict(id=f[0], x=round(f[1][0], 2), y=round(f[1][1], 2), size=f[2], dies=f[3], note=f[4]) for f in FIRES],
            nose_in=(round(NOSE_IN.x, 2), round(NOSE_IN.y, 2)), mouth=(round(MOUTH.x, 2), round(MOUTH.y, 2)),
            pile=(round(PILE.x, 2), round(PILE.y, 2)), hops=HOP_OUT, wake_los=WAKE_LOS, stumps=stumps,
            wake_yaw=round(math.degrees(math.atan2(MOUTH.y, MOUTH.x)), 1),
            hold=[tuple(round(c, 2) for c in (MID_M @ Vector((x, 0, 0))).xy) for x in (0.0, 15.0)])


# ---------------- plan (Workbench, cut at 2.3 m so the hull insides show)
def plan():
    sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_cavity = False
    sh.show_shadows = False; sh.show_backface_culling = False
    w = bpy.data.worlds.new("W"); w.color = (0.9, 0.9, 0.9); sc.world = w
    hidden = [o for o in list(CTX.objects) + list(FIRE_C.objects) if o.name.startswith(("L_", "CTX_Snow", "FXB_"))]
    for o in hidden: o.hide_render = True
    cx, cy, ortho, W = 12.0, -26.0, 160.0, 1500
    c = G["cam"]("CamPlan", (cx, cy, 60.0), (cx, cy, 0.0), ortho=ortho)
    c.rotation_euler = (0, 0, 0); c.data.clip_start = 60.0 - 2.3; c.data.clip_end = 70.0
    sc.render.resolution_x = sc.render.resolution_y = W; sc.render.film_transparent = True
    sc.render.filepath = os.path.join(RAW, "plan.png"); bpy.ops.render.render(write_still=True)
    INFO["plan"] = dict(cx=cx, cy=cy, ortho=ortho, W=W, H=W)
    for o in hidden: o.hide_render = False


def stills():
    ee = sc.eevee; sc.render.engine = "BLENDER_EEVEE"
    for attr, val in (("use_raytracing", True), ("volumetric_end", 160.0), ("volumetric_tile_size", "4"),
                      ("volumetric_samples", 96), ("taa_render_samples", 64), ("use_shadows", True)):
        if hasattr(ee, attr): setattr(ee, attr, val)
    if hasattr(ee, "use_volumetric_shadows"): ee.use_volumetric_shadows = True
    sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Base Contrast"
    w = bpy.data.worlds.new("Night"); w.use_nodes = True; sc.world = w
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.004, 0.005, 0.007, 1)
    fv, ff = box_v((-200, -200, -1.0), (200, 200, 45.0)); fog = mk("CTX_FogBox", fv, ff, CTX, "#eceeef")
    fm = bpy.data.materials.new("M_Fog"); fm.use_nodes = True; nt = fm.node_tree
    nt.nodes.remove(nt.nodes["Principled BSDF"])
    vs = nt.nodes.new("ShaderNodeVolumePrincipled")
    vs.inputs["Color"].default_value = (0.9, 0.92, 0.95, 1); vs.inputs["Density"].default_value = G["FOG_D"]
    vs.inputs["Anisotropy"].default_value = 0.3
    nt.links.new(vs.outputs[0], nt.nodes["Material Output"].inputs["Volume"])
    fog.data.materials.clear(); fog.data.materials.append(fm)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900; sc.render.film_transparent = False
    tail_eye = (TAIL_M @ Vector((-0.8, -0.6, 0))).xy
    shots = [("wake", (0.0, 0.0, 1.7), (MOUTH.x, MOUTH.y, 1.6)),
             ("tail", (tail_eye.x, tail_eye.y, 1.7), (9.0, -20.0, 1.4))]
    INFO["stills"] = {}
    for nm, eye, look in shots:
        c = G["cam"]("CamStill_" + nm, eye, look, lens=22.0); c.data.clip_end = 400
        sc.render.filepath = os.path.join(RAW, "still_%s.png" % nm); bpy.ops.render.render(write_still=True)
        INFO["stills"][nm] = dict(eye=tuple(round(v, 2) for v in eye), look=tuple(round(v, 2) for v in look), lens=22.0, W=1600, H=900)


if os.environ.get("CRASH3_MODE") == "los":
    old = json.load(open(os.path.join(RAW, "crash3.json"))); INFO["plan"] = old["plan"]; INFO["stills"] = old["stills"]
else:
    plan()
    stills()
json.dump(INFO, open(os.path.join(RAW, "crash3.json"), "w"), indent=1)
print("done crash3")
