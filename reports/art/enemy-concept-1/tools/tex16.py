"""SHEPHERD-16b: one more paint for the A mecha armour, the MIX: dark plates as poured gold's, with a few raised blocks per plate in the shroud's bone white.
tex13.py's painter (tex12 on armour5's plates) with one scheme, M. Run: python tex16.py <textures_dir>      writes T_Crane_Armour_5A_FM.png, T_Crane_Yellow_FM.png, _faith5A_mix_preview.jpg"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
s = open(os.path.join(HERE, 'tex12.py'), encoding='utf-8').read()
M = "SCH = [('M', 'MIX', dict(base=(44, 44, 48), acc=(28, 28, 31), bone=(196, 190, 174), alt=(56, 50, 46), mark=(40, 38, 38), haz=(186, 180, 162), blk=(18, 18, 20), red=(176, 52, 28), lit=(118, 34, 24)), dict(words=LIT, chip=1.14, rust=0.50, hold=0.42))]\n"
for a, b in (("import armour3 as A", "import armour5 as A"), ("'T_Crane_Armour_F%s.png' % key", "'T_Crane_Armour_5A_F%s.png' % key"), ("'_faith_preview.jpg'", "'_faith5A_mix_preview.jpg'"), ("pv = Image.new('RGB', (len(SCH)", M + "pv = Image.new('RGB', (len(SCH)")):
    assert s.count(a) == 1, a; s = s.replace(a, b)
os.environ['STYLE'] = 'A'
exec(compile(s, 'tex12_as_16', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'tex12.py')))
