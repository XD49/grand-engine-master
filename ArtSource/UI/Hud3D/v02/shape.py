# ART-HUD-1 v02: salvaged hardware.  A piece is real relief in screen pixels (1 unit = 1 px of 1920 x 1080), 4 samples per px, plus colour, metal, rough.
# Every mark has a cause: paint goes at edges, bolts and hits; rust starts where paint is gone and runs down; oil comes out of bolts; water comes out of ice; soot rises from a hot opening; hands polish.
# Paint, bare steel, rust and stencil colours are taken from the crash field locker (ArtSource/Props/CrashField/v03_frontier/tex/CF_Locker_Standing_A.png).
import numpy as np, os
from PIL import Image, ImageDraw, ImageFont
from scipy import ndimage as ND
from scipy.spatial import cKDTree
Q = 4; HERE = os.path.dirname(os.path.abspath(__file__)); MM = HERE+"/../../../Materials/MaterialMakerTrial/v2_frontier/512/IndustrialSheet_Dry_"; FONT = HERE+"/../../../../reports/ui/ui-ammo-2/_fonts/B612-Bold.ttf"
PAINT, STEEL, RUST, RUSTY, STENCIL = (80, 83, 82), (52, 55, 62), (76, 48, 36), (60, 45, 39), (172, 170, 158)
lin = lambda v: np.where(np.asarray(v, float)/255 > .04045, ((np.asarray(v, float)/255+.055)/1.055)**2.4, np.asarray(v, float)/255/12.92)
def noise(sh, s, seed): r = np.random.default_rng(seed); g = r.random((int(sh[0]/s)+4, int(sh[1]/s)+4)); return ND.zoom(g, s, order=3)[:sh[0], :sh[1]]
def fbm(sh, s, seed, o=3): return sum(noise(sh, max(1.01, s/2**i), seed+i*31)*.5**i for i in range(o))/sum(.5**i for i in range(o))
clip = lambda a: np.clip(a, 0, 1)
class Piece:
    def __init__(s, w, h, pad=16, seed=1):
        s.w, s.h, s.pad, s.seed = w, h, pad, seed; s.sh = ((h+2*pad)*Q, (w+2*pad)*Q); y, x = np.mgrid[0:s.sh[0], 0:s.sh[1]]; s.X, s.Y = (x+.5)/Q-pad, (y+.5)/Q-pad; z = lambda: np.zeros(s.sh)
        s.H = np.full(s.sh, -1.); s.bare, s.dark, s.shield, s.hit, s.oilsrc, s.rustsrc, s.sootsrc, s.rub, s.mark, s.black, s.scr, s.scrR, s.cu, s.grim, s.drip = [z() for _ in range(15)]; s.see = np.ones(s.sh); s.glass = np.zeros(s.sh, bool); s.noice = np.zeros(s.sh, bool); s.quiet = np.ones(s.sh); s.nb = 0; s.rng = np.random.default_rng(seed*7+1); s.bv = .5+.95*fbm(s.sh, 70, seed+900, 2); s.win = []; s.iced = z()
    def rb(s, x, y, w, h, r=3): qx = np.abs(s.X-x-w/2)-w/2+r; qy = np.abs(s.Y-y-h/2)-h/2+r; return np.hypot(np.maximum(qx, 0), np.maximum(qy, 0))+np.minimum(np.maximum(qx, qy), 0)-r
    def cb(s, x, y, w, h, c=5): return np.maximum(s.rb(x, y, w, h, .01), (np.abs(s.X-x-w/2)+np.abs(s.Y-y-h/2)-(w+h)/2+c)*.7071)
    def up(s, d, z, ch=2.): c = ch*s.bv; s.H = np.where(d < 0, np.maximum(s.H, z-np.clip(c+d, 0, c)), s.H)                      # hand-ground bevel: its width wanders
    def tube(s, d, z, r): s.H = np.where(np.abs(d) < r, np.maximum(s.H, z+np.sqrt(np.maximum(r*r-d*d, 0))-r), s.H)
    def cut(s, d, z, ch=1.5, dark=.0): s.H = np.where(d < 0, np.minimum(s.H, z+np.clip(ch+d, 0, ch)*1.6), s.H); s.dark = np.maximum(s.dark, (d < -.5)*dark)
    def settle(s, x, y, w, h, k=1.):                                     # dirt lies where nobody wipes: banked along the bottom, in the corners, along the walls. Dirty water comes off the top lip
        d = s.rb(x, y, w, h, 2); m = d < 0; cx = np.minimum(np.abs(s.X-x), np.abs(s.X-x-w)); cy = np.minimum(np.abs(s.Y-y), np.abs(s.Y-y-h)); R = min(w, h); n = fbm(s.sh, 14, s.seed+610, 3); b = fbm(s.sh, 60, s.seed+611, 2)
        g = np.maximum.reduce([clip(1-(y+h-s.Y)/(R*(.16+.5*b)))*1.05, clip(1-np.hypot(cx, cy)/(R*.42))*1.1, clip(1+d/(R*.13))*.85]); st = fbm(s.sh, 34, s.seed+613, 4); g = np.maximum(g, clip((st-.40)*3.2)*.62)   # old stains across the open plate
        s.grim = np.maximum(s.grim, m*clip((g+(n-.5)*.8*(g > .02))*1.25)*k); s.drip = np.maximum(s.drip, (m & (s.Y-y < 2.5))*clip((fbm(s.sh, 9, s.seed+612, 2)-.42)*4)*k)
    def lip(s, d, w=2., hgt=1.2): s.H = np.where((d >= 0) & (d < w), s.H+hgt*np.clip(np.minimum(d, w-d)/(w*.3), 0, 1), s.H)
    def box(s, x, y, r): a = [int(v) for v in ((y-r+s.pad)*Q, (y+r+s.pad)*Q+1, (x-r+s.pad)*Q, (x+r+s.pad)*Q+1)]; return np.s_[max(a[0], 0):max(a[1], 1), max(a[2], 0):max(a[3], 1)]
    def calm(s, x, y, w, h, k=.2, soft=4): s.quiet = np.minimum(s.quiet, k+(1-k)*clip((s.rb(x, y, w, h, 4)+soft)/soft))                 # numbers and item pictures sit here: grime stays off
    def bolt(s, x, y, r=4., hgt=2.6, washer=True, kind=None):          # hex, slot (round head, one cut), rivet, allen (cap with a hole), gone (only the hole is left)
        s.nb += 1; g = s.rng; kind = kind or ("hex", "slot", "rivet", "hex", "allen")[int(g.integers(0, 5))]; k = s.box(x, y, r*2.6)
        if s.H[k].size == 0: return
        X, Y, H = s.X[k]-x, s.Y[k]-y, s.H[k]; d = np.hypot(X, Y); ri = H[(np.abs(d-r*1.5) < .7) & (H > 0)]; base = float(np.median(ri)) if ri.size else 8.; a = g.uniform(0, 3.1); w = r*1.42
        if kind == "gone": H = np.where(d < r*.62, np.minimum(H, .6), H); s.black[k] = np.maximum(s.black[k], (d < r*.6)*.9); H = np.where((d > r*.62) & (d < r*1.3), H-.35, H)
        elif kind == "rivet": H = np.where(d < r*.95, np.maximum(H, base+np.sqrt(np.maximum((r*.95)**2-d*d, 0))*.62), H)
        else:
            if washer: H = np.where(d < w, base+.7*np.clip((w-d)/.5, 0, 1), H); base += .7
            if kind == "hex": hx = np.max([np.abs(X*np.cos(a+q*np.pi/3)+Y*np.sin(a+q*np.pi/3)) for q in range(3)], 0)*1.08; top = base+hgt-np.clip(hx-r+.9, 0, .9)-np.clip(d-r*.72, 0, 9)*.45; H = np.where(hx < r, np.maximum(H, top), H)
            elif kind == "slot": top = base+hgt*.7-(d/r)**4*.9; top = np.where(np.abs(X*np.cos(a)+Y*np.sin(a)) < max(.42, r*.15), base+.1, top); H = np.where(d < r*.95, np.maximum(H, top), H)
            else: top = base+hgt*.95-np.clip(d-r*.7, 0, 9)*.8; top = np.where(d < r*.42, base-.3, top); H = np.where(d < r*.9, np.maximum(H, top), H); s.black[k] = np.maximum(s.black[k], (d < r*.4)*.8)
        s.H[k] = H; s.hit[k] = np.maximum(s.hit[k], clip(1.5-np.abs(d-r*1.3)/(r*.7))*g.uniform(.3, 1)); s.rustsrc[k] = np.maximum(s.rustsrc[k], (np.abs(d-r*1.25) < r*.25)*g.choice([.15, .5, 1.], p=[.4, .35, .25])*(1 if kind != "gone" else 1.3))
        if g.random() < .65 and kind in ("hex", "allen"): s.oilsrc[k] = np.maximum(s.oilsrc[k], (d < r*.9)*g.uniform(.6, 1))
        s.shield[k] = np.maximum(s.shield[k], (d < r)*.6)
    def weld(s, x0, y0, x1, y1, r=1.5):
        n = max(2, int(np.hypot(x1-x0, y1-y0)/(r*.8))); g = s.rng
        for i in range(n+1):
            t = i/n; q = r*g.uniform(.8, 1.2); x, y = x0+(x1-x0)*t+g.normal(0, .22), y0+(y1-y0)*t+g.normal(0, .22); k = s.box(x, y, q+.5)
            if s.H[k].size == 0: continue
            d = np.hypot(s.X[k]-x, s.Y[k]-y); m = (d < q) & (s.H[k] > 0); b = s.H[k][s.H[k] > 0]; s.H[k] = np.where(m, np.maximum(s.H[k], (float(np.median(b)) if b.size else 8)+np.sqrt(np.maximum(q*q-d*d, 0))*.7), s.H[k]); s.hit[k] = np.maximum(s.hit[k], (d < q+.4)*.75)
        k = s.box((x0+x1)/2, (y0+y1)/2, max(abs(x1-x0), abs(y1-y0))/2+4); s.rustsrc[k] = np.maximum(s.rustsrc[k], (np.hypot(s.X[k]-np.clip(s.X[k], min(x0, x1), max(x0, x1)), s.Y[k]-np.clip(s.Y[k], min(y0, y1), max(y0, y1))) < r)*.4)
    def dent(s, x, y, r, dep): d = np.hypot(s.X-x, (s.Y-y)*1.25)/r; s.H = np.where((s.H > 0) & ~s.glass, s.H-dep*np.exp(-d*d*2), s.H); s.hit = np.maximum(s.hit, np.exp(-d*d*3)*min(1, dep*.7))
    def pipe(s, pts, r, z=6., kind="pipe", end=None):                    # a bent pipe, ribbed hose or cable through the given points
        p = np.array(pts, float); t = np.linspace(0, 1, len(p)); from scipy.interpolate import PchipInterpolator as PI; tt = np.linspace(0, 1, 600); c = np.stack([PI(t, p[:, 0])(tt), PI(t, p[:, 1])(tt)], 1); L = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(c, axis=0).T))])
        m = (s.X > c[:, 0].min()-r-2) & (s.X < c[:, 0].max()+r+2) & (s.Y > c[:, 1].min()-r-2) & (s.Y < c[:, 1].max()+r+2); d, i = cKDTree(c).query(np.stack([s.X[m], s.Y[m]], 1)); l = L[i]
        rib = .45*np.cos(l*2*np.pi/2.3) if kind == "hose" else .12*np.cos(l*2*np.pi/1.7+(d*2)) if kind == "cable" else 0; R = r+(rib*.35 if kind == "hose" else 0); top = z+np.sqrt(np.maximum(R*R-d*d, 0))+rib*(d < r)
        on = d < R; h = s.H[m]; s.H[m] = np.where(on & (top > h), top, h); q = s.black[m]; q = np.where(on, np.maximum(q, .78 if kind != "pipe" else 0), q); s.black[m] = q; v = s.shield[m]; s.shield[m] = np.where(on, .9 if kind != "pipe" else .2, v)
        if end == "cut":                                                 # the cable was cut: bright copper strands
            x, y = c[-1]; dx, dy = c[-1]-c[-12]; n = np.hypot(dx, dy); dx, dy = dx/n, dy/n
            for j in (-1, 0, 1): k = s.box(x+dx*2, y+dy*2, 6); u, v = (s.X[k]-x)*dx+(s.Y[k]-y)*dy, -(s.X[k]-x)*dy+(s.Y[k]-y)*dx; o = (u > -.3) & (u < 3.6-abs(j)) & (np.abs(v-j*(.5+u*.22)) < .42); s.H[k] = np.where(o, np.maximum(s.H[k], z+r*.8), s.H[k]); s.cu[k] = np.maximum(s.cu[k], o); s.black[k] = np.where(o, 0, s.black[k])
        return c
    def clamp(s, x, y, w, h, z, b=None):                                 # a saddle strap over a cable
        s.up(s.rb(x-w/2, y-h/2, w, h, .8), z, .8); s.bolt(x, y+h/2-1.6 if b is None else b, 1.35, .9, False, "slot")
    def glyphs(s, text, x, y, px, turn=0, mid=False):
        f = ImageFont.truetype(FONT, int(px*Q)); w, h = int(f.getlength(text))+8, int(px*Q*1.3); im = Image.new("L", (w, h)); ImageDraw.Draw(im).text((4, h/2), text, font=f, fill=255, anchor="lm"); im = im.rotate(turn, expand=True) if turn else im; a = np.asarray(im, float)/255; out = np.zeros(s.sh); y0, x0 = int((y+s.pad)*Q-(a.shape[0]/2 if mid else 0)), int((x+s.pad)*Q-(a.shape[1]/2 if mid else 0)); y1, x1 = min(s.sh[0], y0+a.shape[0]), min(s.sh[1], x0+a.shape[1]); out[max(y0, 0):y1, max(x0, 0):x1] = a[max(-y0, 0):y1-y0, max(-x0, 0):x1-x0]; return out
    def stamp(s, text, x, y, px, dep=.7, turn=0): s.noice |= s.rb(x-2, y-1, px*.62*len(text)+4, px*1.35, 1) < 0; a = ND.gaussian_filter(s.glyphs(text, x, y, px, turn), .5)*clip((fbm(s.sh, 40, s.seed+77, 2)-.30)*6); s.H = np.where(s.H > 0, s.H-a*dep*1.6, s.H); s.dark = np.maximum(s.dark, a*.8)          # struck into the steel, half of it filed away
    def stencil(s, text, x, y, px, turn=0, worn=.5): a = s.glyphs(text, x, y, px, turn); s.mark = np.maximum(s.mark, a*clip((fbm(s.sh, 22, s.seed+78, 3)-worn+.12)*9))
    def louvre(s, x, y, w, n, gap=6., soot=1.):                         # vents cut like the ones on the locker door. Warm air comes out: soot above
        for i in range(n): d = s.rb(x, y+i*gap, w, 3.4, .8); s.cut(d, .8, .5, 0); s.black = np.maximum(s.black, (d < -.2)*.92); e = s.rb(x-.8, y+i*gap-1.9, w+1.6, 2.4, .8); s.up(e, float(np.median(s.H[(s.rb(x-3, y-4, w+6, n*gap+4) < 0) & (s.H > .55)]))+1.4, .9)
        s.sootsrc = np.maximum(s.sootsrc, (s.rb(x, y-2, w, n*gap, 1) < 0)*soot)
    def bend(s, x, y, R, dx, dy, dz=0): s.win.append((x, y, R, dx, dy, dz))       # a corner that took a knock: everything there is pushed by (dx, dy)
    def soften(s):                                                       # apply the knocks, plus a slight wander so no edge is ruler-straight
        U = (fbm(s.sh, 130, s.seed+500, 2)-.5)*1.5*Q*.8; V = (fbm(s.sh, 130, s.seed+501, 2)-.5)*1.5*Q*.8; Z = np.zeros(s.sh); lock = clip(ND.gaussian_filter((s.quiet < .9).astype(float), 5)*1.6); U *= 1-lock; V *= 1-lock
        for x, y, R, dx, dy, dz in s.win: f = clip(1-np.hypot(s.X-x, s.Y-y)/R)**1.3; f *= .75+.5*fbm(s.sh, 26, s.seed+502, 2); U += f*dx*Q; V += f*dy*Q; Z += f*dz*(.4+1.2*fbm(s.sh, 20, s.seed+503, 2)); s.hit = np.maximum(s.hit, clip(f*1.6))
        yy, xx = np.mgrid[0:s.sh[0], 0:s.sh[1]]; mp = lambda a, o=1: ND.map_coordinates(a, [yy-V, xx-U], order=o, mode="nearest")
        for n in "H bare dark shield hit oilsrc rustsrc sootsrc rub mark black cu grim drip".split(): setattr(s, n, mp(getattr(s, n)))
        s.see = mp(s.see, 0); s.glass = mp(s.glass.astype(float), 0) > .5; s.noice = mp(s.noice.astype(float), 0) > .5; s.H = np.where(s.H > 0, s.H-Z, s.H)
    def window(s, x, y, w, h, z=2., r=4, bez=3.5, bolts=False):
        d = s.rb(x, y, w, h, r); f = float(np.median(s.H[(d > 0) & (d < bez)])); s.H = np.where((d >= 0) & (d < bez), np.maximum(s.H, f+1.8*clip(np.minimum(d+.25, bez-d)/1.1)), s.H); g = d < 0; dome = clip(1-((s.X-x-w/2)/(w/2))**2)*clip(1-((s.Y-y-h/2)/(h/2))**2); s.H = np.where(g, z+dome**.42*5., s.H); s.glass |= g; s.noice |= d < bez*.6
        # what is on the glass: fog and frost from the corners, dust along the bottom, scratches
        R = min(w, h); cx = np.minimum(np.abs(s.X-x), np.abs(s.X-x-w)); cy = np.minimum(np.abs(s.Y-y), np.abs(s.Y-y-h)); corner = np.hypot(cx, cy)/(R*(.40 if R > 50 else .24)); side = np.minimum(cx, cy)/(R*.10); n = fbm(s.sh, 16 if R > 50 else 7, s.seed+300, 3); fern = np.maximum(clip(1-np.abs(fbm(s.sh, 10, s.seed+301, 3)-.5)*11), .75*clip(1-np.abs(fbm(s.sh, 4.5, s.seed+302, 2)-.5)*7))*.7+.42*fbm(s.sh, 3, s.seed+303, 2); left = np.where((s.X < x+w*.5), 1., .5)*np.where(s.Y > y+h*.5, 1.1, .85)
        s.fog = getattr(s, "fog", np.zeros(s.sh)); s.fern = getattr(s, "fern", np.zeros(s.sh)); a = clip((1.05*left-corner)*1.1+(n-.5)*.9); a = np.maximum(a, clip(1-side)*.35); dust = np.maximum(clip(1-(y+h-s.Y)/(R*(.10+.22*n))), clip(1-np.minimum(cx, cy)/(R*.07)))*.8; s.smut = np.where(g, clip(dust+(n-.5)*.5*(dust > .02)), getattr(s, 'smut', np.zeros(s.sh))); s.fog = np.where(g, clip(a)*.55, s.fog); s.fern = np.where(g, clip(fern)*clip((1.0*left-corner)*2.2+(n-.5)*1.2), s.fern)
    def grind(s, n=None):                                                # knocks and scratches: a few groups, each from one accident
        s.soften(); g = np.random.default_rng(s.seed+5); area = s.w*s.h
        for _ in range(n if n is not None else int(area/2600)+2): s.dent(g.uniform(0, s.w), g.uniform(0, s.h), g.uniform(2, 6), g.uniform(.25, 1.))
        sc, deep = Image.new("L", (s.sh[1], s.sh[0])), Image.new("L", (s.sh[1], s.sh[0])); d, D = ImageDraw.Draw(sc), ImageDraw.Draw(deep)
        for _ in range(int(area**.5/45)+2):
            x, y, a = g.uniform(0, s.sh[1]), g.uniform(0, s.sh[0]), g.uniform(-1.2, 1.2)
            for _ in range(int(g.integers(3, 10))): X, Y, L, b = x+g.normal(0, 40), y+g.normal(0, 26), g.uniform(12, 90), a+g.normal(0, .10); (D if g.random() < .3 else d).line([(X, Y), (X+L*np.cos(b), Y+L*np.sin(b))], fill=int(g.uniform(110, 255)), width=2 if g.random() < .2 else 1)
        f = lambda i: ND.gaussian_filter(np.asarray(i, float)/255, .7); s.scr, s.scrR = f(sc), f(deep)*1.3; m = (s.H > 0) & ~s.glass; s.H = np.where(m, s.H-(s.scr*.25+s.scrR*.5)*s.quiet+(fbm(s.sh, 30, s.seed+3)-.5)*.3, s.H)
    def ice(s, amount=1., over=2.2, wells=True, seed=0):
        m = s.H > -.5; n = fbm(s.sh, 70, s.seed+seed+71, 3); fine = fbm(s.sh, 7, s.seed+seed+72, 2); prof = clip((fbm((8, s.sh[1]), 90, s.seed+seed+73, 3)[3]-.40)*3.4)*amount; first = np.where(m.any(0), m.argmax(0), 10**6); dist = (np.arange(s.sh[0])[:, None]-first[None])/Q; hang = over*prof; deep = (1.5+4.5*prof)*clip(prof*3)
        t = np.where(m.any(0)[None], clip(1-dist/np.maximum(deep, .01)), 0); t = np.where((dist < 0) & (dist > -hang*(.35+fine)), .8, np.where(dist < 0, 0, t)); t = t*(prof[None] > .04)
        k = int(2.2*Q); upz = np.full_like(s.H, 99.); upz[k:] = s.H[:-k]; led = clip((s.H-upz-1.)/2.5)*(upz < 90)*m*(dist > 6) if wells else np.zeros(s.sh); led = ND.gaussian_filter(led, 1.6)*clip((n-.46)*4.5)*amount
        a = np.where(s.noice, 0, np.maximum(t, led*.9)); a = clip((a+(fine-.5)*.7*(a > .02))*1.5); a[a < .16] = 0; s.iced = a; base = np.where(m, s.H, np.maximum(ND.maximum_filter(np.where(m, s.H, -1.), size=(int(over*Q*2.6)|1, 3)), 0)*.8); s.H = np.where(a > 0, base+a*(1.1+1.1*fine), s.H)
    def run(s, src, keep, seed, wide=5, up=False):                      # something runs down (or smoke goes up): each column keeps its own share
        A = src[::-1] if up else src; n = clip(noise((4, s.sh[1]), wide, seed)[1])**1.6; k = 1-(1-keep)*(.55+2.2*(1-n)); out = np.zeros(s.sh, "f4"); v = np.zeros(s.sh[1]); hold = (s.H[::-1] if up else s.H) > -.5
        for y in range(s.sh[0]): v = np.maximum(A[y]*(.35+.65*n), v*k)*hold[y]; out[y] = v
        out = ND.gaussian_filter1d(out, .9 if not up else 7, axis=1); return out[::-1] if up else out
    def maps(s):
        def tex(n, mode): i = Image.open(MM+n+".png").convert(mode).resize((1280, 1280), Image.LANCZOS); a = np.asarray(i, float); g = np.random.default_rng(s.seed); a = np.roll(a, tuple(g.integers(0, 1280, 2)), (0, 1)); return np.tile(a, (s.sh[0]//1280+1, s.sh[1]//1280+1)+((1,) if a.ndim == 3 else ()))[:s.sh[0], :s.sh[1]]
        mix = lambda a, b, k: a*(1-k[..., None])+np.array(b)*k[..., None]; q = s.quiet; on = s.H > -.5; nog = ~s.glass
        T = lin(tex("colour", "RGB")); T = T/T.mean((0, 1)); T = 1+(T-1)*(.55*q[..., None]+.15); ro = np.clip(tex("rough", "L")/255*.9, .45, .9); me = np.full(s.sh, .15)
        c = lin(PAINT)*T; e = s.H-ND.gaussian_filter(s.H, 1.6*Q); wide = s.H-ND.gaussian_filter(s.H, 4*Q); edge = clip((e-.45)*1.6)*on; near = ND.gaussian_filter(ND.maximum_filter(edge, int(3*Q)), 3); cav = clip((-e-.25)*.8+(-wide-.8)*.18)*on
        # paint gone: where something caused it (edge, bolt, knock, scratch); a slow noise only decides which of those places
        big, mid = fbm(s.sh, 85, s.seed+40, 3), fbm(s.sh, 27, s.seed+41, 4); cause = np.maximum.reduce([near*.75, s.hit*.95, s.rub*.8, ND.gaussian_filter(s.scrR, 3)*1.3, clip((big-.60)*4)*.75])*(.3+.7*q); f = cause*.62*1.12+(mid-.5)*.86+(big-.5)*.95-(1-q)*.13-s.mark*.12; gone = clip((f-.395)*16)*nog*on*(1-clip(s.black*1.5)); gone *= s.see > .99; gone = np.maximum(gone, clip(s.scr*.8+s.scrR*1.2)*(.25+.75*q)*nog)
        s.H = np.where(on & nog, s.H-gone*.38, s.H); st = lin(STEEL)*(1+(T-1)*.7); c = c*(1-gone[..., None])+st*gone[..., None]; ro = ro*(1-gone)+.52*gone; me = me*(1-gone)+.45*gone
        brk = clip((ND.maximum_filter(gone, 5)-gone)*1.4)*(1-gone); c = mix(c, lin((128, 134, 130)), brk*.30*q)                          # the broken lip of the paint
        c = mix(c, lin(STENCIL), s.mark*(1-gone)*.88)
        # rust: blooms inside bare places and out of deep scratches, then runs
        bloom = clip(ND.gaussian_filter(s.scrR, 4.5)*5)*clip((mid-.36)*4); r0 = clip(gone*clip((fbm(s.sh, 24, s.seed+50, 3)-.50)*7)*.95+bloom*.8+s.rustsrc*.9)*(.2+.8*q)*nog*on; rr = s.run(clip(r0*1.3-.2), .993, s.seed+51)*(.25+.75*q)*nog; c = mix(c, lin(RUSTY), clip(rr*.75)); c = mix(c, lin(RUST), r0*.8*(.55+.45*fbm(s.sh, 5, s.seed+52))); c = mix(c, lin((112, 66, 42)), clip(r0-.80)*1.2); ro = np.maximum(ro, r0*.9); me = me*(1-clip(r0+rr))
        # rubbed corners: bright steel on the very edge only, not everywhere
        w = clip((e-.75)*1.7)*clip((big-.44)*6)*nog*(1-s.shield*.5)*.8; c = mix(c, lin((148, 154, 162)), w); ro = ro*(1-w)+.36*w; me = me*(1-w)+.3*w
        # hands: grease and polish
        h = s.rub*nog*on; c = mix(c, lin((74, 75, 78)), h*.55); ro = ro*(1-h*.85)+.20*h*.85; me = np.maximum(me, h*.55)
        # dirt packed where a cloth never reaches, then oil out of bolts, water out of ice, soot above vents
        c = mix(c, lin((30, 27, 24)), clip(cav*1.0)*(.35+.65*mid)*nog*.85*(.5+.5*q)); ro = np.maximum(ro, cav*.85)
        o = s.run(s.oilsrc*1.3, .9955, s.seed+60, 7)*(.2+.8*q)*nog; c = mix(c, lin((22, 20, 18)), clip(o*1.1)*.80); ro = ro*(1-o*.8)+.18*o*.8
        ic = s.run((s.iced > .35)*1.1, .994, s.seed+61, 6)*(.2+.8*q)*nog*(s.iced < .2); c = mix(c, c*.42, clip(ic*1.2)); ro = ro*(1-ic*.6)+.28*ic*.6; tide = clip(1-np.abs(ic-.16)/.035)*(ic > .1); c = mix(c, lin((122, 128, 128)), tide*.22*q)          # a thin tide line where the meltwater dried
        so = s.run(clip(s.sootsrc*1.4), .9965, s.seed+62, 26, True)*nog*(.25+.75*q); c = mix(c, lin((15, 14, 14)), clip(so*1.15)*.88); ro = np.maximum(ro, so*.95)
        c = c*(1-s.dark[..., None])
        # settled dirt and old water marks. Dark, so white numbers on top gain; soft, so pictures stay clear
        fl = s.run(clip(s.drip), .9965, s.seed+63, 5)*nog*(s.H < 12); g = clip(s.grim+fl*.75)*nog*on; crumb = fbm(s.sh, 2.6, s.seed+64, 2); c = mix(c, lin((41, 35, 28))*(.7+.6*crumb[..., None]), g*.80); c = mix(c, lin((70, 46, 32)), clip((g-.62)*2)*clip((mid-.45)*5)*.55*(.4+.6*q)); ro = np.maximum(ro, g*.95); me = me*(1-g*.8); s.film = g
        c = c; c = mix(c, lin((20, 20, 21))*T, clip(s.black)*nog); c = mix(c, lin((186, 106, 62)), clip(s.cu)); me = me*(1-clip(s.black))*(1-clip(s.cu))+.5*clip(s.cu); c = mix(c, lin((226, 232, 238)), s.bare); me *= 1-s.bare
        if s.glass.any(): g = s.glass; sc = clip(s.scr*.7+s.scrR)*(.3+.7*q); fo = clip(s.fog*(.35+.65*q)+.02); fe = s.fern*(.15+.85*q); c = np.where(g[..., None], lin((9, 14, 17)), c); k = np.where(g, clip(fo*.5+sc*.16), 0); c = mix(c, lin((112, 126, 138)), k); c = mix(c, lin((186, 199, 212)), np.where(g, fe*.75, 0)); u = np.where(g, s.smut, 0); c = mix(c, lin((46, 40, 32)), u*.7); me[g] = 0; ro = np.where(g, np.clip(.09+u*.6+fo*.5+fe*.5+sc*.3, .05, .8), ro)
        i = s.iced; k = clip(i*1.7); c = mix(c, lin((168, 184, 200)), k*.92); c = mix(c, lin((206, 217, 228)), clip((i-.55)*2)); me = me*(1-k); ro = ro*(1-k)+.5*k
        s.see = np.where(s.see < 1, clip(s.see+(.95-s.see)*s.film), s.see); s.C, s.M, s.R = clip(c), clip(me), np.clip(ro, .05, 1); return s
    def save(s, path): np.savez_compressed(path, H=s.H.astype("f4"), C=s.C.astype("f4"), M=s.M.astype("f4"), R=s.R.astype("f4"), S=s.see.astype("f4"), pad=s.pad, w=s.w, h=s.h)
