"""Revving screen build sheet v01 (6 Dec): the approved v04 T1 frame with the taller wave, annotated with rects for Coder 1,
plus the textures exported to ArtSource/UI/RevScreen (never into GrandEngine/Assets).
Run: python rev_screen_build_v01.py"""
import math, os
from PIL import Image, ImageDraw, ImageFilter
import rev_screen_v02 as V
import rev_screen_v03 as S3
import rev_screen_v04 as R4
from rev_screen_v03 import PH, faint_grid, glow
from look_v04 import DST

W, H = V.W, V.H
TEX = os.path.join(V.ROOT, "ArtSource", "UI", "RevScreen")


def wave_tall(d, box):
    """the wave filling ~70 % of its scope height; a dot under each chuff, dot height = cylinder (1-3-4-2)."""
    x0, y0, x1, y1 = box
    dots_h = 22                                    # bottom strip kept for the firing dots
    mid = (y0 + y1 - dots_h) / 2
    amp = (y1 - y0 - dots_h) * 0.42
    pts = []
    for x in range(int(x0) + 6, int(x1) - 6, 2):
        t = (x - x0) / 30.0
        beat = math.exp(-((t % 4) - 0.3) ** 2 * 3)
        y = mid + amp * (0.18 + 0.82 * beat) * math.sin(t * 5.1) * (0.5 + 0.5 * math.sin(t * 0.37))
        pts.append((x, y))
    d.line(pts, fill=PH + (255,), width=2)
    k = 0
    for x in range(int(x0) + 6, int(x1) - 6):
        t = (x - x0) / 30.0
        if abs((t % 4) - 0.3) < 0.017:
            cyl = (1, 3, 4, 2)[k % 4]; k += 1
            yy = y1 - 6 - (cyl - 1) * 4
            d.ellipse([x - 3, yy - 3, x + 3, yy + 3], fill=PH + (255,))
    d.line([(x1 - 40, y0 + 4), (x1 - 40, y1 - 4)], fill=PH + (150,), width=1)


def frame():
    img = R4.lifted_plate()
    V.heat_gauge(img, heat=0.7)
    V.rev_gauge(img, rev=0.80, gear=3, lights=8)
    col = V.flame_col(0.7)
    V.glow_layer(img, lambda d: (V.flames_along(d, V.rim_points(W, H, 470, 182, 268, 40), 30 + 70 * 0.8, col, 1),
                                  V.flames_along(d, V.rim_points(0, H, 250, 272, 358, 22), 20 + 50 * 0.8, col, 2)), 8, clip=False)
    d = ImageDraw.Draw(img, "RGBA")
    S3.iron_frame(d, (R4.BX0, R4.BY0, R4.BX1, H - 6))
    for (a0, _, a1, _), (b0, _, b1, _) in zip(R4.SEC, R4.SEC[1:]):
        mx = (a1 + b0) / 2
        d.rectangle([a1 + 2, R4.BY0 - 2, b0 - 2, H - 4], fill=S3.IRON, outline=S3.IRON_HI)
        for y in (R4.BY0 + 12, H - 18):
            d.ellipse([mx - 3, y - 3, mx + 3, y + 3], fill=S3.IRON_HI, outline=S3.IRON_LO)
    def fn(dd):
        faint_grid(dd, R4.SEC[0], 24); wave_tall(dd, R4.SEC[0])
        R4.map_radar(dd, R4.SEC[1])
        faint_grid(dd, R4.SEC[2], 24); R4.rev_trace(dd, R4.SEC[2])
    glow(img, fn)
    return img


def pct(v, n):
    return f"{100 * v / n:.1f}%"


def annotate(img):
    a = img.convert("RGBA")
    d = ImageDraw.Draw(a, "RGBA")
    Y = (255, 230, 60)
    f = V.F(20)
    def box(r, lab, ty):
        x0, y0, x1, y1 = r
        d.rectangle(r, outline=Y + (255,), width=2)
        d.text((x0 + 4, ty), lab, font=f, fill=Y, stroke_width=3, stroke_fill=(0, 0, 0))
    bx = (R4.BX0 - 10, R4.BY0 - 10, R4.BX1 + 10, H)
    box(bx, f"BAND outer {bx[0]},{bx[1]} - {bx[2]},{bx[3]}  ({pct(bx[0], W)} x {pct(bx[1], H)} to {pct(bx[2], W)} x 100%)", bx[1] - 52)
    for i, (s, n) in enumerate(zip(R4.SEC, ("S1 wave + firing dots", "S2 map radar", "S3 rev trace"))):
        r = tuple(int(round(v)) for v in s)
        d.rectangle(r, outline=Y + (200,), width=1)
        d.text((r[0] + 4, r[1] - 28), f"{n}  {r[0]},{r[1]}-{r[2]},{r[3]}", font=f, fill=Y, stroke_width=3, stroke_fill=(0, 0, 0))
    d.arc([W - 470, H - 470, W + 470, H + 470], 180, 270, fill=Y + (255,), width=2)
    d.text((1500, 380),"REV gauge: centre (2048,960) = bottom-right corner\nface R 470 (23.0% W / 49.0% H); lights at R 496\nhub R 120, gear digit", font=f, fill=Y, stroke_width=3, stroke_fill=(0, 0, 0))
    d.arc([-250, H - 250, 250, H + 250], 270, 360, fill=Y + (255,), width=2)
    d.text((10, 640), "HEAT gauge: centre (0,960)\nface R 250 (12.2% W / 26.0% H)", font=f, fill=Y, stroke_width=3, stroke_fill=(0, 0, 0))
    d.text((1180, 20), "CAMERA: REV view pitched down ~8 deg\n(picture moved up 140 px = 14.6% of H, vFOV 60 assumed)", font=f, fill=Y, stroke_width=3, stroke_fill=(0, 0, 0))
    return a


def export_textures():
    os.makedirs(TEX, exist_ok=True)
    # 1. band bezel, 9-slice: 64x64, borders 18 px (iron rim 10 + glass edge). Glass centre is tinted in code.
    im = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    S3.iron_frame(ImageDraw.Draw(im, "RGBA"), (10, 10, 54, 54), r=6)
    im.save(os.path.join(TEX, "rs_bezel_9slice_b18.png"))
    # 2. divider (iron post between scopes) 20x128, stretch vertically; rivets as separate sprite
    im = Image.new("RGBA", (20, 128), S3.IRON + (255,))
    ImageDraw.Draw(im).rectangle([0, 0, 19, 127], outline=S3.IRON_HI)
    im.save(os.path.join(TEX, "rs_divider_20x128.png"))
    # 3. rivet 16x16
    im = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    ImageDraw.Draw(im).ellipse([3, 3, 12, 12], fill=S3.IRON_HI, outline=S3.IRON_LO, width=2)
    im.save(os.path.join(TEX, "rs_rivet_16.png"))
    # 4. soft glow dot 64x64, white (tint in code: PH for scopes, green/amber/red for shift lights)
    im = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    ImageDraw.Draw(im).ellipse([16, 16, 48, 48], fill=(255, 255, 255, 255))
    im = im.filter(ImageFilter.GaussianBlur(8))
    im.save(os.path.join(TEX, "rs_glow_dot_64.png"))
    # 5. flame tongue 32x96, white -> transparent, tinted by heat colour in code; base at the bottom
    im = Image.new("RGBA", (32, 96), (0, 0, 0, 0))
    ImageDraw.Draw(im).polygon([(4, 95), (16, 2), (28, 95)], fill=(255, 255, 255, 230))
    im = im.filter(ImageFilter.GaussianBlur(2))
    im.save(os.path.join(TEX, "rs_flame_tongue_32x96.png"))
    # 6. rev gauge face 512x512 (quarter: pivot bottom-right), ticks + 0-8 numbers, NO window/red/needle (code)
    big = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    V.rev_gauge(big, rev=-1, gear="", shift=(1, 1), red=1, lights=0)
    face = big.crop((W - 512, H - 512, W, H))
    m = Image.new("L", face.size, 255)
    ImageDraw.Draw(m).ellipse([512 - 125, 512 - 125, 512 + 125, 512 + 125], fill=0)   # hub drawn in code with the gear digit
    face.putalpha(Image.composite(face.getchannel("A"), Image.new("L", face.size, 0), m))
    face.save(os.path.join(TEX, "rs_rev_face_512.png"))
    # 7. heat gauge face 256x256 (pivot bottom-left), colour arc + ticks + flame mark, no needle
    big = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    V.heat_gauge(big, heat=-5)
    big.crop((0, H - 256, 256, H)).save(os.path.join(TEX, "rs_heat_face_256.png"))
    # 8. needle 16x256, white, pivot at the bottom centre
    im = Image.new("RGBA", (16, 256), (0, 0, 0, 0))
    ImageDraw.Draw(im).rectangle([4, 0, 11, 255], fill=(255, 236, 200, 255))
    im.save(os.path.join(TEX, "rs_needle_16x256.png"))


if __name__ == "__main__":
    img = frame()
    img.convert("RGB").save(os.path.join(DST, "UI - Revving screen build v01 - frame.png"))
    annotate(img).convert("RGB").save(os.path.join(DST, "UI - Revving screen build sheet v01.png"))
    export_textures()
    print([tuple(round(v) for v in s) for s in R4.SEC], R4.BY0)
