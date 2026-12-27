# ART-COMPOUND-1, seventh version: two more hand-made variants for each of the other eight stations (A is the one in stations.py). Same footprint and same joints as A: joints.py tests them. Loaded by variants.py
from stations import *
# ---- what makes each of them that station, in every variant.  BREAK: open, low wall, scrap heaps under something that lifts.  POWER: small, closed, hot bodies through the roof.  CAST: low, the pit 3 m under the snow.  MAKE: square and tall, the made thing under a great frame.  STORE: blind, no mouth.  WAKE: warm fire you walk round.  COLD: open, tall and grey, no fire.  WATCH: the thin tall one, mouths up high on all sides
def BREAK_B(p):                                                          # THE PRESS: one great frame stands across the yard, its ram hangs over an anvil; scrap waits on both sides
    w, d = p.w, p.d; shell(p, 5); p.fill(range(w), ran(d-4, d-1), (5,), "Half", 0, False)
    for x in (11, 19): p.fill((x, x+1), ran(6, 10), range(14), "Cast"); p.fill((x-1, x+2), ran(7, 9), range(4), "Cast"); [p(q, y, 4, "CastSlope", (z_, a)) for q, a in ((x-1, X), (x+2, x_)) for y in ran(7, 9)]
    p.fill(ran(13, 18), ran(6, 10), (11, 12, 13), "Cast"); p.fill(ran(14, 17), ran(7, 9), range(6, 11), "Cast"); p.fill(ran(14, 17), ran(7, 9), (0,), "Cast"); p.fill(ran(15, 16), (8,), (1,), "Rubble")
    for x in ran(11, 20): p(x, 6, 14, "CastSlope", (z_, Y)); p(x, 10, 14, "CastSlope", (z_, y_))
    p.fill(ran(5, 8), ran(6, 9), (0,), "Rubble"); p.fill(ran(6, 7), ran(7, 8), (1,), "Rubble"); p.fill(ran(23, 26), ran(6, 9), (0, 1), "Block"); p.fill(ran(24, 25), (7, 8), (2,), "Half")
    tell(p, *vol(ran(11, 20), ran(6, 10), range(3))); [p.lamp(x, 4, 3, 60) for x in (6, 15.5, 25)]
def BREAK_C(p):                                                          # THE HEAP: scrap piled in steps against the middle, one mast beside it with a long arm
    w, d = p.w, p.d; shell(p, 5); p.fill((0, w-1), range(d), (5,), "Block"); mx_, my = 13, 8
    for z in range(8):
        for x in ran(15, 23):
            for y in ran(5, 11):
                e = abs(x-19)/1.0+abs(y-my)*1.1
                if e <= 5.4-z*.66: p(x, y, z, "Rubble" if e > 4.3-z*.66 else "Block")
    p.fill(ran(mx_-1, mx_+1), ran(my-1, my+1), range(3), "Cast"); p.fill((mx_,), (my,), range(3, 14), "Cast"); [p(mx_+a, my+b, 3, "CastSlope", (z_, (-a, -b, 0))) for a, b in D2]
    p.fill(ran(mx_-2, mx_-1), (my,), (13,), "Cast"); p.fill(ran(mx_+1, mx_+3), (my,), (13,), "Cast"); p(mx_+1, my, 12, "CastSlope", (Z, x_)); p.prop("hook", mx_+3.5, my+.5, 13)
    p.fill((mx_-2, mx_-1), (my-1, my, my+1), (11, 12, 13), "Cast", 0, False); p.fill((mx_-1, mx_), (my,), (14,), "Half")      # a fat counterweight on one side: it must never read as a cross
    for x in (5, 9): p.fill((x,), ran(5, 11), range(3), "Block"); p.fill((x,), (5, 11), range(3), "Cast")
    p.fill(ran(6, 8), ran(6, 10), (0,), "Rubble"); tell(p, *vol(ran(5, 23), ran(5, 11), range(3))); [p.lamp(x, 3.4, 3, 60) for x in (6, 15.5, 25)]
def POWER_B(p):                                                          # THE LYING BOILER: one long drum on saddles, half out of the roof, a stack at its end
    w, d = p.w, p.d; shell(p, 4, rib=0, top="")
    for x in ran(5, 17):
        for y in ran(4, 8):
            for z in ran(3, 8):
                if abs(y-6) == 2 and z in (3, 8): p(x, y, z, "CastSlope", ((0, -1 if y > 6 else 1, 0), z_ if z == 8 else Z))
                else: p(x, y, z, "Cast" if x in (5, 6, 11, 12, 16, 17) else "Block")
    for x in (6, 11, 12, 16): p.fill((x,), ran(4, 8), range(4), "Cast")
    p.fill((5,), (5, 6, 7), (5, 6), "Slot", x_); octa(p, 19, 6, 1, range(14), "Cast", 0); p.fill((18,), (6,), (6,), "Cast"); p.fill((11, 12), (6,), (9,), "Cast"); p.fill((8, 14), (6,), (9,), "Half")
    for x in (8, 14): p.fill((x,), (4,), (4,), "Slot", y_); p.fill((x,), (8,), (4,), "Slot", Y)
    roof(p, 4); tell(p, *vol(ran(5, 20), ran(4, 8), range(3))); [p.lamp(x, 2.6, 2.4, 30) for x in (6, 18)]
def POWER_C(p):                                                          # THE STEPPED OVEN: one block that climbs in three steps to a square stack
    w, d = p.w, p.d; shell(p, 4, rib=6, top="")
    for a, b, h in ((4, 9, 6), (10, 14, 9), (15, 19, 14)):
        ys = ran(4, 8) if h < 14 else ran(4, 8); p.fill(ran(a, b), ys, range(h), "Block"); p.fill((a, b), (4, 8), range(h), "Cast"); p.fill(ran(a, b), ys, (h-1,), "Cast")
        p.fill(ran(a+1, b-1), (4,), (1,), "Slot", y_); p.fill(ran(a+1, b-1), (8,), (1,), "Slot", Y)
    p.fill(ran(16, 18), (4,), (10,), "Slot", y_); p.fill(ran(16, 18), (8,), (10,), "Slot", Y)
    roof(p, 4); tell(p, *vol(ran(4, 19), ran(4, 8), range(3))); [p.lamp(x, 2.6, 2.4, 30) for x in (6, 18)]
def pit(p, h):                                                           # what every casting hall has: walls, the pit 3 m under the snow, two stairs into it
    w, d = p.w, p.d; shell(p, h, rib=8, top=""); X0, X1, Y0, Y1 = 4, w-5, 4, d-5; p.cut(ran(X0, X1), ran(Y0, Y1), (-1,)); p.W.AIR |= {p.cell(*c) for c in vol(ran(X0, X1), ran(Y0, Y1), (-1, -2, -3))}; p.fill(ran(X0-1, X1+1), ran(Y0-1, Y1+1), (-4,), "Block"); p.fill(ran(X0-1, X1+1), (Y0-1, Y1+1), (-2, -3), "Block"); p.fill((X0-1, X1+1), ran(Y0-1, Y1+1), (-2, -3), "Block")
    for n in range(3): [(p.fill((x,), ys, (-1-n,), "Stair", a), p.fill((x,), ys, range(-3, -1-n), "Block")) for x, ys, a in ((X0+n, (Y0, Y0+1), x_), (X1-n, (Y1-1, Y1), X))]
    return X0, X1, Y0, Y1
def CAST_B(p):                                                           # THE LADLE FRAMES: three portals stand in the pit and out of the roof, a ladle hangs in the middle one
    w, d = p.w, p.d; X0, X1, Y0, Y1 = pit(p, 4); T = 9
    for x in (9, 16, 23):
        p.fill((x,), (Y0+1, Y1-1), range(-3, T+1), "Cast"); p.fill((x,), ran(Y0+2, Y1-2), (T,), "Cast"); p(x, Y0+2, T-1, "CastSlope", (Z, y_)); p(x, Y1-2, T-1, "CastSlope", (Z, Y))
    p.fill((16,), ran(Y0+2, Y1-2), (T,), "Beam", Y)
    for a in (10, 17): [p.fill(ran(a, a+5), (y,), (T,), "Beam", X) for y in (Y0+1, Y1-1)]
    p.fill((15, 16, 17), (8, 9), (3, 4), "Cast"); p.fill((16,), (8, 9), range(5, T), "Cast"); [p.fill((x,), (8, 9), (2,), "CastSlope", (Z, a)) for x, a in ((15, X), (17, x_))]; p.fill((16,), (8, 9), (2,), "Cast")
    for x in (11, 13, 19, 21): p.fill((x, x+1) if x in (11, 21) else (x,), ran(6, 7), (-4,), "Basin", "hot"); p.fill((x, x+1) if x in (11, 21) else (x,), ran(10, 11), (-4,), "Basin", "hot")
    p.fill(ran(10, 22), (8,), (-4,), "Channel"); roof(p, 4); [p.W.G.pop(p.cell(x, y, 4), None) for x in ran(9, 23) for y in ran(6, 11) if p.W.G.get(p.cell(x, y, 4), ("",))[0] == "Half"]; p.fill(range(w), (0,), (5,), "Slope", (z_, Y)); p.fill(range(w), (d-1,), (5,), "Slope", (z_, y_)); p.fill(range(w), (0, d-1), (4,), "Cast")
    tell(p, *vol(ran(9, 23), ran(6, 11), (-4, -3))); [p.lamp(x, 9, -1.4, 110) for x in (7, 13, 20, 26)]
def CAST_C(p):                                                           # THE LONG LANTERN: a walk crosses the pit from end to end, two rows of moulds under it, a raised roof over it with fire-lit mouths
    w, d = p.w, p.d; X0, X1, Y0, Y1 = pit(p, 3); T = 7
    for x in (8, 12, 16, 20, 24): p.fill((x,), (8, 9), range(-3, 0), "Cast")
    p.fill(ran(X0, X1), (8, 9), (-1,), "Block"); 
    for x in (8, 16, 24): p.fill((x,), (6, 11), range(-3, T+1), "Cast"); p.fill((x,), ran(7, 10), (T,), "Cast"); p(x, 7, T-1, "CastSlope", (Z, y_)); p(x, 10, T-1, "CastSlope", (Z, Y))
    for a in (9, 17): [p.fill(ran(a, a+6), (y,), (4,), "Beam", X) for y in (6, 11)]; [p.fill(ran(a, a+6), (y,), (5,), "Block") for y in (6, 11)]; [p.fill(ran(a+1, a+5), (y,), (6,), "Slot", b) for y, b in ((6, y_), (11, Y))]; [p.fill((a, a+6), (y,), (6,), "Block") for y in (6, 11)]
    roof(p, 3); [p.W.G.pop(p.cell(x, y, 3), None) for x in ran(9, 23) for y in ran(7, 10) if p.W.G.get(p.cell(x, y, 3), ("",))[0] == "Half"]; p.fill(ran(8, 24), ran(6, 11), (T,), "Cast", 0, False); p.fill(ran(8, 24), (6,), (T+1,), "CastSlope", (z_, Y)); p.fill(ran(8, 24), (11,), (T+1,), "CastSlope", (z_, y_)); p.fill(ran(8, 24), ran(7, 10), (T+1,), "Cast")
    for x in (10, 13, 18, 21): p.fill((x, x+1), (5, 6), (-4,), "Basin", "hot"); p.fill((x, x+1), (11, 12), (-4,), "Basin", "hot")
    p.fill(range(w), (0,), (4,), "Slope", (z_, Y)); p.fill(range(w), (d-1,), (4,), "Slope", (z_, y_)); p.fill(range(w), (0, d-1), (3,), "Cast"); tell(p, *vol(ran(8, 24), ran(5, 12), (-4, -3))); [p.lamp(x, y, -1.4, 90) for x in (12, 20) for y in (6, 12)]
def MAKE_B(p):                                                           # THE FOUR COLUMNS: four square columns carry a heavy crown over the roof, the ram hangs from it
    w, d = p.w, p.d; shell(p, 7, rib=9)
    for x in (5, 12): [p.fill((x, x+1), (y, y+1), range(18), "Cast") for y in (4, 11)]
    p.fill(ran(5, 13), ran(4, 12), (14, 15, 16), "Cast", 0, False); [p.fill(ran(5, 13), (y,), (17,), "CastSlope", (z_, a)) for y, a in ((4, Y), (12, y_))]; p.fill(ran(5, 13), ran(5, 11), (17,), "Block"); p.fill(ran(7, 11), ran(6, 10), (18,), "Cast"); [p.fill(ran(7, 11), (y,), (14,), "Beam", X) for y in (4, 5, 11, 12)]; p.fill(ran(8, 10), ran(6, 10), (14,), "Beam", Y)      # beams from column to column, and across them the ones that hold the ram
    p.fill(ran(8, 10), ran(7, 9), range(4, 14), "Cast"); p.fill(ran(7, 11), ran(6, 10), (5, 6), "Cast"); p.fill(ran(7, 11), ran(6, 10), (0,), "Cast"); p.fill(ran(8, 10), ran(7, 9), (0,), "Basin", "hot")
    for q, a in ((0, y_), (d-1, Y)): p.fill(ran(5, 8), (q,), (5,), "Slot", a); p.fill(ran(11, 14), (q,), (5,), "Slot", a)
    roof(p, 7); tell(p, *vol(ran(5, 13), ran(4, 12), range(6))); [p.lamp(9.5, y, 2.4, 95) for y in (3.4, 13.6)]; [p.prop("blank", x, y, 0, a) for x, y, a in ((3.9, 8.6, 90), (15.4, 8.2, 84))]
def MAKE_C(p):                                                           # THE HAMMER: one tower stands off the middle, its head reaches over the anvil and out through the roof
    w, d = p.w, p.d; shell(p, 8, rib=6); p.fill(ran(4, 7), ran(6, 10), range(17), "Block"); [p.fill((x,), (y,), range(17), "Cast") for x in (4, 7) for y in (6, 10)]; p.fill((4,), ran(6, 10), (17,), "CastSlope", (z_, X)); p.fill(ran(5, 7), ran(6, 10), (17,), "Cast")
    p.fill(ran(8, 13), ran(7, 9), (13, 14, 15), "Cast"); p.fill((8,), ran(7, 9), (12,), "CastSlope", (Z, x_)); p.fill(ran(11, 13), ran(7, 9), range(6, 13), "Cast"); p.fill(ran(8, 12), ran(7, 9), (16,), "Half"); p.fill((13,), ran(7, 9), (16,), "CastSlope", (z_, x_))
    p.fill(ran(10, 14), ran(6, 10), (0,), "Cast"); p.fill(ran(11, 13), ran(7, 9), (0,), "Basin", "hot"); p.fill((7,), ran(7, 9), (2,), "Slot", X); p.fill((14,), (6, 10), range(14), "Cast"); p.fill((14,), ran(7, 9), (13,), "Beam", Y); p.fill(ran(8, 13), ran(7, 9), (13,), "Beam", X)      # the far end of the arm lies on a frame of two thin legs
    for q, a in ((0, y_), (d-1, Y)): p.fill(ran(8, 11), (q,), (5,), "Slot", a)
    p.fill((w-1,), ran(6, 10), (5,), "Slot", X); roof(p, 8); tell(p, *vol(ran(4, 14), ran(6, 10), range(6))); [p.lamp(12, y, 2.4, 95) for y in (4.4, 12.6)]; [p.prop("blank", x, y, 0, a) for x, y, a in ((9.2, 12.4, 0), (9.2, 4.6, 8))]
def STORE_B(p):                                                          # THE SILOS: four fat square bins stand up through a low roof, a cross of passages between them
    w, d = p.w, p.d; shell(p, 4, rib=0)
    for x0, y0, h in ((4, 5, 11), (12, 5, 9), (4, 16, 9), (12, 16, 11)):
        xs, ys = ran(x0, x0+4), ran(y0, y0+5); p.fill(xs, ys, range(h), "Block"); [p.fill((x,), (y,), range(h+1), "Cast") for x in (x0, x0+4) for y in (y0, y0+5)]
        p.fill(ran(x0+1, x0+3), (y0,), (h,), "Slope", (z_, Y)); p.fill(ran(x0+1, x0+3), (y0+5,), (h,), "Slope", (z_, y_)); p.fill((x0,), ran(y0+1, y0+4), (h,), "Slope", (z_, X)); p.fill((x0+4,), ran(y0+1, y0+4), (h,), "Slope", (z_, x_))
        a = 1 if x0 == 4 else -1; q = x0+4 if a == 1 else x0; p.cut((q, q-a), ran(y0+2, y0+3), (0, 1)); p.fill((q-a,), ran(y0+2, y0+3), (0,), "Half"); p.prop("blank", q-a+.5, y0+3, .5, 0)      # the mouth of the bin, toward the passage
    roof(p, 4, t="Block"); tell(p, *vol(ran(4, 16), ran(5, 21), range(2))); [p.lamp(10.5, y, 2.6, 40) for y in (4, 13.5, 23)]; [p.lamp(x, 13.5, 2.6, 30) for x in (3, 18)]
def STORE_C(p):                                                          # THE RIBS: five high frames cross the house from side to side, racks hang between them. From outside a row of ribs over a blind wall
    w, d = p.w, p.d; shell(p, 5, rib=0)
    for y in (5, 9, 13, 17, 21):
        p.fill((4, 16), (y,), range(9), "Cast"); p.fill(ran(5, 15), (y,), (7, 8), "Cast"); p(4, y, 9, "CastSlope", (z_, X)); p(16, y, 9, "CastSlope", (z_, x_)); p.fill(ran(5, 15), (y,), (9,), "Cast"); [p.fill((x,), (y,), range(7), "Cast") for x in (8, 12)]
    for y in (5, 9, 13, 17):
        for x in (4, 16): p.fill((x,), ran(y+1, y+3), (0, 2), "Half"); [p.prop("blank", x+.5, y+1.6+q, .5+z, 0) for q in (0, 1) for z in (0, 2) if (x+y+q+z) % 3]
    roof(p, 5, t="Block"); tell(p, *vol(ran(4, 16), ran(5, 21), range(3))); [p.lamp(10.5, y, 2.6, 40) for y in (3.5, 11.5, 15.5, 23.5)]
def WAKE_B(p):                                                           # THE TWO OVENS: two blocks face each other over a hot aisle, joined high up
    w, d = p.w, p.d; shell(p, 8)
    for x0 in (6, 13): p.fill(ran(x0, x0+3), ran(7, 13), range(15), "Cast"); p.fill(ran(x0, x0+3), (7,), (15,), "CastSlope", (z_, Y)); p.fill(ran(x0, x0+3), (13,), (15,), "CastSlope", (z_, y_)); p.fill(ran(x0, x0+3), ran(8, 12), (15,), "Cast")
    p.fill((10, 11, 12), ran(8, 12), (10, 11, 12), "Cast"); [p.fill((x,), ran(8, 12), (9,), "CastSlope", (Z, a)) for x, a in ((10, x_), (12, X))]; p.fill((9,), ran(8, 12), (1, 2), "Slot", X); p.fill((13,), ran(8, 12), (1, 2), "Slot", x_); p.fill((6,), ran(9, 11), (1,), "Slot", x_); p.fill((16,), ran(9, 11), (1,), "Slot", X)
    for q, a in ((0, y_), (d-1, Y)): p.fill(ran(10, 12), (q,), (5, 6), "Slot", a)
    for x in (3, w-4): p.fill((x,), (0,), range(8), "Cast")
    roof(p, 8); tell(p, *vol(ran(6, 16), ran(7, 13), range(6))); [p.lamp(x, y, 2.2, 90) for x, y in ((4.4, 10.5), (18.6, 10.5), (11.5, 10.5), (11.5, 5.0), (11.5, 16.0))]
def WAKE_C(p):                                                           # THE FOUR STACKS: a low broad hearth with fire all round its foot, a stack on each corner
    w, d = p.w, p.d; shell(p, 7); p.fill(ran(6, 16), ran(6, 13), range(6), "Cast"); p.fill(ran(7, 15), ran(7, 12), (6, 7, 8), "Block"); p.fill(ran(8, 14), ran(8, 11), (9,), "Cast")
    for q, a in ((6, y_), (13, Y)): p.fill(ran(9, 13), (q,), (0,), "Slot", a); p.fill(ran(9, 13), (q,), (3,), "Slot", a)
    for q, a in ((6, x_), (16, X)): p.fill((q,), ran(8, 11), (0,), "Slot", a); p.fill((q,), ran(8, 11), (3,), "Slot", a)
    for x in (6, 15): [p.fill((x, x+1), (y, y+1), range(6, 15 if (x == 6) == (y == 6) else 13), "Cast") for y in (6, 12)]
    for q, a in ((0, y_), (d-1, Y)): [p.fill(ran(x, x+2), (q,), (4,), "Slot", a) for x in (4, 10, 16)]
    roof(p, 7); tell(p, *vol(ran(6, 16), ran(6, 13), range(6))); [p.lamp(x, y, 2.2, 90) for x, y in ((4.4, 10), (18.6, 10), (11.5, 4.6), (11.5, 15.4))]
def COLD_B(p):                                                           # THE DRUMS: six upright drums in two rows, pipes from one to the next, machines standing in the cold between them
    w, d = p.w, p.d; shell(p, 3, rib=0); Xs, Ys = (7, 15, 23), (7, 17)
    for i, x in enumerate(Xs):
        for j, y in enumerate(Ys): h = 9+(i+j) % 2*2; octa(p, x, y, 2, range(h), "Block", 1); octa(p, x, y, 2, (0, h-1), "Cast", 1); p.fill(ran(x-1, x+1), ran(y-1, y+1), (h,), "Half")
    for y in Ys: [p.fill(ran(a, a+2), (y,), (6,), "Pipe") for a in (10, 18)]; [p(q, y, 6, "Pipe", (a,)) for q, a in ((10, x_), (12, X), (18, x_), (20, X))]
    for x in Xs: p.fill((x,), ran(10, 14), (6,), "Pipe"); p(x, 10, 6, "Pipe", (y_,)); p(x, 14, 6, "Pipe", (Y,)); p.fill((x,), (12,), range(6), "Cast")
    for x in (10, 18): p.fill(ran(x, x+2), ran(10, 14), (-1,), "Basin", "cold")
    tell(p, *vol(ran(5, 25), ran(5, 19), range(4))); [p.lamp(x, 12.5, 2.2, 45) for x in (5, 26)]; [p.prop("machine", x+.5+q, y+.5, 0, 0) for x in (10, 18) for q in (0, 1, 2) for y in (6, 8, 16, 18)]
def COLD_C(p):                                                           # THE HANGING PIPES: rows of frames carry a bed of cold pipe over his head, the machines stand under it in ranks
    w, d = p.w, p.d; shell(p, 3, rib=0)
    for x in ran(5, 25, 5):
        for y in (5, 12, 19): p.fill((x,), (y,), range(9), "Cast")
        p.fill((x,), ran(6, 11), (7,), "Beam", Y); p.fill((x,), ran(13, 18), (7,), "Beam", Y); p.fill((x,), ran(5, 19), (8,), "Cast"); p(x, 5, 9, "CastSlope", (z_, Y)); p(x, 19, 9, "CastSlope", (z_, y_)); p.fill((x,), ran(11, 13), (9, 10), "Cast")
    for y in (6, 8, 10, 14, 16, 18): [p.fill(ran(x+1, x+4), (y,), (8,), "Pipe") for x in ran(5, 20, 5)]; [p(q, y, 8, "Pipe", (a,)) for x in ran(5, 20, 5) for q, a in ((x+1, x_), (x+4, X))]
    for x in ran(6, 21, 5): p.fill(ran(x, x+3), ran(7, 10), (-1,), "Basin", "cold"); p.fill(ran(x, x+3), ran(14, 17), (-1,), "Basin", "cold")
    tell(p, *vol(ran(5, 25), ran(5, 19), range(4))); [p.lamp(x, 12.5, 2.2, 45) for x in (8, 18)]; [p.prop("machine", x+.5+q, y+.5, 0, 0) for x in ran(6, 21, 5) for q in (.4, 2.6) for y in (6, 11, 13, 18)]
def core(p, top): p.fill(ran(5, 7), ran(5, 7), range(top), "Block"); [p.fill((x,), (y,), range(top), "Cast") for x in (5, 7) for y in (5, 7)]
def WATCH_B(p):                                                          # THE SPIRE: three stages, each thinner than the one under it, a heavy bar across the top looks out both ways
    w, d = p.w, p.d; shell(p, 9, rib=0); core(p, 24); roof(p, 9, t="Block"); p.fill(ran(3, 9), ran(3, 9), (9, 10, 11, 12, 13, 14, 15), "Block"); [p.fill((x,), (y,), ran(9, 16), "Cast") for x in (3, 9) for y in (3, 9)]
    for q, a in ((3, Y), (9, y_)): p.fill(ran(4, 8), (q,), (16,), "Slope", (z_, a)); p.fill(ran(5, 7), (q,), (12, 13), "Slot", neg(a))
    for q, a in ((3, X), (9, x_)): p.fill((q,), ran(4, 8), (16,), "Slope", (z_, a)); p.fill((q,), ran(5, 7), (12, 13), "Slot", neg(a))
    p.fill(ran(4, 8), ran(4, 8), range(16, 20), "Block"); p.fill(ran(2, 10), ran(5, 7), (20, 21, 22), "Cast", 0, False); p.fill(ran(5, 7), (2, 3, 9, 10), (20, 21, 22), "Cast", 0, False); p.fill(ran(3, 9), ran(4, 8), (20, 21, 22), "Cast", 0, False); p.fill(ran(3, 9), ran(4, 8), (19,), "Cast", 0, False); p.fill(ran(4, 8), ran(4, 8), (23,), "Cast")
    for q, a in ((2, x_), (10, X)): p.fill((q,), ran(5, 7), (21,), "Slot", a)
    for q, a in ((2, y_), (10, Y)): p.fill(ran(5, 7), (q,), (21,), "Slot", a)
    tell(p, *vol(ran(4, 8), ran(4, 8), range(7))); [p.lamp(x, y, 2.6, 50) for x, y in ((2.5, 2.5), (10.5, 10.5))]
def WATCH_C(p):                                                          # THE FOUR LEGS: the head stands on four legs over a low house, he sees the sky between them
    w, d = p.w, p.d; shell(p, 5, rib=0)
    for x in (1, 10): [p.fill((x, x+1), (y, y+1), range(15), "Cast") for y in (1, 10)]
    core(p, 17); roof(p, 5, t="Block"); p.fill(ran(1, 11), ran(1, 11), (15,), "Cast"); [(p.fill(ran(3, 9), (a,), (15,), "Beam", X), p.fill((a,), ran(3, 9), (15,), "Beam", Y)) for a in (1, 2, 10, 11)]; p.fill(ran(0, 12), ran(0, 12), ran(16, 20), "Block"); p.fill((0, 12), (0, 12), ran(16, 21), "Cast"); p.fill(ran(1, 11), ran(1, 11), ran(17, 19), "Block")
    for q, a in ((0, y_), (12, Y)): p.fill(ran(3, 9), (q,), (18,), "Slot", a); p.fill(ran(1, 11), (q,), (21,), "Slope", (z_, neg(a)))
    for q, a in ((0, x_), (12, X)): p.fill((q,), ran(3, 9), (18,), "Slot", a); p.fill((q,), ran(1, 11), (21,), "Slope", (z_, neg(a)))
    p.fill(ran(1, 11), ran(1, 11), (21,), "Block"); p.fill(ran(4, 8), ran(4, 8), (22, 23), "Cast"); [p.fill((x,), (6,), (10,), "Cast") for x in (3, 4, 8, 9)]; [p.fill((6,), (y,), (10,), "Cast") for y in (3, 4, 8, 9)]; [p.fill((a,), ran(3, 9), (10,), "Beam", Y) for a in (2, 10)]; [p.fill(ran(3, 9), (a,), (10,), "Beam", X) for a in (2, 10)]
    tell(p, *vol(ran(4, 8), ran(4, 8), range(7))); [p.lamp(x, y, 2.6, 50) for x, y in ((3.5, 6.5), (9.5, 6.5))]
NEW = dict(BREAK=(BREAK_B, BREAK_C), POWER=(POWER_B, POWER_C), CAST=(CAST_B, CAST_C), MAKE=(MAKE_B, MAKE_C), STORE=(STORE_B, STORE_C), WAKE=(WAKE_B, WAKE_C), COLD=(COLD_B, COLD_C), WATCH=(WATCH_B, WATCH_C))
WHAT2 = dict(BREAK=("forked cranes", "press", "heap and mast"), POWER=("three boilers", "lying boiler", "stepped oven"), CAST=("long slit", "ladle frames", "lantern"), MAKE=("two frames", "four columns", "hammer"), STORE=("stepped bunker", "silos", "ribs"), WAKE=("stepped block", "two ovens", "four stacks"), COLD=("tall fins", "drums", "hanging pipes"), WATCH=("wide head", "spire", "four legs"))
