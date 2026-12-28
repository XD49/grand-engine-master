# the test of v02 (check2.py) on walls with the new top row and the opened lowest ledge. blender -b --factory-startup -P check6.py -- <top blend> <ledge blend> <steep blend>
import sys, os; sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))+"/../v02"]; NEW = sys.argv[-3:-1]
import bpy, check2 as K
for f in NEW:
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    K.D.update({o.name: o for o in d.objects})
K.border(); row = lambda G: [(G[r][i], 8*i, 2*r, 8*r, 0) for r in range(3) for i in range(len(G[0]))]
K.report("48 m line without its ends", row([["B", "Ledge_4b", "C", "A"], ["A", "C", "Ledge_4", "B"], ["Top_C", "Ledge_2", "Top_A", "Top_B"]]), -4, 28, 24, [(7.7, 4.35, 3.7), (16.5, 11.9, 3.7), (7.4, 18.05, 3.7)])
K.report("ledges straight above each other", row([["A", "Ledge_4b", "B"], ["B", "Ledge_4", "C"], ["Top_B", "Ledge_2", "Top_C"]]), -4, 20, 24, [(7.7, 4.35, 3.7), (8.5, 11.9, 3.7), (7.4, 18.05, 3.7)])
K.report("new tops, all beside each other", row([["A", "B", "C", "A", "B"], ["C", "A", "B", "C", "A"], ["Top_A", "Top_B", "Top_C", "Top_D", "Top_E"]]), -4, 36, 24)
for nm, s in (("End_R", 1), ("End_L", -1)):
    it = [q for r in range(3) for q in ((nm if r < 2 else "Top_"+nm, 0, 2*r, 8*r, 0), ("A" if r < 2 else "Top_A", -8*s, 2*r, 8*r, 0))]
    for y in (0, 23, 46, 69): K.report(f"{nm} turned {y}", it, *((-4, 2) if y == 0 else (-3, 9) if s > 0 else (-9, 3)), 24, yaw=y*s, bow=s)
print("RESULT", "NO bare-hand way found" if not K.BAD else f"FAULT: {K.BAD} holds")
