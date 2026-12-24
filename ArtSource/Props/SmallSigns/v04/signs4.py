# ART-CLOTH-2: the camp and the chute of ../v03 with the finer torn cloth of TornCloth/v02. Nothing else changes; the wing has no cloth, use v03's.
# Export: blender -b --factory-startup -P signs4.py -- <folder>
import sys, os; H4 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H4+"/../../TornCloth/v02"]; import spec, torn          # loaded first, so v03's script gets this cloth
p = H4+"/../v03/signs3.py"; s = open(p, encoding="utf8").read(); s = s[:s.index('    signs2.SIGN2["wing"]')].replace('"Sign_Chute3"', '"Sign_Chute4"').replace('"Sign_Camp3"', '"Sign_Camp4"'); exec(compile(s, p, "exec"), dict(__name__="__main__", __file__=p))
