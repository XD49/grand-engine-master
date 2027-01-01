"""SHEPHERD-17, the director's paint (2 Jan): "bone white at the armor", the rest black steel. Pale = the plates that can be shot off.
Two bone whites for the eight plates, both with NO words and NO red (the core is the only red): W plain bone white, D dirty (soot in the seams and at the rim, grime, more chips).
tex12.py's painter on armour5's plates. Run: STYLE=A|K python tex17.py <textures_dir>     writes T_Crane_Armour_5<STYLE>_F<W|D>.png, T_Crane_Yellow_F<W|D>.png (the drives' paint: black), _faith5<STYLE>_bone_preview.jpg"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); STYLE = os.environ.get('STYLE', 'A')
s = open(os.path.join(HERE, 'tex12.py'), encoding='utf-8').read()
M = '''NOW = {k: '' for k in LIT}
def post_dirty(a, L):
    e = blur(L['edge'], 3 * K); s_ = np.clip(L['lnb'] * 1.6 + blur(L['hl'], 3 * K) * 1.2 + np.clip((e - 0.10) * 4.0, 0, 1) * (0.45 + 0.8 * L['n1']), 0, 1) * 0.80
    a = a * (1 - s_[..., None]) + np.array((16, 15, 15), np.float32) / 255 * s_[..., None]
    g = np.clip((L['n1'] * 1.3 + L['n2'] * 0.5 - 0.95) * 2.5, 0, 1)[..., None] * 0.45; return a * (1 - g) + np.array((58, 54, 50), np.float32) / 255 * g
BONE = dict(base=(176, 170, 154), acc=(150, 144, 130), bone=(196, 190, 174), alt=(160, 152, 136), mark=(150, 144, 130), haz=(150, 144, 130), blk=(150, 144, 130), red=(150, 144, 130), lit=(150, 144, 130))
SCH = [('W', 'BONE WHITE', BONE, dict(words=NOW, chip=1.14, rust=0.50, hold=0.42)), ('D', 'BONE WHITE, DIRTY', dict(BONE, base=(158, 152, 138), bone=(176, 170, 156)), dict(words=NOW, post=post_dirty, chip=1.06, rust=0.62, hold=0.42))]
'''
for a, b in (("import armour3 as A", "import armour5 as A"), ("'T_Crane_Armour_F%s.png' % key", "'T_Crane_Armour_5%s_F%%s.png' %% key" % STYLE), ("'_faith_preview.jpg'", "'_faith5%s_bone_preview.jpg'" % STYLE), ("pal['haz'] if key != 'S' else (60, 58, 58)", "(34, 34, 37)"), ("pv = Image.new('RGB', (len(SCH)", M + "pv = Image.new('RGB', (len(SCH)")):
    assert s.count(a) == 1, a; s = s.replace(a, b)
exec(compile(s, 'tex12_as_17', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'tex12.py')))
