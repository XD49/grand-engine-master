# ART-HUD-3: the gun block two ways on the real screen.  screen4("A" or "B", state, light); states: gun, wait, reload, nogun, nogun_wait.  Everything else is v03, not touched.
import sys, os; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE+"/../v03")
import hud3 as C, numpy as np; from hud3 import U, F, L, T, H, clip; from PIL import Image
_p = C.path; C.path = lambda n: f"{HERE}/png/{n}.png" if os.path.exists(f"{HERE}/png/{n}.png") else _p(n); C.PAD.update(gun_step=24, gun_strip=24, injector_corner=24, clock_insert=10)
W, HT = 1920, 1080; GREY = (150, 156, 163)
# name: left, top, width, height of the metal or glass, px on 1920 x 1080
BOX = dict(A=dict(gun_block=(1701, 930, 219, 150), injector_step=(1701, 1005, 75, 75), injector_well=(1707, 1011, 63, 63), injector_countdown=(1707, 1011, 63, 25), gun_well=(1782, 936, 132, 69), rounds_glass=(1782, 1011, 132, 63), reload_bar=(1794, 1066, 108, 5)),
           B=dict(gun_block=(1776, 930, 144, 150), injector_well=(1782, 936, 72, 27), injector_countdown=(1857, 937.5, 57, 24), gun_well=(1782, 969, 132, 42), rounds_glass=(1782, 1017, 132, 57), reload_bar=(1794, 1066, 108, 5)),
           both=dict(injector_corner=(1845, 1005, 75, 75), injector_well=(1851, 1011, 63, 63), injector_countdown=(1851, 1011, 63, 25)))
TX = dict(A={"rounds": (1908, 1042, "right", 60), "spare magazines": (1908, 991, "right", 20), "injector count": (1766, 1061, "right", 20), "injector clock": (1738.5, 1023.5, "middle", 20)},
          B={"rounds": (1908, 1043, "right", 60), "spare magazines": (1908, 998, "right", 20), "injector count": (1850, 950, "right", 20), "injector clock": (1885.5, 949.5, "middle", 20)},
          both={"injector count": (1910, 1061, "right", 20), "injector clock": (1882.5, 1023.5, "middle", 20)})
_pic = F.picture; _lie = {}
def picture(name, q, flip=False):                                        # the same injector picture, turned to lie along the strip
    if name != "injector_lying": return _pic(name, q, flip)
    if q not in _lie:
        c, a = _pic("injector", 200); i = Image.fromarray(np.dstack([np.asarray(c)*np.asarray(a)[..., None], np.asarray(a)*255]).clip(0, 255).astype("u1"), "RGBA").rotate(-43, Image.BICUBIC, expand=True); i = i.crop(i.getbbox()); i = i.resize((q, round(i.height*q/i.width)), Image.LANCZOS); v = np.asarray(i, float); al = v[..., 3]/255; _lie[q] = v[..., :3]/np.maximum(al, .02)[..., None], al
    return _lie[q]
F.picture = picture; NOW = dict(way="A", gun=True, load=None)
def slotted(im, light, x, n, wait):                                      # injector in a 63 px place: corner at x, 1011
    if wait: C.whole(im, "clock_insert", x, 1011, light); U.pic(im, "injector", x+3, 1035, 38, light, .82)
    else: U.pic(im, "injector", x+5, 1016, 50, light)
    U.text(im, "injector count", str(n), U.WHITE, light)
    if wait: U.text(im, "injector clock", U.clock(wait), U.WHITE, light, "countdown number", glass=True)
def right(im, light, n, spare):
    if not NOW["gun"]: return
    w, load = NOW["way"], NOW["load"]; b = BOX[w]; C.whole(im, "gun_step" if w == "A" else "gun_strip", *b["gun_block"][:2], light)
    x, y, _, h = b["gun_well"]; U.pic(im, "rifle_side", x+5 if w == "A" else x+4, y+(7 if w == "A" else 2), 122 if w == "A" else 120, light)
    x, y, q, h = b["rounds_glass"]; s_ = np.zeros((h, q)); s_[7:-5, 34:-6] = .42; L.put(im, x, y, np.zeros((h, q, 3)), C.ND.gaussian_filter(s_, 4))      # the glass is darker behind the number, so the red one reads at night
    U.text(im, "rounds", str(n), GREY if load is not None else F.RD if n <= 10 else U.WHITE, light, f"rounds {n} {load is None}", glass=True)
    X, Y = U.TX["spare magazines"][:2]; U.sign(im, H.ammomask("mag", .55), int(X-31), int(Y-10), (222, 230, 238), light, "spare"); U.text(im, "spare magazines", str(spare), U.WHITE, light)
    if load is not None:                                                 # the rule of UI-HUD-1: old number grey, a bar fills over the reload time
        x, y, q, h = b["reload_bar"]; k = int(q*load); L.put(im, x, y, np.ones((h, q, 3))*np.array((58, 63, 70)), np.full((h, q), .9)); L.put(im, x, y, np.ones((h, k, 3))*np.array(U.WHITE)*T.SMALLM[light], .8+.2*C.cloud((h, k), 4, 9))
def injector(im, light, n, wait):
    if not NOW["gun"]: C.whole(im, "injector_corner", 1845, 1005, light); return slotted(im, light, 1851, n, wait)
    if NOW["way"] == "A": return slotted(im, light, 1707, n, wait)
    x, y, w, h = BOX["B"]["injector_well"]; U.pic(im, "injector_lying", x+2, y+7, 50, light, .82 if wait else 1.); U.text(im, "injector count", str(n), U.WHITE, light)
    if wait: U.text(im, "injector clock", U.clock(wait), U.WHITE, light, "countdown number", glass=True)
U0 = U.right, U.injector, dict(U.TX)
def use(way, gun=True, load=None):
    NOW.update(way=way, gun=gun, load=load); U.TX.clear(); U.TX.update(U0[2])
    if way: U.right, U.injector = right, injector; U.TX.update(TX[way] if gun else TX["both"])
    else: U.right, U.injector = U0[:2]                                  # today's approved block
ST = dict(gun=dict(n=32, spare=2, wait=None, inj=2), low=dict(n=9, spare=2, wait=None, inj=2), wait=dict(n=32, spare=2, wait=9, inj=1), reload=dict(n=9, spare=2, wait=None, inj=2), nogun=dict(wait=None, inj=2), nogun_wait=dict(wait=9, inj=1))
def screen4(way, state, light="day", kind="play", **k): use(way, not state.startswith("nogun"), .6 if state == "reload" else None); C.GUN[0] = NOW["gun"]; im = U.screen(light, kind, .62, .5, **{**ST[state], **k}); C.GUN[0] = True; return im
def covered(way, state):                                                 # px of the lower right (x >= 1440, y >= 810) under hardware: metal, glass and pictures, not shadows
    put = L.put; m = np.zeros((HT, W))
    def rec(im, x, y, c, a):
        a = clip(np.broadcast_to(np.asarray(a, float), np.asarray(c).shape[:2])); x, y = int(x), int(y); h, w = a.shape; x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x+w, W), min(y+h, HT)
        if x1 > x0 and y1 > y0: k = np.s_[y0:y1, x0:x1]; m[k] = 1-(1-m[k])*(1-a[y0-y:y1-y, x0-x:x1-x])
        return put(im, x, y, c, a)
    mods = [q for q in list(sys.modules.values()) if getattr(q, "put", None) is put]; [setattr(q, "put", rec) for q in mods]
    try: screen4(way, state)
    finally: [setattr(q, "put", put) for q in mods]
    return int((m[810:, 1440:] > .5).sum())
