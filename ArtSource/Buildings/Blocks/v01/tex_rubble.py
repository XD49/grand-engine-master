# ART-BLOCKS-1: the one new texture, frozen earth and broken concrete, 2 x 2 m at 64 px per metre. The other textures are those of TwoSides/v03, unchanged.
import os, numpy as np; from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)); K = 4; os.makedirs(H+"/tex", exist_ok=True)
def noise(rng, h, w, cy, cx, octv=4, fall=.55):                          # tiling value noise, cy x cx lumps over the tile
    out = np.zeros((h, w)); a = 1; tot = 0
    for o in range(octv):
        ny, nx = cy*2**o, cx*2**o
        if ny > h or nx > w: break
        g = rng.random((ny, nx)); y = np.arange(h)/h*ny; x = np.arange(w)/w*nx; yi, xi = y.astype(int), x.astype(int); fy, fx = y-yi, x-xi; fy, fx = (fy*fy*(3-2*fy))[:, None], (fx*fx*(3-2*fx))[None]
        A = g[yi][:, xi]; B = g[yi][:, (xi+1) % nx]; C = g[(yi+1) % ny][:, xi]; D = g[(yi+1) % ny][:, (xi+1) % nx]; out += a*((A*(1-fx)+B*fx)*(1-fy)+(C*(1-fx)+D*fx)*fy); tot += a; a *= fall
    out /= tot; return (out-out.min())/(np.ptp(out)+1e-9)
st = lambda a, lo, hi: np.clip((a-lo)/(hi-lo), 0, 1)
mix = lambda a, b, t: a*(1-t[..., None])+np.asarray(b, float)*t[..., None]
def save(n, col, rough, metal, height, bump=1.4):
    h, w = height.shape; s = lambda a: a.reshape(h//K, K, w//K, K, *a.shape[2:]).mean((1, 3)); c, r, m, z = s(col), s(rough), s(metal), s(height)
    gx = (np.roll(z, -1, 1)-np.roll(z, 1, 1))*bump; gy = (np.roll(z, -1, 0)-np.roll(z, 1, 0))*bump; N = np.stack([-gx, gy, np.ones_like(z)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); im = lambda a, q: Image.fromarray(np.clip(a, 0, 255).astype("uint8")).save(f"{H}/tex/{n}_{q}.png")
    im(c, "colour"); im(r*255, "rough"); im(m*255, "metal"); im((N*.5+.5)*255, "normal"); rg = np.random.default_rng(5); im(noise(rg, *z.shape, 3*z.shape[0]//z.shape[1], 3)*215, "snowtop"); print(n, z.shape[1], "x", z.shape[0])
def grid(wm, hm): w, h = int(wm*64*K), int(hm*64*K); return h, w, *np.meshgrid(np.arange(h)[::-1]/64/K, np.arange(w)/64/K, indexing="ij")   # y counted up from the foot, metres
R = np.random.default_rng(11); h, w, Y, X = grid(2, 2); big, mid, fine = noise(R, h, w, 3, 3), noise(R, h, w, 11, 11), noise(R, h, w, 64, 64, 3)
P = R.random((70, 2))*2; T = R.random(70); d1 = np.full((h, w), 9.); d2 = d1.copy(); idx = np.zeros((h, w), int)
for n, (px, py) in enumerate(P):
    dx = np.abs(X-px); dy = np.abs(Y-py); d = np.hypot(np.minimum(dx, 2-dx), np.minimum(dy, 2-dy)); q = d < d1; d2 = np.where(q, d1, np.minimum(d2, d)); idx = np.where(q, n, idx); d1 = np.minimum(d1, d)
gap = np.exp(-((d2-d1+.02*(mid-.5))/.035)**2); t = T[idx]; c = np.ones((h, w, 3))*[84, 83, 82]+((t-.5)*44+(mid-.5)*24+(fine-.5)*22)[..., None]; c = mix(c, (108, 108, 108), (t > .75)*.6); c = mix(c, (70, 58, 49), st(big, .5, .8)*.5*(t < .5)); c = mix(c, (150, 156, 162), gap*st(mid, .4, .6)*.7); c = mix(c, (44, 43, 43), gap*st(mid, .65, .45)*.8)
save("Rubble", c, .9+.05*mid, np.zeros((h, w)), t*3+mid*1.2+fine*.5-gap*3, 1.2)
