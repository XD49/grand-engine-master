# UV-1 (Lead 12-15): proper UVs for the v16 fire maker -> v16c. Replaces the smart-project step of tex15.py.
# Per part: charts along real mechanical seams (box faces stay whole plates, tubes/drums become one strip cut at the back or inside),
# angle-based unwrap, every island scaled to ONE texel density (fingers included), identical left/right parts share the left island set,
# then one tight pack. Imported by tex16c.py: run(MESH, OB) -> (BAKE, SHARED, info).
import bpy, bmesh, math, heapq
import numpy as np
from mathutils import Vector
from mathutils.kdtree import KDTree

SHARE = ["ankle", "foot", "forearm", "hand", "heel_spring", "hip", "shin", "thigh", "upper_arm"]   # identical L/R pairs (fingers differ: the right hand grips)
BACK = Vector((0, 1, 0))                                                                           # the fire maker's back is +Y (the grille faces -Y)
RINGS = []
MARGIN = 0.003                                                                                     # ~3.5 px at 1024 between islands

def wnormals(o, bm):
    R = o.matrix_world.to_3x3().inverted().transposed()
    return {f.index: (R @ f.normal).normalized() for f in bm.faces}

def hidden_dir(o):
    """Where a cut hides on this part: the back, and for side parts also the side that faces the body's centre line."""
    x = o.matrix_world.translation.x
    d = BACK.copy()
    if abs(x) > 0.04: d += Vector((-math.copysign(0.8, x), 0, 0))
    return d.normalized()

def labels(o, bm):
    """Chart labels: one 'barrel' label for the faces around the part's tube axis (if it has one), else the nearest of the 6 local axes."""
    A = [Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1))]
    tot = sum(f.calc_area() for f in bm.faces) or 1.0; best = None
    for ai, a in enumerate(A):
        side = [f for f in bm.faces if abs(f.normal.dot(a)) < 0.35]
        sa = sum(f.calc_area() for f in side)
        u = A[(ai + 1) % 3]; v = A[(ai + 2) % 3]; bins = set()
        for f in side: bins.add(int(((math.atan2(f.normal.dot(v), f.normal.dot(u)) + math.pi) / (2 * math.pi)) * 8) % 8)
        if len(bins) >= 7 and sa / tot > 0.35 and (best is None or sa > best[1]): best = (ai, sa, a)
    L = {}
    for f in bm.faces:
        n = f.normal
        if best and abs(n.dot(best[2])) < 0.35: L[f.index] = "barrel"
        else:
            k = max(range(3), key=lambda i: abs(n[i])); L[f.index] = f"{k}{'+' if n[k] >= 0 else '-'}"
    return L, (best[0] if best else None)

def components(bm, L):
    seen = {}; comps = []
    for f0 in bm.faces:
        if f0.index in seen: continue
        cid = len(comps); comp = []; st = [f0]; seen[f0.index] = cid
        while st:
            f = st.pop(); comp.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g.index not in seen and L[g.index] == L[f.index]: seen[g.index] = cid; st.append(g)
        comps.append(comp)
    return comps, seen

def merge_slivers(bm, comps, cid, L):
    """Charts of 1-2 faces (bevel strips, tiny caps) join the neighbouring chart they share the longest edge with: fewer islands."""
    tot = sum(f.calc_area() for f in bm.faces)
    changed = True
    while changed:
        changed = False
        for k, comp in enumerate(comps):
            if not comp or len(comp) > 2 or sum(f.calc_area() for f in comp) > 0.04 * tot: continue
            share = {}
            for f in comp:
                for e in f.edges:
                    for g in e.link_faces:
                        j = cid[g.index]
                        if j != k and comps[j]: share[j] = share.get(j, 0) + e.calc_length()
            if not share: continue
            j = max(share, key=share.get)
            for f in comp: cid[f.index] = j; L[f.index] = L[comps[j][0].index]
            comps[j] += comp; comps[k] = []; changed = True
    return [c for c in comps if c]

def chart_cuts(o, bm, comp, wn, hd):
    """Cut a chart until it is a disc (Euler characteristic 1): shortest path between two boundary loops,
    weighted so the cut runs where it is hidden (the back / the inside of the limb)."""
    F = set(f.index for f in comp); cuts = set()
    def is_seam(e): return e.index in cuts or sum(1 for g in e.link_faces if g.index in F) < 2
    for _ in range(6):
        E = {e for f in comp for e in f.edges}; Vt = {v for f in comp for v in f.verts}
        bnd = [e for e in E if is_seam(e)]
        # Euler characteristic of the chart with the cuts opened: count each cut edge twice
        chi = len(Vt) + sum(1 for e in cuts if e in {x.index for x in E}) - (len(E) + len([e for e in E if e.index in cuts])) + len(comp)
        # simpler, exact: count boundary loops of the opened chart
        bv = {}
        for e in bnd:
            for v in e.verts: bv.setdefault(v.index, []).append(e)
        loops = []; seenv = set()
        for vi in bv:
            if vi in seenv: continue
            st = [vi]; grp = set()
            while st:
                x = st.pop()
                if x in grp: continue
                grp.add(x); [st.append(w.index) for e in bv[x] for w in e.verts]
            seenv |= grp; loops.append(grp)
        n_int = len([e for e in E if not is_seam(e)]); n_seam = len(bnd)
        chi = len(Vt) - (n_int + n_seam) + len(comp)
        if len(loops) == 1 and chi >= 1: break
        if len(loops) == 0:                                    # closed chart: open one hidden edge path
            src = {max(Vt, key=lambda v: v.co.dot(o.matrix_world.inverted().to_3x3() @ hd)).index}; dst = None
        else:
            src = loops[0]; dst = set().union(*loops[1:]) if len(loops) > 1 else None
        if dst is None:
            # one boundary but handles (chi < 1) or closed: cut from the boundary to the most hidden far vertex
            far = max(Vt, key=lambda v: v.co.dot(o.matrix_world.inverted().to_3x3() @ hd) - 0.001 * (v.index in src))
            dst = {far.index} - src or {next(iter(Vt)).index}
        # Dijkstra over interior edges
        cost = {}
        for e in E:
            if is_seam(e) and e.index not in cuts and len(loops) > 0: continue
            vis = 0.0; nf = 0
            for g in e.link_faces:
                if g.index in F: vis += max(0.0, wn[g.index].dot(hd)); nf += 1
            vis /= max(nf, 1)
            cost[e.index] = e.calc_length() * (1.0 + 6.0 * (1.0 - vis))
        dist = {v: 0.0 for v in src}; prev = {}; pq = [(0.0, v) for v in src]; heapq.heapify(pq); end = None
        vmap = {v.index: v for v in Vt}
        while pq:
            d, vi = heapq.heappop(pq)
            if d > dist.get(vi, 1e9): continue
            if vi in dst: end = vi; break
            for e in vmap[vi].link_edges:
                if e.index not in cost: continue
                w = e.other_vert(vmap[vi]).index
                if w not in vmap: continue
                nd = d + cost[e.index]
                if nd < dist.get(w, 1e9): dist[w] = nd; prev[w] = (vi, e.index); heapq.heappush(pq, (nd, w))
        if end is None: break
        x = end
        while x in prev: x, ei = prev[x]; cuts.add(ei)
    return cuts

def unwrap_part(o):
    me = o.data; bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table(); bm.edges.ensure_lookup_table()
    wn = wnormals(o, bm); hd = hidden_dir(o)
    L, bax = labels(o, bm)
    comps, cid = components(bm, L)
    comps = merge_slivers(bm, comps, cid, L)
    cid = {f.index: k for k, c in enumerate(comps) for f in c}
    for e in bm.edges:
        fs = e.link_faces
        e.seam = len(fs) < 2 or len({cid[g.index] for g in fs}) > 1
    ncut = 0; RINGS.clear()
    for comp in comps:
        cs = chart_cuts(o, bm, comp, wn, hd)
        for ei in cs: bm.edges[ei].seam = True; ncut += 1
        nm = sum((f.normal * f.calc_area() for f in comp), Vector()).normalized()
        if len(cs) and len(comp) >= 6 and all(f.normal.dot(nm) > 0.6 for f in comp):
            RINGS.append(([f.index for f in comp], {v.index for ei in cs for v in bm.edges[ei].verts}))
    bm.to_mesh(me); bm.free()
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.unwrap(method="ANGLE_BASED", fill_holes=True, correct_aspect=True, margin=0.0)
    bpy.ops.object.mode_set(mode="OBJECT")
    nring = unroll_rings(o, RINGS)
    return len(comps), ncut, ("xyz"[bax] if bax is not None else "-"), nring

def unroll_rings(o, rings):
    """Flat washers/rims (a planar chart with two boundary loops) come out of the unwrap as rings that waste their hole.
    Unroll them into one straight strip: u = angle x mean radius, v = radius. Cut where the hidden cut was made."""
    me = o.data; uv = me.uv_layers["atlas"].data; n = 0
    for comp, cut_v in rings:
        P = [me.polygons[i] for i in comp]; V = {vi for p in P for vi in p.vertices}
        nrm = sum((p.normal * p.area for p in P), Vector()).normalized()
        c = sum((me.vertices[v].co for v in V), Vector()) / len(V)
        a = nrm.orthogonal().normalized(); b = nrm.cross(a)
        th = {v: math.atan2((me.vertices[v].co - c).dot(b), (me.vertices[v].co - c).dot(a)) for v in V}
        rr = {v: (me.vertices[v].co - c - nrm * (me.vertices[v].co - c).dot(nrm)).length for v in V}
        rm = sum(rr.values()) / len(rr)
        t0 = sum(th[v] for v in cut_v) / max(len(cut_v), 1) if cut_v else 0.0
        for p in P:
            tc = sum((th[v] - t0) % (2 * math.pi) for v in p.vertices) / len(p.vertices)
            for li, v in zip(p.loop_indices, p.vertices):
                t = (th[v] - t0) % (2 * math.pi)
                t = min((t, t + 2 * math.pi, t - 2 * math.pi), key=lambda x: abs(x - tc))
                uv[li].uv = (t * rm, rr[v])
        n += 1
    return n

def islands(o, uvname="atlas"):
    """Faces grouped by UV connectivity (shared seams split islands)."""
    bm = bmesh.new(); bm.from_mesh(o.data); uvl = bm.loops.layers.uv[uvname]; bm.faces.ensure_lookup_table()
    key = lambda l: (round(l[uvl].uv.x, 6), round(l[uvl].uv.y, 6), l.vert.index)
    seen = set(); out = []
    for f0 in bm.faces:
        if f0.index in seen: continue
        st = [f0]; comp = []; seen.add(f0.index)
        while st:
            f = st.pop(); comp.append(f.index)
            for l in f.loops:
                for e in (l.edge,):
                    if e.seam: continue
                    for g in e.link_faces:
                        if g.index not in seen: seen.add(g.index); st.append(g)
        out.append(comp)
    bm.free(); return out

def stretch_fix(o):
    """Islands that came out folded or badly stretched are re-split by the 6 axes (box plates) and unwrapped again."""
    me = o.data; M = o.matrix_world; uv = me.uv_layers["atlas"].data; bad = []
    for isl in islands(o):
        r = []; flips = 0; sgn = 0
        for pi in isl:
            p = me.polygons[pi]; vs = [M @ me.vertices[i].co for i in p.vertices]; us = [uv[li].uv for li in p.loop_indices]
            a3 = sum(((vs[k] - vs[0]).cross(vs[k + 1] - vs[0])).length / 2 for k in range(1, len(vs) - 1))
            au = sum(((us[k] - us[0]).x * (us[k + 1] - us[0]).y - (us[k + 1] - us[0]).x * (us[k] - us[0]).y) / 2 for k in range(1, len(us) - 1))
            if a3 > 1e-9: r.append((abs(au) / a3, a3))
        if not r: continue
        rr = np.array([x[0] for x in r]); ww = np.array([x[1] for x in r]); m = (rr * ww).sum() / ww.sum()
        rel = rr / max(m, 1e-12); worst = ww[(rel < 0.45) | (rel > 2.2)].sum() / ww.sum()
        if worst > 0.08: bad.append(isl)
    if not bad: return 0
    bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table(); badf = {pi for isl in bad for pi in isl}; lab = {}
    for pi in badf:
        n = bm.faces[pi].normal; k = max(range(3), key=lambda i: abs(n[i])); lab[pi] = k * 2 + (n[k] >= 0)
    for e in bm.edges:
        fs = [g for g in e.link_faces if g.index in badf]
        if len(fs) == 2 and lab[fs[0].index] != lab[fs[1].index]: e.seam = True
    for f in bm.faces: f.select = f.index in badf
    bm.to_mesh(me); bm.free()
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.uv.unwrap(method="ANGLE_BASED", fill_holes=True, correct_aspect=True, margin=0.0)
    bpy.ops.object.mode_set(mode="OBJECT")
    return len(bad)

def even_density(objs):
    """Scale every island about its own centre so that UV area / world area is the same everywhere (one texel density)."""
    for o in objs:
        me = o.data; M = o.matrix_world; uv = me.uv_layers["atlas"].data
        for isl in islands(o):
            a3 = au = 0.0; lis = []
            for pi in isl:
                p = me.polygons[pi]; vs = [M @ me.vertices[i].co for i in p.vertices]; us = [uv[li].uv.copy() for li in p.loop_indices]; lis += list(p.loop_indices)
                for k in range(1, len(vs) - 1):
                    a3 += ((vs[k] - vs[0]).cross(vs[k + 1] - vs[0])).length / 2
                    a, b = us[k] - us[0], us[k + 1] - us[0]; au += abs(a.x * b.y - a.y * b.x) / 2
            if au < 1e-14 or a3 < 1e-12: continue
            s = math.sqrt(a3 / au)                                       # -> 1 uv unit = 1 m
            c = sum((uv[li].uv for li in lis), Vector((0, 0))) / len(lis)
            for li in lis: uv[li].uv = c + (uv[li].uv - c) * s

def lr_map(l, r):
    """Right loop -> left loop by local X mirror; None if the two meshes do not match face for face."""
    kf = KDTree(len(l.data.polygons))
    for p in l.data.polygons: kf.insert(Vector((-p.center.x, p.center.y, p.center.z)), p.index)
    kf.balance(); m = {}; used = set()
    for p in r.data.polygons:
        _, li, d = kf.find(p.center); lp = l.data.polygons[li]
        if d > 0.01 or li in used or len(lp.vertices) != len(p.vertices): return None
        used.add(li); got = set()
        for rli, rvi in zip(p.loop_indices, p.vertices):
            rv = r.data.vertices[rvi].co; mv = Vector((-rv.x, rv.y, rv.z))
            best = min(zip(lp.loop_indices, lp.vertices), key=lambda t: (l.data.vertices[t[1]].co - mv).length)
            if best[0] in got: return None
            got.add(best[0]); m[rli] = best[0]
    return m

def share_lr(OB):
    """Right twins take the left island set: match every right loop to the mirrored left vertex (local X mirror)."""
    done = []
    for b in SHARE:
        l, r = OB.get(b + "_L"), OB.get(b + "_R")
        if not l or not r: continue
        kd = KDTree(len(l.data.vertices))
        for v in l.data.vertices: kd.insert(Vector((-v.co.x, v.co.y, v.co.z)), v.index)
        kd.balance()
        luv = l.data.uv_layers["atlas"].data; ruv = (r.data.uv_layers.get("atlas") or r.data.uv_layers.new(name="atlas")).data
        # per right face: the left face whose mirrored centre is nearest, then loop by nearest mirrored vertex inside that face
        kf = KDTree(len(l.data.polygons))
        for p in l.data.polygons: kf.insert(Vector((-p.center.x, p.center.y, p.center.z)), p.index)
        kf.balance(); err = 0.0
        for p in r.data.polygons:
            _, li, d = kf.find(p.center); lp = l.data.polygons[li]; err = max(err, d)
            for rli, rvi in zip(p.loop_indices, p.vertices):
                rv = r.data.vertices[rvi].co; mv = Vector((-rv.x, rv.y, rv.z))
                best = min(zip(lp.loop_indices, lp.vertices), key=lambda t: (l.data.vertices[t[1]].co - mv).length)
                ruv[rli].uv = luv[best[0]].uv
        r.data.uv_layers.active = r.data.uv_layers["atlas"]; r.data.uv_layers["atlas"].active_render = True
        done.append((b, round(err, 4)))
    return done


# ---- raster packer (numpy FFT): every island is rasterised at the final texture size, tried at 4 rotations,
# and dropped at the lowest free spot (skyline order). The density is lowered in small steps until everything fits.
def _hull(P):
    P = sorted(set(map(tuple, np.round(P, 7))))
    if len(P) < 3: return np.array(P)
    def cr(o, a, b): return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])
    lo, up = [], []
    for p in P:
        while len(lo) >= 2 and cr(lo[-2], lo[-1], p) <= 0: lo.pop()
        lo.append(p)
    for p in reversed(P):
        while len(up) >= 2 and cr(up[-2], up[-1], p) <= 0: up.pop()
        up.append(p)
    return np.array(lo[:-1] + up[:-1])

def _raster(tris, h, w):
    m = np.zeros((h, w), bool)
    for t in tris:
        x0, y0 = np.floor(t.min(0)).astype(int); x1, y1 = np.ceil(t.max(0)).astype(int)
        x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, w), min(y1, h)
        if x1 <= x0 or y1 <= y0: continue
        X, Y = np.meshgrid(np.arange(x0, x1) + 0.5, np.arange(y0, y1) + 0.5)
        a, b, c = t; d = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
        if abs(d) < 1e-12: m[y0:y1, x0:x1] |= False; continue
        l1 = ((b[1] - c[1]) * (X - c[0]) + (c[0] - b[0]) * (Y - c[1])) / d
        l2 = ((c[1] - a[1]) * (X - c[0]) + (a[0] - c[0]) * (Y - c[1])) / d
        e = -0.6 / max(abs(d), 1e-9) ** 0.5                      # a little conservative
        m[y0:y1, x0:x1] |= (l1 >= e) & (l2 >= e) & (1 - l1 - l2 >= e)
    return m

def _dil(m, r):
    for _ in range(r):
        n = m.copy(); n[1:] |= m[:-1]; n[:-1] |= m[1:]; n[:, 1:] |= m[:, :-1]; n[:, :-1] |= m[:, 1:]; m = n
    return m

def raster_pack(objs, G=1024, gap=2, fill_start=0.84):
    IS = []                                                       # (obj, loop list, tri index list, uv points in metres)
    for o in objs:
        me = o.data; uv = me.uv_layers["atlas"].data
        for isl in islands(o):
            lis = []; tris = []
            for pi in isl:
                p = me.polygons[pi]; L = list(p.loop_indices)
                for k in range(1, len(L) - 1): tris.append((L[0], L[k], L[k + 1]))
                lis += L
            lis = sorted(set(lis)); IS.append((o, lis, tris))
    PTS = []; AREA = 0.0
    for o, lis, tris in IS:
        uv = o.data.uv_layers["atlas"].data; P = np.array([uv[i].uv[:] for i in lis]); idx = {li: k for k, li in enumerate(lis)}
        T = np.array([[idx[a], idx[b], idx[c]] for a, b, c in tris])
        H = _hull(P); best = (1e9, 0.0)
        for k in range(len(H)):                                   # minimum-area bounding box rotation
            e = H[(k + 1) % len(H)] - H[k]; ang = -math.atan2(e[1], e[0]); c, s_ = math.cos(ang), math.sin(ang)
            Q = H @ np.array([[c, s_], [-s_, c]]); ar = np.ptp(Q[:, 0]) * np.ptp(Q[:, 1])
            if ar < best[0]: best = (ar, ang)
        c, s_ = math.cos(best[1]), math.sin(best[1]); P = P @ np.array([[c, s_], [-s_, c]]); P -= P.min(0)
        if np.ptp(P[:, 0]) < np.ptp(P[:, 1]): P = P[:, ::-1].copy(); P[:, 0] = P[:, 0].max() - P[:, 0]   # long side along u
        a = sum(abs(np.cross(P[t[1]] - P[t[0]], P[t[2]] - P[t[0]])) / 2 for t in T); AREA += a
        PTS.append((P, T, a))
    order = sorted(range(len(IS)), key=lambda i: -max(np.ptp(PTS[i][0][:, 0]), np.ptp(PTS[i][0][:, 1])) * 1000 - PTS[i][2])
    S = math.sqrt(fill_start * G * G / AREA)                       # pixels per metre
    while True:
        occ = np.zeros((G, G), bool); place = {}; ok = True
        FO = None
        for n, i in enumerate(order):
            P, T, _ = PTS[i]; cand = None
            for rot in range(4):
                Q = P * S
                if rot == 1: Q = np.stack([Q[:, 1], Q[:, 0].max() - Q[:, 0]], 1)
                elif rot == 2: Q = np.stack([Q[:, 0].max() - Q[:, 0], Q[:, 1].max() - Q[:, 1]], 1)
                elif rot == 3: Q = np.stack([Q[:, 1].max() - Q[:, 1], Q[:, 0]], 1)
                Q = Q + 1 + gap
                w = int(math.ceil(Q[:, 0].max())) + 1 + gap; h = int(math.ceil(Q[:, 1].max())) + 1 + gap
                if w > G or h > G: continue
                foot = _dil(_raster(Q[T], h, w), 1); K = _dil(foot, gap)
                if FO is None: FO = np.fft.rfft2(occ.astype(np.float32))
                Kp = np.zeros((G, G), np.float32); Kp[:h, :w] = K
                corr = np.fft.irfft2(FO * np.conj(np.fft.rfft2(Kp)), s=(G, G))[:G - h + 1, :G - w + 1]
                free = np.argwhere(corr < 0.5)
                if not len(free): continue
                sc = free[:, 0] + h + free[:, 1] * 1e-4               # lowest top edge, then leftmost
                y, x = free[np.argmin(sc)]
                key = (y + h, x)
                if cand is None or key < cand[0]: cand = (key, rot, y, x, Q, foot, h, w)
            if cand is None: ok = False; break
            _, rot, y, x, Q, foot, h, w = cand
            occ[y:y + h, x:x + w] |= foot; FO = np.fft.rfft2(occ.astype(np.float32)); place[i] = (Q, y, x)
        if ok: break
        print("PACK no fit at", round(S, 1), "px/m, placed", n, "of", len(order)); S *= 0.97
    for i, (Q, y, x) in place.items():
        o, lis, _ = IS[i]; uv = o.data.uv_layers["atlas"].data
        for k, li in enumerate(lis): uv[li].uv = ((Q[k, 0] + x) / G, (Q[k, 1] + y) / G)
    return round(S, 1), len(IS), float(occ.mean())

def run(MESH, OB, G=1024):
    for o in MESH:
        for l in [l for l in o.data.uv_layers if l.name == "atlas"]: o.data.uv_layers.remove(l)
        uv = o.data.uv_layers.new(name="atlas"); o.data.uv_layers.active = uv; uv.active_render = True
        for e in o.data.edges: e.use_seam = False
    MAPS = {}
    for b in SHARE:
        l, r = OB.get(b + "_L"), OB.get(b + "_R")
        if l and r:
            m = lr_map(l, r)
            if m: MAPS[r.name] = (l, m)
    shared_r = {OB[k] for k in MAPS}
    BAKE = [o for o in MESH if o not in shared_r]
    info = {"parts": {}}
    for o in BAKE:
        nc, ncut, bax, nring = unwrap_part(o); nfix = stretch_fix(o)
        info["parts"][o.name] = {"charts": nc, "cut_edges": ncut, "tube_axis": bax, "rings_unrolled": nring, "refix": nfix}
    even_density(BAKE)
    S, NI, occ = raster_pack(BAKE, G=G); info["pack"] = {"px_per_m": S, "islands": NI, "footprint": round(occ, 3), "texture": G}
    print("PACKED", info["pack"])
    for rn, (l, m) in MAPS.items():
        r = OB[rn]; luv = l.data.uv_layers["atlas"].data; ruv = r.data.uv_layers["atlas"].data
        for rli, lli in m.items(): ruv[rli].uv = luv[lli].uv
    info["shared"] = sorted(MAPS)
    for o in MESH:
        a = o.data.attributes.get("lab")
        if a: o.data.attributes.remove(a)
    # numbers: fill, islands, texel density per part, zero-area triangles
    A3 = AUV = 0.0; Z = 0; per = {}; nis = 0
    for o in MESH:
        me = o.data; M = o.matrix_world; uv = me.uv_layers["atlas"].data; a3o = auo = 0.0
        if o in BAKE: nis_o = len(islands(o)); nis += nis_o; info["parts"][o.name]["islands"] = nis_o
        for p in me.polygons:
            vs = [M @ me.vertices[i].co for i in p.vertices]; us = [uv[li].uv for li in p.loop_indices]
            for k in range(1, len(vs) - 1):
                t3 = ((vs[k] - vs[0]).cross(vs[k + 1] - vs[0])).length / 2; a, b = us[k] - us[0], us[k + 1] - us[0]; tu = abs(a.x * b.y - a.y * b.x) / 2
                a3o += t3; auo += tu
                if tu < 1e-12: Z += 1; info.setdefault("zero_by_part", {}).setdefault(o.name, [0, 0]); info["zero_by_part"][o.name][0] += 1; info["zero_by_part"][o.name][1] += (t3 < 1e-9)
                if o in BAKE: A3 += t3; AUV += tu
        per[o.name] = round(math.sqrt(auo / max(a3o, 1e-12)) * 1024, 1)
    info.update({"fill": round(AUV, 4), "islands": nis, "zero_uv_tris": Z, "per_part_texels_per_m_at_1024": per,
                 "texels_per_m_at": {str(n): round(math.sqrt(AUV / A3) * n, 1) for n in (512, 1024, 2048)}, "area_unique_m2": round(A3, 4)})
    return BAKE, sorted(o.name for o in shared_r), info
