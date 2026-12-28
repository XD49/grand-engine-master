# BAKE-1 step 3 (v16cb): turn the high bake into the maps grade_proc.py reads, in place (the low-only maps stay as *_lo.npy).
#   normal = the high-to-low tangent normal; where the bake hit a back face (hidden drum caps, the stepped sole) the low normal is kept
#   curv   = curvature from the high normal (its divergence in UV): + convex edges, - concave creases (pointiness spread over whole flat faces)
#   ao     = low AO x high AO, a little darker in the concave creases
#   edge   = max(low bevel edge x 0.6, high convex curvature): worn bright edges follow the real high edges, welds and bolt rims
# also writes curvature.npy (0.5 = flat) for the map set
# usage: python -I combine16cb.py <datadir>
import sys, numpy as np
D = sys.argv[1]
L = lambda k: np.load(f"{D}/{k}.npy").astype(np.float32)
def sstep(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
nlo, nhi = L("normal_lo"), L("normal_hi")
alo, ahi = L("ao_lo"), L("ao_hi")
elo = L("edge_lo")
part = np.rint(L("part")[..., 0] * 64).astype(int); cover = part > 0
got = cover & (np.abs(nhi - nlo).sum(-1) > 1e-4) & (nhi[..., 2] > 0.45)
nrm = np.where(got[..., None], nhi, nlo)
n = nrm * 2 - 1; N = n.shape[0]
same_u = np.zeros_like(cover); same_u[:, 1:-1] = (part[:, 2:] == part[:, :-2]) & (part[:, 2:] == part[:, 1:-1])
same_v = np.zeros_like(cover); same_v[1:-1] = (part[2:] == part[:-2]) & (part[2:] == part[1:-1])
du = np.zeros(n.shape[:2], np.float32); dv = np.zeros_like(du)
du[:, 1:-1] = (n[:, 2:, 0] - n[:, :-2, 0]) / 2; dv[1:-1] = (n[2:, :, 1] - n[:-2, :, 1]) / 2
g2 = got & np.roll(got, 1, 0) & np.roll(got, -1, 0) & np.roll(got, 1, 1) & np.roll(got, -1, 1)
div = np.where(same_u & same_v & g2, du + dv, 0.0)
def box(a, r=1):
    o = np.zeros_like(a)
    for y in range(-r, r + 1):
        for x in range(-r, r + 1): o += np.roll(np.roll(a, y, 0), x, 1)
    return o / (2 * r + 1) ** 2
div = box(div, 1)
cx = sstep(0.02, 0.12, div); cv = sstep(0.02, 0.12, -div)
ah = np.where(got, np.clip(ahi, 0, 1), 1.0) * (1 - 0.3 * cv)
ao = alo[..., 0] * ah
edge = np.maximum(elo[..., 0] * 0.6, cx)
np.save(f"{D}/normal.npy", nrm.astype(np.float16))
np.save(f"{D}/ao.npy", np.repeat(ao[..., None], 3, -1).astype(np.float16))
np.save(f"{D}/edge.npy", np.repeat(edge[..., None], 3, -1).astype(np.float16))
np.save(f"{D}/curvature.npy", np.where(cover, 0.5 + 0.5 * cx - 0.5 * cv, 0.5).astype(np.float16))
ht = np.load(f"{D}/height_hi.npy").astype(np.float32); np.save(f"{D}/height_final.npy", np.where(got, ht, 0.0).astype(np.float32))
print("COMBINE", {"cover": round(float(cover.mean()), 3), "high_used": round(float(got.sum() / max(cover.sum(), 1)), 3),
                  "edge_mean": round(float(edge[cover].mean()), 3), "edge_lo_mean": round(float(elo[..., 0][cover].mean()), 3),
                  "convex_frac": round(float((cx[cover] > 0.5).mean()), 3), "ao_mean": round(float(ao[cover].mean()), 3), "ao_lo_mean": round(float(alo[..., 0][cover].mean()), 3)})
