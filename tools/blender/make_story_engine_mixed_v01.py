# Story pictures (Art, 2026-12-05): input renders for Codex -i, the Side 1 "mixed" engine state (director, via the Lead and the GM):
# only the SOUTH face is woken (whole v03b), the E, N and W faces and the corners stay ruin v05. Light and glow are left off: Codex paints them.
# Opens the ruin v05 blend read-only (no save), hides the Ruin_S set and the placeholder Master figures, renders one frame per card framing.
# South = -Y, east = +X (as the v04 / v05 scripts). Eevee + ray tracing (house rule). Never overwrites.
# Run (add -- --ver v02 for the re-framed shots): blender -b ArtSource/Environment/EngineGreyBox/ART_EngineRuinV05_OpenBore_v01.blend --python tools/blender/make_story_engine_mixed_v01.py
import bpy, os, math
from mathutils import Vector
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
import sys
VER = sys.argv[sys.argv.index("--ver") + 1] if "--ver" in sys.argv else "v01"
SHOTS = {   # card: (camera location, look-at, lens mm or ("ortho", scale))
    "e73_roars":  ((44.0, -48.0, 2.2), (-2.0, 0.0, 11.0), 20),          # wide, low, from the SE corner: S face left, E face right
    "e74_warm":   ((-14.0, -200.0, 140.0), (-3.0, -16.0, 4.0), ("ortho", 44)),   # iso from the S, a side face at the left edge
    "e76_factory":((-150.0, -150.0, 125.0), (-6.0, -22.0, 2.0), ("ortho", 58)),  # iso high from the SW: the ring in front of S, W face behind
    "e80_stall":  ((4.0, -34.0, 2.0), (0.0, -14.0, 8.0), 22),            # third person, close at the S face
    "e84_home":   ((95.0, -120.0, 16.0), (0.0, 0.0, 12.0), 50),          # wide from a ridge, three-quarter from the SE
}
if VER >= "v02":   # v02: e73 closer, e74 wider, e84 lower so the ground edge hides behind the horizon; others unchanged
    SHOTS = {"e73_roars": ((30.0, -36.0, 1.8), (-4.0, 0.0, 12.0), 16),
             "e74_warm": ((-14.0, -200.0, 140.0), (-3.0, -12.0, 8.0), ("ortho", 64)),
             "e84_home": ((62.0, -80.0, 4.5), (0.0, 0.0, 13.0), 40)}
if VER >= "v03":   # v03: e72 is ruin v05 ALL round (the S face not woken yet): camera at the foot of the S stair
    SHOTS = {"e72_wake": ((5.0, -33.0, 1.7), (0.0, -16.0, 7.0), 20)}
sc = bpy.context.scene
bpy.data.collections["Ruin_S"].hide_render = VER < "v03"
for o in bpy.data.objects:
    if o.name.startswith("Master_"): o.hide_render = True
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.use_compositing = False
for k, (loc, look, lens) in SHOTS.items():
    out = os.path.join(RD, "ART_EngineMixedS_%s_%s.png" % (k, VER))
    if os.path.exists(out): print("EXISTS, skip", out); continue
    cd = bpy.data.cameras.new("Cam_story_" + k); cd.clip_end = 2000
    if isinstance(lens, tuple): cd.type = "ORTHO"; cd.ortho_scale = lens[1]
    else: cd.lens = lens
    cam = bpy.data.objects.new("Cam_story_" + k, cd); sc.collection.objects.link(cam)
    cam.location = loc; cam.rotation_euler = (Vector(look) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    sc.camera = cam; sc.render.filepath = out
    bpy.ops.render.render(write_still=True); print("WROTE", out)
