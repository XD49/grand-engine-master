# the eye-height places of the fortress, found from its own gate and buttresses: eye, look at, height of the view in degrees, then men (x, y, turn)
_g = lambda x, y, h=1.7: (x, y, ft.out_(x, y)+h)
def _below(W):                                                           # on the slope below, looking up at the whole front and the gate steps
    s = 1 if W.foot[0] < W.gate["main"][0][0] else -1; x = W.foot[0]-s*18; return _g(x, -60), ((ft.X0+ft.X1)/2+s*1, 0, 1), 58, (x+s*12, -35, .7)
def _front(W):                                                           # close under the front, looking along it: the buttresses one behind the other
    s = 1 if ft.MIR else -1; e = ft.XR+9 if s > 0 else ft.XL-9; return _g(e, -22), ((ft.X0+ft.X1)/2-s*8, -5, 2), 64, (e-s*9, -15, .7)
def _corner(W):                                                          # from further off beside the corner: the front and the side wall climbing the hill
    s = 1 if ft.MIR else -1; s = -s; e = ft.XR+46 if s > 0 else ft.XL-46; return _g(e, -30), ((ft.X0+ft.X1)/2+s*14, 22, 18), 66, (e-s*22, -16, .7)
def _under(W):                                                           # between two buttress walls under the second terrace, looking down the hill and out
    f = W.fin[2]; c = (f+2+W.fin[3])/2; return _g(c+2, 40), (c-1, 2, -13), 64, (c-1.5, 29, .2)
EYE.update({"below": _below, "front": _front, "corner": _corner, "under": _under})
