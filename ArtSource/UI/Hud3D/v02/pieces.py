# the HUD hardware, full weight, cut from the same lockers and hulls he walks past.   python pieces.py <map folder> [names]
# Pieces on a screen edge have no rim there: the plate runs on past the screen.
import sys, os, numpy as np; from shape import *
SL, SP = 69, 75; WP = 162; FAR = 60                                       # WP: the prompt plate for the word 'search'; longer words stretch its middle
def well(p, x, y, w, h, z=1.2, dark=.36, lip=1.3, r=3, calm=.25): d = p.rb(x, y, w, h, r); p.lip(d, 1.9, lip) if lip else None; p.cut(d, z, 1.6, dark); p.calm(x+3, y+3, w-6, h-6, calm); p.settle(x, y, w, min(h, 69 if h > 120 else h)); return d
def corner(p, x, y, sx, sy, a=17, t=2.2, b=4., kind=None):
    x0, y0 = (x if sx > 0 else x-a), (y if sy > 0 else y-a); d = np.maximum(p.cb(x0, y0, a, a, 4), ((p.X-x)*sx+(p.Y-y)*sy-a*1.25)*.7071); m = (d < -1) & (p.H > 0); p.up(d, (float(np.median(p.H[m])) if m.any() else 8)+t, 1.1); q = a*.42; p.bolt(x+sx*q, y+sy*q, b, kind=kind)
def item_bar():                                                          # box top is 75 px above the bottom of the screen: the slots end on the edge
    p = Piece(762, 81, 40, 11); G = 7
    p.up(p.cb(-33, 6, 44, 80+FAR, 7), 6, 2); p.up(p.cb(749, 14, 26, 72+FAR, 6), 5, 2)                                     # left: a piece of locker door; right: a flange
    p.pipe([(789, 120), (789, 60), (788, 44), (780, 36), (766, 34)], 5.2, 4); p.up(p.rb(781, 56, 16, 6, 1), 11, 1); p.up(p.rb(771, 27.5, 4.5, 14, 1), 11.5, 1)          # a stub of heating pipe and its collars
    p.up(p.cb(-G, -G, 762+2*G, 88+FAR, 8), 9, 2.6)
    for i in range(10): well(p, 9+i*SP, 6, SL, SL+FAR, .8, .44, 0)
    for x, w, z in ((-3, 214, 11.5), (214, 170, 10.9), (387, 98, 12.2), (488, 277, 11.3)): p.up(p.cb(x, -5.5, w, 7.5, 2), z, 1.4)       # the top strap was mended from four bits
    p.weld(212.5, -5, 212.5, 2, 1.3); p.weld(385.5, -5, 385.5, 2, 1.3); p.weld(486.5, -5, 486.5, 2, 1.3)
    for i in range(9):
        x = 9+i*SP+SL; p.up(p.rb(x+.3, 5, SP-SL-.6, 76+FAR, .5), 10.6 if i % 4 else 9.8, 1.6)
        if i in (1, 4, 5, 7): p.weld(x+.6, 6, x+.6, (22, 0, 0, 0, 15, 34, 0, 19)[i-1] if i != 1 else 26, .9)
    c = p.pipe([(-60, 30), (-36, 2), (-14, -9.5), (40, -8), (120, -9.2), (196, -8), (300, -9), (352, -7.6), (372, -12)], 1.9, 8.5, "cable", "cut"); [p.clamp(x, -7.2, 5, 9, 13.2) for x in (62, 171, 287)]             # a cut cable still clamped to the top edge
    p.bolt(-14, 63, 4.4, kind="hex"); p.bolt(-24, 17, 3.2, kind="slot"); p.bolt(758, 24, 3.4, kind="allen"); p.bolt(767, 66, 3.8, kind="hex"); p.bolt(236, -1.6, 2.6, 1.6, False, "rivet"); p.bolt(246, -1.6, 2.6, 1.6, False, "rivet"); p.bolt(404, -1.6, 2.7, 1.6, False, "gone"); p.bolt(470, -1.6, 2.8, 1.8, False, "slot"); p.bolt(640, -1.6, 2.6, 1.6, False, "rivet"); p.bolt(744, -1.4, 3., 2., False, "hex")
    p.stencil("07", -29, 27, 17); p.stamp("4412-K", 500, -6.6, 7.2, .8); p.stamp("SEC 3", 20, -6., 6.4, .7)
    p.bend(769, -7, 34, -7, 5, 2.5); p.rub = np.maximum(p.rub, clip(1-np.hypot((p.X-560)/60, (p.Y+2)/7))*.9); p.grind(); p.ice(.95, 2.6); return p
def slot_selected():
    p = Piece(SL, SL, 10, 12); d = p.rb(0, 0, SL, SL, 3); k = np.abs(d+.6)-3.1; p.H = np.where(k < 0, 13.5-np.clip(1.3+k, 0, 1.3), p.H)
    for sx, x in ((1, -3.6), (-1, SL+3.6)):
        for sy, y in ((1, -3.6), (-1, SL+3.6)): p.up(np.minimum(np.maximum(np.abs((p.X-x)*sx-8)-8, np.abs((p.Y-y)*sy-2.6)-2.6), np.maximum(np.abs((p.X-x)*sx-2.6)-2.6, np.abs((p.Y-y)*sy-8)-8)), 15.2, 1.2)
    n = fbm(p.sh, 18, 5, 3); p.bare = (p.H > 0)*(1-clip((n-.53)*9)*.8)*.96; return p                                      # white-painted clamps, chipped: must stay the brightest thing in the bar
def gun_housing():                                                       # box is 309 px from the right edge and 100 px from the bottom
    p = Piece(312, 104, 30, 23); G = 7; p.up(p.cb(-G, -G, 319+FAR, 111+FAR, 11), 9, 2.8); p.up(p.cb(1, -1, 187, 106+FAR, 7), 11, 1.6); p.up(p.cb(186, -1, 126+FAR, 106+FAR, 9), 13, 2.)
    p.pipe([(-19, 160), (-19, 84), (-18, 58), (-11, 46), (2, 44)], 4.4, 4, "hose"); p.up(p.rb(-9, 37, 7, 14, 1.5), 14, 1.2); p.up(p.rb(-3, 39, 4, 10, 1), 13, 1)                                    # hose into the left side
    p.weld(187, 0, 187, 60, 1.6); well(p, 12, 10, 172, 84, 1., .40, 1.2, 4, .5); p.calm(16, 12, 164, 50, .2); p.calm(18, 62, 62, 30, .15); p.louvre(122, 72, 52, 3, 6.4, .7); p.window(194, 12, 106, 80, 3.2, 9, 5.5); p.calm(226, 24, 72, 54, .1, 8)
    p.up(p.cb(28, -8, 46, 9, 2.5), 13, 1.2); p.stamp("M7 0741", 32, -7.2, 7., .8); p.bolt(3, 3, 4.6, kind="hex"); p.bolt(-1.2, 80, 3.4, kind="slot"); p.bolt(118, 2.2, 3., 1.8, False, "rivet"); p.bolt(128, 2.2, 3., 1.8, False, "rivet"); p.bolt(138, 2.2, 3., 1.8, False, "gone"); p.bolt(190.8, 4.5, 3.7, kind="allen"); p.bolt(303, 4.6, 3.2, kind="hex"); p.bolt(188.5, 97, 3.4, kind="hex")
    p.bend(-7, -7, 30, 6, 5, 2.6); p.rub = np.maximum(p.rub, clip(1-np.hypot((p.X-250)/44, (p.Y-1)/6))*.9); p.grind(5); p.ice(1., 2.8); return p
def injector_frame():                                                    # box is 62 px from the right edge, standing on the gun block
    p = Piece(64, 64, 22, 51); p.up(p.cb(10, 58, 11, 18, 2), 5, 1.5); p.up(p.cb(41, 58, 11, 18, 2), 5, 1.5); p.pipe([(4, 34), (-9, 34), (-13, 44), (-12, 62), (-9, 90)], 2.7, 3, "hose"); p.up(p.rb(-6, 30, 5, 8.5, 1), 10.5, .8)
    p.up(p.cb(-5, -4, 74+FAR, 73, 8), 9, 2.4); well(p, 5, 5, 54, 54, 1., .40, 1., 3); p.up(p.cb(29, 27, 34, 36, 4), 8.5, 1.8); p.window(34, 32, 24, 26, 3.6, 4, 3.2); p.calm(36, 34, 20, 22, .1, 3); p.bolt(.4, .8, 3.3, kind="hex"); p.bolt(.6, 63.4, 3., kind="slot"); p.bolt(30, 1., 2., 1.2, False, "rivet"); p.bolt(36, 1., 2., 1.2, False, "gone"); p.grind(3); p.ice(1., 2.4); return p
def clock_tab():
    p = Piece(74, 28, 14, 77); p.up(p.cb(-4, -3, 82, 34, 7), 8, 2.2); p.window(5, 5, 64, 19, 3., 6, 3.6); p.calm(12, 6, 50, 17, .08, 3); p.bolt(-.4, 14, 2.6, 1.8, False, "slot"); p.bolt(74.6, 14, 2.5, 1.7, False, "rivet"); p.weld(18, 28.6, 44, 28.6, 1.1); p.grind(1); p.ice(.8, 2.); return p
def _tile(v):                                                            # two arms reach left: to the edge of the screen, or to the tile before
    p = Piece(64, 64, 14, 41+v*13); [p.up(p.rb(-14-FAR, y, 24+FAR, h, 1), 5, 1.6) for y, h in (((13, 8), (43, 8)), ((14, 6), (42, 9)), ((13, 9), (45, 6)))[v]]; p.up(p.cb(-3, -3, 70, 70, 9), 8, 2.4); well(p, 9, 9, 46, 46, 1.4, .38, 1.5, 5, .12)
    K = (("hex", "slot", "hex", "rivet"), ("rivet", "rivet", "gone", "hex"), ("slot", "hex", "rivet", "allen"))[v]; [p.bolt(x, y, 3.2, kind=k) for (x, y), k in zip(((4, 4), (60, 4), (4, 60), (60, 60)), K)]
    if v == 0: p.weld(58, 16, 58, 40, 1.2)
    if v == 1: p.bend(67, 67, 22, -4, -4, 2); p.stamp("2", 27, 57.4, 6.5, .8)
    if v == 2: p.up(p.cb(18, -4, 27, 10, 2), 10, 1.); p.bolt(22.5, 1, 1.9, 1.2, False, "rivet"), p.bolt(40.5, 1, 1.9, 1.2, False, "rivet")
    p.grind(3); p.ice(.95, 2.2); return p
def tile_a(): return _tile(0)
def tile_b(): return _tile(1)
def tile_c(): return _tile(2)
def life_housing():                                                      # v05's box and slot; the plate runs on to the left and down
    p = Piece(358, 24, 14, 5); p.up(p.rb(-FAR, 0, 358+FAR, 24+FAR, 5), 8, 2.); d = p.rb(9, 6, 340, 12, 1.5); p.lip(d, 1.6, .9); p.cut(d, 1.2, 1., .30); p.calm(9, 6, 340, 12, .15, 2)
    for q in (.25, .5, .75): p.H = np.where((np.abs(p.X-9-340*q) < .6) & (p.Y > 14.6) & (p.Y < 18), 4., p.H)
    p.bolt(4.4, 12, 2.7, 1.7, False, "hex"); p.bolt(353.4, 12, 2.7, 1.7, False, "slot"); p.weld(232, .6, 232, 5, 1.1); p.weld(232, 19.4, 232, 26, 1.1); p.bend(358, 0, 16, -3, 2.5, 1.2); p.grind(6); return p
def life_ice():
    p = Piece(358, 24, 14, 6); g = np.random.default_rng(9); a = np.zeros(p.sh)
    for s in (-1, 1):
        d = (p.Y if s < 0 else 24-p.Y); crust = 1-clip(d-(1.6+3.2*fbm((8, p.sh[1]), 26, 60+s, 3)[3])); crust = np.where((d > -1.4) & (p.X > -1) & (p.X < 359), crust, 0); a = np.maximum(a, crust*(.45+.5*fbm(p.sh, 6, 61+s)))
        for _ in range(58): x, h, b, l = g.uniform(0, 357), g.uniform(3, 8.6), g.uniform(1., 2.3), g.uniform(-1.8, 1.8); t = clip(-d/h); q = np.abs(p.X-x-l*t)/(b*(1-t)+.01); a = np.maximum(a, np.where((d < 1) & (-d < h) & (q < 1), (1-q)*.75+.25, 0))
    a[(p.rb(9, 6, 340, 12, 1.5) < .4)] = 0; a[a < .2] = 0; p.iced = a; p.H = np.where(a > 0, 6+a*3., -1.); return p
def plus_plate():
    p = Piece(24, 24, 10, 8); p.up(p.cb(0, 0, 24, 24, 5), 7, 2.); p.up(p.rb(-14, 8, 18, 7, 1), 5, 1.4); p.cut(p.rb(3.5, 3.5, 17, 17, 3), 2.5, 1.2, .5); p.settle(3.5, 3.5, 17, 17, .7); p.calm(5, 5, 14, 14, .1, 2); p.grind(1); p.ice(.6, 1.4); return p
def climb_line():
    p = Piece(13, 158, 12, 9); p.up(p.rb(0, 0, 13, 158, 3), 7, 2.); p.cut(p.rb(4, 4, 5, 150, 1), 1., .8, .6); p.calm(4, 4, 5, 150, .1, 1); p.up(p.cb(-2.5, -4, 18, 9, 3), 9, 1.6); p.up(p.cb(-3.5, 153, 20, 10, 3), 9, 1.6); p.up(p.rb(-1.5, 102, 16, 5, 1), 8.4, 1.); p.cut(p.rb(4, 101, 5, 7, .1), 1., .1, .6); p.bolt(1.2, .4, 2., 1.4, False, "hex"); p.bolt(11.6, 158, 2., 1.4, False, "slot"); p.weld(11.6, 40, 11.6, 58, .8); p.bend(13, -4, 13, -2.4, 2, 1); p.grind(3); p.ice(.8, 2.); return p
def prompt_plate(w=WP):
    p = Piece(w, 48, 14, 31); p.up(p.cb(-4, -3, w+8, 54, 9), 8, 2.4); well(p, 5, 5, w-10, 38, 1.4, .40, 1.2, 4, .2); p.up(p.rb(10, 9, 30, 30, 4), 7.5, 2.6); p.cut(p.rb(13, 12, 24, 24, 3), 6.3, .8, .35); p.calm(13, 12, 24, 24, .1, 2); p.bolt(.4, 24, 2.8, 1.9, False, "hex"); p.bolt(w-.4, 12, 2.6, 1.7, False, "rivet"); p.bolt(w-.4, 37, 2.6, 1.7, False, "slot"); p.weld(8, 48, 30, 48, 1.2)
    p.rub = np.maximum(p.rub, clip(1.4-np.abs(p.rb(12, 11, 26, 26, 4))/2.2)*.9); p.bend(w+4, -3, 22, -4, 3.5, 2); p.grind(3); p.ice(.9, 2.2); return p
def hold_bar(w=WP-2): p = Piece(w, 13, 10, 32); p.up(p.rb(0, 0, w, 13, 3), 6, 1.8); p.cut(p.rb(4, 4, w-8, 5, 1), 1., .8, .6); p.calm(4, 4, w-8, 5, .1, 1); p.weld(w*.7, .8, w*.7, 3.6, .9); p.grind(1); return p
def panel(p, w, h, G=7, left=True):
    L = -G if left else -FAR; W = w+G-L; p.up(p.cb(L, -G, W, h+2*G, 12), 8, 2.6); I = p.rb(9 if left else -FAR-9, 9, w-18 if left else w+FAR, h-18, 3); p.up(np.maximum(p.cb(L+1.5, -G+1.5, W-3, h+2*G-3, 11), -I), 11, 2.); m = I < -.5; p.H = np.where(m, np.minimum(p.H, 4.5), p.H); p.dark = m*.16
def pack_panel():                                                        # a locker door laid flat: hinges left, latch right, vents and number at the top
    w, h = 393, 354; p = Piece(w, h, 24, 71); panel(p, w, h)
    for y in (58, 262): p.up(p.rb(-15, y, 15, 40, 2), 7, 1.4); [p.tube(np.where((p.Y > y+a) & (p.Y < y+b), p.X+13, 99), 11, 4.2) for a, b in ((1, 12), (13.4, 26.6), (28, 39))]; p.bolt(-3.5, y+8, 2.7, 1.6, False, "slot"), p.bolt(-3.5, y+32, 2.7, 1.6, False, "slot" if y < 99 else "gone")
    for i in range(20): well(p, 12+i % 5*SP, 42+i//5*SP, SL, SL, .8, .42, .0, 3, .3)
    for i in range(5): p.up(p.rb(8.5, 38.5+i*SP, 376, 3., 1), 6.2 if i != 2 else 5.4, 1.)
    corner(p, -9, -9, 1, 1, 30, 2.4, 4.6, "hex"); corner(p, w+9, h+9, -1, -1, 26, 2.2, 4.2, "slot"); corner(p, -9, h+9, 1, -1, 24, 2.6, 4., "hex"); p.bolt(w+1, 1, 4., kind="gone"); p.weld(w-16, 3, w+3, 3, 1.3); p.weld(w-2, 6, w-2, 20, 1.3)          # one corner plate is gone: its hole and its weld are left
    p.up(p.cb(w-3, 150, 20, 52, 4), 14, 1.8); p.up(p.rb(w+2, 160, 7, 32, 3), 17.5, 2.); p.rub = np.maximum(p.rub, clip(1.2-np.maximum(p.rb(w-3, 154, 20, 44, 4), 0)/9)); p.bolt(w+13, 155, 2.1, 1.3, False, "allen"), p.bolt(w+13, 197, 2.1, 1.3, False, "allen")
    p.settle(9, 9, w-18, 30, .9); p.louvre(268, 14.5, 50, 3, 6.8, 1.); p.stencil("07", 326, 9, 22, worn=.42); p.stamp("44-0712-K", 122, 16, 11, .9); p.bolt(110, 0, 3.2, kind="rivet"), p.bolt(122, 0, 3.2, kind="rivet"), p.bolt(250, .5, 3.4, kind="hex"), p.bolt(92, h, 3.4, kind="slot"), p.bolt(236, h, 3., kind="rivet"), p.bolt(248, h, 3., kind="rivet"), p.bolt(w-1, 268, 3.3, kind="hex")
    p.weld(9.8, 118, 9.8, 190, 1.4); p.calm(14, 12, 60, 24, .15); p.bend(-7, h+7, 40, 5, -6, 2.6); p.bend(w+7, 60, 30, -4, 0, 1.6); p.grind(16); p.ice(1., 3.); return p
def hand_panel():
    w, h = 405, 183; p = Piece(w, h, 24, 73); panel(p, w, h)
    for i in range(2): well(p, 16, 42+i*66, 373, 60, .9, .42, 1., 3, .3)
    corner(p, -9, h+9, 1, -1, 25, 2.4, 4.2, "slot"); corner(p, w+9, -9, -1, 1, 31, 2.4, 4.6, "hex"); p.bolt(1, 1, 4., kind="allen"); p.bolt(w-1, h-1, 3.8, kind="hex"); p.up(p.cb(236, -8.5, 74, 21, 4), 13.6, 1.4); p.weld(240, 13.2, 304, 13.2, 1.3); p.bolt(242, -2, 2.6, 1.6, False, "rivet"), p.bolt(304, -2, 2.6, 1.6, False, "rivet"); p.stamp("REP 2", 256, -7, 12, .9); p.stencil("B", 356, 13, 19, worn=.46)       # a mended place, stamped by whoever did it
    p.settle(9, 9, w-18, 30, .9); p.pipe([(118, 260), (120, h+8), (126, h-2), (142, h-4), (168, h-3.6)], 2.6, 9, "cable", "cut"); p.clamp(140, h-4, 5, 10, 15); p.bolt(300, h, 3.2, kind="slot"); p.bolt(66, 0, 3.2, kind="hex"); p.weld(w-10, 60, w-10, 104, 1.3); p.calm(14, 12, 90, 24, .15); p.bend(w+7, h+7, 36, -6, -5, 2.4); p.grind(8); p.ice(1., 3.); return p
def list_panel():                                                        # hangs on the left edge of the screen
    w, h = 565, 264; p = Piece(w, h, 24, 78); panel(p, w, h, left=False); corner(p, w+9, -9, -1, 1, 28, 2.4, 4.4, "hex"); corner(p, w+9, h+9, -1, -1, 24, 2.4, 4., "slot"); p.window(467, 15, 80, 28, 2.6, 6, 4); [p.up(p.rb(8, 88*i+4.2, 541, 2.6, 1), 6. if i == 1 else 5.4, 1.) for i in (1, 2)]
    for i in range(3): p.settle(2, 88*i+8, 548, 80); p.calm(88, 88*i+14, 370 if i == 0 else 420, 66, .14)
    p.calm(475, 16, 64, 26, .1, 3); p.calm(460, 44, 90, 34, .2); p.louvre(478, 116, 58, 5, 7.6, .9); p.stencil("07", 494, 200, 28, worn=.45); p.stamp("CREW", 420, 238, 11, .9)
    for x, y, k in ((60, 1, "hex"), (150, 1, "rivet"), (162, 1, "rivet"), (330, 1, "slot"), (112, h-1, "hex"), (290, h-1, "gone"), (410, h-1, "rivet"), (422, h-1, "rivet"), (w-1, 176, "slot")): p.bolt(x, y, 3.3, kind=k)
    p.weld(210, h-9.6, 268, h-9.6, 1.3); p.bend(w+7, 120, 34, -5, 0, 1.8); p.bend(w+7, h+7, 34, -5, -6, 2); p.grind(12); p.ice(1., 3.); return p
def map_ring(light=False):
    R, r = 408, 376; p = Piece(2*R, 2*R, 24, 3); d = np.hypot(p.X-R, p.Y-R); an = np.arctan2(p.Y-R, p.X-R); P = lambda a, q: (R+np.cos(np.radians(a))*q, R+np.sin(np.radians(a))*q); arc = lambda a, w: np.abs((an-np.radians(a)+np.pi) % (2*np.pi)-np.pi)*R-w
    if not light:
        for a in (45, 135, 225, 315): c, s = np.cos(np.radians(a)), np.sin(np.radians(a)); u, v = (p.X-R)*c+(p.Y-R)*s-R-1, -(p.X-R)*s+(p.Y-R)*c; p.up(np.maximum(np.abs(u)-34, np.abs(v)-34+np.clip(u, 0, 99)*.45), 6, 2.4)
        p.up(np.abs(d-(R+r)/2)-(R-r)/2-2, 11, 3.); p.up(np.maximum(np.abs(d-R+3)-4.5, -arc(20, 70)), 13.5, 2.); p.up(np.abs(d-r-3.5)-4.5, 15, 2.2)
        p.up(np.maximum(np.abs(d-r-16)-11, arc(-62, 48)), 16, 1.6); p.weld(*P(-55, r+6), *P(-55, r+27), 1.6); p.weld(*P(-69, r+6), *P(-69, r+27), 1.6)                                # a patch over a crack
        for a, k in ((-100, "hex"), (-84, "hex"), (-59, "rivet"), (-65, "rivet"), (-30, "hex"), (-8, "slot"), (-3, "slot"), (24, "hex"), (62, "allen"), (80, "hex"), (101, "gone"), (118, "hex"), (150, "hex"), (155, "rivet"), (160, "rivet"), (184, "slot"), (206, "hex"), (246, "gone")): p.bolt(*P(a, R-14), 5. if k != "rivet" else 4., 3., kind=k)
        for a, k in ((45, "hex"), (135, "slot"), (225, "hex"), (315, "hex")): p.bolt(*P(a, R+21), 6., 3.2, kind=k)
        for a in (10, 95, 170, 262): p.weld(*P(a, r+9), *P(a, R-7), 1.8)
        for a, t in ((-90, "0 0 0"), (0, "0 9 0"), (90, "1 8 0"), (180, "2 7 0")): x, y = P(a+4 if a in (-90, 90) else a, R-13.5); p.dark = np.maximum(p.dark, 0); g = ND.gaussian_filter(p.glyphs(t, x, y, 9.5, 0 if a in (-90, 90) else 90, True), .5); p.H = np.where(p.H > 0, p.H-g*.9, p.H); p.dark = np.maximum(p.dark, g*.55)
        p.pipe([P(128, R+34), P(127, R+14), P(124, R+2), P(118.5, R-3)], 4.2, 9, "hose"); p.bend(*P(-28, R+3), 60, -7, 5, 2.5)
        for a in (196, -14): p.rub = np.maximum(p.rub, clip(-arc(a, 95)/40)*(d > r+12))                                                                                        # where two hands hold it
    else:
        p.up(np.abs(d-r-4)-5, 9, 2.2)
        for a, k in ((45, "hex"), (135, "slot"), (225, "hex"), (315, "allen")): p.up(np.maximum(np.abs(d-r-12)-13, arc(a, 46)), 11, 2.); p.bolt(*P(a-5, r+13), 4.6, kind=k), p.bolt(*P(a+5, r+13), 4.2, kind="rivet" if a != 135 else "gone")
    p.H[d < r+.2] = -1; p.grind(26); p.H[d < r+.2] = -1; p.ice(1., 3., True); p.iced[d < r+.2] = 0; p.H[d < r+.2] = -1; return p
FULL = {f.__name__: f for f in (item_bar, slot_selected, gun_housing, injector_frame, clock_tab, tile_a, tile_b, tile_c, life_housing, life_ice, plus_plate, climb_line, prompt_plate, hold_bar, pack_panel, hand_panel, list_panel, map_ring)}
if __name__ == "__main__":
    sys.modules["pieces"] = sys.modules["__main__"]
    O, *N = sys.argv[1:]; os.makedirs(O, exist_ok=True); ALL = dict(FULL)
    try: import light; ALL.update(light.LIGHT)
    except ImportError as e: print(e)
    for n, f in ALL.items():
        if N and n not in N: continue
        p = f().maps(); p.save(f"{O}/{n}.npz"); print(n, p.sh, round(float(p.H.max()), 1), flush=True)
