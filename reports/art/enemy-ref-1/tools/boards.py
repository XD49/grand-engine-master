# ENEMY-REF-1: builds the phone boards (1920 wide) from refs/ + boards_data.py + silhouettes.py
import os, sys, textwrap
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import silhouettes as S
from boards_data import BOARDS, NEEDS

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
REPO = os.path.abspath(os.path.join(ROOT, '..', '..', '..'))
W = 1920
DARK = (24, 26, 30); PANEL = (38, 41, 47); TXT = (236, 236, 232); DIM = (160, 165, 172); ACC = (255, 150, 50)
GOOD = (70, 170, 95); RISK = (225, 165, 40); BAD = (205, 70, 60)


def F(size, bold=False):
    return ImageFont.truetype('arialbd.ttf' if bold else 'arial.ttf', size)


def wrap(d, text, font, maxw):
    lines = []
    for para in text.split('\n'):
        cur = ''
        for w in para.split(' '):
            t = (cur + ' ' + w).strip()
            if d.textlength(t, font=font) <= maxw:
                cur = t
            else:
                lines.append(cur); cur = w
        lines.append(cur)
    return lines


class Page:
    def __init__(s):
        s.im = Image.new('RGB', (W, 14000), DARK); s.d = ImageDraw.Draw(s.im); s.y = 0

    def text(s, text, size, col=TXT, bold=False, x=50, maxw=W - 100, gap=1.22, lead=None):
        f = F(size, bold)
        if lead:
            lf = F(size, True); s.d.text((x, s.y), lead, font=lf, fill=ACC)
        first = True
        for ln in wrap(s.d, ((' ' * 0) + text), f, maxw - (0)):
            s.d.text((x, s.y), ln, font=f, fill=col); s.y += int(size * gap)
        return s

    def para(s, lead, text, size=50):
        lf = F(size, True); f = F(size)
        s.d.text((50, s.y), lead, font=lf, fill=ACC); s.y += int(size * 1.25)
        for ln in wrap(s.d, text, f, W - 100):
            s.d.text((50, s.y), ln, font=f, fill=TXT); s.y += int(size * 1.22)
        s.y += 26

    def head(s, letter, name, pitch):
        s.d.rectangle((0, 0, W, 330), fill=(12, 13, 15))
        s.d.text((50, 18), letter, font=F(250, True), fill=ACC)
        x = 70 + int(s.d.textlength(letter, font=F(250, True)))
        s.d.text((x, 50), name, font=F(120, True), fill=TXT)
        s.d.text((x, 200), 'ENEMY-REF-1  ·  Swarm + Shepherd  ·  reference direction', font=F(40), fill=DIM)
        s.y = 360
        s.text(pitch, 58, TXT); s.y += 30

    def bar(s, label):
        s.d.rectangle((0, s.y, W, s.y + 84), fill=PANEL)
        s.d.text((50, s.y + 16), label, font=F(46, True), fill=ACC); s.y += 110

    def refs(s, refs):
        cw = (W - 150) // 2; ih = int(cw * 0.68)
        col_y = [s.y, s.y]
        for i, (fn, take, src) in enumerate(refs):
            c = 0 if col_y[0] <= col_y[1] else 1
            x = 50 + c * (cw + 50); y = col_y[c]
            im = Image.open(os.path.join(ROOT, 'refs', fn)).convert('RGB')
            r = max(cw / im.width, ih / im.height)
            im = im.resize((int(im.width * r) + 1, int(im.height * r) + 1), Image.LANCZOS)
            ox = (im.width - cw) // 2; oy = int((im.height - ih) * 0.2)
            s.im.paste(im.crop((ox, oy, ox + cw, oy + ih)), (x, y))
            s.d.rectangle((x, y, x + 84, y + 84), fill=(12, 13, 15)); s.d.text((x + 22, y + 10), str(i + 1), font=F(56, True), fill=ACC)
            y += ih + 14
            f = F(44)
            for ln in wrap(s.d, 'TAKE: ' + take, f, cw):
                s.d.text((x, y), ln, font=f, fill=TXT); y += 54
            s.d.text((x, y + 2), src, font=F(28), fill=DIM); y += 70
            col_y[c] = y
        s.y = max(col_y) + 10

    def image(s, im, pad=0):
        if im.width != W - 2 * pad:
            im = im.resize((W - 2 * pad, int(im.height * (W - 2 * pad) / im.width)), Image.LANCZOS)
        s.im.paste(im, (pad, s.y)); s.y += im.height + 30

    def checks(s, rows, need0=None):
        for need, (v, note) in zip([need0 or NEEDS[0]] + NEEDS[1:], rows):
            col = {'YES': GOOD, 'RISK': RISK, 'NO': BAD}[v]
            f = F(42); lines = wrap(s.d, note, f, W - 100 - 250); nl = wrap(s.d, need, F(44, True), W - 100 - 250)
            h = 18 + 54 * len(nl) + 52 * len(lines) + 24
            s.d.rectangle((50, s.y, W - 50, s.y + h - 12), fill=PANEL)
            s.d.rectangle((50, s.y, 270, s.y + h - 12), fill=col)
            s.d.text((160, s.y + (h - 12) // 2), v, font=F(54, True), fill=(15, 15, 15), anchor='mm')
            yy = s.y + 12
            for ln in nl:
                s.d.text((300, yy), ln, font=F(44, True), fill=TXT); yy += 54
            yy += 4
            for ln in lines:
                s.d.text((300, yy), ln, font=f, fill=(205, 208, 212)); yy += 52
            s.y += h

    def save(s, name, q=88):
        out = s.im.crop((0, 0, W, s.y + 40)); out.save(os.path.join(ROOT, name), quality=q); print(name, out.size)


def fog_strip(d):
    """The pair as the game shows it at 30 m in fog: 1.8 m man = 56 px on a 1080 screen (60 deg view), shown x3."""
    bg = (196, 201, 207); ink = (128, 134, 142)
    im = S.pair(d, ppm=31, w_m=7.8, h_m=3.5, bg=bg, ink=ink, snow=False)
    im = im.filter(ImageFilter.GaussianBlur(0.6)).resize((im.width * 3, im.height * 3), Image.BILINEAR)
    c = Image.new('RGB', (W, im.height), bg); c.paste(im, ((W - im.width) // 2, 0))
    return c


def build(d):
    k, name = d[0], d[1]; B = BOARDS[k]
    p = Page(); p.head(k, name, B['pitch'])
    p.bar('SILHOUETTE: swarm · Shepherd · 1.8 m man   (orange = core)')
    p.image(S.pair(d, ppm=246, w_m=7.8, h_m=3.6))
    p.para('SWARM', B['swarm']); p.para('SHEPHERD', B['shepherd'])
    p.bar('AT 30 m IN FOG   (game screen size x3)')
    p.image(fog_strip(d))
    if B.get('why'):
        p.bar('WHY DOES THE MACHINE LOOK LIKE AN INSECT?')
        for lead, t in B['why']: p.para(lead, t, 46)
        p.bar('WHAT MAKES IT COOL, NOT A STOCK BUG')
        for n in B['cool']:
            p.text('•  ' + n, 44); p.y += 18
        p.y += 20
    p.bar('REFERENCES: what we take from each')
    p.refs(B['refs'])
    p.bar('LOOK AT (named, not pasted)')
    for n in B['named']:
        p.text('•  ' + n, 44); p.y += 14
    p.y += 20
    p.bar('CHECK AGAINST THE FIXED NEEDS')
    p.checks(B['checks'], B.get('need0'))
    p.y += 10; p.para('WEAK POINT', B['weak'])
    p.save(f"{B['file']}.jpg")


def summary():
    p = Page(); p.d.rectangle((0, 0, W, 250), fill=(12, 13, 15))
    p.d.text((50, 30), 'ENEMY-REF-1: all directions', font=F(110, True), fill=TXT)
    p.d.text((50, 165), 'swarm · Shepherd · 1.8 m man, same scale   (orange = core)', font=F(46), fill=DIM); p.y = 280
    for d in S.DIRS:
        B = BOARDS[d[0]]
        p.d.text((50, p.y), d[0], font=F(120, True), fill=ACC); p.d.text((160, p.y + 22), d[1], font=F(76, True), fill=TXT)
        p.d.text((W - 50, p.y + 40), B['rank'], font=F(50, True), fill=ACC, anchor='ra'); p.y += 140
        p.image(S.pair(d, ppm=246, w_m=7.8, h_m=3.45))
        p.y -= 10; p.text(B['one_line'], 46, (205, 208, 212)); p.y += 50
    p.save('00_SUMMARY_all_silhouettes.jpg')


def why_insect():
    p = Page(); p.d.rectangle((0, 0, W, 250), fill=(12, 13, 15))
    p.d.text((50, 30), 'Why today reads as an insect', font=F(110, True), fill=TXT)
    p.d.text((50, 165), "today's small machine (Raider5 model v01, our own render)", font=F(46), fill=DIM); p.y = 280
    src = Image.open(os.path.join(REPO, 'ArtSource/Creatures/Raider5/model_v01/Raider5_model_v01_sheet.jpg')).convert('RGB')
    a = src.crop((0, 50, 440, 490)); b = src.crop((880, 490, 1320, 930))
    row = Image.new('RGB', (W, 940), DARK); row.paste(a.resize((940, 940), Image.LANCZOS), (0, 0)); row.paste(b.resize((940, 940), Image.LANCZOS), (980, 0))
    p.image(row)
    p.text('left: close.   right: 10 m with haze.', 40, DIM); p.y += 30
    c = S.Cv(7.8, 1.5, 246); c.d.rectangle((0, c.gy, c.w, c.h), fill=S.INK)
    c.ox = int(1.5 * c.ppm); S.OLD_swarm(c); c.ox = int(4.0 * c.ppm); S.OLD_swarm(c); c.ox = int(7.0 * c.ppm); S.man(c) if False else None
    p.image(c.out())
    p.para('1. THE LEGS', 'Four thin pointed legs splay OUT from a small body, and the knees stand higher than the belly. That is the stance of a spider or crab. In fog the thin legs fade first, so a pod on hairs is all that is left.')
    p.para('2. NO NECK, NO HEAD, NO FRONT', 'A round pod with a flat ring has no direction. It looks the same from every side, like a tick or a mite, and it moves with the body level (a scuttle).')
    p.para('SO DIRECTIONS A-F AND H', 'Keep legs UNDER the body (or have none). Have a front: a neck, a head, a lamp or a lean. Use few, thick limbs. Stand tall or long, never a low round pod.')
    p.para('AND AS AN INSECT IT IS A POOR ONE', 'No head, no three body parts, four legs where an insect has six, no jaws, no castes, no reason to be one. It is a bug by accident. Board G is the insect done on purpose.')
    p.save('00_WHY_today_is_an_insect.jpg')


if __name__ == '__main__':
    which = sys.argv[1:] or ['all']
    for d in S.DIRS:
        if 'all' in which or d[0] in which: build(d)
    if 'all' in which or 'S' in which: summary(); why_insect()
