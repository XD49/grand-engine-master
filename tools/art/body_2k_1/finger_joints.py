# BODY-2K-1 finger joints: v03 Index/Thumb chains vs MakeHuman (height-scaled), option B full move (ROW) and option A slide-only (LINE).
# run: blender -b Mannequin_v03_zoned.blend --python finger_joints.py -- <this folder>
import bpy, sys, json, math
from mathutils import Vector, Matrix
HERE = sys.argv[sys.argv.index("--") + 1]; sys.path.insert(0, HERE)
import body_mh, mh_base
sc = bpy.context.scene; arm = [o for o in sc.objects if o.type == "ARMATURE"][0]; mw = arm.matrix_world
B = lambda n: arm.data.bones["mixamorig:" + n]
Hd = lambda n: mw @ B(n).head_local; Tl = lambda n: mw @ B(n).tail_local
old = mh_base.TARGETS; mh_base.TARGETS = body_mh.BODY_TARGETS
ob = mh_base.load(sc.collection, "m"); mh_base.TARGETS = old; vs = mh_base.load.vs
sk = json.load(open(body_mh.SRC + "mh_rigs/default.mhskel", encoding="utf8")); J = sk["joints"]
def JT(n):
    ix = J[n]; p = [sum(vs[i][k] for i in ix) / len(ix) for k in range(3)]; return Vector((p[0], -p[2], p[1]))
zs = [v.co.z for v in ob.data.vertices]; s = 1.783 / (max(zs) - min(zs))
L = ".R" if JT("upperarm01.L____head").x < 0 else ".L"
j = lambda n: JT(n + L + "____head"); jt = lambda n: JT(n + L + "____tail")
W, K2, K5 = j("wrist"), j("finger2-1"), j("finger5-1")
# frame: MH hand rotated onto v03 hand (wrist -> index knuckle along v03 Hand -> Index2; knuckle row across like v03's palm), scaled by height only
W3 = Hd("LeftHand"); a3 = (Hd("LeftHandIndex2") - W3).normalized()
def frame(a, c):
    x = a.normalized(); z = x.cross(c).normalized(); y = z.cross(x); return Matrix((x, y, z)).transposed()
c3 = Vector((0, -1, 0))                                   # v03 palm faces down, knuckle row runs along -y (index first)
R = frame(a3, c3) @ frame(K2 - W, K2 - K5).inverted()
P = lambda p: W3 + R @ ((p - W) * s)
NEW = {"Index2": P(K2), "Index3": P(j("finger2-2")), "Index4": P(j("finger2-3")), "Index4_tail": P(jt("finger2-3")),
       "Thumb2": P(j("finger1-1")), "Thumb3": P(j("finger1-2")), "Thumb4": P(j("finger1-3")), "Thumb4_tail": P(jt("finger1-3"))}
rows = []
for ch in ("Index", "Thumb"):
    names = [ch + "1", ch + "2", ch + "3", ch + "4", ch + "4_tail"]
    for i, n in enumerate(names):
        o = Tl("LeftHand" + ch + "4") if n.endswith("tail") else Hd("LeftHand" + n)
        nw = NEW.get(n, o); on_line = ""
        # bone direction change: bone from this joint to the next
        ang = ""
        if i < 4:
            o2 = Tl("LeftHand" + ch + "4") if i == 3 else Hd("LeftHand" + names[i + 1]); n2 = NEW.get(names[i + 1], o2)
            ang = round(math.degrees((o2 - o).angle(n2 - nw)), 1)
        print("ROW|%s|%.1f|%.1f|%+.1f|%s|%.1f" % (n, (o - W3).length * 1000, (nw - W3).length * 1000, ((nw - W3).length - (o - W3).length) * 1000, ang, (nw - o).length * 1000))
print("SCALE", s, "v03 wrist-knuckle mm", (Hd("LeftHandIndex2") - W3).length * 1000, "MH", (K2 - W).length * s * 1000)
# along-line option: keep every v03 bone direction, set bone LENGTHS to MakeHuman's; Index1 and Thumb1 heads stay
for ch, seq in (("Index", ["Index1", "Index2", "Index3", "Index4", "Index4_tail"]), ("Thumb", ["Thumb1", "Thumb2", "Thumb3", "Thumb4", "Thumb4_tail"])):
    pos = Hd("LeftHand" + seq[0])
    for i in range(4):
        a, b = seq[i], seq[i + 1]
        oa = Hd("LeftHand" + a); ob_ = Tl("LeftHand" + ch + "4") if b.endswith("tail") else Hd("LeftHand" + b)
        if i == 0: ln = (NEW[b] - oa).length                    # first bone: from the kept head to MH's next joint
        else: ln = (NEW[b] - NEW[a]).length
        d = (ob_ - oa).normalized(); pos = pos + d * ln
        print("LINE|%s|old bone %.1f|new bone %.1f|new dist from wrist %.1f|moves %.1f" % (b, (ob_ - oa).length * 1000, ln * 1000, (pos - W3).length * 1000, (pos - ob_).length * 1000))
