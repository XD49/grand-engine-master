# python worn.py      the light gun, worn: the same model as ../d0_256_A, only its picture is older: rust, bare metal scratches, a rubbed grip, frost in the low spots
import os; import numpy as np; from PIL import Image; from scipy import ndimage as nd
H = os.path.dirname(os.path.abspath(__file__)); r = np.random.default_rng(12); a = np.asarray(Image.open(H+"/../d0_256_A/PistolA_d0_atlas_256.png").convert("RGB")).astype(float)
def spots(s, k): q = nd.gaussian_filter(r.normal(size=(256, 256)), s, mode="wrap"); return (q-q.mean())/q.std() > k
def mix(m, c, k):
    global a; m = nd.gaussian_filter(m.astype(float), .5)[..., None]*k; a = a*(1-m)+np.array(c)*(1+.10*r.normal(size=(256, 256, 1)))*m
st = np.zeros((256, 256), bool); st[64:192] = True; gr = np.zeros((256, 256), bool); gr[:64] = True          # steel, grip
rust = spots(5, .75) & spots(1.6, -.4) & st; mix(rust, (74, 47, 32), .85); mix(nd.binary_erosion(rust) & spots(1., .3), (110, 66, 38), .8)
sc = np.zeros((256, 256), bool)
for _ in range(46):
    x, y, t, n = r.uniform(0, 256), r.uniform(66, 190), r.uniform(-.5, .5), r.integers(4, 18)
    for i in range(n): u, v = int(x+i*np.cos(t)) % 256, int(y+i*np.sin(t)); sc[min(max(v, 64), 191), u] = True
mix(sc, (150, 152, 156), .8); mix(spots(4, 1.0) & gr, (88, 76, 62), .6); mix(spots(3, 1.5) & spots(1, -.3) & (st | gr), (150, 160, 170), .55)
Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(H+"/LightGun_Worn_256.png")
