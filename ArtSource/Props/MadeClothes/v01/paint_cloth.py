# ART-CLOTH-1: the cloth he collects: one small sheet, an army blanket in faded ochre with one dark stripe. The stripe is on the dead man's cloth and on the clothes made from it.
# Same painter as ../../TornCloth/v02 (made from the crash kit's own fabric photo), recoloured, with dirt, stripe and frost.      python paint_cloth.py [look.png]
import os, sys, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H+"/../../TornCloth/v02")
import paint; from PIL import Image; from scipy import ndimage as nd
OCH, STR = np.array([.655, .520, .300]), np.array([.235, .195, .155])          # faded ochre (the game's mark is .78 .52 .12), dark stripe
C = dict(blanket=dict(at=(0, 0), px=(144, 192), r=128, N=6, M=8, seed=21, hem="tlr", slits={2: (6.2, .10), 5: (5.4, .12)}, ends=[.99, .93, .97], holes=[(.72, .60, .10, .12), (.20, .36, .06, .07)], ties=0, small=7, stripe=[(.10, .20), (.23, .26)]),
         flag=dict(at=(152, 0), px=(96, 144), r=128, N=4, M=6, seed=33, hem="t", slits={1: (2.2, .12), 3: (3.4, .10)}, ends=[.80, 1., .66], holes=[(.55, .40, .09, .10)], ties=0, small=6, stripe=[(.13, .27)]),
         strip=dict(at=(0, 200), px=(248, 48), r=128, N=8, M=2, seed=45, hem="tlrb", slits={}, ends=[1.], holes=[], ties=0, small=2, stripe=[]),
         strip2=dict(at=(0, 228), px=(248, 48), r=128, N=8, M=2, seed=52, hem="tlrb", slits={}, ends=[1.], holes=[], ties=0, small=3, stripe=[]))
def make(c):
    p = paint.paint(c).astype(float); rgb, al = p[..., :3], p[..., 3]; h, w = al.shape; r = np.random.default_rng(c["seed"]+7); L = rgb.mean(2); sm = lambda s: (lambda a: a/a.std())(nd.gaussian_filter(r.normal(size=(h, w)), s))
    fz = np.clip((L-88)/50, 0, 1)*.85; k = np.clip(L/42, .55, 1.55); Y = (np.arange(h)/h)[:, None]+.006*sm(9); base = np.broadcast_to(OCH, (h, w, 3)).copy()
    for a, b in c["stripe"]: m = (Y > a) & (Y < b); base[m] = STR
    d = np.clip(.5+.5*sm(9)*.6+.25*sm(2.5), 0, 1)[..., None]; base = base*(1-.36*d)+np.array([.21, .165, .12])*.36*d                       # soot and ground in it
    pale = np.clip(sm(5)-.9, 0, 1)[..., None]*.5; base = base*(1-pale)+np.array([.60, .53, .40])*pale                                       # rubbed and bleached
    col = base*k[..., None]; f = fz[..., None]; col = col*(1-f)+np.array([.60, .60, .585])*f                                              # hoar frost, open threads
    if not c["stripe"]:                                                   # a strip torn off by hand: the middle 24 pixels, ragged long sides, a frayed end
        col = col[14:38]; w_ = np.arange(w); a = 1.5+1.3*np.abs(nd.gaussian_filter1d(r.normal(size=(2, w)), 1.2))*2.4; y = np.arange(24)[:, None]; al = ((y >= a[0]) & (y < 24-a[1]) & (w_ < w-4-9*r.random((24, 1))) & (w_ > 2+5*r.random((24, 1))))*255.
        e = ((y < a[0]+1.5) | (y >= 22.5-a[1]))[..., None]*.55; col = col*(1-e)+np.array([.60, .55, .44])*e
    return np.dstack([np.clip(col, .03, .8)*255, al]).astype(np.uint8)
if __name__ == "__main__":
    o = np.zeros((256, 256, 4), np.uint8); o[..., :3] = (120, 90, 45)
    for n, c in C.items(): p = make(c); x, y = c["at"]; o[y:y+p.shape[0], x:x+p.shape[1]] = p; print(n, "cloth left %.0f%%" % (100*(p[..., 3] > 127).mean()))
    im = Image.fromarray(o); im.save(H+"/tex/Cloth_Ochre.png")
    if len(sys.argv) > 1: k = o[..., 3:] > 127; Image.fromarray(np.where(k, o[..., :3], 176).astype(np.uint8)).resize((1024, 1024), 0).save(sys.argv[1])
