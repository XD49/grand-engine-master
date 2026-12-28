# Darker paint for the metal props, towards the Frontier v01 pictures.  python paint_frontier.py <work folder> [family ...]
# Same script as ../v02_stage1/paint_crashfield_s1.py with new metal colours, stains and shine. UVs are the same, so the pictures drop in on the v02 models.
# Works at 4x and shrinks. _A albedo, _N normal (OpenGL, +Y up), _MS metallic in RGB + smoothness in alpha (Unity layout).
import sys, os, json
import numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont
W = sys.argv[1]; HERE = os.path.dirname(os.path.abspath(__file__)); S1 = HERE+"/../v02_stage1"; OUT = HERE+"/tex"; PH = HERE+"/../../../_PhotoSource/ambientCG/"
I = json.load(open(W+"/info.json")); PARTS = I["parts"]; SS = 4
def load(p): 
    a = np.asarray(Image.open(p).convert("L").resize((512, 512), Image.LANCZOS), float)/255; return a/a.mean()
def step(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
def noise(P, f, seed=0):
    p = P*f+seed*17.31; i = np.floor(p).astype(np.int64); t = p-i; t = t*t*(3-2*t); r = 0
    def h(a): n = (a[:, 0]*374761393+a[:, 1]*668265263+a[:, 2]*2147483647+seed*1274126177) & 0xffffffff; n = ((n ^ (n >> 13))*1274126177) & 0xffffffff; return ((n ^ (n >> 16)) & 0xffff)/65535
    for k in range(8):
        o = np.array([k & 1, k >> 1 & 1, k >> 2 & 1]); w = np.prod(np.where(o, t, 1-t), 1); r = r+w*h(i+o)
    return r
def fbm(P, f, seed=0, n=3): return sum(noise(P, f*2**k, seed+k)*.5**k for k in range(n))/sum(.5**k for k in range(n))
def text(s, w=256, h=128):
    im = Image.new("L", (w, h)); d = ImageDraw.Draw(im); f = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 130); b = d.textbbox((0, 0), s, font=f)
    t = Image.new("L", (b[2]-b[0], b[3]-b[1])); ImageDraw.Draw(t).text((-b[0], -b[1]), s, font=f, fill=255); return np.asarray(t.resize((w, h)), float)/255
def stamp(m, u, v):
    """sample mask m at u,v in 0..1 (v up)"""
    ok = (u >= 0) & (u < 1) & (v >= 0) & (v < 1); r = np.zeros(len(u)); r[ok] = m[((1-v[ok])*(m.shape[0]-1)).astype(int), (u[ok]*m.shape[1]).astype(int)]; return r
def rounds(u, v):
    """one cartridge standing in 0..1 x 0..1: case, shoulder, pointed bullet"""
    x = np.abs(u-.5)*2; w = np.where(v < .60, .92, np.where(v < .68, .92-(v-.60)*4, .60*np.sqrt(np.clip(1-((v-.68)/.32)**2, 0, 1)))); return ((v > 0) & (v < 1) & (x < w) & ~((v > .06) & (v < .11))).astype(float)

def run(fam):
    A = np.load(f"{W}/{fam}.npz"); res = I["res"][fam]; n = res*SS; D = I["stats"]; crew = "Crewman" in fam; coat = crew and "NoCoat" not in fam
    P = np.zeros((n, n, 3)); C = P.copy(); N = P.copy(); F = P.copy(); part = -np.ones((n, n), int); ed = np.full((n, n), 9.)
    for t in range(len(A["uv"])):
        q = A["uv"][t]*n; lo = np.floor(q.min(0)-1).astype(int).clip(0, n-1); hi = np.ceil(q.max(0)+1).astype(int).clip(0, n-1)
        X, Y = np.meshgrid(np.arange(lo[0], hi[0]+1)+.5, np.arange(lo[1], hi[1]+1)+.5); a, b, c = q; d = (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
        if abs(d) < 1e-9: continue
        w1 = ((X-a[0])*(c[1]-a[1])-(Y-a[1])*(c[0]-a[0]))/d; w2 = ((b[0]-a[0])*(Y-a[1])-(b[1]-a[1])*(X-a[0]))/d; w0 = 1-w1-w2; m = (w0 > -1e-3) & (w1 > -1e-3) & (w2 > -1e-3)
        if not m.any(): continue
        B = np.stack([w0[m], w1[m], w2[m]], 1); y, x = Y[m].astype(int), X[m].astype(int)
        P[y, x] = B@A["pos"][t]; C[y, x] = B@A["cp"][t]; N[y, x] = B@A["nrm"][t]; F[y, x] = A["fn"][t]; part[y, x] = A["part"][t]
        e = np.full(len(y), 9.)
        for k in range(3):                                          # distance in metres to the hard edges of this face
            if A["sharp"][t, k]:
                a3, b3 = A["pos"][t, k], A["pos"][t, (k+1) % 3]; L = np.linalg.norm(b3-a3); hgt = 2*np.linalg.norm(np.cross(A["pos"][t, 1]-A["pos"][t, 0], A["pos"][t, 2]-A["pos"][t, 0]))/2/L
                e = np.minimum(e, B[:, (k+2) % 3]*hgt)
        ed[y, x] = e
    M = part >= 0; ao = np.asarray(Image.fromarray(np.load(f"{W}/{fam}_ao.npy").astype(np.float32)).resize((n, n), Image.BILINEAR))[M].clip(0, 1)
    p, c, nn, f, pt, e = P[M], C[M], N[M], F[M], part[M], ed[M]; nn = nn/np.maximum(np.linalg.norm(nn, axis=1, keepdims=True), 1e-6)
    is_ = lambda *k: np.isin(pt, [PARTS.index(i) for i in k])
    ph = {"cloth": load(S1+"/photo_src/Fabric061_1K-JPG_Color.jpg"), "felt": load(S1+"/photo_src/Fabric034_1K-JPG_Color.jpg"), "knit": load(S1+"/photo_src/Fabric030_1K-JPG_Color.jpg"),
          "steel": load(PH+"Metal038/Metal038_1K-JPG_Color.jpg"), "forge": load(PH+"Metal046B/Metal046B_1K-JPG_Color.jpg")}
    rs = np.asarray(Image.open(PH+"Metal041B/Metal041B_1K-JPG_Color.jpg").convert("RGB").resize((512, 512)), float)/255; ph["rust"] = np.clip((rs[..., 0]-rs[..., 2])*2.2, 0, 1)
    def tri(k, s, q=p, nr=f):
        ax = np.abs(nr).argmax(1); uv = np.where(ax[:, None] == 0, q[:, [1, 2]], np.where(ax[:, None] == 1, q[:, [0, 2]], q[:, [0, 1]])); a = ph[k]; return a[(-uv[:, 1]/s*512).astype(int) % 512, (uv[:, 0]/s*512).astype(int) % 512]
    col = np.full((len(p), 3), .4); rough = np.full(len(p), .9); metal = np.zeros(len(p)); h = np.zeros(len(p))
    def put(m, rgb, k=1): col[m] = np.array(rgb)*(k[m][:, None] if np.ndim(k) else k)
    # ---- cloth: folds are a height field; the painted light on it comes from above
    fold = lambda q: (1-np.abs(2*fbm(q+.05*fbm(q, 5, 9)[:, None], 7, 3, 2)-1)*2).clip(0, 1)**2*.018+fbm(q, 3.2, 5, 2)*.02
    fh = fold(p); lit = np.clip((fold(p+np.array([0, 0, .012]))-fh)/.012, -.6, .6)
    cl = lambda k, s, a=1: (1+(tri(k, s)-1)*a)*(1-lit*.42)*(.86+.28*fbm(p, 2.5, 21))
    m = is_("canvas"); put(m, (.56, .555, .52), cl("cloth", .16, .8)); h[m] = fh[m]
    m = is_("web"); put(m, (.60, .60, .57), (1+(tri("cloth", .10)-1)*.9)*(.88+.2*fbm(p, 6, 4))); m2 = m & (e < .012); col[m2] *= .72
    m = is_("coat"); put(m, (.60, .615, .625), cl("felt", .45, 1.6)); h[m] = fh[m]
    m = is_("sweater"); put(m, (.53, .505, .47), cl("knit", .3, 1.5)*(.90+.16*(np.sin(p[:, 0]*150+p[:, 2]*40) > 0))); h[m] = fh[m]*.7
    m = is_("trouser"); put(m, (.43, .44, .455), cl("knit", .3, 1.2)); h[m] = fh[m]
    m = is_("glove"); put(m, (.33, .315, .30), cl("felt", .3)); m = is_("cap"); put(m, (.40, .40, .415), cl("knit", .25)*(.86+.24*(np.sin(p[:, 0]*230) > 0)))
    curl = fbm(p, 46, 8, 2); m = is_("fleece"); put(m, (.735, .72, .68), .72+.5*curl); h[m] = curl[m]*.012
    m = is_("boot"); put(m, (.285, .28, .275), (.9+.3*fbm(p, 14, 6))*(1+(tri("forge", .4)-1)*.5)); rough[m] = .7
    m = is_("dark"); put(m, (.30, .30, .295))
    if coat: put(is_("dark"), (.27, .265, .26), (.9+.25*fbm(p, 12, 2)))          # belt and coat lining
    if fam in I["head"]:                                             # frozen face: only sockets, mouth shadow and rime, no features
        hc, hu, hf = map(np.array, I["head"][fam]); q = p-hc; a, b = q@hu, q@hf; s = q@np.cross(hu, hf); m = is_("skin")
        put(m, (.55, .545, .55), .92+.16*fbm(p, 20, 3)); front = m & (b > .02)
        eye = np.exp(-(((np.abs(s)-.034)/.020)**2+((a-.008)/.016)**2)**2); mouth = np.exp(-((s/.026)**2+((a+.078)/.008)**2)**2); col[front] *= (1-.62*np.maximum(eye, mouth))[front][:, None]
        beard = m & (a < -.045) & (fbm(p, 60, 12, 2) > .47) & (mouth < .3); col[beard] = (.70, .725, .75)
    # ---- metal
    st = 1+(tri("steel", .5, c)-1)*2.0
    for k, rgb in (("steel", (.345, .357, .355)), ("lid", (.345, .357, .355)), ("door", (.375, .388, .38)), ("inner", (.185, .19, .195)), ("doorin", (.225, .23, .235))): m = is_(k); put(m, rgb, st*(.84+.32*fbm(c, 3, 31))); rough[m] = (.50+.22*fbm(c, 9, 33))[m]
    bald = is_("steel", "lid", "door") & (fbm(c, 8, 34)*.7+fbm(c, 30, 35)*.3+.10*step(.05, .0, e) > .585); col[bald] = np.array((.235, .247, .265))*st[bald][:, None]; rough[bald] = .46; metal[bald] = .45      # paint gone, blue-grey steel under it
    m = is_("bare", "rail"); put(m, (.25, .26, .275) if fam != "CF_AmmoCase" else (.135, .14, .148), 1+(tri("forge", .5, c)-1)*.8); rough[m] = .52; metal[m] = .55
    paint = is_("steel", "lid", "door", "doorin", "inner")
    ws = lambda u0, u1, v0, v1, u, v: ((u-u0)/(u1-u0), (v-v0)/(v1-v0))
    worn = fbm(c, 26, 14, 2) > .40; pale = np.array((.67, .665, .62)); ink = np.array((.10, .10, .105))
    if fam == "CF_AmmoCase":
        # pale label with three cartridges on the lid; a painted band with hard edges round the rim, so the dark latches show at 15 m
        for u, v, box, m in ((c[:, 0], c[:, 1], (-.125, .125, -.115, .115), is_("lid") & (c[:, 2] > .24) & (np.abs(c[:, 0]) < .125)),):
            a, b = ws(*box, u, v); inb = m & (a > 0) & (a < 1) & (b > 0) & (b < 1) & worn; col[inb] = pale*(.92+.12*fbm(c, 30, 2))[inb][:, None]
            for k in range(3): r = rounds((a-.14-k*.25)/.22, (b-.10)/.80); col[inb & (r > .5)] = ink
        bd = is_("steel", "lid") & (f @ np.array([0, 0, 1.]) < 9) & (c[:, 2] > .151) & (c[:, 2] < .226) & (fbm(c, 26, 14, 2) > .36); col[bd] = pale*.80*(.92+.12*fbm(c, 30, 2))[bd][:, None]
        m = is_("mag"); put(m, (.15, .155, .165), .85+.3*fbm(c, 20, 3)); rough[m] = .5; metal[m] = .4
        top = m & (f[:, 2] > .7); br = top & ((c[:, 1]*21) % 1 > .30) & (np.abs(((c[:, 0]+.206) % .103)-.051) < .027); col[br] = (.47, .40, .28); metal[br] = .6; rough[br] = .4
    if "Locker" in fam:
        m = is_("door"); u, v = c[:, 0], c[:, 2]; a, b = ws(-.125, .125, 1.04, 1.25, u, v); t = m & (stamp(text("07"), a, b) > .5) & (f @ np.array([0, 0, 1.]) < 2) & worn; col[t] = pale
        for z in (1.40, 1.48, 1.56, .22, .30, .38):                  # deep shadow under every louvre
            s = is_("door", "dark") & (np.abs(u) < .135) & (v > z-.034) & (v < z+.002); col[s] = (.055, .058, .063)
        fr = m & (np.abs(np.abs(u+.004)-.187) < .006) & (v > .12) & (v < 1.70); col[fr] *= .6
        m = is_("steel"); foot = m & (c[:, 2] < .075); col[foot] = np.array((.13, .135, .14))*(.85+.3*fbm(c, 12, 5))[foot][:, None]   # kick strip: this end is the foot
    if paint.any():
        # dirty water ran straight down: long dark stains, some of them rusty, never across the number or the label
        dr = c*np.array([1, 1, .07]); run_ = fbm(dr, 34, 70, 2)*.6+fbm(dr, 11, 72, 2)*.4; side = paint & (np.abs(f[:, 2]) < .6) & ~(np.abs(col-pale*.92).max(1) < .09); k = (step(.54, .72, run_)*(.25+.5*fbm(c, 5, 74))*side)[:, None]; col = col*(1-k)+np.array((.15, .145, .14))*k; rough += k[:, 0]*.45
        k = (step(.64, .74, run_)*.55*(fbm(c, 4, 75) > .47)*side)[:, None]; col = col*(1-k)+np.array((.27, .175, .14))*k
        rust = tri("rust", .6, c); r = paint & (rust*.55+(1-ao)*.45+.5*step(.03, .0, e)+.25*fbm(c, 7, 40) > .92); col[r] = np.array((.30, .195, .155))*(.8+.4*fbm(c, 40, 2))[r][:, None]; rough[r] = .9
        chip = paint & (e < .004+.016*step(.45, .75, fbm(c, 16, 41))) & (fbm(c, 9, 42) > .38); col[chip] = (.44, .45, .46); metal[chip] = .5; rough[chip] = .45; h[chip] -= .001
    m = is_("bare", "rail") & (e < .006) & (fbm(c, 12, 43) > .42); col[m] = (.42, .43, .44)
    if fam == "CF_KitBag":
        dx, dy = I["stats"]["CF_KitBag"]["shift"]; m = is_("canvas") & (f[:, 1] < -.6)
        a, b = ws(-.235+dx, -.095+dx, .095, .160, p[:, 0], p[:, 2]); pk = m & (p[:, 1] < -.195+dy)
        t = pk & (a > 0) & (a < 1) & (b > 0) & (b < 1); col[t] = pale; col[pk & ~t & (a > -.09) & (a < 1.09) & (b > -.2) & (b < 1.2)] *= .55          # sewn name tag: pale cloth, dark stitched border
        fl = pk & (np.abs(p[:, 2]-.182) < .006); col[fl] *= .45; col[pk & (e < .010)] *= .72                                 # flap edge and pocket seam
        for x in (-.355, .265):                                      # sewn end ring and the neck cord
            s = is_("canvas") & (np.abs(p[:, 0]-dx-x) < .008); col[s] *= .55
        s = is_("canvas") & (np.abs(p[:, 0]-dx-.315) < .018); col[s] = (.68, .67, .63); col[s & ((p[:, 0]*90) % 1 < .3)] *= .6
        for y in (.0,): s = is_("canvas") & (np.abs(p[:, 1]-dy-y) < .006) & (p[:, 2] > .2) & (p[:, 0]-dx < .25); col[s] *= .5     # zip along the top
    # ---- light that is always there: contact shade, then snow and rime with hard broken edges
    col *= (.50+.50*ao**1.1)[:, None]*(.93+.09*nn[:, 2])[:, None]
    ns = fbm(p, 6.5, 50); thr = {"CF_KitBag": .92, "CF_AmmoCase": 1.12, "CF_Locker_Standing": 1.0, "CF_Locker_Down": 1.10}.get(fam, .88); flat = .15 if crew or fam == "CF_KitBag" else .6
    up = nn[:, 2] if crew or fam == "CF_KitBag" else f[:, 2]
    sv = up*.72+(ns-.5)*.60+(ao-.6)*.35; hide = is_("inner", "doorin", "dark", "mag") | (is_("skin") & (up < .8))
    if "Locker" in fam: a, b = ws(-.15, .15, 1.0, 1.29, c[:, 0], c[:, 2]); sv = sv-.3*(is_("door") & (a > 0) & (a < 1) & (b > 0) & (b < 1))   # wind keeps the number clear
    snow = (sv > thr-.22) & ~hide & (up > flat)
    lip = (sv > thr-.27) & ~snow & ~hide & (up > flat); col[lip] *= .80
    col[snow] = np.array((.70, .73, .765))*(.90+.16*fbm(p, 24, 51))[snow][:, None]*(.72+.28*ao)[snow][:, None]; rough[snow] = .8; metal[snow] = 0; h[snow] += .006
    # rime only where it has a cause: the broken rim of a snow patch, and caught on hard edges
    rime = ~snow & ~hide & (ao > .5) & (((sv > thr-.30) & (up > flat) & (fbm(p, 55, 60, 2) > .60)) | ((e < .007) & paint & (fbm(p, 8, 61) > .60))); col[rime] = col[rime]*.45+np.array((.60, .63, .67))*.55
    # washed-out range: lift the blacks, pull the colour out
    g = col.mean(1, keepdims=True); col = g+(col-g)*.75; col = .02+col*.96
    # ---- back to the sheet, fill the gutters, normals from the height, shrink
    def sheet(v): o = np.zeros((n, n)+v.shape[1:]); o[M] = v; return o
    S = {"A": sheet(col), "X": sheet(np.stack([rough, metal, h], 1))}; k = M.copy()
    for _ in range(SS*3):
        for d in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            r = np.roll(k, d, (0, 1)) & ~k
            for q in S: S[q][r] = np.roll(S[q], d, (0, 1))[r]
            k |= r
    S["A"][~k] = col.mean(0); S["X"][~k] = (.8, 0, 0)
    px = D[fam if fam != "CF_AmmoCase" else "CF_AmmoCase_Open"]["px_per_m"]
    def shrink(a): return a.reshape(res, SS, res, SS, -1).mean((1, 3))
    alb = shrink(S["A"]); hs = shrink(S["X"])[..., 2]; bl = sum(np.roll(alb, d, (0, 1)) for d in ((0, 1), (0, -1), (1, 0), (-1, 0)))/4; alb = np.clip(alb+(alb-bl)*.25, .035, .86)
    gx = (np.roll(hs, -1, 1)-np.roll(hs, 1, 1))/2*px; gy = (np.roll(hs, -1, 0)-np.roll(hs, 1, 0))/2*px; mk = shrink(M.astype(float)[..., None])[..., 0] > .99; gx, gy = [np.clip(g_, -.8, .8)*mk for g_ in (gx, gy)]
    nm = np.stack([-gx, -gy, np.ones_like(gx)], 2); nm /= np.linalg.norm(nm, axis=2, keepdims=True); rm = shrink(S["X"])
    sv = lambda a, s: Image.fromarray((np.clip(a, 0, 1)*255+.5).astype(np.uint8)[::-1]).save(f"{OUT}/{fam}_{s}.png", optimize=True)
    sv(alb, "A"); sv(nm*.5+.5, "N"); sv(np.dstack([rm[..., 1]]*3+[1-rm[..., 0]]), "MS")
    return fam, round(float(alb[mk].mean()), 3), round(float(snow.mean()), 2)
if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    with Pool(4) as pool:
        for r in pool.imap_unordered(run, sys.argv[2:] or ["CF_AmmoCase", "CF_Locker_Standing", "CF_Locker_Down"]): print("TEX", *r)
