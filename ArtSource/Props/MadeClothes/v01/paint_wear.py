# ART-CLOTH-1 (b): two sheets for the made clothes, 256 x 256, 128 pixels a metre; every row repeats sideways (2 m).      python paint_wear.py
#   Wool.png : rows 0-139 coat (hem torn at the bottom) | 144-199 sleeves and trousers | 204-219 strap | 222-229 rope | 232-255 fleece
#   Ochre.png: rows 0-111 big cloth, dark stripe and torn end at the bottom | 116-139 strip | 144-167 strip | 172-239 plain cloth with patches
import os, numpy as np; from PIL import Image; from scipy import ndimage as nd; H = os.path.dirname(os.path.abspath(__file__)); N = 256
q_ = np.random.default_rng(2); F = nd.gaussian_filter(q_.normal(size=(N, N)), (.25, 1.6), mode="wrap")*1.6+nd.gaussian_filter(q_.normal(size=(N, N)), (1.6, .25), mode="wrap")*1.6; F /= F.std()          # threads both ways, uneven
r = np.random.default_rng(5); X, Y = np.meshgrid(np.arange(N), np.arange(N)); sm = lambda *s: (lambda a: a/a.std())(nd.gaussian_filter(r.normal(size=(N, N)), s if len(s) > 1 else s[0], mode="wrap")); one = lambda s: (lambda a: a/a.std())(nd.gaussian_filter1d(r.normal(size=N), s, mode="wrap"))
A = np.array; mix = lambda c, d, m: c*(1-m[..., None])+A(d)*m[..., None]; cl = lambda a: np.clip(a, 0, 1)
def cloth(col, dirt, pale, k=.10): c = np.broadcast_to(A(col), (N, N, 3)).copy(); c = mix(c, dirt, cl(.32+.26*sm(11)+.14*sm(3))*.75); c = mix(c, pale, cl(sm(6)-.8)*.5); return c*(1+k*F+.05*sm(1.2))[..., None]
def folds(c, a, b, amp=.13): f = sm(26, 5)*amp; m = (Y >= a) & (Y < b); c[m] *= (1+f[m])[:, None]
def torn(al, a, b, long, seed_s=3): e = b-3-abs(one(9))*long-abs(one(seed_s))*long*.45; al[(Y > e[None]) & (Y >= a) & (Y < b)] = 0; th = (r.random(N) < .30)[None] & (Y > e[None]) & (Y < np.minimum(e+2+r.exponential(5, N), b)[None]) & (Y >= a) & (Y < b); al[th] = 1; return e
def patch(c, x, y, w_, h, tint): m = (abs((X-x+N/2) % N-N/2) < w_/2+.8*one(2)[Y[:, 0]][:, None]) & (abs(Y-y) < h/2); c[m] = c[m]*A(tint); e = m & ~nd.binary_erosion(m, iterations=1); c[e] *= .62; s = e & (((X+Y) % 4) < 2); c[s] = A([.50, .48, .43])
def frost(c, m): return mix(c, (.62, .625, .62), cl(m))
# --- the coat's wool: the crew's grey, washed out
c = cloth((.345, .345, .345), (.185, .170, .155), (.47, .465, .45)); al = np.ones((N, N)); folds(c, 0, 140, .15); folds(c, 144, 200, .12)
e = torn(al, 0, 140, 6); v = cl((Y-78)/60)*(Y < 140); c = mix(c, (.20, .180, .155), v*cl(.55+.25*sm(8))*.8); c = frost(c, (Y < 140)*cl((14-Y)/14)*.45*cl(.7+.5*sm(3))); c = frost(c, (Y < 140)*cl((Y-122)/16)*cl(.4+.5*sm(3))*.9)          # wet and dirty low down, frozen at the hem
patch(c, 40, 70, 20, 17, (1.16, 1.12, 1.02)); patch(c, 168, 96, 17, 21, (1.18, 1.12, 1.0)); patch(c, 100, 168, 18, 15, (1.14, 1.10, 1.0)); patch(c, 214, 184, 14, 14, (1.2, 1.12, 1.0))
m = (Y >= 204) & (Y < 220); c[m] = (cloth((.245, .205, .165), (.13, .11, .095), (.36, .32, .27), .05))[m]; c[(Y == 204) | (Y == 219)] *= .6
m = (Y >= 222) & (Y < 230); c[m] = (A([.44, .40, .33])[None, None]*(.72+.34*(((X+Y*1.6) % 6) < 3.4))[..., None]*(1+.10*sm(4))[..., None])[m]
m = (Y >= 232); fl = cloth((.46, .445, .42), (.25, .225, .195), (.60, .59, .565), .03)*(1+.16*sm(1.3)+.10*sm(3))[..., None]; c[m] = fl[m]; c = frost(c, m*cl(sm(2.5)-.7)*.6)
Image.fromarray((np.dstack([np.clip(c, .05, .78), al])*255).astype(np.uint8)).save(H+"/tex/Wool.png")
# --- the found cloth: faded ochre, one dark stripe, like on the dead
c = cloth((.560, .470, .325), (.220, .180, .140), (.60, .545, .445)); al = np.ones((N, N)); folds(c, 0, 112, .16); folds(c, 172, 240, .12); yy = Y+1.3*one(7)[None]
for a, b in ((76, 90), (93, 96)): m = (yy > a) & (yy < b); c[m] = c[m]*.25+A([.225, .19, .155])*(.75*(1+.10*F[m]))[:, None]
e = torn(al, 0, 112, 7); c = frost(c, (Y < 112)*cl((12-Y)/12)*.5*cl(.7+.5*sm(3))); c = frost(c, (Y < 240)*cl(sm(2.5)*.6+sm(8)*.5-1.0)*.6)
for q in (116, 144):
    a, b = 1.2+abs(one(1.6))*1.3, 1.2+abs(one(1.6))*1.3; m = (Y >= q) & (Y < q+24); y = Y-q; al[m & ((y < a[None]) | (y >= 24-b[None]))] = 0; g = m & ((y < a[None]+1.5) | (y >= 22.5-b[None])); c = mix(c, (.60, .55, .44), g*.55); c[m & (y > 19)] *= .72
patch(c, 60, 205, 22, 18, (.60, .60, .66)); patch(c, 180, 212, 18, 22, (.62, .66, .74))
Image.fromarray((np.dstack([np.clip(c, .05, .78), al])*255).astype(np.uint8)).save(H+"/tex/Ochre.png")
