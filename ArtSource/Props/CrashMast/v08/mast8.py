# ART-CLOTH-2: the mast of ../v07 with the finer torn cloth of TornCloth/v02. Nothing else changes.
# Export: blender -b --factory-startup -P mast8.py -- <folder> <S|X> <0|3|6>
import sys, os; H8_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H8_+"/../../TornCloth/v02"]; import spec, torn
p = H8_+"/../v07/mast7.py"; exec(compile(open(p, encoding="utf8").read(), p, "exec"), dict(__name__="__main__", __file__=p))
