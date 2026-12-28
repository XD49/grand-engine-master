# ANIM-1 step 2: build test bodies A, B, C of the masked character.
# Run: blender -b --python tools/art/anim_bodies.py -- what=A|B|C out=ArtSource/Characters/AnimCheck
import bpy, sys, os, math, json
import numpy as np
from mathutils import Vector, Quaternion
sys.path.insert(0, os.path.dirname(__file__)); import anim_lib as L

args = dict(a.split("=", 1) for a in sys.argv[sys.argv.index("--") + 1:] if "=" in a) if "--" in sys.argv else {}
WHAT = args.get("what", ""); OUT = os.path.abspath(args.get("out", "ArtSource/Characters/AnimCheck"))

# ---------- skeleton at the real joints (measured on the mesh, A-pose, left side; right = mirror x) ----------
J = {  # name: (head, tail, parent)
 "Hips": ((0, -0.06, 0.90), (0, -0.06, 1.00), None),
 "Spine": ((0, -0.06, 1.00), (0, -0.055, 1.12), "Hips"),
 "Chest": ((0, -0.055, 1.12), (0, -0.05, 1.25), "Spine"),
 "UpperChest": ((0, -0.05, 1.25), (0, -0.05, 1.44), "Chest"),
 "Neck": ((0, -0.07, 1.46), (0, -0.09, 1.56), "UpperChest"),
 "Head": ((0, -0.09, 1.56), (0, -0.10, 1.76), "Neck"),
}
LS = {
 "Shoulder": ((0.035, -0.04, 1.41), (0.205, -0.04, 1.37), "UpperChest"),
 "UpperArm": ((0.205, -0.04, 1.37), (0.405, -0.075, 1.16), "Shoulder"),
 "LowerArm": ((0.405, -0.075, 1.16), (0.565, -0.15, 1.00), "UpperArm"),
 "ForeArmTwist": ((0.485, -0.112, 1.08), (0.565, -0.15, 1.00), "LowerArm"),
 "Hand": ((0.565, -0.15, 1.00), (0.605, -0.165, 0.93), "LowerArm"),
 "IndexProximal": ((0.605, -0.165, 0.93), (0.62, -0.17, 0.895), "Hand"),
 "IndexIntermediate": ((0.62, -0.17, 0.895), (0.625, -0.17, 0.865), "IndexProximal"),
 "IndexDistal": ((0.625, -0.17, 0.865), (0.62, -0.17, 0.84), "IndexIntermediate"),
 "ThumbProximal": ((0.56, -0.19, 0.975), (0.555, -0.21, 0.935), "Hand"),
 "ThumbIntermediate": ((0.555, -0.21, 0.935), (0.55, -0.22, 0.905), "ThumbProximal"),
 "ThumbDistal": ((0.55, -0.22, 0.905), (0.548, -0.225, 0.88), "ThumbIntermediate"),
 "UpperLeg": ((0.105, -0.06, 0.88), (0.165, -0.06, 0.475), "Hips"),
 "LowerLeg": ((0.165, -0.06, 0.475), (0.19, -0.01, 0.105), "UpperLeg"),
 "Foot": ((0.19, -0.01, 0.105), (0.20, -0.15, 0.035), "LowerLeg"),
 "Toes": ((0.20, -0.15, 0.035), (0.20, -0.235, 0.03), "Foot"),
}
for side, sx in (("Left_", 1), ("Right_", -1)):
    for n, (h, t, p) in LS.items():
        par = p if p in J else side + p
        J[side + n] = ((sx * h[0], h[1], h[2]), (sx * t[0], t[1], t[2]), par)

def gear_mask(P, parts=("pack", "hose", "rods", "joins")):
    """Backpack + hose loops: bound as ONE rigid piece to UpperChest so nothing stretches (ANIM-1 round 2)."""
    x, y, z = P[:, 0], P[:, 1], P[:, 2]
    pack = (y > 0.12) & (z > 0.98)
    hose = (y > 0.10) & (z <= 0.98) & (z > 0.45) & ~((np.abs(x) < 0.13) & (z < 0.85))
    # side cables + lower hose ends at the coat edge (Unity round: one ran hand-height to hip and stretched)
    rods = (np.abs(x) > 0.27) & (z > 0.45) & (z < 1.18) & ~np.isin(regions(P), [1, 2])
    # hose runs where they join the coat side behind the hip (round 3: they still shared chest + thigh weight)
    joins = (np.abs(x) > 0.24) & (y > 0.0) & (z > 0.68) & (z < 0.96) & ~np.isin(regions(P), [1, 2])
    sel = {"pack": pack, "hose": hose, "rods": rods, "joins": joins}
    return np.logical_or.reduce([sel[k] for k in parts])

def regions(P):
    """0 torso, 1 left arm, 2 right arm, 3 left leg, 4 right leg (A-pose source coordinates)."""
    def segd(n):
        a, b = V(n), V(n, 1); ab = b - a
        t = np.clip(((P - a) @ ab) / (ab @ ab), 0, 1); return np.linalg.norm(P - (a + t[:, None] * ab), axis=1)
    D = [np.minimum.reduce([segd(n) for n in ("Hips", "Spine", "Chest", "UpperChest", "Neck", "Head")]) / 0.24]
    for s_ in ("Left_", "Right_"):
        D.append(np.minimum.reduce([segd(s_ + n) for n in ("UpperArm", "LowerArm", "Hand", "IndexProximal", "IndexDistal", "ThumbProximal", "ThumbDistal")]) / 0.10)
    for s_ in ("Left_", "Right_"):
        D.append(np.minimum.reduce([segd(s_ + n) for n in ("UpperLeg", "LowerLeg", "Foot", "Toes")]) / 0.12)
    reg = np.argmin(np.array(D), 0); x, z = P[:, 0], P[:, 2]
    reg[(np.isin(reg, [3, 4])) & (z > 0.95)] = 0
    reg[(np.isin(reg, [1, 2])) & (np.abs(x) < 0.17)] = 0
    low = z < 0.64; reg[low] = np.where(x[low] >= 0, 3, 4)
    return reg

def make_skeleton(name="Armature"):
    ad = bpy.data.armatures.new(name); ob = bpy.data.objects.new(name, ad)
    bpy.context.scene.collection.objects.link(ob); bpy.context.view_layer.objects.active = ob
    bpy.ops.object.mode_set(mode="EDIT")
    for n, (h, t, p) in J.items():
        b = ad.edit_bones.new(n); b.head = h; b.tail = t
    for n, (h, t, p) in J.items():
        b = ad.edit_bones[n]
        if p: b.parent = ad.edit_bones[p]; b.use_connect = (Vector(ad.edit_bones[p].tail) - Vector(h)).length < 1e-4 and "Twist" not in n
        d = (Vector(t) - Vector(h)).normalized()
        b.align_roll(Vector((0, 0, 1)) if abs(d.z) < 0.75 else Vector((0, -1, 0)))
    bpy.ops.object.mode_set(mode="OBJECT")
    ad.display_type = "STICK"; ob.show_in_front = True
    return ob

def smoothstep(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0), 0, 1); return t * t * (3 - 2 * t)

def V(n, i=0): return np.array(J[n][i], dtype=float)

def clean_weights(mesh, arm):
    """Region from Blender heat weights; blends rewritten as clean joint bands (the hand-painting step)."""
    # 1) region per vertex: nearest limb capsule, distance scaled by limb thickness (heat weighting fails on this mesh)
    mesh.parent = arm; mod = mesh.modifiers.new("Armature", "ARMATURE"); mod.object = arm
    for g in list(mesh.vertex_groups): mesh.vertex_groups.remove(g)
    names = [b.name for b in arm.data.bones]; nb = len(names); idx = {n: i for i, n in enumerate(names)}
    P = np.array([v.co[:] for v in mesh.data.vertices]); nv = len(P)
    def segd(n):
        a, b = V(n), V(n, 1); ab = b - a
        t = np.clip(((P - a) @ ab) / (ab @ ab), 0, 1); return np.linalg.norm(P - (a + t[:, None] * ab), axis=1)
    regs = ["Torso", "LeftArm", "RightArm", "LeftLeg", "RightLeg"]
    torso = np.minimum.reduce([segd(n) for n in ("Hips", "Spine", "Chest", "UpperChest", "Neck", "Head")]) / 0.24
    D = [torso]
    for s_ in ("Left_", "Right_"):
        D.append(np.minimum.reduce([segd(s_ + n) for n in ("UpperArm", "LowerArm", "Hand", "IndexProximal", "IndexDistal", "ThumbProximal", "ThumbDistal")]) / 0.10)
    for s_ in ("Left_", "Right_"):
        D.append(np.minimum.reduce([segd(s_ + n) for n in ("UpperLeg", "LowerLeg", "Foot", "Toes")]) / 0.12)
    reg = np.argmin(np.array(D), 0)
    x, y, z = P[:, 0], P[:, 1], P[:, 2]
    reg[(np.isin(reg, [3, 4])) & (z > 0.95)] = 0
    reg[(np.isin(reg, [1, 2])) & (np.abs(x) < 0.17)] = 0
    # below the coat hem everything is leg (by side); the hands never reach that low
    low = z < 0.64
    reg[low] = np.where(x[low] >= 0, 3, 4)
    W = np.zeros((nv, nb))
    def add(mask, n, w): W[mask, idx[n]] += w[mask] if hasattr(w, "__len__") else w
    # 2) torso: spine bands by height
    T = reg == 0
    zs = [("Hips", -9), ("Spine", 1.00), ("Chest", 1.12), ("UpperChest", 1.25), ("Neck", 1.45), ("Head", 1.565)]
    band = {"Spine": .05, "Chest": .05, "UpperChest": .06, "Neck": .035, "Head": .03}
    share = np.zeros((nv, len(zs))); share[:, 0] = 1
    for k in range(1, len(zs)):
        n, zj = zs[k]; s = smoothstep(zj - band[n], zj + band[n], z)
        share[:, k] = s; share[:, k - 1] -= s
    share = np.clip(share, 0, 1)
    # hood/head override: everything high and central goes to the head
    headm = (z > 1.60) | ((z > 1.52) & (np.abs(x) < 0.11) & (y < -0.02))
    if WHAT == "B3":   # round 4: the whole mask + respirator on Head (B split it Neck/Head at the chin -> hinge line across the face)
        headm |= (z > 1.43) & (np.abs(x) < 0.12) & (y < -0.08)
    share[headm] = 0; share[headm, 5] = 1
    # backpack (rigid on UpperChest) and its hoses (hang from the pack, gradient to the hips)
    pack = gear_mask(P); hose = pack
    share[pack] = 0; share[pack, 3] = 1
    for k, (n, _) in enumerate(zs): add(T, n, share[:, k])
    # clavicle: top of the shoulder follows the Shoulder bone
    for side, sx in (("Left_", 1), ("Right_", -1)):
        cl = T & (sx * x > 0.08) & ~pack & ~headm
        wcl = 0.75 * smoothstep(0.08, 0.20, sx * x) * smoothstep(1.24, 1.36, z)
        W[cl] *= (1 - wcl[cl])[:, None]; add(cl, side + "Shoulder", wcl)
    # coat skirt: blends from the hips toward the thighs at the hem (front and sides), back stays on the hips
    sk = T & (z < 0.95) & ~hose
    wsk = 0.5 * smoothstep(0.95, 0.66, z) * smoothstep(0.10, -0.10, y)
    sL = np.clip(0.5 + x / 0.10, 0, 1)
    if WHAT == "B3":   # round 4: front hem fully on the nearer thigh (A: 90-96 %), like trousers, so it stays in front of the knee
        wsk = smoothstep(0.95, 0.74, z) * smoothstep(0.10, -0.10, y); sL = np.clip(0.5 + x / 0.06, 0, 1)
    W[sk] *= (1 - wsk[sk])[:, None]
    add(sk, "Left_UpperLeg", wsk * sL); add(sk, "Right_UpperLeg", wsk * (1 - sL))
    # 3) legs: hip / knee / ankle / ball bands along the chain
    for side, sx, ri in (("Left_", 1, 3), ("Right_", -1, 4)):
        m = reg == ri
        hipw = smoothstep(0.80, 0.95, z)            # top of the pants into the hips
        knee = smoothstep(0.475 - 0.065, 0.475 + 0.065, z)   # 1 above knee
        ank = smoothstep(0.105 - 0.035, 0.105 + 0.045, z)    # 1 above ankle
        toe = smoothstep(-0.115, -0.165, y) * (z < 0.10)
        w_hips = hipw; rest = 1 - w_hips
        w_thigh = rest * knee; w_shin = rest * (1 - knee) * ank; w_foot = rest * (1 - knee) * (1 - ank)
        w_toe = w_foot * toe; w_foot = w_foot - w_toe
        add(m, "Hips", w_hips); add(m, side + "UpperLeg", w_thigh); add(m, side + "LowerLeg", w_shin)
        add(m, side + "Foot", w_foot); add(m, side + "Toes", w_toe)
    # 4) arms: shoulder / elbow / wrist bands along the chain, forearm twist, mitten hand
    for side, sx, ri in (("Left_", 1, 1), ("Right_", -1, 2)):
        m = reg == ri
        S, E, Wr = V(side + "UpperArm"), V(side + "LowerArm"), V(side + "Hand")
        du = (E - S) / np.linalg.norm(E - S); dl = (Wr - E) / np.linalg.norm(Wr - E)
        de = (du + dl) / np.linalg.norm(du + dl)
        Hn = V(side + "Hand", 1); dh = (Hn - Wr) / np.linalg.norm(Hn - Wr); dw = (dl + dh) / np.linalg.norm(dl + dh)
        us = (P - S) @ du; ue = (P - E) @ de; uw = (P - Wr) @ dw
        a_sh = smoothstep(-0.03, 0.07, us)        # 0 torso side, 1 upper arm
        a_el = smoothstep(-0.045, 0.045, ue)
        a_wr = smoothstep(-0.02, 0.03, uw)
        w_up = a_sh * (1 - a_el); w_lo = a_sh * a_el * (1 - a_wr); w_ha = a_sh * a_el * a_wr
        w_torso = 1 - a_sh
        # forearm twist: share of the lower arm grows toward the wrist
        sfa = np.clip(((P - E) @ dl) / np.linalg.norm(Wr - E), 0, 1)
        tw = 0.5 * smoothstep(0.25, 0.95, sfa)
        add(m, side + "UpperArm", w_up); add(m, side + "LowerArm", w_lo * (1 - tw)); add(m, side + "ForeArmTwist", w_lo * tw)
        add(m, side + "Shoulder", w_torso * 0.6); add(m, "UpperChest", w_torso * 0.4)
        # hand: palm, thumb, finger block by nearest segment
        segs = ["Hand", "ThumbProximal", "ThumbIntermediate", "ThumbDistal", "IndexProximal", "IndexIntermediate", "IndexDistal"]
        D = []
        for s_ in segs:
            a, b = V(side + s_), V(side + s_, 1); ab = b - a
            t = np.clip(((P - a) @ ab) / (ab @ ab), 0, 1); q = a + t[:, None] * ab
            D.append(np.linalg.norm(P - q, axis=1))
        D = np.array(D).T; near = np.argmin(D, 1)
        hm = m & (w_ha > 0)
        for k, s_ in enumerate(segs):
            add(hm & (near == k), side + s_, w_ha)
    # 5) smooth across the mesh a little (as a painter would blur the seams), normalise, cap 4 influences
    me = mesh.data
    E_ = np.array([e.vertices[:] for e in me.edges])
    for _ in range(3):
        acc = np.zeros_like(W); cnt = np.zeros(nv)
        np.add.at(acc, E_[:, 0], W[E_[:, 1]]); np.add.at(acc, E_[:, 1], W[E_[:, 0]])
        np.add.at(cnt, E_[:, 0], 1); np.add.at(cnt, E_[:, 1], 1)
        nb_avg = acc / np.maximum(cnt, 1)[:, None]
        # keep the rigid pack and the head solid
        keep = pack | headm
        W = np.where(keep[:, None], W, 0.5 * W + 0.5 * nb_avg)
    W[W < 0.02] = 0
    order = np.argsort(-W, 1)
    for i in range(nv): W[i, order[i, 4:]] = 0
    W /= np.maximum(W.sum(1), 1e-9)[:, None]
    for g in list(mesh.vertex_groups): mesh.vertex_groups.remove(g)
    groups = [mesh.vertex_groups.new(name=n) for n in names]
    for j in range(nb):
        nz = np.nonzero(W[:, j])[0]
        for i in nz: groups[j].add([int(i)], float(W[i, j]), "REPLACE")
    mesh["region"] = [int(r) for r in reg]; mesh["gear"] = [int(g) for g in pack]
    return {"regions": {r: int((reg == k).sum()) for k, r in enumerate(regs)}}

def pose_to_dirs(arm, targets):
    """Turn listed bones (parents first) so they point along the given armature-space directions."""
    pb = arm.pose.bones; acc = {}
    for p in pb: p.rotation_mode = "QUATERNION"; p.rotation_quaternion = (1, 0, 0, 0)
    spec = {}
    for b in arm.data.bones:   # bones are in hierarchy order
        par = acc[b.parent.name] if b.parent else Quaternion()
        own = Quaternion()
        if b.name in targets:
            cur = par @ (b.tail_local - b.head_local).normalized()
            own = cur.rotation_difference(Vector(targets[b.name]).normalized())
        acc[b.name] = own @ par
        R = b.matrix_local.to_quaternion()
        pb[b.name].rotation_quaternion = R.inverted() @ (par.inverted() @ own @ par) @ R

def bake_rest(arm, mesh):
    """Apply the current pose to the mesh and make it the new rest pose (keeps the weights)."""
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action="DESELECT"); bpy.context.view_layer.objects.active = mesh; mesh.select_set(True)
    mod = next(m for m in mesh.modifiers if m.type == "ARMATURE")
    bpy.ops.object.modifier_apply(modifier=mod.name)
    bpy.context.view_layer.objects.active = arm; arm.select_set(True)
    bpy.ops.object.mode_set(mode="POSE"); bpy.ops.pose.select_all(action="SELECT")
    bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode="OBJECT")
    mod = mesh.modifiers.new("Armature", "ARMATURE"); mod.object = arm

def tpose(arm, mesh, side_names):
    tg = {}
    for side, sx in (("Left_", 1), ("Right_", -1)):
        for n in side_names: tg[side + n] = (sx, 0, 0)
    pose_to_dirs(arm, tg); bake_rest(arm, mesh)

PART = {"Head": "Head", "Neck": "Head", "UpperChest": "UpperChest", "Chest": "UpperChest", "Spine": "UpperChest", "Hips": "Hips"}
for _s in ("Left_", "Right_"):
    PART.update({_s + "Shoulder": "UpperChest", _s + "UpperArm": _s + "UpperArm", _s + "LowerArm": _s + "LowerArm",
                 _s + "ForeArmTwist": _s + "LowerArm", _s + "UpperLeg": _s + "UpperLeg", _s + "LowerLeg": _s + "LowerLeg",
                 _s + "Foot": _s + "Foot", _s + "Toes": _s + "Foot"})
    for _f in ("Hand", "IndexProximal", "IndexIntermediate", "IndexDistal", "ThumbProximal", "ThumbIntermediate", "ThumbDistal"):
        PART[_s + _f] = _s + "Hand"

def rigid_parts(mesh, arm, overlap=0.40):
    """Cut the weighted mesh into rigid parts, each 100% on one bone. Faces in a joint band go to both
    neighbours (overlap hides the joint); cut ends get dark caps. Coat skirt: front panels ride the thighs, back the hips."""
    import bmesh
    me = mesh.data; nv = len(me.vertices)
    gname = {g.index: g.name for g in mesh.vertex_groups}
    pw = [dict() for _ in range(nv)]
    for v in me.vertices:
        for g in v.groups:
            p = PART.get(gname[g.group])
            if p: pw[v.index][p] = pw[v.index].get(p, 0) + g.weight
    region = list(mesh["region"])
    co = [v.co.copy() for v in me.vertices]
    def skirt(vi):   # coat skirt panel rule (rest-pose coordinates, torso region below the waist)
        c = co[vi]
        if region[vi] != 0 or c.z >= 0.95 or c.z < 0.6: return None
        if c.y > 0.05 and abs(c.x) > 0.08: return "Hips"            # hoses and back
        if c.y >= -0.02: return "Hips"
        return "Left_UpperLeg" if c.x >= 0 else "Right_UpperLeg"
    src = bmesh.new(); src.from_mesh(me); src.faces.ensure_lookup_table(); src.verts.ensure_lookup_table()
    uv = src.loops.layers.uv.active
    face_parts = []
    for f in src.faces:
        ps = set()
        sk = [skirt(v.index) for v in f.verts]
        if all(sk):
            ps.update(sk)
            # front panels overlap each other at the centre seam
            if any(abs(co[v.index].x) < 0.03 for v in f.verts) and "Hips" not in ps: ps.update(("Left_UpperLeg", "Right_UpperLeg"))
        else:
            tot = {}
            for v in f.verts:
                for p, w in pw[v.index].items(): tot[p] = max(tot.get(p, 0), w)
            best = max(tot, key=tot.get)
            ps = {p for p, w in tot.items() if w >= overlap} | {best}
        face_parts.append(ps)
    parts = sorted({p for ps in face_parts for p in ps})
    out = bmesh.new(); ouv = out.loops.layers.uv.new("UVMap")
    dl = out.verts.layers.deform.verify()
    gi = {p: i for i, p in enumerate(parts)}
    capfaces = []
    for p in parts:
        vmap = {}; made = []
        for f, ps in zip(src.faces, face_parts):
            if p not in ps: continue
            vs = []
            for v in f.verts:
                if v.index not in vmap:
                    nvv = out.verts.new(v.co); nvv[dl][gi[p]] = 1.0; vmap[v.index] = nvv
                vs.append(vmap[v.index])
            try:
                nf = out.faces.new(vs); nf.material_index = f.material_index; nf.smooth = f.smooth
                for l_new, l_old in zip(nf.loops, f.loops): l_new[ouv].uv = l_old[uv].uv
                made.append(nf)
            except ValueError: pass
        # cap the cut ends: boundary edges that were interior in the source mesh
        out.edges.ensure_lookup_table()
        inv = {nvv: k for k, nvv in vmap.items()}
        cut = []
        for f in made:
            for e in f.edges:
                if e.is_boundary:
                    a, b = inv[e.verts[0]], inv[e.verts[1]]
                    se = src.edges.get((src.verts[a], src.verts[b]))
                    if se is not None and len(se.link_faces) == 2: cut.append(e)
        if cut:
            r = bmesh.ops.holes_fill(out, edges=list(set(cut)), sides=0)
            # cone each cap into the part's bone axis so it sits inside the neighbour, not as a flat lid
            bb = arm.data.bones[p]; a_, b_ = bb.head_local, bb.tail_local
            pk = bmesh.ops.poke(out, faces=r["faces"])
            for v in pk["verts"]:
                ab = b_ - a_; t = max(0.0, min(1.0, (v.co - a_).dot(ab) / ab.dot(ab)))
                v.co = a_ + ab * t; v[dl][gi[p]] = 1.0
            for f in pk["faces"]: f.material_index = 1; capfaces.append(f)
    # joint pads: low ellipsoids at the big joints, like a padded suit; each rides the parent part
    pads = [("UpperArm", "head", "UpperChest", 0.105), ("LowerArm", "head", "UpperArm", 0.082),
            ("Hand", "head", "LowerArm", 0.058), ("LowerLeg", "head", "UpperLeg", 0.092)]
    for side in ("Left_", "Right_"):
        for bn, end, owner, rad in pads:
            own = owner if owner == "UpperChest" else side + owner
            if own not in gi: continue
            c = arm.data.bones[side + bn].head_local
            # size from the real limb: 85% of the median surface distance near the joint, so it hides at rest
            ax = (arm.data.bones[side + bn].tail_local - c).normalized()
            dd = [((co[i] - c) - ax * (co[i] - c).dot(ax)).length for i in range(nv)
                  if abs((co[i] - c).dot(ax)) < 0.03 and (co[i] - c).length < rad * 1.6]
            if dd: dd.sort(); rad = 0.85 * dd[len(dd) // 2]
            r = bmesh.ops.create_uvsphere(out, u_segments=10, v_segments=6, radius=rad)
            for v in r["verts"]:
                v.co = v.co + c; v[dl][gi[own]] = 1.0
            for f in {f for v in r["verts"] for f in v.link_faces}: f.material_index = 2
    out.normal_update()
    nm = bpy.data.meshes.new(mesh.name + "_rigid"); out.to_mesh(nm); out.free(); src.free()
    for m in me.materials: nm.materials.append(m)
    cap = bpy.data.materials.new("cap_dark"); cap.use_nodes = True
    cap.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.05, 0.055, 0.06, 1)
    pad = bpy.data.materials.new("pad_grey"); pad.use_nodes = True
    pb_ = pad.node_tree.nodes["Principled BSDF"]; pb_.inputs["Base Color"].default_value = (0.035, 0.04, 0.045, 1)
    pb_.inputs["Roughness"].default_value = 0.85
    while len(nm.materials) < 1: nm.materials.append(None)
    while len(nm.materials) > 1: nm.materials.pop()
    nm.materials.append(cap); nm.materials.append(pad)
    ob = bpy.data.objects.new("Body_C", nm); bpy.context.scene.collection.objects.link(ob)
    for p in parts: ob.vertex_groups.new(name=p)
    ob.parent = arm; md = ob.modifiers.new("Armature", "ARMATURE"); md.object = arm
    bpy.data.objects.remove(mesh)
    ob["parts"] = len(parts)
    return ob

# ---------------- C2: closed rounded parts with real overlap ----------------
def _basis(u):
    a = Vector((0, 0, 1)) if abs(u.z) < 0.9 else Vector((0, -1, 0))
    e1 = u.cross(a).normalized(); e2 = u.cross(e1).normalized(); return e1, e2

def loft(bm, dl, gidx, P, sel, a, b, meas=(0.0, 1.0), ext0=0.0, ext1=0.0, shrink0=1.0, seg=14, nst=9, pct=88, pad=1.0):
    """Closed elliptical tube along a->b fitted to the points P[sel]; rounded caps; returns nothing (adds to bm)."""
    a, b = Vector(a), Vector(b); L = (b - a).length; u = (b - a) / L; e1, e2 = _basis(u)
    Q = P[sel] - np.array(a[:]); tq = Q @ np.array(u[:]); q1 = Q @ np.array(e1[:]); q2 = Q @ np.array(e2[:])
    ts = np.linspace(-ext0, L + ext1, nst); prof = []
    for t in ts:
        tm = np.clip(t, meas[0] * L, meas[1] * L); w = max(0.03, L / nst)
        m = np.abs(tq - tm) < w
        if m.sum() < 6: m = np.argsort(np.abs(tq - tm))[:20]
        c1, c2 = np.median(q1[m]), np.median(q2[m])
        r1 = np.percentile(np.abs(q1[m] - c1), pct) * pad; r2 = np.percentile(np.abs(q2[m] - c2), pct) * pad
        prof.append([t, c1, c2, max(r1, 0.015), max(r2, 0.015)])
    prof = np.array(prof)
    for k in (1, 2, 3, 4):   # smooth the profile
        prof[1:-1, k] = 0.25 * prof[:-2, k] + 0.5 * prof[1:-1, k] + 0.25 * prof[2:, k]
    # shrink the head end so it slides inside the parent part
    if shrink0 != 1.0:
        f = np.clip((prof[:, 0] - prof[0, 0]) / max(1e-6, (ext0 + 0.06)), 0, 1)
        prof[:, 3] *= shrink0 + (1 - shrink0) * f; prof[:, 4] *= shrink0 + (1 - shrink0) * f
    rings = []
    def ring(t, c1, c2, r1, r2):
        o = a + u * t + e1 * c1 + e2 * c2; vs = []
        for i in range(seg):
            th = 2 * math.pi * i / seg
            v = bm.verts.new(o + e1 * (r1 * math.cos(th)) + e2 * (r2 * math.sin(th))); v[dl][gidx] = 1.0; vs.append(v)
        return vs
    # rounded caps: 3 shrinking rings at each end
    t0, c10, c20, r10, r20 = prof[0]; t1, c11, c21, r11, r21 = prof[-1]
    for k in (3, 2, 1):
        ang = k / 4 * math.pi / 2; rings.append(ring(t0 - math.sin(ang) * 0.6 * min(r10, r20), c10, c20, r10 * math.cos(ang), r20 * math.cos(ang)))
    for row in prof: rings.append(ring(*row))
    for k in (1, 2, 3):
        ang = k / 4 * math.pi / 2; rings.append(ring(t1 + math.sin(ang) * 0.6 * min(r11, r21), c11, c21, r11 * math.cos(ang), r21 * math.cos(ang)))
    fs = []
    for A_, B_ in zip(rings[:-1], rings[1:]):
        for i in range(seg):
            fs.append(bm.faces.new((A_[i], A_[(i + 1) % seg], B_[(i + 1) % seg], B_[i])))
    fs.append(bm.faces.new(list(reversed(rings[0])))); fs.append(bm.faces.new(rings[-1]))
    return fs

def ellipsoid(bm, dl, gidx, c, r, seg=12, rows=7):
    res = bmesh_ops().create_uvsphere(bm, u_segments=seg, v_segments=rows, radius=1.0)
    for v in res["verts"]:
        v.co = Vector((v.co.x * r[0], v.co.y * r[1], v.co.z * r[2])) + Vector(c); v[dl][gidx] = 1.0
    return list({f for v in res["verts"] for f in v.link_faces})

def bmesh_ops():
    import bmesh; return bmesh.ops

def hull(bm, dl, gidx, pts, grow=0.0):
    import bmesh
    c = pts.mean(0); vs = [bm.verts.new(Vector(p + (p - c) / max(1e-6, np.linalg.norm(p - c)) * grow)) for p in pts]
    r = bmesh.ops.convex_hull(bm, input=vs)
    used = {v for f in r["geom"] if isinstance(f, bmesh.types.BMFace) for v in f.verts}
    bmesh.ops.delete(bm, geom=[v for v in vs if v not in used and v.is_valid], context="VERTS")
    for v in used: v[dl][gidx] = 1.0
    return [f for f in r["geom"] if isinstance(f, bmesh.types.BMFace)]

def panel(bm, dl, gidx, P, sel, th0, th1, z0, z1, cx=0.0, cy=-0.05, nth=7, nz=6, thick=0.03):
    """Thick curved coat panel (closed) between angles th0..th1 (rad, about the body axis) and heights z0..z1."""
    Q = P[sel]; ang = np.arctan2(Q[:, 1] - cy, Q[:, 0] - cx); rad = np.hypot(Q[:, 0] - cx, Q[:, 1] - cy)
    ths = np.linspace(th0, th1, nth); zs = np.linspace(z1, z0, nz); R = np.zeros((nz, nth))
    for i, zz in enumerate(zs):
        for j, t in enumerate(ths):
            d = np.angle(np.exp(1j * (ang - t)))
            m = (np.abs(d) < 0.35) & (np.abs(Q[:, 2] - zz) < 0.06)
            R[i, j] = np.percentile(rad[m], 70) if m.sum() > 4 else np.nan
    R = np.minimum(np.where(np.isnan(R), np.nanmedian(R), R), 0.27) + 0.01
    for i in range(1, nz): R[i] = np.maximum(R[i], R[i - 1] * 0.97)   # a hanging panel only widens downward
    outer = [[None] * nth for _ in range(nz)]; inner = [[None] * nth for _ in range(nz)]
    for i, zz in enumerate(zs):
        for j, t in enumerate(ths):
            for grid, rr in ((outer, R[i, j]), (inner, R[i, j] - thick)):
                v = bm.verts.new((cx + rr * math.cos(t), cy + rr * math.sin(t), zz)); v[dl][gidx] = 1.0; grid[i][j] = v
    fs = []
    for i in range(nz - 1):
        for j in range(nth - 1):
            fs.append(bm.faces.new((outer[i][j], outer[i + 1][j], outer[i + 1][j + 1], outer[i][j + 1])))
            fs.append(bm.faces.new((inner[i][j], inner[i][j + 1], inner[i + 1][j + 1], inner[i + 1][j])))
    for i in range(nz - 1):
        fs.append(bm.faces.new((outer[i][0], inner[i][0], inner[i + 1][0], outer[i + 1][0])))
        fs.append(bm.faces.new((outer[i][-1], outer[i + 1][-1], inner[i + 1][-1], inner[i][-1])))
    for j in range(nth - 1):
        fs.append(bm.faces.new((outer[0][j], outer[0][j + 1], inner[0][j + 1], inner[0][j])))
        fs.append(bm.faces.new((outer[-1][j], inner[-1][j], inner[-1][j + 1], outer[-1][j + 1])))
    return fs

def closed_parts(mesh, arm):
    """C2: every part a closed, rounded shape bound 100% to one bone; ends slide inside the neighbour;
    pauldrons over the shoulders; coat skirt as four hanging panels; pack as one rigid block; hoses left out."""
    import bmesh
    me = mesh.data; P = np.array([v.co[:] for v in me.vertices]); nv = len(P)
    gname = {g.index: g.name for g in mesh.vertex_groups}
    best = [None] * nv; bw = np.zeros(nv)
    for v in me.vertices:
        for g in v.groups:
            if g.weight > bw[v.index]: bw[v.index] = g.weight; best[v.index] = PART.get(gname[g.group], gname[g.group])
    best = np.array([b or "" for b in best]); reg = np.array(mesh["region"]); gear = np.array(mesh["gear"]).astype(bool)
    x, y, z = P.T
    bones = [b.name for b in arm.data.bones]; gi = {n: i for i, n in enumerate(bones)}
    H = lambda n: arm.data.bones[n].head_local.copy(); T = lambda n: arm.data.bones[n].tail_local.copy()
    bm = bmesh.new(); dl = bm.verts.layers.deform.verify(); mats = {}
    def tag(fs, mi):
        for f in fs: f.material_index = mi
    COAT, PANTS, BOOT, HOOD, METAL, PAD = range(6)
    torso = (reg == 0) & ~gear
    # torso: hips/belt block and chest; chest bottom wider so it slides over the belt
    tag(loft(bm, dl, gi["Hips"], P, torso & (z > 0.93) & (z < 1.08), (0, -0.05, 0.84), (0, -0.05, 1.08), meas=(0.5, 1.0), nst=6), COAT)
    tag(loft(bm, dl, gi["UpperChest"], P, torso & (z > 1.0) & (z < 1.5) & (np.abs(x) < 0.25), (0, -0.05, 1.02), (0, -0.05, 1.50), ext0=0.04, nst=9, pct=78), COAT)
    # hood + head
    headv = (z > 1.47) & (np.abs(x) < 0.2) & ~gear
    tag(loft(bm, dl, gi["Head"], P, headv, (0, -0.09, 1.46), (0, -0.09, 1.81), meas=(0.1, 0.9), ext0=0.02, ext1=-0.06, nst=8), HOOD)
    # pack: one rigid block
    pk = gear & (z > 0.98)
    tag(hull(bm, dl, gi["UpperChest"], P[pk][::3]), METAL)
    # coat skirt: four panels
    coat = torso & (z < 0.99) & (z > 0.6)
    d = math.radians
    tag(panel(bm, dl, gi["Left_UpperLeg"], P, coat, d(-92), d(-5), 0.64, 0.94), COAT)
    tag(panel(bm, dl, gi["Right_UpperLeg"], P, coat, d(-175), d(-88), 0.64, 0.94), COAT)
    tag(panel(bm, dl, gi["Hips"], P, coat, d(-8), d(92), 0.64, 0.94), COAT)
    tag(panel(bm, dl, gi["Hips"], P, coat, d(88), d(185), 0.64, 0.94), COAT)
    for s_ in ("Left_", "Right_"):
        sx = 1 if s_ == "Left_" else -1
        part = lambda n: best == s_ + n
        # arms
        tag(loft(bm, dl, gi[s_ + "UpperArm"], P, part("UpperArm"), H(s_ + "UpperArm"), T(s_ + "UpperArm"), meas=(0.15, 0.95), ext0=0.0, ext1=0.05, nst=7), COAT)
        tag(loft(bm, dl, gi[s_ + "LowerArm"], P, part("LowerArm"), H(s_ + "LowerArm"), T(s_ + "LowerArm"), meas=(0.1, 1.0), ext0=0.06, ext1=0.02, shrink0=0.82, nst=7), COAT)
        tag(loft(bm, dl, gi[s_ + "Hand"], P, part("Hand"), H(s_ + "Hand"), T(s_ + "IndexDistal"), meas=(0.15, 1.0), ext0=0.04, shrink0=0.8, nst=6), BOOT)
        # pauldron on the clavicle bone: covers the shoulder joint, the arm slides under it
        c = H(s_ + "UpperArm") + Vector((sx * 0.01, 0, 0.04))
        tag(ellipsoid(bm, dl, gi[s_ + "Shoulder"], c, (0.12, 0.13, 0.075)), PAD)
        # legs
        tag(loft(bm, dl, gi[s_ + "UpperLeg"], P, part("UpperLeg") & (z < 0.66), H(s_ + "UpperLeg"), T(s_ + "UpperLeg"), meas=(0.55, 1.0), ext0=0.03, ext1=0.05, nst=7), PANTS)
        tag(loft(bm, dl, gi[s_ + "LowerLeg"], P, part("LowerLeg") & (z > 0.24), H(s_ + "LowerLeg"), T(s_ + "LowerLeg"), meas=(0.0, 0.55), ext0=0.06, ext1=-0.06, shrink0=0.85, nst=7), PANTS)
        tag(hull(bm, dl, gi[s_ + "Foot"], P[part("Foot") | part("Toes") | ((reg == (3 if sx > 0 else 4)) & (z < 0.27))]), BOOT)
        # joint balls (C2 pass 2): a ball on the child bone at each hinge hides where the tube ends cross
        for child, parent, k in (("LowerArm", "UpperArm", 0.95), ("Hand", "LowerArm", 0.9), ("LowerLeg", "UpperLeg", 0.95), ("Foot", "LowerLeg", 0.9)):
            c = H(s_ + child); u = (T(s_ + parent) - H(s_ + parent)).normalized()
            sel = part(parent) | part(child)
            Q = P[sel] - np.array(c[:]); along = Q @ np.array(u[:]); near = np.abs(along) < 0.05
            if near.sum() < 6: continue
            rad = np.linalg.norm(Q[near] - np.outer(along[near], np.array(u[:])), axis=1)
            r = float(np.percentile(rad, 60)) * k
            tag(ellipsoid(bm, dl, gi[s_ + child], c, (r, r, r)), PAD)
    bm.normal_update()
    nm = bpy.data.meshes.new("Body_C2"); bm.to_mesh(nm); bm.free()
    for name, col, met in (("c2_coat", (0.075, 0.08, 0.085), 0), ("c2_pants", (0.045, 0.048, 0.05), 0), ("c2_boot", (0.02, 0.021, 0.022), 0),
                           ("c2_hood", (0.06, 0.063, 0.068), 0), ("c2_metal", (0.05, 0.052, 0.055), 0.6), ("c2_pad", (0.09, 0.095, 0.1), 0)):
        m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
        b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Roughness"].default_value = 0.8; b.inputs["Metallic"].default_value = met
        nm.materials.append(m)
    ob = bpy.data.objects.new("Body_C2", nm); bpy.context.scene.collection.objects.link(ob)
    for n in bones: ob.vertex_groups.new(name=n)
    ob.parent = arm; md = ob.modifiers.new("Armature", "ARMATURE"); md.object = arm
    for p in nm.polygons: p.use_smooth = True
    bpy.data.objects.remove(mesh)
    ob["parts"] = 27
    return ob

def export(arm, mesh, folder, base):
    os.makedirs(folder, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); mesh.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, base + ".fbx"), use_selection=True,
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True,
        path_mode="COPY", embed_textures=True, mesh_smooth_type="FACE", use_armature_deform_only=False)
    write_textures(mesh, folder, base)

def write_textures(mesh, folder, base):
    """Also save every texture the mesh uses as a PNG beside the FBX (Unity shows embedded-only FBX as grey)."""
    done = {}
    for m in mesh.data.materials:
        if not m or not m.use_nodes: continue
        for n in m.node_tree.nodes:
            if n.type != "TEX_IMAGE" or not n.image or n.image.name in done: continue
            use = "tex"
            for l in m.node_tree.links:
                if l.from_node == n:
                    to = l.to_node; sock = l.to_socket.name
                    if to.type == "NORMAL_MAP": use = "normal"
                    elif to.type == "BSDF_PRINCIPLED": use = {"Base Color": "basecolor", "Roughness": "roughness", "Metallic": "metallic", "Emission Color": "emission"}.get(sock, sock.lower().replace(" ", ""))
                    elif to.type == "SEPARATE_COLOR": use = "metallicroughness"
            path = os.path.join(folder, f"{base}_{use}.png"); k = 2
            while os.path.exists(path) and path in done.values(): path = os.path.join(folder, f"{base}_{use}{k}.png"); k += 1
            # save_render writes a real PNG (Image.save kept the JPEG bytes of the packed source under a .png name)
            sc = bpy.context.scene; ims = sc.render.image_settings; vs = sc.view_settings
            keep = (ims.file_format, ims.color_mode, ims.color_depth, vs.view_transform, vs.look, vs.exposure, vs.gamma)
            ims.file_format = "PNG"; ims.color_mode = "RGB"; ims.color_depth = "8"
            vs.view_transform = "Standard"; vs.look = "None"; vs.exposure = 0; vs.gamma = 1
            n.image.save_render(path, scene=sc)
            ims.file_format, ims.color_mode, ims.color_depth, vs.view_transform, vs.look, vs.exposure, vs.gamma = keep
            done[n.image.name] = path
    print("TEXTURES", json.dumps({k: os.path.basename(v) for k, v in done.items()}))

def stats(arm, mesh):
    zs = [(mesh.matrix_world @ v.co).z for v in mesh.data.vertices]
    return {"tris": sum(len(p.vertices) - 2 for p in mesh.data.polygons), "verts": len(mesh.data.vertices),
            "bones": len(arm.data.bones), "height_m": round(max(zs) - min(zs), 3)}

def save(path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=path, compress=True)

info = {}
def split_gear(mesh, gear, zmax=0.96):
    """A2b: cut the rigid hoses free of the coat (they are fused into it in the generated mesh), so a rigid hose end
    can no longer drag coat triangles into spikes. Faces vote gear/coat; edges between the two sides are split below zmax;
    every vertex that ends up only on gear faces goes 100% UpperChest."""
    import bmesh
    bm = bmesh.new(); bm.from_mesh(mesh.data); bm.verts.ensure_lookup_table()
    side = {f.index: (sum(gear[v.index] for v in f.verts) * 2 >= len(f.verts)) for f in bm.faces}
    cut = [e for e in bm.edges if len(e.link_faces) == 2 and side[e.link_faces[0].index] != side[e.link_faces[1].index]
           and max(v.co.z for v in e.verts) < zmax]
    bmesh.ops.split_edges(bm, edges=cut)
    dl = bm.verts.layers.deform.verify(); uc = mesh.vertex_groups["UpperChest"].index; n = 0
    for v in bm.verts:
        fs = v.link_faces
        if fs and all(side.get(f.index, False) for f in fs) and v.co.z < zmax + 0.02:
            v[dl].clear(); v[dl][uc] = 1.0; n += 1
    bm.to_mesh(mesh.data); bm.free(); mesh.data.update()
    print("A2b split edges", len(cut), "gear verts set rigid", n)

def a2_feet(arm, mesh):
    """A2: B's measured ankle/foot/toe joints on A's rig; boot re-weighted with B's leg rule; nothing above the shin touched."""
    bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode="EDIT"); eb = arm.data.edit_bones
    from mathutils import Vector
    for s_ in ("Left_", "Right_"):
        ank, ft, tt = (Vector(J[s_ + "Foot"][0]), Vector(J[s_ + "Foot"][1]), Vector(J[s_ + "Toes"][1]))
        eb[s_ + "LowerLeg"].tail = ank
        eb[s_ + "Foot"].head = ank; eb[s_ + "Foot"].tail = ft
        eb[s_ + "Toes"].head = ft; eb[s_ + "Toes"].tail = tt
        if s_ + "ToesEnd" in eb: eb[s_ + "ToesEnd"].head = tt; eb[s_ + "ToesEnd"].tail = tt + (tt - ft).normalized() * 0.07
    bpy.ops.object.mode_set(mode="OBJECT")
    P = np.array([v.co[:] for v in mesh.data.vertices]); y, z = P[:, 1], P[:, 2]
    f = 1 - smoothstep(0.16, 0.22, z)                     # 1 = boot (B rule), 0 = A untouched; blend over 6 cm at the top of the boot
    ank = smoothstep(0.105 - 0.035, 0.105 + 0.045, z); toe = smoothstep(-0.115, -0.165, y) * (z < 0.10)
    gi = {g.name: g for g in mesh.vertex_groups}; n = 0
    for i in np.nonzero(f > 0)[0]:
        v = mesh.data.vertices[int(i)]; s_ = "Left_" if P[i, 0] >= 0 else "Right_"
        new = {s_ + "LowerLeg": ank[i], s_ + "Foot": (1 - ank[i]) * (1 - toe[i]), s_ + "Toes": (1 - ank[i]) * toe[i]}
        old = {mesh.vertex_groups[g.group].name: g.weight for g in v.groups}
        tot = sum(old.values()) or 1
        mix = {k: (1 - f[i]) * w / tot for k, w in old.items()}
        for k, w in new.items(): mix[k] = mix.get(k, 0) + f[i] * w
        for k in old: gi[k].remove([int(i)])
        for k, w in mix.items():
            if w > 0.005: gi[k].add([int(i)], float(w), "REPLACE")
        n += 1
    print("A2 boot verts reweighted", n)

if WHAT in ("A", "A2", "A2b"):
    L.reset(); arm, mesh = L.import_src(); arm.name = "Armature"; mesh.name = "Body_" + WHAT
    # kept in its generated A-pose: turning it to a T-pose with its own auto weights flings the hip hose out
    # A2 keeps the round-2 gear only (pack + hose loops): rods/joins would change A's coat side (asked the Lead first)
    P = np.array([v.co[:] for v in mesh.data.vertices]); gm = np.nonzero(gear_mask(P, ("pack", "hose") if WHAT in ("A2", "A2b") else ("pack", "hose", "rods", "joins")))[0].tolist()   # A2b = A2 + side rods + coat-side hose joins
    # loose cables beside the hands: the auto rig ties torso strands to the arm bones -> strip arm weights there
    reg = regions(P)
    arml = [g for g in mesh.vertex_groups if any(k in g.name for k in ("UpperArm", "LowerArm", "Hand", "Thumb", "Index", "Middle", "Ring", "Pinky"))]
    hand_ws = np.nonzero((reg != 1) & (reg != 2) & (P[:, 2] < 1.20))[0].tolist()
    for g in arml: g.remove(hand_ws)
    for i in hand_ws:
        v = mesh.data.vertices[i]; tot = sum(g.weight for g in v.groups)
        if tot < 1e-4: mesh.vertex_groups["UpperChest"].add([i], 1.0, "REPLACE")
        else:
            for g in v.groups: g.weight /= tot
    print("A strands cleaned", len(hand_ws))
    for g in mesh.vertex_groups:
        if g.name != "UpperChest": g.remove(gm)
    mesh.vertex_groups["UpperChest"].add(gm, 1.0, "REPLACE")
    if WHAT in ("A2", "A2b"): a2_feet(arm, mesh)
    if WHAT == "A2b":
        # side rods in front of the side seam are the coat's thigh pockets on A's mesh, not cables: keep those on A's weights
        P2 = np.array([v.co[:] for v in mesh.data.vertices])
        split_gear(mesh, gear_mask(P2, ("pack", "hose", "joins")) | (gear_mask(P2, ("rods",)) & (P2[:, 1] > -0.03) & (P2[:, 2] < 1.10)))
    info = stats(arm, mesh); save(os.path.join(OUT, WHAT, f"Body{WHAT}_gate1.blend"))
    L.build_stretch_action(arm); save(os.path.join(OUT, WHAT, f"Body{WHAT}_gate2.blend"))
    arm.animation_data.action = None
    for p in arm.pose.bones: p.rotation_quaternion = (1, 0, 0, 0); p.location = (0, 0, 0)
    export(arm, mesh, os.path.join(OUT, WHAT), f"Body{WHAT}")
elif WHAT in ("B", "B2", "B3", "C1", "C2"):
    L.reset(); a0, mesh = L.import_src()
    if WHAT == "B2":
        # B2: slimmer coat sides + pouches at belt/hip height so swinging forearms clear the coat
        P0 = np.array([v.co[:] for v in mesh.data.vertices]); r0 = regions(P0); x0, z0 = P0[:, 0], P0[:, 2]
        band = smoothstep(0.74, 0.84, z0) * (1 - smoothstep(1.14, 1.26, z0))
        side = np.clip((np.abs(x0) - 0.13) / 0.05, 0, 1)
        w = band * side * ((r0 == 0) | (r0 == 3) | (r0 == 4)) * ~gear_mask(P0)
        nx = np.sign(x0) * (0.13 + (np.abs(x0) - 0.13) * 0.72)
        for i, v in enumerate(mesh.data.vertices):
            if w[i] > 0: v.co.x = x0[i] + (nx[i] - x0[i]) * w[i]
        print("B2 slimmed verts", int((w > 0).sum()), "max cm", round(float(np.max(np.abs(nx - x0) * w)) * 100, 1))
    for g in list(mesh.vertex_groups): mesh.vertex_groups.remove(g)
    mesh.modifiers.clear(); mesh.parent = None; bpy.data.objects.remove(a0)
    arm = make_skeleton(); mesh.name = "Body_" + WHAT
    info = clean_weights(mesh, arm)
    tpose(arm, mesh, ["UpperArm", "LowerArm", "Hand"])
    if WHAT in ("B", "B2", "B3"):
        # the twist bone sits on the forearm line; Blender test: it takes half of the hand's roll
        for side in ("Left_", "Right_"):
            c = arm.pose.bones[side + "ForeArmTwist"].constraints.new("COPY_ROTATION")
            c.target = arm; c.subtarget = side + "Hand"; c.use_x = False; c.use_z = False
            c.target_space = c.owner_space = "LOCAL"; c.influence = 0.5
    elif WHAT == "C1":
        mesh = rigid_parts(mesh, arm); info["parts"] = mesh["parts"]
    else:
        mesh = closed_parts(mesh, arm); info["parts"] = mesh["parts"]
    info.update(stats(arm, mesh))
    sub = os.path.join(OUT, WHAT)
    mesh.modifiers["Armature"].show_viewport = False
    save(os.path.join(sub, f"Body{WHAT}_gate1.blend")); mesh.modifiers["Armature"].show_viewport = True
    L.build_stretch_action(arm); save(os.path.join(sub, f"Body{WHAT}_gate2.blend"))
    arm.animation_data.action = None
    for p in arm.pose.bones: p.rotation_quaternion = (1, 0, 0, 0); p.location = (0, 0, 0)
    export(arm, mesh, sub, f"Body{WHAT}")
print("INFO", json.dumps(info))
