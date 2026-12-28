# the lighter weight: thin rails and corner brackets only, over a smoked see-through sheet, so pictures and numbers still have a ground on snow
import numpy as np; from shape import *; from pieces import SL, SP, WP, map_ring, corner
SMOKE = .66
def sheet(p, d, a=SMOKE, z=.5): m = d < 0; p.H = np.where(m & (p.H < z), z, p.H); p.see = np.where(m & (p.H <= z+.01), a, p.see); p.dark = np.maximum(p.dark, m*(p.H <= z+.01)*.80)
def bar(p, x, y, w, h, z=5, ch=1.2): p.up(p.rb(x, y, w, h, .6), z, ch)
def angle(p, x, y, sx, sy, a=15, t=4, z=7, b=2.3):                           # an L of flat bar with one bolt in its knee
    u, v = (p.X-x)*sx, (p.Y-y)*sy; d = np.maximum(np.maximum(np.maximum(-u, -v), np.maximum(u, v)-a), np.minimum(u, v)-t); d = np.maximum(d, (3-u-v)*.7071); p.up(d, z, 1.2)
    if b: k = np.maximum(np.maximum(-u, -v), np.maximum(u, v)-t*1.9); p.up(np.maximum(k, (3-u-v)*.7071), z, 1.2); p.bolt(x+sx*t*.98, y+sy*t*.98, b, 1.5, False)
def four(p, x, y, w, h, **k): [angle(p, x+w*(i < 0), y+h*(j < 0), i, j, **k) for i in (1, -1) for j in (1, -1)]
def rails(p, x, y, w, h, t=2.2, z=4.5, sides=True): bar(p, x, y, w, t, z), bar(p, x, y+h-t, w, t, z); (bar(p, x, y, t, h, z), bar(p, x+w-t, y, t, h, z)) if sides else None
def end(p, ice=.8, n=0): p.grind(n); K = p.see < 1; p.ice(ice, 1.8, wells=False); p.see = np.where((p.iced > .2) | ~K, 1, p.see); return p
def item_bar():
    p = Piece(762, 81, 20, 111); sheet(p, p.rb(6, 3, 750, 75, 2)); bar(p, 3, 1, 756, 3.2, 5.5), bar(p, 3, 77, 756, 3.2, 5.5)
    for i in range(9): x = 9+i*SP+SL+2; bar(p, x, 3, 2, 14, 4.5), bar(p, x, 64, 2, 14, 4.5)
    four(p, 0, -1, 762, 83, a=20, t=4.6, z=8, b=2.7); return end(p)
def slot_selected(): p = Piece(SL, SL, 10, 112); four(p, -2, -2, SL+4, SL+4, a=20, t=4, z=9, b=0); p.bare = (p.H > 0)*.95; p.grind(0); return p
def gun_housing():
    p = Piece(312, 104, 20, 123); sheet(p, p.rb(3, 3, 306, 98, 3)); rails(p, 1, 1, 310, 102, 2.6, 5); bar(p, 187, 3, 2.6, 98, 5); four(p, -1, -1, 314, 106, a=22, t=5, z=8.5, b=3.)
    m = p.rb(194, 12, 106, 80, 6); p.up(np.maximum(m-2.4, -m), 5.5, 1.); p.window(194, 12, 106, 80, 1.6, 6, 2.2); p.see[m < 2.4] = 1; return end(p)
def injector_frame():
    p = Piece(64, 64, 18, 151); sheet(p, p.rb(2, 2, 60, 60, 2)); rails(p, 1, 1, 62, 62, 2, 4.5); four(p, -1, -1, 66, 66, a=14, t=4, z=7, b=2.2); m = p.rb(34, 32, 24, 26, 4); p.up(np.maximum(m-2, -m), 5, .9); p.window(34, 32, 24, 26, 1.6, 4, 1.8); p.see[m < 2] = 1; return end(p)
def clock_tab(): p = Piece(74, 28, 14, 177); m = p.rb(5, 5, 64, 19, 5); p.up(np.maximum(m-2.6, -m), 5.5, 1.); p.window(5, 5, 64, 19, 1.6, 5, 2.2); return end(p)
def tile_frame(): p = Piece(64, 64, 14, 141); sheet(p, p.rb(2, 2, 60, 60, 2)); four(p, 0, 0, 64, 64, a=18, t=4.2, z=7, b=2.3); return end(p)
def life_housing():
    p = Piece(358, 24, 14, 105); m = p.rb(9, 6, 340, 12, 1.5); p.up(np.maximum(m-3, -m), 5.5, 1.2); p.H = np.where(m < 0, 1., p.H); p.dark = (m < 0)*.35
    for x in (1, 347): p.up(p.cb(x, 1, 10, 22, 3), 7.5, 1.4); p.bolt(x+5, 12, 2.4, 1.5, False)
    for x in (3, 345): pass
    return end(p, 0)
def climb_line(): p = Piece(13, 158, 12, 109); m = p.rb(4, 4, 5, 150, 1); p.up(np.maximum(m-2.2, -m), 5, 1.); p.H = np.where(m < 0, .8, p.H); p.dark = (m < 0)*.55; p.up(p.cb(0, 0, 13, 6, 2), 7, 1.2), p.up(p.cb(0, 152, 13, 6, 2), 7, 1.2); return end(p, .6)
def prompt_plate(w=WP): p = Piece(w, 48, 14, 131); sheet(p, p.rb(3, 3, w-6, 42, 3)); four(p, 0, 0, w, 48, a=17, t=4.2, z=7, b=2.3); bar(p, 15, 0.6, w-30, 2.2, 4.5), bar(p, 15, 45.2, w-30, 2.2, 4.5); m = p.rb(11, 10, 28, 28, 4); p.up(np.maximum(m, -m-2.4), 5, 1.); return end(p)
def hold_bar(w=WP-2): p = Piece(w, 13, 10, 132); m = p.rb(4, 4, w-8, 5, 1); p.up(np.maximum(m-1.8, -m), 4.5, .9); p.H = np.where(m < 0, .8, p.H); p.dark = (m < 0)*.6; return end(p, 0)
def panel(p, w, h): sheet(p, p.rb(4, 4, w-8, h-8, 3), .80); rails(p, 1, 1, w-2, h-2, 3, 5.5); four(p, -2, -2, w+4, h+4, a=34, t=6, z=9, b=3.4)
def pack_panel():
    p = Piece(393, 354, 20, 171); panel(p, 393, 354)
    for i in range(20): d = p.rb(12+i % 5*SP, 42+i//5*SP, SL, SL, 2); k = np.maximum(np.maximum(d, -d-1.6), 0); p.up(np.maximum(d, -d-1.7), 2.6, .7)
    return end(p)
def hand_panel():
    p = Piece(405, 183, 20, 173); panel(p, 405, 183)
    for i in range(2): d = p.rb(16, 42+i*66, 373, 60, 2); p.up(np.maximum(d, -d-1.7), 2.6, .7)
    return end(p)
def list_panel():
    p = Piece(565, 264, 20, 178); panel(p, 565, 264); [bar(p, 14, 88*i+4.4, 537, 2, 3, .7) for i in (1, 2)]; m = p.rb(467, 15, 80, 28, 5); p.up(np.maximum(m-2.4, -m), 5, 1.); p.window(467, 15, 80, 28, 1.6, 5, 2.); p.see[m < 2.4] = 1; return end(p)
def ring(): return map_ring(True)
LIGHT = {k+"_light": f for k, f in dict(item_bar=item_bar, slot_selected=slot_selected, gun_housing=gun_housing, injector_frame=injector_frame, clock_tab=clock_tab, tile_frame=tile_frame, life_housing=life_housing, climb_line=climb_line, prompt_plate=prompt_plate, hold_bar=hold_bar, pack_panel=pack_panel, hand_panel=hand_panel, list_panel=list_panel, map_ring=ring).items()}
