"""Tall God v02 CROWN FIX v01 (Art): GM spec v03b section 4a (office/gm 36c744ec + 7605abd6) applied to the approved v02 shape.
Opens ART_EngineTallGod_v02.blend READ ONLY (the approved file is never saved over) and saves ART_EngineTallGod_v02_crownfix_v01.blend.
Only the crown changes (tools/blender/lib_engine_governor_v01.py, shared with v03b Open Bore v02):
  - the v02 flyball set (Crown_Arm/Link/Ball/Sleeve_rev) and the Crown_Cap are hidden from render (kept, never moved);
  - the cage (CrE hoops and ribs) is drawn in to r <= 2.4 (>= 0.3 m to the tower rings), heights unchanged;
  - the raised Governor is built in two poses, REST and FULL (FULL shown).
Run:  blender -b --factory-startup --python tools/blender/make_art_engine_tallgod_crownfix_v01.py
Out:  ART_EngineTallGod_v02_crownfix_v01.blend, renders/ART_EngineTallGod_crownfix_check_v01.json, renders/ART_EngineTallGod_crownfix_far_s_v01.png
"""
import bpy, bmesh, os, math, json
from mathutils import Vector, Matrix
from bpy_extras.object_utils import world_to_camera_view

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC_BLEND = os.path.join(GBD, "ART_EngineTallGod_v02.blend")
V02_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_art_engine_tallgod_v02.py")
BLEND = os.path.join(GBD, "ART_EngineTallGod_v02_crownfix_v01.blend")
CHECKP = os.path.join(RD, "ART_EngineTallGod_crownfix_check_v01.json")
TESTDIR = ""; ONLY = []
def want(r): return True
def outp(n): return os.path.join(RD, "ART_EngineTallGod_crownfix_%s_v01.png" % n)
clash = [p for p in (BLEND, CHECKP, outp("far_s")) if os.path.exists(p)]
if clash: raise SystemExit("REFUSE: exists: %s" % clash)

bpy.ops.wm.open_mainfile(filepath=SRC_BLEND)
sc = bpy.context.scene
_src = open(V02_SCRIPT, encoding="utf-8").read()
_a = _src.index("# ======================= the profile"); _b = _src.index("# ======================= main =")
exec(compile(_src[_a:_b], V02_SCRIPT, "exec"), globals())
exec(compile(open(os.path.join(ROOT, "tools", "blender", "lib_engine_governor_v01.py"), encoding="utf-8").read(), "lib_engine_governor_v01.py", "exec"), globals())
REPORT = {"tallgod_crownfix_v01": {}}; RP = REPORT["tallgod_crownfix_v01"]

# the iso-fade dither the v02 file was saved with (its renders were made before the save)
nf = 0
for m in bpy.data.materials:
    if m.get("_fade"):
        nt = m.node_tree; nt.links.new(nt.nodes.get("Principled BSDF").outputs[0], nt.nodes.get("Material Output").inputs["Surface"]); del m["_fade"]; nf += 1
cur = bpy.data.objects.get("TG_build_cursor")
if cur: hide(cur)
RP["fade_stripped_materials"] = nf

S0 = snap()
build_mats()
M["ball"] = principled("OB_gov_ball", (0.70, 0.52, 0.20), 0.3, 0.85)
M["iron"] = hazed("OB_jacket_iron", (0.33, 0.32, 0.30), var=0.10, rough=0.5, metal=0.6, hmax=0.2)
cams = make_cams()
RP["crown"] = crown_fix("full")
bpy.context.view_layer.update()
S1 = snap()
moved = [n for n, (mw, nv) in S0.items() if family(n) == "play" and n in S1 and ((S1[n][0].translation - mw.translation).length > 1e-4 or S1[n][1] != nv)]
gone = [n for n in S0 if family(n) == "play" and n not in S1]
xr_moved = [n for n in S0 if family(n) == "xray" and n in S1 and (S1[n][0].translation - S0[n][0].translation).length > 1e-4]
F = {"1_play_floor_unchanged": {"PASS": not moved and not gone, "moved": moved, "gone": gone},
     "4_rev_xray": {"PASS": not xr_moved, "xray_parts_moved": xr_moved},
     "C_crown_rule": crown_rule(RP["crown"]),
     "note": "only the crown changed; the rest of the v02 function check (all PASS, 8bd85f58) stands: the body, court, stairs, dots, falls are the same objects"}
F["ALL_PASS"] = all(v.get("PASS", True) is not False for k, v in F.items() if isinstance(v, dict))
REPORT["function_check"] = F
render(cams["far_s"], "far_s")
with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1, default=str)
print("CHECK", json.dumps(F, default=str)[:1500], flush=True)
bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND, flush=True)
print("DONE", flush=True)
