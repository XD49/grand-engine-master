# BODY-2K-1 hands: hand-built low-poly hand laid on the frozen Mixamo "2 Chain Fingers" bones.
# The rig has thumb + index chains only, so all four fingers are weighted to the Index bones (they curl together).
# Knuckle = Index2 head, middle joint = Index3 head, as the bones sit. Palm octagon rings, hexagon fingers.
import bpy, bmesh, math
from mathutils import Vector

FINGERS = [  # name, side offset along v (m, + = thumb side), length from knuckle, width, height, knuckle pull-back
    ("index", 0.027, 0.084, 0.0185, 0.0165, 0.000),
    ("middle", 0.008, 0.091, 0.0190, 0.0170, -0.002),
    ("ring", -0.011, 0.086, 0.0180, 0.0160, 0.002),
    ("pinky", -0.029, 0.067, 0.0155, 0.0140, 0.010)]

def hexa(c, a1, a2, w, h, back_bump=0.0):
    # 6 points around c: a1 = across, a2 = towards the back of the hand
    return [c + a1 * (w / 2), c + a1 * (w * .28) + a2 * (h / 2 + back_bump), c - a1 * (w * .28) + a2 * (h / 2 + back_bump),
            c - a1 * (w / 2), c - a1 * (w * .28) - a2 * (h / 2), c + a1 * (w * .28) - a2 * (h / 2)]

def octa(c, a1, a2, w, t):
    return [c + a1 * (w / 2) + a2 * (t * .28), c + a1 * (w * .36) + a2 * (t / 2), c - a1 * (w * .36) + a2 * (t / 2), c - a1 * (w / 2) + a2 * (t * .28),
            c - a1 * (w / 2) - a2 * (t * .28), c - a1 * (w * .36) - a2 * (t / 2), c + a1 * (w * .36) - a2 * (t / 2), c + a1 * (w / 2) - a2 * (t * .28)]

def build_hand(col, arm, side="Left", name=None):
    mw = arm.matrix_world
    B = lambda n: arm.data.bones["mixamorig:%s%s" % (side, n)]
    H = lambda n: mw @ B(n).head_local
    sx = 1 if side == "Left" else -1
    wrist, k_mid, pip_mid = H("Hand"), H("HandIndex2"), H("HandIndex3")
    u = (pip_mid - k_mid).normalized()                       # finger direction
    uh = (k_mid - wrist).normalized()                        # palm direction
    v0 = Vector((0, -1, 0)); v = (v0 - u * v0.dot(u)).normalized()     # across, thumb side
    back = (u.cross(v) * -1 * sx).normalized()               # back of the hand (palm faces the other way)
    vh = (v0 - uh * v0.dot(uh)).normalized(); backh = (uh.cross(vh) * -1 * sx).normalized()
    bm = bmesh.new(); dl = bm.verts.layers.deform.verify(); groups = []
    def g(nm):
        if nm not in groups: groups.append(nm)
        return groups.index(nm)
    def ring(pts, wts):
        vs = [bm.verts.new(p) for p in pts]
        for vv in vs:
            for nm, wt in wts: vv[dl][g("mixamorig:%s%s" % (side, nm))] = wt
        return vs
    def bridge(r1, r2):
        n = len(r1)
        for j in range(n): bm.faces.new((r1[j], r1[(j + 1) % n], r2[(j + 1) % n], r2[j]))
    # palm: wrist, middle, knuckle rings
    L = (k_mid - wrist).length
    pr = [ring(octa(wrist - uh * 0.004, vh, backh, 0.058, 0.040), [("Hand", 1)]),
          ring(octa(wrist + uh * (L * 0.5) + backh * 0.002, vh, backh, 0.080, 0.031), [("Hand", 1)]),
          ring(octa(k_mid - uh * 0.002 + backh * 0.001, v, back, 0.084, 0.025), [("Hand", .35), ("HandIndex1", .65)])]
    bridge(pr[0], pr[1]); bridge(pr[1], pr[2])
    bm.faces.new(pr[2]); bm.faces.new(list(reversed(pr[0])))
    # fingers
    for nm, off, ln, w, h, pull in FINGERS:
        sp = {"index": 2, "middle": 0, "ring": -2, "pinky": -5}[nm]     # slight spread, degrees
        uu = (u + v * math.tan(math.radians(sp))).normalized()
        k = k_mid + v * off - u * pull
        pip = k + uu * (ln * 0.50); dip = pip + uu * (ln * 0.30); tip = k + uu * (ln * 0.92); end = k + uu * (ln * 0.97)
        fr = [ring(hexa(k - uu * 0.006, v, back, w, h, 0.002), [("HandIndex2", 1)]),
              ring(hexa(pip, v, back, w * .95, h * .95, 0.001), [("HandIndex2", .5), ("HandIndex3", .5)]),
              ring(hexa(dip, v, back, w * .88, h * .88), [("HandIndex3", 1)]),
              ring(hexa(tip, v, back, w * .86, h * .80), [("HandIndex3", 1)])]   # blunt pad, not a point
        for a, b in zip(fr, fr[1:]): bridge(a, b)
        cap = bm.verts.new(end - back * (h * .12)); cap[dl][g("mixamorig:%sHandIndex3" % side)] = 1
        for j in range(6): bm.faces.new((fr[-1][j], fr[-1][(j + 1) % 6], cap))
    # thumb along its bones
    t1, t2, t3, t4 = H("HandThumb1"), H("HandThumb2"), H("HandThumb3"), H("HandThumb4")
    tu = (t4 - t2).normalized(); a1 = tu.cross(back).normalized(); a2 = a1.cross(tu).normalized() * -1
    tr = [ring(hexa(t1, a1, a2, 0.026, 0.022), [("Hand", .5), ("HandThumb1", .5)]),
          ring(hexa(t2, a1, a2, 0.022, 0.019, 0.001), [("HandThumb1", .5), ("HandThumb2", .5)]),
          ring(hexa(t3, a1, a2, 0.020, 0.017), [("HandThumb2", .5), ("HandThumb3", .5)]),
          ring(hexa(t3 + (t4 - t3) * 0.50, a1, a2, 0.018, 0.015), [("HandThumb3", 1)])]
    for a, b in zip(tr, tr[1:]): bridge(a, b)
    cap = bm.verts.new(t3 + (t4 - t3) * 0.66 + a2 * 0.003); cap[dl][g("mixamorig:%sHandThumb3" % side)] = 1
    for j in range(6): bm.faces.new((tr[-1][j], tr[-1][(j + 1) % 6], cap))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name or "Hand2k_" + side); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(me.name, me); col.objects.link(ob)
    for nm in groups: ob.vertex_groups.new(name=nm)
    m = ob.modifiers.new("arm", "ARMATURE"); m.object = arm
    return ob, dict(u=u, v=v, back=back, knuckle=k_mid)

def grip(arm, side="Left", curl=(0, 72, 100), thumb=(70, 40, 40)):
    """Curl the index chain (all fingers) and the thumb towards the palm, about the hand's across axis."""
    mw = arm.matrix_world; inv = mw.inverted().to_3x3()
    def rot(bn, axis_w, deg):
        pb = arm.pose.bones["mixamorig:%s%s" % (side, bn)]; bpy.context.view_layer.update()
        h = pb.head.copy(); ax = (inv @ axis_w).normalized()
        from mathutils import Matrix
        R = Matrix.Rotation(math.radians(deg), 4, ax)
        pb.matrix = Matrix.Translation(h) @ R @ Matrix.Translation(-h) @ pb.matrix
        bpy.context.view_layer.update()
    B = lambda n: mw @ arm.data.bones["mixamorig:%s%s" % (side, n)].head_local
    u = (B("HandIndex3") - B("HandIndex2")).normalized(); v0 = Vector((0, -1, 0)); v = (v0 - u * v0.dot(u)).normalized()
    sx = 1 if side == "Left" else -1
    for bn, d in zip(("HandIndex1", "HandIndex2", "HandIndex3"), curl): rot(bn, v * -sx, d)   # fingertips towards the palm
    rot("HandThumb1", u * sx, thumb[0])   # thumb swings under the bar
    for bn, d in zip(("HandThumb2", "HandThumb3"), thumb[1:]): rot(bn, v * sx, d)   # then closes round it
