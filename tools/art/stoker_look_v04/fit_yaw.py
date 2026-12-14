# MOB-LOOK-4b: find the camera yaw (and true width) at which the symmetric G matches the director's right drawing,
# which he says is "angled a bit, not true front". Targets are the outline edges read off his right drawing
# (relative to x = 1258 px, 1200 px/m), the core centre (-0.017) and the head centre (+0.011).
import bpy, sys, math
sys.argv = ["x", "--", "none", "G", "C:/tmp"]
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v04"
__file__ = HERE + "/stoker4.py"
exec(open(HERE + "/stoker4.py", encoding="utf-8").read().split("# ------------------------------------------------------------------ scenes")[0])
st = make("G", (0, 0, 0)); bpy.context.view_layer.update()
SK = [(h, a) for h, a, f, b in [(0.245,0.112,0,0),(0.263,0.115,0,0),(0.288,0.117,0,0),(0.344,0.133,0,0),(0.371,0.140,0,0),(0.425,0.153,0,0),
      (0.490,0.158,0,0),(0.539,0.160,0,0),(0.587,0.160,0,0),(0.628,0.162,0,0),(0.668,0.165,0,0),(0.700,0.167,0,0)]]
torso = [v.co.copy() for v in st.body.data.vertices]
core = [o.matrix_world.translation.copy() for o in bpy.context.scene.objects if o.name.startswith("heat_core")][0]
def run(ws, yaw):
    c, s_ = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    pr = lambda x, y: x * ws * c - y * s_          # screen x for camera at -Y looking +Y, model yawed by `yaw`
    err = []; mids = []
    for h, a in SK:
        xs = [pr(v.x, v.y) for v in torso if abs(v.z - h) < 0.012]
        if not xs: continue
        lo, hi = min(xs), max(xs); mids.append((lo + hi) / 2); err.append(((hi - lo) / 2 - a) ** 2)
    mid = sum(mids) / len(mids)                     # outline centre on screen -> registered to the sketch's 1258
    corex = pr(core.x, core.y) - mid; headx = 0 - mid
    e = math.sqrt(sum(err) / len(err)); ec = abs(corex - (-0.017)); eh = abs(headx - 0.011)
    return e, ec, eh, corex, headx
best = []
for ws in [0.70 + 0.02 * i for i in range(16)]:
    for yaw in range(-40, 41, 5):
        e, ec, eh, cx, hx = run(ws, yaw)
        best.append((e + 0.5 * (ec + eh), ws, yaw, e, cx, hx))
best.sort()
for b in best[:12]: print("FIT score %.4f ws %.2f yaw %+d  widthRMS %.4f  core %+.3f head %+.3f" % b)
for yaw in (0, -15, -20, -25, -30):
    r = min((run(ws, yaw)[0], ws) for ws in [0.70 + 0.01 * i for i in range(31)])
    print("YAW %+d best ws %.2f widthRMS %.4f core/head" % (yaw, r[1], r[0]), ["%+.3f" % x for x in run(r[1], yaw)[3:]])
