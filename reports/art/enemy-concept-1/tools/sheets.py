"""ENEMY-CONCEPT-1: builds the four phone pictures (1920 wide) from the blockout renders in ../work
and the two concept pictures in ../concept. Run: python sheets.py   (after render_all.sh)
All positions are in metres and are the same numbers as blockout.py."""
import os, sys
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
WORK = os.path.join(ROOT, 'work')
W = 1920
PAPER, INK, GREY, LINE = (233, 231, 225), (24, 25, 28), (110, 112, 116), (170, 170, 166)
CORE, HIT, COMP, PLATE, RED, SNOWC, BAR = (240, 100, 10), (0, 120, 190), (150, 95, 20), (60, 80, 110), (190, 30, 30), (250, 251, 253), (30, 32, 36)

def F(sz, bold=False):
    return ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf' if bold else 'C:/Windows/Fonts/arial.ttf', sz)

def wrap(d, text, font, width):
    out = []
    for para in text.split('\n'):
        line = ''
        for w in para.split(' '):
            t = (line + ' ' + w).strip()
            if d.textlength(t, font=font) <= width: line = t
            else:
                out.append(line); line = w
        out.append(line)
    return out

class Page:
    def __init__(self, h=14000):
        self.im = Image.new('RGB', (W, h), PAPER); self.d = ImageDraw.Draw(self.im); self.y = 0
    def title(self, t, sub):
        self.d.rectangle((0, 0, W, 200), fill=BAR)
        self.d.text((50, 26), t, font=F(84, True), fill=(245, 245, 240))
        self.d.text((52, 130), sub, font=F(40), fill=(255, 170, 90))
        self.y = 230
    def bar(self, t, col=BAR):
        self.y += 24
        self.d.rectangle((0, self.y, W, self.y + 84), fill=col)
        self.d.text((50, self.y + 14), t, font=F(50, True), fill=(245, 245, 240))
        self.y += 110
    def text(self, t, sz=40, bold=False, col=INK, x=50, width=W - 100, gap=12):
        f = F(sz, bold)
        for ln in wrap(self.d, t, f, width):
            self.d.text((x, self.y), ln, font=f, fill=col); self.y += sz + gap
    def bullets(self, items, sz=40):
        for head, body in items:
            f, fb = F(sz), F(sz, True)
            self.d.ellipse((54, self.y + 14, 74, self.y + 34), fill=CORE)
            self.d.text((92, self.y), head, font=fb, fill=INK); self.y += sz + 10
            for ln in wrap(self.d, body, f, W - 150):
                self.d.text((92, self.y), ln, font=f, fill=(50, 52, 56)); self.y += sz + 10
            self.y += 14
    def table(self, rows, colw, sz=36, head=True):
        f, fb = F(sz), F(sz, True)
        for ri, row in enumerate(rows):
            cells = [wrap(self.d, c, fb if (ri == 0 and head) or ci == 0 else f, colw[ci] - 30) for ci, c in enumerate(row)]
            h = max(len(c) for c in cells) * (sz + 8) + 24
            x = 40
            for ci, c in enumerate(cells):
                bg = (40, 42, 48) if ri == 0 and head else ((222, 220, 213) if ri % 2 else (240, 238, 232))
                self.d.rectangle((x, self.y, x + colw[ci], self.y + h), fill=bg, outline=LINE)
                for li, ln in enumerate(c):
                    self.d.text((x + 15, self.y + 12 + li * (sz + 8)), ln, font=fb if (ri == 0 and head) or ci == 0 else f,
                                fill=(240, 240, 235) if ri == 0 and head else INK)
                x += colw[ci]
            self.y += h
        self.y += 20
    def paste(self, im, x=0):
        self.im.paste(im, (x, self.y)); self.y += im.height + 16
    def save(self, name):
        out = self.im.crop((0, 0, W, self.y + 40)); p = os.path.join(ROOT, name); out.save(p, quality=90); print('wrote', name, out.size)

# ---------------------------------------------------------------- views
class View:
    """A window in metres onto one blockout render. h = horizontal world axis as seen in that view."""
    def __init__(self, render, src_ppm, src_cz, x0, x1, z0, z1, ppm, snow=0.40, src_w=1200, shift=0.0, bg=PAPER, mirror_man=False):
        self.ppm, self.x0, self.z1 = ppm, x0, z1
        self.im = Image.new('RGB', (int((x1 - x0) * ppm), int((z1 - z0) * ppm)), bg)
        self.d = ImageDraw.Draw(self.im)
        self.snow = snow
        if render:
            r = Image.open(os.path.join(WORK, render)).convert('RGBA')
            k = ppm / src_ppm
            r = r.resize((int(r.width * k), int(r.height * k)), Image.LANCZOS)
            # source pixel of world (0, z=0): (src_w/2, src_w/2 + src_cz*src_ppm)
            ox, oy = self.px(shift, 0)
            self.im.paste(r, (int(ox - src_w / 2 * k), int(oy - (src_w / 2 + src_cz * src_ppm) * k)), r)
        self.ground()
    def px(self, x, z):
        return ((x - self.x0) * self.ppm, (self.z1 - z) * self.ppm)
    def ground(self):
        x0, y0 = self.px(self.x0, 0)
        self.d.line((0, y0, self.im.width, y0), fill=INK, width=3)
        if self.snow:
            y = self.px(0, self.snow)[1]
            for x in range(0, self.im.width, 26):
                self.d.line((x, y, x + 14, y), fill=(120, 150, 185), width=3)
    def man(self, x, label=True):
        g = (168, 166, 160)
        P = lambda a, b: self.px(x + a, b)
        r = lambda a0, b0, a1, b1: self.d.rectangle((*P(a0, b1), *P(a1, b0)), fill=g)
        r(-0.17, 0, -0.03, 0.92); r(0.03, 0, 0.17, 0.92); r(-0.22, 0.88, 0.22, 1.5); r(-0.32, 0.85, -0.23, 1.46); r(0.23, 0.85, 0.32, 1.46)
        cx, cy = P(0, 1.68); rr = 0.12 * self.ppm
        self.d.ellipse((cx - rr, cy - rr, cx + rr, cy + rr), fill=g)
        if label:
            self.d.text((P(-0.2, 0)[0], P(0, 1.8)[1] - 40), '1.8 m', font=F(30, True), fill=GREY)
    def circle(self, x, z, r, col, width=5, fill=None):
        cx, cy = self.px(x, z); rr = r * self.ppm
        self.d.ellipse((cx - rr, cy - rr, cx + rr, cy + rr), outline=col, width=width, fill=fill)
    def rect(self, x0, z0, x1, z1, col, width=5, radius=0):
        a, b = self.px(x0, z1), self.px(x1, z0)
        self.d.rounded_rectangle((a[0], a[1], b[0], b[1]), radius=int(radius * self.ppm), outline=col, width=width)
    def label(self, text, at, to, col=INK, sz=32):
        """text drawn at metre position `to`, leader line to `at`."""
        a, t = self.px(*at), self.px(*to)
        f = F(sz, True)
        lines = text.split('\n')
        wd = max(self.d.textlength(l, font=f) for l in lines); ht = len(lines) * (sz + 4)
        tx, ty = t[0], t[1] - ht / 2
        if t[0] < a[0]: tx = t[0] - wd
        tx = max(4, min(self.im.width - wd - 4, tx))
        ex = tx + wd + 6 if tx + wd < a[0] else (tx - 6 if tx > a[0] else tx + wd / 2)
        self.d.line((ex, t[1], a[0], a[1]), fill=col, width=4)
        self.d.ellipse((a[0] - 7, a[1] - 7, a[0] + 7, a[1] + 7), fill=col)
        self.d.rectangle((tx - 6, ty - 4, tx + wd + 6, ty + ht + 2), fill=(255, 255, 250))
        for i, l in enumerate(lines):
            self.d.text((tx, ty + i * (sz + 4)), l, font=f, fill=col)
    def cap(self, text, sz=34, col=INK):
        self.d.rectangle((0, 0, self.im.width, sz + 18), fill=(215, 213, 206))
        self.d.text((12, 8), text, font=F(sz, True), fill=col)
    def snow_fill(self, pts):
        self.d.polygon([self.px(*p) for p in pts], fill=SNOWC, outline=(150, 170, 195))
    def dim(self, x, z0, z1, text):
        a, b = self.px(x, z0), self.px(x, z1)
        self.d.line((a[0], a[1], b[0], b[1]), fill=GREY, width=3)
        for p in (a, b): self.d.line((p[0] - 10, p[1], p[0] + 10, p[1]), fill=GREY, width=3)
        self.d.text((b[0] + 8, (a[1] + b[1]) / 2 - 16), text, font=F(30, True), fill=GREY)

def row(views, gap=0):
    h = max(v.im.height for v in views); wsum = sum(v.im.width for v in views) + gap * (len(views) - 1)
    im = Image.new('RGB', (W, h), PAPER); x = (W - wsum) // 2
    for v in views:
        im.paste(v.im, (x, h - v.im.height)); x += v.im.width + gap
    return im

BP, BZ = 500.0, 1.0            # bell ortho renders
VP = 800 / 2.4                 # bell pose vignettes
SP, SZ = 1200 / 3.6, 1.6       # shepherd ortho renders
AP, AZ = 1200 / 4.4, 2.0       # shepherd act renders

# ================================================================ SWARM BELL
def bell_ortho(annot):
    vs = []
    for name, cap in (('front', 'FRONT'), ('side', 'SIDE  (front is left)'), ('back', 'BACK')):
        v = View('bell_stand_%s.png' % name, BP, BZ, -0.85, 1.05, -0.12, 2.25, 336, snow=0.40 if annot else 0)
        v.man(0.72)
        v.cap(cap)
        if annot:
            v.rect(-0.36, 0.0, 0.36, 1.20, HIT, radius=0.34)
            v.circle(0, 0.64, 0.14, CORE, width=7)
        vs.append(v)
    if annot:
        f, s, b = vs
        f.label('CORE\nx2, 28 cm', (0.10, 0.64), (0.40, 0.70), CORE)
        f.label('BODY\ncapsule', (-0.36, 0.9), (-0.45, 1.45), HIT)
        s.label('HEAD: slot drum\nnot a weak point', (0, 1.07), (0.32, 1.50), INK)
        s.label('ROBE = 6 iron\nblades = its legs', (-0.3, 0.25), (-0.38, -0.02), INK, sz=28)
        b.label('core seen from\nBEHIND too', (-0.08, 0.64), (0.40, 0.98), CORE)
        b.label('halo ring', (0.0, 1.31), (-0.3, 1.62), INK)
        f.dim(-0.72, 0, 1.2, '1.2 m')
    else:
        vs[0].dim(-0.7, 0, 1.2, '1.2 m'); vs[0].dim(-0.45, 0, 0.64, '')
    return row(vs)

def bell_moves():
    vs = []
    def vg(render, cap, shift=0.0, x0=-0.95, x1=0.95, snow=0.40):
        v = View(render, VP, BZ, x0, x1, -0.12, 1.55, 250, snow=snow, src_w=800, shift=shift); v.cap(cap, sz=30); return v
    a = vg('bell_walk_side.png', '1 PROCESSION WALK')
    a.d.text((10, a.im.height - 44), '', font=F(26), fill=INK)
    b = vg('bell_flare_side.png', '2 PRESS-IN (attack)')
    b.circle(0, 0.64, 0.14, CORE, width=6)
    c = vg('bell_climb_side.png', '3 PILE + CLIMB', shift=0.2)
    c.d.rectangle((*c.px(-0.95, 1.55), *c.px(-0.78, 0)), fill=(120, 120, 118)); c.cap('3 PILE + CLIMB', sz=30)
    d = vg('bell_closed_side.png', '4 LOST (Shepherd dead)')
    vs = [a, b, c, d]
    return row(vs, gap=6)

def bell_wake():
    vs = []
    v1 = View('bell_closed_side.png', VP, BZ, -0.95, 0.95, -0.55, 1.1, 250, snow=0, src_w=800, shift=0)
    # buried to the shoulder: shift the machine down by drawing it lower
    v1 = View(None, VP, BZ, -0.95, 0.95, -0.12, 1.55, 250, snow=0)
    r = Image.open(os.path.join(WORK, 'bell_closed_side.png')).convert('RGBA'); k = 250 / VP
    r = r.resize((int(r.width * k), int(r.height * k)), Image.LANCZOS)
    ox, oy = v1.px(0, -0.42); v1.im.paste(r, (int(ox - 400 * k), int(oy - (400 + BZ * VP) * k)), r)
    v1.snow_fill([(-0.95, -0.12), (-0.95, 0.40), (-0.5, 0.42), (-0.25, 0.52), (0.0, 0.50), (0.28, 0.53), (0.55, 0.41), (0.95, 0.40), (0.95, -0.12)])
    v1.cap('A ASLEEP: a crown in a mound', sz=28)
    v2 = View(None, VP, BZ, -0.95, 0.95, -0.12, 1.55, 250, snow=0)
    r2 = Image.open(os.path.join(WORK, 'bell_stand_side.png')).convert('RGBA'); k2 = 250 / BP
    r2 = r2.resize((int(r2.width * k2), int(r2.height * k2)), Image.LANCZOS)
    ox, oy = v2.px(0, -0.25); v2.im.paste(r2, (int(ox - 600 * k2), int(oy - (600 + BZ * BP) * k2)), r2)
    v2.snow_fill([(-0.95, -0.12), (-0.95, 0.40), (-0.5, 0.42), (-0.3, 0.33), (0.0, 0.30), (0.3, 0.33), (0.55, 0.41), (0.95, 0.40), (0.95, -0.12)])
    cx, cy = v2.px(0, 0.39)
    for rr, al in ((70, 70), (46, 120)):
        g = Image.new('RGBA', v2.im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse((cx - rr, cy - rr * 0.6, cx + rr, cy + rr * 0.6), fill=(255, 130, 20, al))
        v2.im.paste(g, (0, 0), g)
    v2.cap('B WAKING 2 s: glow, steam', sz=28)
    v2.circle(0, 0.39, 0.14, CORE, width=6)
    v3 = View('bell_flare_side.png', VP, BZ, -0.95, 0.95, -0.12, 1.55, 250, snow=0.40, src_w=800)
    v3.cap('C UP: blades throw the snow', sz=28)
    v4 = View('bell_dead_side.png', VP, BZ, -0.95, 0.95, -0.12, 1.55, 250, snow=0.40, src_w=800, shift=0.3)
    v4.cap('D DEAD: empty shell, on its side', sz=28)
    return row([v1, v2, v3, v4], gap=6)

def swarm_play():
    p = Page()
    p.title('SWARM BELL: PLAY SHEET', 'Worker caste. A hollow iron bell built as a lantern. It walks on its own robe.')
    p.text('Blue = hit shape.  Orange = core (weak point).  Dashed = 40 cm of snow.  Grey = 1.8 m man.', sz=34, col=GREY)
    p.y += 10
    p.paste(bell_ortho(True))
    p.bar('THE CORE')
    p.bullets([
        ('Where', 'Mid-body, 64 cm above the ground, in an open cage of six bars. It rides just above 40 cm of snow.'),
        ('From which side', 'Every side. The cage is round, so front, flank and back are the same shot. The bars do not stop bullets.'),
        ('How big', 'The glowing ball is 24 cm. The hit shape is a 28 cm ball. At 25 m that is about the size of a head shot. Hittable, not free.'),
        ('It opens when it attacks', 'To press in it flares its blades and stops for a moment. Nothing hides the core then. Risk for it, reward for him.'),
        ('No plates (decided)', 'Nothing breaks off. A hit on robe, shoulder or crown is a body hit. Only the core is x2.'),
        ('Head', 'The slotted crown on top sniffs heat all round. It has no face and is not a weak point.'),
    ])
    p.bar('HOW IT MOVES')
    p.paste(bell_moves())
    p.bullets([
        ('Under the robe: nothing', 'No legs, no frame. The six robe blades ARE the legs. Each hangs on one hinge at the waist. That is the whole rig: 6 hinges + body.'),
        ('1 Walk', 'Three blades swing out and plant, three carry. The body rocks side to side like a bell being rung. One dull clank a step.'),
        ('In 40 cm snow, honestly', 'It ploughs. The skirt is buried, only cage, shoulder and halo show. The leader cuts a trench and is slow; the ones behind walk in the trench and are faster. That is why they come in a line.'),
        ('2 Press-in', 'Half a second tell: it stops and flares wide. Then it slams shut on him like a trap, hot core against the body. Many at once = the kill.'),
        ('3 Pile and climb', 'Blades open flat and hook with their teeth: on a wall, or on the shoulder of the bell below. Bells stack like cups. No overhang: it cannot hang upside down.'),
        ('4 Lost', 'When the Shepherd dies: blades shut, glow dims, it rocks on the spot and turns for about 3 s. Then any that can feel heat attack again.'),
    ])
    p.bar('ASLEEP, WAKING, DEAD')
    p.paste(bell_wake())
    p.bullets([
        ('A Asleep', 'Blades locked shut, core dark, buried to the shoulder. He sees a small iron crown and a ring in a snow mound. A field of mounds is a field of them.'),
        ('B Waking', 'The Shepherd strikes. The core lights inside the snow: the mound glows orange and steams for 2 s. Shoot the glow now and it never gets up.'),
        ('C Up', 'Blades flare and throw the snow off. It joins the line.'),
        ('D Dead', 'Core burst = an empty black shell on its side, cage dark. Upright and buried = asleep. On its side = dead. That is the only tell.'),
        ('Carried home', 'Two bells hook a dead one by the loop on its crown and drag it away between them. The drag trench leads to where they live.'),
        ('Left for him', 'The shell: iron. The cage and hinge pins: small parts. The core only if he killed it WITHOUT a core shot (decided rule).'),
    ])
    p.bar('NUMBERS FOR THE BUILD')
    p.table([
        ['What', 'Number', 'Note'],
        ['Height / width', '1.2 m / 0.8 m', 'Halo top 1.33 m. Waist-high to the man.'],
        ['Core', 'ball 24 cm at 0.64 m', 'Hit shape: ball 28 cm. x2 (decided).'],
        ['Body hit shape', 'capsule 0.72 m wide, 1.2 m tall', 'One capsule. Blades have no own hit shape.'],
        ['Moving parts', '6 blades + body', 'Rigid, one hinge each. No skin, no bones that bend.'],
        ['Triangles', 'about 400 near, 150 far', 'One blade modelled once, used six times.'],
        ['On screen', '80 to 100', 'My estimate, not measured. The limit is path and pile logic, not triangles.'],
    ], [430, 560, 850])
    p.bar('WHERE IT IS WEAK', RED)
    p.bullets([
        ('Climbing is the hard part', 'A 1.2 m bell with 52 cm blades cannot truly grip a flat wall. It will be a cheat: the body slides up the wall while the blades scrabble. It must be tested in motion before a model is made.'),
        ('It can look like a toy lantern', 'Up close and clean it is a garden lamp. It needs soot, frost, weight and the rocking walk. The concept picture must prove the dread, not this sheet.'),
        ('The core is big and open', 'Easy core shots mean fast kills and no loot. If it plays too easy, the cage bars can be made to block some shots.'),
        ('Skirt in snow', 'With 40 cm of snow the blade motion is mostly hidden. The rocking body must carry the walk.'),
    ])
    p.save('SWARM_2_play_sheet.jpg')

# ================================================================ SHEPHERD
def shep_view(render, cap, annot=None, snow=0.40):
    v = View(render, SP, SZ, -1.25, 1.95, -0.15, 3.55, 200, snow=snow)
    v.man(1.45)
    v.cap(cap)
    return v

def shep_ortho_plated(annot):
    f = shep_view('shep_stand_front.png', 'FRONT', snow=0.40 if annot else 0)
    s = shep_view('shep_stand_side.png', 'SIDE  (front is left)', snow=0.40 if annot else 0)
    b = shep_view('shep_stand_back.png', 'BACK', snow=0.40 if annot else 0)
    if annot:
        f.rect(-0.31, 1.14, 0.31, 1.86, PLATE); f.label('BREAST PLATE\ncore behind it', (-0.2, 1.7), (-0.45, 3.05), PLATE, sz=28)
        f.rect(0.28, 1.66, 0.68, 2.16, PLATE); f.label('SHOULDER\nPLATE', (0.6, 2.1), (1.0, 3.1), PLATE, sz=28)
        f.label('glow leaks\nthrough slots', (0.0, 1.4), (-0.55, 0.95), CORE, sz=28)
        s.rect(-0.42, 1.14, -0.18, 1.86, PLATE); s.rect(0.18, 1.14, 0.42, 1.86, PLATE)
        s.label('BACK\nPLATE', (0.42, 1.6), (0.75, 2.3), PLATE, sz=28)
        s.circle(-0.62, 1.66, 0.15, COMP); s.label('LAMP', (-0.62, 1.66), (-0.95, 1.1), COMP, sz=28)
        b.rect(-0.5, 0.45, 0.5, 1.14, PLATE); b.label('REAR SKIRT\nPLATES', (0.3, 0.8), (0.75, 0.3), PLATE, sz=28)
        f.dim(-1.1, 0, 2.68, '2.7 m')
    else:
        f.dim(-1.1, 0, 2.68, '2.7 m')
    return row([f, s, b])

def shep_ortho_bare():
    f = shep_view('shep_bare_front.png', 'PLATES OFF: FRONT')
    s = shep_view('shep_bare_side.png', 'PLATES OFF: SIDE')
    b = shep_view('shep_bare_back.png', 'PLATES OFF: BACK')
    for v, sx in ((f, 1), (b, -1)):
        v.rect(-0.45, 0.0, 0.45, 2.70, HIT, radius=0.44, width=4)
        v.circle(0, 1.38, 0.17, CORE, width=7)
        v.circle(0.48 * sx, 1.95, 0.17, COMP, width=6)
        v.circle(-0.50 * sx, 1.66, 0.15, COMP, width=6)
        v.rect(-0.16, 2.12, 0.16, 2.68, INK, width=4)
    s.rect(-0.45, 0.0, 0.45, 2.70, HIT, radius=0.44, width=4)
    s.circle(0, 1.38, 0.17, CORE, width=7); s.circle(0, 1.95, 0.17, COMP, width=6); s.circle(-0.62, 1.66, 0.15, COMP, width=6)
    s.rect(0.09, 0.93, 0.39, 1.23, COMP, width=6); s.rect(-0.16, 2.12, 0.16, 2.68, INK, width=4)
    f.label('1 CORE', (0.12, 1.38), (0.75, 1.25), CORE)
    f.label('2 STRIKER\nMOTOR', (0.55, 2.0), (0.95, 3.0), COMP, sz=28)
    f.label('3 HEAT\nLAMP', (-0.55, 1.66), (-0.8, 1.05), COMP, sz=28)
    s.label('4 WALK\nDRIVE', (0.36, 1.0), (0.8, 0.6), COMP, sz=28)
    s.label('HEAD', (0.1, 2.5), (0.6, 3.15), INK, sz=28)
    b.label('legs: two\npistons', (0.22, 0.5), (0.75, 0.3), INK, sz=28)
    b.label('BODY\ncapsule', (-0.45, 0.8), (-0.7, 0.75), HIT, sz=28)
    return row([f, s, b])

def shep_act():
    def av(render, cap):
        v = View(render, AP, AZ, -1.75, 1.45, -0.15, 4.25, 172, snow=0.40); v.cap(cap, sz=28); return v
    a = av('shep_raise_side.png', '1 RAISE  1.2 s')
    a.label('shoot here\nto break it', (0.0, 1.95), (0.55, 3.0), RED, sz=26)
    b = av('shep_strike_side.png', '2 STRIKE + TOLL')
    # heat ring on the snow
    y = b.px(0, 0.40)[1]
    for i in range(3):
        b.d.ellipse((b.px(-0.52, 0)[0] - 90 - i * 70, y - 10 - i * 5, b.px(-0.52, 0)[0] + 90 + i * 70, y + 10 + i * 5), outline=CORE, width=4)
    c = View(None, VP, BZ, -2.1, 2.1, -0.15, 2.4, 172, snow=0)
    # three shells rising at different stages
    for x, dz, ren, ppm_s, sw in ((-1.3, -0.42, 'bell_closed_side.png', VP, 800), (0.0, -0.25, 'bell_stand_side.png', BP, 1200), (1.3, 0.0, 'bell_flare_side.png', VP, 800)):
        r = Image.open(os.path.join(WORK, ren)).convert('RGBA'); k = 172 / ppm_s
        r = r.resize((int(r.width * k), int(r.height * k)), Image.LANCZOS)
        ox, oy = c.px(x, dz); c.im.paste(r, (int(ox - sw / 2 * k), int(oy - (sw / 2 + BZ * ppm_s) * k)), r)
    c.snow_fill([(-2.1, -0.15), (-2.1, 0.40), (-1.7, 0.42), (-1.3, 0.52), (-0.9, 0.42), (-0.35, 0.36), (0, 0.30), (0.35, 0.36), (0.8, 0.40), (2.1, 0.40), (2.1, -0.15)])
    c.circle(0, 0.39, 0.16, CORE, width=5)
    c.cap('3 SHELLS RISE  2 s', sz=28)
    pad = Image.new('RGB', (c.im.width, a.im.height), PAPER); pad.paste(c.im, (0, a.im.height - c.im.height))
    c.im = pad
    return row([a, b, c], gap=8)

def shep_play():
    p = Page()
    p.title('SHEPHERD: PLAY SHEET', 'Soldier caste. A real machine in a robe of iron plates. Kill it first, or the bells never stop.')
    p.text('Steel blue = plate that breaks off.  Brown = component.  Orange = core.  Blue = body hit shape.', sz=34, col=GREY)
    p.y += 10
    p.paste(shep_ortho_plated(True))
    p.bar('UNDER THE PLATES')
    p.paste(shep_ortho_bare())
    p.table([
        ['Part', 'Under which plate', 'What it does', 'Shoot it and...'],
        ['1 CORE', 'Breast plate (front) or back plate', 'Power. Mid-body, 1.38 m, ball 30 cm.', 'x2. It dies and bursts. The burst may break the other parts (decided).'],
        ['2 STRIKER MOTOR', 'Shoulder plate, staff side', 'Lifts and drives the staff. This wakes the shells.', 'No more waking. The swarm stops growing. The motor is lost as loot.'],
        ['3 HEAT LAMP', 'Its own cage (no plate)', 'The heat the bells walk behind. It swings to him to send them.', 'The bells lose the line and go for the nearest real heat: him, or his fire.'],
        ['4 WALK DRIVE', 'Two rear skirt plates', 'Drives the two piston legs.', 'It kneels and cannot follow. It can still strike.'],
        ['HEAD', 'None', 'Slot drum that sniffs heat. Not a weak point.', 'Body hit. Blind for a few seconds: the lamp stops tracking him.'],
    ], [330, 400, 520, 590], sz=32)
    p.text('Plates stop bullets fully (decided). The three chest slots leak the core glow so he knows where it is, but a bullet does not pass.', sz=36)
    p.bar('WAKING THE SHELLS: HIS CHANCE')
    p.paste(shep_act())
    p.bullets([
        ('1 Raise', 'It stops walking and lifts the staff high for 1.2 s. The halo ring starts to glow dull red. A rising metal groan. It cannot do anything else.'),
        ('2 Strike', 'It drives the staff down. The bell on the staff tolls, deep and long. A ring of orange runs out over the snow, about 8 m.'),
        ('3 Shells rise', 'Every sleeping shell inside the ring lights and rises in 2 s. Two or three a strike (number is for Systems).'),
        ('Three ways to stop it', 'a) Hit the raised arm during the 1.2 s: it staggers, no strike.  b) Break the striker motor: it can never strike again.  c) Shoot the glowing mounds before they are up.'),
        ('Why he must learn it', 'Bells killed = nothing won, it strikes again. The fight only ends at the Shepherd. Fog hides it; the toll and the pale lamp give it away.'),
    ])
    p.bar('HOW IT MOVES, HOW IT DIES')
    p.bullets([
        ('Under the robe', 'A walking frame: spine, two thick piston legs, wide flat feet like snow shoes. The robe hem hangs 22 cm clear, so in 40 cm of snow the legs are never seen.'),
        ('Walk', 'Slow, stiff, three beats: plant the staff, step, step. It leans on the staff like a pilgrim. About half his walking speed. It never runs.'),
        ('It does not fight', 'No attack of its own in this design. It keeps 15 to 25 m back, wakes, and sends. If he gets close it turns and walks away behind the bells. (My proposal.)'),
        ('A plate shot off', 'Rings like a struck bell, spins off and lies in the snow. Left behind: a bare frame with the part showing.'),
        ('Dead', 'Core shot: chest bursts, it folds at the hips and falls forward onto the staff. Slow kill without the core: it kneels, the lamp goes out, it stays upright.'),
        ('To haul home (decided: whole)', 'The frame with the plates still on it, and every part that was not shot: up to striker motor, lamp, walk drive, core. About 2.7 m long: a sled job.'),
    ])
    p.bar('NUMBERS FOR THE BUILD')
    p.table([
        ['What', 'Number', 'Note'],
        ['Height', '2.7 m (halo 2.75, staff 3.1)', '1.5 x the man. Seen over the bells.'],
        ['Core', 'ball 30 cm at 1.38 m', 'Hit shape ball 34 cm. Only after breast or back plate is off.'],
        ['Hit shapes', '1 body box + 14 plate boxes + 5 part boxes', 'With the robe on it is 0.9 m wide at the hip, 1.3 m at the hem.'],
        ['Plates that break off', '14', 'Breast, back, 2 flank, 2 shoulder, 8 skirt (2 rear cover the walk drive).'],
        ['Moving parts', 'about 14', 'Rigid: 2 legs x 2, arm x 2, staff, lamp, head, body. No skin.'],
        ['Triangles', '2,500 to 3,000', 'One per patrol, a few at night.'],
    ], [430, 620, 790])
    p.bar('HIT BOXES, METRES FROM THE FEET')
    p.text('One box per row. Taken from the block drawing. Side + = the staff side.', sz=32, col=GREY)
    p.table([BOX_HEAD[:8]] + [r[:8] for r in SHEP_BOXES], [150, 330, 250, 190, 190, 190, 300, 240], sz=32)
    p.bar('WHERE IT IS WEAK', RED)
    p.bullets([
        ('It reads as a priest', 'Robe, staff, halo, lamp: from 30 m it is a man in a robe. What says machine: 2.7 m, no face, one arm only, the slots of fire in the chest. It may not be enough.'),
        ('Two legs under a skirt', 'The honest choice, but a stiff two-leg walk can look like a man in a costume. The three-beat staff walk must be tested early.'),
        ('Breaking the striker motor may be too good', 'It switches the whole fight off and he keeps living. That softens "fail to kill the Shepherd = dead". Director decides if it stays.'),
        ('The lamp and the core are both warm lights', 'Lamp is pale yellow and small, core is orange. In fog they may be confused.'),
        ('Four parts and a head is a lot', 'At 20 to 40 m in fog he may read only plate, glow and lamp. The walk drive could be cut.'),
    ])
    p.save('SHEPHERD_2_play_sheet.jpg')


# Hit boxes, metres from the feet. kind, name, centre height, width, height, depth, front(+)/back(-) offset, side offset, note
SHEP_BOXES = [
    ['Part', 'Core', '1.38', '0.34', '0.34', '0.34', '0', '0', 'x2. Open only after breast or back plate is off.'],
    ['Part', 'Head', '2.40', '0.30', '0.56', '0.30', '0', '0', 'Not a weak point.'],
    ['Part', 'Striker motor', '1.95', '0.24', '0.28', '0.28', '0', '+0.48', 'Staff side. Under that shoulder plate.'],
    ['Part', 'Heat lamp', '1.66', '0.28', '0.30', '0.28', '+0.62', '-0.50', 'No plate. Hangs in front.'],
    ['Part', 'Walk drive', '1.08', '0.40', '0.28', '0.28', '-0.24', '0', 'Under the 2 rear skirt plates.'],
    ['Plate', 'Breast', '1.50', '0.58', '0.72', '0.12', '+0.33', '0', 'Covers the core from the front.'],
    ['Plate', 'Back', '1.50', '0.58', '0.72', '0.12', '-0.33', '0', 'Covers the core from behind.'],
    ['Plate', 'Flank x2', '1.47', '0.12', '0.66', '0.45', '0', '+-0.33', 'Cover the core from the sides.'],
    ['Plate', 'Shoulder x2', '1.91', '0.40', '0.50', '0.60', '0', '+-0.45', 'Staff side one covers the striker motor.'],
    ['Plate', 'Skirt front x2', '0.69', '0.40', '0.98', '0.12', '+0.49', '+-0.20', 'Leans out 15 degrees at the foot.'],
    ['Plate', 'Skirt side x4', '0.69', '0.12', '0.98', '0.40', '+-0.20', '+-0.49', 'Leans out 15 degrees at the foot.'],
    ['Plate', 'Skirt rear x2', '0.69', '0.40', '0.98', '0.12', '-0.49', '+-0.20', 'Cover the walk drive.'],
    ['Body', 'Frame', '1.03', '0.50', '2.05', '0.40', '0', '0', 'What is hit when a plate is gone.'],
]
BOX_HEAD = ['Kind', 'Name', 'Centre height', 'Width', 'Height', 'Depth', 'Front + / back -', 'Side', 'Note']

# ================================================================ CONCEPT PAGES
def concept_page(name, title, sub, pic, ortho, lines, caste):
    p = Page()
    p.title(title, sub)
    pp = os.path.join(ROOT, 'concept', pic)
    if os.path.exists(pp):
        im = Image.open(pp).convert('RGB'); im = im.resize((W, int(im.height * W / im.width)), Image.LANCZOS)
        p.y = 200; p.paste(im)
    else:
        p.text('(concept picture missing: ' + pic + ')', col=RED)
    p.bullets(lines)
    p.bar('PLAIN VIEWS: FRONT, SIDE, BACK')
    p.text('Measured block drawing by Art 2. It fixes size and parts only. The look is the picture above.', sz=34, col=GREY)
    p.paste(ortho)
    p.bar('THE HIVE IN THE LOOK')
    p.bullets(caste)
    p.save(name)

def concepts():
    hive = [('Two castes, one mould', 'Worker = hollow bell with an open fire. Shepherd = tall, plated, fire shut behind iron. Same seams, same halo, same iron.'),
            ('Heat is what they share', 'Every one carries an orange fire in its middle. The Shepherd carries a lamp shaped like a small bell: it leads the flock with a picture of the flock.'),
            ('Heat is what they hunt', 'No eyes anywhere. Slot drums sniff warmth. His fire and his body are what they see.')]
    concept_page('SWARM_1_concept.jpg', 'SWARM BELL: CONCEPT', 'Direction A, FAITH, with the hive rules. Worker caste.', 'bell_concept.jpg', bell_ortho(False),
                 [('What it is', 'A cast-iron bell, 1.2 m, built as a lantern. Fire in the middle, seen from every side.'),
                  ('Not a monk', 'No hood, no face, no arms. A glowing hollow where a chest would be.'),
                  ('Rigid, not cloth', 'The robe is six thick iron blades on hinges. They are also its legs.')], hive)
    concept_page('SHEPHERD_1_concept.jpg', 'SHEPHERD: CONCEPT', 'Direction A, FAITH, with the hive rules. Soldier caste.', 'shepherd_concept.jpg', shep_ortho_plated(False),
                 [('What it is', 'A 2.7 m iron tower in a robe of plates. Staff with a bell, a lamp on a boom, a toothed halo.'),
                  ('A machine, not a priest', 'No face. One arm only. Fire behind three slots in the chest.'),
                  ('What it does', 'It strikes the ground with the staff and the buried bells wake.')], hive)

if __name__ == '__main__':
    what = sys.argv[1] if len(sys.argv) > 1 else 'all'
    if what in ('all', 'swarm'): swarm_play()
    if what in ('all', 'shep'): shep_play()
    if what in ('all', 'concept'): concepts()
