# the eye-height places of the fortress, found from its own gate and buttresses: eye, look at, height of the view in degrees, then men (x, y, turn)
_g = lambda x, y, h=1.7: (x, y, ft.out_(x, y)+h)
def _below(W):                                                           # on the slope below, looking straight up the hill at the whole front and the gate steps
    c = (ft.X0+ft.X1)/2+.5; return _g(c, -62), (c, 0, 0), 56, (c+3, -30, .7)
def _front(W):                                                           # close under the front, looking along it: the buttresses one behind the other
    s = 1 if ft.MIR else -1; e = ft.XR+9 if s > 0 else ft.XL-9; return _g(e, -22), ((ft.X0+ft.X1)/2-s*8, -5, 2), 64, (e-s*9, -15, .7)
def _corner(W):                                                          # from further off beside the corner: the front and the side wall climbing the hill
    s = 1 if ft.MIR else -1; s = -s; e = ft.XR+46 if s > 0 else ft.XL-46; return _g(e, -30), ((ft.X0+ft.X1)/2+s*14, 22, 18), 66, (e-s*22, -16, .7)
def _under(W):                                                           # between the foundation walls under the floors: the place with the longest free look down the hill and to the sides
    lo = ft.lows(W.G); best = (0,)
    def free(x, y, a):
        p = [x, y, ft.out_(x, y)+1.7]; d = (math.sin(a)*.2, -math.cos(a)*.2, -math.cos(a)*.2*ft.TAN*.9)
        for i in range(250):
            p = [u+v for u, v in zip(p, d)]; k = tuple(math.floor(v) for v in p)
            if k in W.G or W.earth(k): return i*.2
        return 50
    for x in range(ft.XL+5, ft.XR-5):
        for y in range(8, 62):
            z = ft.surf(x, y)
            if any(lo.get((x+i, y+j), 99) < z+7 for i in (-1, 0, 1) for j in (-1, 0, 1)): continue
            for m in (-.5, -.25, 0, .25, .5):
                q = [free(x+.5, y+.5, m+a*.17) for a in (-3, -2, -1, 0, 1, 2, 3)]; s = sum(min(v, 34) for v in q)+3*min(q[2:5])
                if s > best[0]: best = (s, x+.5, y+.5, m, q)
    _, x, y, m, q = best; print("under", best); r = min(9, q[3]-1.5); return _g(x, y), (x+math.sin(m)*20, y-math.cos(m)*20, ft.out_(x, y-math.cos(m)*20)+4.5), 74, (x+math.sin(m+.17)*r, y-math.cos(m+.17)*r, .2)
def _low(W):                                                             # from below, close: the foundation walls stepping out of the front, a man at the foot of one
    f = W.fin[len(W.fin)//2]; return _g(f-9, -31), (f+5, 0, -3), 66, (f-3.5, -17, .5)
def _bank(W):                                                            # the rail on its bank, coming off the hill round to the gate
    q = (lambda x: ft.X0+ft.X1+1-x) if ft.MIR else (lambda x: x); return _g(q(-31), -8), (q(-9), 14, 0), 66, (q(-22), 3, .6)
EYE.update({"low": _low, "bank": _bank, "below": _below, "front": _front, "corner": _corner, "under": _under})
