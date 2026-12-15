"""Draw a Biome1Stills land dump (s{seed}_land.bin) like the LD map, next to the LD drawing.
usage: python landmap.py <dump.bin> <out.png> [ld_map.png]"""
import sys, struct
import numpy as np
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.colors import LightSource, ListedColormap
from PIL import Image

src, out = sys.argv[1], sys.argv[2]
ld = sys.argv[3] if len(sys.argv) > 3 else None
b = open(src, "rb").read(); o = 0
n = struct.unpack_from("<i", b, o)[0]; o += 4
H = np.frombuffer(b, "<f4", n * n, o).reshape(n, n); o += 4 * n * n
W = np.frombuffer(b, "u1", n * n, o).reshape(n, n); o += n * n
SB = np.frombuffer(b, "u1", n * n, o).reshape(n, n); o += n * n
def line():
    global o
    c = struct.unpack_from("<i", b, o)[0]; o += 4
    p = np.frombuffer(b, "<f4", 2 * c, o).reshape(c, 2); o += 8 * c
    return p
river, creek = line(), line()

# sub-biome tints as the LD's legend: burned, river, wet, spruce, open, side, ravine, water
tint = np.array([[221, 221, 216], [214, 226, 236], [226, 232, 236], [178, 192, 182], [250, 250, 250], [200, 202, 206], [190, 196, 206], [214, 226, 236]]) / 255.0
rgb = tint[SB]
ls = LightSource(azdeg=315, altdeg=40)
shade = ls.hillshade(H, vert_exag=1.5, dx=1, dy=1)
img = rgb * (0.55 + 0.45 * shade[..., None])
img[W == 1] = np.array([200, 218, 232]) / 255.0

fig = plt.figure(figsize=(9.6, 9.6), dpi=100)
ax = fig.add_axes([0, 0, 1, 1]); ax.set_axis_off()
ext = (-n / 2, n / 2, -n / 2, n / 2)
ax.imshow(img, origin="lower", extent=ext, interpolation="bilinear")
lv = np.arange(np.floor(H.min() / 10) * 10, H.max() + 10, 10)
ax.contour(H, levels=lv, colors="#55606a", linewidths=0.35, alpha=0.55, origin="lower", extent=ext)
lv50 = lv[np.isclose(lv % 50, 0)]
if len(lv50): ax.contour(H, levels=lv50, colors="#3a434c", linewidths=0.7, alpha=0.6, origin="lower", extent=ext)
rbr = np.where(np.hypot(*np.diff(river, axis=0).T) > 6)[0] + 1 if len(river) > 1 else []
for seg in np.split(river, rbr): ax.plot(seg[:, 0], seg[:, 1], color="#7f98ad", lw=2.2)
# creeks: split where consecutive points jump
if len(creek):
    br = np.nonzero(np.hypot(*np.diff(creek, axis=0).T) > 40)[0] + 1
    for seg in np.split(creek, br): ax.plot(seg[:, 0], seg[:, 1], color="#6f8aa3", lw=1.0)
ax.plot([0], [0], "o", color="#e07020", ms=9)
ax.plot([-460, -360], [-470, -470], color="k", lw=2); ax.text(-350, -474, "100 m", fontsize=10)
ax.text(-480, 470, src.replace("\\", "/").split("/")[-1].replace("_land.bin", "") + "  (game, 1 km round the spawn, lines every 10 m, north up)", fontsize=10, va="top",
        bbox=dict(fc="white", ec="none", alpha=0.7))
ax.set_xlim(-n / 2, n / 2); ax.set_ylim(-n / 2, n / 2)
fig.savefig(out + ".tmp.png"); plt.close(fig)
game = Image.open(out + ".tmp.png").convert("RGB")
if ld:
    d = Image.open(ld).convert("RGB").crop((25, 100, 985, 1060))
    both = Image.new("RGB", (game.width + d.width + 20, max(game.height, d.height)), "white")
    both.paste(d, (0, 0)); both.paste(game, (d.width + 20, 0)); both.save(out)
else:
    game.save(out)
import os; os.remove(out + ".tmp.png")
print("wrote", out, "h", float(H.min()), float(H.max()))
