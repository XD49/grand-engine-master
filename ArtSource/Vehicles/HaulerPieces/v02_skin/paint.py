# ART-HAULER-TEX-1: paints the Nose's skin from nose.json. python paint.py     -> tex/Nose_colour, _normal, _mask (R metal, G ledge, B may hold snow, A smoothness: the game's own order)
# Every mark sits where the aircraft has it: seams on the frames, rivets on the seams, streaks from the drains, scrapes on the slide side. No words, no numbers.
import json, os, sys, math, numpy as np; from PIL import Image; from scipy.ndimage import gaussian_filter as G, distance_transform_edt as EDT, map_coordinates, zoom
HV = os.path.dirname(os.path.abspath(__file__)); WHO = (sys.argv[1:] or ["nose"])[0]; J = json.load(open(f"{HV}/{WHO if WHO in ('nose', 'mid', 'tail', 'small') else 'nose'}.json")); SS = 2; D = 64*SS; PH = HV+"/../../../_PhotoSource/ambientCG/"; A = J["area"]; PER = J["per"]; COL = J["cols"]
rng = np.random.default_rng(7); c3 = lambda *v: np.array(v, np.float32)
photo = lambda n, k="Color": np.asarray(Image.open(f"{PH}{n}/{n}_1K-JPG_{k}.jpg").convert("L"), np.float32)/255
P38, P46, P41, P63 = photo("Metal038"), photo("Metal046B"), photo("Metal041B"), photo("Metal063"); [q.__isub__(q.mean()) for q in (P38, P46, P41, P63)]; P38 /= P38.std(); P46 /= P46.std(); P41 /= P41.std(); P63 /= P63.std()
def noise(h, w, s, seed, oc=4):
    """soft noise, about -1..1, its largest blot s pixels wide"""
    r = np.random.default_rng(seed); o = np.zeros((h, w), np.float32); a = 1.
    for k in range(oc):
        q = max(1.2, s/2**k); g = r.normal(size=(int(h/q)+4, int(w/q)+4)).astype(np.float32); y, x = np.mgrid[0:h, 0:w].astype(np.float32); o += a*map_coordinates(g, [y/q+1, x/q+1], order=1); a *= .55
        if q <= 1.3: break
    return o/o.std()/2
SM = lambda x, a, b: np.clip((x-a)/(b-a), 0, 1)**2*(3-2*np.clip((x-a)/(b-a), 0, 1))
PAINT, BARE, PRIMER, DIRT, SOOT, FROST = c3(.335, .375, .415), c3(.52, .54, .56), c3(.34, .37, .27), c3(.105, .10, .095), c3(.045, .045, .048), c3(.70, .74, .79)
class R:
    """one area of the sheet in metres. u runs right, v runs down. C colour, H height in mm, M metal, Q roughness, S may hold snow"""
    def __init__(s, w, h, col, seed=1, rough=.62, u0=0., v0=0., d=D):
        s.d = d; s.w, s.h = int(round(w*d)), int(round(h*d)); s.u0, s.v0 = u0, v0; sh = (s.h, s.w); s.C = np.ones((*sh, 3), np.float32)*col; s.H = np.zeros(sh, np.float32); s.M = np.zeros(sh, np.float32); s.Q = np.full(sh, rough, np.float32); s.S = np.zeros(sh, np.float32); s.wear = np.ones(sh, np.float32); s.seed = seed; s.r = np.random.default_rng(seed)
        s.V, s.U = np.mgrid[0:s.h, 0:s.w].astype(np.float32); s.U = (s.U+.5)/d+u0; s.V = (s.V+.5)/d+v0
    def win(s, a, b, c, e, pad=.05):
        i = lambda q, o, n: int(min(n, max(0, round((q-o)*s.d)))); return slice(i(c-pad, s.v0, s.h), i(e+pad, s.v0, s.h)), slice(i(a-pad, s.u0, s.w), i(b+pad, s.u0, s.w))
    def put(s, W, m, col=None, a=1., dh=0., metal=None, rough=None, mul=None):
        m = m*a
        if col is not None: s.C[W] += (np.asarray(col, np.float32)-s.C[W])*m[..., None]
        if mul is not None: s.C[W] *= (1+(mul-1)*m)[..., None]
        if dh is not None and not (np.isscalar(dh) and dh == 0): s.H[W] += dh*(m/a if a else m)
        if metal is not None: s.M[W] += (metal-s.M[W])*m
        if rough is not None: s.Q[W] += (rough-s.Q[W])*m
    def rect(s, x0_, b, c, e, r=0., soft=None, **k):
        """x0_ plate with round corners. k: see put"""
        W = s.win(x0_, b, c, e); x, y = s.U[W], s.V[W]; q = np.hypot(np.maximum(abs(x-(x0_+b)/2)-(b-x0_)/2+r, 0), np.maximum(abs(y-(c+e)/2)-(e-c)/2+r, 0))-r; soft = soft or .5/s.d
        q = np.where(r == 0, np.maximum(abs(x-(x0_+b)/2)-(b-x0_)/2, abs(y-(c+e)/2)-(e-c)/2), q); s.put(W, np.clip(.5-q/soft/2, 0, 1).astype(np.float32), **k)
    def frame(s, x0_, b, c, e, t, r=0., **k):
        W = s.win(x0_, b, c, e); x, y = s.U[W], s.V[W]; f = lambda g: np.hypot(np.maximum(abs(x-(x0_+b)/2)-(b-x0_)/2+g+max(r-g, 0), 0), np.maximum(abs(y-(c+e)/2)-(e-c)/2+g+max(r-g, 0), 0))-max(r-g, 0); w = .5/s.d; box = lambda g: np.maximum(abs(x-(x0_+b)/2)-(b-x0_)/2+g, abs(y-(c+e)/2)-(e-c)/2+g)
        q0, q1 = (f(0), f(t)) if r else (box(0), box(t)); s.put(W, (np.clip(.5-q0/w/2, 0, 1)*np.clip(.5+q1/w/2, 0, 1)).astype(np.float32), **k)
    def disc(s, u, v, r, r2=None, soft=None, **k):
        W = s.win(u-r, u+r, v-r, v+r); q = np.hypot(s.U[W]-u, s.V[W]-v); w = soft or .6/s.d; m = np.clip(.5-(q-r)/w/2, 0, 1)
        if r2: m = m*np.clip(.5+(q-r2)/w/2, 0, 1)
        s.put(W, m.astype(np.float32), **k)
    def line(s, x0_, c, b, e, t, soft=None, taper=0., **k):
        pad = t+.03; W = s.win(min(x0_, b), max(x0_, b), min(c, e), max(c, e), pad); x, y = s.U[W]-x0_, s.V[W]-c; L = math.hypot(b-x0_, e-c) or 1e-6; dx, dy = (b-x0_)/L, (e-c)/L; f = np.clip((x*dx+y*dy)/L, 0, 1); q = np.hypot(x-dx*L*f, y-dy*L*f); w = soft or .5/s.d
        s.put(W, (np.clip(.5-(q-t/2*(1-taper*f))/w/2, 0, 1)*(1-taper*f)).astype(np.float32), **k)
    def rivets(s, a, c, b, e, p=.095, r=.0105, col=None, miss=.03):
        L = math.hypot(b-a, e-c); n = max(1, int(round(L/p)))
        for i in range(n+1):
            if s.r.random() < miss: s.disc(a+(b-a)*i/n, c+(e-c)*i/n, r, col=SOOT, a=.8, dh=-1.); continue
            u, v = a+(b-a)*i/n, c+(e-c)*i/n; s.disc(u, v, r*1.7, soft=r*.8, mul=.66); s.disc(u, v, r, dh=1.6, mul=1.34 if col is None else 1., col=col, a=1.)
    def seam(s, a, c, b, e, rows=1, gap=.045, p=.095, t=.012):
        """a joint between two skins: a dark line, and its rivets beside it"""
        s.line(a, c, b, e, .05, soft=.02, mul=.84); s.line(a, c, b, e, t, col=c3(.05, .052, .058), a=.85, dh=-2.); L = math.hypot(b-a, e-c) or 1; nx, ny = -(e-c)/L, (b-a)/L
        for k in range(rows): [s.rivets(a+nx*g, c+ny*g, b+nx*g, e+ny*g, p) for g in ((gap*(k+1)), -(gap*(k+1)))]
    def hatch(s, a, b, c, e, r=.06, n=None, tint=1., border=None, latch=0):
        """a service door: lip, gap, quarter-turn fasteners, hinge, latches"""
        s.rect(a-.03, b+.03, c-.03, e+.03, r+.03, mul=.88, dh=.8); s.rect(a, b, c, e, r, mul=tint, dh=.8); s.frame(a, b, c, e, .014, r, col=c3(.045, .047, .052), a=.9, dh=-3.)
        if border is not None: s.frame(a+.03, b-.03, c+.03, e-.03, .035, max(r-.03, 0), col=border, a=.75, rough=.7)
        L, K = b-a, e-c; nu, nv = max(1, round(L/.22)), max(1, round(K/.22)); q = .032
        for i in range(nu+1): [s.fast(a+q+(L-2*q)*i/nu, v) for v in (c+q, e-q)]
        for i in range(1, nv): [s.fast(u, c+q+(K-2*q)*i/nv) for u in (a+q, b-q)]
        for i in range(latch): v = c+K*(i+1)/(latch+1); s.rect(b-.16, b-.05, v-.022, v+.022, .008, col=BARE*.6, dh=1.5, metal=.5); s.rect(b-.13, b-.08, v-.01, v+.01, .004, col=SOOT, a=.8, dh=-2)
    def fast(s, u, v): s.disc(u, v, .017, mul=.6); s.disc(u, v, .012, col=BARE*.72, dh=1., metal=.5); s.line(u-.007, v-.004, u+.007, v+.004, .005, col=SOOT, a=.9)
    def streak(s, u, v, L, up, w=.05, col=DIRT, a=.6, side=0.):
        """a leak: from a point, down (up = -1 when down is a smaller v), dragged a little by the wind"""
        W = s.win(min(u, u+side)-w*1.5, max(u, u+side)+w*1.5, min(v, v+L*up), max(v, v+L*up)); f = np.clip((s.V[W]-v)*up/L, 0, 1); inn = ((s.V[W]-v)*up >= 0)*((s.V[W]-v)*up <= L); g = noise(*s.U[W].shape, 9*SS, int(s.r.integers(1e6)), 2) if s.U[W].size else 0; x = s.U[W]-u-side*f+.012*g
        s.put(W, (np.exp(-(x/(w*(.35+.5*f)))**2)*inn*(1-f)**.8*(.8+.3*g)).clip(0, 1).astype(np.float32), col=col, a=a, dh=0)
YEL, UNIT, BLK, PALE = c3(.64, .485, .14), c3(.64, .485, .14), c3(.075, .075, .08), c3(.80, .72, .42); DIM = .9          # ART-HULL-MARKS-2: all marks are yellow. YEL = the warning bars with BLK between them, UNIT = plain bands, arrows and rims. PALE = the same paint inside, paler and cooler, because firelight takes the blue out of everything
def coat(s, a, b, p, q, col, k=1., f=None, hole=None, al=.90):
    """old paint on a rectangle: chipped to the steel's own paint, thin in places. Colour only: relief, metal and smoothness stay as they are. hole = the inner rectangle left free, f(u, v) = a shape"""
    if not hasattr(s, "chips"): n = .62+.30*tile(P46, s.h, s.w, 1.1, (s.seed*61 % 900, 210))+.34*noise(s.h, s.w, 70*SS, s.seed+801, 5)+.20*noise(s.h, s.w, 7*SS, s.seed+802, 2); s.chips = SM(n, .30, .52)*(.84+.16*np.clip(n, 0, 1)); s.fade = 1+.10*noise(s.h, s.w, 50*SS, s.seed+803, 4)
    W = s.win(a, b, p, q, .02); u, v = s.U[W], s.V[W]; m = ((u >= a)*(u < b)*(v >= p)*(v < q)).astype(np.float32)
    if hole: m *= 1-((u >= hole[0])*(u < hole[1])*(v >= hole[2])*(v < hole[3]))
    for x in getattr(s, "off", ()): m *= 1-((u >= x[0])*(u < x[1])*(v >= x[2])*(v < x[3])) if f is not None or not hole else 1
    if f is not None: m = m*f(u, v)
    if k == DIM and col is not BLK: col = PALE
    m = m*s.chips[W]*al; tone_ = col*k*s.fade[W][..., None]; s.C[W] += (tone_-s.C[W])*m[..., None]
    if not hasattr(s, "mk"): s.mk = np.zeros((s.h, s.w), np.float32); s.mc = np.zeros((s.h, s.w, 3), np.float32); s.inn = k == DIM
    s.mc[W] += (tone_-s.mc[W])*(m > .02)[..., None]; s.mk[W] = np.maximum(s.mk[W], m)
def show(s):
    """last of all: the marks come back through part of the frost and soot, and the steel right beside them is dark. Not where metal was scraped bare or burnt: s.cut"""
    if not hasattr(s, "mk"): return
    ok = 1-np.clip(getattr(s, "cut", 0.), 0, 1); w = (3.2 if s.inn else 6.5)*SS; h = np.clip(G(s.mk, w)*(2.6 if s.inn else 2.3), 0, 1)*(1-np.clip(s.mk*1.3, 0, 1))*ok
    s.C += (c3(.115, .125, .135)-s.C)*(h*(.62 if s.inn else .42))[..., None]; s.C += (s.mc*(.93+.10*tile(P46, s.h, s.w, 1.3, (77, s.seed*13 % 700)))[..., None]-s.C)*(s.mk*ok*(.62 if s.inn else .34))[..., None]
def bars(s, a, b, p, q, k=1., per=.28, hole=None, lean=1):
    """slanted yellow and black bars: take care here"""
    g = lambda u, v: ((((u+lean*v)/per) % 1) < .5).astype(np.float32); coat(s, a, b, p, q, YEL, k, g, hole); coat(s, a, b, p, q, BLK, 1., lambda u, v: 1-g(u, v), hole, .80)
def rim(s, a, b, p, q, w=.08, kind="Y", k=1., per=.20):
    """round a hatch: Y barred, R plain. Never both on one"""
    h = (a+w, b-w, p+w, q-w); bars(s, a, b, p, q, k, per, h) if kind == "Y" else coat(s, a, b, p, q, UNIT, k, None, h) if kind == "R" else None
def arrows(s, u, v, n=3, way=-1, z=.40, k=1., gap=.43, t=.11):
    """stencilled arrows, cut from a plate"""
    for i in range(n): x = u+i*gap; coat(s, x-z, x+z, v-z, v+z, UNIT, k, lambda a, b: ((abs((a-x)*-way-(abs(b-v)*.62-z*.3)) < t)*(abs(b-v) > .018)).astype(np.float32))
def tile(q, h, w, k=1., o=(0, 0), rot=False):
    """a photo laid over an area; one repeat = 1024/k pixels"""
    q = q.T if rot else q; y, x = np.mgrid[0:h, 0:w]; return map_coordinates(q, [(y*k+o[0]) % 1023, (x*k+o[1]) % 1023], order=1).astype(np.float32)
def finish(s, up=0., grunge=1., chip=1., dirt=1., vert=True, tone=1.):
    """what years do to it: cavities hold dirt, edges lose paint, light falls from above. up = which way is up in the picture for each place (-1 = towards smaller v)"""
    H = s.H; b1, b2 = G(H, 2.2*SS/2), G(H, 7*SS/2); n1 = tile(P38, s.h, s.w, 1., (s.seed*97, 31)); n2 = tile(P46, s.h, s.w, .7, (11, s.seed*53)); n3 = noise(s.h, s.w, 90*SS, s.seed+3, 5); n4 = tile(P63, s.h, s.w, 1.3, (s.seed*41, 77))
    s.C *= (1+grunge*(.075*n1+.06*n2+.10*n3+.05*n4)).clip(.45, 1.6)[..., None]; s.C += (grunge*.012*n3)[..., None]*c3(1.2, .1, -1.)                    # value and a little hue
    cav = np.clip((b2-H)*.16, 0, 1); s.C *= (1-.60*cav*dirt)[..., None]; low = np.clip(.45*n3+.35*n2-.15, 0, 1)*dirt; s.C += (DIRT*1.25-s.C)*(low*.42)[..., None]
    ed = np.clip((H-b1)*.7-.12, 0, 1)*s.wear; m = np.clip((ed*2.2+.30*n1+.42*n3-1.05)*3, 0, 1)*chip; s.C += (BARE*.92-s.C)*(m*.8)[..., None]; s.M += (.75-s.M)*m; s.Q += (.42-s.Q)*m
    sc = np.clip(n1*.6+noise(s.h, s.w, 26*SS, s.seed+9, 3)*1.4-1.75, 0, 1)*chip*s.wear; pr = np.clip(sc*3, 0, 1); ba = np.clip(sc*3-.7, 0, 1); s.C += (PRIMER*.8-s.C)*(pr*.7)[..., None]; s.C += (BARE*.8-s.C)*(ba*.8)[..., None]; s.M += (.7-s.M)*ba; s.H -= pr*.25
    gy = np.gradient(G(H, .7*SS), axis=0)*up; gx = np.gradient(G(H, .7*SS), axis=1); s.C *= (1+np.clip(gy*.55+gx*.10, -.42, .5))[..., None]*tone; s.Q = np.clip(s.Q+.05*n1+.05*n3, .28, .97)
def soot_at(P, h_noise, k=1.):
    f = np.zeros(P.shape[:2], np.float32)
    for a, r, q in J["soot"]: d = np.linalg.norm(P-np.array(a, np.float32), axis=2); f = np.maximum(f, q*np.clip(1.25-d/r+.38*h_noise, 0, 1))
    return np.clip(f*k, 0, .95)
def sect(x):
    t = J["table"]; X = [q[0] for q in t]; return [np.interp(x, X, [q[i] for q in t]) for i in (1, 2, 3)]
def points(U, V, d=0.):
    """every place of the picture as a point of the aircraft, and which way its face looks"""
    c = np.interp(V, PER, COL); w, h, z = sect(U); z = z+J["BOT"]; k = np.minimum(1.17, np.minimum(w*.3, h*.3)); w, h, z, k = w-2*d, h-2*d, z+d, k-.586*d; O = [(-w/2+k, 0*h), (w/2-k, 0*h), (w/2, k), (w/2, h-k), (w/2-k, h), (-w/2+k, h), (-w/2, h-k), (-w/2, k)]; P = np.zeros((*U.shape, 3), np.float32); NZ = np.zeros(U.shape, np.float32); NY = NZ.copy(); P[..., 0] = U
    for i in range(8):
        m = (c >= i) & (c <= i+1); f = c-i; a, b = O[i], O[(i+1) % 8]; P[..., 1] = np.where(m, a[0]+(b[0]-a[0])*f, P[..., 1]); P[..., 2] = np.where(m, z+a[1]+(b[1]-a[1])*f, P[..., 2]); q = (0, 45, 90, 135, 180, 225, 270, 315)[i]; NZ[m] = -math.cos(math.radians(q)); NY[m] = math.sin(math.radians(q))
    return P, NZ, NY
def torn(s):
    """metres from the torn outline, inside the steel"""
    from PIL import ImageDraw; im = Image.new("L", (s.w, s.h)); d = ImageDraw.Draw(im); [d.polygon([((u-s.u0)*s.d, (v-s.v0)*s.d) for u, v in c], fill=255, outline=255) for c in J["cells"]]; a = np.array(im) > 0; e = int((PER[-1]-s.v0)*s.d)-2; a[e:] = a[e] if e < s.h else a[-1]; p = np.pad(a, 1, mode="edge"); return EDT(p)[1:-1, 1:-1].astype(np.float32)/s.d, a
c = lambda q: float(np.interp(q, COL, PER))
# what belongs to which hull. FR = its frames: outside rivets and inside ribs both sit on them. BIG = the main joints. Places are (x, metres round)
KN = dict(FR=[1.3, 1.85, 2.4, 2.9, 3.38, 3.9, 4.4, 4.9, 5.45, 6.0, 6.63, 7.2, 7.8, 8.35, 8.98, 9.5, 10.05, 10.6, 11.2, 11.75, 12.3, 12.85], BIG=[0, 1.3, 3.38, 4.9, 6.63, 8.98, 11.2, 13.9], pale=(5.55, 6.15), walk=(7.0, 13.9), rib0=1.4, ends=(1.35, 13.9), thin=(6.6, 11.2), wind=1, slide=0,
          doors=((3.55, 4.35, 5.4, 5.95, 2), (5.0, 5.42, 6.5, 6.95, 1), (3.6, 4.6, 16.2, 16.75, 2), (4.98, 5.45, 17.0, 17.4, 1), (2.45, 3.1, 6.3, 6.75, 1), (2.5, 3.15, 16.4, 16.85, 1), (12.0, 12.7, 5.9, 6.5, 1), (8.4, 8.8, 5.4, 5.75, 0), (5.1, 6.3, 1., 2.3, 2), (8.5, 8.85, 17.0, 17.35, 1), (4.2, 4.75, 12.2, 12.8, 1)), roof=((9.5, 10.7, 12.0, 13.0),),
          caps=((4.62, 6.6), (4.62, 6.95), (6.95, 6.0), (6.4, 16.3), (8.6, 16.45), (3.2, 15.6), (11.55, 6.8), (2.2, 5.7), (8.62, 7.9)), ports=((4.0, 7.4), (4.0, 15.7)), lamps=((7.3, 8.02), (7.3, 15.0), (10.9, 8.0)), leaks=((4.3, 5.95), (8.6, 5.4), (11.4, 5.3), (8.2, 17.6), (4.5, 16.75), (5.3, 17.4)), oil=((5.2, 2.0, 3.0), (7.0, 1.2, 3.5), (8.9, 3.6, 2.5), (6.9, 5.15, 2.4), (7.6, 17.7, 3.)),
          buck=((8.7, 16.6, .45, .9, .8, 2.6), (12.3, 6.6, .5, .9, -.8, 2.6), (5.6, 5.2, .8, .4, .9, 2.2), (12.2, 10.5, .5, .8, .6, 2.)), rub=lambda s, P, NY: np.clip(1.15-.03*s.U, 0, 1), burn=lambda s: SM(s.U, 6.6, 8.2),
          boxes=((7.2, 2.0, 1), (9.5, 1.9, 1), (7.8, 2.0, -1), (5.45, 1.95, 1), (5.45, 1.95, -1)), hold=(6.8, 13), open=lambda x: SM(x, 8.0, 13.5), fx=[3.4, 6.7, 9.2, 11.6], fs=(3.4, 6.75, 9.2, 11.6), rings=(7.5, 13), line0=6.9, foil=((8.3, -1.6, .45), (9.6, 1.7, .35), (4.4, .6, .4), (11.7, .3, .5)), drift=lambda u, v: SM(u, 10.2, 13.0)*.75+SM(-v, .9, 2.45)*SM(u, 8.8, 9.6)*.85+SM(abs(v), 1.9, 2.5)*.35, beams=(), nets=(), door=(-.62, 1.10))
KM = dict(KN, FR=[.6, 1.1, 1.6, 2.1, 2.6, 3.0, 3.4, 3.9, 4.4, 4.9, 5.4, 5.87, 6.35, 6.9, 7.35, 7.8, 8.25, 8.7, 9.1, 9.6, 10.1, 10.6, 11.1, 11.6, 12.05, 12.5, 12.95, 13.4, 13.9, 14.4, 14.9, 15.4, 15.9, 16.4, 16.9, 17.4, 17.95, 18.5, 19.0, 19.4], BIG=[.05, 1.1, 3.4, 6.35, 9.1, 12.05, 15.4, 19.0, 19.55], pale=(16.12, 16.88), walk=(1.5, 5.6), rib0=.1, ends=(.1, 19.5), thin=(0., 17.9), wind=-1, slide=1,
          doors=((2.2, 2.9, 5.5, 6.05, 1), (4.6, 5.3, 5.3, 6.0, 2), (15.0, 15.35, 5.6, 6.0, 1), (17.3, 18.2, 5.3, 6.0, 2), (12.2, 12.9, 8.35, 9.0, 1), (5.45, 6.2, 8.5, 9.4, 2), (2.0, 2.8, 16.6, 17.2, 1), (6.6, 7.2, 14.3, 15.0, 1), (10.2, 10.9, 14.3, 15.0, 1), (5.5, 6.2, 13.6, 14.5, 2), (12.2, 13.0, 13.8, 14.5, 2), (16.95, 17.35, 16.9, 17.3, 1), (15.55, 16.0, 14.9, 15.5, 1)), roof=((3.9, 5.1, 10.9, 12.1), (13.2, 14.4, 12.2, 13.2)),
          caps=((5.9, 8.0), (5.9, 8.35), (12.5, 7.95), (12.5, 8.3), (6.0, 15.2), (12.6, 15.1), (3.7, 6.7), (15.1, 6.8), (14.9, 16.3), (18.6, 5.9), (3.0, 16.4)), ports=(), lamps=((3.0, 8.0), (15.0, 8.0), (3.0, 15.0), (15.0, 14.6)), leaks=((6.4, 14.1), (7.6, 14.1), (9.0, 14.1), (10.4, 14.1), (11.6, 14.1), (12.0, 8.9), (12.6, 8.9), (6.0, 8.9)), oil=((12.1, 5.0, 3.), (15.4, 4.4, 2.5), (3.4, 4.2, 2.4)),
          buck=((5.9, 6.6, .5, 1.2, .8, 3.), (12.6, 7.2, .5, 1.1, -.8, 3.), (9., 14.2, 1.6, .5, 1.2, 2.6), (2., 16., .5, 1., .7, 2.6), (17.8, 16.4, .6, 1., -.6, 2.6)), rub=lambda s, P, NY: np.where(P[..., 1] < 0, 1., .45), burn=lambda s: np.ones_like(s.U),
          boxes=((3.9, 2.0, -1), (12.95, 2.0, 1), (14.9, 1.95, -1), (17.4, 2.0, 1), (9.6, 2.0, -1)), hold=(1.2, 18.5), open=lambda x: np.maximum(SM(-x, -5.5, -.5), .5*SM(-abs(x-9.2), -3.6, -2.)), fx=[3.4, 6.35, 9.1, 12.05, 15.4], fs=(3.4, 6.35, 9.1, 12.05, 15.4), rings=(1.7, 18.4), line0=.5, foil=((4.2, -1.6, .45), (13.1, 1.5, .5), (17.1, .3, .35), (7.6, -.5, .55)), drift=lambda u, v: SM(-u, -4.2, -1.0)*.85+SM(v, .5, 2.45)*SM(-abs(u-9.), -3.2, -2.2)*.95+SM(abs(v), 1.9, 2.5)*.35, beams=(7.35, 10.1), nets=((4.9, 6.35, -1), (12.5, 13.9, -1), (16.4, 17.95, 1)), door=(-.35, 1.37))
KT = dict(KN, FR=[.2, .7, 1.2, 1.65, 2.1, 2.6, 3.1, 3.56, 4.05, 4.55, 5.0, 5.45, 5.9, 6.5, 7.1, 7.65, 8.2, 8.75, 9.3, 9.9, 10.4, 11.0, 11.6, 12.2, 12.8, 13.4, 14.0], BIG=[0, 1.65, 3.8, 6.5, 9.9, 12.2, 14.35], pale=(12.3, 12.8), walk=(6.6, 7.8), rib0=.1, ends=(.1, 10.4), thin=(0., 8.8), wind=1, slide=0,
          doors=((5.6, 6.3, 5.5, 6.1, 1), (4.0, 4.6, 5.3, 5.9, 1), (8.95, 9.6, 6.0, 6.7, 2), (10.6, 11.6, 5.3, 5.8, 2), (12.0, 13.4, 1.0, 2.3, 3), (4.1, 4.6, 17.0, 17.5, 1), (8.3, 9.2, 16.6, 17.3, 2), (10.7, 11.5, 17.2, 17.8, 1), (7.0, 7.6, 9.0, 9.5, 1), (12.9, 13.7, 5.6, 6.0, 1), (12.9, 13.7, 17.1, 17.5, 1)), roof=(),
          caps=((5.8, 7.9), (9.4, 5.6), (11.2, 6.3), (6.8, 15.2), (9.5, 16.0), (12.0, 17.0)), ports=(), lamps=((6.0, 8.0), (13.9, 8.4), (13.9, 14.4)), leaks=((10.3, 7.4), (11.5, 7.4), (13., 7.4), (10.3, 15.6), (11.8, 15.6), (8.0, 10.9), (9.4, 10.9), (8.5, 12.3), (11., 12.3)), oil=((8.0, 2.0, 3.5), (10.4, 1.2, 3.), (5., 1.8, 3.)),
          buck=((6.8, 6.4, .5, 1.1, .8, 2.8), (9.6, 16.4, .5, .9, -.8, 2.6), (6.2, 13.4, .5, .9, .5, 2.4), (11.8, 1.6, .9, .6, 1., 2.6)), rub=lambda s, P, NY: SM(s.U, 1., 7.), burn=lambda s: SM(-s.U, -8.6, -6.),
          boxes=((5.45, 2.0, -1), (7.6, 1.9, 1), (3.1, 1.9, 1)), hold=(.8, 8.8), open=lambda x: SM(-x, -7., -1.5), fx=[1.65, 3.8, 6.5, 9.0], fs=(1.65, 3.8, 6.5, 9.0), rings=(1.4, 8.8), line0=.4, foil=((2.4, 1.4, .4), (6.0, -1.1, .45)), drift=lambda u, v: SM(-u, -6., -1.8)*.95+SM(-v, .8, 2.4)*SM(-abs(u-2.7), -1.8, -.9)*.8+SM(abs(v), 1.9, 2.5)*.35, beams=(7.65, 9.4), nets=((2.1, 3.56, 1),), door=None)
KS = dict(KN, reach=.62, FR=[.2, .75, 1.3, 1.85, 2.4, 2.95, 3.4, 3.9, 4.3], BIG=[-.05, .75, 3.4, 4.45], pale=(2.05, 2.55), walk=(9., 9.1), rib0=.0, ends=(-.02, 4.4), thin=(0., 1.6), wind=1, slide=1, doors=((1.4, 2.0, 5.5, 6.0, 1), (1.5, 2.1, 17.0, 17.5, 1), (2.7, 3.2, 14.5, 15.0, 1)), roof=(), caps=((.45, 15.3), (3.0, 16.6)), ports=(), lamps=((.35, 14.6),), leaks=((1.4, 15.7), (2.7, 15.7), (2.0, 17.5)), oil=((.6, 2.0, 2.5),), buck=((.8, 16.4, .4, .8, .8, 2.6), (3.2, 14.6, .5, .8, -.7, 2.6)), rub=lambda s, P, NY: np.where(P[..., 1] < 0, 1., .5), burn=lambda s: np.ones_like(s.U),
          boxes=((2.55, 2.0, -1),), hold=(.2, 3.8), open=lambda x: .75+0*x, fx=[2.1], fs=(.75, 2.1, 3.4), rings=(.8, 4), line0=.1, foil=((1.4, -1.2, .4), (3., .8, .35)), drift=lambda u, v: .45+SM(abs(v), 1.0, 2.4)*.5, beams=(), nets=(), door=None)
KK = dict(nose=KN, mid=KM, tail=KT, small=KS).get(WHO, KN); FR = KK["FR"]
MK = dict(nose=dict(hat="RYY-YRYY--R", band="Y", arrows=((3.62, 15.25, -1), (3.62, 7.55, -1)), ring=(.88, 1.18)), mid=dict(hat="YRYYRYY-RYYRY", band="Y", arrows=((2.2, 7.3, -1), (10.0, 15.76, -1)), ring=None), tail=dict(hat="RYY-YRYYR--", band="R", arrows=((4.20, 16.55, -1),), ring=None), small=dict(hat="Y-Y", band="R", arrows=(), ring=None)).get(WHO)
def marks_out(s):
    """what people painted on the hull so that others take care, and what a unit painted to know its own"""
    P_ = [(p["x0"], p["x1"], p["p0"], p["p1"], p["tint"]) for p in J["pads"] if not p["inside"]]; HA = [(a, b, q, e) for a, b, q, e, l in KK["doors"]]; s.off = [(a-.03, b+.03, q-.03, e+.03) for a, b, q, e in [x[:4] for x in P_]+HA+list(KK["roof"])]; pa, pb = KK["pale"]
    bars(s, pa, pb, 4.6, 18.4, 1., .50) if MK["band"] == "Y" else (coat(s, pa+.12, pb-.06, 4.6, 18.4, UNIT))
    if MK["ring"]: coat(s, *MK["ring"], 4.2, 18.8, UNIT)                                            # the nose ring
    for u, v, w in MK["arrows"]: arrows(s, u, v, 3, w)
    wa, wb = KK["walk"]; WHO != "small" and [bars(s, x, x+.22, c(4)+.55, c(4)+1.0, 1., .24) for x in (wa, wb-.22)]          # the ends of the walkway
    if WHO == "mid": [bars(s, 6.0, 11.9, v-.08, v+.08, 1., .32) for v in (c(4)+.44, c(5)-.44)]          # beside the wing's root: do not step past
    s.off = []
    for (a, b, q, e, l), k in zip(KK["doors"], MK["hat"]): rim(s, a-.05, b+.05, q-.05, e+.05, .10, k, per=.24)
    for a, b, q, e in KK["roof"]: rim(s, a-.05, b+.05, q-.05, e+.05, .165, "Y", per=.30)
    ways = [x for x in P_ if .3 < x[4][1] < .5 and min(x[1]-x[0], x[3]-x[2]) < .3]
    for a, b, q, e, k in P_:
        if .3 < k[1] < .5 and min(b-a, e-q) > .3: rim(s, a+.02, b-.02, q+.02, e-.02, .18, "Y", per=.34)          # the big side doors
    for a, b, q, e, k in ways: bars(s, a, b, q, e, 1., .30)                                       # the frame of the way in
def marks_in(s, lane, cuts, ribs):
    for i, (a, b) in enumerate(zip(cuts, cuts[1:])):
        for j, (v0, v1, sd) in enumerate(lane(1.30, 1.47)):
            if (i+j) % 3 != 1: bars(s, a+.05, b-.05, v0, v1, DIM, .32, None, sd)                  # the top of the hard lining, some sheets only
        for j, (v0, v1, sd) in enumerate(lane(.73, .73)):
            if (i+j) % 3 == 1 and b-a > 1.1: arrows(s, (a+b)/2-.27, v0, 3, -1 if WHO == "tail" else 1, .24, DIM, .27, .055)          # this way out
    for i, b in enumerate(x for x in J["bands"] if x["inside"]):
        for v0, v1, sd in lane(1.66, 3.05): coat(s, b["x"]-.08, b["x"]+.08, v0, v1, UNIT, DIM) if i % 3 == 0 else None          # every third main frame
    B, E = c(1.77), c(7.23)
    for x, h, sd in KK["boxes"]: v = B+h if sd > 0 else E-h; rim(s, x+.10, x+.44, v-.17, v+.17, .055, "Y", DIM, .13)
    for p in J["pads"]:
        if p["inside"] and p["tint"][0] > .1: pass
def marks_floor(s):
    """the floor before each side door, and across it where the hold begins"""
    for p in J["pads"]:
        if p["inside"] or not .3 < p["tint"][1] < .5 or p["x1"]-p["x0"] < .3 or p["p0"] > 15 and p["p1"]-p["p0"] < .3 and WHO != "tail": continue
        y = (2.12, 2.44) if p["p0"] < 9 else (-2.44, -2.12); bars(s, p["x0"], p["x1"], *y, DIM, .34)
    x = {"nose": 3.52, "mid": 18.3, "tail": 8.3, "small": 3.55}[WHO]; bars(s, x, x+.24, -1.9 if WHO != "small" else -2.4, 1.9, DIM, .34)
class Turned:
    """the same picture seen on its side, so that a scrape can run along v. Same memory: painting here paints there"""
    def __init__(s, o): s.h, s.w = o.w, o.h; s.U, s.V, s.H, s.M, s.Q = o.V.T, o.U.T, o.H.T, o.M.T, o.Q.T; s.C = o.C.transpose(1, 0, 2); s.o = o
    def win(s, u0, u1, v0, v1): a, b = s.o.win(v0, v1, u0, u1)[:2]; return b, a
def scrape(s, sw, seed):
    """metal dragged over ice and rock, always along the hull (u): scuffed paint, ragged bare patches, single gouges that start, fade and break, dents with dirt and packed snow. sw = where (0..1) -> the bare mask"""
    g = np.random.default_rng(seed); n2, n3 = noise(s.h, s.w, 46*SS, seed+1, 5), noise(s.h, s.w, 9*SS, seed+2, 3); on = np.clip(sw*4, 0, 1)
    def w(a, b): q = G(g.normal(size=(s.h, s.w)).astype(np.float32), (a*SS, b*SS)); return q/q.std()
    big, mid, fine = w(12, 40), w(3., 12), w(.55, 9); chip = tile(P46, s.h, s.w, 1.2, (seed*7 % 900, 31)); p = .46*big+.30*mid+.42*n2+.24*n3+.30*chip+.10*fine
    scuff = SM(sw*1.25+.26*p, .22, .85)*on; m = np.clip((sw*1.30+.46*p-.92)*8, 0, 1)*on
    s.C += (c3(.215, .225, .235)*(1+.10*mid+.07*fine)[..., None]-s.C)*(scuff*.70)[..., None]; s.Q += (.80-s.Q)*scuff*.7
    s.C += (PRIMER*.6-s.C)*(np.clip((sw*1.30+.46*p-.80)*8, 0, 1)*on*(1-m)*.75)[..., None]; s.C += (c3(.54, .56, .578)*(.97+.05*np.clip(mid, -2, 1.4)+.13*np.clip(fine, -2, 1.5)+.09*n2+.07*n3+.05*chip)[..., None]-s.C)*(m*.86)[..., None]; s.M += (.6-s.M)*m; s.Q += (.44-s.Q)*m; s.H -= m*.9
    cut, lip = np.zeros_like(s.H), np.zeros_like(s.H); q = np.clip(sw, 0, 1).ravel().astype(np.float64); area = q.sum()/(64*SS)**2; pick = lambda n: np.unravel_index(g.choice(q.size, n, p=q/q.sum()), s.H.shape)
    for y, x in zip(*pick(int(area*11)+4)):                                # single gouges: one hard point each
        u, v, L, wd, sl, cv = s.U[y, x], s.V[y, x], .18+g.exponential(.55), g.uniform(.005, .017), g.normal()*.035, g.normal()*.02; L = min(L, 2.6); G_ = s.win(u-.02, u+L+.02, v-.22, v+.22); e = (s.U[G_]-u)/L
        if e.size == 0: continue
        body = np.clip(e*9, 0, 1)*np.clip((1-e)*2.2, 0, 1)*(e >= 0)*np.clip(1.15+.55*n3[G_]+.3*n2[G_], 0, 1); c = s.V[G_]-v-sl*L*e-cv*e*e*L; k = g.uniform(.5, 1.); cut[G_] = np.maximum(cut[G_], body*k*np.exp(-(c/wd)**2)); lip[G_] = np.maximum(lip[G_], body*k*np.exp(-((c-wd*1.7)/(wd*.8))**2))
    pit = np.zeros_like(s.H)
    for y, x in zip(*pick(int(area*.9)+2)):                                # dents, longer than high
        a, b = g.uniform(.10, .34), g.uniform(.05, .13); u, v = s.U[y, x], s.V[y, x]; G_ = s.win(u-a*2.2, u+a*2.2, v-b*2.2, v+b*2.2)
        if s.U[G_].size: pit[G_] = np.maximum(pit[G_], np.exp(-((s.U[G_]-u)/a)**2-((s.V[G_]-v)/b)**2)*g.uniform(.5, 1.))
    s.C += (c3(.56, .58, .60)-s.C)*(lip*.62)[..., None]; s.C += (DIRT*.55-s.C)*(cut*.80)[..., None]; s.M += (.5-s.M)*lip*.8; s.H += lip*1.5-cut*4.-pit*9.
    dirt = np.clip(pit*1.1+.35*n2+.25*n3-.45, 0, 1); s.C += (DIRT*.7-s.C)*(dirt*.7)[..., None]; s.M *= 1-dirt*.8; snow = np.clip((pit*.9+.30*mid+.30*n3+.25*n2-.92)*2.2, 0, 1)*on; s.C += (FROST-s.C)*(snow*.8)[..., None]; s.M *= 1-snow; s.Q += (.92-s.Q)*snow
    return m
def hurt(s, P, NZ, NY, d):
    """what must read from 20 m: a wide band rubbed bare on the side it slid on, and the skin burnt from the torn edges inwards. -> the two masks, so that frost keeps off them"""
    g_ = np.random.default_rng(s.seed+900); z = P[..., 2]; b1, b2 = noise(s.h, s.w, 150*SS, s.seed+901, 5), noise(s.h, s.w, 30*SS, s.seed+902, 5)
    m = scrape(s, SM(-z+.36*b1, *((-2.0, -.95) if KK["slide"] else (-1.6, -.65)))*np.sqrt(KK["rub"](s, P, NY)), s.seed+910)
    ro = (.35+1.75*np.clip(.5+.55*noise(s.h, s.w, 130*SS, s.seed+903, 3), 0, 1.3))*KK.get("reach", 1.); q = (1-d/ro+.20*b2+.16*b1)*KK["burn"](s); f = SM(q, .22, .62); brown = SM(q, .02, .22)*(1-f); pale = SM(q, -.10, .03)*(1-SM(q, .03, .15))*np.clip(.55+.6*b2, 0, 1)*KK["burn"](s)
    s.C += (c3(.52, .50, .46)-s.C)*(pale*.8)[..., None]; s.C += (c3(.215, .135, .085)-s.C)*(brown*.88)[..., None]; s.C += (c3(.030, .029, .030)-s.C)*(f*.95)[..., None]; fl = np.clip(tile(P46, s.h, s.w, 1.3, (77, 8))*.8+b2*.5-1.05, 0, 1)*np.clip(f+brown, 0, 1); s.C += (BARE*.75-s.C)*(fl*.8)[..., None]; s.M *= 1-np.clip(f+brown, 0, 1); s.Q += (.94-s.Q)*np.clip(f+brown, 0, 1); e = np.clip(1.3-d/.07+.5*b2, 0, 1)*KK["burn"](s); s.C += (BARE*1.05-s.C)*(e*.75)[..., None]; s.M += (.6-s.M)*e
    return m, np.clip(f+.8*brown, 0, 1)
def outside():
    w_, h_ = A["out"][2:][::-1 if "out" in J["rot"] else 1]; s = R(w_/64, h_/64, PAINT, 1, .62, J["ox"], J["ov"]); P, NZ, NY = points(s.U, s.V); BIG = KK["BIG"]; NOSE = WHO == "nose"; UA, UB = s.u0, 14 if NOSE else s.u0+w_/64; LONG = [c(1), c(2)+.10, 6.15, c(3), c(3.5), c(4), 11.5, c(5), c(5.5), c(6), 16.87, c(7)-.10]
    s.C *= np.where(s.V > 0, 1, 1)[..., None]; z = P[..., 2]; s.C += (c3(.40, .425, .44)-s.C)*(.55*SM(-z+.12*noise(s.h, s.w, 60*SS, 5, 3), -.55, -.40))[..., None]                      # the belly was painted paler
    r = s.r; edges = [s.v0, *[q for q in LONG if q > s.v0+.05], PER[-1]]; sm = []
    for i, (a, b) in enumerate(zip(BIG, BIG[1:])):                       # skin plates: long ones, each side its own lengths, no even grid
        for k, (p, q) in enumerate(zip(edges, edges[1:])):
            cuts = [a, b] if b-a < 1.9 or r.random() < .45 else [a, FR[int(np.argmin([abs(f-(a+(b-a)*r.uniform(.35, .65))) for f in FR]))], b]
            for x0, x1 in zip(cuts, cuts[1:]):
                t = 1+r.normal()*.075; s.rect(x0, x1, p, q, mul=t); W = s.win(x0, x1, p, q, 0); s.C[W] *= 1+r.normal()*.012*c3(1, 0, -1); s.Q[W] += r.normal()*.05
                fx = np.abs(np.sin(np.pi*(s.U[W]-FR[0])/.55)); s.H[W] += 1.6*fx*np.sin(np.pi*np.clip((s.V[W]-p)/(q-p), 0, 1))**.5                # the skin sinks between its frames
                if x1 != b: sm.append((x1, p, x1, q))
    for f in FR: s.rivets(f, s.v0+.1, f, PER[-1], .11, .0085) if f not in BIG else None
    for v in edges[1:-1]: s.seam(UA, v, UB, v, 1, .04, .10)
    for v in (5.55, 7.72, 8.6, 10.7, 12.3, 14.4, 15.25, 17.5): s.rivets(1.3 if NOSE else UA, v, UB, v, .13, .0075)
    for a, b_, x1, e in sm: s.seam(a, b_, x1, e, 1, .04)
    for b in BIG[1:-1]: s.seam(b, s.v0, b, PER[-1], 2, .045)
    for b in J["bands"]:                                                 # the raised straps over the main joints
        if b["inside"]: continue
        x, w = b["x"], b["w"]; s.rect(x-w/2, x+w/2, b["p0"], b["p1"], mul=.86, dh=2.); [s.line(x+q*w/2, b["p0"], x+q*w/2, b["p1"], .012, col=SOOT, a=.7) for q in (-1, 1)]; [s.rivets(x+q, b["p0"], x+q, b["p1"], .075, .0105) for q in ((-w*.3, w*.3) if w > .15 else (0,))]
    # painted marks: the dull black patch before the glass, one pale band round the body, the walkway on the roof
    W = np.index_exp[:, :]; wn = np.clip(1.15+.42*tile(P46, s.h, s.w, 1.1)+.35*noise(s.h, s.w, 14*SS, 77, 3)+.25*noise(s.h, s.w, 90*SS, 78, 2), 0, 1); rc = lambda a, b, p, q: ((s.U > a)*(s.U < b)*(s.V > p)*(s.V < q)).astype(np.float32)*wn
    NOSE and s.put(W, rc(.0, 3.42, c(3.05), c(5.95))*(z > 2.2), col=c3(.10, .105, .115), a=.9, rough=.9); pa, pb = KK["pale"]; wa, wb = KK["walk"]; s.put(W, rc(pa, pb, 0, 99), col=PAINT*1.15, a=.62, rough=.8); s.put(W, rc(pb+.05, pb+.13, 0, 99), col=BLK*1.6, a=.85, rough=.7)
    s.put(W, rc(wa, wb, c(4)+.55, c(4)+1.0), col=c3(.13, .135, .14), a=.85, rough=.95); [s.put(W, rc(wa, wb, v-.02, v+.02), col=c3(.55, .47, .22), a=.7) for v in (c(4)+.55, c(4)+1.0)]
    # doors and caps, each where it is served
    for p in J["pads"]:
        if p["inside"]: continue
        a, b, q, e = p["x0"], p["x1"], p["p0"], p["p1"]
        if p["tint"][0] < .1:
            g = NOSE and p["x0"] < 3; s.rect(a, b, q, e, col=c3(.055, .065, .075), rough=.35, metal=0.); s.frame(a-.05, b+.05, q-.05, e+.05, .055, .03, col=PAINT*.62, dh=2.); s.rivets(a, q-.03, b, q-.03, .08) if not g else None
            W2 = s.win(a, b, q, e, 0); n = noise(*s.U[W2].shape, 20*SS, 40+int(a*10+q*7), 3); fr = np.clip(1.15-np.minimum(np.minimum(s.U[W2]-a, b-s.U[W2]), np.minimum(s.V[W2]-q, e-s.V[W2]))/.13+.6*n, 0, 1); s.put(W2, fr.astype(np.float32), col=FROST*.8, a=.62, rough=.9)          # frost creeps in from the pane's rim
            for k in range(3): u, v = r.uniform(a, b), r.uniform(q, e); [s.line(u, v, u+math.cos(t)*L, v+math.sin(t)*L, .008, col=FROST*.7, a=.55) for t, L in ((r.uniform(0, 6.3), r.uniform(.1, .5)) for _ in range(4))] if g and k < 2 else None
        elif p["tint"][1] < .5 and min(b-a, e-q) < .3:                   # the frame of a way in: dull red, bolted
            s.rect(a, b, q, e, col=PAINT*.75, a=.9, dh=2., rough=.7); s.frame(a, b, q, e, .014, col=SOOT, a=.7); v = b-a < .3; s.rivets(*(((a+b)/2, q+.05, (a+b)/2, e-.05) if v else (a+.05, (q+e)/2, b-.05, (q+e)/2)), .11, .012)
        elif p["tint"][1] < .5:                                          # the two raised plates: the hold's side doors, with a dull red rim
            s.hatch(a+.05, b-.05, q+.05, e-.05, .10, tint=.92, border=PAINT*.8, latch=3); m = (q+e)/2; s.rect(a+.30, a+.62, m-.20, m+.20, .05, mul=.7, dh=-3.); s.rect(a+.34, a+.58, m-.03, m+.03, .02, col=BARE*.7, dh=5., metal=.6)
            for k in range(4): s.rect(a+.75+k*.06, a+.775+k*.06, m-.2, m+.2, .01, col=SOOT, a=.8, dh=-2.)          # its small air slots
        else: s.rect(a, b, q, e, .05, col=PAINT*.70, a=.8, dh=1.5); [s.rivets(a+.03, v, b-.03, v, .08) for v in (q+.03, e-.03)]; [s.rivets(u, q+.03, u, e-.03, .08) for u in (a+.03, b-.03)]
    if WHO == "mid":                                                     # where the wing sits: thick doubled plates round its saddle, bolted, with its root line and the drains under it
        for q, e in ((c(3.5)+.35, c(4)+.35), (c(5)-.35, c(5.5)-.35)): s.rect(6.0, 11.9, q, e, .18, mul=.80, dh=3.); s.frame(6.0, 11.9, q, e, .02, .18, col=SOOT, a=.7); [s.rivets(6.1, v, 11.8, v, .10, .015) for v in (q+.08, q+.2, e-.08, e-.2)]; [s.rect(x-.09, x+.09, q+.25, e-.25, .03, mul=1.15, dh=3.) for x in np.arange(6.5, 11.8, .9)]
        q, e = 5.05, 5.35; s.rect(3.6, 14.4, PER[-1]-(e-c(2)) if 0 else 16.72, 17.0, .05, mul=.78, dh=2.5); s.rivets(3.7, 16.80, 14.3, 16.80, .10, .013); s.rivets(3.7, 16.92, 14.3, 16.92, .10, .013)          # the float's upper line on the closed side
    if WHO == "tail":                                                    # the roots of the fin and of the two small wings, bolted; the hinge line and its grease; the ring of the rear cone
        s.rect(7.6, 14.2, 10.75, 12.25, .3, mul=.78, dh=3.); s.frame(7.6, 14.2, 10.75, 12.25, .02, .3, col=SOOT, a=.7); [s.rivets(7.8, v, 14.1, v, .10, .015) for v in (10.85, 10.98, 12.02, 12.15)]
        for q, e in ((c(2.62), c(3.05)), (c(5.95), c(6.38))): s.rect(10.05, 14.2, q, e, .3, mul=.80, dh=3.); s.frame(10.05, 14.2, q, e, .02, .3, col=SOOT, a=.7); [s.rivets(10.2, v, 14.1, v, .10, .014) for v in (q+.07, e-.07)]; s.disc(12.2, (q+e)/2, .16, col=BARE*.6, metal=.6, dh=5.); [s.fast(12.2+.12*math.cos(k), (q+e)/2+.12*math.sin(k)) for k in np.arange(0, 6.2, .9)]
        for x in (1.55, 3.86): [s.line(x, v, x, v+.10, .05, col=c3(.42, .35, .14) if k % 2 else c3(.06, .06, .06), a=.75) for k, v in enumerate(np.arange(15.7, 17.75, .11))]          # worn bars beside the way in
    for a, b, q, e, l in KK["doors"]: s.hatch(a, b, q, e, .05, tint=1+r.normal()*.08, latch=l)
    for x0, x1, q, e in KK["roof"]: s.hatch(x0, x1, q, e, .14, tint=.9, border=PAINT*.8, latch=2)                                 # the way out through the roof
    CAPS = KK["caps"]
    for u, v in CAPS: s.disc(u, v, .085, mul=.8, dh=1.); s.disc(u, v, .085, .073, col=c3(.42, .16, .10), a=.7); s.disc(u, v, .055, col=BARE*.75, a=.85, metal=.6, dh=1.5); s.line(u-.04, v, u+.04, v, .014, col=SOOT, a=.9, dh=-2.); [s.fast(u+.07*math.cos(t), v+.07*math.sin(t)) for t in (.8, 2.3, 3.9, 5.5)]
    for u, v in KK["ports"]:                              # static ports: a bare plate, small holes
        s.rect(u-.12, u+.12, v-.09, v+.09, .02, col=BARE*.85, metal=.6, dh=.6); [s.disc(u-.06+.04*k, v, .008, col=SOOT, a=1.) for k in range(4)]
    for u, v in KK["lamps"]: s.disc(u, v, .11, col=PAINT*.5, dh=3.); s.disc(u, v, .07, col=c3(.22, .06, .05), dh=3., rough=.4)          # lamps, dark
    marks_out(s)
    # leaks run down from what leaks, and trail back in the old wind
    dn = lambda v: -1 if v < c(4.5) else 1
    for u, v in [*CAPS, *KK["leaks"]]: [s.streak(u+r.uniform(-.08, .08), v, r.uniform(.5, 1.5), dn(v), r.uniform(.03, .07), a=r.uniform(.45, .8), side=r.uniform(.05, .3)) for _ in range(3)]
    for k in range(150 if NOSE else 200): u, v = r.uniform(*((.6, 13.6) if NOSE else (UA, UB))), r.choice([c(3), c(3.5), c(6), c(5.5), 6.15, 16.87, 7.57, 16.1]); s.streak(u, v, r.uniform(.25, 1.3), dn(v), r.uniform(.012, .04), col=DIRT if r.random() < .7 else c3(.23, .155, .10), a=r.uniform(.25, .6), side=r.uniform(0, .12))
    for u, v, L in KK["oil"]: W2 = s.win(u, u+L, v-.3, v+.3); f = (s.U[W2]-u)/L; s.put(W2, (np.exp(-((s.V[W2]-v)/(.05+.16*f))**2)*np.clip(1-f, 0, 1)).astype(np.float32), col=SOOT*1.3, a=.75, rough=.4)          # oil blown back along the belly
    buck = lambda u0, v0, w, h, t, k: s.H.__iadd__(k*np.sin(((s.U-u0)*math.cos(t)+(s.V-v0)*math.sin(t))*2*np.pi/.42)*np.exp(-((s.U-u0)/w)**2-((s.V-v0)/h)**2))
    [buck(*q) for q in KK["buck"]]   # skin folds where the hull broke or was pressed
    for k in range(46): u, v, q = r.uniform(*((.3, 13.5) if NOSE else (UA, UB))), r.uniform(4.6, 18.4), r.uniform(.05, .22); W2 = s.win(u-q*2, u+q*2, v-q*2, v+q*2); s.H[W2] -= r.uniform(2, 7)*np.exp(-((s.U[W2]-u)/q)**2-((s.V[W2]-v)/(q*r.uniform(.5, 1)))**2)
    up = np.where(s.V < c(4.5), 1., -1.); finish(s, up, 1.15, 1., .8, tone=1.12)
    # THE SLIDE: chin and lower sides dragged along the ground, nose first. Long scratches run along the hull, down to primer and bare metal
    low = SM(-z+.25*noise(s.h, s.w, 70*SS, 21, 4)-.02*s.U+.75*(NY < -.1), -.85, .15); nx = noise(s.h, 64, 5*SS, 31, 4)[:, :1]*0; q = rng.normal(size=(s.h, int(s.w/40)+3)).astype(np.float32); q = G(q, (.8, 1.2)); q /= q.std(); lines = map_coordinates(q, [np.mgrid[0:s.h, 0:s.w][0], s.U*D/40+.5], order=1); g = np.clip((lines-1.15+1.35*low)*1.6, 0, 1)*np.clip(low*3, 0, 1)
    s.C += (PRIMER*.62-s.C)*np.clip(g*2, 0, 1)[..., None]*.55; b = np.clip(g*1.8-.7, 0, 1); s.C += (BARE*(.78+.12*np.clip(lines, -1, 2))[..., None]-s.C)*(b*.82)[..., None]; s.M += (.85-s.M)*b; s.Q += (.38-s.Q)*b; s.H -= g*1.2; s.C *= (1-.35*low*np.clip(-lines, 0, 1))[..., None]
    for k in range(26): u, v = r.uniform(.4, 9), r.choice([r.uniform(4.6, 6.0), r.uniform(17.0, 18.4)]); L = r.uniform(.5, 2.6); s.line(u, v, u+L, v+r.uniform(-.08, .08), r.uniform(.012, .035), taper=.8, col=BARE*.85, a=.75, dh=-1.5, metal=.8, rough=.4)
    # nose only: paint worn off the leading faces by years of ice
    lead = np.clip(SM(-s.U, -2.2, .0)*1.1+.35*tile(P38, s.h, s.w, 1.2, (5, 9))+.35*noise(s.h, s.w, 24*SS, 91, 3)-.55, 0, 1)*NOSE; s.C += (BARE*.72-s.C)*(lead*.6)[..., None]; s.M += (.6-s.M)*lead*.7
    d, a = torn(s); n = noise(s.h, s.w, 16*SS, 55, 4); m = np.clip(1.1-d/.055+.5*n, 0, 1); pr = np.clip(1.15-d/.16+.65*n, 0, 1); s.C += (PRIMER*.7-s.C)*(pr*.7)[..., None]; s.C += (BARE*.8-s.C)*(m*.8)[..., None]; s.M += (.8-s.M)*m
    f = soot_at(P, noise(s.h, s.w, 60*SS, 66, 5)); lick = np.clip(1.05-d/.38+.55*noise(s.h, s.w, 34*SS, 67, 4), 0, 1)*.75; f = np.maximum(f, lick*((s.U > 8.2) if NOSE else 1)); s.C += (SOOT-s.C)*(f*.86)[..., None]; s.M *= 1-f; s.Q += (.92-s.Q)*f
    rubbed, burnt = hurt(s, P, NZ, NY, d); f = np.maximum(f, burnt); s.cut = np.maximum.reduce([rubbed, burnt*(.50 if WHO == "tail" else .8), pr, b*.8])
    # THE COLD: rime on what looks up, on the side the wind comes from (the closed side, and the nose), behind every raised edge, and thick at the foot
    upf = np.clip(NZ, 0, 1); wind = np.clip(NY*KK["wind"]*.55, 0, 1)*.78+np.clip(-NY*KK["wind"], 0, 1)*.24; lee = np.clip((G(s.H, (0, 5*SS))-G(np.roll(s.H, 5*SS, 1), (0, 5*SS)))*-.22, 0, .5); n1, n2 = noise(s.h, s.w, 120*SS, 12, 6), tile(P46, s.h, s.w, .9, (300, 20)); foot = SM(-z, -1.0, .1)*.5
    ice = np.clip((.62*upf+wind+foot+lee+.33*n1+.17*n2-.50)*1.5, 0, 1)*(1-.88*f)*(1-.80*rubbed); s.C += (FROST-s.C)*(ice*.70)[..., None]; s.M *= 1-ice; s.Q += (.93-s.Q)*ice
    s.S[:] = np.clip(.58+.22*n1+.12*n2+.12*lee, 0, 1); s.S[~a] = 0; return s
def side(v): return (v-c(1.77), 1.) if v < c(4.5) else (c(7.23)-v, -1.)
def inside():
    s = R(A["inn"][3 if "inn" in J["rot"] else 2]/64, 880/64, c3(.255, .285, .295), 2, .72, J["ix0"], c(1.77)); P, NZ, NY = points(s.U, s.V, J["T"]); r = s.r; HUGE = c(7.23)-c(1.77); u0, u1 = s.u0, s.u0+s.w/s.d
    def lane(a, b):
        """the same strip on both sides, a..b metres round from the floor"""
        return ((c(1.77)+a, c(1.77)+b, -1), (c(7.23)-b, c(7.23)-a, 1))
    s.rect(u0, u1, c(1.77), c(7.23), col=c3(.135, .155, .15), rough=.8)                                     # the bare inner side of the skin, in old primer
    ribs = [f for f in FR if f > KK["rib0"] and all(abs(f-b['x']) > .2 for b in J['bands'] if b['inside'])]
    ALL = lambda: ((c(1.77), c(7.23)),)
    for v in np.arange(c(2.35), c(7)-.3, .27): s.line(u0, v, u1, v, .035, col=c3(.21, .23, .21), dh=9.); s.line(u0, v+.018, u1, v+.018, .008, col=SOOT, a=.8)          # stringers
    # quilted blankets between the ribs, some gone, some torn open
    zones = [(1.62, 2.42), (2.42, 3.40), (3.52, 4.30), (4.30, 5.10)]; gone = {}
    for i, (a, b) in enumerate(zip([KK["ends"][0]]+ribs, ribs+[KK["ends"][1]])):
        for k, (p, q) in enumerate(zones):
            for v0, v1, sd in lane(p, q):
                if r.random() < (.17 if a > KK["thin"][0] else .10)+(.35 if a > KK["thin"][1] else 0): continue
                qtint = c3(.265, .29, .30)*(1+r.normal()*.10)+r.normal()*.008*c3(1, 0, -1); quilt(s, a+.045, b-.045, v0+.02, v1-.02, qtint, r)
        for v0, v1 in ((c(4)-.02, 11.05), (11.95, c(5)+.02)):
            if r.random() > .2+(.3 if a > KK["thin"][1] else 0): quilt(s, a+.045, b-.045, v0+.02, v1-.02, c3(.25, .275, .285)*(1+r.normal()*.09), r)
    # the ribs: a pressed channel with round holes and a riveted flange
    for f in ribs:
        s.rect(f-.055, f+.055, c(1.77)+.4, c(7.23)-.4, col=c3(.30, .33, .31), dh=16., rough=.6); s.rect(f-.018, f+.018, c(1.77)+.4, c(7.23)-.4, mul=.8, dh=-5.); [s.line(f+q, c(1.77)+.4, f+q, c(7.23)-.4, .016, col=SOOT, a=.75) for q in (-.063, .063)]
        for v in np.arange(c(1.77)+1.75, c(7.23)-1.7, .19): s.disc(f, v, .036, col=c3(.03, .03, .033), dh=-14.); s.disc(f, v, .046, .036, mul=1.35)
        s.rivets(f-.043, c(1.77)+.4, f-.043, c(7.23)-.4, .10, .008); s.rivets(f+.043, c(1.77)+.4, f+.043, c(7.23)-.4, .10, .008)
    for b in J["bands"]:
        if b["inside"]:
            x, w = b["x"], b["w"]; s.rect(x-w/2-.07, x+w/2+.07, c(1.77), c(7.23), col=c3(.45, .47, .47), dh=8., rough=.55); [s.line(x+q*w/2, c(1.77), x+q*w/2, c(7.23), .014, col=SOOT, a=.8) for q in ()]; [s.rivets(x+q, c(1.77), x+q, c(7.23), .08, .011) for q in (-.055, .055)]
            for v in np.arange(c(1.77)+1.0, c(7.23)-.9, .42): s.disc(x, v, .030, col=c3(.05, .05, .055), dh=-10.)
    for f in KK["beams"]:                                                # the heavy beams that carry a wing or a fin through the hull
        s.rect(f-.20, f+.20, c(1.77)+.4, c(7.23)-.4, col=c3(.33, .355, .345), dh=24., rough=.55); [s.line(f+q, c(1.77)+.4, f+q, c(7.23)-.4, .02, col=SOOT, a=.8) for q in (-.21, .21)]; [s.rivets(f+q, c(1.77)+.4, f+q, c(7.23)-.4, .085, .012) for q in (-.17, -.12, .12, .17)]
        for v in np.arange(c(1.77)+1.9, c(7.23)-1.8, .40): s.disc(f, v, .10, .078, mul=1.3, dh=4.); s.disc(f, v, .078, col=c3(.03, .03, .033), dh=-20.)
    # the hard lower lining: pressed sheets, kicked and scraped, a rail for the lashings, a ring in a dish at every second rib
    for v0, v1, sd in lane(.0, .40): s.rect(u0, u1, v0, v1, col=c3(.20, .215, .225), dh=10., rough=.6); [s.seam(f, v0, f, v1, 1, .035) for f in ribs[1::3]]
    cuts = [u0]+ribs[2::3]+[u1]
    for v0, v1, sd in lane(.40, 1.52):
        for a, b in zip(cuts, cuts[1:]):
            s.rect(a, b, v0, v1, col=c3(.275, .305, .32)*(1+r.normal()*.07), dh=20., rough=.6); s.frame(a, b, v0, v1, .012, col=SOOT, a=.8, dh=-6.); [s.rivets(a+.03, v, b-.03, v, .12, .010) for v in (v0+.035, v1-.035)]; [s.rivets(u, v0+.05, u, v1-.05, .12, .010) for u in (a+.035, b-.035)]
            for q in (.22, .40, .72, .90): s.line(a+.14, v0+(v1-v0)*q, b-.14, v0+(v1-v0)*q, .045, soft=.018, dh=7., mul=1.05)          # pressed ribs
    for v0, v1, sd in lane(1.52, 1.62): s.rect(u0, u1, v0, v1, col=BARE*.62, dh=26., metal=.6, rough=.45); [s.disc(u, (v0+v1)/2, .020, col=c3(.03, .03, .03), dh=-12.) for u in np.arange(u0+.05, u1, .10)]
    for f in ribs[::2]:
        for v0, v1, sd in lane(1.0, 1.0): ring(s, f+.02, v0, .10, sd)
    for v0, v1, sd in lane(1.02, 1.12):                                  # two dull stripes: the load line
        W = s.win(u0, u1, v0-.03, v1+.03, 0); wn = np.clip(.75+.5*tile(P46, *s.U[W].shape, 1.2, (40, 90))+.5*noise(*s.U[W].shape, 30*SS, 5, 3), 0, 1); s.put(W, ((s.V[W] > v0)*(s.V[W] < v1)).astype(np.float32)*wn, col=c3(.44, .37, .16), a=.62)
    for a, b, sd in KK["nets"]:                                          # cargo nets hung on the lashing rail
        v0, v1 = (c(1.77)+.55, c(1.77)+1.58) if sd > 0 else (c(7.23)-1.58, c(7.23)-.55); n = int((b-a)/.17); m = 6
        for i in range(n+1):
            for j in range(m): x = a+(b-a)*i/n; y = v0+(v1-v0)*j/m; y1 = v0+(v1-v0)*(j+1)/m; [s.line(x, y, x1, y1, .022, soft=.006, col=c3(.30, .285, .22), dh=16., rough=.95) for x1 in ((x+.17) if (i+j) % 2 else (x-.17),) if a-.01 <= x1 <= b+.01]
        [s.line(a, v, b, v, .04, col=c3(.33, .31, .23), dh=18., rough=.95) for v in (v0, v1)]
    # runs of cable and pipe along the shoulder, clamped at every rib; the control cables and the long lamp box in the roof
    def run(v, w, col, dh=22., metal=0., rough=.6, clamp=True, wob=0.):
        n = 60; us = np.linspace(u0, u1, n)
        for a, b in zip(us, us[1:]): y = lambda t: v+wob*math.sin(t*5.7+v*9)+wob*.6*math.sin(t*11.+v); s.line(a, y(a), b, y(b), w*1.7, col=SOOT, a=.55, soft=.012); s.line(a, y(a), b, y(b), w, col=col, metal=metal, rough=rough); s.line(a, y(a)-w*.18, b, y(b)-w*.18, w*.34, soft=.008, mul=1.5, dh=.0)
        W = s.win(u0, u1, v-w/2, v+w/2, 0); s.H[W] += dh*.5
        for f in ribs if clamp else (): s.rect(f-.03, f+.03, v-w*.8, v+w*.8, .008, col=BARE*.62, dh=6., metal=.6); s.disc(f, v-w*.95, .010, col=SOOT)
    B = c(1.77); E = c(7.23)
    for v, w, col, m in ((B+3.14, .075, c3(.30, .32, .33), .4), (B+3.26, .045, c3(.33, .16, .11), 0.), (B+3.33, .03, c3(.40, .35, .18), 0.), (E-3.12, .09, c3(.27, .30, .32), .4), (E-3.26, .045, c3(.20, .27, .32), 0.)): run(v, w, col, metal=m, rough=.5)
    for i, v in enumerate((B+3.52, B+3.56, B+3.60, B+3.64, E-3.42, E-3.46, E-3.50)): run(v, .032, c3(.055, .058, .065)*(1+.5*(i % 3)), 14., clamp=False, wob=.012)
    for f in ribs[::1]: [s.rect(f-.02, f+.02, v0, v1, .005, col=c3(.33, .33, .30), dh=6.) for v0, v1 in ((B+3.49, B+3.67), (E-3.53, E-3.39))]
    s.rect(u0, u1, 11.18, 11.82, col=c3(.225, .245, .25), dh=30., rough=.6); [s.line(u0, v, u1, v, .016, col=SOOT, a=.8) for v in (11.18, 11.82)]
    for i, (a, b) in enumerate(zip(ribs, ribs[1:])): s.seam(a, 11.18, a, 11.82, 1, .03); (s.rect(a+.08, b-.08, 11.36, 11.64, .05, col=c3(.42, .44, .43) if i % 3 else c3(.05, .055, .06), dh=-6., rough=.4), [s.line(a+.08+k*(b-a-.16)/5, 11.36, a+.08+k*(b-a-.16)/5, 11.64, .010, col=SOOT, a=.7) for k in range(1, 5)])
    for v in (10.95, 11.05, 11.98, 12.08): run(v, .016, BARE*.55, 6., metal=.6, clamp=False)
    for f, v in [(x, B+h if sd > 0 else E-h) for x, h, sd in KK["boxes"]]:   # junction boxes, their pipes going up to the shoulder
        s.line(f+.27, v, f+.27, B+3.2 if v < 11 else E-3.2, .035, col=BARE*.55, dh=24., metal=.4); s.rect(f+.10, f+.44, v-.17, v+.17, .02, col=c3(.24, .27, .285), dh=34., rough=.55); s.frame(f+.10, f+.44, v-.17, v+.17, .012, .02, col=SOOT, a=.8, dh=-6.); [s.fast(f+.27+q*.14, v+g*.14) for q in (-1, 1) for g in (-1, 1)]; s.rect(f+.20, f+.34, v-.04, v+.04, .01, col=c3(.44, .37, .16), a=.7)
    for p in J["pads"]:
        if not p["inside"]: continue
        a, b, q, e = p["x0"], p["x1"], p["p0"], p["p1"]; g = 0
        if p["tint"][0] < .1: s.rect(a, b, q, e, col=c3(.07, .085, .10), rough=.35, dh=-6.); W2 = s.win(a, b, q, e, 0); n = noise(*s.U[W2].shape, 20*SS, 4+int(a*10+q*7), 3); fr = np.clip(1.25-np.minimum(np.minimum(s.U[W2]-a, b-s.U[W2]), np.minimum(s.V[W2]-q, e-s.V[W2]))/.16+.6*n, 0, 1); s.put(W2, fr.astype(np.float32), col=FROST*.7, a=.6, rough=.9)
        else: s.rect(a-.04, b+.04, q-.04, e+.04, .06, col=c3(.30, .33, .335), dh=30.); s.frame(a-.04, b+.04, q-.04, e+.04, .012, .06, col=SOOT, a=.8, dh=-8.); [s.fast(u, v) for u in np.linspace(a, b, 5) for v in (q-.005, e+.005)]
    marks_in(s, lane, cuts, ribs)
    for k in range(40): u, v = r.uniform(u0, u1), r.choice([B+1.62, E-1.62, B+3.4, E-3.4, B+.95, E-.95]); s.streak(u, v, r.uniform(.2, .9), -1 if v < 11.5 else 1, r.uniform(.015, .04), a=r.uniform(.3, .6), col=DIRT if r.random() < .6 else c3(.21, .15, .11))
    for k in range(60): u, h = r.uniform(*KK["hold"]), r.uniform(.05, 1.4); v = B+h if r.random() < .6 else E-h; L = r.uniform(.1, .7); t = r.normal()*.3; s.line(u, v, u+L*math.cos(t), v+L*math.sin(t), r.uniform(.008, .02), taper=.8, col=BARE*.7, a=.6, metal=.6, dh=-1.)          # what the loads have scraped
    up = np.where(s.V < c(4.5), 1., -1.); finish(s, up, .9, .8, 1.)
    d, a = torn(s); n = noise(s.h, s.w, 16*SS, 155, 4); m = np.clip(1.1-d/.06+.5*n, 0, 1); s.C += (BARE*.7-s.C)*(m*.7)[..., None]; s.M += (.7-s.M)*m; nn = noise(s.h, s.w, 60*SS, 166, 5)
    f = soot_at(P, nn, .85); f = np.maximum(f, np.clip(1.05-d/.5+.6*nn, 0, 1)*.7); s.C += (SOOT-s.C)*f[..., None]; s.M *= 1-f; s.Q += (.92-s.Q)*f
    # frost inside: blown in at the torn end, thick on cold metal, gone round the fire place
    open_ = KK["open"](s.U); fx, fy = J["fire"]; warm = np.exp(-((P[..., 0]-fx)**2+(P[..., 1]-fy)**2+(P[..., 2]-.8)**2)/5.5); n1, n2 = noise(s.h, s.w, 90*SS, 112, 6), tile(P46, s.h, s.w, .9, (100, 220)); hard = np.clip((s.H-G(s.H, 12*SS))*.035, -.1, .3); ice = np.clip((.10+.34*open_+hard+.10*SM(-P[..., 2], -1.2, 0)+.36*n1+.17*n2-.34-.9*warm)*1.5, 0, 1)*(1-.7*f); s.C += (FROST*.92-s.C)*(ice*.55)[..., None]; s.M *= 1-ice; s.Q += (.92-s.Q)*ice; s.cut = np.maximum(m, f*.6); return s
def quilt(s, a, b, v0, v1, col, r):
    """a padded blanket: squares of stitching, each pillow round, buttons at the crossings"""
    if b-a < .1: return
    n, m = max(1, round((b-a)/.23)), max(1, round((v1-v0)/.23)); W = s.win(a, b, v0, v1, 0); x, y = (s.U[W]-a)/(b-a)*n, (s.V[W]-v0)/(v1-v0)*m; f = (np.abs(np.sin(np.pi*x))*np.abs(np.sin(np.pi*y)))**.45; sag = noise(*x.shape, 30*SS, int(r.integers(1e6)), 3) if x.size else 0; M = np.ones(x.shape, np.float32)
    if r.random() < .22: M = (noise(*x.shape, 60*SS, int(r.integers(1e6)), 3)+.9*(y/m-.35)*r.choice([-1, 1]) < .45).astype(np.float32)          # torn: a corner hangs or is gone
    s.put(W, M, col=col, rough=.95, metal=0.); s.C[W] *= (1-M*(.42*(1-f)-.06+.05*sag))[..., None]; s.H[W] = s.H[W]*(1-M)+M*(8+13*f+2*sag); s.wear[W] *= 1-M*.9
def ring(s, u, v, q, sd):
    s.disc(u, v, q, col=BARE*.45, dh=3., metal=.5); s.disc(u, v, q*.80, col=c3(.07, .072, .08), dh=-14.); s.disc(u, v+q*.12*sd, q*.58, q*.38, col=BARE*.75, dh=13., metal=.7, rough=.4); s.rect(u-q*.22, u+q*.22, v-q*.62*sd-q*.12, v-q*.62*sd+q*.12, q*.05, col=BARE*.6, dh=14., metal=.6); [s.fast(u+q*.9*math.cos(t), v+q*.9*math.sin(t)) for t in (.8, 2.35, 3.93, 5.5)]
def tread(s, a, b, p, q, g=.062):
    """pressed anti-slip marks, two ways"""
    W = s.win(a, b, p, q, 0); x, y = s.U[W]/g, s.V[W]/g; i, j = np.floor(x), np.floor(y); fx, fy = x-i-.5, y-j-.5; k = ((i+j) % 2)*2-1; e = (((fx+k*fy)*.707/.40)**2+((fx-k*fy)*.707/.13)**2); m = np.clip((1.1-e)*2, 0, 1).astype(np.float32); s.H[W] += 2.6*m; s.C[W] *= (1+.20*m-.08*(1-m))[..., None]
def floor():
    s = R(A["floor"][3 if "floor" in J["rot"] else 2]/64, 316/64, c3(.215, .235, .255), 3, .62, J["ix0"], -2.46); r = s.r; u0, u1 = s.u0, s.u0+s.w/s.d; Y = [-2.46, -1.85, -1.15, -.40, .40, 1.05, 1.85, 2.48]
    for p, q in zip(Y, Y[1:]):
        for a, b in zip([u0]+KK["fx"], KK["fx"]+[u1]): s.rect(a, b, p, q, mul=1+r.normal()*.08)
        if not (p == -1.85 or p == 1.05) or 1: tread(s, u0, u1, p+.035, q-.035)
    for y in Y[1:-1]: s.seam(u0, y, u1, y, 1, .03, .12)
    for x in KK["fs"]: s.seam(x, -2.46, x, 2.48, 2, .04)
    for y in (-1.05, 1.05): s.rect(u0, u1, y-.12, y+.12, col=c3(.15, .16, .17), dh=-3.); [s.disc(x, y+g, .016, col=SOOT, dh=-4.) for x in np.arange(u0+.1, u1, .15) for g in (-.085, .085)]          # the bed of each rail
    for y in (-1.5, -.02, 1.46):
        for x in np.arange(*KK["rings"], 1.1): ring(s, x, y, .115, 1)
    W = np.index_exp[:, :]; wn = np.clip(.55+.5*tile(P46, s.h, s.w, 1.3, (9, 400))+.6*noise(s.h, s.w, 40*SS, 8, 4)-.9*np.exp(-(s.V/.9)**2), 0, 1)
    for y in (-2.05, 2.05): s.put(W, ((abs(s.V-y) < .05)*(s.U > KK["line0"])).astype(np.float32)*wn, col=c3(.50, .42, .18), a=.7)
    for k in range(9): x = 6.98+k*.11; s.line(x, -.95, x+.0, .95, .05, col=c3(.50, .42, .18) if k % 2 else c3(.07, .07, .07), a=.0)
    marks_floor(s)
    finish(s, 0., 1.1, 1.1, 1.2); n = noise(s.h, s.w, 50*SS, 18, 5); path = np.exp(-((s.V-.1+.25*np.sin(s.U*.7))/.75)**2)*np.clip(.6+.4*n, 0, 1); s.C += (BARE*.60-s.C)*(path*.30*np.clip((s.H-G(s.H, 3*SS))*.8+.3, 0, 1))[..., None]; s.M += .35*path
    for k in range(60): u, v, t = r.uniform(*((6.8, 12.8) if WHO == "nose" else KK["hold"])), r.uniform(-2.2, 2.2), r.normal()*.25; L = r.uniform(.2, 1.6); s.line(u, v, u+L*math.cos(t), v+L*math.sin(t), r.uniform(.008, .025), taper=.8, col=BARE*.75, a=.65, metal=.7, dh=-1.)
    for u, v, q in KK["foil"]: W2 = s.win(u-q*2, u+q*2, v-q*2, v+q*2); dd = np.hypot(s.U[W2]-u, s.V[W2]-v)/q; m = np.clip((1.1-dd+.5*noise(*dd.shape, 30*SS, int(u*10), 4))*3, 0, 1); s.put(W2, m.astype(np.float32), col=SOOT*1.2, a=.6, rough=.35)          # oil
    fx, fy = J["fire"]; dd = np.hypot(s.U-fx, s.V-fy); f = np.clip(1.35-dd/.95+.45*n, 0, 1)*.92; s.C += (SOOT-s.C)*f[..., None]; s.M *= 1-f; s.Q += (.93-s.Q)*f; ash = np.clip(.7-dd/.55+.4*n, 0, 1); s.C += (c3(.30, .295, .29)-s.C)*(ash*.5)[..., None]          # where fires have burned
    wet = np.clip(1-abs(dd-1.35+.3*n)/.55, 0, 1)*.6; s.C *= (1-.35*wet)[..., None]; s.Q += (.30-s.Q)*wet
    dr = np.clip(KK["drift"](s.U, s.V), 0, 1.2); ice = np.clip((dr+.42*n+.16*tile(P46, s.h, s.w, .8)-.42-1.1*np.exp(-(dd/1.5)**2))*2., 0, 1); s.C += (FROST-s.C)*(ice*.80)[..., None]; s.M *= 1-ice; s.Q += (.95-s.Q)*ice; s.H += ice*3; return s          # snow trodden and blown in from the torn side
def wall(kind):
    w, h = A["wall"+kind][2]/64, A["wall"+kind][3]/64; s = R(w, h, c3(.265, .295, .305), 5+ord(kind), .68, -w/2, 0.); r = s.r; Z = lambda z: h-2/64-z; bx = lambda a, b, z0, z1, q=0., **k: s.rect(a, b, Z(z1), Z(z0), q, **k); W = w/2
    if kind == "C":                                                     # before the pilots: gauges, dark screens, switches
        bx(-W, W, 0, h, col=c3(.10, .11, .12)); bx(-1.05, 1.05, .75, 1.75, .06, col=c3(.15, .165, .18), dh=20.)
        for i, x in enumerate(np.linspace(-.88, .88, 9)):
            for j, z in enumerate((1.02, 1.24, 1.50)): gauge(s, x, Z(z), .082 if j else .06, r)
        for x in np.linspace(-.95, .95, 24): s.rect(x-.012, x+.012, Z(.88), Z(.82), .004, col=BARE*.6, dh=8.)
        for x in (-1.25, 1.25): [s.hatch(x-.12, x+.12, Z(z+.24), Z(z), .02) for z in (.3, .75, 1.2, 1.65)]
        for z in np.arange(2.0, 3.5, .35): s.line(-W, Z(z), W, Z(z), .05, col=c3(.22, .24, .235), dh=12.)
        finish(s, -1, .9, .8); return s
    for x in np.arange(-W, W+.1, .46): bx(x-.03, x+.03, 0, h, col=c3(.30, .33, .325), dh=12.); s.rivets(x, 0, x, h, .11, .009)
    for z in (1.05, 2.72, 3.7): bx(-W, W, z-.045, z+.045, col=c3(.31, .34, .335), dh=16.); s.rivets(-W, Z(z), W, Z(z), .11, .009)
    bx(-W, W, 0, .22, col=c3(.18, .195, .205), dh=22.)
    if kind == "A" and KK["door"] is None:                               # the tail's last wall: a round pressed dome, its spokes, the cables to the rudders running through
        s.disc(0, Z(2.05), 1.72, 1.62, col=c3(.30, .325, .325), dh=14.); [s.fast(1.66*math.cos(q), Z(2.05)+1.66*math.sin(q)) for q in np.linspace(0, 6.28, 40)]; s.disc(0, Z(2.05), 1.60, col=c3(.235, .26, .27), dh=6.)
        for q in np.linspace(0, 2*math.pi, 28, endpoint=False): s.line(.42*math.cos(q), Z(2.05)+.42*math.sin(q), 1.56*math.cos(q), Z(2.05)+1.56*math.sin(q), .022, soft=.01, mul=.72, dh=-4.)
        s.disc(0, Z(2.05), .44, .38, col=c3(.36, .385, .38), dh=20.); s.disc(0, Z(2.05), .38, col=c3(.12, .13, .14), dh=-6.); [s.fast(.41*math.cos(q), Z(2.05)+.41*math.sin(q)) for q in np.linspace(0, 6.28, 14)]
        for x in (-.75, -.67, .67, .75): s.disc(x, Z(3.05), .035, col=SOOT, dh=-12.); s.line(x, Z(3.05), x*1.25, Z(4.4), .018, col=BARE*.6, dh=14., metal=.6)
        el(s, -2.1, -1.5, 1.0, 1.9, Z, r); el(s, 1.45, 2.05, .9, 1.6, Z, r, True)
    elif kind == "A":                                                   # seen from the hold (y grows to the left of him; the picture keeps y)
        d0, d1 = KK["door"]; dh = 2.45
        bx(d0-.16, d1+.16, 0, dh+.16, .16, col=c3(.33, .355, .355), dh=16., rough=.55); s.frame(d0-.16, d1+.16, Z(dh+.16), Z(-.3), .012, .16, col=SOOT, a=.8, dh=-6.); [s.rivets(x, Z(.05), x, Z(dh), .10, .011) for x in (d0-.12, d1+.12)]; s.rivets(d0, Z(dh+.12), d1, Z(dh+.12), .10, .011)
        for x0, x1 in ((d0-.10, d0-.02), (d1+.02, d1+.10)):                 # dull warning bars on the door's posts
            for k in range(18): z = .15+k*.12; W2 = s.win(x0, x1, Z(z+.12), Z(z), 0); m = (((s.U[W2]-x0)+(Z(z)-s.V[W2])) % .12 < .06).astype(np.float32)*np.clip(.9+.35*tile(P46, *s.U[W2].shape, 1., (k*20, 5)), 0, 1); s.put(W2, m, col=c3(.46, .38, .15), a=.7); s.put(W2, 1-(m > 0), col=c3(.06, .06, .06), a=.6)
        bx(-2.35, 2.45, 2.60, 2.68, .02, col=BARE*.55, dh=30., metal=.6); [s.fast(x, Z(2.64)) for x in np.arange(-2.2, 2.4, .3)]                          # the rail its door slid on
        el(s, -2.25, -1.30, 1.25, 2.30, Z, r); el(s, 1.55, 2.05, 1.45, 2.05, Z, r)
        for i, x in enumerate((-2.10, -1.98, -1.90, -1.55)): s.line(x, Z(2.3), x, Z(4.4), (.05, .03, .03, .06)[i], col=(BARE*.5, c3(.06, .06, .07), c3(.33, .16, .11), c3(.27, .30, .32))[i], dh=22.); [bx(x-.05, x+.05, z-.02, z+.02, .004, col=BARE*.55, dh=8.) for z in (2.7, 3.2, 3.7, 4.2)]
        for x in (1.75, 1.87): s.line(x, Z(2.05), x, Z(4.4), .03, col=c3(.06, .06, .07), dh=18.)
        xb = 0. if WHO == "nose" else .27; bx(1.45+xb, 1.62+xb, .55, 1.15, .07, col=c3(.36, .11, .08), dh=45., rough=.5); bx(1.50+xb, 1.57+xb, 1.12, 1.25, .02, col=SOOT, dh=30.); [bx(1.40+xb, 1.67+xb, z-.02, z+.02, .005, col=BARE*.55, dh=12., metal=.5) for z in (.72, 1.0)]          # the fire bottle
        s.hatch(-1.6, -.95, Z(3.45), Z(2.95), .05, latch=1); [s.rect(x-.10, x+.10, Z(3.5), Z(3.0), .03, col=c3(.05, .055, .06), dh=-10.) for x in (.0, .3, .6)]; [s.line(x-.09, Z(z), x+.09, Z(z), .014, col=BARE*.4, dh=6.) for x in (.0, .3, .6) for z in np.arange(3.05, 3.5, .06)]
    else:
        el(s, -2.3, -.75, .9, 2.4, Z, r, True); el(s, 1.25, 2.35, 1.1, 2.3, Z, r, True); [s.line(x, Z(2.4), x+.05, Z(4.4), .035, col=c3(.06, .065, .07)*(1+(i % 3)*.6), dh=16.) for i, x in enumerate((-2.1, -2.03, -1.96, -1.4, -1.33, 1.5, 1.57, 2.0))]
    if kind == "A" and KK["door"]: bars(s, d0-.15, d1+.15, Z(2.60), Z(2.46), DIM, .26); rim(s, -1.62, -.93, Z(3.47), Z(2.93), .07, "R", DIM); rim(s, -2.27, -1.28, Z(2.32), Z(1.23), .06, "Y", DIM, .16)
    elif kind == "A": rim(s, -2.12, -1.48, Z(1.92), Z(.98), .06, "Y", DIM, .16); rim(s, 1.43, 2.07, Z(1.62), Z(.88), .06, "R", DIM); bars(s, -W, W, Z(.20), Z(.04), DIM, .34)
    else: rim(s, -2.32, -.73, Z(2.42), Z(.88), .06, "R", DIM); rim(s, 1.23, 2.37, Z(2.32), Z(1.08), .06, "Y", DIM, .16)
    finish(s, -1, .95, 1., 1.1); n = noise(s.h, s.w, 60*SS, 200+ord(kind), 5); lo = SM(s.V, h-1.4, h); s.C += (DIRT*1.2-s.C)*np.clip(lo*.5+.3*n*lo, 0, .7)[..., None]; ice = np.clip((.40*n+.16*tile(P46, s.h, s.w, .9)+.25*SM(-s.V, -1.2, 0)-.38)*1.6, 0, 1); s.C += (FROST*.9-s.C)*(ice*.5)[..., None]; s.Q += (.92-s.Q)*ice; s.M *= 1-ice; return s
def gauge(s, u, v, q, r):
    s.disc(u, v, q*1.18, col=c3(.20, .215, .225), dh=6.); s.disc(u, v, q, col=c3(.035, .038, .042), dh=-4., rough=.3)
    for k in range(9): t = 2.4+k*.56; s.line(u+q*.68*math.cos(t), v+q*.68*math.sin(t), u+q*.88*math.cos(t), v+q*.88*math.sin(t), .007, col=c3(.55, .55, .50), a=.8)
    t = r.uniform(2.4, 6.9); s.line(u, v, u+q*.72*math.cos(t), v+q*.72*math.sin(t), .010, col=c3(.62, .50, .30), a=.9)
def el(s, a, b, z0, z1, Z, r, busy=False):
    """an electric cabinet: doors or rows of breakers"""
    s.rect(a, b, Z(z1), Z(z0), .025, col=c3(.215, .24, .26), dh=40., rough=.55); s.frame(a, b, Z(z1), Z(z0), .014, .025, col=SOOT, a=.85, dh=-8.); n = max(1, round((z1-z0)/.30))
    for i in range(n):
        p, q = z0+.05+(z1-z0-.08)*i/n, z0+(z1-z0-.08)*(i+1)/n; s.rect(a+.05, b-.05, Z(q), Z(p), .012, mul=.82 if i % 2 else .95, dh=3.); [s.fast(x, Z((p+q)/2)) for x in (a+.07, b-.07)]
        if (i+busy) % 3 != 2: [(s.rect(x-.017, x+.017, Z((p+q)/2+.05), Z((p+q)/2-.03), .004, col=c3(.05, .05, .055), dh=2.), s.rect(x-.008, x+.008, Z((p+q)/2+.04), Z((p+q)/2+(0 if r.random() < .5 else .02)), .002, col=c3(.42, .42, .38), dh=5.)) for x in np.arange(a+.14, b-.12, .062)]
        else: [gauge(s, x, Z((p+q)/2), .055, r) for x in np.arange(a+.18, b-.12, .17)]
def small():
    o = {}; r = rng
    s = R(300/64, 300/64, PAINT*.95, 31); [s.seam(x, 0, x, 5, 1) for x in (.55, 1.9, 3.2, 4.2)]; [s.seam(0, y, 5, y, 1) for y in (1.35, 1.75, 2.35, 2.95, 3.35)]; s.hatch(2.1, 2.9, 2.0, 2.7, .08, latch=1, border=c3(.42, .16, .10)); s.hatch(1.0, 1.5, 3.5, 3.85, .04); finish(s, 0.); n = noise(s.h, s.w, 60*SS, 3, 5); ice = np.clip((.5*n+.25*tile(P46, s.h, s.w, .9)+.12)*1.2, 0, 1); s.C += (FROST-s.C)*(ice*.6)[..., None]; s.M *= 1-ice; s.Q += (.93-s.Q)*ice; s.S[:] = np.clip(.6+.2*n, 0, 1); o["hump"] = s
    w = 150/64; s = R(w, w, c3(.12, .125, .135), 32, .8); s.disc(w/2, w/2+.1, .98, .965, col=SOOT, dh=-2.); [s.fast(w/2+.93*math.cos(t), w/2+.1+.93*math.sin(t)) for t in np.linspace(0, 6.28, 28)]; s.disc(.62, 1.02, .19, col=BARE*.6, dh=6., metal=.6); s.disc(.62, 1.02, .155, col=c3(.09, .11, .13), dh=-8., rough=.25); s.hatch(1.32, 1.95, 1.42, 1.86, .05, latch=1); [s.rect(.45+k*.10, .49+k*.10, 1.52, 1.84, .015, col=SOOT, a=.9, dh=-4.) for k in range(5)]; s.disc(w/2, 1.22, .14, col=BARE*.45, metal=.6, dh=4.); s.seam(0, .75, w, .75, 1); finish(s, -1, 1.2, 1.3); q = np.clip((noise(s.h, s.w, 30*SS, 8, 5)+SM(s.V, .9, 2.2)*1.2-.5), 0, 1); s.C += (BARE*.72-s.C)*(q*.55)[..., None]; s.M += q*.5; ice = np.clip(noise(s.h, s.w, 50*SS, 9, 5)*.9-.1, 0, 1); s.C += (FROST-s.C)*(ice*.6)[..., None]; s.M *= 1-ice; o["cap"] = s
    w, h = 270/64, 142/64; s = R(w, h, c3(.215, .235, .255), 33, .6); tread(s, 0, w, 0, h); [s.seam(x, 0, x, h, 1, .03, .12) for x in (.55, 1.35, 2.1, 2.85, 3.65)]; [ring(s, x, .7, .115, 1) for x in (.95, 3.2)]; s.H += 5*np.sin(s.U*5+s.V*2)*SM(s.V, .3, 2); bars(s, 0, w, .08, .34, .9, .36); finish(s, 0., 1.2, 1.5, 1.3); n = noise(s.h, s.w, 50*SS, 28, 5); s.C += (DIRT-s.C)*np.clip(.3*n+.1, 0, .5)[..., None]; e = np.clip(1.1-s.V/.12+.4*n, 0, 1); s.C += (BARE*.75-s.C)*(e*.7)[..., None]; s.M += e*.6; ice = np.clip((SM(s.V, .5, 2.1)*.9+.45*n-.25)*1.6, 0, 1); s.C += (FROST-s.C)*(ice*.75)[..., None]; s.M *= 1-ice; s.Q += (.94-s.Q)*ice; s.S[:] = np.clip(.55+.25*n, 0, 1); o["plate"] = s
    for k, col in (("crate", c3(.20, .235, .215)), ("crate2", c3(.25, .235, .20))):
        s = R(1, 1, col, 34+len(k), .7, d=128*SS); [s.line(0, y, 1, y, .05, soft=.012, dh=9., mul=1.12) for y in (.30, .50, .70)]; s.frame(0, 1, 0, 1, .075, col=c3(.28, .30, .31), dh=14., metal=.4, rough=.5); s.frame(.075, .925, .075, .925, .010, col=SOOT, a=.85, dh=-5.); [s.rivets(a, b, x, y, .10, .011) for a, b, x, y in ((.037, .05, .037, .95), (.963, .05, .963, .95), (.05, .037, .95, .037), (.05, .963, .95, .963))]; [(s.rect(x-.05, x+.05, .06, .20, .012, col=BARE*.6, dh=14., metal=.6), s.rect(x-.03, x+.03, .10, .13, .006, col=SOOT, dh=-6.)) for x in (.25, .75)]; s.rect(.36, .64, .36, .44, .02, col=c3(.44, .37, .16) if k == "crate" else c3(.33, .34, .33), a=.55); bars(s, .09, .91, .73, .90, DIM, .20) if k == "crate" else coat(s, .09, .91, .52, .68, UNIT, DIM); s.rect(.42, .58, .80, .86, .02, col=c3(.07, .07, .075), dh=10.); finish(s, -1, 1., 1.3, 1.1); n = noise(s.h, s.w, 60*SS, 4, 4); s.C += (FROST*.9-s.C)*(np.clip(n*.8-.15+.5*SM(-s.V, -.2, 0), 0, 1)*.45)[..., None]; o[k] = s
    s = R(1, 1, c3(.15, .165, .17), 41, .93, d=128*SS); quilt(s, .04, .96, .04, .96, c3(.16, .175, .18), r); [s.rect(x-.05, x+.05, 0, 1, col=c3(.27, .27, .24), dh=8., rough=.9) for x in (.3, .7)]; s.rect(.42, .58, .44, .56, .02, col=BARE*.6, dh=20., metal=.6); finish(s, -1, 1., .3); o["seat"] = s
    s = R(1.375, 1, c3(.13, .145, .155), 42, .6, d=128*SS); [gauge(s, x, y, .075, r) for x in np.linspace(.14, 1.23, 6) for y in (.25, .47)]; [s.rect(x-.012, x+.012, .66, .74, .003, col=BARE*.6, dh=8.) for x in np.linspace(.1, 1.27, 20)]; s.rect(.45, .9, .80, .95, .02, col=c3(.05, .055, .06), dh=5.); finish(s, -1, .9, .8); o["desk"] = s
    s = R(.5, .5, c3(.06, .07, .08), 43, .35, d=128*SS); finish(s, 0., .6, 0.); fr = np.clip(1.1-np.minimum(np.minimum(s.U, .5-s.U), np.minimum(s.V, .5-s.V))/.1+.5*noise(s.h, s.w, 12*SS, 5, 3), 0, 1); s.C += (FROST*.7-s.C)*(fr*.5)[..., None]; o["glass"] = s
    s = R(.5, .5, c3(.16, .175, .185), 44, .5, d=128*SS); gauge(s, .25, .25, .2, r); finish(s, -1, .8, .8); o["dial"] = s
    L = 2032/64
    s = R(L, .25, c3(.20, .21, .215), 51, .6); [s.line(0, y, L, y, .02, col=k, a=.85, dh=j) for y, k, j in ((.03, BARE*.7, 3.), (.09, SOOT, -3.), (.14, PRIMER*.6, 1.), (.19, SOOT, -3.), (.23, BARE*.6, 3.))]; finish(s, 0., 1.4, 2.); n = noise(s.h, s.w, 40*SS, 6, 4); s.C += (SOOT*1.3-s.C)*np.clip(.45+.5*n, 0, .85)[..., None]; s.M += .3; o["edge"] = s
    s = R(L, .5, c3(.27, .295, .285), 52, .6); s.rect(0, L, .0, .07, dh=6., mul=1.15); s.rect(0, L, .43, .5, dh=6., mul=1.1); [s.disc(x, .25, .085, col=c3(.03, .03, .033), dh=-10.) for x in np.arange(.2, L, .42)]; [s.disc(x, .25, .10, .085, mul=1.35) for x in np.arange(.2, L, .42)]; [s.rivets(0, y, L, y, .12, .010) for y in (.035, .465)]; finish(s, -1, 1.2, 1.4); n = noise(s.h, s.w, 60*SS, 16, 4); s.C += (SOOT*1.3-s.C)*np.clip(.15+.55*n, 0, .8)[..., None]; s.C += (FROST-s.C)*(np.clip(noise(s.h, s.w, 50*SS, 17, 4)-.25, 0, 1)*.5)[..., None]; o["beam"] = s
    s = R(L, .25, BARE*.55, 53, .5); s.C *= (1-.5*((s.V-.09)/.16)**2)[..., None]; [s.rect(x, x+.05, 0, .25, col=BARE*.4, dh=5.) for x in np.arange(.3, L, .8)]; finish(s, -1, 1.2, 1.); s.M += .3; o["pipe"] = s
    s = R(L, .25, BARE*.52, 54, .42); s.line(0, .125, L, .125, .07, col=SOOT, a=.85, dh=-8.); [s.disc(x, .125, .055, col=SOOT, dh=-6.) for x in np.arange(.1, L, .22)]; finish(s, 0., 1.2, 1.4); s.M += .45; n = noise(s.h, s.w, 50*SS, 19, 4); s.C += (DIRT-s.C)*np.clip(.2+.5*n, 0, .7)[..., None]; o["rail"] = s
    s = R(L, 1.5, PAINT*.8, 55, .6); s.rect(0, L, .75, 1.5, col=c3(.16, .18, .165)); [s.rivets(x, 0, x, 1.5, .10, .010) for x in np.arange(.25, L, .55)]; [s.line(0, y, L, y, .02, col=SOOT, a=.7, dh=-2.) for y in (.4, 1.1)]; s.H += 6*noise(s.h, s.w, 40*SS, 23, 3); finish(s, 0., 1.4, 2.2, 1.3); n = noise(s.h, s.w, 70*SS, 24, 5); s.C += (SOOT-s.C)*np.clip(.35+.6*n, 0, .88)[..., None]; s.M += np.clip(-n, 0, .5); s.C += (FROST-s.C)*(np.clip(noise(s.h, s.w, 60*SS, 25, 5)*.9-.25, 0, 1)*.6)[..., None]; s.S[:] = np.clip(.5+.25*n, 0, 1); o["torn"] = s
    s = R(L, .75, c3(.14, .145, .14), 56, .95); [s.line(0, y, L, y, .06, col=c3(.22, .215, .18), dh=4., a=.8) for y in (.2, .55)]; [s.line(x, 0, x, .75, .06, col=c3(.21, .205, .175), dh=5., a=.8) for x in np.arange(.2, L, .3)]; finish(s, 0., 1.2, .2); o["canvas"] = s
    s = R(312/64, 312/64, PAINT*.7, 57); finish(s, 0.); o["belly"] = s; return o
def wing(top, w, h, u0, chord, span, seed, slats=True):
    """a wing's skin: x along the aircraft, v metres out from the root. Front edge at the left, moving parts at the back"""
    s = R(w, h, PAINT*(1. if top else 1.06), seed, .62, u0, 0.); r = s.r; f = lambda q: u0+.05+chord*q
    for q in (.13, .32, .52, .70): s.seam(f(q), 0, f(q), h, 2 if q in (.13, .70) else 1, .035)
    for i, v in enumerate(np.arange(.45, h, .62)): (s.seam(f(0), v, f(.70), v, 1, .035) if i % 2 else s.rivets(f(0), v, f(.70), v, .10, .0085)); s.H += 0
    for a, b in ((.3, span*.48), (span*.50, span*.96)): s.rect(f(.73), f(1.)+.2, a, b, .02, mul=.90, dh=1.5); s.frame(f(.73), f(1.)+.2, a, b, .022, .02, col=c3(.04, .042, .047), a=.92, dh=-5.); [s.rivets(f(.75), v, f(1.), v, .12, .008) for v in np.arange(a+.3, b, .45)]; [s.rect(f(.70), f(.78), v-.05, v+.05, .02, col=BARE*.55, metal=.6, dh=8.) for v in (a+.4, b-.4)]
    for q, v in ((.24, .9), (.24, 3.2), (.44, 2.0), (.60, 4.4), (.44, 5.6)):
        if v < span-.3: s.hatch(f(q)-.17, f(q)+.17, v-.25, v+.25, .12 if top else .16, tint=.93)
    for q, v in ((.38, 1.4), (.38, 4.0)):
        if v < span-.3: s.disc(f(q), v, .10, mul=.75, dh=1.); s.disc(f(q), v, .10, .085, col=c3(.42, .16, .10), a=.7); s.disc(f(q), v, .06, col=BARE*.75, metal=.6, dh=1.5); s.line(f(q)-.045, v, f(q)+.045, v, .014, col=SOOT, a=.9)
    if top: s.rect(f(.16), f(.62), span*.05, span*.09, col=c3(.13, .135, .14), a=.7, rough=.95)
    hx = [(f(q)-.17, f(q)+.17, v-.25, v+.25) for q, v in ((.24, .9), (.24, 3.2), (.44, 2.0), (.60, 4.4), (.44, 5.6)) if v < span-.3]; [rim(s, *x, .06, k, per=.15) for x, k in zip(hx, "YRYYR")]; bars(s, f(.685)-.02, f(.715), .3, span*.97, 1., .30); top and [bars(s, f(.16), f(.62), v-.05, v+.05, 1., .30) for v in (span*.05, span*.09)]
    for k in range(60): u, v = f(r.choice([.13, .32, .52, .70, .74])), r.uniform(0, h); L = r.uniform(.3, 1.4); W = s.win(u, u+L, v-.1, v+.1); q = (s.U[W]-u)/L; s.put(W, (np.exp(-((s.V[W]-v)/(.02+.03*q))**2)*np.clip(1-q, 0, 1)*(q >= 0)).astype(np.float32), col=DIRT if r.random() < .7 else c3(.23, .155, .10), a=r.uniform(.3, .65))          # oil and dirt blown back
    for k in range(14): u, v, q = r.uniform(u0, u0+w), r.uniform(0, h), r.uniform(.06, .25); W = s.win(u-q*2, u+q*2, v-q*2, v+q*2); s.H[W] -= r.uniform(2, 7)*np.exp(-((s.U[W]-u)/q)**2-((s.V[W]-v)/(q*.7))**2)
    finish(s, .4, 1.15, 1.2, .9, tone=1.1); n, b, m2 = noise(s.h, s.w, 26*SS, seed+5, 5), noise(s.h, s.w, 110*SS, seed+6, 4), tile(P46, s.h, s.w, .9, (seed*31, 9)); le = np.clip(1.1-(s.U-u0)/.22+.5*n, 0, 1); s.C += (BARE*.95-s.C)*(le*.75)[..., None]; s.M += le*.5
    d = np.clip(span-s.V, 0, 9); q = 1-d/np.clip(1.1+.7*b, .4, 3)+.25*n; fire = SM(q, .2, .6); br = SM(q, 0, .2)*(1-fire); s.C += (c3(.215, .135, .085)-s.C)*(br*.85)[..., None]; s.C += (c3(.03, .029, .03)-s.C)*(fire*.94)[..., None]; s.M *= 1-np.clip(fire+br, 0, 1); s.Q += (.94-s.Q)*fire          # burnt from its torn end
    ice = np.clip(((.62 if top else .08)+.36*b+.22*n+.17*m2-.42)*1.5, 0, 1)*(1-.88*np.clip(fire+br, 0, 1)); s.C += (FROST-s.C)*(ice*(.72 if top else .5))[..., None]; s.M *= 1-ice; s.Q += (.93-s.Q)*ice; s.S[:] = np.clip(.58+.22*b+.12*m2, 0, 1); s.cut = np.clip(fire*.85+br*.8, 0, 1); return s
def used(s, d, sw, upf, seed, along=True, reach=1.25, up=0., tone=1.1, dragged=False):
    """years, then the crash, then the cold. d = metres from the torn end, sw = where it was dragged (0..1), upf = where rime sits (0..1), along = dragged along u"""
    finish(s, up, 1.15, 1.2, 1., tone); b, n = noise(s.h, s.w, 110*SS, seed+1, 4), noise(s.h, s.w, 26*SS, seed+2, 5); a_, b_ = (s.h, s.w) if along else (s.w, s.h); g_ = np.random.default_rng(seed+3)
    q = G(g_.normal(size=(a_, int(b_/(90*SS))+4)).astype(np.float32), (1.1*SS, .8)); q /= q.std(); y, x = np.mgrid[0:a_, 0:b_].astype(np.float32); ln = map_coordinates(q, [y, x/(90*SS)+1], order=1); q = G(ln, (8*SS, 0)); q /= q.std(); ln, q = (ln, q) if along else (ln.T, q.T)
    if dragged: m = scrape(s, np.clip(sw*1.55, 0, 1), seed+5) if along else scrape(Turned(s), np.clip(sw*1.55, 0, 1).T, seed+5).T
    else:
        m = np.clip((sw*1.8+.34*q+.22*ln+.2*n-.80)*2.4, 0, 1)*np.clip(sw*4, 0, 1); s.C += (PRIMER*.55-s.C)*(np.clip(m*4, 0, 1)*(1-m)*.75)[..., None]; s.C += (c3(.555, .575, .595)*(.90+.17*np.clip(q, -1.6, 1.4)+.20*np.clip(ln, -2, 1.5))[..., None]-s.C)*(m*.93)[..., None]; s.M += (.55-s.M)*m; s.Q += (.46-s.Q)*m; gr = np.clip(-ln*1.2-q*.5-.75, 0, 1)*np.clip(sw*3, 0, 1); s.C += (DIRT*.7-s.C)*(gr*.85)[..., None]
    k = 1-d/np.clip(reach*(1+.5*b), .35, 9)+.25*n; fire = SM(k, .2, .6); br = SM(k, 0, .2)*(1-fire); s.C += (c3(.215, .135, .085)-s.C)*(br*.85)[..., None]; s.C += (c3(.03, .029, .03)-s.C)*(fire*.94)[..., None]; f = np.clip(fire+br, 0, 1); s.M *= 1-f; s.Q += (.94-s.Q)*f; e = np.clip(1.2-d/.06+.5*n, 0, 1); s.C += (BARE-s.C)*(e*.7)[..., None]; s.M += (.6-s.M)*e
    ice = np.clip((.62*upf+.36*b+.22*n+.17*tile(P46, s.h, s.w, .9, (seed*31, 9))-.42)*1.5, 0, 1)*(1-.88*f)*(1-.8*m); s.C += (FROST-s.C)*(ice*.70)[..., None]; s.M *= 1-ice; s.Q += (.93-s.Q)*ice; s.S[:] = np.clip(.58+.22*b, 0, 1); s.cut = np.maximum.reduce([m, f*.85, e]); return s
def tiny():
    """the four small pieces that are not hull: the engine's cowl, the propeller, the fin, the end of a wing"""
    o = {}; K = c3(.04, .042, .047)
    # ENGINE: x from the front lip, v round it from the bottom. The cowl opens on long hinges; gills let the hot air out; two pipes breathe down each side; its back end tore off the wing
    s = R(440/64, 496/64, PAINT, 71); r = s.r; W = 7.52; [s.rect(a, b, 0, 8, mul=1+r.normal()*.07) for a, b in ((0, .78), (.78, 1.2), (1.4, 2.85), (2.85, 4.3), (4.5, 4.94), (4.94, 6.76))]; [s.seam(x, 0, x, 7.75, 2 if x in (.78, 4.94) else 1, .04) for x in (.78, 2.85, 4.94, 5.85)]; [s.rivets(x, 0, x, 7.75, .10, .009) for x in (.42, 1.12, 1.48, 2.1, 3.5, 4.22, 4.58, 5.4, 6.3)]
    for v in (.95, 2.36, 3.75, 4.78, 6.17, 7.56): s.seam(.78, v, 6.76, v, 1, .035); [s.rect(x-.09, x+.09, v-.03, v+.03, .008, col=BARE*.6, metal=.6, dh=5.) for x in (1.65, 2.5, 3.1, 4.0)]
    for v in (1.9, 2.85, 5.7, 6.6): [s.hatch(a, b, v-.24, v+.24, .05, latch=2, tint=.92) for a, b in ((1.62, 2.45),)] if v in (2.85, 5.7) else [s.hatch(3.15, 3.75, v-.22, v+.22, .05, latch=1, tint=1.06)]
    for v in np.arange(.12, 7.6, .235): s.rect(4.60, 4.90, v+.02, v+.215, .015, mul=.86, dh=4.); s.rect(4.86, 4.92, v+.02, v+.215, .005, col=SOOT, a=.95, dh=-9.)          # the gills, half open
    for v in (1.45, 6.1):                                                  # breathing pipes, and years of smoke behind them
        for x in (3.05, 3.6): s.disc(x, v, .115, .085, col=c3(.30, .20, .14), dh=12., metal=.5); s.disc(x, v, .085, col=c3(.02, .02, .02), dh=-14.)
        G_ = s.win(3.1, 6.7, v-.7, v+.7); f = np.clip((s.U[G_]-3.05)/3.6, 0, 1); s.put(G_, (np.exp(-((s.V[G_]-v)/(.10+.42*f))**2)*(1-.75*f)*np.clip(.9+.35*noise(*f.shape, 40*SS, int(v*9), 4), 0, 1)).astype(np.float32), col=SOOT*1.2, a=.8, rough=.9)
    s.disc(2.3, 4.27, .09, .075, col=c3(.42, .16, .10), a=.8); s.disc(2.3, 4.27, .06, col=BARE*.7, metal=.6, dh=2.); s.rect(.02, .20, 0, 8, col=c3(.44, .14, .09), a=.0)
    bars(s, .84, 1.10, 0, 7.75, 1., .32); [rim(s, 1.60, 2.47, v-.26, v+.26, .08, "Y") for v in (2.85, 5.7)]; [rim(s, 3.13, 3.77, v-.24, v+.24, .08, "R") for v in (1.9, 6.6)]          # the propeller's plane, and the covers behind it
    for k in range(90): u, v, L = r.uniform(.7, 5.4), r.choice([.95, 2.36, 6.17, 7.56, .45, 1.9, 6.6]), r.uniform(.4, 2.2); G_ = s.win(u, u+L, v-.15, v+.15); f = (s.U[G_]-u)/L; s.put(G_, (np.exp(-((s.V[G_]-v)/(.02+.05*f))**2)*np.clip(1-f, 0, 1)*(f >= 0)).astype(np.float32), col=DIRT*.8 if r.random() < .8 else c3(.23, .155, .10), a=r.uniform(.4, .75), rough=.4)
    for k in range(16): u, v, q = r.uniform(.2, 6), r.uniform(0, 7.5), r.uniform(.08, .3); G_ = s.win(u-q*2, u+q*2, v-q*2, v+q*2); s.H[G_] -= r.uniform(3, 9)*np.exp(-((s.U[G_]-u)/q)**2-((s.V[G_]-v)/(q*.7))**2)
    ro = lambda v0: np.minimum(abs(s.V-v0), W+.12-abs(s.V-v0)); low = SM(-ro(.456), -2.0, -.5)*np.clip(1.25-.10*s.U, 0, 1); upf = SM(-ro(4.27), -2.1, -.7)*.95; le = np.clip(1.15-s.U/.20+.4*noise(s.h, s.w, 20*SS, 9, 4), 0, 1); used(s, np.clip(6.8-s.U, 0, 9), low, upf, 171, True, 2.1, dragged=True, up=np.where(abs(s.V-4.27) < 9, np.where(s.V < 4.27, 1., -1.), 1.)); s.C += (BARE*.85-s.C)*(le*.7)[..., None]; s.M += le*.4; o["eng"] = s
    s = R(104/64, 104/64, c3(.10, .105, .115), 72); [s.disc(.8125, .8125, q, q-.03, col=c3(.20, .215, .22), dh=6.) for q in (.72, .52)]; [s.line(.8125+.2*math.cos(q), .8125+.2*math.sin(q), .8125+.72*math.cos(q), .8125+.72*math.sin(q), .035, col=c3(.17, .18, .185), dh=8.) for q in np.linspace(0, 6.283, 19)]; finish(s, -1, 1., 1.); o["engF"] = s          # the dark mouth behind the hub
    s = R(104/64, 104/64, c3(.15, .155, .16), 73); s.disc(.8125, .8125, .74, .68, col=BARE*.5, dh=8., metal=.5); [s.fast(.8125+.71*math.cos(q), .8125+.71*math.sin(q)) for q in np.linspace(0, 6.283, 25)]; [s.disc(.8125+x, .8125+y, q, col=c3(.03, .03, .032), dh=-14.) for x, y, q in ((-.3, -.25, .14), (.28, -.3, .1), (.1, .3, .17), (-.35, .25, .08))]; [s.line(.8125+a, .8125+b, .8125+c_, .8125+d, .045, col=k_, dh=14.) for a, b, c_, d, k_ in ((-.5, .4, .4, -.45, BARE*.45), (-.2, -.55, .1, .5, c3(.30, .15, .10)), (.55, .2, -.4, .05, c3(.06, .06, .065)))]; finish(s, -1, 1.2, 1.4); n = noise(s.h, s.w, 40*SS, 74, 4); f = np.clip(.55+.5*n, 0, .9); s.C += (SOOT-s.C)*f[..., None]; s.M *= 1-f; o["engB"] = s
    # PROPELLER: front of a blade above, back below; u from the hub to the tip. Bare worn front edge, a rubber boot at the root, a dull yellow end
    s = R(214/64, 112/64, c3(.185, .20, .215), 75, .5); r = s.r
    for v0 in (.03, .90):
        s.rect(0, 1.25, v0+.0, v0+.20, .02, col=c3(.075, .078, .082), dh=3., rough=.85); [s.line(0, v0+q, 1.2, v0+q, .010, col=c3(.12, .12, .125), dh=2.) for q in (.05, .10, .15)]; s.rect(2.72, 2.95, v0-.03, v0+.85, col=c3(.50, .41, .16), a=.85, rough=.7); s.rect(0, .16, v0-.03, v0+.85, col=BARE*.5, metal=.6, dh=4.); s.rivets(.08, v0+.05, .08, v0+.75, .1, .012); s.seam(.42, v0, .42, v0+.8, 1, .04)
    vv = np.where(s.V < .88, s.V-.03, s.V-.90); used(s, np.full(s.V.shape, 9., np.float32), SM(s.U, 2.0, 3.3)*.75, np.full(s.V.shape, .30, np.float32), 175, False); le = np.clip(1.1-vv/.13+.45*noise(s.h, s.w, 14*SS, 76, 4), 0, 1)*SM(s.U, .9, 1.7); s.C += (BARE*1.02-s.C)*(le*.75)[..., None]; s.M += le*.5; o["prop"] = s
    s = R(214/64, 84/64, c3(.20, .215, .23), 77, .5); r = s.r; s.seam(0, .42, 3.4, .42, 1); s.seam(0, .95, 3.4, .95, 2, .04); [s.disc(x, .72, .17, .13, col=BARE*.5, metal=.6, dh=6.) for x in np.arange(.4, 3.3, .77)]; [s.fast(x, .15) for x in np.arange(.1, 3.3, .2)]; [s.streak(r.uniform(0, 3.3), r.uniform(.5, .8), .5, 1, .06, a=.7) for _ in range(16)]; used(s, np.full(s.V.shape, 9., np.float32), SM(-s.V, -.45, 0)*.8, np.full(s.V.shape, .35, np.float32), 177, False); o["hub"] = s
    # FIN: x by height, both sides on one picture. Rudder and its small tab behind; it broke off at the foot
    s = R(474/64, 480/64, PAINT, 78); r = s.r; Zf = 7.42-s.V; fx = lambda q, z: 4.03*z/7.15+(6.5-3.4*z/7.15)*q; vz = lambda z: 7.42-z; ln = lambda q, z0, z1, **k: s.seam(fx(q, z0), vz(z0), fx(q, z1), vz(z1), k.get("rows", 1), .035)
    [ln(q, 0, 7.15, rows=2 if q in (.12, .62) else 1) for q in (.12, .30, .46, .62)]; [s.seam(fx(0, z), vz(z), fx(.62, z), vz(z), 1, .035) if i % 2 else s.rivets(fx(0, z), vz(z), fx(.62, z), vz(z), .10, .009) for i, z in enumerate(np.arange(.55, 7.1, .55))]
    s.line(fx(.66, .5), vz(.5), fx(.66, 6.7), vz(6.7), .035, col=K, a=.95, dh=-7.); [s.line(fx(.66, z), vz(z), fx(1.02, z), vz(z), .03, col=K, a=.9, dh=-5.) for z in (.5, 6.7)]; [s.rivets(fx(.68, z), vz(z), fx(.98, z), vz(z), .11, .008) for z in np.arange(.9, 6.6, .42)]; [s.rect(fx(.66, z)-.14, fx(.66, z)+.14, vz(z)-.06, vz(z)+.06, .02, col=BARE*.55, metal=.6, dh=9.) for z in (1.0, 2.9, 4.8, 6.3)]
    [s.line(fx(.88, a), vz(a), fx(.88, b), vz(b), .022, col=K, a=.9, dh=-4.) for a, b in ((1.2, 3.4),)]; [s.line(fx(.88, z), vz(z), fx(1.02, z), vz(z), .022, col=K, a=.9) for z in (1.2, 3.4)]; [s.hatch(fx(q, z)-.2, fx(q, z)+.2, vz(z)-.27, vz(z)+.27, .08, latch=1, tint=.93) for q, z in ((.38, 1.4), (.2, 2.8), (.52, 3.9), (.38, 5.6))]
    wn = np.clip(1.05+.42*tile(P46, s.h, s.w, 1.1)+.35*noise(s.h, s.w, 14*SS, 77, 3)+.25*noise(s.h, s.w, 90*SS, 78, 2), 0, 1); A_ = np.index_exp[:, :]; s.put(A_, ((Zf > 4.45)*(Zf < 5.05)).astype(np.float32)*wn, col=PAINT*1.15, a=.62, rough=.8); s.put(A_, ((Zf > 5.10)*(Zf < 5.19)).astype(np.float32)*wn, col=BLK*1.6, a=.85, rough=.7); coat(s, 0, 7.5, vz(4.95), vz(4.57), UNIT); [rim(s, fx(q, z)-.22, fx(q, z)+.22, vz(z)-.29, vz(z)+.29, .07, "Y", per=.17) for q, z in ((.38, 1.4), (.2, 2.8), (.52, 3.9), (.38, 5.6))]; bars(s, 0, 7.5, vz(6.7), vz(.5), 1., .30, None) if 0 else coat(s, 0, 7.5, vz(6.7), vz(.5), YEL, 1., lambda u, v: ((abs(u-fx(.625, 7.42-v)) < .07)*(abs(7.42-v-4.75) > .55)*(((u+v)/.30) % 1 < .5)).astype(np.float32)); coat(s, 0, 7.5, vz(6.7), vz(.5), BLK, 1., lambda u, v: ((abs(u-fx(.625, 7.42-v)) < .07)*(abs(7.42-v-4.75) > .55)*(((u+v)/.30) % 1 >= .5)).astype(np.float32), None, .8)          # the hull's own pale band and red line
    [s.streak(fx(q, z), vz(z), r.uniform(.5, 1.5), 1, r.uniform(.02, .06), a=.65, side=r.uniform(.05, .3)) for q, z in zip(r.choice([.12, .3, .46, .66, .66, .88], 60), r.uniform(1, 7, 60))]; le = np.clip(1.1-(s.U-fx(0, Zf))/.16+.5*noise(s.h, s.w, 24*SS, 79, 4), 0, 1); used(s, np.clip(Zf-.0, 0, 9), SM(-(Zf-.18*s.U), -2.2, -.9)*.55+SM(-(s.U-fx(0, Zf)), -.75, 0)*.62*SM(-Zf, -5.5, -2.), .18+.32*SM(Zf, 4.5, 7.2)+.25*SM(-(s.U-fx(0, Zf)), -1.6, -.2), 178, True, 1.35, up=1., dragged=True); s.C += (BARE*.9-s.C)*(le*.7)[..., None]; s.M += le*.4; o["fin"] = s
    # WING END: x from the front edge, v from the torn end out to the whole tip. The moving part hangs on its hinges at the back
    for top in (True, False):
        s = R(330/64, 480/64, PAINT*(1. if top else 1.06), 80+top); r = s.r; fx = lambda q, v: .55*v/7.4+(4.9-1.4*v/7.4)*q; ln = lambda q, a, b, rows=1: s.seam(fx(q, a), a, fx(q, b), b, rows, .035)
        [ln(q, 0, 7.4, 2 if q in (.13, .66) else 1) for q in (.13, .32, .50, .66)]; [s.seam(fx(0, v), v, fx(.66, v), v, 1, .035) if i % 2 else s.rivets(fx(0, v), v, fx(.66, v), v, .10, .009) for i, v in enumerate(np.arange(.5, 7.4, .6))]
        s.line(fx(.72, 0), 0, fx(.72, 7.0), 7.0, .035, col=K, a=.95, dh=-7.); [s.line(fx(.72, v), v, fx(1.05, v), v, .03, col=K, a=.9, dh=-5.) for v in (1.55, 5.65, 7.0)]; [s.rivets(fx(.74, v), v, fx(1., v), v, .12, .008) for v in np.arange(.3, 7, .45)]; [s.rect(fx(.72, v)-.14, fx(.72, v)+.14, v-.06, v+.06, .02, col=BARE*.55, metal=.6, dh=9.) for v in (.9, 2.2, 3.6, 5.0, 6.3)]
        [s.hatch(fx(q, v)-.18, fx(q, v)+.18, v-.26, v+.26, .12, latch=0 if top else 1, tint=.92) for q, v in ((.23, 1.7), (.41, 3.0), (.23, 4.6), (.41, 6.1))]; s.disc(fx(.41, 1.6), 1.6, .10, .085, col=c3(.42, .16, .10), a=.8); s.disc(fx(.41, 1.6), 1.6, .06, col=BARE*.75, metal=.6, dh=2.); s.rect(0, 5.2, 6.35, 6.75, col=PAINT*1.15, a=.42, rough=.8); s.rect(0, 5.2, 6.80, 6.88, col=BLK*1.6, a=.62); bars(s, 0, 5.2, 6.35, 6.75, 1., .44); [rim(s, fx(q, v)-.20, fx(q, v)+.20, v-.28, v+.28, .07, k, per=.17) for (q, v), k in zip(((.23, 1.7), (.41, 3.0), (.23, 4.6)), "YRR")]; top or [coat(s, 0, 5.2, 3.55, 3.95, q, 1., lambda u, v, i=i: ((u < fx(.70, 3.7))*((((u+v)/.44) % 1 < .5) == (i == 0))).astype(np.float32), None, .9) for i, q in enumerate((YEL, BLK))]; coat(s, 0, 5.2, 5.66, 5.98, UNIT, 1., lambda u, v: (u < fx(.70, 5.8)).astype(np.float32))
        for k in range(70): u, v, L = fx(r.choice([.13, .32, .50, .66, .72]), 3.), r.uniform(0, 7.3), r.uniform(.3, 1.6); G_ = s.win(u, u+L, v-.1, v+.1); f = (s.U[G_]-u)/L; s.put(G_, (np.exp(-((s.V[G_]-v)/(.02+.03*f))**2)*np.clip(1-f, 0, 1)*(f >= 0)).astype(np.float32), col=DIRT if r.random() < .7 else c3(.23, .155, .10), a=r.uniform(.3, .65))
        le = np.clip(1.1-(s.U-fx(0, s.V))/.20+.5*noise(s.h, s.w, 24*SS, 83, 4), 0, 1); used(s, np.clip(s.V, 0, 9), (.12 if top else 1.)*SM(s.V, 4.9, 6.9)*.95, np.full(s.V.shape, .62 if top else .06, np.float32), 180+top, False, 1.7, up=.4, dragged=not top); s.C += (BARE*.95-s.C)*(le*.7)[..., None]; s.M += le*.4; o["wingT" if top else "wingU"] = s
    s = R(96/64, 264/64, PAINT*.82, 84); [s.seam(0, v, 1.5, v, 1, .035) for v in (.7, 2.05, 3.4)]; [s.rivets(.05, v, 1.4, v, .1, .009) for v in np.arange(.35, 4, .34)]; s.seam(.28, 0, .28, 4.1, 2, .035); used(s, np.full(s.V.shape, 9., np.float32), SM(s.U, .8, 1.5)*.7, np.full(s.V.shape, .4, np.float32), 184, False, dragged=True); o["flap"] = s
    return o
def more():
    """the parts only one hull has"""
    if WHO == "mid":
        s = R(700/64, 190/64, PAINT*.92, 61, .62, 3.5, 0.); r = s.r; [s.seam(x, 0, x, 3, 1 if k % 2 else 2, .04) for k, x in enumerate((4.3, 5.0, 6.2, 7.4, 8.6, 9.8, 11.0, 12.2, 13.3))]; [s.seam(3.5, v, 14.5, v, 1, .035) for v in (.70, 1.27, 2.0)]; [s.hatch(a, b, 1.42, 1.9, .06, latch=2, tint=.92) for a, b in ((5.2, 6.0), (7.6, 8.4), (10.0, 10.8))]; s.hatch(8.8, 9.6, .12, .6, .06, latch=1); [s.disc(x, .4, .09, col=BARE*.6, metal=.6, dh=2.) for x in (6.6, 11.6)]
        [rim(s, a-.02, b+.02, 1.40, 1.92, .08, k) for (a, b), k in zip(((5.2, 6.0), (7.6, 8.4), (10.0, 10.8)), "YRY")]; rim(s, 8.78, 9.62, .10, .62, .08, "Y")
        [s.streak(x, 1.3, r.uniform(.4, 1.3), 1, r.uniform(.02, .06), a=.6) for x in r.uniform(3.8, 14.2, 40)]; finish(s, 1, 1.2, 1.4, 1.); b, n = noise(s.h, s.w, 120*SS, 71, 5), noise(s.h, s.w, 30*SS, 72, 5); q = G(rng.normal(size=(int(s.h/80)+4, s.w)).astype(np.float32), (.8, 1.3*SS)); q /= q.std(); y, x = np.mgrid[0:s.h, 0:s.w].astype(np.float32); ln = map_coordinates(q, [y/80+1, x], order=1); q = G(ln, (0, 9*SS)); q /= q.std()
        m = scrape(s, SM(s.V+.35*b, .75, 1.9), 171)          # it slid on this side
        ice = np.clip((.75*SM(-s.V, -1.3, -.5)+.36*b+.2*n-.32)*1.5, 0, 1)*(1-.8*m); s.C += (FROST-s.C)*(ice*.72)[..., None]; s.M *= 1-ice; s.Q += (.93-s.Q)*ice; s.S[:] = np.clip(.58+.22*b, 0, 1); s.cut = m; return dict(wingT=wing(True, 368/64, 520/64, 5.6, 5.6, 7.75, 62), wingU=wing(False, 368/64, 520/64, 5.6, 5.6, 7.75, 63), float=s)
    if WHO == "small": return tiny()
    if WHO != "tail": return {}
    s = R(432/64, 200/64, PAINT, 64, .62, 7.8, 0.); r = s.r; k = lambda v: 8.0+(3.0-v)*.55; [s.seam(k(3.0)+g, 3.0, k(0)+g, 0, 2 if g == .7 else 1, .035) for g in (.7, 2.0, 3.3, 4.3)]; [s.seam(7.8, v, 14.6, v, 1, .035) for v in (.75, 1.55, 2.35)]; s.line(k(3.)+4.42, 3., k(0)+4.42, 0, .03, col=c3(.04, .042, .047), a=.95, dh=-6.); [s.rect(k(v)+4.3, k(v)+4.55, v-.06, v+.06, .02, col=BARE*.55, metal=.6, dh=8.) for v in (.9, 1.7, 2.5)]; s.hatch(10.4, 11.1, 1.7, 2.2, .08, latch=1); s.hatch(11.9, 12.4, 1.0, 1.4, .08, latch=1)
    rim(s, 10.38, 11.12, 1.68, 2.22, .08, "Y"); rim(s, 11.88, 12.42, .98, 1.42, .07, "R")
    s.rect(7.8, 14.6, 2.62, 2.95, mul=.8, dh=3.); [s.rivets(7.8, v, 14.6, v, .10, .014) for v in (2.68, 2.89)]; [s.streak(x, r.choice([.75, 1.55, 2.35]), r.uniform(.3, .9), 1, r.uniform(.02, .05), a=.6, side=.15) for x in r.uniform(8, 14, 36)]; finish(s, 1, 1.15, 1.2, 1., 1.1); b, n = noise(s.h, s.w, 110*SS, 81, 4), noise(s.h, s.w, 26*SS, 82, 5); q = 1-np.clip(s.V-.35, 0, 9)/np.clip(1.25+.7*b, .4, 3)+.25*n; fire = SM(q, .2, .6); br = SM(q, 0, .2)*(1-fire); s.C += (c3(.215, .135, .085)-s.C)*(br*.85)[..., None]; s.C += (c3(.03, .029, .03)-s.C)*(fire*.94)[..., None]; s.M *= 1-np.clip(fire+br, 0, 1); ice = np.clip((.30+.38*b+.24*n+.17*tile(P46, s.h, s.w, .9)-.28+.2*SM(-s.U, -9.5, -8))*1.5, 0, 1)*(1-.88*np.clip(fire+br, 0, 1)); s.C += (FROST-s.C)*(ice*.7)[..., None]; s.M *= 1-ice; s.Q += (.93-s.Q)*ice; s.S[:] = np.clip(.55+.2*b, 0, 1); s.cut = np.clip(fire*.8+br*.7, 0, 1)
    w, h = 176/64, 236/64; e = R(w, h, PAINT*.8, 65); e.disc(w/2, h*.45, .62, col=c3(.05, .05, .052), dh=-20.); e.disc(w/2, h*.45, .72, .62, col=BARE*.6, metal=.6, dh=8.); [e.fast(w/2+.67*math.cos(q), h*.45+.67*math.sin(q)) for q in np.arange(0, 6.2, .5)]; [e.line(w/2-.6, h*.45+y, w/2+.6, h*.45+y, .03, col=BARE*.4, dh=10.) for y in (-.3, 0, .3)]; [e.seam(0, v, w, v, 1) for v in (.6, 2.7)]; e.streak(w/2, h*.45+.6, 1.2, 1, .3, col=SOOT, a=.8); finish(e, -1, 1.2, 1.4); n = noise(e.h, e.w, 60*SS, 83, 5); ice = np.clip(.6*n, 0, 1); e.C += (FROST-e.C)*(ice*.6)[..., None]; e.S[:] = .5          # the small engine's breath hole at the very end
    return dict(wingT=wing(True, 248/64, 452/64, 10.25, 3.8, 9., 66), wingU=wing(False, 248/64, 452/64, 10.25, 3.8, 9., 67), fin=s, cap=e)
if __name__ == "__main__":
    N = 2048*SS; NH = N//2 if WHO == "small" else N; C = np.zeros((NH, N, 3), np.float32)+.16; H = np.zeros((NH, N), np.float32); M = np.zeros((NH, N), np.float32); Q = np.full((NH, N), .7, np.float32); S = np.zeros((NH, N), np.float32); NX = np.zeros((NH, N, 2), np.float32)
    X = dict(out=outside(), inn=inside(), floor=floor(), **{"wall"+k: wall(k) for k in "ABC" if "wall"+k in A}, **small()); X.update(more()); X = {k: s for k, s in X.items() if k in A}; [show(s) for s in X.values()]
    for k in J["rot"]: s = X[k]; s.C, s.H, s.M, s.Q, s.S = s.C.transpose(1, 0, 2), s.H.T, s.M.T, s.Q.T, s.S.T; s.h, s.w = s.w, s.h
    for k, s in X.items():
        x, y, w, h = [q*SS for q in A[k]]; f = (lambda q: q[:h, :w]); g = [f(s.C*(1+(c3(.84, .94, 1.18)-1)*np.clip(1.6-2.6*s.C.mean(2), 0, 1)[..., None]) if k in ('inn', 'floor', 'wallA', 'wallB', 'crate', 'crate2') else s.C), f(s.H), f(s.M*(.45 if k in ('inn', 'floor', 'wallA', 'wallB') else .7)), f(s.Q), f(s.S)]; hh, ww = g[1].shape; hs = G(s.H, .55*SS)[:h, :w]; ny, nx = np.gradient(hs*s.d/1000.); kk = 1.35 if k in ('inn', 'wallA', 'wallB', 'floor') else 1.8
        nrm = np.stack([-nx*kk, ny*kk], 2)
        pad = 7*SS; e = lambda q: np.pad(q, ((pad, pad), (pad, pad))+(((0, 0),) if q.ndim == 3 else ()), mode="edge"); Y, Xx = slice(y-pad, y+hh+pad), slice(x-pad, x+ww+pad); C[Y, Xx], M[Y, Xx], Q[Y, Xx], S[Y, Xx], NX[Y, Xx] = e(g[0]), e(g[2]), e(g[3]), e(g[4]), e(nrm)
        lg = np.clip((g[1]-G(g[1], 6*SS))*.1, 0, 1); H[Y, Xx] = e(lg)
    dn = lambda q: q.reshape(NH//SS, SS, 2048, SS, -1).mean((1, 3)); C, M, Q, S, H, NX = [dn(q) for q in (C.clip(0, 1)**2.2, M, Q, S, H, NX)]; C = C**(1/2.2)
    o = HV+"/tex/"; NM = WHO.title(); im = lambda a: Image.fromarray((np.clip(a, 0, 1)*255+.5).astype(np.uint8)); im(C).save(o+NM+"_colour.png"); z = 1/np.sqrt(1+(NX**2).sum(2)); im(np.dstack([NX[..., 0]*z*.5+.5, NX[..., 1]*z*.5+.5, z*.5+.5])).save(o+NM+"_normal.png"); im(np.dstack([M[..., 0].clip(0, 1), H[..., 0], S[..., 0], 1-Q[..., 0]])).save(o+NM+"_mask.png"); print("done", [round(float(q), 3) for q in C.reshape(-1, 3).mean(0)])
