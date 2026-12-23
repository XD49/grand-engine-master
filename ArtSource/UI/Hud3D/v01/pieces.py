# the HUD hardware, piece by piece, at the approved places (UI-FRAME-1).   python pieces.py <map folder> [names]
import sys, os, numpy as np; from shape import *
SL, SP = 69, 75; WP = 162                                                   # WP: the prompt plate for the word 'search'; longer words stretch its middle
def frame(p, x, y, w, h, z=8, grow=0, lug=0, c=6):                         # a burned plate with a round bar welded round its edge
    d = p.cb(x-grow, y-grow, w+2*grow, h+2*grow, c); p.up(d, z, 2.4); return d
def rail(p, d, off, z, r): p.tube(d+off, z, r)
def well(p, x, y, w, h, z=1.2, dark=.45, lip=1.3, r=3): d = p.rb(x, y, w, h, r); p.lip(d, 1.9, lip) if lip else None; p.cut(d, z, 1.6, dark); return d
def corner(p, x, y, sx, sy, a=17, t=2.2, b=4., b2=None):                    # a gusset: a cut-corner plate on top, one bolt
    x0, y0 = (x if sx > 0 else x-a), (y if sy > 0 else y-a); d = np.maximum(p.cb(x0, y0, a, a, 4), ((p.X-x)*sx+(p.Y-y)*sy-a*1.25)*.7071); z = float(np.median(p.H[(d < -1)])) if (d < -1).any() else 8; p.up(d, z+t, 1.1); q = a*.42; p.bolt(x+sx*q, y+sy*q, b2 or b)
# ---------------------------------------------------------------- full weight
def item_bar():
    p = Piece(762, 81, 20, 11); G = 7
    for x in (-15, 762-13): d = p.cb(x, 12, 28, 57, 6); p.up(d, 5, 2)                                        # end lugs
    d = p.cb(-G, -G, 762+2*G, 81+2*G, 8); p.up(d, 9, 2.6)
    for i in range(10): well(p, 9+i*SP, 6, SL, SL, .8, .50, 0)
    p.up(p.cb(-3, -5.5, 768, 7.5, 2), 11.5, 1.6); p.up(p.cb(-3, 79, 768, 7.5, 2), 11.5, 1.6)                  # upper and lower strap
    for i in range(9): x = 9+i*SP+SL; p.up(p.rb(x+.3, 5, SP-SL-.6, 71, .5), 10.6, 1.8)                        # bars between the slots
    for x in (-8.5, 770.5): p.bolt(x, 21, 4.2), p.bolt(x, 60, 4.2)
    for i in (2, 5, 8): p.up(p.cb(9+i*SP-12, -6.5, 18, 9.5, 2.5), 13.4, 1.2), p.bolt(9+i*SP-3, -1.8, 2.9, 2.), p.up(p.cb(9+i*SP-12, 78, 18, 9.5, 2.5), 13.4, 1.2), p.bolt(9+i*SP-3, 82.8, 2.9, 2.)
    for x in (-7., 769.): p.weld(x, 14, x, 67, 1.5)
    p.grind(); p.ice(.95, 2.6); return p
def slot_selected():                                                     # four bright worn clamps and a bar round the slot in his hand; drops over slot n
    p = Piece(SL, SL, 10, 12); d = p.rb(0, 0, SL, SL, 3); k = np.abs(d+.6)-3.1; p.H = np.where(k < 0, 13.5-np.clip(1.3+k, 0, 1.3), p.H); p.bare = (k < 0)*.93
    for sx, x in ((1, -3.6), (-1, SL+3.6)):
        for sy, y in ((1, -3.6), (-1, SL+3.6)): c = np.minimum(np.maximum(np.abs((p.X-x)*sx-8)-8, np.abs((p.Y-y)*sy-2.6)-2.6), np.maximum(np.abs((p.X-x)*sx-2.6)-2.6, np.abs((p.Y-y)*sy-8)-8)); p.up(c, 15.2, 1.2)
    p.bare = (p.H > 0)*.95; p.grind(3); return p
def gun_housing():
    p = Piece(312, 104, 20, 23); G = 7; p.up(p.cb(-G, -G, 312+2*G, 104+2*G, 11), 9, 2.8); p.up(p.cb(1, -1, 187, 106, 7), 11, 1.6); p.up(p.cb(186, -1, 126, 106, 9), 13, 2.)
    p.weld(187, 6, 187, 98, 1.6); well(p, 12, 10, 172, 84, 1., .48, 1.2, 4); p.window(194, 12, 106, 80, 3.2, 9, 5.5)
    for x, y in ((-1, -1), (-1, 105)): p.bolt(x+1.5, y+(1.5 if y < 50 else -1.5), 4.6)
    for x, y in ((190.5, 4.5), (306.5, 4.5), (190.5, 99.5), (306.5, 99.5)): p.bolt(x, y, 3.9)
    p.up(p.cb(66, 97.5, 62, 12, 4), 13.5, 1.4); p.bolt(75, 103.5, 3.2); p.bolt(119, 103.5, 3.2); p.grind(); p.dent(150, -2, 9, 1.6); p.ice(1., 2.8); return p
def injector_frame():
    p = Piece(64, 64, 18, 51); p.up(p.cb(18, 58, 11, 18, 2), 5, 1.5); p.up(p.cb(41, 58, 11, 18, 2), 5, 1.5); p.up(p.cb(-5, -4, 74, 73, 8), 9, 2.4); well(p, 5, 5, 54, 54, 1., .48, 1., 3); p.up(p.cb(29, 27, 34, 36, 4), 8.5, 1.8); p.window(34, 32, 24, 26, 3.6, 4, 3.2)
    for x, y in ((.2, .8), (63.8, .8), (.2, 63.8)): p.bolt(x, y, 3.4)
    p.grind(3); p.ice(1., 2.4); return p
def clock_tab():
    p = Piece(74, 28, 14, 77); p.up(p.cb(-4, -3, 82, 34, 7), 8, 2.2); p.window(5, 5, 64, 19, 3., 6, 3.6)
    for x in (-.6, 74.6): p.bolt(x, 14, 2.6, 1.8, False)
    p.grind(1); p.ice(.8, 2.); return p
def tile_frame():
    p = Piece(64, 64, 14, 41); p.up(p.cb(-3, -3, 70, 70, 9), 8, 2.4); well(p, 9, 9, 46, 46, 1.4, .46, 1.5, 5)
    for x in (4, 60):
        for y in (4, 60): p.bolt(x, y, 3.3)
    p.grind(3); p.ice(.95, 2.2); return p
def life_housing():                                                      # v05: same box, same slot, two end bolts, one rim. Ice comes from its own strip
    p = Piece(358, 24, 14, 5); p.up(p.rb(0, 0, 358, 24, 5), 8, 2.); p.lip(p.rb(9, 6, 340, 12, 1.5), 1.6, .9); p.cut(p.rb(9, 6, 340, 12, 1.5), 1.2, 1., .30)
    for q in (.25, .5, .75): p.H = np.where((np.abs(p.X-9-340*q) < .6) & (p.Y > 14.6) & (p.Y < 18), 4., p.H)
    p.bolt(4.6, 12, 2.7, 1.7, False); p.bolt(353.4, 12, 2.7, 1.7, False); p.grind(6); return p
def life_ice():                                                          # rime with spikes on both rims, full length: the game shows its left part, as in v05
    p = Piece(358, 24, 14, 6); g = np.random.default_rng(9); a = np.zeros(p.sh)
    for s in (-1, 1):
        d = (p.Y if s < 0 else 24-p.Y); crust = 1-np.clip(d-(1.6+3.2*fbm((8, p.sh[1]), 26, 60+s, 3)[3]), 0, 1)/1.; crust = np.where((d > -1.4) & (p.X > -1) & (p.X < 359), crust, 0); a = np.maximum(a, crust*(.45+.5*fbm(p.sh, 6, 61+s)))
        for _ in range(58): x, h, b, l = g.uniform(0, 357), g.uniform(3, 8.6), g.uniform(1., 2.3), g.uniform(-1.8, 1.8); t = np.clip(-d/h, 0, 1); q = np.abs(p.X-x-l*t)/(b*(1-t)+.01); a = np.maximum(a, np.where((d < 1) & (-d < h) & (q < 1), (1-q)*.75+.25, 0))
    a[(p.rb(9, 6, 340, 12, 1.5) < .4)] = 0; a[a < .2] = 0; p.iced = a; p.H = np.where(a > 0, 6+a*3., -1.); return p
def plus_plate():
    p = Piece(24, 24, 10, 8); p.up(p.cb(0, 0, 24, 24, 5), 7, 2.); p.cut(p.rb(3.5, 3.5, 17, 17, 3), 2.5, 1.2, .5); p.grind(1); p.ice(.6, 1.4); return p
def climb_line():
    p = Piece(13, 158, 12, 9); p.up(p.rb(0, 0, 13, 158, 3), 7, 2.); p.cut(p.rb(4, 4, 5, 150, 1), 1., .8, .6); p.up(p.cb(-2.5, -4, 18, 9, 3), 9, 1.6); p.up(p.cb(-2.5, 153, 18, 9, 3), 9, 1.6); p.bolt(1.4, .4, 2., 1.4, False); p.bolt(11.6, 157.6, 2., 1.4, False); p.grind(3); p.ice(.8, 2.); return p
def prompt_plate(w=WP):
    p = Piece(w, 48, 14, 31); p.up(p.cb(-4, -3, w+8, 54, 9), 8, 2.4); well(p, 5, 5, w-10, 38, 1.4, .46, 1.2, 4); p.up(p.rb(10, 9, 30, 30, 4), 7.5, 2.6); p.cut(p.rb(13, 12, 24, 24, 3), 6.3, .8, .35)
    for x in (.4, w-.4): p.bolt(x, 24, 2.8, 1.9, False)
    p.grind(3); p.ice(.9, 2.2); return p
def hold_bar(w=WP-2): p = Piece(w, 13, 10, 32); p.up(p.rb(0, 0, w, 13, 3), 6, 1.8); p.cut(p.rb(4, 4, w-8, 5, 1), 1., .8, .6); p.grind(1); return p
def panel(p, w, h, G=7):
    p.up(p.cb(-G, -G, w+2*G, h+2*G, 12), 8, 2.6); p.up(np.maximum(p.cb(-G+1.5, -G+1.5, w+2*G-3, h+2*G-3, 11), -p.rb(9, 9, w-18, h-18, 3)), 11, 2.); p.H = np.where(p.rb(9.5, 9.5, w-19, h-19, 3) < 0, np.minimum(p.H, 4.5), p.H); p.dark = (p.rb(9.5, 9.5, w-19, h-19, 3) < 0)*.18
    for sx, x in ((1, -G-2), (-1, w+G+2)):
        for sy, y in ((1, -G-2), (-1, h+G+2)): corner(p, x, y, sx, sy, 27, 2.4, 4.4)
    n = max(1, round(w/190))
    for i in range(1, n+1):
        x = w*i/(n+1)
        for y in (1., h-1.): p.bolt(x, y, 3.4)
    for y in ([h/2] if h > 230 else []): p.bolt(1, y, 3.4), p.bolt(w-1, y, 3.4)
    p.weld(9.8, 40, 9.8, h*.45, 1.3); p.weld(w-9.8, h*.55, w-9.8, h-34, 1.3)
def pack_panel():
    p = Piece(393, 354, 20, 71); panel(p, 393, 354)
    for i in range(20): well(p, 12+i % 5*SP, 42+i//5*SP, SL, SL, .8, .50, .0)
    for i in range(5): d = p.rb(8.5, 38.5+i*SP, 376, 3., 1); p.up(d, 6.2, 1.)
    p.grind(26); p.ice(1., 3.); return p
def hand_panel():
    p = Piece(405, 183, 20, 73); panel(p, 405, 183)
    for i in range(2): well(p, 16, 42+i*66, 373, 60, .9, .50, 1.)
    p.grind(12); p.ice(1., 3.); return p
def list_panel():
    p = Piece(565, 264, 20, 78); panel(p, 565, 264); p.window(467, 15, 80, 28, 2.6, 6, 4)
    for i in (1, 2): p.up(p.rb(16, 88*i+4.2, 533, 2.6, 1), 6., 1.)
    p.grind(20); p.ice(1., 3.); return p
def map_ring(light=False):
    R, r = 408, 376; p = Piece(2*R, 2*R, 24, 3); d = np.hypot(p.X-R, p.Y-R); an = np.arctan2(p.Y-R, p.X-R)
    if not light:
        for a in (45, 135, 225, 315):                                    # feet, as in the layout, turned to the ring
            c, s = np.cos(np.radians(a)), np.sin(np.radians(a)); u, v = (p.X-R)*c+(p.Y-R)*s-R-1, -(p.X-R)*s+(p.Y-R)*c; k = np.maximum(np.abs(u)-34, np.abs(v)-34+np.clip(u, 0, 99)*.45); p.up(k, 6, 2.4)
        p.up(np.abs(d-(R+r)/2)-(R-r)/2-2, 11, 3.); p.up(np.abs(d-R+3)-4.5, 13.5, 2.); s = np.abs(d-r-3.5)-4.5; p.up(s, 15, 2.2)
        for a in range(0, 360, 15): p.bolt(R+np.cos(np.radians(a+7.5))*(R-14.5), R+np.sin(np.radians(a+7.5))*(R-14.5), 5. if a % 45 else 5., 3.)
        for a in (45, 135, 225, 315): p.bolt(R+np.cos(np.radians(a))*(R+21), R+np.sin(np.radians(a))*(R+21), 6., 3.2)
        for a in range(0, 360, 45): x, y = np.cos(np.radians(a)), np.sin(np.radians(a)); p.weld(R+x*(r+9), R+y*(r+9), R+x*(R-7), R+y*(R-7), 1.8)
    else:
        p.up(np.abs(d-r-4)-5, 9, 2.2)
        for a in (45, 135, 225, 315): k = np.maximum(np.abs(d-r-12)-13, (np.abs((an-np.radians(a)+np.pi) % (2*np.pi)-np.pi)*R-46)); p.up(k, 11, 2.); [p.bolt(R+np.cos(np.radians(a+q))*(r+13), R+np.sin(np.radians(a+q))*(r+13), 4.6) for q in (-5, 5)]
    p.H[d < r+.2] = -1; p.grind(90); p.H[d < r+.2] = -1; p.ice(1., 3., True); p.iced[d < r+.2] = 0; p.H[d < r+.2] = -1; return p
FULL = {f.__name__: f for f in (item_bar, slot_selected, gun_housing, injector_frame, clock_tab, tile_frame, life_housing, life_ice, plus_plate, climb_line, prompt_plate, hold_bar, pack_panel, hand_panel, list_panel, map_ring)}
if __name__ == "__main__":
    O, *N = sys.argv[1:]; os.makedirs(O, exist_ok=True); ALL = dict(FULL)
    try: import light; ALL.update(light.LIGHT)
    except ImportError: pass
    for n, f in ALL.items():
        if N and n not in N: continue
        p = f().maps(); p.save(f"{O}/{n}.npz"); print(n, p.sh, round(float(p.H.max()), 1), "ice %", round(100*float((p.iced > .3).sum()/(p.H > -.5).sum()), 1), flush=True)
