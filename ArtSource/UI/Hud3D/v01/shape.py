# ART-HUD-1: every piece as real relief. A piece is a height field in screen pixels (1 unit = 1 px of a 1920 x 1080 screen) at 4 samples per px,
# plus colour, metal, rough. render_hud.py turns it into a mesh in Blender and lights it.   No drawn light or shadow in here: only shape and paint.
import numpy as np, os
from PIL import Image
from scipy import ndimage as ND
Q = 4; HERE = os.path.dirname(os.path.abspath(__file__)); MM = HERE+"/../../../Materials/MaterialMakerTrial/v2_frontier/512/IndustrialSheet_Dry_"
lin = lambda v: np.where(np.asarray(v, float)/255 > .04045, ((np.asarray(v, float)/255+.055)/1.055)**2.4, np.asarray(v, float)/255/12.92)
def noise(sh, s, seed): r = np.random.default_rng(seed); g = r.random((int(sh[0]/s)+4, int(sh[1]/s)+4)); a = ND.zoom(g, s, order=3)[:sh[0], :sh[1]]; return a
def fbm(sh, s, seed, o=3): return sum(noise(sh, max(1.01, s/2**i), seed+i*31)*.5**i for i in range(o))/sum(.5**i for i in range(o))
class Piece:
    def __init__(s, w, h, pad=16, seed=1):                                # (0, 0) = the top left of the layout's own box
        s.w, s.h, s.pad, s.seed = w, h, pad, seed; s.sh = ((h+2*pad)*Q, (w+2*pad)*Q); y, x = np.mgrid[0:s.sh[0], 0:s.sh[1]]; s.X, s.Y = (x+.5)/Q-pad, (y+.5)/Q-pad
        s.H = np.full(s.sh, -1.); s.bare = np.zeros(s.sh); s.rust = np.zeros(s.sh); s.glass = np.zeros(s.sh, bool); s.dark = np.zeros(s.sh); s.shield = np.zeros(s.sh); s.see = np.ones(s.sh); s.light = np.zeros(s.sh); s.noice = np.zeros(s.sh, bool); s.nb = 0
    def rb(s, x, y, w, h, r=3): qx = np.abs(s.X-x-w/2)-w/2+r; qy = np.abs(s.Y-y-h/2)-h/2+r; return np.hypot(np.maximum(qx, 0), np.maximum(qy, 0))+np.minimum(np.maximum(qx, qy), 0)-r
    def cb(s, x, y, w, h, c=5): return np.maximum(s.rb(x, y, w, h, .01), (np.abs(s.X-x-w/2)+np.abs(s.Y-y-h/2)-(w+h)/2+c)*.7071)      # cut corners: burned plate
    def up(s, d, z, ch=2.): s.H = np.where(d < 0, np.maximum(s.H, z-np.clip(ch+d, 0, ch)), s.H)                                      # a plate with one flat 45 degree chamfer
    def tube(s, d, z, r): s.H = np.where(np.abs(d) < r, np.maximum(s.H, z+np.sqrt(np.maximum(r*r-d*d, 0))-r), s.H)                  # a round bar along a line d = 0
    def cut(s, d, z, ch=1.5, dark=.0): s.H = np.where(d < 0, np.minimum(s.H, np.maximum(z, s.H.max()*0+z+np.clip(ch+d, 0, ch)*1.6)), s.H); s.dark = np.maximum(s.dark, (d < -.5)*dark)
    def lip(s, d, w=2., hgt=1.2): s.H = np.where((d >= 0) & (d < w), s.H+hgt*np.clip(np.minimum(d, w-d)/(w*.3), 0, 1), s.H)          # a raised edge round a hole
    def bolt(s, x, y, r=4., hgt=2.6, washer=True):
        s.nb += 1; a = np.random.default_rng(s.seed*97+s.nb).uniform(0, 1.05); X, Y = s.X-x, s.Y-y; d = np.hypot(X, Y); base = float(np.median(s.H[np.abs(d-r*1.5) < .6])) if (np.abs(d-r*1.5) < .6).any() else s.H.max()
        if washer: s.H = np.where(d < r*1.42, base+.7*np.clip((r*1.42-d)/.5, 0, 1), s.H); base += .7
        hx = np.max([np.abs(X*np.cos(a+k*np.pi/3)+Y*np.sin(a+k*np.pi/3)) for k in range(3)], 0)*1.08; top = base+hgt-np.clip(hx-r+.9, 0, .9)*1.0-np.clip(d-r*.72, 0, 9)*.45; s.H = np.where(hx < r, np.maximum(s.H, top), s.H)
        s.rust = np.maximum(s.rust, np.clip(1-np.abs(d-r*1.35)/(r*.55), 0, 1)*.8); run = (np.abs(X) < r*.7) & (Y > r) & (Y < r*3.4); s.rust = np.maximum(s.rust, run*np.clip(1-(Y-r)/(r*2.4), 0, 1)*.4*noise(s.sh, 6, s.seed+s.nb))
    def weld(s, x0, y0, x1, y1, r=1.5):                                   # a bead: a row of small overlapping half domes
        n = max(2, int(np.hypot(x1-x0, y1-y0)/(r*.95))); g = np.random.default_rng(int(x0*7+y0*13+s.seed))
        for i in range(n+1):
            x, y = x0+(x1-x0)*i/n+g.uniform(-.2, .2), y0+(y1-y0)*i/n+g.uniform(-.2, .2); a, b, c, e = [int(v) for v in ((y-r+s.pad)*Q-1, (y+r+s.pad)*Q+2, (x-r+s.pad)*Q-1, (x+r+s.pad)*Q+2)]; k = np.s_[max(a, 0):b, max(c, 0):e]
            d = np.hypot(s.X[k]-x, s.Y[k]-y); m = d < r; s.H[k] = np.where(m, np.maximum(s.H[k], s.H[k].min()*0+np.median(s.H[k])+np.sqrt(np.maximum(r*r-d*d, 0))*.75), s.H[k]); s.shield[k] = np.maximum(s.shield[k], m*.8)
    def dent(s, x, y, r, dep): d = np.hypot(s.X-x, (s.Y-y)*1.25)/r; s.H = np.where((s.H > 0) & ~s.glass, s.H-dep*np.exp(-d*d*2), s.H)
    def window(s, x, y, w, h, z=2., r=4, bez=3.5, bolts=False):          # a tube window: a thick ring standing up, a step down, bulging black glass
        d = s.rb(x, y, w, h, r); f = float(np.median(s.H[(d > 0) & (d < bez)])); s.H = np.where((d >= 0) & (d < bez), np.maximum(s.H, f+1.8*np.clip(np.minimum(d+.25, bez-d)/1.1, 0, 1)), s.H); s.shield = np.maximum(s.shield, ((d >= 0) & (d < bez))*.5)
        g = d < 0; dome = np.clip(1-((s.X-x-w/2)/(w/2))**2, 0, 1)*np.clip(1-((s.Y-y-h/2)/(h/2))**2, 0, 1); s.H = np.where(g, z+dome**.42*5., s.H); s.glass |= g; s.noice |= d < bez*.6
    def grind(s, n=None):                                                # small hits and scratches in the steel itself
        g = np.random.default_rng(s.seed+5); area = s.w*s.h; m = s.H > 0
        for _ in range(n if n is not None else int(area/1500)+3): s.dent(g.uniform(0, s.w), g.uniform(0, s.h), g.uniform(2, 6), g.uniform(.25, .9))
        sc = Image.new("L", (s.sh[1], s.sh[0])); from PIL import ImageDraw; d = ImageDraw.Draw(sc)
        for _ in range(int(area/260)+4): x, y, L, a = g.uniform(0, s.sh[1]), g.uniform(0, s.sh[0]), g.uniform(8, 70), g.normal(0, .5); d.line([(x, y), (x+L*np.cos(a), y+L*np.sin(a))], fill=int(g.uniform(80, 255)), width=1)
        s.scr = ND.gaussian_filter(np.asarray(sc, float)/255, .7)*(~s.glass); s.H = np.where(m, s.H-s.scr*.22+(fbm(s.sh, 22, s.seed+3)-.5)*.22*(~s.glass), s.H)
    def ice(s, amount=1., over=2.2, wells=True, seed=0):                   # frost settles on what faces up the screen: the top edge of the piece and every ledge. It has its own thickness
        m = s.H > -.5; n = fbm((s.sh[0], s.sh[1]), 70, s.seed+seed+71, 3); fine = fbm(s.sh, 7, s.seed+seed+72, 2); col = np.arange(s.sh[1]); prof = np.clip((fbm((8, s.sh[1]), 90, s.seed+seed+73, 3)[3]-.36)*3.2, 0, 1)*amount
        first = np.where(m.any(0), m.argmax(0), 10**6); dist = (np.arange(s.sh[0])[:, None]-first[None])/Q; hang = over*prof; deep = (1.5+4.5*prof)*np.clip(prof*3, 0, 1)
        t = np.where(m.any(0)[None], np.clip(1-dist/np.maximum(deep, .01), 0, 1), 0)*(dist > -hang*(.5+fine)); t = np.where((dist < 0) & (dist > -hang*(.35+fine)), .8, np.where(dist < 0, 0, t)); t *= prof[None] > .04
        # ledges inside: where the ground drops just above a point, looking up the screen
        k = int(2.2*Q); upz = np.full_like(s.H, 99.); upz[k:] = s.H[:-k]; led = np.clip((s.H-upz-1.)/2.5, 0, 1)*(upz < 90)*m*(dist > 6) if wells else np.zeros(s.sh); led = ND.gaussian_filter(led, 1.6)*np.clip((n-.42)*4, 0, 1)*amount
        a = np.where(s.noice, 0, np.maximum(t, led*.9)); a = np.clip((a+(fine-.5)*.7*(a > .02))*1.5, 0, 1); a[a < .16] = 0; s.iced = a; base = np.where(m, s.H, np.maximum(ND.maximum_filter(np.where(m, s.H, -1.), size=(int(over*Q*2.6)|1, 3)), 0)*.8); s.H = np.where(a > 0, base+a*(1.1+1.1*fine), s.H)
    def maps(s, tint=.60, hue=(.93, .985, 1.05)):
        if not hasattr(s, "iced"): s.iced = np.zeros(s.sh)
        if not hasattr(s, "scr"): s.scr = np.zeros(s.sh)
        def tex(n, mode): i = Image.open(MM+n+".png").convert(mode).resize((1280, 1280), Image.LANCZOS); a = np.asarray(i, float); g = np.random.default_rng(s.seed); a = np.roll(a, tuple(g.integers(0, 1280, 2)), (0, 1)); return np.tile(a, (s.sh[0]//1280+1, s.sh[1]//1280+1)+((1,) if a.ndim == 3 else ()))[:s.sh[0], :s.sh[1]]      # 512 texels over 320 px of screen
        c = lin(tex("colour", "RGB"))*tint*np.array(hue); L = c.mean(-1, keepdims=True); c = L+(c-L)*1.15; ro = np.clip(tex("rough", "L")/255*.85, .38, .9); me = np.full(s.sh, .35)
        # bare steel where the paint is rubbed off: only on corners that stand out, and in scratches
        e = s.H-ND.gaussian_filter(np.where(s.H > -.5, s.H, s.H), 1.6*Q); w = np.clip((e-.62)*2., 0, 1)*np.clip((fbm(s.sh, 34, s.seed+40)-.47)*6, 0, 1)*.85; w = np.maximum(w, s.scr*.55*(s.H > 1)); w *= 1-s.shield*.6; w = np.maximum(w, s.bare); near = np.clip((ND.maximum_filter(e, int(5*Q))-.5)*2, 0, 1); chip = np.clip((fbm(s.sh, 13, s.seed+60, 2)*.45+fbm(s.sh, 60, s.seed+61, 2)*.55-.635)*22, 0, 1)*near*(s.H > 3)*(1-s.shield)*(~s.glass); s.H = s.H-chip*.35
        cav = np.clip((-e-.3)*.9, 0, 1); R = np.clip(np.maximum(s.rust, cav*np.clip((fbm(s.sh, 34, s.seed+50)-.55)*4, 0, 1)*.8), 0, 1)*(1-w)
        mix = lambda a, b, k: a*(1-k[..., None])+np.array(b)*k[..., None]
        c = mix(c, c*.45, cav*.8); c = mix(c, lin((66, 66, 68)), chip*.85); ring = np.clip(ND.gaussian_filter(chip, 2.2)*(1-chip)*3, 0, 1); c = mix(c, lin((112, 74, 50)), ring*.45*(1-w)); c = mix(c, lin((104, 62, 40)), R*.72*(.5+.5*fbm(s.sh, 5, s.seed+51))); c = mix(c, lin((166, 172, 180)), w); c = mix(c, lin((226, 232, 238)), s.bare); me = me*(1-R)*(1-w)+w*.3*(1-s.bare); ro = ro*(1-w)+.36*w+R*.12
        c = c*(1-s.dark[..., None]); c = mix(c, lin((9, 14, 17)), s.glass*1.); me[s.glass] = 0; ro[s.glass] = .09
        i = s.iced; k = np.clip(i*1.7, 0, 1); c = mix(c, lin((168, 184, 200)), k*.92); c = mix(c, lin((206, 217, 228)), np.clip((i-.55)*2, 0, 1)); me *= 1-k; ro = ro*(1-k)+.5*k
        s.C, s.M, s.R = np.clip(c, 0, 1), np.clip(me, 0, 1), np.clip(ro, .05, 1); s.A = (s.H > -.5)*1.
        return s
    def save(s, path): np.savez_compressed(path, H=s.H.astype("f4"), C=s.C.astype("f4"), M=s.M.astype("f4"), R=s.R.astype("f4"), S=(s.see*np.where(s.iced > .2, 1, 1)).astype("f4"), pad=s.pad, w=s.w, h=s.h)
