# python sheet4.py  -> reports/art/art-hud-3/: full screens, two sheets, positions_gun_block.json with the measured numbers
import hud4 as D, json, os; from hud4 import U, C, F; from PIL import Image, ImageDraw
O = os.path.abspath(D.HERE+"/../../../../reports/art/art-hud-3")+"/"; os.makedirs(O, exist_ok=True); W, BG = 1080, (22, 25, 30); T_ = C.N.F
LIG = dict(day="White day", bliz="Blizzard", fire="Night by a fire", dark="Dark night"); NAME = dict(gun="gun in hand", wait="injector on countdown", reload="reloading", nogun="no gun in hand", nogun_wait="no gun, countdown")
now = {k: D.covered(None, k) for k in ("gun", "wait", "nogun")}; cov = {w: {k: D.covered(w, k) for k in ("gun", "wait", "nogun")} for w in "AB"}
sk = [(1540, 1080), (1540, 997), (1632, 997), (1632, 948), (1920, 948), (1920, 1080)]; sketch = (1632-1540)*(1080-997)+(1920-1632)*(1080-948)
print("today", now, "sketch", sketch, cov, flush=True)
con = {}
for w in "AB":
    for l in LIG:
        for s in ("gun", "low", "wait", "reload", "nogun_wait"):
            im = D.screen4(w, s, l)
            for key, m, x, y in U.READ:
                if key in ("rounds", "spare magazines", "injector count", "injector clock"): k = f"{w} {key}"+dict(low=" red", reload=" while reloading").get(s, "")*(key == "rounds")+" (no gun)"*s.startswith("nogun"); con[k] = min(con.get(k, 99), round(float(U.ratio(im, m, x, y)), 1))
print(con, flush=True)
for w in "AB": [D.screen4(w, s).save(O+f"{w}_{i}_{s}.png", optimize=True) for i, s in enumerate(("gun", "wait", "reload", "nogun"), 1)]; D.screen4(w, "wait", "dark").save(O+f"{w}_5_dark_night.png", optimize=True)
fit = lambda i, q=W: i.resize((q, round(i.height*q/i.width)), Image.LANCZOS); cb = (1560, 870, 1920, 1080)
def pair(a, b, la, lb, box=cb):
    k = 532/(box[2]-box[0]); h = round((box[3]-box[1])*k); im = Image.new("RGB", (W, h+36), BG); d = ImageDraw.Draw(im)
    for x, i, t in ((0, a, la), (548, b, lb)): im.paste(i.crop(box).resize((532, h), Image.LANCZOS), (x, 36)); d.text((x+6, 2), t, font=T_(24), fill=(226, 231, 237))
    return im
def sheet(name, title, rows):
    im = Image.new("RGB", (W, 20000), BG); d = ImageDraw.Draw(im); d.text((24, 20), title, font=T_(42), fill=(236, 240, 245)); d.text((24, 78), "Pictures on an old still, not the game. A try, not decided.", font=T_(24, False), fill=(160, 168, 176)); y = 122
    for t, i in rows:
        d.text((24, y+8), t, font=T_(29), fill=(240, 172, 96)); y += 52
        for l in (i.split("\n") if isinstance(i, str) else ()): assert d.textlength(l, font=T_(27, False)) < W-40, l; d.text((24, y+2), l, font=T_(27, False), fill=(226, 231, 237)); y += 42
        if not isinstance(i, str): im.paste(i, (0, y)); y += i.height
        y += 16
    im.crop((0, 0, W, y)).save(O+name+".png", optimize=True); print(name, y)
base = D.screen4(None, "wait"); o = base.copy(); dr = ImageDraw.Draw(o); G_, CY, MG = (70, 240, 90), (70, 235, 255), (255, 90, 200)
dr.line(sk+[sk[0]], fill=G_, width=3); dr.line([(1701, 1078), (1701, 1005), (1776, 1005), (1776, 930), (1918, 930), (1918, 1078), (1701, 1078)], fill=CY, width=3); dr.line([(1779, 1075), (1779, 933), (1915, 933), (1915, 1075), (1779, 1075)], fill=MG, width=3)
a, b = {s: D.screen4("A", s) for s in ("gun", "wait", "reload", "nogun")}, {s: D.screen4("B", s) for s in ("gun", "wait", "reload", "nogun")}
f = lambda v: f"{v:,}"; bar = Image.new("RGB", (W, 5*54), BG); d = ImageDraw.Draw(bar)
for i, (t, v, c) in enumerate((("Today", now["gun"], (170, 176, 182)), ("Today, on countdown", now["wait"], (170, 176, 182)), ("His sketch", sketch, G_), ("A", cov["A"]["wait"], CY), ("B", cov["B"]["wait"], MG))): d.text((24, i*54+8), t, font=T_(26, False), fill=(226, 231, 237)); q = int(v/sketch*560); d.rectangle([310, i*54+8, 310+q, i*54+42], fill=c); d.text((322+q, i*54+8), f(v), font=T_(26), fill=(236, 240, 245))
sheet("1_gun_block_two_ways", "The gun block, two ways", [("Cons first", CONS := "The gun part stands 75 px higher than today.\nThe gun picture is hardly bigger: 122 px wide. It was 118.\nPut the gun away, and the injector jumps to the corner.\nA: the countdown makes the injector picture smaller.\nB: the injector lies down there, but stands in the corner.\nB: the small screen is empty when the injector is ready."),
    ("Covered screen, in pixels", bar), ("Green = his sketch. Blue = A. Pink = B. Under them: today", o.crop((1500, 870, 1920, 1080)).resize((1080, 540), Image.LANCZOS)),
    ("A. Injector in the step, as he drew it", fit(a["gun"])), ("B. Injector in a strip on top", fit(b["gun"])),
    ("Gun in hand", pair(a["gun"], b["gun"], "A", "B")), ("Injector on countdown", pair(a["wait"], b["wait"], "A", "B")), ("Reloading: the old number goes grey, a bar fills", pair(a["reload"], b["reload"], "A", "B")), ("No gun in hand: only the injector is left", pair(a["nogun"], D.screen4("A", "nogun_wait"), "A and B, ready", "A and B, on countdown"))])
sheet("2_four_lights", "The gun block in four lights", [(f"{LIG[l]}: 9 rounds, then countdown", C_) for l in LIG for C_ in [Image.new("RGB", (W, 2*346+10), BG)] if not (C_.paste(pair(D.screen4("A", "low", l), D.screen4("B", "low", l), "A", "B"), (0, 0)) or C_.paste(pair(D.screen4("A", "wait", l), D.screen4("B", "wait", l), "A", "B"), (0, 356)))])
json.dump(dict(state="A TRY, not decided. Entries for reports/ui/ui-grid-1/positions.json once he picks A or B", units="px on 1920 x 1080: left, top, width, height", anchor="right bottom", replaces=["right_block", "gun_well", "rounds_glass", "injector", "injector_clock"], pieces=D.BOX, text={w: {k: dict(x=v[0], middle_y=v[1], side=v[2], px=v[3]) for k, v in t.items()} for w, t in D.TX.items()}, pictures=dict(folder="ArtSource/UI/Hud3D/v04_gun/png", margin=dict(gun_step=24, gun_strip=24, injector_corner=24, clock_insert=10)), covered_px=dict(today=now, sketch=sketch, **cov), lowest_contrast=con), open(O+"positions_gun_block.json", "w"), indent=1)
