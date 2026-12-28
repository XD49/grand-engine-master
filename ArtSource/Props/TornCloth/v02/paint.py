# ART-CLOTH-2: ../v01's torn cloths, the cut-out painted 4 times finer than the picture and stored as how much of a pixel is cloth, so an edge or a thread can end between two pixels. New: worn little holes, bare warp threads, snow caught on ledges.  python paint.py [look.png]      Made from the crash kit's own fabric photo (already in the repo). Nothing is downloaded.
# A tear follows the threads: down the cloth it is nearly straight, across it goes in steps. Loose threads hang from it, and the torn edge is paler.
import os, sys, numpy as np; from PIL import Image; from scipy import ndimage as nd; from spec import CLOTH, SHEETS; H = os.path.dirname(os.path.abspath(__file__))
F = np.asarray(Image.open(H+"/../../CrashField/v02_stage1/photo_src/Fabric061_1K-JPG_Color.jpg").convert("L")).astype(float); F = (F-nd.gaussian_filter(F, 60))/F.std()
def steps(r, n, amp, lo, hi):
    """a torn line across the threads: flat for a few threads, then a jump"""
    o = np.empty(n); i = 0; v = 0.
    while i < n: k = int(r.integers(lo, hi)); v = v*.62+r.normal(0, amp); o[i:i+k] = v; i += k
    return o
SS = 4
def mask(c):
    """cloth, loose threads and caught snow, SS times finer than the picture"""
    W, H_ = c["px"][0]*SS, c["px"][1]*SS; q = c["r"]*SS/128; r = np.random.default_rng(c["seed"]+100); Y, X = np.mgrid[0:H_, 0:W].astype(np.float32); A = np.ones((H_, W), bool); N, M = c["N"], c["M"]; hem = c["hem"]; ys = np.arange(H_)
    rag = lambda n, a: steps(r, n, a*q, int(5*q), int(16*q))+steps(r, n, a*.45*q, max(2, int(1.2*q)), int(4*q))+nd.gaussian_filter1d(r.normal(size=n), 1.2*q)*a*.5*q          # big steps, small steps, then no step at all
    xs = [0]+[i/N*W for i in sorted(c["slits"])]+[W]
    for k, (a, b) in enumerate(zip(xs, xs[1:])):
        i0, i1 = int(a), int(b); n = i1-i0; e = c["ends"][k]
        if "b" in hem and e > .95: continue
        t = np.linspace(-1, 1, n); sl = r.uniform(.2, .6)*min(n, 90*q)*r.choice((-1, 1)); L = e*H_-abs(sl)*.5-12*q+sl*.5*np.sign(t)*abs(t)**r.uniform(.6, 2)-r.uniform(4, 22)*q*t*t+rag(n, 6); A[:, i0:i1] &= Y[:, i0:i1] < L[None]
    for i, (j0, op) in c["slits"].items():
        x0, y0 = i/N*W, j0/M*H_; wander = nd.gaussian_filter1d(r.normal(size=H_), 20*q); wander *= 3.5*q/wander.std()*np.clip((ys-y0)/(30*q), 0, 1)
        for s in (-1, 1): g = np.clip(ys-y0, 0, None)*op*.5*r.choice((.3, .7, 1.2, 1.7))+rag(H_, 1.6)*np.clip((ys-y0)/(12*q), 0, 1)+s*wander+.9*SS; g = np.where(ys >= y0, np.maximum(g, .6*SS), 0)[:, None]; A &= ~((s*(X-x0) >= 0) & (s*(X-x0) < g))
        n = r.uniform(5, 18)*q; s = r.choice((-1, 1)); A &= ~((s*(X-x0) > 0) & (s*(X-x0) < n) & (abs(Y-y0-s*(X-x0)*r.uniform(-.3, .3)) < 1.6*q*(1-s*(X-x0)/n)+.4*SS))          # it turns the corner and thins out
    if "l" not in hem: A &= X >= (2*q+abs(rag(H_, 2.4)))[:, None]
    if "r" not in hem: A &= X < W-(2*q+abs(rag(H_, 2.4)))[:, None]
    n1 = nd.gaussian_filter(r.normal(size=(H_, W)), (5*q, 2.2*q)); n1 /= n1.std(); n2 = nd.gaussian_filter(r.normal(size=(H_, W)), (1.3*q, 2.6*q)); n2 /= n2.std(); ho = np.zeros_like(A)
    def hole(cx, cy, a, b, p=2.6): m = abs((X-cx)/a)**p+abs((Y-cy)/b)**p; return m < 1+(.38*n1+.28*n2)
    for u, v, w, h in c["holes"]:
        cx, cy, a, b = u*W, v*H_, w*c["r"]*SS/2, h*c["r"]*SS/2; ho |= hole(cx, cy, a*.85, b*.85); s = r.choice((-1, 1)); x1 = cx+s*a*.7; n = b*r.uniform(1.4, 2.6); ho |= (abs(X-x1) < (2.2*q+.5*SS)*(1-(Y-cy)/n)) & (Y > cy) & (Y < cy+n); y1 = cy-b*r.uniform(-.2, .6); m = a*r.uniform(1.3, 1.9); ho |= (abs(Y-y1) < (1.8*q+.5*SS)*(1-(s*(cx-X))/m)) & (s*(cx-X) > 0) & (s*(cx-X) < m)
    H0 = ~A | ho; D = nd.distance_transform_edt(~H0[::4, ::4])*4          # small worn holes, most of them close to a tear, some along the creases
    for _ in range(c["small"]):
        for _ in range(60):
            x, y = r.uniform(.04, .96)*W, r.uniform(.10, .92)*H_; d = D[int(y/4), int(x/4)]
            if d > 5*q and r.random() < np.exp(-(d-5*q)/(16*q))+.03: break
        z = (1.3+r.exponential(1.6))*q+.5*SS; ho |= hole(x, y, min(z, 7*q)*r.uniform(.6, 1.1), min(z, 7*q)*r.uniform(.8, 1.7), 2.)
    A &= ~ho; lab, n = nd.label(A); A = lab == np.argmax(np.bincount(lab[A]))
    T = np.zeros_like(A); B = SS                                          # threads as thick as one pixel of the picture, thinner at the tip
    def line(x, y, n, dx, dy, bend):
        for k in range(int(n)):
            x += dx; y += dy
            if not (B < x < W-B and 0 < y < H_-1): break
            dx += bend[0]+r.normal(0, .035); dy += bend[1]; w = B/2 if k < n*.7 else B*.38; T[max(0, int(y-(w if abs(dx) > abs(dy) else .5))):int(y+(w if abs(dx) > abs(dy) else .5))+1, max(0, int(x-(w if abs(dy) >= abs(dx) else .5))):int(x+(w if abs(dy) >= abs(dx) else .5))+1] = True
    up = A & ~np.roll(A, -1, 0); up[-1] = False
    for x in [int(i*1.6)*B+B//2 for i in range(int(W/B/1.6))]:                             # the warp: threads hang from the lower edges, close together, some long
        for y in np.nonzero(up[:, x])[0]:
            if r.random() < .8: line(x, y-B, min(r.exponential(5.5*q)*(3 if r.random() < .10 else 1)+2*q, 44*q), r.normal(0, .07), 1, (r.normal(0, .003), 0))
    for s in (-1, 1):
        sd = A & ~np.roll(A, -s, 1)
        for y in [int(i*1.7)*B+B//2 for i in range(int(H_/B/1.7))]:                        # the weft: short ends out of the sides, drooping
            for x in np.nonzero(sd[y])[0]:
                if 4 < x < W-5 and r.random() < .36: line(x-s*B, y, r.exponential(2.6*q)+1.6*q+B, s, r.normal(0, .1), (0, .035/q*.8))
    T &= ~A
    ok = A | T; S = np.zeros_like(A); dn = A & ~np.roll(A, 1, 0); dn[0] = "t" in hem; lump = nd.gaussian_filter1d(r.normal(size=(1, W)), 7*q, axis=1)[0]; lump /= lump.std(); fine = nd.gaussian_filter1d(r.normal(size=W), 1.6*q); fine /= fine.std()
    ly, lx = np.nonzero(dn); al_, be = np.zeros((H_, W), bool), None      # snow on what faces up: the upper hem and the lower lips of the holes
    for y, x in zip(ly, lx):
        t = (2.4+2.4*lump[x]+1.0*fine[x])*q if y else (1.0+2.6*lump[x]+1.2*fine[x])*q
        if t > 1.2*q: S[max(0, int(y-t*.75)) if y else 0:int(y+t*(.8 if y else 1.5)), x] = True
    S &= nd.binary_opening(S, np.ones((B, B))) ; return A, T, S
def paint(c):
    W, H_ = c["px"]; R = c["r"]; r = np.random.default_rng(c["seed"]); q = R/128; Y, X = np.mgrid[0:H_, 0:W]; hem = c["hem"]; sm = lambda s: nd.gaussian_filter(r.normal(size=(H_, W)), s, mode="wrap")
    A4, T4, S4 = mask(c); cov = lambda m: m.reshape(H_, SS, W, SS).mean((1, 3)); al = np.clip((cov(A4 | T4 | S4)-.5)*1.5+.5+.10*(cov(T4) > .3), 0, 1); al = np.where(al < .06, 0, al); A = cov(A4) > .5; lab, n = nd.label(al >= .5); big = np.argmax(np.bincount(lab[lab > 0])); al = np.where((al >= .5) & (lab != big), .3, al); K = al >= .5; T = K & ~A & (cov(S4) < .4); Sn = cov(S4)          # (what is not joined to the cloth is dropped: nothing hangs in the air)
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
    lit = nd.gaussian_filter(Sn, .8); lum = 138+20*np.clip((lit-np.roll(lit, -2, 0))*3, -1, 1)+5*r.normal(size=(H_, W)); s_ = np.clip(Sn*1.25, 0, 1)[..., None]; col = col*(1-s_)+np.stack([lum*.97, lum, lum*1.04], 2)*s_                       # caught snow, a little darker on its underside
    if c["ties"]:
        for i in range(c["ties"]+1): x, y = min(max(i/c["ties"]*W, 5), W-6), 4; d = np.hypot(X-x, Y-y); col[d < 2.6] = (92, 86, 78); col[d < 1.2] = 14
    col = np.where(T[..., None], th*.92, col); ix = nd.distance_transform_edt(~K, return_distances=False, return_indices=True); col = col[ix[0], ix[1]]
    return np.dstack([np.clip(col, 0, 255), al*255.]).astype(np.uint8)
if __name__ == "__main__":
    for s, (w, h) in SHEETS.items():
        o = np.zeros((h, w, 4), np.uint8); o[...] = (60, 57, 52, 0)
        for k, c in CLOTH.items():
            if c["sheet"] == s: p = paint(c); x, y = c["at"]; o[y:y+p.shape[0], x:x+p.shape[1]] = p; print(k, "cloth left %.0f%%" % (100*(p[..., 3] > 0).mean()))
        Image.fromarray(o).save(f"{H}/tex/{s}.png")
        if len(sys.argv) > 1: k = o[..., 3:] >= 128; Image.fromarray(np.where(k, np.clip(o[..., :3]*1.0, 0, 255), 176).astype(np.uint8)).resize((w*2, h*2), 0).save(sys.argv[1]+s+".png")
