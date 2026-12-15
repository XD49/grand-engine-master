"""Draw a ValleyNet dump: the whole world, and 1 km round the start next to the LD drawing.
usage: python netmap.py <net_sN.bin> <out_prefix> [ld_map.png]"""
import sys, struct
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.colors import LightSource
from PIL import Image

src, pre = sys.argv[1], sys.argv[2]
ld = sys.argv[3] if len(sys.argv) > 3 else None
tag = src.replace("\\", "/").split("/")[-1].replace(".bin", "")
b = open(src, "rb").read(); o = 0
def i32():
    global o; v = struct.unpack_from("<i", b, o)[0]; o += 4; return v
def f32():
    global o; v = struct.unpack_from("<f", b, o)[0]; o += 4; return v
def arr(n):
    global o; a = np.frombuffer(b, "<f4", n, o); o += 4 * n; return a
N = i32(); cell = f32()
H = arr(N * N).reshape(N, N); Wt = arr(N * N).reshape(N, N); A = arr(N * N).reshape(N, N)
has = i32(); sx = f32(); sz = f32()
J = []
for _ in range(i32()): J.append((f32(), f32(), i32(), f32(), i32()))
R = []
for _ in range(i32()):
    c = i32(); p = np.frombuffer(b, "<f4", 3 * c, o).reshape(c, 3); o += 12 * c; R.append(p)
m = i32(); C = arr(m * m).reshape(m, m); CW = arr(m * m).reshape(m, m)
world = N * cell

def draw(ax, h, wat, ext, dx, step, lw_scale, xlim, ylim, label, bar):
    ls = LightSource(azdeg=315, altdeg=40)
    sh = ls.hillshade(h, vert_exag=1.5, dx=dx, dy=dx)
    base = np.array([238, 240, 240]) / 255.0
    img = base * (0.5 + 0.5 * sh[..., None])
    img[wat > 0.05] = np.array([200, 218, 232]) / 255.0
    ax.imshow(img, origin="lower", extent=ext, interpolation="bilinear")
    lv = np.arange(np.floor(h.min() / step) * step, h.max() + step, step)
    ax.contour(h, levels=lv, colors="#55606a", linewidths=0.35, alpha=0.5, origin="lower", extent=ext)
    lv5 = lv[np.isclose(lv % (step * 5), 0)]
    if len(lv5): ax.contour(h, levels=lv5, colors="#3a434c", linewidths=0.7, alpha=0.6, origin="lower", extent=ext)
    for p in R:
        w = np.sqrt(np.sqrt(p[:, 2])) / 70.0 * lw_scale
        gi = np.clip((p[:, 0] / cell).astype(int), 0, N - 1); gj = np.clip((p[:, 1] / cell).astype(int), 0, N - 1); inl = Wt[gj, gi] > 0.05
        for k in range(len(p) - 1):
            if inl[k] and inl[k + 1]: continue  # under a lake
            ax.plot(p[k:k + 2, 0], p[k:k + 2, 1], color="#5f86a8", lw=max(0.4, float(w[k])), solid_capstyle="round")
    for (x, z, arms, a, major) in J:
        if major and arms >= 3:
            ax.plot([x], [z], "o", ms=7 if arms >= 4 else 5, mfc="white" if arms == 3 else "#ffcc00", mec="#203040", mew=1.2)
    if has: ax.plot([sx], [sz], "o", color="#e07020", ms=10)
    ax.set_xlim(*xlim); ax.set_ylim(*ylim)
    x0, y0 = xlim[0] + (xlim[1] - xlim[0]) * 0.04, ylim[0] + (ylim[1] - ylim[0]) * 0.04
    ax.plot([x0, x0 + bar], [y0, y0], color="k", lw=2)
    ax.text(x0 + bar * 1.1, y0, f"{bar:.0f} m", fontsize=10, va="center")
    ax.text(xlim[0] + (xlim[1] - xlim[0]) * 0.02, ylim[1] - (ylim[1] - ylim[0]) * 0.02, label, fontsize=10, va="top", bbox=dict(fc="white", ec="none", alpha=0.75))

# the whole world
fig = plt.figure(figsize=(9.6, 9.6), dpi=100); ax = fig.add_axes([0, 0, 1, 1]); ax.set_axis_off()
draw(ax, H, Wt, (0, world, 0, world), cell, 25, 3.0, (0, world), (0, world),
     f"{tag}  whole world {world/1000:.0f} km, lines every 25 m, {H.min():.0f}..{H.max():.0f} m; white dot = 3-way, yellow = 4-way, orange = start", 1000)
if has: ax.add_patch(plt.Rectangle((sx - 500, sz - 500), 1000, 1000, fill=False, ec="#e07020", lw=1.2))
fig.savefig(pre + "_world.png"); plt.close(fig)
# 1 km round the start
fig = plt.figure(figsize=(9.6, 9.6), dpi=100); ax = fig.add_axes([0, 0, 1, 1]); ax.set_axis_off()
draw(ax, C, CW, (sx - 500, sx + 500, sz - 500, sz + 500), 1.0, 10, 6.0, (sx - 500, sx + 500), (sz - 500, sz + 500),
     f"{tag}  1 km round the start, lines every 10 m, north up", 100)
fig.savefig(pre + "_1km.tmp.png"); plt.close(fig)
game = Image.open(pre + "_1km.tmp.png").convert("RGB")
if ld:
    d = Image.open(ld).convert("RGB").crop((25, 100, 985, 1060))
    both = Image.new("RGB", (game.width + d.width + 20, max(game.height, d.height)), "white")
    both.paste(d, (0, 0)); both.paste(game, (d.width + 20, 0)); both.save(pre + "_vs_ld.png")
else: game.save(pre + "_1km.png")
import os; os.remove(pre + "_1km.tmp.png")
print("wrote", pre, "junctions", sum(1 for j in J if j[4] and j[2] >= 3))
