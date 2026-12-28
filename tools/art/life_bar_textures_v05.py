# LIFE-BAR v05 texture export for the Coder (approved look, 2026-12-14). Same drawing rules and numbers as bar() in
# tools/art/life_bar_board_v05.py, split into separate transparent PNGs. Sizes are px at 1080p; each file is also written @2x.
# Run: python -I -X utf8 tools/art/life_bar_textures_v05.py
import os, random
from PIL import Image, ImageDraw
OUT = "ArtSource/Board/Cold/life_bar_v05/textures"; os.makedirs(OUT, exist_ok=True)
ICE = (222, 232, 242); SS = 4


def make(name, w, h, draw, seed):
    for k, suf in ((1, ""), (2, "@2x")):
        S = SS * k; im = Image.new("RGBA", (w * S, h * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        sx = lambda v: int(round(v * S))
        draw(d, sx, S, random.Random(seed))
        im.resize((w * k, h * k), Image.LANCZOS).save(f"{OUT}/{name}{suf}.png")


def housing(d, sx, S, rnd):            # 358 x 24, rivets 4.5 px in from each end; slot area is covered by the back wall
    W, H = 358, 24
    d.rounded_rectangle([0, 0, sx(W) - 1, sx(H) - 1], radius=sx(5), fill=(100, 104, 110, 240))
    d.line([sx(4), sx(0.6), sx(W - 4), sx(0.6)], fill=(152, 158, 166, 230), width=S)
    d.line([sx(4), sx(H - 0.6), sx(W - 4), sx(H - 0.6)], fill=(52, 54, 58, 230), width=S)
    for _ in range(70):
        cx = rnd.uniform(3, W - 3); cy = rnd.choice((rnd.uniform(1, 5), rnd.uniform(19, 23)))
        d.line([sx(cx), sx(cy), sx(cx + rnd.uniform(2, 6)), sx(cy)], fill=(82, 86, 92, 160), width=max(1, S // 2))
    for rx in (4.5, W - 4.5):
        d.ellipse([sx(rx - 2), sx(10), sx(rx + 2), sx(14)], fill=(132, 138, 144, 255), outline=(48, 50, 54, 255), width=max(1, S // 2))


def backwall(d, sx, S, rnd):           # 340 x 12, notches at 25/50/75 %
    d.rectangle([0, 0, sx(340) - 1, sx(12) - 1], fill=(66, 70, 76, 255))
    for _ in range(40):
        cy = rnd.uniform(2, 11); cx = rnd.uniform(0, 332)
        d.line([sx(cx), sx(cy), sx(cx + rnd.uniform(6, 20)), sx(cy)], fill=(78, 82, 88, 200), width=max(1, S // 2))
    for q in (0.25, 0.5, 0.75): d.line([sx(340 * q), sx(9), sx(340 * q), sx(12)], fill=(44, 46, 50, 255), width=S)


def shadow(d, sx, S, rnd):             # 340 x 12, 2 px line along the top, goes over the red
    d.line([0, sx(0.8), sx(340), sx(0.8)], fill=(20, 20, 22, 190), width=S * 2)


def frost_tile(d, sx, S, rnd):         # 68 x 12, tiles in x; full alpha, the shader multiplies (red a122, back a163)
    W, H = 68, 12
    for _ in range(6):
        px, py = rnd.uniform(0, W), rnd.uniform(1, H - 1); ang = rnd.uniform(-0.6, 0.6); ln = rnd.uniform(3, 7)
        for off in (-W, 0, W):         # wrap so the tile seams vanish
            p0, q0 = px + off, px + off + ln; qy = py + ln * ang * 0.5
            d.line([sx(p0), sx(py), sx(q0), sx(qy)], fill=(*ICE, 255), width=max(1, S // 3))
            for k in range(1, 4):
                bx, by = p0 + (q0 - p0) * k / 4, py + (qy - py) * k / 4; bl = ln * 0.35
                d.line([sx(bx), sx(by), sx(bx + bl * 0.7), sx(by - bl * 0.7)], fill=(*ICE, 204), width=max(1, S // 3))
                d.line([sx(bx), sx(by), sx(bx + bl * 0.7), sx(by + bl * 0.7)], fill=(*ICE, 204), width=max(1, S // 3))
    for _ in range(46):
        cx, cy = rnd.uniform(0, W), rnd.uniform(0, H); r = rnd.uniform(0.2, 0.6)
        for off in (-W, 0, W): d.ellipse([sx(cx + off - r), sx(cy - r), sx(cx + off + r), sx(cy + r)], fill=(*ICE, 230))


def strip(top):                        # 358 x 16: rows 0-7 spikes (outward), 8-13 rim crust (outer edge at row 8), 14-15 spare
    def f(d, sx, S, rnd):
        W, edge, inner = 358, 8.0, 13.0  # top strip: outer edge at y 8, rim runs 5 px inward to y 13
        for _ in range(int(0.5 * 3.6 * W)):
            cx = rnd.uniform(1, W - 0.5); cy = edge + (inner - edge) * rnd.random() ** 2.4; r = rnd.uniform(0.45, 1.2)
            d.ellipse([sx(cx - r * 1.4), sx(cy - r), sx(cx + r * 1.4), sx(cy + r)], fill=(*ICE, 225))
        d.line([sx(2), sx(edge), sx(W - 0.5), sx(edge)], fill=(*ICE, 195), width=S)
        for _ in range(int(46 * W / 340) + 2):
            cx = rnd.uniform(2, W - 1); h = rnd.uniform(2.5, 8); w = rnd.uniform(0.8, 2.0); lean = rnd.uniform(-1.8, 1.8)
            d.polygon([(sx(cx - w), sx(edge + 0.8)), (sx(cx + w), sx(edge + 0.8)), (sx(cx + lean), sx(edge - h))], fill=(*ICE, 228))
        for _ in range(int(40 * W / 340) + 2):
            cx = rnd.uniform(2, W - 1); cy = edge + rnd.uniform(0.3, 1.6); r = rnd.uniform(0.5, 1.1)
            d.ellipse([sx(cx - r), sx(cy - r), sx(cx + r), sx(cy + r)], fill=(*ICE, 200))
    return f


def needles(d, sx, S, rnd):            # 12 x 6, top-rim front cluster: pivot = left edge, row 5 = housing outer edge; flip Y for the bottom
    for _ in range(4):
        cy = 5 - rnd.uniform(0, 3); ln = rnd.uniform(4, 9)
        d.polygon([(sx(1), sx(cy - 1.1)), (sx(1), sx(cy + 1.1)), (sx(1 + ln), sx(cy + rnd.uniform(-1.5, 1.5)))], fill=(*ICE, 240))


def slot_front(d, sx, S, rnd):         # 8 x 12, ragged frost front inside the slot (back frost), pivot = left edge
    for _ in range(6):
        cy = rnd.uniform(0, 12); ln = rnd.uniform(2, 6)
        d.polygon([(0, sx(cy - 1.1)), (0, sx(cy + 1.1)), (sx(ln), sx(cy + rnd.uniform(-1.5, 1.5)))], fill=(*ICE, 178))


def ice_cap(d, sx, S, rnd):            # 20 x 30: cap box x 0-11 (housing end at x 9), y 0-30 (housing y 3-27), needles out to the right
    d.rounded_rectangle([0, 0, sx(11), sx(30) - 1], radius=sx(3), fill=(*ICE, 248))
    for _ in range(7):
        cy = rnd.uniform(3, 27); ln = rnd.uniform(3, 8)
        d.polygon([(sx(11), sx(cy - 1.3)), (sx(11), sx(cy + 1.3)), (sx(min(19.8, 11 + ln)), sx(cy + rnd.uniform(-2, 2)))], fill=(*ICE, 225))


def drips(d, sx, S, rnd):              # 16 x 10, under the bottom rim; right edge = frost front, row 0 = housing bottom + 1
    for _ in range(6):
        cx = rnd.uniform(0.5, 15.5); d.line([sx(cx), 0, sx(cx), sx(rnd.uniform(3, 8))], fill=(*ICE, 170), width=S)


make("lb_housing", 358, 24, housing, 11)
make("lb_backwall", 340, 12, backwall, 12)
make("lb_inner_shadow", 340, 12, shadow, 13)
make("lb_frost_tile", 68, 12, frost_tile, 14)
make("lb_rim_top", 358, 16, strip(True), 15)
make("lb_rim_bottom_src", 358, 16, strip(False), 16)
# bottom strip = its own random pattern, flipped so spikes point down (rows 0-1 spare, crust rows 2-7, edge at row 8, spikes 8-15)
for suf in ("", "@2x"):
    p = f"{OUT}/lb_rim_bottom_src{suf}.png"; Image.open(p).transpose(Image.FLIP_TOP_BOTTOM).save(f"{OUT}/lb_rim_bottom{suf}.png"); os.remove(p)
make("lb_front_needles", 12, 6, needles, 17)
make("lb_slot_front", 8, 12, slot_front, 18)
make("lb_ice_cap", 20, 30, ice_cap, 19)
make("lb_drips", 16, 10, drips, 20)
print("ok", sorted(os.listdir(OUT)))
