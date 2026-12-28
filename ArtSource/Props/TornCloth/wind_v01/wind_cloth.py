# ART-CLOTH-WIND-1: the mast's short torn cloth (the approved one, ../v01, its picture part "mast2") for a wind shader. Flat, hanging straight down, tied along its top edge; the top edge's middle is the origin.
# Same cuts and same picture as the approved cloth, but 16 rows instead of 6. Two sided like the approved one (cull back). Vertex colour: red = metres below the tie / metres to the lowest tip (0 tied, 1 lowest free end); green = a number for each strip, .5 above the tears, so the strips need not move together; blue 0.
# blender -b --factory-startup -P wind_cloth.py -- <folder>
import bpy, sys, os, math, random, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../v01", H+"/../../CrashMast/v07", H+"/../../CrashMast/v06"]
from mathutils import Vector as V; import mast6, mast5, mast4, torn; from spec import CLOTH, SHEETS
mast5.RISE = 3.; mast4.MODE = "S"; mast6.cloths("S", 3); A, B = mast6.CALL[11]; WD = (B-A).length*.56; DROP = lambda u: 6.6*(1-.35*u)          # the approved cloth's own width and length
c = CLOTH["mast2"]; N, M = c["N"], c["M"]; R = 16; al = torn.alpha("mast2"); w, h = c["px"]; x0, y0 = c["at"]; W, HH = SHEETS[c["sheet"]]
J = [i*M/R for i in range(R+1)]
for s in c["slits"].values(): J[min(range(1, R), key=lambda i: abs(J[i]-s[0]))] = s[0]          # a row lies on every tear's start
cut = [0]+sorted(c["slits"])+[N]; r = random.Random(4); G = [.1, .7, .3, .95, .5, .2]; v, col, F, U, ix = [], [], [], [], {}
for s, (a, b) in enumerate(zip(cut, cut[1:])):
    ja, jb = c["slits"].get(a, (99,))[0], c["slits"].get(b, (99,))[0]
    rows = np.nonzero(al[:, int(a*w/N):int(b*w/N)].any(1))[0]; e = min(M, (rows[-1]+2)/h*M); JJ = [q for q in J if q < e-.12]+[e]
    def P(i, j):
        t = (i-a)/(b-a); d = max(0, j-ja)*(1-t)+max(0, j-jb)*t; k = min(1, d/1.0); key = (round(i, 3), round(j, 4), s if d > 0 else -1)
        if key not in ix: ix[key] = len(v); v.append(V(((i/N-.5)*WD, 0, -DROP(i/N)*j/M))); col.append(.5*(1-k)+G[s]*k)
        return ix[key]
    for i in range(a, b):
        for n, (j, j1) in enumerate(zip(JJ, JJ[1:])):
            if not al[int(j*h/M):math.ceil(j1*h/M), int(i*w/N):int((i+1)*w/N)].any(): continue
            q = [(i, j1), (i+1, j1), (i+1, j), (i, j)]; f = [P(*z) for z in q]; uv = [((x0+min(max(z[0]/N*w, .5), w-.5))/W, 1-(y0+min(max(z[1]/M*h, .5), h-.5))/HH) for z in q]
            for t in ((0, 1, 3), (1, 2, 3)) if (i+n) % 2 else ((0, 1, 2), (0, 2, 3)): F.append([f[z] for z in t]); U.append([uv[z] for z in t])
m = bpy.data.materials.new("Cloth_Torn_B"); o = torn.cloth_obj([((v, F, U), "Cloth_Torn_B")], "Cloth_Wind_S", {"Cloth_Torn_B": m}, bpy.context.scene.collection.objects.link)
low = max(-p.z for p in v); ca = o.data.color_attributes.new("Col", "FLOAT_COLOR", "CORNER"); vi = [l.vertex_index for l in o.data.loops]
for l, i in enumerate(vi): k = i % len(v); ca.data[l].color = (-v[k].z/low, col[k], 0, 1)
bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
bpy.ops.export_scene.fbx(filepath=sys.argv[sys.argv.index("--")+1]+"/Cloth_Wind_S.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False, colors_type="LINEAR")
print("CLOTH tris", len(o.data.polygons), "points a side", len(v), "size", WD, low, "rows", len(J)-1, "strips", len(cut)-1)
