# the foundation block's own surface, 2 x 4 m at 64 px/m, tiles both ways: PourConcrete with big field stones showing where the skin has worn off. python -B make_tex.py
import numpy as np; from PIL import Image
T = "../v01/tex/PourConcrete_"; o = lambda n: np.asarray(Image.open(T+n+".png")).astype(float); W, H = 128, 256; R = np.random.default_rng(7)
def dots(m, tries, rmin):                                                # stones thrown one after another, none on another
    P = []
    for _ in range(tries):
        x, y, r = R.uniform(0, W), R.uniform(0, H), R.uniform(rmin, m)
        if all(np.hypot((x-a+W/2) % W-W/2, (y-b+H/2) % H-H/2) > (r+c)*.93 for a, b, c in P): P.append((x, y, r))
    return P
P = dots(19, 60, 13)+[]; Q = dots(11, 0, 6); yy, xx = np.mgrid[0:H, 0:W]
small = [(x, y, r) for x, y, r in dots(9, 900, 5) if all(np.hypot((x-a+W/2) % W-W/2, (y-b+H/2) % H-H/2) > r+c+1 for a, b, c in P)]
ns = R.normal(0, 1, (H, W))
for _ in range(3): ns = (ns*2+np.roll(ns, 1, 0)+np.roll(ns, -1, 0)+np.roll(ns, 1, 1)+np.roll(ns, -1, 1))/6
ns /= ns.std(); big = sum(np.cos(2*np.pi*(a*xx/W+b*yy/H)+R.uniform(0, 6.3)) for a, b in ((1, 1), (2, 1), (1, 3), (0, 2), (2, 3))); big /= big.std()      # where the skin is still on, the stones do not show
h = np.zeros((H, W)); tint = np.zeros((H, W)); mask = np.zeros((H, W))
for x, y, r in P+small:                                                  # each a broken stone: a few flat cuts, not a ball
    dx, dy = (xx-x+W/2) % W-W/2, (yy-y+H/2) % H-H/2; n = R.integers(5, 8); an = np.sort(R.uniform(0, 2*np.pi, n)); d = np.max([dx*np.cos(t)+dy*np.sin(t)-r*R.uniform(.72, 1) for t in np.linspace(0, 2*np.pi, n, endpoint=False)+R.uniform(-.25, .25, n)], axis=0)
    d = d+ns*1.1; i = d < 0; tl = R.uniform(-.035, .035, 2); h = np.where(i, np.minimum(1, -d/2.2)*(.75+tl[0]*dx+tl[1]*dy), h); tint = np.where(i, R.uniform(-1, 1), tint); mask = np.where(i, 1, mask)
g = R.normal(0, 1, (H, W)); g = (g+np.roll(g, 1, 0)+np.roll(g, 1, 1))/3; col = o("colour"); L = col.mean(2, keepdims=True)
soft = np.clip(.55+.55*big, .12, .85)[..., None]; mortar = col*.84; stone = np.array([88, 91, 95.])*(1+.14*tint[..., None])*(1+.10*g[..., None])*(.80+.24*h[..., None])*(.75+.25*L/L.mean()); rim = (mask == 0) & ((np.roll(mask, 1, 0)+np.roll(mask, -1, 0)+np.roll(mask, 1, 1)+np.roll(mask, -1, 1)) > 0)
c = np.where(mask[..., None] > 0, stone*soft+mortar*(1-soft), mortar); c[rim] *= (1-.28*np.clip((soft-.3)/.5, 0, 1))[rim]; Image.fromarray(np.clip(c, 0, 255).astype("uint8")).save("tex/Foundation_colour.png")
z = h*2.0*soft[..., 0]+g*.12; nx, ny = (np.roll(z, 1, 1)-np.roll(z, -1, 1))/2, (np.roll(z, -1, 0)-np.roll(z, 1, 0))/2; n0 = o("normal")/127.5-1; n = np.stack([n0[..., 0]+nx*.8, n0[..., 1]+ny*.8, np.ones((H, W))], 2); n /= np.linalg.norm(n, axis=2, keepdims=True); Image.fromarray(((n+1)*127.5).astype("uint8")).save("tex/Foundation_normal.png")
Image.fromarray(np.clip(o("rough")*np.where(mask > 0, .93, 1.04), 0, 255).astype("uint8")).save("tex/Foundation_rough.png"); [Image.open(T+n+".png").save(f"tex/Foundation_{n}.png") for n in ("metal", "snowtop")]
