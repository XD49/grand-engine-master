"""SHEPHERD-26: what passes through each armour pan over all v12 clips, in the pan's own coordinates, so the cut can be measured instead of guessed.
  blender -b <play13.blend> -P sweep26.py -- <play13.json> <out.json>
A pan: outline (a, b) on its face plane, face at height h, chamfer c, walls from h-c down to h-c-d, 'th' thick, hollow inside. A point is a WALL hit inside the outline ring (outline minus inset th) between wall bottom and h-c, a FACE hit anywhere inside the outline from h-th to h."""
import bpy, sys, json, numpy as np
ar = sys.argv[sys.argv.index('--') + 1:]; info = json.load(open(ar[0])); sc = bpy.context.scene; O = bpy.data.objects
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
M = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons)]
def grp(o):
    while o and not (o.animation_data and o.animation_data.action): o = o.parent
    return o.name if o else 'Crane'
G = {o.name: grp(o) for o in M}; PT = {}
for o in M:
    me = o.data; v = np.array([x.co[:] for x in me.vertices]); me.calc_loop_triangles(); t = np.array([x.vertices[:] for x in me.loop_triangles]); e = np.array([x.vertices[:] for x in me.edges])
    PT[o.name] = np.vstack([v, v[t].mean(1), v[e].mean(1), 0.75 * v[e[:, 0]] + 0.25 * v[e[:, 1]], 0.25 * v[e[:, 0]] + 0.75 * v[e[:, 1]]])
def inpoly(p, poly):
    x, y = p[:, 0], p[:, 1]; c = np.zeros(len(p), bool); n = len(poly)
    for i in range(n):
        (x0, y0), (x1, y1) = poly[i], poly[(i + 1) % n]
        if y0 == y1: continue
        c ^= ((y0 > y) != (y1 > y)) & (x < (x1 - x0) * (y - y0) / (y1 - y0) + x0)
    return c
def inset(poly, t):          # same rule as armour24h
    out = []; n = len(poly)
    for i in range(n):
        p0, p1, p2 = np.array(poly[i - 1]), np.array(poly[i]), np.array(poly[(i + 1) % n]); d1 = (p1 - p0) / np.linalg.norm(p1 - p0); d2 = (p2 - p1) / np.linalg.norm(p2 - p1); n1 = np.array((-d1[1], d1[0])); n2 = np.array((-d2[1], d2[0])); cr = d1[0] * d2[1] - d1[1] * d2[0]
        if abs(cr) < 1e-6: out.append(p1 + n1 * t); continue
        a_ = p0 + n1 * t; b_ = p1 + n2 * t; s_ = ((b_ - a_)[0] * d2[1] - (b_ - a_)[1] * d2[0]) / cr; out.append(a_ + d1 * s_)
    return [tuple(p) for p in out]
res = {}
for f in range(402, 1201):
    sc.frame_set(f); bpy.context.view_layer.update(); W = {o.name: np.array(o.matrix_world) for o in M}
    for i, P in enumerate(info['pans']):
        mw = W[P['obj']]; R = mw[:3, :3]; P0 = R @ np.array(P['P0']) + mw[:3, 3]; A, B, H = R @ np.array(P['A']), R @ np.array(P['B']), R @ np.array(P['H']); ol = [tuple(p) for p in P['outline']]; h, c, d, th = P['h'], P['c'], P['d'], P['th']
        for o in M:
            if G[o.name] == G[P['obj']]: continue
            w = PT[o.name] @ W[o.name][:3, :3].T + W[o.name][:3, 3] - P0; q = np.stack([w @ A, w @ B, w @ H], 1); q = q[(q[:, 2] > h - c - d - 0.30) & (q[:, 2] < h + 0.30)]
            if not len(q): continue
            q = q[inpoly(q, ol)]
            if not len(q): continue
            over = q[q[:, 2] > h + 0.001]; q = q[q[:, 2] <= h + 0.001]; under = q[q[:, 2] < h - c - d - 0.001]; q = q[q[:, 2] >= h - c - d - 0.001]; face = q[q[:, 2] > h - (th if d > 0 else c)]; rest = q[q[:, 2] <= h - c] if d > 0 else q[:0]; wall = rest[~inpoly(rest, inset(ol, th))] if len(rest) else rest
            for tag, hit in (('face', face), ('wall', wall), ('~over', over), ('~under', under)):
                if not len(hit): continue
                r = res.setdefault('%d %s|%s|%s' % (i, P['obj'], o.name, tag), dict(n=0, frames=[f, f], a=[9, -9], b=[9, -9], z=[9, -9], nf=0)); r['n'] += len(hit); r['nf'] += 1; r['frames'][1] = f
                for k, j in (('a', 0), ('b', 1), ('z', 2)): r[k] = [round(min(r[k][0], float(hit[:, j].min())), 3), round(max(r[k][1], float(hit[:, j].max())), 3)]
json.dump(res, open(ar[1], 'w'), indent=1)
for i, P in enumerate(info['pans']): print('PAN', i, P['obj'], 'h %.3f c %.3f d %.3f th %.3f wall z %.3f..%.3f' % (P['h'], P['c'], P['d'], P['th'], P['h'] - P['c'] - P['d'], P['h'] - P['c']), 'a %.2f..%.2f b %.2f..%.2f' % (min(p[0] for p in P['outline']), max(p[0] for p in P['outline']), min(p[1] for p in P['outline']), max(p[1] for p in P['outline'])))
for k, r in sorted(res.items(), key=lambda x: (int(x[0].split()[0]), x[0])): print('NEAR' if '~' in k else 'HIT %-62s pts %6d frames %4d (%d-%d) a %s b %s z %s' % (k, r['n'], r['nf'], r['frames'][0], r['frames'][1], r['a'], r['b'], r['z']))
