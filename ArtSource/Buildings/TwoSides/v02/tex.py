# ART-SIDES-1 textures, 64 px per metre. python -B tex.py -> tex/<name>_{colour,rough,metal,normal,snowtop}.png. Drawn at 4x and shrunk, all tile. No letters, no signs.
import os, numpy as np; from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)); K = 4; os.makedirs(H+"/tex", exist_ok=True)
def noise(rng, h, w, cy, cx, octv=4, fall=.55):                          # tiling value noise, cy x cx lumps over the tile
    out = np.zeros((h, w)); a = 1; tot = 0
    for o in range(octv):
        ny, nx = cy*2**o, cx*2**o
        if ny > h or nx > w: break
        g = rng.random((ny, nx)); y = np.arange(h)/h*ny; x = np.arange(w)/w*nx; yi, xi = y.astype(int), x.astype(int); fy, fx = y-yi, x-xi; fy, fx = (fy*fy*(3-2*fy))[:, None], (fx*fx*(3-2*fx))[None]
        A = g[yi][:, xi]; B = g[yi][:, (xi+1) % nx]; C = g[(yi+1) % ny][:, xi]; D = g[(yi+1) % ny][:, (xi+1) % nx]; out += a*((A*(1-fx)+B*fx)*(1-fy)+(C*(1-fx)+D*fx)*fy); tot += a; a *= fall
    out /= tot; return (out-out.min())/(np.ptp(out)+1e-9)
st = lambda a, lo, hi: np.clip((a-lo)/(hi-lo), 0, 1)
mix = lambda a, b, t: a*(1-t[..., None])+np.asarray(b, float)*t[..., None]
def save(n, col, rough, metal, height, bump=1.4):
    h, w = height.shape; s = lambda a: a.reshape(h//K, K, w//K, K, *a.shape[2:]).mean((1, 3)); c, r, m, z = s(col), s(rough), s(metal), s(height)
    gx = (np.roll(z, -1, 1)-np.roll(z, 1, 1))*bump; gy = (np.roll(z, -1, 0)-np.roll(z, 1, 0))*bump; N = np.stack([-gx, gy, np.ones_like(z)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); im = lambda a, q: Image.fromarray(np.clip(a, 0, 255).astype("uint8")).save(f"{H}/tex/{n}_{q}.png")
    im(c, "colour"); im(r*255, "rough"); im(m*255, "metal"); im((N*.5+.5)*255, "normal"); rg = np.random.default_rng(5); im(noise(rg, *z.shape, 3*z.shape[0]//z.shape[1], 3)*215, "snowtop"); print(n, z.shape[1], "x", z.shape[0])
def grid(wm, hm): w, h = int(wm*64*K), int(hm*64*K); return h, w, *np.meshgrid(np.arange(h)[::-1]/64/K, np.arange(w)/64/K, indexing="ij")   # y counted up from the foot, metres
# POURED 1: concrete, 2 x 4 m. One pour a metre: each its own tone, a wavy cold joint between, laitance and drips under it, pits.
R = np.random.default_rng(1); h, w, Y, X = grid(2, 4); big, mid, fine = noise(R, h, w, 6, 3), noise(R, h, w, 20, 10), noise(R, h, w, 128, 64, 3); wav = .05*(noise(R, h, w, 1, 5, 3)[:1]-.5)*2
lift = (Y+wav) % 4; n = np.floor(lift).astype(int) % 4; f = lift-np.floor(lift); tone = np.array([0, -9, 5, -4])[n]; c = np.ones((h, w, 3))*[101, 102, 103]+(tone+(big-.5)*34+(mid-.5)*20+(fine-.5)*16)[..., None]
joint = np.exp(-(np.minimum(f, 1-f)/.012)**2); c = mix(c, (52, 51, 50), joint*.85); lip = np.exp(-((f-.035)/.02)**2); c = mix(c, (134, 134, 133), lip*.35*mid)
run = st(noise(R, h, w, 2, 26, 3), .52, .8)*np.exp(-(1-f)/.38); c = mix(c, (58, 55, 52), run*.75); rust = st(noise(R, h, w, 2, 9, 3), .66, .85)*np.exp(-(1-f)/.5); c = mix(c, (92, 66, 48), rust*.6); pits = st(fine*.6+mid*.4, .73, .8); c = mix(c, (48, 48, 48), pits*.8)
save("PourConcrete", c, .86+.1*mid, np.zeros((h, w)), big*1.2+mid*.8-joint*2.2+lip*.6-pits*1.5+n*.35, 1.0)
# POURED 2: cast steel, 2 x 2 m. Sand-cast skin, flow folds, one casting seam up the middle, scale lifting off, brown heat tint. No bolt, no weld.
R = np.random.default_rng(2); h, w, Y, X = grid(2, 2); big, mid, fine = noise(R, h, w, 3, 3), noise(R, h, w, 12, 12), noise(R, h, w, 64, 64, 3); fold = np.abs(noise(R, h, w, 5, 2, 3)-.5)
c = np.ones((h, w, 3))*[63, 64, 67]+((big-.5)*22+(mid-.5)*16+(fine-.5)*20)[..., None]; c = mix(c, (74, 59, 48), st(big*.6+mid*.4, .52, .75)*.55); sc_ = st(mid*.7+fine*.3, .62, .68); c = mix(c, (44, 43, 44), sc_*.6); fl = np.exp(-(fold/.018)**2); c = mix(c, (40, 40, 42), fl*.5)
d = np.abs(X-1+.012*(noise(R, h, w, 9, 1)-.5)); seam = np.exp(-(d/.014)**2); c = mix(c, (104, 104, 106), seam*.6); c = mix(c, (38, 37, 37), np.exp(-((d-.045)/.018)**2)*.6)
save("CastSteel", c, .62+.25*mid, .35+.15*fine, big*.5+mid*.4+fine*.4-sc_*.5-fl*.5+seam*2.2, .5)
# BOLTED 1: salvaged sheet, 2 x 2 m: pieces of four different skins, lapped and riveted, old paint worn through at the edges, rust from every fixing.
R = np.random.default_rng(3); h, w, Y, X = grid(2, 2); big, mid, fine = noise(R, h, w, 4, 4), noise(R, h, w, 16, 16), noise(R, h, w, 64, 64, 3); c = np.ones((h, w, 3))*90.; z = np.zeros((h, w)); edge = np.zeros((h, w)); fix = np.zeros((h, w)); drip = np.zeros((h, w))
for x0, x1, y0, y1, col, rib in ((0, .62, 0, 1.18, (112, 114, 112), 0), (.62, 1, 0, .8, (86, 92, 96), .076), (.62, 1, .8, 2, (120, 117, 108), 0), (0, .62, 1.18, 2, (92, 98, 92), .076), (1, 1.44, 0, 1.4, (96, 97, 99), 0), (1.44, 2, 0, .92, (116, 112, 104), .076), (1.44, 2, .92, 2, (88, 95, 100), 0), (1, 1.44, 1.4, 2, (108, 108, 104), 0)):
    q = (X >= x0)&(X < x1)&(Y >= y0)&(Y < y1); dd = np.minimum(np.minimum(X-x0, x1-X), np.minimum(Y-y0, y1-Y)); r = .5+.5*np.sin(X/rib*2*np.pi) if rib else np.zeros_like(X); c[q] = (np.array(col)+((r-.5)*(26 if rib else 0))[..., None])[q]; z[q] = (r*1.6 if rib else z)[q]; edge[q] = np.exp(-(dd/.014)**2)[q]
    for e in np.arange(.1, 1.9, .2):
        for px, py in ((x0+.045, y0+e), (x1-.045, y0+e), (x0+e, y1-.045)):
            if x0 < px < x1 and y0 < py < y1: g = np.exp(-(((X-px)**2+(Y-py)**2)/.016**2)**2); fix = np.maximum(fix, g); drip = np.maximum(drip, np.exp(-((X-px)/.018)**2)*np.where((Y < py)&q, np.exp(-(py-Y)/.14), 0))
c += ((big-.5)*22+(mid-.5)*18+(fine-.5)*14)[..., None]; worn = st(mid*.6+fine*.4+edge*.35, .66, .74); c = mix(c, (70, 60, 54), worn*.8); c = mix(c, (96, 62, 42), np.clip(drip*.6+edge*st(mid, .45, .7)*.7, 0, 1)); c = mix(c, (42, 40, 40), edge*.75); c = mix(c, (142, 142, 140), fix*.7); c = c*1.18+6
save("SalvageSheet", c, .6+.3*mid, .2+.3*worn, z+mid*.5-edge*1.5+fix*2.5)
# BOLTED 2: frame section, 1 x 1 m: grey primer steel, a bolt every 0.25 m, weld beads across, scuffs.
R = np.random.default_rng(4); h, w, Y, X = grid(1, 1); mid, fine = noise(R, h, w, 6, 6), noise(R, h, w, 32, 32, 3); c = np.ones((h, w, 3))*[122, 124, 126]+((mid-.5)*30+(fine-.5)*22)[..., None]; worn = st(mid*.5+fine*.5, .58, .68); c = mix(c, (80, 62, 50), worn*.7)
bead = np.exp(-(np.abs(((Y+.012*np.sin(X*90)) % .5)-.25)/.018)**2); c = mix(c, (150, 150, 148), bead*.6); c = mix(c, (52, 48, 46), np.exp(-((np.abs((Y % .5)-.25)-.045)/.02)**2)*.6); save("FrameSteel", c, .55+.3*mid, .3+.2*worn, mid*.6+fine*.6+bead*2)
# BOLTED 3: canvas, 2 x 2 m: weave, a sewn patch, seams, damp from below, frost bleach.
R = np.random.default_rng(5); h, w, Y, X = grid(2, 2); big, mid, fine = noise(R, h, w, 3, 3), noise(R, h, w, 14, 14), noise(R, h, w, 128, 128, 2); c = np.ones((h, w, 3))*[116, 113, 104]+((big-.5)*34+(mid-.5)*18+(fine-.5)*22)[..., None]
p = (X > .55)&(X < 1.05)&(Y > .7)&(Y < 1.15); c[p] = c[p]*[.8, .84, .9]; pd = np.minimum(np.abs(X-.8)-.25, 9); box = np.maximum(np.abs(X-.8)-.25, np.abs(Y-.925)-.225); s = np.maximum(np.exp(-(box/.012)**2), np.exp(-((X % 1-.5)/.01)**2)); c = mix(c, (60, 58, 54), s*.7); c = mix(c, (84, 80, 74), st(big*.5+mid*.5, .55, .75)*.55); c = c*1.22
save("Canvas", c, .93+.05*mid, np.zeros((h, w)), big*.6+mid*.35+fine*.3-s*.8)
# BOLTED 4: the colour band, 1 x 1 m: old blue-green paint and tape, brushed on by hand, worn through.
R = np.random.default_rng(6); h, w, Y, X = grid(1, 1); mid, fine = noise(R, h, w, 6, 6), noise(R, h, w, 32, 32, 3); br = noise(R, h, w, 40, 3, 2); c = np.ones((h, w, 3))*[82, 116, 120]+((mid-.5)*26+(br-.5)*30)[..., None]; worn = st(mid*.45+fine*.55, .57, .64); c = mix(c, (102, 98, 92), worn*.85); save("Band", c, .75+.2*mid, .1*worn, br-worn)
# BOLTED 5: tape, 1 x 1 m
R = np.random.default_rng(7); h, w, Y, X = grid(1, 1); mid = noise(R, h, w, 8, 8); lap = ((Y+.12*X*0+.02*np.sin(X*6.283)) % .0625)/.0625; c = np.ones((h, w, 3))*[134, 135, 134]+((mid-.5)*40-(lap < .22)*46)[..., None]; save("Tape", c, .5+.3*mid, np.zeros((h, w)), lap*1.5+mid*.5)
