# Eye-height third-person check view of each M1 stage-0 grey box (home brief 11, C9; brief 10 rule 7).
# Office Art 3D, 2026-12-04. M1 = 10 building kinds (the Smelter is cut). Appends each existing s0 .blend
# (nothing rebuilt, nothing re-exported), stands the Driver beside it and shoots from a 1.7 m eye height.
# Run: blender -b --factory-startup --python tools/blender/make_m1_eye_views_s0.py
# Output: ArtSource/Buildings/<Kind>/renders/<Kind>_s0_<ver>_eye.png (ver = the asset's version). Never overwrites.
import bpy, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_colour_plan as P
import make_creatures_s0 as Cr
import make_buildings_s0 as B
R = V.R
EYE = 1.7
M1 = [("Drill", "v01"), ("BigDrill", "v01"), ("Belt", "v01"), ("Inserter", "v01"), ("Splitter", "v01"), ("Chest", "v01"),
      ("Forge", "v01"), ("Assembler", "v01"), ("Lab", "v01"), ("Wall", "v03")]
outs = {k: os.path.join(B.BASE, k, "renders", "%s_s0_%s_eye.png" % (k, v)) for k, v in M1}
for p in outs.values():
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)
for kind, ver in M1:
    V.reset(); Cr.MAT.clear(); Cr.ground()
    src = os.path.join(B.BASE, kind, "PH_%s_s0_%s.blend" % (kind, ver))
    with bpy.data.libraries.load(src, link=False) as (a, b): b.objects = list(a.objects)
    objs = [o for o in b.objects if o]
    for o in objs:
        bpy.context.scene.collection.objects.link(o)
        n = o.name.split(".")[0]
        if n.startswith("COL_") or n.startswith("Collider") or o.type in ("CAMERA", "LIGHT"): o.hide_render = True
    for o in objs:                                           # Wall: show only the Whole state
        if o.name.split(".")[0] in ("Damaged", "Wreck", "Ruin"):
            for c in [o] + list(o.children_recursive): c.hide_render = True
    bpy.context.view_layer.update()
    pts = [o.matrix_world @ Vector(c) for o in objs if o.type == "MESH" and not o.hide_render for c in o.bound_box]
    lo = Vector([min(p[i] for p in pts) for i in range(3)]); hi = Vector([max(p[i] for p in pts) for i in range(3)])
    size = max(hi.x - lo.x + 1.2, hi.y - lo.y, hi.z, 1.9)              # the Driver stands in frame too
    P.C.clear(); P.C.update(P.DRAFT)
    P.player(lo.x - 0.9, lo.y + 0.3, face=-60, fight=False)
    P.finish("haze")
    d = 3.4 + 1.5 * size
    look = Vector(((lo.x + hi.x) / 2 - 0.3, (lo.y + hi.y) / 2, max(0.95, min(EYE, hi.z * 0.5))))
    cam = R.cam("C_eye", (look.x + d * 0.45, look.y - d * 0.9, EYE), look=tuple(look), lens=30)
    V.shoot(cam, [("%s, stage 0 grey box: third person, eye height %.1f m" % (kind, EYE), "bone"),
                  ("The Driver (1.8 m) for scale. Top %.2f m" % hi.z, "bone")], outs[kind])
print("ALL DONE", flush=True)
