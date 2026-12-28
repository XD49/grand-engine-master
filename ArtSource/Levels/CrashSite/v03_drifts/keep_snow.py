# The game's snow shader (GE/Survival/GroundVertexLit) paints bare rock on ground from 36 degrees, full at 46, unless |bend| (uv 1 x) is 0.24 or more there.
import math, numpy as np
B = [(a/8, b/8, 1-a/8-b/8) for a in range(9) for b in range(9-a)]; K = np.array(B)
def risk(me, frm=36., full=46.):
    """per triangle: the share of it, and the square metres, where rock would be mixed in by more than 5%"""
    N = np.array([v.normal for v in me.vertices]); u = me.uv_layers[1].data; S = []
    for p in me.polygons:
        n = K@N[list(p.vertices)]; ny = n[:, 2]/np.maximum(np.linalg.norm(n, axis=1), 1e-9); b = K@np.array([u[i].uv[0] for i in p.loop_indices]); c0, c1 = math.cos(math.radians(frm)), math.cos(math.radians(full))
        S.append(float((np.clip((c0-ny)/(c0-c1), 0, 1)*(1-np.clip(abs(b)/.24, 0, 1)) > .05).mean()))
    return S, sum(s*p.area for s, p in zip(S, me.polygons))
def mark(me, sign, frm=28., all=False):
    """marks every triangle at risk, all of it with one sign, so the value never passes through 0. frm under 36 leaves room for sloping ground"""
    u = me.uv_layers[1].data; bd = {}
    for p in me.polygons:
        for v, l in zip(p.vertices, p.loop_indices): bd[v] = u[l].uv[0]
    for _ in range(60):
        S, _a = risk(me, frm, frm+4); bad = {v for s, p in zip(S, me.polygons) if s > 0 or all for v in p.vertices}
        if not bad: break
        for v in bad: bd[v] = sign*max(.26, abs(bd[v]) if bd[v]*sign > 0 else 0)
        for p in me.polygons:
            for v, l in zip(p.vertices, p.loop_indices): u[l].uv = (bd[v], 0)
        if all: break
