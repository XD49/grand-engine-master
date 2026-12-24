"""UI-ICONS-1: the order for Art: every thing in the pack or at the bench that still has my stand-in picture.
   python ui_icons_1.py   -> reports/ui/ui-icons-1/   (first ui_icons_1_items.py in Blender)"""
import ui_pack_1 as PK
from ui_pack_1 import *

OUT = out('ui-icons-1')
FROM_ART = {'metal': 'metal', 'pick': 'pick', 'sledge': 'sledge', 'coal': 'coal', 'log': 'log', 'part': 'part2'}


def warm(name, q):
    """a picture out of this job's folder, kept under the name of the thing"""
    old, F.OUT = F.OUT, OUT
    src = FROM_ART[name]
    try:
        F._pic[name, q, False] = F.picture(src, q)
    finally:
        F.OUT = old


def slot(x_im, x, y, n, light='day', flat=None, new=False):
    lay(x_im, cut('tile_b', 0, 0, 69, 69), x, y, light)
    if n in BN.FLAT and not new:
        thing(x_im, n, x + 6, y + 6, 57, light)
    else:
        if new:
            warm(n, 58)
            F.place(x_im, n, x + 6, y + 5, 58, light)
        else:
            F.place(x_im, n, x + 5, y + 5, 59, light)


# thing, what it is, what it must not look like, why / what helps
NEED = [('powder', 'Powder tin', ['tin', 'ration'], 'Tall, a screw cap, a drop of powder. The food tin is low and open'),
        ('rounds', 'Magazine', ['injector', 'mod'], 'Curved, brass tips at the top. At the bench, and in the pack as spares'),
        ('cloth', 'Cloth', ['blanket', 'coat'], 'A torn, loose rag. The blanket is a tight roll'),
        ('reeds', 'Reeds', ['stick', 'kindling'], 'A tied bunch with brown heads'),
        ('blanket', 'Blanket', ['cloth', 'coat'], 'A roll with two straps'),
        ('core', 'Core', ['injector', 'tin'], 'A round drum, spokes and a fan in front, amber inside. No white glow'),
        ('mod', 'Gun mod', ['rounds', 'injector'], 'A short part with a thread. Ten kinds may come. One base shape is enough now'),
        ('ration', 'Ration bar', ['match', 'powder'], 'A flat bar in paper, one end open. The match box is dark card')]
HAS = [('metal', 'Metal', ['part', 'cobble'], 'Scrap chunk A. It works as it is'),
       ('pick', 'Pickaxe', ['axe', None], 'It works as it is. Point on one side, so not the axe'),
       ('sledge', 'Sledge', ['log', None], 'It works as it is. Only at the bench'),
       ('coal', 'Coal', ['cobble', None], 'I cut the heap free from its snow. Four clean lumps are better'),
       ('part', 'Component', ['metal', None], 'Scrap chunk C, only a stand-in. Each enemy type drops its own part, so one picture for each'),
       ('log', 'Log', ['stick', None], 'At this size it looks like a pipe. It needs bark and a pale cut end')]
W1 = 118
PACK, PRICE, LIST = 'pack 59', 'price 57', 'list 59'               # px on screen at 1080p. Held with the mouse: 72
SIZE = dict(powder=(PACK, PRICE), rounds=(PACK, LIST), cloth=(PACK, PRICE), reeds=(PACK, PRICE), blanket=(PACK,), core=(PACK,), mod=(PACK,), ration=(PACK,),
            metal=(PACK, PRICE), pick=(PACK, LIST), sledge=(LIST,), coal=(PACK,), part=(PACK,), log=(PRICE,))


def table(rows, new):
    t = Image.new('RGB', (PW, W1 * len(rows) + 36), (28, 31, 37))
    d = ImageDraw.Draw(t)
    f = N.F(22, False)
    for x, s in ((24, 'stand-in'),) + (((118, "Art's model"),) if new else ()) + ((848, 'px on screen'), (872, 'not like'),):
        d.text((x, 18), s, font=f, fill=(150, 156, 166), anchor='rm' if s[:2] == 'px' else 'lm')
    x0 = 250 if new else 124
    for i, (n, name, bad, say) in enumerate(rows):
        y = 36 + i * W1
        d.line([(24, y), (PW - 24, y)], fill=(60, 64, 72))
        d.rectangle([24, y + 14, 114, y + 104], fill=(150, 156, 162))
        slot(t, 34, y + 24, n)
        if new:
            d.rectangle([134, y + 14, 224, y + 104], fill=(150, 156, 162))
            slot(t, 144, y + 24, n, new=True)
        d.text((x0, y + 30), f'{i + 1}  {name}' if not new else name, font=N.F(32), fill=(236, 236, 236), anchor='lm')
        d.text((848, y + 30), ', '.join(SIZE[n]), font=N.F(22, False), fill=(150, 156, 166), anchor='rm')
        lines, cur = [], ''
        g = N.F(25, False)
        for w in say.split():
            if d.textlength(cur + ' ' + w, font=g) > 855 - x0:
                lines.append(cur)
                cur = w
            else:
                cur = (cur + ' ' + w).strip()
        for k, l in enumerate(lines + [cur]):
            d.text((x0, y + 62 + 28 * k), l, font=g, fill=(170, 176, 186), anchor='lm')
        for k, b in enumerate(b for b in bad if b):
            slot(t, 872 + 84 * k, y + 24, b)
    return t


def main():
    was = pack(DAY[:8] + [('part', 10), ('coal', 3), ('blanket', 1)])
    for n in ('metal', 'part', 'coal'):
        BN.FLAT.discard(n)
        warm(n, 59)
    U._worn.clear()
    now = pack(DAY[:8] + [('part', 10), ('coal', 3), ('blanket', 1)])
    for n in ('metal', 'part', 'coal'):
        F._pic.pop((n, 59, False), None)
    BN.FLAT |= {'metal', 'part', 'coal'}
    U._worn.clear()
    bx = (582, 738, 1338, 938)
    rows = [('Cons first', NO(), ['Eight things have no model. Art must make these from nothing.', 'Six tries here use old models of Art\'s. Nobody has said yes to them for this job.', 'What a component and a gun mod look like is my guess. The core has an older drawing, not locked.', 'Each enemy type drops its own named part. So the component is several pictures, not one.']),
            ('The three that matter first', NO(), ['1. Powder tin   2. Magazine   3. Cloth', 'He meets all three on the first evening: two lie in the ammo case and one on the bodies (SYS-WRECK-1).', 'Powder and the magazine are also his first craft.']),
            ('No model yet, in this order', table(NEED, False), ['True size in the slot. White = my flat stand-in.', 'Pack = pack and bar. Price = what a thing costs at the bench. List = what he can make there. In his mouse all are 72 px.']),
            ('Art has a model already', table(HAS, True), ['I took these pictures myself, with the camera and light of the other items.', 'So Art has nothing to do for metal, pickaxe and sledge, unless Art sees something wrong.']),
            ('The pack with the flat signs', was.crop(bx).resize((PW, 286), LS), []),
            ("The pack with Art's models", now.crop(bx).resize((PW, 286), LS), ['Metal, component and coal are new here.', 'Real pictures and flat signs side by side look unfinished. So the rest should come soon after.']),
            ('How a picture must be', NO(), ['276 x 276 px, clear background. The game shows it at 57 to 72 px.', 'Check it at 59 px on dark metal before it goes out.', 'One long thing lies from bottom left to top right. Heaps and boxes lie flat.', 'The bottom right corner stays quiet: the count stands there.', 'Not clean, not new. No red, no white glow.', 'A model is best. Then my script takes the picture.']),
            ('Older stand-ins, not in this order', NO(), ['No model: injector, flare, matches, flake, loose stone.', 'Coat: cut off a body. Rifle: the grey boxes of the game.', 'Kindling: my heap. Art has made a model since (ART-KINDLING-1), and I can take its picture.', 'They already look like things, so they can wait.'])]
    N.sheet('1_order_for_art', 'Order for Art: missing item pictures', '14 things from the bench and the pack. 6 of them have a model already.', rows, [])
    label(now, 24, 180, ['MOCK-UP, not a game screen.', "Metal, component and coal: pictures of Art's models.", 'Cloth, powder, reeds and blanket: flat stand-ins.']).save(OUT + '/2_pack_1080p.png')


if __name__ == '__main__':
    main()
