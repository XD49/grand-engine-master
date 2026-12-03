"""Shared crown code (Art), exec'd into a build script AFTER the v02 definitions (cyl, beam, mesh_obj, hide, coll, M) are loaded.
GM crown fix (spec v03b section 4a, office/gm 36c744ec + 7605abd6), for BOTH Tall God v02 and v03b Open Bore:
  - read the highest fixed part within r 6 m from the file (expected: the folded crane heads, 31.6 m); the ball plane = that + 0.6 m;
  - the lowest point of the balls, hanging at REST (the worst case), sits on or above the ball plane and clear above the cage collar;
  - below the ball plane nothing turning goes past r 2.4 (spindle, sleeve, cage): the cage is drawn in radially to r <= 2.4,
    which gives >= 0.3 m to the tower rings (their inner edge is r 2.71);
  - the balls may fly out to r 4.5 at full revs, over the tower tops; the arms pivot from the spindle head above the plane;
  - the spindle rises from the cage collar (~33 m); the Governor's top ~36.7 m; no fixed link to the towers.
The Governor turns (with the cage); two poses are built: REST (arms 10 deg off vertical) and FULL (arms 80 deg).
"""
import math, bpy
from mathutils import Vector, Matrix

GOVR = dict(pivot_r=0.5, arm=2.4, ball=0.6, link_at=1.1, link=1.5, rest=10.0, full=80.0, cage_r=2.4, plane_clear=0.6, collar_clear=0.30)
CAGE_PREFIX = ("CrE_", "Crown_TopCollar")
OLD_GOV_PREFIX = ("Crown_Arm_", "Crown_Link_", "Crown_Ball_", "Crown_Sleeve_", "Crown_Cap")

def _verts(o):
    mw = o.matrix_world; return [mw @ v.co for v in o.data.vertices]

def crown_facts():
    """the highest FIXED part within r 6 m (not the crown, not light, not puff cards), the cage collar top"""
    best = (-1.0, None)
    for o in bpy.data.objects:
        if o.type != "MESH" or o.hide_render: continue
        n = o.name
        if n.startswith(CAGE_PREFIX + OLD_GOV_PREFIX + ("Beam_core", "Beam_halo", "BeamMouth", "TG_gov_", "Crown_")) or "_puff" in n: continue
        zs = [v.z for v in _verts(o) if math.hypot(v.x, v.y) < 6.0]
        if zs and max(zs) > best[0]: best = (max(zs), n)
    col = bpy.data.objects.get("Crown_TopCollar")
    collar_top = max(v.z for v in _verts(col)) if col else 33.17
    return {"highest_fixed_within_r6_z": round(best[0], 3), "highest_fixed_part": best[1], "collar_top_z": round(collar_top, 3)}

def draw_in_cage():
    """scale the cage (CrE hoops and ribs) in toward the axis so no part of it is past r 2.4; heights unchanged"""
    objs = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith("CrE_")]
    rmax = max(math.hypot(v.x, v.y) for o in objs for v in _verts(o))
    s = min(1.0, GOVR["cage_r"] / rmax)
    S = Matrix.Diagonal((s, s, 1.0, 1.0))
    for o in objs: o.matrix_world = S @ o.matrix_world
    bpy.context.view_layer.update()
    return {"cage_parts": len(objs), "cage_r_before": round(rmax, 3), "scale_xy": round(s, 4),
            "cage_r_after": round(max(math.hypot(v.x, v.y) for o in objs for v in _verts(o)), 3)}

def hide_old_governor():
    out = []
    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith(OLD_GOV_PREFIX) and not o.hide_render: hide(o); out.append(o.name)
    return sorted(out)

def governor_geometry(facts):
    plane = facts["highest_fixed_within_r6_z"] + GOVR["plane_clear"]
    ball_floor = max(plane, facts["collar_top_z"] + GOVR["collar_clear"])        # the balls at rest hang over the collar (r < 1.7): keep them above it
    pz = ball_floor + GOVR["ball"] + GOVR["arm"] * math.cos(math.radians(GOVR["rest"]))
    return {"ball_plane_z": round(plane, 3), "rest_ball_bottom_z": round(ball_floor, 3), "pivot_z": round(pz, 3), "top_z": round(pz + 0.4, 3),
            "base_z": facts["collar_top_z"]}

def build_governor_pose(theta_deg, cname, G):
    th = math.radians(theta_deg); pz = G["pivot_z"]; top = G["top_z"]; base = G["base_z"]; parts = []
    cyl("%s_flange" % cname, M["bronze_dk"], (0, 0), 0.9, base, base + 0.25, 32, cname)
    cyl("%s_spindle" % cname, M["iron"], (0, 0), 0.22, base + 0.25, top - 0.5, 16, cname)
    cyl("%s_head" % cname, M["bronze"], (0, 0), 0.55, pz - 0.25, pz + 0.25, 24, cname)
    cyl("%s_finial" % cname, M["gold"], (0, 0), 0.22, pz + 0.25, top, 12, cname)
    sl_z = None
    for k in range(4):
        ang = math.radians(45 + 90 * k); rad = Vector((math.cos(ang), math.sin(ang), 0))
        piv = rad * GOVR["pivot_r"] + Vector((0, 0, pz))
        dirv = rad * math.sin(th) + Vector((0, 0, -math.cos(th)))
        ball = piv + dirv * GOVR["arm"]
        beam("%s_arm%d" % (cname, k), M["bronze"], piv, ball, 0.16, 0.12, cname)
        bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=18, v_segments=12, radius=GOVR["ball"])
        bmesh.ops.translate(bm, verts=bm.verts, vec=ball)                       # baked in place: no stale transform when saved hidden
        mesh_obj("%s_ball%d" % (cname, k), bm, [M["ball"] if "ball" in M else M["gold"]], cname)
        A = piv + dirv * GOVR["link_at"]; ra = Vector((A.x, A.y, 0)).length
        sz = A.z - math.sqrt(max(0.01, GOVR["link"] ** 2 - (ra - 0.3) ** 2)); sl_z = sz
        beam("%s_link%d" % (cname, k), M["bronze_dk"], A, rad * 0.3 + Vector((0, 0, sz)), 0.1, 0.08, cname)
        cyl("%s_pivot%d" % (cname, k), M["gold"], piv, 0.12, -0.15, 0.15, 10, cname, axis=(-rad.y, rad.x, 0))
        parts.append((ball, piv))
    cyl("%s_sleeve" % cname, M["bronze_dk"], (0, 0), 0.42, sl_z - 0.2, sl_z + 0.2, 20, cname)
    ball, piv = parts[0]
    return {"theta_deg": theta_deg, "ball_centre_r": round(Vector((ball.x, ball.y)).length, 3), "ball_centre_z": round(ball.z, 3),
            "ball_bottom_z": round(ball.z - GOVR["ball"], 3), "ball_top_z": round(ball.z + GOVR["ball"], 3),
            "reach_r": round(Vector((ball.x, ball.y)).length + GOVR["ball"], 3), "sleeve_z": round(sl_z, 2), "highest_z": round(max(G["top_z"], ball.z + GOVR["ball"]), 3)}

def crown_fix(show="full"):
    """the whole fix: facts, old governor hidden, cage drawn in, both poses built; the other pose hidden from render"""
    out = {"facts": crown_facts()}
    out["old_governor_hidden"] = hide_old_governor()
    out["cage"] = draw_in_cage()
    G = governor_geometry(out["facts"]); out["geometry"] = G; out["numbers"] = dict(GOVR)
    out["rest"] = build_governor_pose(GOVR["rest"], "TG_gov_rest", G)
    out["full"] = build_governor_pose(GOVR["full"], "TG_gov_full", G)
    for o in coll("TG_gov_rest" if show == "full" else "TG_gov_full").objects: hide(o)
    out["shown_pose"] = show
    bpy.context.view_layer.update()
    return out

def crown_rule(out):
    """GM section 4a, read off the built parts (the sweep is the separate, full check)"""
    G = out["geometry"]; low = min(out["rest"]["ball_bottom_z"], out["full"]["ball_bottom_z"])
    below = []
    for cn in ("TG_gov_rest", "TG_gov_full"):
        for o in coll(cn).objects:
            for v in _verts(o):
                if v.z < G["ball_plane_z"] and math.hypot(v.x, v.y) > GOVR["cage_r"] + 1e-3: below.append(o.name); break
    return {"PASS": low >= G["ball_plane_z"] - 1e-3 and out["full"]["reach_r"] <= 4.5 and not below and out["cage"]["cage_r_after"] <= GOVR["cage_r"] + 1e-3,
            "highest_fixed_within_r6": "%s %.2f m" % (out["facts"]["highest_fixed_part"], out["facts"]["highest_fixed_within_r6_z"]),
            "ball_plane_z": G["ball_plane_z"], "lowest_ball_at_rest_z": out["rest"]["ball_bottom_z"], "reach_full_r": out["full"]["reach_r"],
            "turning_past_r24_below_plane": below, "cage_r": out["cage"]["cage_r_after"], "highest_point_full_z": out["full"]["highest_z"],
            "fixed_links_to_towers": 0}
