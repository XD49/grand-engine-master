# the test of v02 (check2.py) on walls with the new ledges and tops. blender -b --factory-startup -P check4.py -- <ledge blend> <steep blend>
import sys, os; sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))+"/../v02"]; NEW = sys.argv[-2]
import bpy, check2 as K
with bpy.data.libraries.load(NEW) as (s, d): d.objects = [n for n in s.objects]
K.D.update({o.name: o for o in d.objects}); K.border()
G = [["A", "Ledge_6", "C", "B"], ["C", "B", "Ledge_4", "A"], ["Top_D", "Ledge_2", "Top_E", "B"]]
def row(G): return [(G[r][i], 8*i, 2*r, 8*r, 0) for r in range(3) for i in range(len(G[0]))]
want = [(8-.3, 5.75, 3.7), (16.5, 11.9, 3.7), (8-.6, 18.05, 3.7)]
K.report("demo line, ledges not above each other", row(G), -4, 28, 24, want)
K.report("ledges straight above each other", row([["A", "Ledge_6", "B"], ["B", "Ledge_4", "C"], ["Top_E", "Ledge_2", "Top_D"]]), -4, 20, 24, [(7.7, 5.75, 3.7), (8.5, 11.9, 3.7), (7.4, 18.05, 3.7)])
K.report("tops beside each other", row([["A", "B", "C"], ["C", "A", "B"], ["Top_D", "Top_E", "Top_D"]]), -4, 20, 24)
print("RESULT", "NO bare-hand way found" if not K.BAD else f"FAULT: {K.BAD} holds")
