"""UI-SIGNS-1: the eight signs, without "out of breath"; and the stamina glass on the ground. Pictures only.
   python ui_signs_1.py   -> reports/ui/ui-signs-1/"""
import sys
from ui_scene_1 import *

OUT = out('ui-signs-1')
S = OUT + '/_stills/'
W4.OUT = f'{REPS}/ui-top-4'                                       # its four stills
# state: on, off, what it does. SYS-STATE-1, 24 Dec
RULE = {'burn': ('A flame or spark touches him', 'Out of it, snow, or water', 'He loses health, up to 10 a second'),
        'frost': ('Warmth is empty', 'Warmth is back at 5', 'He loses health. No healing'),
        'wet': ('10% wet', '5% wet', 'Up to 15 degrees colder'),
        'oil': ('1 second in unlit oil', 'After 90 s. Water does not help', 'A flame or spark sets him on fire'),
        'load': ('Pack over 500', 'Pack at 500 or less', 'Slow. No run, jump, dodge. No stamina'),
        'fire': ('A fire gives 5 degrees', 'Under 4 degrees', 'Warmer. Heals. Stamina twice as fast'),
        'roof': ('Half of the wind is blocked', 'Under 40% blocked', 'Less wind, so less cold'),
        'fed': ('He eats', 'The time runs out (hot tin 90 s)', 'Heals, and stamina comes back faster'),
        'cold': ('He eats it cold', 'The time runs out (cold tin 45 s)', 'Half as much, and no warmth')}
ALL['cold'] = ('Fed cold', 'fed_cold', PALE, 60, 0, '')
V.SPAN['cold'] = W4.SPAN['cold'] = 100
SHOW = list(EIGHT) + ['cold']


def table():
    h = 122
    t = Image.new('RGB', (PW, 44 + h * len(SHOW)), (28, 31, 37))
    d = ImageDraw.Draw(t)
    for x, s in ((222, "comes on"), (620, "goes off")):
        d.text((x, 22), s, font=N.F(26, False), fill=(150, 156, 166), anchor='lm')
    big = Image.new('RGB', (3840, 2160), (70, 74, 80))
    for i, q in enumerate(SHOW):
        y = 44 + i * h
        d.line([(24, y), (PW - 24, y)], fill=(60, 64, 72))
        s = BIG if ALL[q][4] == 2 else Q
        W4.sign2(big, q, 960, 100, s, 'day', i)
        t.paste(big.crop((960, 200, 960 + 2 * s, 200 + 2 * s)), (24 + (90 - 2 * s) // 2, y + (h - 2 * s) // 2))
        im = Image.new('RGB', (60, 60), (150, 156, 162))
        V.sign(im, q, (60 - s) // 2, (60 - s) // 2, s, 'day', seed=i)
        t.paste(im, (134, y + (h - 60) // 2))
        a, b, c = RULE[q]
        d.text((222, y + 30), ALL[q][0], font=N.F(32), fill=(236, 236, 236), anchor='lm')
        d.text((470, y + 30), c, font=N.F(28, False), fill=(236, 236, 236), anchor='lm')
        d.text((222, y + 80), a, font=N.F(27, False), fill=(170, 176, 186), anchor='lm')
        d.text((620, y + 80), b, font=N.F(27, False), fill=(170, 176, 186), anchor='lm')
    return t


def ground():
    """him from behind, on foot. The still is cut to 16 : 9 above its own test bar"""
    a = Image.open(S + 'gun4_4_reloading.png').convert('RGB')
    a = clean(a, [(560, 20, 1360, 130), (895, 478, 1012, 520), (0, 585, 560, 888), (1560, 0, 1920, 60)])
    return a.crop((298, 0, 1622, 745)).resize((1920, 1080), LS)


GX, GY = 1018, 700                                                # the glass, right of his hands


def glass(im, v, light, lock=False, x=GX, y=GY):
    P.stamina(im, x, y, v, light)
    if lock:                                                      # 30 of 100: where it opens again. Same white as the bar on a sign that holds him back
        yy = y + round(138 * .70)
        L.put(im, x - 11, yy - 2, np.zeros((5, 22, 3)) + 12, np.full((5, 22), .8))
        L.put(im, x - 10, yy - 1, np.zeros((3, 20, 3)) + np.array(WHITE) * T.SMALLM[light], np.full((3, 20), .96))


ST = [('Sprinting: 60 left', .60, 0), ('Empty', .02, 1), ('Coming back: 20', .20, 1), ('30 or more: free again', .34, 0)]


def main():
    g = ground()
    rows = [('Cons first', NO(), ['Fed cold has a snowflake, and so has frostbite. White and good against red and bad must keep them apart.', 'New players will not know the eight signs. Only the open pack has the names.', 'All eight at once cover 420 px of sky. That will be very rare.', 'Wet and oiled are both white, and both about a liquid. The time line under oiled is the clearest difference.']),
            ('Eight signs, one of them with two looks', table(), ['Decided on 24 Dec: four rules. One of them: "out of breath" goes. Which states get a sign is still open.', 'Fed has two looks, hot and cold. He never has both.', 'Left: twice as large. Next to it: true size.', 'Red with a tooth = it hurts. White bar = it holds him back. No bar = good.', 'A line at the bottom gets shorter: oiled and fed. The others have no time.'])]
    for s, nm in (('fog', 'White day with fog'), ('dark', 'Dark night')):
        rows.append((nm + ', true size', W4.put(s, None).crop((420, 0, 1500, 130)), []))
    rows[-1][2].append('All eight are forced. A ninth, "draws machines", is my proposal in UI-VEH-1 and is not here. Left to right: load, oiled, wet, frostbite, burning | fire, shelter, fed.')
    day = whole(g, 'day', ['fed'], 4, (0, 1, 0))
    outs, dark = [], []
    nt = whole(dusk(g), 'dark', ['fed'], -12, (0, 1, 0))
    for _, v, k in ST:
        a, b = day.copy(), nt.copy()
        glass(a, v, 'day', k)
        glass(b, v, 'dark', k)
        outs.append(a)
        dark.append(b)
    bx = (GX - 165, 610, GX + 101, 880)
    n = [q[0] for q in ST]
    rows += [('Out of breath is now only here', strip([a.crop(bx) for a in outs], ['60 left', 'empty', '20, still locked', '34, free'], 5), ['The glass is the approved one. New: it also shows on the ground, whenever it is not full.', 'New, my proposal: a white mark at 30 while he is out of breath, over the thin red one that is always there. He cannot sprint until the level is over it. Then the mark goes.']),
             ('The same, dark night', strip([a.crop(bx) for a in dark], ['60 left', 'empty', '20, still locked', '34, free'], 5), ['I darkened the day still by hand.']),
             ('Cons of the glass on the ground', NO(), ['It stands in the picture after every sprint, right where he aims.', 'So it must fade out 1 s after it is full. When empty, it takes 8 s to unlock, 5 s by a fire, 17 s while he walks.'])]
    N.sheet('1_the_eight_signs', 'The eight signs', 'Pictures only. "Out of breath" is gone (decided 24 Dec). The worlds are real game stills. Signs, ring and glass are drawn by me.', rows, [])
    im = outs[2]
    label(im, 24, 180, ['MOCK-UP, not a game screen.', 'Out of breath: stamina is 20, locked until 30.', 'World: a real game still from 19 Dec, cut and blown up 1.45 times.', 'Old player body, grey test bodies.', 'Its test words are painted out.']).save(OUT + '/2_out_of_breath_1080p.png')
    for s, l in ((day, outs), (nt, dark)):
        print('glass and mark contrast', [con(a, (GX - 14, GY, GX + 14, GY + 138)) for a in l])


if __name__ == '__main__':
    main()
