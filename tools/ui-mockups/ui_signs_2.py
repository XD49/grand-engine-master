"""UI-SIGNS-2: three new tries for "too heavy", which looked like the house of "sheltered". Pictures only.
   python ui_signs_2.py   -> reports/ui/ui-signs-2/"""
from ui_scene_1 import *
import ui_signs_1 as SG

OUT = out('ui-signs-2')
W4.OUT = f'{REPS}/ui-top-4'
Pt = lambda *p: np.array(p, float)
# A: a man bent under a block that is bigger than he is. Two legs and no arms: more does not survive 23 px
S1.SH['heavy_man'] = ([Pt((36, 2), (96, 2), (96, 44), (36, 44)), disc(15, 49, 13), Pt((26, 52), (82, 52), (86, 68), (34, 68)), Pt((68, 60), (86, 60), (96, 98), (78, 98)), Pt((36, 60), (56, 60), (50, 98), (32, 98))], [])
# B: a full pack that pulls down
S1.SH['heavy_pack'] = ([Pt((20, 12), (30, 4), (70, 4), (80, 12), (84, 52), (16, 52)), Pt((38, 60), (62, 60), (62, 72), (82, 72), (50, 100), (18, 72), (38, 72))], [R(20, 22, 80, 29), R(43, 22, 57, 38)])
# C: a block on a plank that bends under it
S1.SH['heavy_plank'] = ([R(27, 6, 73, 58), np.vstack([bez((0, 50), (24, 78), (76, 78), (100, 50)), bez((100, 68), (76, 96), (24, 96), (0, 68))]), R(0, 50, 14, 98), R(86, 50, 100, 98)], [])
TRY = [('now', 'weight'), ('A', 'heavy_man'), ('B', 'heavy_pack'), ('C', 'heavy_plank')]
BASE = ALL['load']


def use(m):
    U._worn.clear()                                     # the old picture is kept by the name of the state
    ALL['load'] = BASE[:1] + (m,) + BASE[2:]


def one(m, s, light, bg):
    use(m)
    im = Image.new('RGB', (s + 24, s + 24), bg)
    V.sign(im, 'load', 12, 12, s, light, seed=1)
    return im


def row(m, s, names=EIGHT, box=(640, 0, 1180, 64)):
    use(m)
    return W4.put(s, None, names).crop(box).resize((PW, 128), 0)


def table():
    h = 180
    t = Image.new('RGB', (PW, h * 4), (28, 31, 37))
    d = ImageDraw.Draw(t)
    say = {'now': ('Now: a ring on a weight', 'A roof with a chimney, for a quick eye'), 'A': ('A: a man under a block', 'It is about him. A small man is only a few px'),
           'B': ('B: a full pack, and down', 'It is about the pack. The arrow may say "drop"'), 'C': ('C: a plank that bends', 'It is about weight, but not about him')}
    for i, (n, m) in enumerate(TRY):
        y = i * h
        d.line([(24, y), (PW - 24, y)], fill=(60, 64, 72))
        use(m)
        big = Image.new('RGB', (3840, 2160), (70, 74, 80))
        W4.sign2(big, 'load', 960, 100, 72, 'day', 1)
        t.paste(big.crop((960, 200, 1104, 344)), (24, y + 18))
        t.paste(one(m, 36, 'day', (150, 156, 162)), (190, y + 28))
        t.paste(one(m, 36, 'dark', (26, 31, 40)), (190, y + 92))
        d.text((290, y + 62), say[n][0], font=N.F(36), fill=(236, 236, 236), anchor='lm')
        d.text((290, y + 116), say[n][1], font=N.F(30, False), fill=(170, 176, 186), anchor='lm')
    return t


def main():
    rows = [('Cons first', NO(), ['All three are drawn by me at 23 px. That is very few px for a man or a plank.', 'Nobody but me has looked at them. A test is easy: show the sign for one second and ask what it was.', 'Any new sign must still be learned once. Only the open pack has the name.']),
            ('Three tries', table(), ['Left: four times as large. Next to it: true size, day and night.', 'The house of "sheltered" is narrow at the top and wide below. So was the old weight. A and C are wide at the top.'])]
    for s, nm in (('fog', 'white day'), ('dark', 'dark night')):
        for n, m in TRY:
            rows.append((f'{n if n != "now" else "Now"}, {nm}', row(m, s), []))
    rows[2][2].append('All eight are forced, and blown up 2 times. Left to right: too heavy, oiled, wet, frostbite, burning | fire, shelter, fed.')
    for n, m in TRY:
        use(m)
        rows.append((f'{n if n != "now" else "Now"}: only "too heavy" and "sheltered"', strip([W4.put(s, None, ['load', 'roof']).crop((793, 0, 1127, 130)).resize((537, 209), LS) for s in ('fog', 'dark')], ['white day', 'dark night'], 6), []))
    use('heavy_man')
    rows.append(('My pick: A', full(W4.put('fog', None, ['load', 'roof'])), ['It is the only one that shows him, and the other bad states are about him too.', 'If A is too small on a TV, C is the second choice.']))
    N.sheet('1_too_heavy', 'A new sign for "too heavy"', 'Pictures only. The worlds are real game stills. Signs and ring are drawn by me.', rows, [])
    for nm, s in (('2_day', 'fog'), ('3_night', 'dark')):
        label(W4.put(s, None, ['load', 'roof']), 24, 180, ['MOCK-UP, not a game screen.', 'World: a real game still. Too heavy (A) on the left, sheltered on the right.']).save(OUT + f'/{nm}_1080p.png')
    for n, m in TRY:
        print(n, 'day', con(one(m, 36, 'day', (150, 156, 162)), (19, 21, 41, 43)), 'night', con(one(m, 36, 'dark', (26, 31, 40)), (19, 21, 41, 43)))


if __name__ == '__main__':
    main()
