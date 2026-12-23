# ART-CLIFF-2 / 1b: the rock face as one height picture, y = depth(x, z). Beds climb to the right and run on through every join; long cracks run up through the rows.
# Metres, Z up, the front looks to -Y. A piece is 8 m wide (x -4..4) and 8 m high; the row above stands 8 m up and SET back. All pieces share the same border on all four sides.
import numpy as np, random
SET = 2.0; K0, K1 = -8, 12
H = [.713, 2.217, 5.013, 6.321]                                                   # where the bed lines meet the left end; each climbs to the next one at the right end
hk = lambda k: H[k % 4]+8*(k//4)
WAVE = np.array([(-4, 0), (-3.2, .2), (-3.0, -.25), (-1.7, .1), (-1.5, -.1), (2.05, .75), (2.3, -.45), (4, 0)])      # the join between two rows climbs with the beds and drops at the cracks
wave = lambda x: np.interp(x, WAVE[:, 0], WAVE[:, 1])
sm = lambda a, b, x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a), 0, 1))
def zig(pts, z): p = sorted(pts); q = [(p[-1][0]-8, p[-1][1])]+p+[(p[0][0]+8, p[0][1])]; return np.interp(np.mod(z, 8), [a for a, _ in q], [b for _, b in q])      # a cracked line through (height, place), again every 8 m
CR = [([(1.0, -3.2), (2.9, -2.9), (3.3, -2.65), (6.6, -3.05)], .55), ([(.5, -1.75), (3.6, -2.0), (4.0, -1.7), (7.4, -1.6)], .16), ([(1.8, 2.1), (5.4, 2.45), (5.8, 2.05)], .6)]    # the shared long cracks: line, depth
# the columns between them: how far back (+) or out (-), how much the face is turned, which bed lines step
COL = [(0., .10, (1, 0, 1, 0)), (.12, .34, (0, 1, 0, 1)), (-.34, -.07, (1, 0, 0, 1)), (0., .10, None)]
MID = [0, -2.4, .2, 0]
def line(k, x): return hk(k)+(hk(k+1)-hk(k))*(x+4)/8+.10*np.sin((x+4)*np.pi/8)*np.sin(x*1.7+k)
def rnd(*a): v = np.sin(sum(n*c for n, c in zip(a, (12.9898, 78.233, 37.719, 9.17))))*43758.5453; return (v-np.floor(v))*2-1
def cols(x, z, extra=()):
    j = np.zeros(x.shape, int)
    for i, (p, _) in enumerate(CR): j = np.where(x > zig(p, z), i+1, j)
    e = np.zeros(x.shape, int)
    for p, _ in extra: e = e+(x > zig(p, z))
    return j, e
def beds(x, z, on):
    """on(k): does bed line k step here? -> lowest line under the point, that line's and the next one's height"""
    lo, hi, n = np.full(x.shape, -99.), np.full(x.shape, 99.), np.full(x.shape, K0)
    for k in range(K0, K1):
        L, o = line(k, x), on(k); a = o & (L <= z); n = np.where(a, k, n); lo = np.where(a, L, lo); hi = np.where(o & (L > z) & (L < hi), L, hi)
    return n, lo, hi
def stepped(z, lo, hi, step): th = hi-lo; c = (lo+hi)/2; return c*SET/8+(z-c)*(SET/8-step/th)       # a face steeper than the whole cliff, then a small step back at its top
def shared(x, z, step=.24):
    """the border's face, the same for all pieces: again every 8 m along, and every 8 m up"""
    j, _ = cols(x, z); on = lambda k: np.choose(j, [np.full(x.shape, bool(c[2][k % 4]) if c[2] else bool(COL[0][2][(k+1) % 4])) for c in COL]); n, lo, hi = beds(x, z, on)
    t = np.where(j == 3, x-4, np.where(j == 0, x+4, x-np.array(MID)[j])); y = stepped(z, lo, hi, step)+np.array([c[0] for c in COL])[j]+np.array([c[1] for c in COL])[j]*t
    for p, d in CR: y = y+d*np.clip(1-np.abs(x-zig(p, z))/.24, 0, 1)
    return y, j, n, lo, hi
A, G, RISE = .04, .42, .74                                               # going up d metres (d to 0.74) the face goes back at most A + G*d: 0.33 m over 0.69 m, where a hand needs 0.40 m (60 degrees). The rest is room for the low poly
def noledge(y, z, A=A, G=G):
    dz = z[0, 1]-z[0, 0]; n = int(RISE/dz+.999); y = y.copy(); w = A+G*dz*np.arange(1, n+1)[None, :]
    for j in range(y.shape[1]-2, -1, -1): q = y[:, j+1:j+1+n]; y[:, j] = np.maximum(y[:, j], (q-w[:, :q.shape[1]]).max(1))
    return y
def rim(x):
    """the line where one row meets the next"""
    dz = .05; z = wave(x[:, :1])+np.arange(0, 60)[None, :]*dz; return noledge(shared(np.repeat(x[:, :1], z.shape[1], 1), z)[0], z)[:, :1]
def legal(y, x, z, G=G):
    """no hold inside the piece, nor between it and ANY piece above or below: each side of the join may use half of it"""
    B = rim(x); d0, d1 = z-z[:, :1], z[:, -1:]-z; y = np.minimum(y, B+A/2+G*d0); y = np.maximum(y, B+SET-A/2-G*d1); y = noledge(y, z, A, G); y = np.minimum(y, B+A/2+G*d0); y[:, :1] = B; y[:, -1:] = B+SET; return y
def inner(x, z, e=.9, r=1.1): return sm(.1, e, 4-np.abs(x))*sm(.05, r, z-wave(x))*sm(.05, r, 8+wave(x)-z)
