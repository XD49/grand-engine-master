# blender -b --factory-startup -P check.py      ends fit? ledges good for the game's bare-hand climb rule (survival/one-1, LedgeRules: top at most 3.2 m over the feet, 0.4 m deep, 1.2 m of room over it, 0.24 m to each side)?
import bpy, bmesh, math, os, numpy as np; from collections import deque; from mathutils import Vector as V, Matrix; from mathutils.bvhtree import BVHTree; H = os.path.dirname(os.path.abspath(__file__)); N = ["Cliff_Wall_A", "Cliff_Wall_B", "Cliff_Wall_C", "Cliff_Corner_Out", "Cliff_Corner_In"]
with bpy.data.libraries.load(H+"/CliffKit_v01.blend") as (a, d): d.objects = list(N)
ref = None
S3 = bmesh.new()                                                        # three rows on top of each other: each row 8 m up and 4 m back
for k, n in enumerate(("Cliff_Wall_C", "Cliff_Wall_A", "Cliff_Wall_B")): m = next(o for o in d.objects if o.name == n).data.copy(); m.transform(Matrix.Translation((0, 4*k-4, 8*k))); S3.from_mesh(m)
m = bpy.data.meshes.new("Stack"); S3.to_mesh(m); d.objects.append(bpy.data.objects.new("Stack_of_3", m))
for o in d.objects:
    TOP = 23.2 if o.name[0] == "S" else 7.2; YB = 6.5 if o.name[0] == "S" else 2.5; me = o.data; turn = {"Cliff_Corner_Out": 1, "Cliff_Corner_In": -1}.get(o.name, 0); F = [Matrix.Identity(4), Matrix.Rotation(turn*math.pi/2, 4, "Z")]; b = bmesh.new(); b.from_mesh(me); T = BVHTree.FromBMesh(b)
    for k, x in ((0, -4), (1, 4)) if TOP < 8 else ():
        L = [F[k].inverted() @ v.co for v in b.verts]; e = sorted({(round(p.y, 3), round(p.z, 3)) for p in L if abs(p.x-x) < 2e-3}); area = sum(f.calc_area() for f in b.faces if all(abs((F[k].inverted() @ v.co).x-x) < 2e-3 for v in f.verts)); ref = ref or e
        far = max(min(math.dist(p, q) for q in ref) for p in e); far2 = max(min(math.dist(p, q) for q in e) for p in ref); print("END", o.name, k, "corners", len(e), "area %.3f" % area, "worst corner off %.4f m" % max(far, far2))
    A = [0, 0, 0]; b.faces.ensure_lookup_table()
    for f in b.faces:
        c = f.calc_center_median(); g = math.degrees(math.acos(max(-1, min(1, f.normal.z)))); hid = c.z < 0 or f.normal.y > .5 and c.y > 1.2 or any(abs((F[k].inverted() @ c).x-x) < 2e-3 for k, x in ((0, -4), (1, 4)))
        if not hid: A[0 if g < 40 else 1 if g < 75 else 2] += f.calc_area()
    print("FACES", o.name, "m2: flat enough to stand %.0f, between 40 and 75 degrees %.0f, wall %.0f" % tuple(A))
    # a height picture, 10 cm cells; where he can stand; what he can reach from the ground by walking, and by climbing toward each of the four sides
    n = 141; Z = np.zeros((n, n)); S = np.ones((n, n))
    for i in range(n):
        for j in range(n):
            h = T.ray_cast(V((i*.1-7+.003, j*.1-7+.002, 40)), V((0, 0, -1)))
            if h[0] and h[0].z > 0: Z[i, j], S[i, j] = h[0].z, h[1].z
    X = np.arange(n)*.1-7; back = (X[None, :] > YB) if turn != 1 else (X[None, :] > 2.5) & (X[:, None] < -2.5); back = np.broadcast_to(back, (n, n)) | (turn == -1) & (X[:, None] > 2.5); st = np.zeros((n, n), bool); inn = np.broadcast_to(np.abs(X[:, None]) <= 4 if not turn else (X[:, None] >= -4) & ((X[None, :] <= 4) if turn > 0 else (X[None, :] >= -4)), (n, n))
    for i in range(2, n-2):
        for j in range(2, n-2): w = Z[i-1:i+2, j-1:j+2]; st[i, j] = S[i, j] > math.cos(math.radians(40)) and w.max()-w.min() < .3 and inn[i, j] and not back[i, j]
    deep = np.zeros((n, n), bool); seen = {}; Q = deque((i, j) for i in range(n) for j in range(n) if st[i, j] and Z[i, j] < .05)
    for q in Q: seen[q] = None
    while Q:
        i, j = Q.popleft()
        for a, b_ in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            u, v = i+a, j+b_
            if 0 <= u < n and 0 <= v < n and st[u, v] and abs(Z[u, v]-Z[i, j]) < .2 and (u, v) not in seen: seen[(u, v)] = (i, j); Q.append((u, v))
            for k in range(1, 10):                                      # the first rise in front of him within 0.9 m
                u, v = i+a*k, j+b_*k
                if not (1 < u < n-6 and 1 < v < n-6) or Z[u, v]-Z[i, j] <= .35: continue
                e = k
                while e < 13 and 1 < i+a*(e+1) < n-6 and 1 < j+b_*(e+1) < n-6 and Z[i+a*(e+1), j+b_*(e+1)]-Z[i+a*e, j+b_*e] > .12: e += 1      # up its worn edge
                C = [(i+a*(e+m), j+b_*(e+m)) for m in range(5)]
                if min(min(c) for c in C) < 3 or max(max(c) for c in C) > n-4: break
                z = Z[C[1]]
                if z-Z[i, j] <= 3.2 and all(abs(Z[c]-z) < .25 for c in C) and all(st[c] for c in C[2:4]) and all(abs(Z[C[2][0]+b_*m, C[2][1]+a*m]-z) < .3 for m in (-2, 2)) and C[2] not in seen: seen[C[2]] = (i, j); Q.append(C[2])
                break
    got = np.zeros((n, n), bool)
    for q in seen: got[q] = True
    top = [q for q in seen if Z[q] > TOP]; print("CLIMB", o.name, "highest reached %.1f m" % max(Z[q] for q in seen), "| top reached at %d places" % len(top), "| standing room on ledges, reached: %.1f m2 of %.1f" % ((got & (Z > .4) & (Z < TOP-.2)).sum()*.01, (st & (Z > .4) & (Z < TOP-.2)).sum()*.01))
    if top:                                                             # one way up, the steps
        best = None
        for q in top:
            p, L = q, []
            while seen[p] is not None:
                if Z[p]-Z[seen[p]] > .35: L.append((round(Z[p]-Z[seen[p]], 1), round(Z[p], 1)))
                p = seen[p]
            if best is None or len(L) < len(best[0]): best = (L[::-1], p)
        print("    a way up, (step, height):", best[0], "from x %.1f y %.1f" % (X[best[1][0]], X[best[1][1]]))
    R = []; lab = np.zeros((n, n), int)                                  # the ledges: joined standing places
    for i in range(n):
        for j in range(n):
            if st[i, j] and .4 < Z[i, j] < TOP-.2 and not lab[i, j]:
                lab[i, j] = 1; D = [(i, j)]
                for u, v in D:
                    for a, b_ in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        w = (u+a, v+b_)
                        if max(w) < n and st[w] and not lab[w] and abs(Z[w]-Z[u, v]) < .2 and .4 < Z[w] < TOP-.2: lab[w] = 1; D.append(w)
                if len(D) >= 25: R.append((round(float(np.mean([Z[q] for q in D])), 1), round(len(D)*.01, 1), "reached" if any(got[q] for q in D) else "NOT reached"))
    print("    ledges (height, standing room m2):", sorted(R)); b.free()
