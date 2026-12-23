# ART-HUD-2: the UI Designer's own grid screens (tools/ui-mockups/ui_grid_1.py: places, text, pictures) with the rendered metal and glass in place of the plain blocks.  Their files are called, never edited.
import os, sys, zlib; from scipy import ndimage as ND; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.abspath(HERE+"/../../../../tools/ui-mockups"))
import ui_grid_1 as U; from ui_grid_1 import F, L, T, S, N, H; import numpy as np; from PIL import Image, ImageDraw; clip = lambda v: np.clip(v, 0, 1)
PAD = dict(item_bar=24, slot_selected=10, life_block=24, gun_block=24, tile_a=14, tile_b=14, tile_c=14, injector_tile=14, injector_feet=14, clock_tab=14, stamina_hand=12, stamina_bar=14, pack_panel=24, list_panel=24, climb_line=12, prompt_plate=14, hold_bar=10, map_ring=24, glass_life=6, glass_warmth=6, frost=8, glass_hand=6, glass_bar=6); PAD.update({"liquid_"+k: 6 for k in ("life", "life_low", "warmth", "warmth_low", "hand", "hand_low", "bar", "bar_low")})
TL, TR, TB, LOW, CAP = 243, 10.5, 8., .25, 9; SLOW = .30; _c = {}
def path(n): p = f"{HERE}/png/{n}.png"; return p if os.path.exists(p) else f"{HERE}/../v02/png/{n}.png"
def sprite(n):
    if n not in _c: a = np.asarray(Image.open(path(n)).convert("RGBA"), float); _c[n] = a[..., :3], a[..., 3]/255
    return _c[n]
dim = lambda l: np.array(F.DIMM[l]); R = lambda v: int(np.floor(v+.5))
def whole(im, n, x, y, light, keep=None): c, a = sprite(n); L.put(im, R(x)-PAD[n], R(y)-PAD[n], c*dim(light), a if keep is None else a*keep)
def liquid(im, n, x, y, light, share, l, up=False):                      # body cut to length + the last CAP px of the picture as its end
    c, a = sprite(n); p = PAD[n]; v = R(l*clip(share))
    if v < 2: return
    k = min(CAP, v); lift = {"day": 1., "bliz": 1., "fire": np.array((1., .95, .92)), "dark": .92}[light]                               # a level must read at night: dimmed less than the metal
    if not up: b = np.hstack([a[:, p:p+v-k], a[:, p+l-k:p+l]]); q = np.hstack([c[:, p:p+v-k], c[:, p+l-k:p+l]]); L.put(im, x, R(y)-p, q*lift, b)
    else: b = np.vstack([a[p:p+k], a[p+l-v+k:p+l]]); q = np.vstack([c[p:p+k], c[p+l-v+k:p+l]]); L.put(im, R(x)-p, y+l-v, q*lift, b)
def frost(im, x, y, light, start, amount=1.):                            # from the far end, ragged, stops at the level
    s = sprite("frost")[1]; X = np.arange(s.shape[1])-PAD["frost"]; r = np.random.default_rng(3).random((s.shape[0]//3+1, s.shape[1]//3+1)).repeat(3, 0).repeat(3, 1)[:s.shape[0], :s.shape[1]]; whole(im, "frost", x, y, light, clip((X-(start+7)+8*(r-.5))/20)*amount)
def vessel(im, name, share, col, light, ice=0., low=.25):
    x, y, w, h = U.BOX[name]; k = name.split("_")[0]; my = y+h/2; liquid(im, f"liquid_{k}"+"_low"*(share <= LOW), x, my-TB, light, share, TL); whole(im, "glass_"+k, x, y, light)
    if ice > .02: frost(im, x, y, light, TL*share, .75+.25*(share <= LOW)) if k == "warmth" else frost(im, x, y, light, TL*max(share, .5), .8)
AT = {11: "item_bar", 21: "life_block", 23: "gun_block", 40: "tile_a", 41: "tile_b", 42: "tile_c", 51: "injector_tile", 77: "clock_tab", 71: "pack_panel", 78: "list_panel", 9: "climb_line", 31: "prompt_plate", 34: "hold_bar"}
def bracket(im, x, y, w, h, light, seed=1, *a, **k):
    if seed == 51 and GUN[0]: whole(im, "injector_feet", x, y, light)               # only while the gun block shows
    whole(im, AT[seed], x, y, light) if seed in AT else None
def well(im, x, y, w, h, light, seed=2, col=None, r=3):                  # places with nothing in them are darker
    if col is not None and col == tuple(int(v*.74) for v in F.SLOT): L.put(im, x+1, y+1, np.zeros((h-2, w-2, 3)), np.full((h-2, w-2), .26))
_slot = U.slot; no = lambda *a, **k: None
def slot(im, x, y, it, light, seed, key="", on=False, *a, **k): _slot(im, x, y, it, light, seed, key, False, *a, **k); whole(im, "slot_selected", x, y, light) if on else None
def bezel(im, cx, cy, R_, r, light, seed=3, only=None):
    if only in (None, "glass"): _bz(im, cx, cy, R_, r, light, seed, "glass")
    if only in (None, "ring"): whole(im, "map_ring", cx-R_, cy-R_, light)
# ---- 12-23 checker's notes: 30 places in the pack, nothing clean, a screen without the gun
import inspect; GUN = [True]; _right = U.right
def right(im, light, n, spare): _right(im, light, n, spare) if GUN[0] else None
U.right = right; UP = 150; x_, y_, w_, h_ = U.BOX["open_panel"]; U.BOX["open_panel"] = x_, y_-UP, w_, h_+UP
for k_ in ("pack title", "by hand title", "by hand word"): t_ = U.TX[k_]; U.TX[k_] = (t_[0], t_[1]-UP)+tuple(t_[2:])
src = inspect.getsource(U.openpack)
for a_, b_ in (("705", str(705-UP)), ("663", str(663-UP)), ("('axe', 'bench', None, None)", "('axe', 'bench', None, None, None, None)"), ("enumerate(F.PACK)", "enumerate(F.PACK+[None]*(30-len(F.PACK)))")): assert a_ in src, a_; src = src.replace(a_, b_)
exec(src, U.__dict__)
KIND = dict(axe="steel", match="card", stick="wood", kindling="wood", cobble="stone", flake="stone", tin="steel", flare="card", coat="cloth", bench="steel", rifle_side="steel", injector="steel"); _pic = F.picture; _pc = {}
def cloud(sh, s, seed): n = ND.gaussian_filter(np.random.default_rng(seed).random(sh), s, mode="wrap"); return clip((n-n.mean())/(n.std()*4+1e-9)+.5)
def picture(name, q, flip=False):                                        # an item as it comes out of a pack: soot in the hollows, rust or mud, worn edges, rime on top
    k = name, q, flip
    if k in _pc or name not in KIND: return _pc.get(k) or _pic(name, q, flip)
    c, al = _pic(name, q, flip); c = np.array(c, float); al = np.asarray(al, float); s = q/59; sh = al.shape; K = KIND[name]; h = zlib.crc32(name.encode()) % 9999; a, b, f = cloud(sh, 7*s, h), cloud(sh, 3*s, h+1), cloud(sh, 1.0*s, h+2)
    ins = clip(ND.distance_transform_edt(al > .5)/(5*s)); yy = np.linspace(0, 1, sh[0])[:, None]
    def on(col, m): nonlocal c; m = clip(m)[..., None]; c = c*(1-m)+np.array(col, float)*m
    if name in ("injector", "rifle_side"): c = np.minimum(c*(1.5 if name == "injector" else 1.22)+12, 235)
    c = c*(1-.22*clip((a-.40)*2)-.16*f)[..., None]                                                                                        # uneven
    on((24, 22, 20), clip((b-.45)*1.6)*f*.55+clip((a*.6+.75*yy-.62)*1.6)*.42)                                                                   # soot and oil, more below
    st = dict(steel=(104, 58, 32), card=(78, 62, 44), wood=(48, 38, 28), stone=(74, 60, 44), cloth=(70, 54, 38))[K]
    on(st, clip((cloud(sh, 2.2*s, h+3)-.50)*3)*clip(f*1.7-.25)*dict(steel=.80, card=.45, wood=.45, stone=.34, cloth=.55)[K]*dict(injector=.3, rifle_side=.6).get(name, 1)); on(st, (1-ins)*clip((b-.30)*2)*(.3+.7*f)*.60*(.4 if name == "injector" else 1))      # rust or mud, first at the edges
    if K in ("steel", "card"): on((188, 190, 190), clip((f-.80)*9)*.5)                                                                 # chips to the metal
    top = clip(al-ND.shift(al, (2.2*s, 0), order=1)); on((206, 218, 228), top*clip((b-.42)*5)*.60)                                     # rime on what faces up
    _pc[k] = c, al; return _pc[k]
F.picture = picture; _place = F.place
def place(im, name, x, y, q, light, flip=False, faint=1.0): return _place(im, name, x, y, q, light, flip, max(faint, .82) if name == "injector" else faint)
F.place = place
_bz = F.bezel; F.bracket, F.well, F.glass, F.standin, F.bezel, T.bezel = bracket, well, no, no, bezel, bezel; U.dirt, U.vessel, U.slot = no, vessel, slot
if hasattr(U.M2, "bezel"): U.M2.bezel = bezel
_climb = U.climb; STAM = ["line", .62]
def climb(im, light, share):                                             # line = the decided one (1A).  hand = the same place in glass.  bar = glass standing on the item bar, slots 4 to 7
    kind, v = STAM; low = v <= SLOW
    if kind == "line":
        W_ = U.WHITE; U.WHITE = F.RD if low else W_; _climb(im, light, v); U.WHITE = W_
    if kind == "hand": whole(im, "stamina_hand", 1025, 623, light); liquid(im, "liquid_hand"+"_low"*low, 1035-4.8, 633, light, v, 138, True); whole(im, "glass_hand", 1035-7, 633, light)
    if kind == "bar": x, y = U.X5+3*U.ST, 975; whole(im, "stamina_bar", x, y, light); liquid(im, "liquid_bar"+"_low"*low, x+14, y+12-5.6, light, v, 266); whole(im, "glass_bar", x+14, y+4, light)
U.climb = climb
def climbing(kind, v, light="day"): STAM[:] = kind, v; return U.screen(light, "climb", .8, .7, n=32, spare=3, wait=None, inj=2)
def area():                                                              # share of the fight screen covered by hardware
    put = L.put; m = np.zeros((1080, 1920))
    def rec(im, x, y, c, a):
        a = clip(np.broadcast_to(np.asarray(a, float), np.asarray(c).shape[:2])); x, y = int(x), int(y); h, w = a.shape; x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x+w, 1920), min(y+h, 1080)
        if x1 > x0 and y1 > y0: k = np.s_[y0:y1, x0:x1]; m[k] = 1-(1-m[k])*(1-a[y0-y:y1-y, x0-x:x1-x])
        return put(im, x, y, c, a)
    mods = [q for q in list(sys.modules.values()) if getattr(q, "put", None) is put]; [setattr(q, "put", rec) for q in mods]; bk = L.back; L.back = lambda l: Image.new("RGB", (1920, 1080))
    try: U.screen("day")
    finally: L.back = bk; [setattr(q, "put", put) for q in mods]
    return round(100*float((m > .5).mean()), 2)
