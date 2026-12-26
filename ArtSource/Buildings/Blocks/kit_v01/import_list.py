# python -B import_list.py: the pieces Unity needs first = every piece the buildings use, whole or with any ONE block taken out, near and far
import sys, os; sys.dont_write_bytecode = True; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kit, modules as md
from collections import Counter
def near(G, k, r=2): return {q: v for q, v in G.items() if all(abs(q[i]-k[i]) <= r for i in range(3))}
def names(G, far=False): return {n for _, n, _ in kit.place(G, far)}
B = [(f"daughter {f.__name__}, walk pitch {p}, stack {t}", f(t, p).G) for f in (md.A, md.B) for p in (10, 8) for t in (12, 30)]+[("machine wall", md.machine_wall().G), ("rebel post", md.rebel_post().G)]
whole = set(); cut = set()
for nm, G in B:
    w = names(G)|names(G, True); whole |= w; c = set()
    for k in G:
        L = near(G, k); L.pop(k); c |= {n for far in (False, True) for q, n, _ in kit.place(L, far) if all(abs(q[i]-k[i]) <= 1 for i in range(3))}   # only the ring round the hole can change; the outer ring is there so it reads its neighbours right
    print(nm, "| whole", len(w), "| more once a block is out", len(c-w)); cut |= c
need = whole|cut; far = {n for n in need if kit.SET[n] == "far"}
print("whole near", len(whole-far), "| far", len(far), "| added by one block out", sorted(need-whole)); print("TOTAL", len(need), "of", len(kit.PIECES), Counter(n.split("_")[0] for n in need))
open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "import_first.txt"), "w", newline="\n").write("\n".join(sorted(need))+"\n")
