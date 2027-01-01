"""SHEPHERD-13: paint the v05 armour atlases. tex12.py's five faith schemes (K knight, R reliquary gold, P poured gold, S shroud, T tempered), run on armour5's plates (env STYLE = A mecha, K knight).
Run: STYLE=A python tex13.py <textures_dir>      writes T_Crane_Armour_5<STYLE>_F<K|R|P|S|T>.png and _faith5<STYLE>_preview.jpg. The drive tiles T_Crane_Yellow_F*.png are tex12's."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); STYLE = os.environ.get('STYLE', 'A')
s = open(os.path.join(HERE, 'tex12.py'), encoding='utf-8').read()
for a, b in (("import armour3 as A", "import armour5 as A"), ("'T_Crane_Armour_F%s.png' % key", "'T_Crane_Armour_5" + STYLE + "_F%s.png' % key"), ("'_faith_preview.jpg'", "'_faith5" + STYLE + "_preview.jpg'")):
    assert s.count(a) == 1, a; s = s.replace(a, b)
exec(compile(s, 'tex12_as_13', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'tex12.py')))
