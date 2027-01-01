"""SHEPHERD-11, Crane v03: paint the armour atlas. Kit-style panels and markings, then aged.
Hand-made by this script: flat paint, panel lines, vents, hazard bands, invented marks; then fading, chips to bare metal, rust runs, dents, frost.
No photo and no AI in the atlas. Bars, ticks, chevrons, arrows, one sigil of our own (the Crane: a staff with a hanging lamp), and a few invented stencil words and numbers (font: Bahnschrift, shipped with Windows).
Run: python tex11.py <textures_dir>        writes T_Crane_Armour.png (scheme A), T_Crane_Armour_B.png (scheme B), T_Crane_Yellow.png, _armour_preview.jpg"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
import armour3 as A
OUT = sys.argv[1]; os.makedirs(OUT, exist_ok=True)
K = 4                                                    # drawn four times too big, then shrunk: soft pixel edges
PAL_A = dict(base=(114, 122, 84), acc=(44, 50, 58), bone=(172, 164, 140), alt=(112, 124, 132), mark=(208, 202, 184), haz=(204, 152, 32), blk=(24, 24, 26), red=(176, 52, 28))      # A: faded olive, dark slate, bone
PAL_B = dict(base=(156, 152, 138), acc=(58, 70, 86), bone=(108, 112, 92), alt=(140, 112, 86), mark=(34, 36, 40), haz=(204, 152, 32), blk=(24, 24, 26), red=(176, 52, 28))      # B: bone white, slate, olive
METAL, BRIGHT, RUST, FROST = (50, 50, 54), (128, 128, 132), (98, 52, 28), (214, 222, 232)
def noise(rng, shape, cell, blur=0.0):
    h, w = shape; a = rng.random((max(2, h // cell + 2), max(2, w // cell + 2))).astype(np.float32)
    im = Image.fromarray((a * 255).astype(np.uint8), 'L').resize((w, h), Image.BICUBIC)
    if blur: im = im.filter(ImageFilter.GaussianBlur(blur))
    a = np.asarray(im).astype(np.float32) / 255; return (a - a.min()) / (a.max() - a.min() + 1e-6)
def blur(a, r): return np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8), 'L').filter(ImageFilter.GaussianBlur(r))).astype(np.float32) / 255
def rot(p, c, deg): a = math.radians(deg); x, y = p[0] - c[0], p[1] - c[1]; return (c[0] + x * math.cos(a) - y * math.sin(a), c[1] + x * math.sin(a) + y * math.cos(a))

def paint(name, pal, seed):
    p = A.P[name]; w, h = p['size']; W, H = w * K, h * K; SK = A.S * K; rng = np.random.default_rng(seed)
    T = lambda q: ((q[0] - p['box'][0]) * SK, (p['box'][3] - q[1]) * SK); TP = lambda poly: [T(q) for q in poly]
    img = Image.new('RGB', (W, H), pal['base']); d = ImageDraw.Draw(img)
    line = Image.new('L', (W, H), 0); dl = ImageDraw.Draw(line)          # panel lines and recesses: dirt and chips gather here
    hole = Image.new('L', (W, H), 0); dh = ImageDraw.Draw(hole)          # vents and nozzles: black, frost inside
    for poly, c in p['blocks']: d.polygon(TP(poly), fill=pal[c]); dl.line(TP(poly) + [T(poly[0])], fill=150, width=K)
    for poly, rz, c in p['panels']: d.polygon(TP(poly), fill=pal[c]); dl.line(TP(poly) + [T(poly[0])], fill=255, width=K + 2)
    for h0, v0, h1, v1, n in p['vents']:
        d.rectangle((*T((h0 - 0.012, v1 + 0.012)), *T((h1 + 0.012, v0 - 0.012))), fill=tuple(int(c * 0.72) for c in pal['base'])); dl.rectangle((*T((h0 - 0.012, v1 + 0.012)), *T((h1 + 0.012, v0 - 0.012))), outline=255, width=K)
        wide = (h1 - h0) > (v1 - v0)
        for i in range(n):
            f0, f1 = (i + 0.22) / n, (i + 0.78) / n
            r_ = (h0 + (h1 - h0) * f0, v0, h0 + (h1 - h0) * f1, v1) if wide else (h0, v0 + (v1 - v0) * f0, h1, v0 + (v1 - v0) * f1)
            dh.rectangle((*T((r_[0], r_[3])), *T((r_[2], r_[1]))), fill=255)
    for bh, bv, br in p['bosses']:
        c = T((bh, bv)); r = br * SK; d.ellipse((c[0] - r, c[1] - r, c[0] + r, c[1] + r), fill=METAL); dl.ellipse((c[0] - r * 1.5, c[1] - r * 1.5, c[0] + r * 1.5, c[1] + r * 1.5), outline=200, width=K)
    for bh, bv, br in p['nozz']:
        c = T((bh, bv)); r = br * SK; d.ellipse((c[0] - r, c[1] - r, c[0] + r, c[1] + r), fill=pal['acc']); dh.ellipse((c[0] - r * 0.62, c[1] - r * 0.62, c[0] + r * 0.62, c[1] + r * 0.62), fill=255)
        dl.ellipse((c[0] - r * 1.25, c[1] - r * 1.25, c[0] + r * 1.25, c[1] + r * 1.25), outline=255, width=K)
    # ---- the markings, on their own layer so they can be scraped half off
    dec = Image.new('RGBA', (W, H), (0, 0, 0, 0)); dd = ImageDraw.Draw(dec)
    for dc in p['decals']:
        kind = dc[0]
        if kind == 'tri':                                  # the core warning: a red triangle frame with a dot
            _, ch, cv_, s, c = dc; pts = [(ch, cv_ + s * 0.62), (ch + s * 0.58, cv_ - s * 0.40), (ch - s * 0.58, cv_ - s * 0.40)]
            dd.polygon(TP(pts), fill=(*pal[c], 255)); dd.polygon(TP([(ch + (a - ch) * 0.52, cv_ - s * 0.06 + (b - cv_ + s * 0.06) * 0.52) for a, b in pts]), fill=(*pal['mark'], 255))
            cc = T((ch, cv_ - s * 0.06)); r = s * 0.08 * SK; dd.ellipse((cc[0] - r, cc[1] - r, cc[0] + r, cc[1] + r), fill=(*pal[c], 255))
        elif kind == 'bars':                               # a unit mark: a row of bars of different heights, and a dot. The code picks the pattern.
            _, ch, cv_, s, c, code = dc; rr = np.random.default_rng(code * 31 + 5); x = ch - s * 1.6
            for i in range(5):
                bh_ = s * (0.5 + 0.5 * int(rr.integers(1, 4)) / 3.0); bw = s * (0.16 if rr.random() < 0.6 else 0.34)
                dd.rectangle((*T((x, cv_ - s / 2 + bh_)), *T((x + bw, cv_ - s / 2))), fill=(*pal[c], 255)); x += bw + s * 0.16
            cc = T((x + s * 0.12, cv_ - s * 0.32)); r = s * 0.13 * SK; dd.ellipse((cc[0] - r, cc[1] - r, cc[0] + r, cc[1] + r), fill=(*pal[c], 255))
        elif kind == 'chev':                               # chevrons in a row, pointing along 'deg' (0 = towards +h, 90 = up)
            _, ch, cv_, cw, chh, n, c, deg = dc
            for i in range(n):
                o = (i - (n - 1) / 2) * chh * 0.9; t = chh * 0.34
                pts = [(ch + o - chh / 2, cv_ + cw / 2), (ch + o - chh / 2 + t, cv_ + cw / 2), (ch + o + chh / 2, cv_), (ch + o - chh / 2 + t, cv_ - cw / 2), (ch + o - chh / 2, cv_ - cw / 2), (ch + o + chh / 2 - t, cv_)]
                dd.polygon(TP([rot(q, (ch, cv_), deg) for q in pts]), fill=(*pal[c], 255))
        elif kind == 'arrow':                              # a small solid arrow head: "the latch is here"
            _, ch, cv_, s, deg, c = dc; dd.polygon(TP([rot(q, (ch, cv_), deg) for q in ((ch + s, cv_), (ch - s * 0.7, cv_ + s * 0.8), (ch - s * 0.7, cv_ - s * 0.8))]), fill=(*pal[c], 255))
        elif kind == 'ticks':                              # an alignment scale: every fourth tick long
            _, a, b, n, ln, c = dc; dx, dy = b[0] - a[0], b[1] - a[1]; L = math.hypot(dx, dy); nx, ny = -dy / L, dx / L
            for i in range(n):
                q = (a[0] + dx * i / (n - 1), a[1] + dy * i / (n - 1)); l_ = ln * (1.0 if i % 4 == 0 else 0.55); dd.line((*T(q), *T((q[0] + nx * l_, q[1] + ny * l_))), fill=(*pal[c], 255), width=K)
        elif kind == 'ticks_ring':
            _, ch, cv_, r0, r1, n, c = dc
            for i in range(n):
                a_ = i * 2 * math.pi / n; r1_ = r1 if i % 4 == 0 else r0 + (r1 - r0) * 0.5
                dd.line((*T((ch + r0 * math.cos(a_), cv_ + r0 * math.sin(a_))), *T((ch + r1_ * math.cos(a_), cv_ + r1_ * math.sin(a_)))), fill=(*pal[c], 255), width=K)
        elif kind == 'sigil':                              # our own mark of the machine faith: the Crane itself. A staff on a foot, a jib, and the lamp hanging from it.
            _, ch, cv_, s, c = dc; wd = max(K, int(s * 0.17 * SK)); f = (*pal[c], 255)
            dd.line((*T((ch - s * 0.25, cv_ - s)), *T((ch - s * 0.25, cv_ + s))), fill=f, width=wd); dd.line((*T((ch - s * 0.62, cv_ - s)), *T((ch + s * 0.12, cv_ - s))), fill=f, width=wd)
            dd.line((*T((ch - s * 0.25, cv_ + s)), *T((ch + s * 0.55, cv_ + s * 0.50))), fill=f, width=wd); dd.line((*T((ch - s * 0.25, cv_ + s * 0.30)), *T((ch + s * 0.10, cv_ + s * 0.74))), fill=f, width=max(K // 2, wd // 2))
            cc = T((ch + s * 0.55, cv_ - s * 0.05)); r = s * 0.24 * SK; dd.ellipse((cc[0] - r, cc[1] - r, cc[0] + r, cc[1] + r), outline=f, width=max(K, wd * 3 // 4)); dd.line((*T((ch + s * 0.55, cv_ + s * 0.50)), *T((ch + s * 0.55, cv_ + s * 0.19))), fill=f, width=max(K // 2, wd // 2))
        elif kind == 'text':                               # a stencil: capitals and numbers, each glyph cut by a stencil bridge
            _, ch, cv_, s, txt, c, deg = dc
            if not txt: continue
            fs = int(s * SK / 0.70); fnt = ImageFont.truetype('C:/Windows/Fonts/bahnschrift.ttf', fs)
            try: fnt.set_variation_by_name('Bold Condensed')
            except Exception: pass
            tw = int(dd.textlength(txt, font=fnt)) + 8; ti = Image.new('L', (tw, int(fs * 1.3)), 0); dt = ImageDraw.Draw(ti); x = 4
            for g in txt:
                gw = dt.textlength(g, font=fnt); dt.text((x, 0), g, font=fnt, fill=255)
                if g not in ' -1I': dt.rectangle((x + gw * 0.46, 0, x + gw * 0.46 + max(2, fs * 0.05), fs * 1.3), fill=0)
                x += gw
            bb = ti.getbbox(); ti = ti.crop(bb).rotate(deg, expand=True); cc = T((ch, cv_)); dec.paste(Image.new('RGBA', ti.size, (*pal[c], 255)), (int(cc[0] - ti.size[0] / 2), int(cc[1] - ti.size[1] / 2)), ti)
        elif kind == 'band': dd.polygon(TP(dc[1]), fill=(*pal[dc[2]], 255))
        elif kind == 'haz':                                # black and yellow slanted bars, cut to a shape: "a drive is behind this"
            m = Image.new('L', (W, H), 0); ImageDraw.Draw(m).polygon(TP(dc[1]), fill=255); st = Image.new('RGBA', (W, H), (*pal['haz'], 255)); ds = ImageDraw.Draw(st); step = int(0.11 * SK)
            for x in range(-H, W + H, step * 2): ds.polygon([(x, 0), (x + step, 0), (x + step + H, H), (x + H, H)], fill=(*pal['blk'], 255))
            dec.paste(st, (0, 0), m)
        elif kind == 'ring':                               # the same warning as a ring of blocks round a drive
            _, ch, cv_, r0, r1, n = dc
            for i in range(n):
                a0, a1 = i * 2 * math.pi / n, (i + 1) * 2 * math.pi / n; c = pal['haz'] if i % 2 else pal['blk']; sk = 0.35 * 2 * math.pi / n
                dd.polygon(TP([(ch + r0 * math.cos(a0), cv_ + r0 * math.sin(a0)), (ch + r0 * math.cos(a1), cv_ + r0 * math.sin(a1)), (ch + r1 * math.cos(a1 + sk), cv_ + r1 * math.sin(a1 + sk)), (ch + r1 * math.cos(a0 + sk), cv_ + r1 * math.sin(a0 + sk))]), fill=(*c, 255))
    scr = np.clip((noise(rng, (H, W), 9, 2) * 0.55 + noise(rng, (H, W), 40, 6) * 0.65 - 0.50) * 5.0, 0, 1)          # where a mark still holds
    da = np.asarray(dec).astype(np.float32) / 255; al = da[..., 3:4] * (0.28 + 0.72 * scr[..., None]) * 0.94
    a = np.asarray(img).astype(np.float32) / 255; a = a * (1 - al) + da[..., :3] * al
    # ---- age
    out = Image.new('L', (W, H), 0); ImageDraw.Draw(out).polygon(TP(p['outline']), fill=255); inside = np.asarray(out).astype(np.float32) / 255
    edge = np.clip(1.0 - (blur(inside, 2.2 * K) - 0.5) * 2.0, 0, 1) * inside                                      # 1 at the rim of the plate
    ln = np.asarray(line).astype(np.float32) / 255; lnb = blur(ln, 1.6 * K); hl = np.asarray(hole).astype(np.float32) / 255
    n1, n2, n3 = noise(rng, (H, W), 70 * K // 4, 8), noise(rng, (H, W), 14, 3), noise(rng, (H, W), 5, 1.2)
    grey = a.mean(axis=2, keepdims=True); a = (a * 0.80 + grey * 0.20) * (0.84 + 0.30 * n1[..., None])                 # sun-faded, blotchy
    a *= (1 - 0.55 * np.clip(lnb * 1.6, 0, 1))[..., None]                                                          # dirt in every line
    sh = np.roll(ln, (K, K), (0, 1)); a += (np.clip(sh - ln, 0, 1) * 0.10)[..., None]                                 # a thin light lip beside each line
    a = a * (1 - hl[..., None]) + np.array((10, 10, 12), np.float32) / 255 * hl[..., None]
    chip = np.clip((edge * 1.25 + lnb * 0.55 + n2 * 0.55 + n3 * 0.45 + n1 * 0.25 - 1.10) * 7.0, 0, 1)                   # paint gone: the rim first, then along the lines
    for i in range(int(3 + w * h / 4000)):                                                                          # long scratches
        x0, y0 = rng.random() * W, rng.random() * H; an = rng.normal(0.9, 0.5); L = rng.uniform(0.08, 0.30) * SK; sm_ = Image.new('L', (W, H), 0)
        ImageDraw.Draw(sm_).line((x0, y0, x0 + L * math.cos(an), y0 + L * math.sin(an)), fill=255, width=max(2, K // 2)); chip = np.maximum(chip, np.asarray(sm_).astype(np.float32) / 255 * 0.9)
    bare = np.array(METAL, np.float32) / 255 * (0.75 + 0.6 * n3[..., None]) + (n3[..., None] > 0.82) * (np.array(BRIGHT, np.float32) / 255 - 0.2)
    run = chip * (n2 > 0.45); col = noise(rng, (4, W), 3)[0:1, :] > 0.50                                           # rust runs DOWN from the chips
    acc = np.zeros_like(run); cur = np.zeros(W, np.float32)
    for y in range(H): cur = np.maximum(cur * (1 - 1.0 / (0.16 * SK)), run[y] * col[0]); acc[y] = cur
    acc = blur(acc, 0.8 * K) * (0.5 + 0.5 * n2)
    rustc = np.array(RUST, np.float32) / 255 * (0.7 + 0.6 * n3[..., None])
    a = a * (1 - 0.62 * acc[..., None]) + rustc * 0.62 * acc[..., None]
    halo = np.clip(blur(chip, 1.2 * K) * 1.6 - chip, 0, 1) * 0.55; a = a * (1 - halo[..., None]) + rustc * halo[..., None]
    a = a * (1 - chip[..., None]) + bare * chip[..., None]
    for i in range(2 if w * h > 15000 else 1):                                                                      # dents: dark on one side, light on the other
        cx, cy, r = rng.uniform(0.25, 0.75) * W, rng.uniform(0.25, 0.75) * H, rng.uniform(0.04, 0.08) * SK; yy, xx = np.mgrid[0:H, 0:W]; g = np.exp(-(((xx - cx) ** 2 + (yy - cy) ** 2) / (r * r)))
        a *= (1 - 0.30 * g * np.clip((cy - yy) / r + 0.5, 0, 1))[..., None]; a += (0.10 * g * np.clip((yy - cy) / r, 0, 1))[..., None]
    top = np.linspace(1, 0, H, dtype=np.float32)[:, None] ** 1.6                                                    # frost: in the holes, on the ledges over each line, and thick near the top
    ledge = np.clip(np.roll(lnb, -K * 2, 0) - lnb * 0.6, 0, 1)
    fr = np.clip(hl * (n2 > 0.62) * 0.7 + ledge * 1.4 * (n2 > 0.40) + (n2 * 0.8 + n3 * 0.35 - 0.80) * 3.0 * (0.12 + 1.3 * top), 0, 1) * 0.85
    a = a * (1 - fr[..., None]) + np.array(FROST, np.float32) / 255 * (0.82 + 0.18 * n3[..., None]) * fr[..., None]
    a = a * inside[..., None] + (bare * 0.8 * (1 - halo[..., None] * 0) + rustc * 0.25) * (1 - inside[..., None])                 # past the rim: bare rusty metal (the plate's edge faces land here)
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize((w, h), Image.LANCZOS)

def atlas(pal, fn):
    im = Image.new('RGB', (A.ATLAS, A.ATLAS), tuple(int(c * 0.8) for c in METAL))
    for i, k in enumerate(sorted(k for k in A.P if k != 'Plate_8_HipGuardRight')): im.paste(paint(k, pal, 11 + i), A.P[k]['at'])
    im.save(os.path.join(OUT, fn)); return im
a1 = atlas(PAL_A, 'T_Crane_Armour.png'); a2 = atlas(PAL_B, 'T_Crane_Armour_B.png')
# the drives' own paint: hazard yellow, chipped. A 128 px tile every 2 m, like the body textures.
rng = np.random.default_rng(3); n1, n2, n3 = noise(rng, (512, 512), 90, 10), noise(rng, (512, 512), 14, 3), noise(rng, (512, 512), 5, 1.2)
y_ = np.array(PAL_A['haz'], np.float32)[None, None] / 255 * (0.80 + 0.30 * n1[..., None]); chip = np.clip((n2 * 0.8 + n3 * 0.6 + n1 * 0.3 - 1.02) * 7, 0, 1)[..., None]
y_ = y_ * (1 - chip) + (np.array(METAL, np.float32) / 255 * (0.7 + 0.6 * n3[..., None])) * chip; soot = np.clip((n1 - 0.55) * 2, 0, 1)[..., None] * 0.45; y_ = y_ * (1 - soot)
Image.fromarray((np.clip(y_, 0, 1) * 255).astype(np.uint8)).resize((128, 128), Image.LANCZOS).save(os.path.join(OUT, 'T_Crane_Yellow.png'))
pv = Image.new('RGB', (1024 * 2 + 12, 1024), (20, 20, 20)); pv.paste(a1.resize((1024, 1024), Image.NEAREST), (0, 0)); pv.paste(a2.resize((1024, 1024), Image.NEAREST), (1036, 0)); pv.save(os.path.join(OUT, '_armour_preview.jpg'), quality=90)
print('armour atlas done')
