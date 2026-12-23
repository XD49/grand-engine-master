# ART-HUD-2: the HUD on one grid, bars as glass vessels.   python pieces.py <map folder> [names]
# MODULE: the item slot, 69 px + 6 px gap = a step of 75.  Material code is v02's (shape.py).  Box = the metal's outer edge.  Every size is from the UI Designer's reports/ui/ui-grid-1/positions.json.
import sys, os; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.append(HERE+"/../v02")
import numpy as np; from shape import *; from pieces_v02 import well, corner, panel
SL, SP, FAR, RIM = 69, 75, 60, 6; GW = 294                               # GW: a side block, four columns
def plate(p, w, h, l=0, r=0, b=0, c=7, z=9): p.up(p.cb(-l, 0, w+l+r, h+b, c), z, 2.4)
def strap(p, bits, z=11): [p.up(p.cb(x, .3, w, 5.4, 1.5), z+dz, 1.3) for x, w, dz in bits]; [p.weld(x-.7, .8, x-.7, 5.2, 1.2) for x, w, dz in bits[1:]]        # every bottom block wears the same strap on the same line
def item_bar():
    p = Piece(756, 75, 24, 11); plate(p, 756, 75, b=FAR)
    for i in range(10): well(p, 6+i*SP, 6, SL, SL+FAR, .8, .44, 0)
    strap(p, ((1, 211, .5), (213, 171, 0), (385, 99, .8), (485, 270, .2)))
    for i in range(9):
        x = 6+i*SP+SL; p.up(p.rb(x+.3, 5, SP-SL-.6, 76+FAR, .5), 10.6 if i % 4 else 9.8, 1.6)
        if i in (1, 4, 5, 7): p.weld(x+.6, 6, x+.6, (26, 0, 0, 0, 15, 34, 0, 19)[i-1], .9)
    p.pipe([(25, 3.4), (87, 2.4), (147, 3.2), (185, 2.6), (196, 3.2)], 1.5, 11, "cable", "cut"); [p.clamp(x, 3, 5, 6, 13.6, 1.6) for x in (41, 109, 168)]
    for x, k in ((3.2, "hex"), (752.8, "hex")): p.bolt(x, 14, 2.4, 1.7, False, k); p.bolt(x, 62, 2.4, 1.7, False, "slot" if x < 9 else k)
    for x, k in ((233, "rivet"), (243, "rivet"), (401, "gone"), (467, "slot"), (637, "rivet"), (741, "hex")): p.bolt(x, 3, 2.3, 1.5, False, k)
    p.rub = np.maximum(p.rub, clip(1-np.hypot((p.X-560)/60, (p.Y-3)/6))*.9); p.grind(14); p.ice(.8, 1.6); return p
# ---- glass vessels.  Four layers, bottom to top: housing (in the block), liquid, glass, frost
TX, TL, TR, TB = 12, 243, 10.5, 8.; TY = (22.5, 52.5)                          # tube: visible glass starts at TX, TL long, outer radius TR, bore TB. TY: middles of life and warmth
def nut(p, x, y, w, r, z=8, up=False):                                    # the hex fitting that grips the end of a tube
    a, b = (p.Y-y, p.X-x) if not up else (p.X-x, p.Y-y); d = np.abs(a); q = z+r*.62-np.clip(d-r*.45, 0, 99)*.85; m = np.maximum(d-r, np.abs(b)-w/2); q -= np.clip(1.2+m, 0, 1.2)
    p.H = np.where(m < 0, np.maximum(p.H, q), p.H); p.hit = np.maximum(p.hit, clip(1.3-np.abs(m)/1.4)*.8); p.brass = np.maximum(getattr(p, 'brass', np.zeros(p.sh)), clip(-m*1.5)*(.72+.28*clip(1-np.clip(d-r*.45, 0, 99)/4))*(1-.55*(np.abs(np.abs(b)-w*.22) < .5)))
def trough(p, x, y, l, r=TR, up=False):
    bx = (x-3, y-r-1, l+6, 2*r+2) if not up else (x-r-1, y-3, 2*r+2, l+6); d = p.rb(*bx, 2.5); p.lip(d, 1.5, .8); p.cut(d, 1.2, 1.4, .80); p.settle(*bx, .8)
    a, b = (p.Y-y, p.X-x) if not up else (p.X-x, p.Y-y-l)
    e = (-3, l+3); [nut(p, *((x+c, y) if not up else (x, y+c)), 6, r+1.8, 9.5, up=up) for c in e]
def life_block():                                                        # bottom left: flush left and bottom
    p = Piece(GW, 75, 24, 5); plate(p, GW, 75, l=FAR, b=FAR); strap(p, ((-FAR, 60+118, .3), (119, 174, 0)))
    for y in TY: trough(p, TX, y, TL)
    for y in (12, 42): p.cut(p.rb(261, y, 21, 21, 3), 5.5, 1.3, .45); p.settle(261, y, 21, 21, .6); p.calm(263, y+2, 17, 17, .15, 2)
    for x, y, k in ((289, 16, "hex"), (289, 60, "slot"), (4, 37.5, "slot"), (271.5, 37.6, "rivet")): p.bolt(x, y, 2.4, 1.7, False, k)
    p.bolt(140, 3, 2.3, 1.5, False, "rivet"); p.bolt(216, 3, 2.3, 1.5, False, "gone"); p.weld(60, 37.5, 92, 37.5, 1.1); p.grind(5); p.ice(.8, 1.6); return p
def gun_block():                                                         # bottom right, the mirror of life_block
    p = Piece(GW, 75, 24, 23); plate(p, GW, 75, r=FAR, b=FAR); strap(p, ((1, 174, 0), (176, 118+FAR, .3)))
    well(p, 12, 12, 132, 51, 1., .40, 1., 4, .5); p.calm(14, 14, 128, 47, .22); p.louvre(19, 45, 40, 3, 5.4, .7); p.window(150, 12, 132, 51, 3.2, 6, 3.6); p.calm(190, 16, 88, 43, .1, 8)
    p.weld(147, 16, 147, 50, 1.2)
    for x, y, k in ((5, 15, "hex"), (5, 60, "slot"), (289, 37.5, "hex"), (147, 66, "allen")): p.bolt(x, y, 2.5, 1.7, False, k)
    p.bolt(72, 3, 2.3, 1.5, False, "gone"); p.bolt(150, 3, 2.3, 1.5, False, "rivet"); p.bolt(160, 3, 2.3, 1.5, False, "rivet"); p.grind(5); p.ice(.85, 1.6); return p
def _tile(v, l=0, r=0):                                                   # exactly one slot; two feet stand on the block below, one step of 6 px
    p = Piece(SL, SL, 14, 41+v*13); [p.up(p.rb(x, 60, 10, 20, 1), 5, 1.5) for x in (12, 47) if v < 3]
    if v in (1, 2): [p.up(p.rb(-12, y, 24, 8, 1), 5, 1.5) for y in (14, 47)]
    plate(p, SL, SL, l=l, r=r, c=6); well(p, 6, 6, 57, 57, 1.2, .40, 1., 4, .14); K = (("hex", "slot", "hex", "rivet"), ("rivet", "hex", "gone", "hex"), ("slot", "hex", "rivet", "allen"), ("hex", "gone", "slot", "hex"))[v]; [p.bolt(x, y, 2.6, 1.7, False, k) for (x, y), k in zip(((4, 4), (65, 4), (4, 65), (65, 65)), K)]
    if v == 0: p.weld(65, 18, 65, 42, 1.1)
    if v == 1: p.bend(69, 69, 18, -2, -2, 2)
    if v == 2: p.up(p.cb(20, .3, 27, 6, 1.5), 11, 1.); p.bolt(24, 3.2, 1.7, 1.1, False, "rivet"), p.bolt(43, 3.2, 1.7, 1.1, False, "rivet")
    p.grind(3); p.ice(.75, 1.5); return p
def tile_a(): return _tile(0, l=FAR)
def tile_b(): return _tile(1)
def tile_c(): return _tile(2)
def injector_tile(): return _tile(3, r=FAR)
def injector_feet(): p = Piece(SL, SL, 14, 80); [p.up(p.rb(x, 60, 10, 20, 1), 5, 1.5) for x in (12, 47)]; return p      # under the injector, shown only with the gun block
def clock_tab():
    p = Piece(SL, 30, 14, 77); [p.up(p.rb(x, 22, 10, 18, 1), 5, 1.5) for x in (12, 47)]; p.up(p.cb(0, 0, SL, 30, 5), 8, 2.2); p.window(6, 6, 57, 18, 3., 4, 2.8); p.calm(9, 7, 51, 16, .08, 3); p.weld(18, 28, 40, 28, .9); p.grind(1); p.ice(.7, 1.5); return p
# ---- the vessel's own layers
def _liquid(kind, l, r, up=False, seed=3):
    deep, body, hot = dict(life=((44, 6, 6), (150, 24, 18), (206, 52, 38)), life_low=((96, 10, 8), (214, 34, 24), (255, 96, 70)), warmth=((56, 26, 8), (176, 92, 26), (226, 142, 58)), warmth_low=((70, 26, 14), (160, 82, 44), (206, 140, 96)), stamina=((62, 70, 78), (164, 176, 188), (222, 232, 240)))[kind]
    W, H = (l, 2*r) if not up else (2*r, l); p = Piece(int(np.ceil(W)), int(np.ceil(H)), 6, seed); a, b = (p.Y-r, p.X) if not up else (p.X-r, l-p.Y); d = a/r
    end = b-(l-5+5*d*d); m = (np.abs(d) < 1) & (end < 0) & (b > 0)                                      # the end is hollow: the liquid climbs the wall
    p.H = np.where(m, 2+np.sqrt(np.maximum(r*r-a*a, 0))*.5, -1.); q = clip(np.sqrt(np.maximum(1-d*d, 0))); n = fbm(p.sh, 26, seed, 3); L = clip(q**1.7*1.02+(n-.5)*.4); c = lin(deep)*(1-L[..., None])+lin(body)*L[..., None]
    g = np.exp(-((d-.42)/.26)**2)*(.55+.45*n); c = c*(1-g[..., None])+lin(hot)*g[..., None]                  # light from the top left gathers low in the liquid
    s = clip((d-.55)*3)*clip((fbm(p.sh, 7, seed+4, 2)-.42)*5)*.6; c = c*(1-s[..., None]*.75)                  # silt on the bottom
    e = clip(1.5-np.abs(end+1.7)/1.0)*(1-.35*np.abs(d)**3)*.95; c = c*(1-e[..., None])+lin((238, 234, 224))*e[..., None]   # the level: a pale skin about 2 px wide, so it reads by brightness and not by colour alone
    k = np.random.default_rng(seed)
    for _ in range(max(3, int(l/26))): t, v, z = k.uniform(4, l-8), k.uniform(-.7, -.2)*r, k.uniform(.5, 1.3); h = np.hypot(b-t, a-v); o = np.exp(-((h-z)/.32)**2)*.7; c = c*(1-o[..., None])+lin(hot)*o[..., None]
    p.C, p.M, p.R, p.see = clip(c*1.25), np.zeros(p.sh), np.full(p.sh, .75), np.ones(p.sh); return p
def _glass(l, r, up=False, seed=7, marks=8, low=.25, worn=1.):           # only what the glass adds: mirror lines, dirt, scratches, etched marks. finish.py turns black into clear
    W, H = (l, 2*r) if not up else (2*r, l); p = Piece(int(np.ceil(W)), int(np.ceil(H)), 6, seed); a, b = (p.Y-r, p.X) if not up else (p.X-r, l-p.Y); d = a/r; m = (np.abs(d) < 1) & (b > 0) & (b < l); p.H = np.where(m, 2+np.sqrt(np.maximum(r*r-a*a, 0)), -1.)
    A = np.zeros(p.sh); c = np.zeros(p.sh+(3,))
    def on(col, k): nonlocal A, c; k = clip(k)*m; c = c*(1-k[..., None])+lin(col)*k[..., None]; A = A*(1-k)+k
    on((7, 9, 11), clip((np.abs(d)-.72)*3.6)*.80)                                                            # the thick wall of the tube, seen edge on
    n, f = fbm(p.sh, 22, seed, 3), fbm(p.sh, 5, seed+1, 2)
    on((52, 44, 34), clip((d-.38)*1.7)*clip((n-.30)*2.4)*.62*worn); on((58, 52, 42), clip(1-np.minimum(b, l-b)/(7+16*n))*.72*worn); on((74, 70, 60), clip((n-.60)*6)*(.4+.6*f)*.34*worn)             # silt outside on the underside, crud at the fittings, finger smears
    for t in (.56, .815): on((62, 40, 26), np.exp(-((b-l*t-2*(n-.5))/.7)**2)*clip((f-.35)*3)*.5*worn)         # old tide lines: the level stood here for a long time
    for i in range(1, marks):
        t = i/marks; big = i % 4 == 0; on((198, 204, 204), (np.abs(b-l*t) < .5)*(d < (-.10 if big else -.42))*(d > -.86)*clip((fbm(p.sh, 9, seed+9, 2)-.28)*5)*.62)
    if low: on((226, 226, 214), (np.abs(b-l*low) < 2.1)*.80), on((196, 26, 20), (np.abs(b-l*low) < 1.05)*clip((f-.18)*6)*.98)                                   # one red enamel line with pale edges round the tube: seen on red liquid and on the dark bore
    w = .55+.45*clip((fbm(p.sh, 30, seed+5, 2)-.30)*5); f1 = clip(np.minimum(b, l-b)/9)
    on((226, 236, 244), np.exp(-((d+.50)/.115)**2)*.80*w*f1); on((190, 204, 216), np.exp(-((d+.26)/.20)**2)*.16*w*f1); on((170, 186, 200), np.exp(-((d-.80)/.07)**2)*.42*w*f1)     # the long window light on a round glass, and its answer below
    sc = Image.new("L", (p.sh[1], p.sh[0])); D = ImageDraw.Draw(sc); g = np.random.default_rng(seed+2)
    for _ in range(int(l/5)): x, y, L, q = g.uniform(0, p.sh[1]), g.uniform(0, p.sh[0]), g.uniform(8, 60), g.normal(.25, .5)+(1.57 if up else 0); D.line([(x, y), (x+L*np.cos(q), y+L*np.sin(q))], fill=int(g.uniform(80, 255)))
    on((150, 158, 164), ND.gaussian_filter(np.asarray(sc, float)/255, .6)*.55*worn)
    p.C, p.M, p.R, p.see = c, np.zeros(p.sh), np.clip(.10+A*.55, .05, .8), A; return p
def frost():                                                             # on the warmth tube: crust on glass and lip. The game shows it where frost_mask.png is above the warmth level
    p = Piece(TL, int(2*TR), 8, 61); d = (p.Y-TR)/TR; n, f = fbm(p.sh, 13, 61, 4), fbm(p.sh, 3.2, 62, 2); fern = np.maximum(clip(1-np.abs(fbm(p.sh, 10, 63, 3)-.5)*10), .8*clip(1-np.abs(fbm(p.sh, 4.5, 64, 2)-.5)*7)); i = (np.abs(d) < 1) & (p.X > 0) & (p.X < TL)
    a = i*clip(.06+.50*fern+.75*(n-.45)+.10*f+.55*clip((np.abs(d)-.5)*2)); up = p.Y+1.2; dn = 2*TR+1.2-p.Y; cr = np.zeros(p.sh)
    for s, y in ((1, up), (2, dn)): h = .6+3.2*fbm((8, p.sh[1]), 22, 65+s, 3)[3]; cr = np.maximum(cr, ((y < h) & (y > -3.4*fbm((8, p.sh[1]), 9, 67+s, 2)[3]) & (p.X > -1) & (p.X < TL+1))*(.65+.5*f))
    p.H = np.where(np.maximum(a, cr) > .12, 3+np.maximum(ND.gaussian_filter(a, 2)*1.3+i*np.sqrt(np.maximum(TR*TR-(p.Y-TR)**2, 0))*.5, ND.gaussian_filter(cr, 1.5)*5), -1.); k = clip(np.maximum(a, cr))
    p.C = lin((150, 168, 186))*(1-k[..., None])+lin((214, 224, 234))*k[..., None]; p.M = np.zeros(p.sh); p.R = np.full(p.sh, .6); p.see = clip(np.maximum(a*.92, cr*1.3)); return p
def liquid_life(): return _liquid("life", TL, TB)
def liquid_life_low(): return _liquid("life_low", TL, TB)
def liquid_warmth(): return _liquid("warmth", TL, TB, seed=13)
def liquid_warmth_low(): return _liquid("warmth_low", TL, TB, seed=13)
def glass_life(): return _glass(TL, TR)
def glass_warmth(): return _glass(TL, TR, seed=17)
# ---- stamina in glass, the option.  B stands where the decided line stands; C lies over the item bar, four columns wide
VL, VR, VB = 138, 7, 4.8; HL, HR, HB = 266, 8, 5.6
def stamina_hand(): p = Piece(20, 158, 12, 9); p.up(p.rb(1, 8, 18, 142, 3), 6, 1.8); trough(p, 10, 10, VL, VR, True); p.bolt(3, 100, 1.6, 1.2, False, "slot"); p.weld(17.6, 40, 17.6, 58, .8); p.grind(2); p.ice(.7, 1.6); return p
def stamina_bar():
    p = Piece(GW, 24, 14, 33); [p.up(p.rb(x, 14, 10, 20, 1), 5, 1.5) for x in (30, 254)]; p.up(p.cb(0, 0, GW, 24, 5), 8, 2.2); trough(p, 14, 12, HL, HR); p.weld(120, 1.6, 150, 1.6, .9); p.grind(2); p.ice(.7, 1.5); return p
def liquid_hand(): return _liquid("stamina", VL, VB, True, 23)
def liquid_hand_low(): return _liquid("life_low", VL, VB, True, 23)
def liquid_bar(): return _liquid("stamina", HL, HB, seed=29)
def liquid_bar_low(): return _liquid("life_low", HL, HB, seed=29)
def glass_hand(): return _glass(VL, VR, True, 27, 10, .30)
def glass_bar(): return _glass(HL, HR, seed=37, marks=10, low=.30)
# ---- pack open: one door as wide as the item bar, over the same ten columns; the state list is as high
PH = 492; HD = 48; ROWS = 6                                              # six rows of five = 30 places (director, 12-23: 10 on the bar + 30) + head + rim
def pack_panel():
    w, h = 756, PH; p = Piece(w, h, 24, 71); plate(p, w, h, b=4, c=9, z=8.6)                                                            # stands on the item bar: a thin lip closes the last gap
    for x in (6, 381): well(p, x, 6, 369, 36, .9, .22, 0, 3, .6)
    for r in range(ROWS):
        for i in range(5): well(p, 6+i*SP, HD+r*SP, SL, SL, .8, .42, 0, 3, .3)
        well(p, 381, HD+r*SP, 369, SL, .9, .42, 0, 3, .3); p.up(p.rb(6, HD+r*SP-5.4, 369, 4.8, 1), 10 if r != 2 else 9.2, 1.4); p.up(p.rb(381, HD+r*SP-5.4, 369, 4.8, 1), 10, 1.4)
    p.up(p.rb(375.4, 3, 5.2, h, .8), 11.5, 1.6); [p.weld(378, y, 378, y+22, 1.1) for y in (60, 214, 366)]                                    # the post in the middle stands on the gap between slot 5 and 6
    for c in ((0, 0, 1, 1, "hex"), (w, 0, -1, 1, "hex")): corner(p, *c[:4], 17, 2.2, 3.2, c[4])
    p.louvre(292, 13, 44, 3, 6.6, 1.); p.stencil("07", 344, 13, 21, worn=.42); p.stamp("44-0712-K", 128, 17, 11, .9); p.up(p.cb(560, .4, 74, 5.4, 1.5), 12, 1.2); p.stamp("REP 2", 620, 17, 11, .9)
    for x, y, k in ((120, 3, "rivet"), (132, 3, "rivet"), (250, 3, "hex"), (566, 3.2, "rivet"), (628, 3.2, "rivet"), (3, 150, "slot"), (3, 300, "hex"), (3, 452, "slot"), (w-3, 200, "hex"), (w-3, 318, "slot"), (w-3, 436, "hex")): p.bolt(x, y, 2.4, 1.7, False, k)
    p.calm(10, 10, 66, 28, .12); p.calm(385, 10, 96, 28, .12); p.bend(w, 110, 26, -2, 0, 1.4); p.grind(20); p.ice(.85, 1.7); return p
LW = 444
def list_panel():
    w, h = LW, 225; p = Piece(w, h, 24, 78); plate(p, w, h, l=FAR, b=4, c=9, z=8.6)
    for r in range(3): well(p, 6, 6+r*SP, 432, SL, .9, .42, 0, 3, .3); p.up(p.rb(6, r*SP+.6, 432, 4.8, 1), 10, 1.4) if r else None; p.calm(76, 9+r*SP, 350, 62, .14)
    p.window(357, 12, 75, 24, 2.6, 5, 3.); p.calm(364, 14, 60, 20, .1, 3); corner(p, w, 0, -1, 1, 17, 2.2, 3.2, "hex")
    for x, y, k in ((60, 3, "hex"), (150, 3, "rivet"), (162, 3, "rivet"), (330, 3, "slot"), (w-3, 130, "slot"), (3, 77.5, "hex"), (3, 153, "gone")): p.bolt(x, y, 2.4, 1.7, False, k)
    p.bend(w, 176, 24, -2, 0, 1.4); p.grind(12); p.ice(.85, 1.7); return p
# ---- small parts, on the module too
def climb_line(): p = Piece(12, 144, 12, 9); p.up(p.rb(0, 0, 12, 144, 2), 7, 1.8); p.cut(p.rb(3, 3, 6, 138, 1), 1., .8, .6); p.calm(3, 3, 6, 138, .1, 1); p.weld(10.8, 40, 10.8, 58, .8); p.grind(3); p.ice(.7, 1.5); return p
def prompt_plate(w=171):
    p = Piece(w, 48, 14, 31); p.up(p.cb(0, 0, w, 48, 7), 9, 2.4); well(p, 6, 6, w-12, 36, 1.4, .40, 1., 4, .2); p.up(p.rb(9, 9, 30, 30, 4), 8, 2.6); p.cut(p.rb(12, 12, 24, 24, 3), 6.6, .8, .35); p.calm(12, 12, 24, 24, .1, 2)
    for x, y, k in ((3.2, 24, "hex"), (w-3.2, 13, "rivet"), (w-3.2, 35, "slot")): p.bolt(x, y, 2.3, 1.6, False, k)
    p.weld(10, 46, 30, 46, 1.); p.grind(3); p.ice(.8, 1.7); return p
def hold_bar(w=171): p = Piece(w, 15, 10, 32); p.up(p.rb(0, 0, w, 15, 3), 6, 1.8); p.cut(p.rb(6, 5, w-12, 5, 1), 1., .8, .6); p.calm(6, 5, w-12, 5, .1, 1); p.weld(w*.7, 1, w*.7, 4, .9); p.grind(1); return p
RAW = "liquid_life liquid_life_low liquid_warmth liquid_warmth_low glass_life glass_warmth frost liquid_hand liquid_hand_low liquid_bar liquid_bar_low glass_hand glass_bar".split()
ALL = [f for f in (item_bar, life_block, gun_block, tile_a, tile_b, tile_c, injector_tile, injector_feet, clock_tab, stamina_hand, stamina_bar, pack_panel, list_panel, climb_line, prompt_plate, hold_bar)]+[globals()[n] for n in RAW]
if __name__ == "__main__":
    O, *N = sys.argv[1:]; os.makedirs(O, exist_ok=True)
    for f in ALL:
        n = f.__name__
        if N and n not in N: continue
        p = f(); p = p if n in RAW else p.maps()
        if hasattr(p, 'brass'): b = p.brass*(1-.6*clip((fbm(p.sh, 9, 5, 3)-.5)*5)); p.C = p.C*(1-b[..., None])+lin((132, 118, 88))*(.75+.5*fbm(p.sh, 3, 6, 2)[..., None])*b[..., None]; p.M = np.maximum(p.M*(1-b), b*.55)      # old dull brass fittings
        p.save(f"{O}/{n}.npz"); print(n, p.sh, round(float(p.H.max()), 1), bool(np.isnan(p.C).any() or np.isnan(p.H).any()), flush=True)
