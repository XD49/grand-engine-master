# the torn cloths' pictures, with the holes in the alpha. python paint.py      Made from the crash kit's own fabric photo (already in the repo). Nothing is downloaded.
# A tear follows the threads: down the cloth it is nearly straight, across it goes in steps. Loose threads hang from it, and the torn edge is paler.
import os, numpy as np; from PIL import Image; from scipy import ndimage as nd; from spec import CLOTH, SHEETS; H = os.path.dirname(os.path.abspath(__file__))
F = np.asarray(Image.open(H+"/../../CrashField/v02_stage1/photo_src/Fabric061_1K-JPG_Color.jpg").convert("L")).astype(float); F = (F-nd.gaussian_filter(F, 60))/F.std()
def steps(r, n, amp, lo, hi):
    """a torn line across the threads: flat for a few threads, then a jump"""
    o = np.empty(n); i = 0; v = 0.
    while i < n: k = int(r.integers(lo, hi)); v = v*.62+r.normal(0, amp); o[i:i+k] = v; i += k
    return o
def paint(c):
    W, H_ = c["px"]; R = c["r"]; r = np.random.default_rng(c["seed"]); q = R/128; Y, X = np.mgrid[0:H_, 0:W]; A = np.ones((H_, W), bool); N, M = c["N"], c["M"]; hem = c["hem"]; sm = lambda s: nd.gaussian_filter(r.normal(size=(H_, W)), s, mode="wrap")
    xs = [0]+[i/N*W for i in sorted(c["slits"])]+[W]
    for k, (a, b) in enumerate(zip(xs, xs[1:])):                      # the strips' lower ends: a slant, then steps
        i0, i1 = int(a), int(b); n = i1-i0; e = c["ends"][k]
        if "b" in hem and e > .95: continue
        t = np.linspace(-1, 1, n); sl = r.uniform(.25, .75)*min(n, 90*q)*r.choice((-1, 1)); L = e*H_-abs(sl)*.5+sl*.5*np.sign(t)*abs(t)**r.uniform(.6, 2)-r.uniform(4, 22)*q*t*t+steps(r, n, 8*q, 2, max(3, int(9*q))); A[:, i0:i1] &= Y[:, i0:i1] < L[None]
    for i, (j0, op) in c["slits"].items():                            # tears down the cloth
        x0, y0 = i/N*W, j0/M*H_
        for s in (-1, 1):
            g = .5+np.clip(np.arange(H_)-y0, 0, None)*op*.5*r.choice((.15, .6, 1.2, 2.1))+steps(r, H_, 1.5*q, int(6*q)+2, int(26*q)+4)*(np.arange(H_) > y0+4); g = np.where(np.arange(H_) >= y0, np.maximum(g, .6), 0)[:, None]; A &= ~((s*(X-x0) >= 0) & (s*(X-x0) < g))
        n = int(r.integers(5, 20)*q); s = int(r.choice((-1, 1))); z = np.arange(1, n+1); yy = int(y0)+(np.cumsum(r.random(n) < .3)*r.choice((-1, 1), 1)).astype(int); r.random() < .7 and A.__setitem__((np.clip(yy, 0, H_-1), np.clip(int(x0)+s*z, 0, W-1)), False)          # most tears end in a corner: they turn and run a little way across
    if "l" not in hem: g = 2+abs(steps(r, H_, 3*q, 4, 20)); A &= X >= g[:, None]
    if "r" not in hem: g = 2+abs(steps(r, H_, 3*q, 4, 20)); A &= X < W-g[:, None]
    for u, v, w, h in c["holes"]:                                     # holes: rough blocks along the weave, then a run out of a corner
        cx, cy, a, b = u*W, v*H_, w*R/2, h*R/2; top = cy-b*(.7+.3*np.cos(np.linspace(-1.4, 1.4, W)*0))-steps(r, W, 5*q, 2, 8); bot = cy+b+steps(r, W, 7*q, 2, 7); li = cx-a+steps(r, H_, 4*q, 3, 12)+(Y[:, 0]-cy)*r.uniform(-.25, .25); re = cx+a+steps(r, H_, 5*q, 3, 12)+(Y[:, 0]-cy)*r.uniform(-.3, .3)
        ho = (Y > top[None]) & (Y < bot[None]) & (X > li[:, None]) & (X < re[:, None]); d = ((X-cx)/a)**2+((Y-cy)/b)**2; ho &= d < 1.7+.4*np.sign(r.normal()); s = r.choice((-1, 1)); x1 = int(cx+s*a*.8); n = int(b*r.uniform(1.2, 2.6)); ho[int(cy):int(cy+b+n), max(0, x1-1):x1+1+int(q > .7)] = True; A &= ~ho
    A = nd.binary_opening(A, np.ones((2, 2))) | (A & (Y < 8)); lab, n = nd.label(A); A = lab == np.argmax(np.bincount(lab[A]))          # loose crumbs fall off
    T = np.zeros_like(A)                                              # threads: down from every torn edge above a gap, short ones out of the side edges
    up = A & ~np.roll(A, -1, 0); up[-1] = False; dn = A & ~np.roll(A, 1, 0); dn[0] = False
    for y, x in zip(*np.nonzero(up)):
        if r.random() < .30:
            n = int(r.exponential(9*q)+2); n = min(n, int(46*q)); xx = float(x); lean = r.normal(0, .16)
            for k in range(1, n):
                xx += lean+r.normal(0, .22)
                if y+k < H_ and 0 <= xx < W: T[y+k, int(xx)] = True
    for s in (-1, 1):
        for y, x in zip(*np.nonzero(A & ~np.roll(A, -s, 1))):
            if 0 < x < W-1 and r.random() < .22:
                for k in range(1, int(r.integers(2, 6)*max(q, .7))+1):
                    yy, xx = y+int(k*k*.12), x+s*k
                    if 0 <= xx < W and yy < H_: T[yy, xx] = True
    T &= ~A
    k = 1024*R//(128*4); fab = np.asarray(Image.fromarray(F.astype(np.float32)).resize((int(1024*q*.5), int(1024*q*.5)), Image.LANCZOS)); w = np.tile(fab, (3, 3))[:H_, :W]; w = nd.gaussian_filter(w, 1.1); w = w/max(w.std(), .1)
    st, fr = sm(26*q), nd.zoom(sm(1), 1)*0+1.; st /= st.std(); a_, b_, c_ = sm(1.0), sm(4*q), sm(18*q); fr = .45*a_/a_.std()+.55*b_/b_.std()+.75*c_/c_.std(); g = 41+2.2*w+2.0*r.normal(size=(H_, W))+6.5*st
    fold = nd.gaussian_filter1d(r.normal(size=W+80), 5*q)[:W]; fold = fold/fold.std(); wav = nd.map_coordinates(fold, [np.clip(X+6*q*st, 0, W-1)], order=1); g += 5.5*wav                                      # creases down the cloth
    fd = nd.distance_transform_edt(np.pad(A, ((0, 0), (0, 0))))
    for x in (W/3, 2*W/3): m = abs(X-x) < 1.1; g[m] *= .72; g[abs(X-x-2.4*q) < .9] += 9                                                 # sewn seams between the cloth's lengths
    hb = np.zeros_like(A)
    for e, m in (("t", Y < 7*q), ("l", X < 5*q), ("r", X > W-5*q), ("b", Y > H_-6*q)):
        if e in hem: hb |= m
    g = np.where(hb, g*.86, g); ln = nd.binary_dilation(hb) & ~hb; g = np.where(ln, g+13*((X+Y)//2 % 2), g)
    col = np.stack([g*1.05, g, g*.93], 2); th = np.array([126., 118., 102.])*(1+.16*r.normal(size=(H_, W, 1)))
    e1 = np.clip(1-(fd-1)/(3.4*max(q, .7)), 0, 1)*(~hb | (Y > 8)); e1 = np.where((X < 2) | (X > W-3) | (Y < 2), 0, e1)*(.62+.38*(r.random((H_, W)) < .6)); col = col*(1-.80*e1[..., None])+th*.80*e1[..., None]      # the torn edge: pale open threads
    near = np.clip(1-(fd-3)/(13*q), 0, 1)*(((X % 3) == 0) | ((Y % 4) == 0))*(r.random((H_, W)) < .5)*.24; col = col*(1-near[..., None])+th*near[..., None]                                                          # pulled threads near it
    f = np.clip((fr-.35*wav-1.0)/1.6, 0, 1)*.42+np.clip(1-Y/(9*q)+.4*fr, 0, 1)*.6*("t" in hem); f = np.clip(f, 0, .8)[..., None]; col = col*(1-f)+np.array([150, 155, 162])*f                                                  # frost in the creases and on the upper hem
    if c["ties"]:
        for i in range(c["ties"]+1): x, y = min(max(i/c["ties"]*W, 5), W-6), 4; d = np.hypot(X-x, Y-y); col[d < 2.6] = (92, 86, 78); col[d < 1.2] = 14
    col = np.where(T[..., None], th*.92, col); K = A | T; ix = nd.distance_transform_edt(~K, return_distances=False, return_indices=True); col = col[ix[0], ix[1]]
    return np.dstack([np.clip(col, 0, 255), K*255.]).astype(np.uint8)
if __name__ == "__main__":
    for s, (w, h) in SHEETS.items():
        o = np.zeros((h, w, 4), np.uint8); o[...] = (60, 57, 52, 0)
        for k, c in CLOTH.items():
            if c["sheet"] == s: p = paint(c); x, y = c["at"]; o[y:y+p.shape[0], x:x+p.shape[1]] = p; print(k, "cloth left %.0f%%" % (100*(p[..., 3] > 0).mean()))
        Image.fromarray(o).save(f"{H}/tex/{s}.png")
