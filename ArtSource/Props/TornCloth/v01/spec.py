# ART-SIGN-3: the torn cloths. One entry = one cloth: the same numbers cut the picture (paint.py) and the mesh (torn.py), so a painted tear is always on a cut in the mesh.
#   sheet, at = which picture and where in it (pixels, from the top left)     px = pixels wide, high     r = pixels for a metre
#   N, M = cells across and down     slits = {column: (row where the tear starts, how fast it opens, 0.1 = 10 cm on a metre)}     ends = length of each strip between the tears (1 = full)
#   holes = (across, down, wide m, high m)     hem = which edges are still the sewn edge
CLOTH = dict(
    camp=dict(sheet="Cloth_Torn_A", at=(0, 0), px=(384, 256), r=128, N=12, M=6, seed=3, hem="tlrb", slits={7: (3, .10), 9: (1.0, .16), 10: (3, .12)}, ends=[1., .97, .60, .82, .46], holes=[(.27, .40, .30, .20), (.13, .70, .09, .13), (.60, .22, .10, .07)], ties=4),
    chute=dict(sheet="Cloth_Torn_A", at=(0, 256), px=(384, 256), r=100, N=12, M=6, seed=8, hem="t", slits={2: (2, .10), 4: (4, .10), 5: (1.6, .13), 8: (3, .09), 10: (1.2, .14)}, ends=[.74, .97, .64, 1., .80, .55], holes=[(.27, .36, .22, .30), (.56, .42, .30, .18), (.75, .30, .12, .20)], ties=0),
    mast=dict(sheet="Cloth_Torn_B", at=(0, 0), px=(640, 512), r=64, N=14, M=7, seed=5, hem="tl", slits={2: (4, .07), 4: (3, .08), 6: (4.6, .08), 7: (2.0, .09), 9: (3.6, .09), 11: (1.6, .10), 12: (4, .08)}, ends=[.80, .97, .70, .90, .62, 1., .74, .64], holes=[(.36, .34, .9, .55), (.17, .52, .45, .8), (.63, .28, .5, .4), (.86, .34, .4, .5)], ties=0),
    mast2=dict(sheet="Cloth_Torn_B", at=(640, 0), px=(384, 512), r=72, N=9, M=6, seed=9, hem="t", slits={1: (2.4, .07), 3: (1.6, .09), 4: (3.4, .07), 6: (1.2, .10), 8: (2.6, .08)}, ends=[.95, .62, 1., .72, .86, .55], holes=[(.23, .28, .45, .6), (.55, .22, .6, .4)], ties=0))
SHEETS = dict(Cloth_Torn_A=(512, 512), Cloth_Torn_B=(1024, 512))
