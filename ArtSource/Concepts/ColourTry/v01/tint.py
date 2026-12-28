# python tint.py <out folder>     the Nose's own colour picture with the human accent laid on by mask. Pictures for choosing only; nothing goes back into the skin
import sys, os, numpy as np; from PIL import Image; from scipy.ndimage import gaussian_filter as G, zoom; from dirs import D
OUT = sys.argv[1]; T = os.path.dirname(os.path.abspath(__file__))+"/../../../Vehicles/HaulerPieces/v02_skin/tex/"; C0 = np.asarray(Image.open(T+"Nose_colour.png").convert("RGB")).astype(np.float32)/255; M = np.asarray(Image.open(T+"Nose_mask.png").convert("RGBA")).astype(np.float32)/255
N = 2048; Y, X = np.mgrid[:N, :N].astype(np.float32); r = np.random.default_rng(4); U, V = (X-8)/64, (Y-8)/64          # metres along the hull, metres round it, on the outside sheet
def noise(s, k=4): return sum(zoom(r.normal(size=(int(N/s*2**i)+2,)*2), N/(int(N/s*2**i)+2), order=1)[:N, :N]*.6**i for i in range(k))
n = noise(60); n = (n-n.mean())/n.std(); f = noise(9, 2); f = (f-f.mean())/f.std(); L = C0.mean(2); sat = C0[..., 0]-C0[..., 2]
def st(a, b, x): x = np.clip((x-a)/(b-a), 0, 1); return x*x*(3-2*x)
rust = st(.06, .14, sat)*(L < .4); soot = 1-st(.06, .13, G(L, 2)); bare = .93*st(.10, .27, G(M[..., 0], 1)); dd = L-G(L, 12); keep = (1-rust)*(1-soot)*(1-bare)*(1-.75*st(.10, .22, dd)); burnt = G(np.maximum(rust, 1-soot)*(L < .3), 14); keep = keep*(1-st(.42, .75, burnt)*(X < 904)*(Y < 1266)); wear = st(-1.35, -.75, n+.55*f)*keep          # the paint is gone where the skin is bare, burnt or rusted, and in chips
shade = np.clip(L/np.maximum(G(L, 30), .08), .45, 1.7)
out = (X >= 8)*(X < 904)*(Y >= 8)*(Y < 1266)
def box(x0, x1, y0, y1): return ((X >= x0)*(X < x1)*(Y >= y0)*(Y < y1)).astype(np.float32)
def om(a, b, p, q): return ((U >= a)*(U < b)*(V >= p)*(V < q)*out).astype(np.float32)
def frame(a, b, p, q, w): return om(a, b, p, q)-om(a+w, b-w, p+w, q-w)
DOORS = ((3.55, 4.35, 5.4, 5.95), (5.0, 5.42, 6.5, 6.95), (3.6, 4.6, 16.2, 16.75), (2.45, 3.1, 6.3, 6.75), (2.5, 3.15, 16.4, 16.85), (4.2, 4.75, 12.2, 12.8)); RED = ((9.95, 11.45, 4.7, 6.4), (7.05, 8.4, 16.6, 17.4)); CR = ((1728, 8), (1864, 8))
def lay(C, m, col, a=.9, k=1.): m = (m*wear*a)[..., None]; c = np.array(col, np.float32)/255*k; return C*(1-m)+c*shade[..., None]*m
def stripes(p, per=.44): return ((((U+V)/per) % 1) < .5).astype(np.float32)
for d, q in D.items():
    C = C0.copy(); H = q["human"]; K = (26, 26, 28)
    # the old red, yellow and buff marks go quiet first, so that a direction shows one human colour only
    old = (C0.max(2)-C0.min(2) > .10)*(1-(rust > .3))*(C0[..., 0] > C0[..., 2]+.04); old[(X > 900)*(Y > 1580)] = 0; old[om(6.22, 6.50, 0, 20) > 0] = 1; g = G(old.astype(np.float32), .8)[..., None]; C = C*(1-g)+(L[..., None]*np.array((.93, 1., 1.07)))*g
    if d == "A":           # bands and rims: a unit's marks
        C = lay(C, om(5.55, 6.25, 0, 20)+om(6.42, 6.52, 0, 20), H); C = lay(C, om(0.05, 1.22, 5.9, 18), H, .8)
        for a, b, p, e in RED: C = lay(C, frame(a, b, p, e, .11), H)
        for a, b, p, e in DOORS: C = lay(C, frame(a-.04, b+.04, p-.04, e+.04, .07), H)
        for k in range(3): C = lay(C, ((np.abs((U-(3.35+k*.42))-(np.abs(V-15.25)*.6)) < .10)*(np.abs(V-15.25) < .42)*out).astype(np.float32), H)          # three arrows, cut as a stencil
        C = lay(C, box(912, 1720, 116, 127)+box(912, 1720, 759, 770), H, .8, .8)
        for x, y in CR: C = lay(C, box(x+16, x+118, y+44, y+68), H)
    if d == "B":           # warning marks: slanted bars where a hand or a foot must take care
        m = om(5.55, 6.25, 0, 20); C = lay(C, m, H); C = lay(C, m*(1-stripes(0)), K, .92)
        for a, b, p, e in DOORS: C = lay(C, om(a, b, p, e), H)
        for a, b, p, e in RED: m = frame(a-.05, b+.05, p-.05, e+.05, .2); C = lay(C, m, H); C = lay(C, m*(1-stripes(0, .3)), K)
        C = lay(C, frame(9.5, 10.7, 12.0, 13.0, .16)+om(7.0, 13.4, 10.42, 10.52)+om(7.0, 13.4, 10.86, 10.96), H); m = om(1.28, 1.52, 5., 18.); C = lay(C, m, H)
        m = box(912, 1654, 896, 912)+box(912, 1654, 1196, 1212)+box(912, 1720, 112, 126)+box(912, 1720, 760, 774); C = lay(C, m, H); C = lay(C, m*(1-stripes(0, .5)), K)
        for x, y in CR: m = box(x+16, x+118, y+92, y+116); C = lay(C, m, H); C = lay(C, m*(1-stripes(0, .34)), K); C = lay(C, box(x+30, x+44, y+16, y+32)+box(x+90, x+104, y+16, y+32), H)
    if d == "C":           # whole plates of field paint, with plain replaced ones between them
        cu = np.digitize(U, (1.3, 3.38, 5.0, 6.63, 7.85, 9.0, 11.2)); cv = np.digitize(V, (5.03, 6.13, 8.15, 8.98, 9.81, 11.5, 13.19, 14.02, 14.84, 16.87)); plain = ((cu*7+cv*5+(cu*cv) % 3) % 6 == 0); C = lay(C, (out*(~plain)*(U > 1.3)).astype(np.float32), H, .86, .95)
        C = lay(C, box(912, 1720, 14, 104)+box(912, 1720, 784, 886), H, .85); C = lay(C, box(1864, 1992, 8, 136)+box(1728, 1856, 8, 136), H, .9)
    for x0 in (1728,): C = lay(C, box(x0+37, x0+49, 144, 272)+box(x0+85, x0+97, 144, 272), H)          # the seat's straps
    Image.fromarray((np.clip(C, 0, 1)*255+.5).astype(np.uint8)).save(f"{OUT}/Nose_{d}.png")
print("bare share of the outside", float((bare*out).sum()/out.sum()))
