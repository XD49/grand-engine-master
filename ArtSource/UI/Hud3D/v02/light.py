# the lighter weight: the same salvaged steel, cut down to rails and brackets, over a smoked see-through sheet, so pictures and numbers still have a ground on snow.  Same margins as the full pieces.
import numpy as np; from shape import *; from pieces import SL, SP, WP, FAR, map_ring
SMOKE = .66
def sheet(p, d, a=SMOKE, z=.5): m = d < 0; p.H = np.where(m & (p.H < z), z, p.H); p.see = np.where(m & (p.H <= z+.01), a, p.see); p.smoke = m
def box(p, x, y, w, h, k=1.): p.settle(x, y, w, h, k)               # the sheet is old scratched plastic: dirt banks up in every place on it
def bar(p, x, y, w, h, z=5, ch=1.2): p.up(p.rb(x, y, w, h, .6), z, ch)
def angle(p, x, y, sx, sy, a=15, t=4, z=7, b=2.3, k=None):
    u, v = (p.X-x)*sx, (p.Y-y)*sy; d = np.maximum(np.maximum(np.maximum(-u, -v), np.maximum(u, v)-a), np.minimum(u, v)-t); p.up(np.maximum(d, (3-u-v)*.7071), z, 1.2)
    if b: q = np.maximum(np.maximum(-u, -v), np.maximum(u, v)-t*1.9); p.up(np.maximum(q, (3-u-v)*.7071), z, 1.2); p.bolt(x+sx*t*.98, y+sy*t*.98, b, 1.5, False, k)
def end(p, ice=.85, n=0):
    p.grind(n); m = p.see < 1; p.dark = np.where(m, .80, p.dark); K = m; p.hit *= ~m; p.rustsrc *= ~m; p.oilsrc *= ~m; p.scr *= 1-.2*m; p.scrR *= 1-.5*m; p.see = np.where(m, clip(p.see+.12*(fbm(p.sh, 44, p.seed+640, 3)-.5)+p.scr*.3), 1); p.quiet = np.where(m, .12, p.quiet); p.ice(ice, 1.9, wells=False); p.see = np.where((p.iced > .2) | ~K, 1, p.see); return p
def item_bar():
    p = Piece(762, 81, 40, 111); sheet(p, p.rb(6, 3, 750, 75+FAR, 2)); bar(p, 3, 1, 382, 3.4, 5.5); bar(p, 383, .4, 376, 3.6, 5.1); p.weld(384, 0, 384, 4.5, 1.1)
    for i in range(9): x = 9+i*SP+SL+2; bar(p, x, 3, 2, 14, 4.5), bar(p, x, 61, 2, 14+FAR, 4.5)
    [box(p, 9+i*SP, 5, SL, SL+1) for i in range(10)]; angle(p, 0, -1, 1, 1, a=22, t=4.8, z=8, b=2.8, k="hex"); angle(p, 762, -1, -1, 1, a=26, t=4.6, z=8, b=2.7, k="slot"); bar(p, 0, 58, 3.4, FAR, 6), bar(p, 758.8, 52, 3.2, FAR, 6)
    p.pipe([(-60, 40), (-34, 8), (-12, -3), (30, -2.2), (110, -3.2), (150, -2.4), (166, -6)], 1.8, 6, "cable", "cut"); [p.clamp(x, -1, 4.6, 7.6, 10) for x in (52, 128)]; p.bolt(300, 2.8, 1.7, 1.1, False, "rivet"), p.bolt(608, 2.4, 1.8, 1.1, False, "slot"); p.bend(766, -2, 26, -6, 4, 1.5); return end(p)
def slot_selected():
    p = Piece(SL, SL, 10, 112); [angle(p, -2+(SL+4)*(i < 0), -2+(SL+4)*(j < 0), i, j, a=20, t=4, z=9, b=0) for i in (1, -1) for j in (1, -1)]; p.bare = (p.H > 0)*(1-clip((fbm(p.sh, 18, 5, 3)-.62)*9)*.7)*.96; return p
def gun_housing():
    p = Piece(312, 104, 30, 123); sheet(p, p.rb(3, 3, 309+FAR, 101+FAR, 3)); bar(p, 1, 1, 311+FAR, 2.8, 5), bar(p, 1, 1, 2.8, 103+FAR, 5), bar(p, 187, 3, 2.6, 101+FAR, 5); angle(p, -1, -1, 1, 1, a=24, t=5.2, z=8.5, b=3.1, k="hex"); p.up(p.cb(180, -1, 17, 9, 2), 8, 1.2); p.bolt(188.5, 3.6, 2.4, 1.6, False, "slot"); p.up(p.cb(56, -2, 44, 8.5, 2), 7.5, 1.1); p.stamp("M7 0741", 59, -1.8, 6.6, .7)
    box(p, 4, 4, 182, 97); p.pipe([(-17, 160), (-17, 84), (-16, 66), (-9, 56), (3, 55)], 3.4, 3, "hose"); p.up(p.rb(-4, 50, 7, 10, 1), 9.5, 1); m = p.rb(194, 12, 106, 80, 6); p.up(np.maximum(m-2.4, -m), 5.5, 1.); p.see[m < 2.6] = 1; p.window(194, 12, 106, 80, 1.6, 6, 2.2); p.calm(226, 24, 72, 54, .1, 8); p.bend(-1, -1, 22, 5, 4, 1.5); return end(p)
def injector_frame():
    p = Piece(64, 64, 22, 151); sheet(p, p.rb(2, 2, 62+FAR, 60, 2)); bar(p, 1, 1, 63+FAR, 2.2, 4.5), bar(p, 1, 61, 63+FAR, 2.2, 4.5), bar(p, 1, 1, 2.2, 62, 4.5); [angle(p, -1, y, 1, s, a=a, t=4, z=7, b=2.2, k=k) for y, s, a, k in ((-1, 1, 14, "hex"), (65, -1, 18, "rivet"))]
    box(p, 3, 3, 59, 57); [bar(p, x, 60, 3, 22, 4) for x in (12, 46)]; m = p.rb(34, 32, 24, 26, 4); p.up(np.maximum(m-2, -m), 5, .9); p.see[m < 2.2] = 1; p.window(34, 32, 24, 26, 1.6, 4, 1.8); p.calm(36, 34, 20, 22, .1, 3); return end(p)
def clock_tab(): p = Piece(74, 28, 14, 177); m = p.rb(5, 5, 64, 19, 5); p.up(np.maximum(m-2.6, -m), 5.5, 1.); p.window(5, 5, 64, 19, 1.6, 5, 2.2); p.calm(12, 6, 50, 17, .08, 3); return end(p)
def _tile(v):
    p = Piece(64, 64, 14, 141+v*9); sheet(p, p.rb(2, 2, 60, 60, 2)); box(p, 2, 2, 60, 60); [bar(p, -14-FAR, y, 17+FAR, 3, 4) for y in ((8, 53), (9, 50), (12, 53))[v]]; K = (("hex", "slot", "rivet", "hex"), ("slot", "rivet", "hex", "gone"), ("rivet", "hex", "hex", "slot"))[v]
    [angle(p, 64*(i < 0), 64*(j < 0), i, j, a=(18, 22, 16)[(q+v) % 3], t=4.2, z=7, b=2.3, k=K[q]) for q, (i, j) in enumerate(((1, 1), (-1, 1), (1, -1), (-1, -1)))]; p.bend(64, 64*(v == 1), 18, -3*(v > 0), 3*(v == 1), 1); return end(p)
def life_housing():
    p = Piece(358, 24, 14, 105); m = p.rb(9, 6, 340, 12, 1.5); p.up(np.maximum(m-3, -m), 5.5, 1.2); p.up(p.rb(-FAR, 3, FAR+9, 18, 1), 5.5, 1.2); p.up(p.rb(-FAR, 18.2, FAR+352, 5+FAR, 1), 5.5, 1.); p.H = np.where(m < 0, 1., p.H); p.dark = (m < 0)*.35; p.calm(9, 6, 340, 12, .15, 2)
    p.up(p.cb(347, 1, 10, 22+FAR, 3), 7.5, 1.4); p.bolt(352, 12, 2.4, 1.5, False, "slot"); p.bolt(4.6, 12, 2.4, 1.5, False, "hex"); return end(p, 0)
def climb_line(): p = Piece(13, 158, 12, 109); m = p.rb(4, 4, 5, 150, 1); p.up(np.maximum(m-2.2, -m), 5, 1.); p.H = np.where(m < 0, .8, p.H); p.dark = (m < 0)*.55; p.calm(4, 4, 5, 150, .1, 1); p.up(p.cb(0, 0, 13, 6, 2), 7, 1.2), p.up(p.cb(0, 152, 13, 6, 2), 7, 1.2); p.weld(10.4, 60, 10.4, 72, .7); return end(p, .6)
def prompt_plate(w=WP):
    p = Piece(w, 48, 14, 131); sheet(p, p.rb(3, 3, w-6, 42, 3)); box(p, 3, 3, w-6, 42); [angle(p, w*(i < 0), 48*(j < 0), i, j, a=a, t=4.2, z=7, b=2.3, k=k) for i, j, a, k in ((1, 1, 17, "hex"), (-1, 1, 20, "slot"), (1, -1, 21, "rivet"), (-1, -1, 16, "hex"))]; bar(p, 15, .6, w-30, 2.2, 4.5), bar(p, 15, 45.2, w-30, 2.2, 4.5); m = p.rb(11, 10, 28, 28, 4); p.up(np.maximum(m, -m-2.4), 5, 1.); return end(p)
def hold_bar(w=WP-2): p = Piece(w, 13, 10, 132); m = p.rb(4, 4, w-8, 5, 1); p.up(np.maximum(m-1.8, -m), 4.5, .9); p.H = np.where(m < 0, .8, p.H); p.dark = (m < 0)*.6; p.calm(4, 4, w-8, 5, .1, 1); return end(p, 0)
def panel(p, w, h, left=True):
    L = 1 if left else -FAR; sheet(p, p.rb(L+3, 4, w-4-L-3, h-8, 3), .80); bar(p, L, 1, w-1-L, 3, 5.5), bar(p, L, h-4, w-1-L, 3, 5.5), bar(p, w-4, 1, 3, h-2, 5.5); [angle(p, w+2, y, -1, s, a=a, t=6, z=9, b=3.4, k=k) for y, s, a, k in ((-2, 1, 34, "hex"), (h+2, -1, 40, "slot"))]
    if left: bar(p, 1, 1, 3, h-2, 5.5); angle(p, -2, -2, 1, 1, a=30, t=6, z=9, b=3.4, k="hex"), angle(p, -2, h+2, 1, -1, a=36, t=6, z=9, b=3.4, k="gone")
    p.weld(w*.62, 1, w*.62, 5, 1.1); p.up(p.cb(w*.3, -1, 26, 7, 2), 7.5, 1.1); p.bolt(w*.3+6, 2.5, 1.9, 1.2, False, "rivet"), p.bolt(w*.3+20, 2.5, 1.9, 1.2, False, "rivet"); p.bend(w+2, h+2, 34, -6, -5, 1.6)
def pack_panel():
    p = Piece(393, 354, 24, 171); panel(p, 393, 354); [box(p, 12+i % 5*SP, 42+i//5*SP, SL, SL) for i in range(20)]; box(p, 4, 4, 385, 36, .9); [p.up(np.maximum(d, -d-1.7), 2.6, .7) for d in (p.rb(12+i % 5*SP, 42+i//5*SP, SL, SL, 2) for i in range(20))]; return end(p)
def hand_panel(): p = Piece(405, 183, 24, 173); panel(p, 405, 183); [box(p, 16, 42+i*66, 373, 60) for i in range(2)]; box(p, 4, 4, 397, 36, .9); [p.up(np.maximum(d, -d-1.7), 2.6, .7) for d in (p.rb(16, 42+i*66, 373, 60, 2) for i in range(2))]; return end(p)
def list_panel():
    p = Piece(565, 264, 24, 178); panel(p, 565, 264, False); [box(p, 2, 88*i+6, 558, 80) for i in range(3)]; [bar(p, 8, 88*i+4.4, 543, 2, 3, .7) for i in (1, 2)]; m = p.rb(467, 15, 80, 28, 5); p.up(np.maximum(m-2.4, -m), 5, 1.); p.see[m < 2.6] = 1; p.window(467, 15, 80, 28, 1.6, 5, 2.); p.calm(475, 16, 64, 26, .1, 3); return end(p)
def ring(): return map_ring(True)
LIGHT = {k+"_light": f for k, f in dict(item_bar=item_bar, slot_selected=slot_selected, gun_housing=gun_housing, injector_frame=injector_frame, clock_tab=clock_tab, tile_a=lambda: _tile(0), tile_b=lambda: _tile(1), tile_c=lambda: _tile(2), life_housing=life_housing, climb_line=climb_line, prompt_plate=prompt_plate, hold_bar=hold_bar, pack_panel=pack_panel, hand_panel=hand_panel, list_panel=list_panel, map_ring=ring).items()}
