# the UI Designer's own screens (tools/ui-mockups), with the rendered sprites in place of the drawn metal.  Numbers, pictures and stills are theirs, unchanged.
import sys, os; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.abspath(HERE+"/../../../../tools/ui-mockups"))
import numpy as np; from PIL import Image
import ui_state_1 as S, ui_hud_1 as H, ui_tube_1 as T, ui_frame_1 as F, ui_look_1 as L, ui_night_1 as N
KEEP = {k: getattr(F, k) for k in "bracket well glass itembar slotin life tile tab injector gun thin prompt panel pack bezel standin".split()}; BARY0 = S.BARY; W8 = [""]; DROP = 83     # DROP: the bar's bottom rail sits on the screen edge (director, 12-23)
PAD = dict(item_bar=40, slot_selected=10, gun_housing=30, injector_frame=22, clock_tab=14, tile_a=14, tile_b=14, tile_c=14, life_housing=14, life_ice=14, plus_plate=10, climb_line=12, prompt_plate=14, hold_bar=10, pack_panel=24, hand_panel=24, list_panel=24, map_ring=24)
_c = {}; EDGE = [False]; LX0 = S.LX
# on the edges: item bar slots end on the bottom edge; gun block right and bottom; injector right; life bar left and bottom; states left; state list left
AT = dict(bar_y=1011, gun=(1611, 980), inj=(1858, 904), life=(0, 1056), tile=(0, 952), lx=0)
def sprite(n):
    f = n+W8[0]; f = f if os.path.exists(f"{HERE}/png/{f}.png") else n
    if f not in _c: a = np.asarray(Image.open(f"{HERE}/png/{f}.png").convert("RGBA"), float); _c[f] = a[..., :3], a[..., 3]/255
    return _c[f]
def dim(l): return np.array(F.DIMM[l])
def lay(im, n, x, y, light, crop=None):
    c, a = sprite(n); a = a.copy(); a[:, max(0, crop)+PAD[n]:] = 0
    L.put(im, int(x)-PAD[n], int(y)-PAD[n], c*dim(light), a)
def whole(im, n, x, y, light): c, a = sprite(n); L.put(im, int(x)-PAD[n], int(y)-PAD[n], c*dim(light), a)
no = lambda *a, **k: None
def itembar(im, light, on=0, items=None):
    whole(im, "item_bar", S.BARX-9, S.BARY-6, light)
    for i, it in enumerate(items or F.BAR):
        if not it: L.put(im, S.BARX+i*S.SP+1, S.BARY+1, np.zeros((S.SL-2, S.SL-2, 3)), np.ones((S.SL-2, S.SL-2))*(.12 if W8[0] else .26))      # empty places are darker
        slotin(im, S.BARX+i*S.SP, S.BARY, it, light, str((i+1) % 10), i, i == on)
def slotin(im, x, y, it, light, key="", seed=0, on=False): KEEP["slotin"](im, x, y, it, light, key, seed, False); whole(im, "slot_selected", x, y, light) if on else None
def life(im, light, hp, ice, plus=None):
    X, Y = AT["life"] if EDGE[0] else (40, 1016); whole(im, "life_housing", X, Y, light); a = np.asarray(F.v05(hp, ice, 1, "fill shadow frost"), float); L.put(im, X-4, Y-24, a[..., :3]*dim(light), a[..., 3]/255); lay(im, "life_ice", X, Y, light, int(358*ice))
    if plus is not None: whole(im, "plus_plate", X+361, min(Y, 1055), light); F.paint(im, F.H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 14, 14, 100, 100), X+366, min(Y, 1055)+5, F.WHITE if plus else (92, 97, 104), light, "healing plus")
def under(n, k, off=lambda *a: a[:2]):
    def f(im, *a, **kw): light, x, y = off(*a, **kw); whole(im, n, x, y, light); KEEP[k](im, *a, **kw)
    return f
def tab(im, cx, cy, s, light, seed):
    if EDGE[0]: cx = min(max(cx, 36), 1884)                              # the clock's glass stays whole on the screen
    whole(im, "clock_tab", cx-37, cy-14, light); T.words(im, cx, cy+.5, s, 19, F.WHITE, light, name="countdown")
def gun(im, light, n, spare):
    x, y = AT["gun"] if EDGE[0] else (H.GX, H.GY); whole(im, "gun_housing", x, y, light); KEEP["gun"](im, light, n, spare, x, y)
def injector(im, light, n, wait=None):
    x, y = AT["inj"] if EDGE[0] else (H.IX, H.IY); F.tab = no; whole(im, "injector_frame", x, y, light); KEEP["injector"](im, light, n, wait, x, y); F.tab = tab
    if wait: tab(im, x+27, y-17, F.clock(wait), light, 77)
def tile(im, x, y, t, light, seed=1, time=True):
    if EDGE[0] and time: x, y = x-40+AT["tile"][0], AT["tile"][1]
    whole(im, "tile_"+"abc"[round((x-AT["lx"])/76 if time else (y-528)/88) % 3], x, y, light); KEEP["tile"](im, x, y, t, light, seed, time)
def thin(im, light, share, col, x, y, w, h): whole(im, "climb_line" if h > w else "hold_bar", x-4, y-4, light); KEEP["thin"](im, light, share, col, x, y, w, h)
def prompt(im, light, x, y, word, fill=None): whole(im, "prompt_plate", int(x-81), y-24, light); KEEP["prompt"](im, light, x, y, word, fill)
def panel(im, x, y, w, h, light, seed): whole(im, {71: "pack_panel", 73: "hand_panel", 78: "list_panel"}[seed], x, y, light)
def bezel(im, cx, cy, R, r, light, seed=3, only=None):
    if only != "ring": KEEP["bezel"](im, cx, cy, R, r, light, seed, "glass")
    whole(im, "map_ring", cx-R, cy-R, light)
MINE = dict(itembar=itembar, slotin=slotin, life=life, tile=tile, tab=tab, injector=injector, gun=gun, thin=thin, prompt=prompt, panel=panel, bezel=bezel, bracket=no, well=no, glass=no, standin=no)
def use(kind, edge=None):                                                           # "drawn", "" or "_light"
    drawn = kind == "drawn"; edge = not drawn; W8[0] = "" if drawn else kind; S.BARY = BARY0 if drawn else BARY0+(89 if kind else DROP)
    EDGE[0] = edge; S.LX = AT["lx"] if edge else LX0
    if edge: S.BARY = AT["bar_y"]
    for k in KEEP: setattr(F, k, KEEP[k] if drawn else MINE.get(k, KEEP[k]))
    F.standin = no; F.metal(True); T.bezel = F.bezel
def climbing(l="day"): im = S.body(l, "climb", True, .55); F.itembar(im, l, None), F.life(im, l, .8, .5, True), F.injector(im, l, 2), F.gun(im, l, 32, 3); F.thin(im, l, .62, F.WHITE, 1022, 620, 5, 150); return im
def picking(l="day"): im = S.body(l, "low", True, .55); F.itembar(im, l), F.life(im, l, .8, .2, True), F.injector(im, l, 2), F.gun(im, l, 32, 3); F.prompt(im, l, 1180, 560, "search", .6); return im
def world(kind): return T.opened("day", [F.HOT, F.HEAT, F.ROOF])

def area(kind):                                                          # share of the 1920 x 1080 screen covered by hardware: everything, and where nothing shows through. The fight screen, no map or pack
    use(kind); put = L.put; m = np.zeros((1080, 1920))
    def rec(im, x, y, c, a):
        a = np.clip(np.broadcast_to(np.asarray(a, float), np.asarray(c).shape[:2]), 0, 1); x, y = int(x), int(y); h, w = a.shape; x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x+w, 1920), min(y+h, 1080)
        if x1 > x0 and y1 > y0: k = np.s_[y0:y1, x0:x1]; m[k] = 1-(1-m[k])*(1-a[y0-y:y1-y, x0-x:x1-x])
        return put(im, x, y, c, a)
    mods = [q for q in list(sys.modules.values()) if getattr(q, "put", None) is put]; [setattr(q, "put", rec) for q in mods]
    im = Image.new("RGB", (1920, 1080)); bk = L.back; L.back = lambda l: im
    try: T.hud("day", cross=False)
    finally: L.back = bk; [setattr(q, "put", put) for q in mods]
    return round(100*(m > .5).mean(), 2), round(100*(m > .9).mean(), 2)
def contrast(kind):
    use(kind); out = {}
    for l, _ in F.LIGHTS:
        T.LOG.clear(); im = T.hud(l, cross=False)
        for r in F.ROWS: out[r, l] = min(T.ratio(im, *g[1:]) for g in T.LOG if g[0] == r)
    return out
